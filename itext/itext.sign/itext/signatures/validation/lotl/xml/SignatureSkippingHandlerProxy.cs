/*
    This file is part of the iText (R) project.
Copyright (c) 1998-2026 Apryse Group NV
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

namespace iText.Signatures.Validation.Lotl.Xml {
    /// <summary>
    /// <see cref="HandlerProxy"/>
    /// which does not report the content of the
    /// <c>ds:Signature</c>
    /// element.
    /// </summary>
    /// <remarks>
    /// <see cref="HandlerProxy"/>
    /// which does not report the content of the
    /// <c>ds:Signature</c>
    /// element.
    /// <para />
    /// An enveloped signature does not cover the signature element itself, so its content carries no integrity guarantee
    /// and must not be read as data of the signed document. The element is recognised by its local name and the XML
    /// Signature namespace, whatever prefix the document uses.
    /// </remarks>
    public class SignatureSkippingHandlerProxy : HandlerProxy {
        private const String XMLDSIG_NAMESPACE = "http://www.w3.org/2000/09/xmldsig#";

        private const String SIGNATURE_TAG = "Signature";

        // Number of elements currently open, starting from the outermost signature element. 0 means outside of it.
        private int signatureDepth = 0;

        /// <summary>
        /// Creates a new
        /// <see cref="SignatureSkippingHandlerProxy"/>
        /// instance.
        /// </summary>
        /// <param name="handler">
        /// the
        /// <see cref="IDefaultXmlHandler"/>
        /// to forward the events to
        /// </param>
        public SignatureSkippingHandlerProxy(IDefaultXmlHandler handler)
            : base(handler) {
        }

        /// <summary><inheritDoc/></summary>
        public override void StartElement(String uri, String localName, String qName, Dictionary<String, String> attributes
            ) {
            if (signatureDepth > 0 || (SIGNATURE_TAG.Equals(localName) && XMLDSIG_NAMESPACE.Equals(uri))) {
                ++signatureDepth;
                return;
            }
            base.StartElement(uri, localName, qName, attributes);
        }

        /// <summary><inheritDoc/></summary>
        public override void EndElement(String uri, String localName, String qName) {
            if (signatureDepth > 0) {
                --signatureDepth;
                return;
            }
            base.EndElement(uri, localName, qName);
        }

        /// <summary><inheritDoc/></summary>
        public override void Characters(char[] ch, int start, int length) {
            if (signatureDepth > 0) {
                return;
            }
            base.Characters(ch, start, length);
        }
    }
}
