/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Text;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Nodes {
    [NUnit.Framework.Category("UnitTest")]
    public class NodeIteratorTest {
//\cond DO_NOT_DOCUMENT
        internal String html = "<div id=1><p>One<p>Two</div><div id=2><p>Three<p>Four</div>";
//\endcond

        [NUnit.Framework.Test]
        public virtual void CanIterateNodes() {
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            NodeIterator<Node> it = Org.Jsoup.Nodes.NodeIterator<Org.Jsoup.Nodes.Node>.From(doc);
            AssertIterates(it, "#root;html;head;body;div#1;p;One;p;Two;div#2;p;Three;p;Four;");
            NUnit.Framework.Assert.IsFalse(it.HasNext());
            bool threw = false;
            try {
                it.Next();
            }
            catch (NullReferenceException) {
                threw = true;
            }
            NUnit.Framework.Assert.IsTrue(threw);
        }

        [NUnit.Framework.Test]
        public virtual void HasNextIsPure() {
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            NodeIterator<Node> it = Org.Jsoup.Nodes.NodeIterator<Org.Jsoup.Nodes.Node>.From(doc);
            NUnit.Framework.Assert.IsTrue(it.HasNext());
            NUnit.Framework.Assert.IsTrue(it.HasNext());
            AssertIterates(it, "#root;html;head;body;div#1;p;One;p;Two;div#2;p;Three;p;Four;");
            NUnit.Framework.Assert.IsFalse(it.HasNext());
        }

        [NUnit.Framework.Test]
        public virtual void IterateSubTree() {
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element div1 = doc.ExpectFirst("div#1");
            NodeIterator<Node> it = Org.Jsoup.Nodes.NodeIterator<Org.Jsoup.Nodes.Node>.From(div1);
            AssertIterates(it, "div#1;p;One;p;Two;");
            NUnit.Framework.Assert.IsFalse(it.HasNext());
            Element div2 = doc.ExpectFirst("div#2");
            NodeIterator<Node> it2 = Org.Jsoup.Nodes.NodeIterator<Org.Jsoup.Nodes.Node>.From(div2);
            AssertIterates(it2, "div#2;p;Three;p;Four;");
            NUnit.Framework.Assert.IsFalse(it2.HasNext());
        }

        [NUnit.Framework.Test]
        public virtual void CanRestart() {
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            NodeIterator<Node> it = Org.Jsoup.Nodes.NodeIterator<Org.Jsoup.Nodes.Node>.From(doc);
            AssertIterates(it, "#root;html;head;body;div#1;p;One;p;Two;div#2;p;Three;p;Four;");
            it.Restart(doc.ExpectFirst("div#2"));
            AssertIterates(it, "div#2;p;Three;p;Four;");
        }

        [NUnit.Framework.Test]
        public virtual void CanIterateJustOneSibling() {
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element p2 = doc.ExpectFirst("p:contains(Two)");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", p2.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NodeIterator<Node> it = Org.Jsoup.Nodes.NodeIterator<Org.Jsoup.Nodes.Node>.From(p2);
            AssertIterates(it, "p;Two;");
            NodeIterator<Element> elIt = new NodeIterator<Element>(p2, typeof(Element));
            Element found = elIt.Next();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(p2, found, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsFalse(elIt.HasNext());
        }

        [NUnit.Framework.Test]
        public virtual void CanIterateFirstEmptySibling() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p id=1></p><p id=2>.</p><p id=3>..</p>");
            Element p1 = doc.ExpectFirst("p#1");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", p1.OwnText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NodeIterator<Node> it = Org.Jsoup.Nodes.NodeIterator<Org.Jsoup.Nodes.Node>.From(p1);
            NUnit.Framework.Assert.IsTrue(it.HasNext());
            Node node = it.Next();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(p1, node, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsFalse(it.HasNext());
        }

        [NUnit.Framework.Test]
        public virtual void CanRemoveViaIterator() {
            String html = "<div id=out1><div id=1><p>One<p>Two</div><div id=2><p>Three<p>Four</div></div><div id=out2>Out2";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            NodeIterator<Node> it = Org.Jsoup.Nodes.NodeIterator<Org.Jsoup.Nodes.Node>.From(doc);
            StringBuilder seen = new StringBuilder();
            while (it.HasNext()) {
                Node node = it.Next();
                if (node.Attr("id").Equals("1")) {
                    it.Remove();
                }
                TrackSeen(node, seen);
            }
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#root;html;head;body;div#out1;div#1;div#2;p;Three;p;Four;div#out2;Out2;"
                , seen.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            AssertContents(doc, "#root;html;head;body;div#out1;div#2;p;Three;p;Four;div#out2;Out2;");
            it = Org.Jsoup.Nodes.NodeIterator<Org.Jsoup.Nodes.Node>.From(doc);
            seen = new StringBuilder();
            while (it.HasNext()) {
                Node node = it.Next();
                if (node.Attr("id").Equals("2")) {
                    it.Remove();
                }
                TrackSeen(node, seen);
            }
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#root;html;head;body;div#out1;div#2;div#out2;Out2;"
                , seen.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            AssertContents(doc, "#root;html;head;body;div#out1;div#out2;Out2;");
        }

        [NUnit.Framework.Test]
        public virtual void CanRemoveViaNode() {
            String html = "<div id=out1><div id=1><p>One<p>Two</div><div id=2><p>Three<p>Four</div></div><div id=out2>Out2";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            NodeIterator<Node> it = Org.Jsoup.Nodes.NodeIterator<Org.Jsoup.Nodes.Node>.From(doc);
            StringBuilder seen = new StringBuilder();
            while (it.HasNext()) {
                Node node = it.Next();
                if (node.Attr("id").Equals("1")) {
                    node.Remove();
                }
                TrackSeen(node, seen);
            }
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#root;html;head;body;div#out1;div#1;div#2;p;Three;p;Four;div#out2;Out2;"
                , seen.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            AssertContents(doc, "#root;html;head;body;div#out1;div#2;p;Three;p;Four;div#out2;Out2;");
            it = Org.Jsoup.Nodes.NodeIterator<Org.Jsoup.Nodes.Node>.From(doc);
            seen = new StringBuilder();
            while (it.HasNext()) {
                Node node = it.Next();
                if (node.Attr("id").Equals("2")) {
                    node.Remove();
                }
                TrackSeen(node, seen);
            }
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#root;html;head;body;div#out1;div#2;div#out2;Out2;"
                , seen.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            AssertContents(doc, "#root;html;head;body;div#out1;div#out2;Out2;");
        }

        [NUnit.Framework.Test]
        public virtual void CanReplace() {
            String html = "<div id=out1><div id=1><p>One<p>Two</div><div id=2><p>Three<p>Four</div></div><div id=out2>Out2";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            NodeIterator<Node> it = Org.Jsoup.Nodes.NodeIterator<Org.Jsoup.Nodes.Node>.From(doc);
            StringBuilder seen = new StringBuilder();
            while (it.HasNext()) {
                Node node = it.Next();
                TrackSeen(node, seen);
                if (node.Attr("id").Equals("1")) {
                    node.ReplaceWith(new Element("span").Text("Foo"));
                }
            }
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#root;html;head;body;div#out1;div#1;span;Foo;div#2;p;Three;p;Four;div#out2;Out2;"
                , seen.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            // ^^ we don't see <p>One, do see the replaced in <span>, and the subsequent nodes
            AssertContents(doc, "#root;html;head;body;div#out1;span;Foo;div#2;p;Three;p;Four;div#out2;Out2;");
            it = Org.Jsoup.Nodes.NodeIterator<Org.Jsoup.Nodes.Node>.From(doc);
            seen = new StringBuilder();
            while (it.HasNext()) {
                Node node = it.Next();
                TrackSeen(node, seen);
                if (node.Attr("id").Equals("2")) {
                    node.ReplaceWith(new Element("span").Text("Bar"));
                }
            }
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#root;html;head;body;div#out1;span;Foo;div#2;span;Bar;div#out2;Out2;"
                , seen.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            AssertContents(doc, "#root;html;head;body;div#out1;span;Foo;span;Bar;div#out2;Out2;");
        }

        [NUnit.Framework.Test]
        public virtual void CanWrap() {
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            NodeIterator<Node> it = Org.Jsoup.Nodes.NodeIterator<Org.Jsoup.Nodes.Node>.From(doc);
            bool sawInner = false;
            while (it.HasNext()) {
                Node node = it.Next();
                if (node.Attr("id").Equals("1")) {
                    node.Wrap("<div id=outer>");
                }
                if (node is TextNode && ((TextNode)node).Text().Equals("One")) {
                    sawInner = true;
                }
            }
            AssertContents(doc, "#root;html;head;body;div#outer;div#1;p;One;p;Two;div#2;p;Three;p;Four;");
            NUnit.Framework.Assert.IsTrue(sawInner);
        }

        [NUnit.Framework.Test]
        public virtual void CanFilterForElements() {
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            NodeIterator<Element> it = new NodeIterator<Element>(doc, typeof(Element));
            StringBuilder seen = new StringBuilder();
            while (it.HasNext()) {
                Element el = it.Next();
                NUnit.Framework.Assert.IsNotNull(el);
                TrackSeen(el, seen);
            }
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#root;html;head;body;div#1;p;p;div#2;p;p;", seen
                .ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void CanFilterForTextNodes() {
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            NodeIterator<TextNode> it = new NodeIterator<TextNode>(doc, typeof(TextNode));
            StringBuilder seen = new StringBuilder();
            while (it.HasNext()) {
                TextNode text = it.Next();
                NUnit.Framework.Assert.IsNotNull(text);
                TrackSeen(text, seen);
            }
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One;Two;Three;Four;", seen.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            AssertContents(doc, "#root;html;head;body;div#1;p;One;p;Two;div#2;p;Three;p;Four;");
        }

        [NUnit.Framework.Test]
        public virtual void CanModifyFilteredElements() {
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            NodeIterator<Element> it = new NodeIterator<Element>(doc, typeof(Element));
            StringBuilder seen = new StringBuilder();
            while (it.HasNext()) {
                Element el = it.Next();
                if (!String.IsNullOrEmpty(el.OwnText())) {
                    el.Text(el.OwnText() + "++");
                }
                TrackSeen(el, seen);
            }
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#root;html;head;body;div#1;p;p;div#2;p;p;", seen
                .ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            AssertContents(doc, "#root;html;head;body;div#1;p;One++;p;Two++;div#2;p;Three++;p;Four++;");
        }

//\cond DO_NOT_DOCUMENT
        internal static void AssertIterates<T>(JavaIterator<T> it, String expected)
            where T : Node {
            Node previous = null;
            StringBuilder actual = new StringBuilder();
            while (it.HasNext()) {
                Node node = it.Next();
                NUnit.Framework.Assert.IsNotNull(node);
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotSame(previous, node, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
                TrackSeen(node, actual);
                previous = node;
            }
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expected, actual.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static void AssertContents(Element el, String expected) {
            NodeIterator<Node> it = Org.Jsoup.Nodes.NodeIterator<Org.Jsoup.Nodes.Node>.From(el);
            AssertIterates(it, expected);
        }
//\endcond

        public static void TrackSeen(Node node, StringBuilder actual) {
            if (node is Element) {
                Element el = (Element)node;
                actual.Append(el.TagName());
                if (el.HasAttr("id")) {
                    actual.Append("#").Append(el.Id());
                }
            }
            else {
                if (node is TextNode) {
                    actual.Append(((TextNode)node).Text());
                }
                else {
                    actual.Append(node.NodeName());
                }
            }
            actual.Append(";");
        }
    }
}
