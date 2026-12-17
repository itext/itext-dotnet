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
    public class HandlerProxyTest : ExtendedITextTest {
        [NUnit.Framework.Test]
        public virtual void AllEventsAreForwardedTest() {
            String events = Process("<root><a id=\"1\" xml:lang=\"en\">text</a><b/></root>");
            NUnit.Framework.Assert.AreEqual("<root><a id=\"1\" xml:lang=\"en\">text</a><b></b></root>", events);
        }

        [NUnit.Framework.Test]
        public virtual void SignatureContentIsForwardedTest() {
            String events = Process("<root><ds:Signature xmlns:ds=\"http://www.w3.org/2000/09/xmldsig#\">" + "<ds:Object><b>inside</b></ds:Object></ds:Signature><c>after</c></root>"
                );
            NUnit.Framework.Assert.AreEqual("<root><Signature><Object><b>inside</b></Object></Signature><c>after</c></root>"
                , events);
        }

        private static String Process(String xml) {
            RecordingXmlHandler handler = new RecordingXmlHandler();
            new XmlSaxProcessor().Process(new MemoryStream(xml.GetBytes(System.Text.Encoding.UTF8)), new HandlerProxy(
                handler));
            return handler.GetEvents();
        }
    }
}
