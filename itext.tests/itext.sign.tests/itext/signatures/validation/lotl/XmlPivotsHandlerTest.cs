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
using System.IO;
using iText.Commons.Internal.Runtime;
using iText.Signatures.Validation.Lotl.Xml;
using iText.Test;

namespace iText.Signatures.Validation.Lotl {
    [NUnit.Framework.Category("UnitTest")]
    public class XmlPivotsHandlerTest : ExtendedITextTest {
        private const String INJECTED_PIVOT = "attacker.example/eu-lotl-pivot-999.xml";

        private const String SCHEME_INFORMATION_URI = "<SchemeInformationURI>" + "<URI xml:lang=\"en\">" + INJECTED_PIVOT
             + "</URI>" + "</SchemeInformationURI>";

        [NUnit.Framework.Test]
        public virtual void PivotOutsideSignatureIsReadTest() {
            IList<String> pivots = GetPivots(CreateLotl(SCHEME_INFORMATION_URI, ""));
            NUnit.Framework.Assert.AreEqual(1, pivots.Count);
            NUnit.Framework.Assert.AreEqual(INJECTED_PIVOT, pivots[0]);
        }

        [NUnit.Framework.Test]
        public virtual void PivotInsideSignatureIsIgnoredTest() {
            IList<String> pivots = GetPivots(CreateLotl("", SCHEME_INFORMATION_URI));
            NUnit.Framework.Assert.IsTrue(pivots.IsEmpty());
        }

        private static IList<String> GetPivots(Stream lotl) {
            XmlPivotsHandler pivotsHandler = new XmlPivotsHandler();
            new XmlSaxProcessor().Process(lotl, new SignatureSkippingHandlerProxy(pivotsHandler));
            return pivotsHandler.GetPivots();
        }

        private static Stream CreateLotl(String schemeInformationContent, String signatureObjectContent) {
            String xml = "<TrustServiceStatusList xmlns=\"http://uri.etsi.org/02231/v2#\">" + "<SchemeInformation>" + 
                schemeInformationContent + "</SchemeInformation>" + "<ds:Signature xmlns:ds=\"http://www.w3.org/2000/09/xmldsig#\">"
                 + "<ds:Object>" + signatureObjectContent + "</ds:Object>" + "</ds:Signature>" + "</TrustServiceStatusList>";
            return new MemoryStream(xml.GetBytes(System.Text.Encoding.UTF8));
        }
    }
}
