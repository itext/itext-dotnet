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
using System.Text;
using iText.Commons.Internal.Runtime;
using iText.Kernel.Exceptions;
using iText.Test;

namespace iText.Signatures.Validation.Lotl.Xml {
    [NUnit.Framework.Category("UnitTest")]
    public class XmlSaxProcessorTest : ExtendedITextTest {
        private const String SIGNED_XML = "<root><ds:Signature xmlns:ds=\"http://www.w3.org/2000/09/xmldsig#\">" +
             "<b>inside</b></ds:Signature><c>after</c></root>";

        [NUnit.Framework.Test]
        public virtual void SaxHandlerReceivesNamespaceAwareEventsTest() {
            StringBuilder events = new StringBuilder();
            new XmlSaxProcessor().Process(ToStream(SIGNED_XML), new _HandlerProxy_45(events));
            NUnit.Framework.Assert.AreEqual("{}root;{http://www.w3.org/2000/09/xmldsig#}Signature;{}b;{}c;", events.ToString
                ());
        }

        private sealed class _HandlerProxy_45 : HandlerProxy {
            public _HandlerProxy_45(StringBuilder events)
                : base(new RecordingXmlHandler()) {
                this.events = events;
            }

            public override void StartElement(String uri, String localName, String qName, Dictionary<String, String>
                 attributes) {
                events.Append('{').Append(uri).Append('}').Append(localName).Append(';');
            }

            private readonly StringBuilder events;
        }

        [NUnit.Framework.Test]
        public virtual void DeprecatedProcessForwardsSignatureContentTest() {
            RecordingXmlHandler handler = new RecordingXmlHandler();
            new XmlSaxProcessor().Process(ToStream(SIGNED_XML), handler);
            NUnit.Framework.Assert.AreEqual("<root><Signature><b>inside</b></Signature><c>after</c></root>", handler.GetEvents
                ());
        }

        [NUnit.Framework.Test]
        public virtual void CdataIsReportedAsCharactersTest() {
            // Canonicalization replaces CDATA sections with their text, so they are covered by the signature like text.
            RecordingXmlHandler handler = new RecordingXmlHandler();
            new XmlSaxProcessor().Process(ToStream("<root><a>plain <![CDATA[cdata]]> plain</a><b><![CDATA[only]]></b>"
                 + "</root>"), new HandlerProxy(handler));
            NUnit.Framework.Assert.AreEqual("<root><a>plain cdata plain</a><b>only</b></root>", handler.GetEvents());
        }

        [NUnit.Framework.Test]
        public virtual void MalformedXmlThrowsPdfExceptionTest() {
            NUnit.Framework.Assert.Catch<PdfException>(() => new XmlSaxProcessor().Process(ToStream("<root><a></root>"
                ), new HandlerProxy(new RecordingXmlHandler())));
        }

        private static Stream ToStream(String xml) {
            return new MemoryStream(xml.GetBytes(System.Text.Encoding.UTF8));
        }
    }
}
