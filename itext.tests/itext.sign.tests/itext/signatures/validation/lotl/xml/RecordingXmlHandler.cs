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
using System.Text;

namespace iText.Signatures.Validation.Lotl.Xml {
//\cond DO_NOT_DOCUMENT
    /// <summary>
    /// Test
    /// <see cref="IDefaultXmlHandler"/>
    /// which records the received events as a string:
    /// <c>&lt;name attr="value"&gt;</c>
    /// for
    /// a start element,
    /// <c>&lt;/name&gt;</c>
    /// for an end element and the text for character data.
    /// </summary>
    internal sealed class RecordingXmlHandler : IDefaultXmlHandler {
        private readonly StringBuilder events = new StringBuilder();

        public void StartElement(String uri, String localName, String qName, Dictionary<String, String> attributes
            ) {
            events.Append('<').Append(localName);
            foreach (KeyValuePair<String, String> attribute in new SortedDictionary<String, String>(attributes)) {
                events.Append(' ').Append(attribute.Key).Append("=\"").Append(attribute.Value).Append('"');
            }
            events.Append('>');
        }

        public void EndElement(String uri, String localName, String qName) {
            events.Append("</").Append(localName).Append('>');
        }

        public void Characters(char[] ch, int start, int length) {
            events.Append(ch, start, length);
        }

//\cond DO_NOT_DOCUMENT
        internal String GetEvents() {
            return events.ToString();
        }
//\endcond
    }
//\endcond
}
