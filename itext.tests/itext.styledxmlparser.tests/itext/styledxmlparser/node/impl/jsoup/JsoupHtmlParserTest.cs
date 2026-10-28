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
using System.Linq;
using iText.Commons.Internal.Runtime;
using iText.Commons.Utils;
using iText.StyledXmlParser.Node;
using iText.Test;

namespace iText.StyledXmlParser.Node.Impl.Jsoup {
    [NUnit.Framework.Category("UnitTest")]
    public class JsoupHtmlParserTest : ExtendedITextTest {
        [NUnit.Framework.Test]
        public virtual void ParseSelfClosingNonVoidTagsAsSiblings() {
            String html = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" + "<div class=\"flexbox\"><div class=\"a\"></div><div class=\"b\"/></div>"
                 + "<div class=\"flexbox\"><div class=\"a\"/><div class=\"c\"/></div>";
            IDocumentNode documentNode = new JsoupHtmlParser().Parse(html);
            IList<IElementNode> flexboxes = FindElements(documentNode, "div");
            flexboxes.RemoveIf((element) => !"flexbox".Equals(element.GetAttribute("class")));
            NUnit.Framework.Assert.AreEqual(2, flexboxes.Count);
            foreach (IElementNode flexbox in flexboxes) {
                long directDivChildren = flexbox.ChildNodes().Where((node) => node is IElementNode).Select((node) => (IElementNode
                    )node).Where((node) => "div".Equals(node.Name())).Count();
                NUnit.Framework.Assert.AreEqual(2, directDivChildren, "All flex item divs must remain siblings: " + flexbox
                    .GetAttribute("class"));
            }
        }

        [NUnit.Framework.Test]
        public virtual void ParseSelfClosingFieldsetAsSibling() {
            String html = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" + "<div class=\"flexbox\"><fieldset style=\"flex: 5\"/><fieldset style=\"flex: 3\"/></div>";
            IDocumentNode documentNode = new JsoupHtmlParser().Parse(html);
            IElementNode flexbox = FindElements(documentNode, "div").Where((element) => "flexbox".Equals(element.GetAttribute
                ("class"))).First();
            long fieldsetChildren = flexbox.ChildNodes().Where((node) => node is IElementNode).Select((node) => (IElementNode
                )node).Where((node) => "fieldset".Equals(node.Name())).Count();
            NUnit.Framework.Assert.AreEqual(2, fieldsetChildren, "All fieldset flex items must remain siblings inside the flex container"
                );
        }

        [NUnit.Framework.Test]
        public virtual void ParseSelfClosingFieldsetAfterComment() {
            String html = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" + "<!-- B) Text and a fieldset (ensure they aren't merged into one flex item) -->"
                 + "<div class=\"flexbox\">some words <fieldset/> </div>" + "<!-- C) Two fieldset elements -->" + "<div class=\"flexbox\"><fieldset style=\"flex: 5\"/><fieldset style=\"flex: 3\"/></div>";
            IDocumentNode documentNode = new JsoupHtmlParser().Parse(html);
            IList<IElementNode> flexboxes = FindElements(documentNode, "div");
            flexboxes.RemoveIf((element) => !"flexbox".Equals(element.GetAttribute("class")));
            NUnit.Framework.Assert.AreEqual(2, flexboxes.Count);
            foreach (IElementNode flexbox in flexboxes) {
                long fieldsetChildren = flexbox.ChildNodes().Where((node) => node is IElementNode).Select((node) => (IElementNode
                    )node).Where((node) => "fieldset".Equals(node.Name())).Count();
                if (flexbox.ChildNodes().Any((node) => node is IElementNode && "fieldset".Equals(((IElementNode)node).Name
                    ()))) {
                    NUnit.Framework.Assert.IsTrue(fieldsetChildren >= 1, "Fieldset children should remain direct flex items after comments"
                        );
                }
            }
            NUnit.Framework.Assert.AreEqual(1, flexboxes[0].ChildNodes().Where((node) => node is IElementNode).Select(
                (node) => (IElementNode)node).Where((node) => "fieldset".Equals(node.Name())).Count());
            NUnit.Framework.Assert.AreEqual(2, flexboxes[1].ChildNodes().Where((node) => node is IElementNode).Select(
                (node) => (IElementNode)node).Where((node) => "fieldset".Equals(node.Name())).Count());
        }

        [NUnit.Framework.Test]
        public virtual void NormalizeSelfClosingHtmlTagsSkipsRawTextNodes() {
            String html = "<html><head><style>abc <tag/> def</style><title>Title</title></head><body>x</body></html>";
            IDocumentNode documentNode = new JsoupHtmlParser().Parse(html);
            IElementNode title = FindElements(documentNode, "title")[0];
            NUnit.Framework.Assert.AreEqual("head", ((IElementNode)title.ParentNode()).Name(), "Metadata should remain in the document head even when raw-text CSS contains tag-like content"
                );
        }

        [NUnit.Framework.Test]
        public virtual void ParseHtmlWithUtf8BomKeepsHeadMetadata() {
            String html = "\uFEFF<!DOCTYPE html PUBLIC \"-//W3C//DTD//XHTML 1.0 Strict//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd\">"
                 + "<html xmlns=\"http://www.w3.org/1999/xhtml\"><head><title>Title</title><meta name=\"test\" content=\"v\" /></head>"
                 + "<body><p>ok</p></body></html>";
            IDocumentNode documentNode = new JsoupHtmlParser().Parse(html);
            IList<IElementNode> titles = FindElements(documentNode, "title");
            NUnit.Framework.Assert.IsFalse(titles.IsEmpty(), "Document title should be present");
            NUnit.Framework.Assert.AreEqual("head", ((IElementNode)titles[0].ParentNode()).Name(), "BOM should not push document metadata into the body"
                );
        }

        [NUnit.Framework.Test]
        public virtual void ParseInputStreamWithUtf8BomKeepsHeadMetadata() {
            String html = "\uFEFF<!DOCTYPE html PUBLIC \"-//W3C//DTD//XHTML 1.0 Strict//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd\">"
                 + "<html xmlns=\"http://www.w3.org/1999/xhtml\"><head><title>Title</title><meta name=\"test\" content=\"v\" /></head>"
                 + "<body><p>ok</p></body></html>";
            IDocumentNode documentNode = new JsoupHtmlParser().Parse(new MemoryStream(html.GetBytes(System.Text.Encoding
                .UTF8)), null);
            IList<IElementNode> titles = FindElements(documentNode, "title");
            NUnit.Framework.Assert.IsFalse(titles.IsEmpty(), "Document title should be present");
            NUnit.Framework.Assert.AreEqual("head", ((IElementNode)titles[0].ParentNode()).Name(), "BOM should not push document metadata into the body in InputStream parsing mode"
                );
        }

        [NUnit.Framework.Test]
        public virtual void ParseSvgWithIncorrectXmlStructureKeepsShapesAsSiblings() {
            // rect tag is not closed, so the following line tag is swallowed as rect attributes
            String svg = "<?xml version=\"1.0\" standalone=\"no\"?>" + "<!DOCTYPE svg PUBLIC \"-//W3C//DTD SVG 1.1//EN\" \"http://www.w3.org/Graphics/SVG/1.1/DTD/svg11.dtd\">"
                 + "<svg width=\"500\" height=\"400\" xmlns=\"http://www.w3.org/2000/svg\" version=\"1.1\">\n" + 
                        // This rect tag is not closed, so the following line tag is swallowed as rect attributes.
                        "<rect width=\"500\" height=\"400\" fill=\"none\" stroke=\"black\"\n" + "<line x1=\"0\" y1=\"0\" x2=\"20\" y2=\"135\" stroke=\"black\"/>\n"
                 + "<circle cx=\"20\" cy=\"135\" r=\"5\" fill=\"none\" stroke=\"black\"/>\n" + "<text x=\"20\" y=\"135\"  font-size=\"35\">\n"
                 + "    Hello world\n" + "</text>\n" + "</svg>";
            IDocumentNode documentNode = new JsoupHtmlParser().Parse(svg);
            IList<IElementNode> svgElements = FindElements(documentNode, "svg");
            NUnit.Framework.Assert.AreEqual(1, svgElements.Count);
            IList<String> svgChildren = new List<String>();
            foreach (INode child in svgElements[0].ChildNodes()) {
                if (child is IElementNode) {
                    svgChildren.Add(((IElementNode)child).Name());
                }
            }
            NUnit.Framework.Assert.AreEqual(JavaUtil.ArraysAsList("rect", "circle", "text"), svgChildren, "Shapes after the malformed rect must remain direct children of svg"
                );
            NUnit.Framework.Assert.IsTrue(FindElements(documentNode, "line").IsEmpty(), "Line tag inside unclosed rect tag must not be parsed as an element"
                );
            IElementNode rect = FindElements(documentNode, "rect")[0];
            NUnit.Framework.Assert.AreEqual("500", rect.GetAttribute("width"));
            NUnit.Framework.Assert.IsTrue(rect.ChildNodes().IsEmpty(), "Malformed rect must not contain child nodes");
            IElementNode text = FindElements(documentNode, "text")[0];
            NUnit.Framework.Assert.AreEqual("35", text.GetAttribute("font-size"));
            NUnit.Framework.Assert.AreEqual(1, text.ChildNodes().Count);
            NUnit.Framework.Assert.AreEqual("Hello world", ((ITextNode)text.ChildNodes()[0]).WholeText().Trim());
        }

        [NUnit.Framework.Test]
        public virtual void ParseInputStreamPlainHtml() {
            String html = "<html><head><title>Test</title></head><body><p>Hello</p></body></html>";
            IDocumentNode documentNode = new JsoupHtmlParser().Parse(new MemoryStream(html.GetBytes(System.Text.Encoding
                .UTF8)), "UTF-8");
            IList<IElementNode> titles = FindElements(documentNode, "title");
            NUnit.Framework.Assert.IsFalse(titles.IsEmpty());
            NUnit.Framework.Assert.AreEqual("head", ((IElementNode)titles[0].ParentNode()).Name());
            IList<IElementNode> paragraphs = FindElements(documentNode, "p");
            NUnit.Framework.Assert.IsFalse(paragraphs.IsEmpty());
            NUnit.Framework.Assert.AreEqual("Hello", ((ITextNode)paragraphs[0].ChildNodes()[0]).WholeText());
        }

        [NUnit.Framework.Test]
        public virtual void ParseInputStreamWithNullCharset() {
            String html = "<html><head><title>Test</title></head><body><p>Hello</p></body></html>";
            IDocumentNode documentNode = new JsoupHtmlParser().Parse(new MemoryStream(html.GetBytes(System.Text.Encoding
                .UTF8)), null);
            IList<IElementNode> titles = FindElements(documentNode, "title");
            NUnit.Framework.Assert.IsFalse(titles.IsEmpty());
            NUnit.Framework.Assert.AreEqual("head", ((IElementNode)titles[0].ParentNode()).Name());
        }

        [NUnit.Framework.Test]
        public virtual void ParseInputStreamXhtmlSelfClosingNonVoidTagsAsSiblings() {
            String html = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" + "<div class=\"flexbox\"><div class=\"a\"></div><div class=\"b\"/></div>"
                 + "<div class=\"flexbox\"><div class=\"a\"/><div class=\"c\"/></div>";
            IDocumentNode documentNode = new JsoupHtmlParser().Parse(new MemoryStream(html.GetBytes(System.Text.Encoding
                .UTF8)), "UTF-8");
            IList<IElementNode> flexboxes = FindElements(documentNode, "div");
            flexboxes.RemoveIf((element) => !"flexbox".Equals(element.GetAttribute("class")));
            NUnit.Framework.Assert.AreEqual(2, flexboxes.Count);
            foreach (IElementNode flexbox in flexboxes) {
                long directDivChildren = flexbox.ChildNodes().Where((node) => node is IElementNode).Select((node) => (IElementNode
                    )node).Where((node) => "div".Equals(node.Name())).Count();
                NUnit.Framework.Assert.AreEqual(2, directDivChildren, "All flex item divs must remain siblings: " + flexbox
                    .GetAttribute("class"));
            }
        }

        [NUnit.Framework.Test]
        public virtual void ParseInputStreamXhtmlSelfClosingFieldsetAsSibling() {
            String html = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" + "<div class=\"flexbox\"><fieldset style=\"flex: 5\"/><fieldset style=\"flex: 3\"/></div>";
            IDocumentNode documentNode = new JsoupHtmlParser().Parse(new MemoryStream(html.GetBytes(System.Text.Encoding
                .UTF8)), "UTF-8");
            IElementNode flexbox = FindElements(documentNode, "div").Where((element) => "flexbox".Equals(element.GetAttribute
                ("class"))).First();
            long fieldsetChildren = flexbox.ChildNodes().Where((node) => node is IElementNode).Select((node) => (IElementNode
                )node).Where((node) => "fieldset".Equals(node.Name())).Count();
            NUnit.Framework.Assert.AreEqual(2, fieldsetChildren, "All fieldset flex items must remain siblings inside the flex container"
                );
        }

        [NUnit.Framework.Test]
        public virtual void ParseInputStreamXhtmlDoctype() {
            String html = "<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Strict//EN\" " + "\"http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd\">"
                 + "<html xmlns=\"http://www.w3.org/1999/xhtml\"><head><title>Title</title></head>" + "<body><p>ok</p></body></html>";
            IDocumentNode documentNode = new JsoupHtmlParser().Parse(new MemoryStream(html.GetBytes(System.Text.Encoding
                .UTF8)), "UTF-8");
            IList<IElementNode> titles = FindElements(documentNode, "title");
            NUnit.Framework.Assert.IsFalse(titles.IsEmpty(), "Document title should be present");
            NUnit.Framework.Assert.AreEqual("head", ((IElementNode)titles[0].ParentNode()).Name(), "Title must remain in document head for XHTML doctype"
                );
        }

        [NUnit.Framework.Test]
        public virtual void ParseInputStreamSkipsRawTextNodes() {
            String html = "<html><head><style>abc <tag/> def</style><title>Title</title></head><body>x</body></html>";
            IDocumentNode documentNode = new JsoupHtmlParser().Parse(new MemoryStream(html.GetBytes(System.Text.Encoding
                .UTF8)), "UTF-8");
            IElementNode title = FindElements(documentNode, "title")[0];
            NUnit.Framework.Assert.AreEqual("head", ((IElementNode)title.ParentNode()).Name(), "Metadata should remain in the document head even when raw-text CSS contains tag-like content"
                );
        }

        private static IList<IElementNode> FindElements(INode node, String tagName) {
            IList<IElementNode> result = new List<IElementNode>();
            if (node is IElementNode && tagName.Equals(((IElementNode)node).Name())) {
                result.Add((IElementNode)node);
            }
            foreach (INode child in node.ChildNodes()) {
                result.AddAll(FindElements(child, tagName));
            }
            return result;
        }
    }
}
