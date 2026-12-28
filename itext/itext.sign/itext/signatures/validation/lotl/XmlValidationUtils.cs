/*
    This file is part of the iText (R) project.
Copyright (c) 1998-2027 Apryse Group NV
    Authors: Apryse Software.

    This program is offered under a commercial and under the AGPL license.
    For commercial licensing, contact us at https://itextpdf.com/sales.  For AGPL licensing, see below.

    AGPL licensing:
    This program is free software: you can redistribute it and/or modify
    it under the terms of the GNU Affero General Public License as published by
    the Free Software Foundation, either version 3 of the License, or
    (at your option) any later version.

    This program is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU Affero General Public License for more details.

    You should have received a copy of the GNU Affero General Public License
    along with this program.  If not, see <https://www.gnu.org/licenses/>.
 */
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Xml;
using iText.Bouncycastleconnector;
using iText.Commons.Utils;
using iText.Kernel.Exceptions;
using iText.Kernel.Utils;

namespace iText.Signatures.Validation.Lotl {
//\cond DO_NOT_DOCUMENT
    internal sealed class XmlValidationUtils {
        internal const String DOCUMENT_ROOT_NOT_SIGNED = "XML signature doesn't cover the document root element. "
            + "One of its references must have an empty URI or refer to the Id of the root element.";
        internal const String DUPLICATED_ID = "XML document contains more than one element with Id \"{0}\", "
            + "which is referenced by the XML signature.";
        internal const String NOT_SAME_DOCUMENT_REFERENCE = "XML signature reference with URI \"{0}\" doesn't refer to "
            + "the signed document. Only references with an empty URI or a URI starting with \"#\" are allowed.";
        internal const String UNSUPPORTED_TRANSFORM = "XML signature reference to the document root uses unsupported "
            + "transform \"{0}\". Only enveloped signature and canonicalization transforms are allowed.";

        private const String SIGNED_PROPERTIES_TYPE = "http://uri.etsi.org/01903#SignedProperties";
        private const String XPOINTER_PREFIX = "#xpointer(";

        // Transforms which keep the whole referenced element, except the enveloped signature, in the digest input.
        // ETSI TS 119 612 Annex B.1.0 rule 2 only allows the enveloped signature followed by the exclusive
        // canonicalization, but some trusted lists, especially not from EU, use the enveloped signature
        // alone. The other transforms don't exclude any content from the signature either.
        private static readonly ICollection<String> ALLOWED_TRANSFORMS = new HashSet<String> {
            "http://www.w3.org/2000/09/xmldsig#enveloped-signature",
            "http://www.w3.org/TR/2001/REC-xml-c14n-20010315",
            "http://www.w3.org/TR/2001/REC-xml-c14n-20010315#WithComments",
            "http://www.w3.org/2006/12/xml-c14n11",
            "http://www.w3.org/2006/12/xml-c14n11#WithComments",
            "http://www.w3.org/2001/10/xml-exc-c14n#",
            "http://www.w3.org/2001/10/xml-exc-c14n#WithComments"
        };

        private XmlValidationUtils() {
        }

        // Private constructor so that the class instance cannot be instantiated.
        // This method only successfully validates XMLs, which content is fully signed.
        // Signatures covering document partially or external signatures are considered invalid.
        public static bool CreateXmlDocumentAndCheckValidity(Stream xmlDocumentInputStream, CertificateSelector keySelector) {
            RegisterNotSupportedAlgorithms();
            
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.PreserveWhitespace = true;
            xmlDoc.Load(XmlProcessorCreator.CreateSafeXmlReader(xmlDocumentInputStream));
            SignedXml signedXml = new SignedXml(xmlDoc);
            XmlNodeList nodeList = xmlDoc.GetElementsByTagName("ds:Signature");
            if (nodeList.Count == 0) {
                nodeList = xmlDoc.GetElementsByTagName("dsig:Signature");
            }
            if (nodeList.Count == 0) {
                nodeList = xmlDoc.GetElementsByTagName("Signature");
            }
            signedXml.LoadXml((XmlElement)nodeList[0]);
            keySelector.Select(signedXml.KeyInfo);
            CheckDocumentRootIsSigned(signedXml.SignedInfo, xmlDoc.DocumentElement);
            AsymmetricAlgorithm algorithm;
            try {
                algorithm = keySelector.GetNetCert().PublicKey.Key;
            }
            catch (Exception) {
                algorithm = keySelector.GetNetCert().GetECDsaPublicKey();
            }
            try {
                return signedXml.CheckSignature(algorithm);
            }
            catch (Exception e) {
                // Try with different public key
                RSAParameters? rsaParameters = BouncyCastleFactoryCreator.GetFactory()
                    .GetRsaParametersFromCertificate(keySelector.GetCertificate());
                if (rsaParameters != null) {
                    RSA bcAlgorithm;
                    //Currently RSA.Create fails to creat ECDSA hashing algorithm on window .So we need to fall back on
                    //their specific implementation. On other platforms RSA.Create works fine.
                    if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) {
                        bcAlgorithm = new RSACng();
                    } else {
                        bcAlgorithm = RSA.Create();
                    }

                    bcAlgorithm.ImportParameters((RSAParameters)rsaParameters);
                    return signedXml.CheckSignature(bcAlgorithm);
                }
                throw;
            }
        }

        private static void CheckDocumentRootIsSigned(SignedInfo signedInfo, XmlElement rootElement) {
            // Every reference must point inside the document, so that nothing is retrieved during verification.
            foreach (Reference reference in signedInfo.References) {
                CheckSameDocumentReference(reference.Uri);
            }
            foreach (Reference reference in signedInfo.References) {
                // XAdES signed properties are inside the signature, which is not parsed as trusted list data.
                if (SIGNED_PROPERTIES_TYPE.Equals(reference.Type)) {
                    continue;
                }
                if (!IsReferenceToRoot(reference.Uri, rootElement)) {
                    continue;
                }
                CheckTransforms(reference.TransformChain);
                // If we're here, it means root is signed indeed and everything is correct.
                return;
            }
            throw new PdfException(DOCUMENT_ROOT_NOT_SIGNED);
        }

        private static void CheckTransforms(TransformChain transforms) {
            int transformsCount = transforms == null ? 0 : transforms.Count;
            for (int i = 0; i < transformsCount; ++i) {
                String algorithm = transforms[i].Algorithm;
                if (!ALLOWED_TRANSFORMS.Contains(algorithm)) {
                    throw new PdfException(MessageFormatUtil.Format(UNSUPPORTED_TRANSFORM, algorithm));
                }
            }
        }

        private static void CheckSameDocumentReference(String uri) {
            // A missing URI attribute means the referenced data is identified by the application, i.e. it is external.
            if (uri == null || !(uri.Length == 0 || uri.StartsWith("#", StringComparison.Ordinal))) {
                throw new PdfException(MessageFormatUtil.Format(NOT_SAME_DOCUMENT_REFERENCE, uri));
            }
        }

        private static bool IsReferenceToRoot(String uri, XmlElement rootElement) {
            if (uri.Length == 0) {
                return true;
            }
            if (!uri.StartsWith("#", StringComparison.Ordinal) || uri.StartsWith(XPOINTER_PREFIX, StringComparison.Ordinal)) {
                return false;
            }
            String id = uri.Substring(1);
            if (!HasId(rootElement, id)) {
                return false;
            }
            // With duplicated Ids, the element resolved by the signature might not be the root element.
            if (CountElementsWithId(rootElement, id) > 1) {
                throw new PdfException(MessageFormatUtil.Format(DUPLICATED_ID, id));
            }
            return true;
        }

        private static bool HasId(XmlElement element, String id) {
            foreach (XmlAttribute attribute in element.Attributes) {
                if ("ID".Equals(attribute.LocalName, StringComparison.OrdinalIgnoreCase) && id.Equals(attribute.Value)) {
                    return true;
                }
            }
            return false;
        }

        private static int CountElementsWithId(XmlElement element, String id) {
            int count = HasId(element, id) ? 1 : 0;
            foreach (XmlNode child in element.ChildNodes) {
                if (child is XmlElement) {
                    count += CountElementsWithId((XmlElement) child, id);
                }
            }
            return count;
        }

        private static void RegisterNotSupportedAlgorithms() {
            if (CryptoConfig.CreateFromName("http://www.w3.org/2001/04/xmldsig-more#ecdsa-sha1") == null) {
                CryptoConfig.AddAlgorithm(typeof(ECDSASignatureDescription.ECDSASignatureDescritionSHA1),
                    "http://www.w3.org/2001/04/xmldsig-more#ecdsa-sha1");
            }
            if (CryptoConfig.CreateFromName("http://www.w3.org/2001/04/xmldsig-more#ecdsa-sha256") == null) {
                CryptoConfig.AddAlgorithm(typeof(ECDSASignatureDescription.ECDSASignatureDescritionSHA256),
                    "http://www.w3.org/2001/04/xmldsig-more#ecdsa-sha256");
            }
            if (CryptoConfig.CreateFromName("http://www.w3.org/2001/04/xmldsig-more#ecdsa-sha384") == null) {
                CryptoConfig.AddAlgorithm(typeof(ECDSASignatureDescription.ECDSASignatureDescritionSHA384),
                    "http://www.w3.org/2001/04/xmldsig-more#ecdsa-sha384");
            }
            if (CryptoConfig.CreateFromName("http://www.w3.org/2001/04/xmldsig-more#ecdsa-sha512") == null) {
                CryptoConfig.AddAlgorithm(typeof(ECDSASignatureDescription.ECDSASignatureDescritionSHA512),
                    "http://www.w3.org/2001/04/xmldsig-more#ecdsa-sha512");
            }

            if (CryptoConfig.CreateFromName("http://www.w3.org/2007/05/xmldsig-more#sha1-rsa-MGF1") == null) {
                CryptoConfig.AddAlgorithm(typeof(RsaPssSignatureDescription.RsaPssSignatureDescriptionSHA1),
                    "http://www.w3.org/2007/05/xmldsig-more#sha1-rsa-MGF1");
            }
            if (CryptoConfig.CreateFromName("http://www.w3.org/2007/05/xmldsig-more#sha256-rsa-MGF1") == null) {
                CryptoConfig.AddAlgorithm(typeof(RsaPssSignatureDescription.RsaPssSignatureDescriptionSHA256),
                    "http://www.w3.org/2007/05/xmldsig-more#sha256-rsa-MGF1");
            }
            if (CryptoConfig.CreateFromName("http://www.w3.org/2007/05/xmldsig-more#sha384-rsa-MGF1") == null) {
                CryptoConfig.AddAlgorithm(typeof(RsaPssSignatureDescription.RsaPssSignatureDescriptionSHA384),
                    "http://www.w3.org/2007/05/xmldsig-more#sha384-rsa-MGF1");
            }
            if (CryptoConfig.CreateFromName("http://www.w3.org/2007/05/xmldsig-more#sha512-rsa-MGF1") == null) {
                CryptoConfig.AddAlgorithm(typeof(RsaPssSignatureDescription.RsaPssSignatureDescriptionSHA512),
                    "http://www.w3.org/2007/05/xmldsig-more#sha512-rsa-MGF1");
            }
        }
    }
//\endcond
}
