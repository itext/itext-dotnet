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
using System.Xml;
using iText.Kernel.Exceptions;

namespace iText.Signatures.Validation.Lotl.Xml {
    /// <summary>This class provides an autoport independent SAX processor for XML documents.</summary>
    public class XmlSaxProcessor {
        private const String XMLNS_NAMESPACE = "http://www.w3.org/2000/xmlns/";

        /// <summary>Processes the XML document from the given input stream using the provided handler.</summary>
        /// <param name="inputStream">the input stream containing the XML document</param>
        /// <param name="handler">the handler to process the XML elements</param>
        [System.ObsoleteAttribute(@"in favour of Process(System.IO.Stream, HandlerProxy). To keep the same behaviour pass new HandlerProxy(handler), to skip the unsigned content of the signature element pass new SignatureSkippingHandlerProxy(handler)."
            )]
        public virtual void Process(Stream inputStream, IDefaultXmlHandler handler) {
            Process(inputStream, new HandlerProxy(handler));
        }

        /// <summary>Processes the XML document from the given input stream using the provided handler.</summary>
        /// <remarks>
        /// Processes the XML document from the given input stream using the provided handler.
        /// <para />
        /// The reader is namespace aware: the handler receives the namespace URI and the local name of every element.
        /// Use
        /// <see cref="HandlerProxy"/>
        /// to forward the events to an
        /// <see cref="IDefaultXmlHandler"/>
        /// , or
        /// <see cref="SignatureSkippingHandlerProxy"/>
        /// to also skip the content of the
        /// <c>ds:Signature</c>
        /// element, which is not covered by an enveloped signature.
        /// </remarks>
        /// <param name="inputStream">the input stream containing the XML document</param>
        /// <param name="handler">the handler to process the XML elements</param>
        public virtual void Process(Stream inputStream, HandlerProxy handler) {
            XmlReaderSettings settings = new XmlReaderSettings();
            settings.Async = true;
            try {
                using (XmlReader reader = XmlReader.Create(inputStream, settings)) {
                    while (reader.Read()) {
                        switch (reader.NodeType) {
                            case XmlNodeType.Element:
                                String uri = reader.NamespaceURI;
                                String localName = reader.LocalName;
                                String qName = reader.Name;
                                // Read before moving to the attributes, which changes the current node.
                                bool isEmptyElement = reader.IsEmptyElement;
                                Dictionary<String, String> attributes = new Dictionary<String, String>();
                                if (reader.HasAttributes) {
                                    for (int i = 0; i < reader.AttributeCount; i++) {
                                        reader.MoveToAttribute(i);
                                        // Like a namespace aware SAX parser, namespace declarations are not reported
                                        // as attributes.
                                        if (!XMLNS_NAMESPACE.Equals(reader.NamespaceURI)) {
                                            attributes.Add(reader.Name, reader.Value);
                                        }
                                    }
                                    reader.MoveToElement();
                                }
                                handler.StartElement(uri, localName, qName, attributes);
                                // XmlReader reports <a/> as a single node, SAX reports a start and an end element.
                                if (isEmptyElement) {
                                    handler.EndElement(uri, localName, qName);
                                }
                                break;
                            case XmlNodeType.Text:
                            // Like a SAX parser, report CDATA sections as character data. Canonicalization replaces
                            // them with their text, so the signature doesn't tell them apart from plain text.
                            case XmlNodeType.CDATA:
                                String value = reader.Value;
                                handler.Characters(value.ToCharArray(0, value.Length), 0, value.Length);
                                break;
                            case XmlNodeType.EndElement:
                                handler.EndElement(reader.NamespaceURI, reader.LocalName, reader.Name);
                                break;
                            default:
                                break;
                        }
                    }
                }
            }
            catch (XmlException e) {
                throw new PdfException(e.Message);
            }
        }
    }
}
