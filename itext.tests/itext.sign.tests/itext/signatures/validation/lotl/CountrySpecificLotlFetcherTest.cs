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
using iText.Commons.Bouncycastle.Cert;
using iText.Commons.Internal.Runtime;
using iText.Commons.Utils;
using iText.IO.Resolver.Resource;
using iText.Kernel.Exceptions;
using iText.Signatures.Testutils;
using iText.Signatures.Validation;
using iText.Signatures.Validation.Report;
using iText.Test;

namespace iText.Signatures.Validation.Lotl {
    [NUnit.Framework.Category("BouncyCastleIntegrationTest")]
    public class CountrySpecificLotlFetcherTest : ExtendedITextTest {
        private static readonly String SOURCE_FOLDER = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/signatures/validation/lotl/CountrySpecificLotlFetcherTest/";

        private static readonly String CERTS_FOLDER = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/signatures/certs/";

        private const String TSL_LOCATION = "https://example.com/xx-trusted-list.xml";

        [NUnit.Framework.Test]
        public virtual void CountryListSignedByIdIsReadTest() {
            CountrySpecificLotlFetcher.Result result = FetchCountryList("xx-tl-signed-by-id.xml");
            AssertValidationReport.AssertThat(result.GetLocalReport(), (a) => a.HasStatus(ValidationReport.ValidationResult
                .VALID).HasNumberOfFailures(0));
            NUnit.Framework.Assert.AreEqual(JavaCollectionsUtil.SingletonList(ReadCertificate("rootRsa.pem")), GetCertificates
                (result));
        }

        [NUnit.Framework.Test]
        public virtual void SignedValuesInCdataAreReadTest() {
            // The signed values of xx-tl-signed-by-id.xml were wrapped in CDATA sections after signing. Canonicalization
            // replaces them with their text, so the signature stays valid and the values must be read as usual.
            CountrySpecificLotlFetcher.Result result = FetchCountryList("xx-tl-signed-by-id-cdata.xml");
            AssertValidationReport.AssertThat(result.GetLocalReport(), (a) => a.HasStatus(ValidationReport.ValidationResult
                .VALID).HasNumberOfFailures(0));
            NUnit.Framework.Assert.AreEqual(JavaCollectionsUtil.SingletonList(ReadCertificate("rootRsa.pem")), GetCertificates
                (result));
            NUnit.Framework.Assert.AreEqual(1, result.GetContexts().Count);
            CountryServiceContext context = (CountryServiceContext)result.GetContexts()[0];
            NUnit.Framework.Assert.AreEqual("http://uri.etsi.org/TrstSvc/Svctype/CA/QC", context.GetServiceType());
            ServiceChronologicalInfo info = context.GetCurrentChronologicalInfo();
            NUnit.Framework.Assert.AreEqual("http://uri.etsi.org/TrstSvc/TrustedList/Svcstatus/granted", info.GetServiceStatus
                ());
            NUnit.Framework.Assert.AreEqual(iText.Commons.Utils.DateTimeUtil.CreateDateTime(2020, 1, 1, 0, 0), info.GetServiceStatusStartingTime
                ());
        }

        [NUnit.Framework.Test]
        public virtual void UnsignedContentAroundSignedCountryListTest() {
            CountrySpecificLotlFetcher.Result result = FetchCountryList("xx-tl-signed-by-id-wrapped.xml");
            // The signature only covers the inner TrustServiceStatusList, not the document root, so the list is rejected
            // and nothing from it, neither the signed nor the unsigned services, is collected.
            AssertValidationReport.AssertThat(result.GetLocalReport(), (a) => a.HasStatus(ValidationReport.ValidationResult
                .INVALID).HasLogItem((la) => la.WithCheckName(XmlSignatureValidator.XML_SIGNATURE_VERIFICATION).WithMessage
                (XmlSignatureValidator.XML_SIGNATURE_VERIFICATION_EXCEPTION).WithExceptionCauseType(typeof(PdfException
                ))));
            NUnit.Framework.Assert.AreEqual(XmlValidationUtils.DOCUMENT_ROOT_NOT_SIGNED, result.GetLocalReport().GetFailures
                ()[0].GetExceptionCause().Message);
            NUnit.Framework.Assert.IsTrue(result.GetContexts().IsEmpty());
        }

        private static CountrySpecificLotlFetcher.Result FetchCountryList(String fileName) {
            // Stands in for the XX pointer's certificate taken from the Lotl.
            IList<IX509Certificate> lotlCertificates = JavaCollectionsUtil.SingletonList(ReadCertificate("intermediateRsa.pem"
                ));
            CountrySpecificLotl countrySpecificLotl = new CountrySpecificLotl("XX", TSL_LOCATION, "application/vnd.etsi.tsl+xml"
                );
            using (EuropeanLotlService lotlService = new EuropeanLotlService(new LotlFetchingProperties(new RemoveOnFailingCountryData
                ()))) {
                lotlService.WithCustomResourceRetriever(new CountrySpecificLotlFetcherTest.SingleFileRetriever(SOURCE_FOLDER
                     + fileName));
                IDictionary<String, CountrySpecificLotlFetcher.Result> results = new CountrySpecificLotlFetcher(lotlService
                    ).ValidateCountrySpecificFiles(lotlCertificates, JavaCollectionsUtil.SingletonList(countrySpecificLotl
                    ), lotlService);
                NUnit.Framework.Assert.AreEqual(1, results.Count);
                return new List<CountrySpecificLotlFetcher.Result>(results.Values)[0];
            }
        }

        private static IList<IX509Certificate> GetCertificates(CountrySpecificLotlFetcher.Result result) {
            IList<IX509Certificate> certificates = new List<IX509Certificate>();
            foreach (IServiceContext context in result.GetContexts()) {
                certificates.AddAll(context.GetCertificates());
            }
            return certificates;
        }

        private static IX509Certificate ReadCertificate(String fileName) {
            return PemFileHelper.ReadFirstChain(CERTS_FOLDER + fileName)[0];
        }

        private sealed class SingleFileRetriever : IResourceRetriever {
            private readonly String filePath;

//\cond DO_NOT_DOCUMENT
            internal SingleFileRetriever(String filePath) {
                this.filePath = filePath;
            }
//\endcond

            public Stream GetInputStreamByUrl(Uri url) {
                throw new NotSupportedException();
            }

            public byte[] GetByteArrayByUrl(Uri url) {
                return TSL_LOCATION.Equals(url.ToString()) ? File.ReadAllBytes(System.IO.Path.Combine(filePath)) : null;
            }
        }
    }
}
