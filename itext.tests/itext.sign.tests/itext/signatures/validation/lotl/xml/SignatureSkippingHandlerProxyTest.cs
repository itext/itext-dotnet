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
using System.IO;
using iText.Commons.Internal.Runtime;
using iText.Test;

namespace iText.Signatures.Validation.Lotl.Xml {
    [NUnit.Framework.Category("UnitTest")]
    public class SignatureSkippingHandlerProxyTest : ExtendedITextTest {
        private const String XMLDSIG_NAMESPACE = "http://www.w3.org/2000/09/xmldsig#";

        [NUnit.Framework.Test]
        public virtual void PrefixedSignatureIsSkippedTest() {
            String events = Process("<root><a>before</a>" + "<ds:Signature xmlns:ds=\"" + XMLDSIG_NAMESPACE + "\"><ds:Object><b>inside</b></ds:Object>"
                 + "</ds:Signature><c>after</c></root>");
            NUnit.Framework.Assert.AreEqual("<root><a>before</a><c>after</c></root>", events);
        }

        [NUnit.Framework.Test]
        public virtual void DefaultNamespaceSignatureIsSkippedTest() {
            String events = Process("<root><Signature xmlns=\"" + XMLDSIG_NAMESPACE + "\"><Object><b>inside</b></Object>"
                 + "</Signature><c>after</c></root>");
            NUnit.Framework.Assert.AreEqual("<root><c>after</c></root>", events);
        }

        [NUnit.Framework.Test]
        public virtual void UnusualPrefixSignatureIsSkippedTest() {
            String events = Process("<root><x:Signature xmlns:x=\"" + XMLDSIG_NAMESPACE + "\"><b>inside</b>" + "</x:Signature><c>after</c></root>"
                );
            NUnit.Framework.Assert.AreEqual("<root><c>after</c></root>", events);
        }

        [NUnit.Framework.Test]
        public virtual void NestedSignatureIsSkippedUntilOuterEndTest() {
            String events = Process("<root><ds:Signature xmlns:ds=\"" + XMLDSIG_NAMESPACE + "\"><ds:Object>" + "<ds:Signature><b>nested</b></ds:Signature><b>inside</b></ds:Object></ds:Signature>"
                 + "<c>after</c></root>");
            NUnit.Framework.Assert.AreEqual("<root><c>after</c></root>", events);
        }

        [NUnit.Framework.Test]
        public virtual void SignatureFromOtherNamespaceIsReportedTest() {
            // Such element is not removed by the enveloped-signature transform, so it is covered by the digest.
            String events = Process("<root><ds:Signature xmlns:ds=\"http://example.com/other\"><b>inside</b>" + "</ds:Signature></root>"
                );
            NUnit.Framework.Assert.AreEqual("<root><Signature><b>inside</b></Signature></root>", events);
        }

        [NUnit.Framework.Test]
        public virtual void UnprefixedSignatureWithoutNamespaceIsReportedTest() {
            String events = Process("<root><Signature><b>inside</b></Signature></root>");
            NUnit.Framework.Assert.AreEqual("<root><Signature><b>inside</b></Signature></root>", events);
        }

        private static String Process(String xml) {
            RecordingXmlHandler handler = new RecordingXmlHandler();
            new XmlSaxProcessor().Process(new MemoryStream(xml.GetBytes(System.Text.Encoding.UTF8)), new SignatureSkippingHandlerProxy
                (handler));
            return handler.GetEvents();
        }
    }
}
