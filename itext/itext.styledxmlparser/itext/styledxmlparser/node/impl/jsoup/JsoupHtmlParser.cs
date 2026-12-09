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
using Org.Jsoup.Nodes;
using Org.Jsoup.Parser;
using iText.Commons.Internal.Runtime;
using iText.Commons.Logs;
using iText.Commons.Utils;
using iText.Sharpen.Runtime;
using iText.StyledXmlParser;
using iText.StyledXmlParser.Node;
using iText.StyledXmlParser.Node.Impl.Jsoup.Node;

namespace iText.StyledXmlParser.Node.Impl.Jsoup {
    /// <summary>Class that uses JSoup to parse HTML.</summary>
    public class JsoupHtmlParser : IXmlParser {
        /// <summary>The logger.</summary>
        private static readonly LazyLogger LOGGER = new LazyLogger(typeof(JsoupHtmlParser));

        /* (non-Javadoc)
        * @see com.itextpdf.styledxmlparser.html.IXmlParser#parse(java.io.InputStream, java.lang.String)
        */
        public virtual IDocumentNode Parse(Stream htmlStream, String charset) {
            // Based on some brief investigations, it seems that Jsoup uses baseUri for resolving relative uri's into absolute
            // on user demand. We perform such resolving in ResourceResolver class, therefore it is not needed here.
            String baseUri = "";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            JavaPushbackInputStream pbHtmlStream = new JavaPushbackInputStream(htmlStream, 50);
            if (IsXml(pbHtmlStream, charset)) {
                // Workaround for https://github.com/jhy/jsoup/releases#release-jsoup-1.20.1 in case of xhtml or xht files.
                parser.TagSet().OnNewTag((tag) => tag.Set(Tag.SelfClose));
            }
            Document doc = Org.Jsoup.Jsoup.Parse(pbHtmlStream, (String)charset, baseUri, parser);
            INode result = WrapJsoupHierarchy(doc);
            if (result is IDocumentNode) {
                return (IDocumentNode)result;
            }
            else {
                throw new InvalidOperationException();
            }
        }

        /* (non-Javadoc)
        * @see com.itextpdf.styledxmlparser.html.IXmlParser#parse(java.lang.String)
        */
        public virtual IDocumentNode Parse(String html) {
            // Workaround for jsoup bug (which is fixed for input stream).
            String fixedHtml = html.Replace("\uFEFF", "");
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            if (IsXml(fixedHtml)) {
                // Workaround for https://github.com/jhy/jsoup/releases#release-jsoup-1.20.1 in case of xhtml or xht files.
                parser.TagSet().OnNewTag((tag) => tag.Set(Tag.SelfClose));
            }
            Document doc = Org.Jsoup.Jsoup.Parse(fixedHtml, parser);
            INode result = WrapJsoupHierarchy(doc);
            if (result is IDocumentNode) {
                return (IDocumentNode)result;
            }
            else {
                throw new InvalidOperationException();
            }
        }

        private static bool IsXml(JavaPushbackInputStream htmlStream, String charset) {
            byte[] headerBytes = new byte[50];
            int bytesRead;
            try {
                bytesRead = htmlStream.JRead(headerBytes);
            }
            catch (System.IO.IOException) {
                return false;
            }
            System.Text.Encoding headerCharset = charset != null ? EncodingUtil.GetEncoding(charset) : System.Text.Encoding
                .UTF8;
            String header = iText.Commons.Utils.JavaUtil.GetStringForBytes(headerBytes, 0, Math.Max(bytesRead, 0), headerCharset
                ).Trim();
            bool isXml = IsXml(header);
            try {
                if (bytesRead > 0) {
                    htmlStream.Unread(headerBytes, 0, bytesRead);
                }
            }
            catch (System.IO.IOException e) {
                throw new Exception(e.ToString(), e);
            }
            return isXml;
        }

        private static bool IsXml(String header) {
            return header.StartsWith("<?xml") || header.StartsWith("<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML");
        }

        /// <summary>
        /// Wraps JSoup nodes into pdfHTML
        /// <see cref="iText.StyledXmlParser.Node.INode"/>
        /// classes.
        /// </summary>
        /// <param name="jsoupNode">the JSoup node instance</param>
        /// <returns>
        /// the
        /// <see cref="iText.StyledXmlParser.Node.INode"/>
        /// instance
        /// </returns>
        private INode WrapJsoupHierarchy(Org.Jsoup.Nodes.Node jsoupNode) {
            INode resultNode = null;
            if (jsoupNode is Document) {
                resultNode = new JsoupDocumentNode((Document)jsoupNode);
            }
            else {
                if (jsoupNode is TextNode) {
                    resultNode = new JsoupTextNode((TextNode)jsoupNode);
                }
                else {
                    if (jsoupNode is Org.Jsoup.Nodes.Element) {
                        resultNode = new JsoupElementNode((Org.Jsoup.Nodes.Element)jsoupNode);
                    }
                    else {
                        if (jsoupNode is DataNode) {
                            resultNode = new JsoupDataNode((DataNode)jsoupNode);
                        }
                        else {
                            if (jsoupNode is DocumentType) {
                                resultNode = new JsoupDocumentTypeNode((DocumentType)jsoupNode);
                            }
                            else {
                                if (jsoupNode is Comment) {
                                }
                                else {
                                    LOGGER.Error(() => MessageFormatUtil.Format("Could not map node type: {0}", jsoupNode.GetType()));
                                }
                            }
                        }
                    }
                }
            }
            foreach (Org.Jsoup.Nodes.Node node in jsoupNode.ChildNodes()) {
                INode childNode = WrapJsoupHierarchy(node);
                if (childNode != null) {
                    resultNode.AddChild(childNode);
                }
            }
            return resultNode;
        }
    }
}
