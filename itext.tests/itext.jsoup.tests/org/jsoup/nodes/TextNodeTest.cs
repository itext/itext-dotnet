/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using Org.Jsoup;
using Org.Jsoup.Helper;
using Org.Jsoup.Internal;

namespace Org.Jsoup.Nodes {
    /// <summary>Test TextNodes</summary>
    /// <author>Jonathan Hedley, jonathan@hedley.net</author>
    public class TextNodeTest {
        [NUnit.Framework.Test]
        public virtual void TestBlank() {
            TextNode one = new TextNode("");
            TextNode two = new TextNode("     ");
            TextNode three = new TextNode("  \n\n   ");
            TextNode four = new TextNode("Hello");
            TextNode five = new TextNode("  \nHello ");
            NUnit.Framework.Assert.IsTrue(one.IsBlank());
            NUnit.Framework.Assert.IsTrue(two.IsBlank());
            NUnit.Framework.Assert.IsTrue(three.IsBlank());
            NUnit.Framework.Assert.IsFalse(four.IsBlank());
            NUnit.Framework.Assert.IsFalse(five.IsBlank());
        }

        [NUnit.Framework.Test]
        public virtual void TestTextBean() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One <span>two &amp;</span> three &amp;</p>");
            Element p = doc.Select("p").First();
            Element span = doc.Select("span").First();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("two &", span.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            TextNode spanText = (TextNode)span.ChildNode(0);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("two &", spanText.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            TextNode tn = (TextNode)p.ChildNode(2);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(" three &", tn.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            tn.Text(" POW!");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One <span>two &amp;</span> POW!", TextUtil.StripNewlines
                (p.Html()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            tn.Attr(tn.NodeName(), "kablam &");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("kablam &", tn.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One <span>two &amp;</span>kablam &amp;", TextUtil.StripNewlines
                (p.Html()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestSplitText() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div>Hello there</div>");
            Element div = doc.Select("div").First();
            TextNode tn = (TextNode)div.ChildNode(0);
            TextNode tail = tn.SplitText(6);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello ", tn.GetWholeText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("there", tail.GetWholeText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            tail.Text("there!");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello there!", div.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertSame(((Element)tn.Parent()), ((Element)tail.Parent()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestSplitAndEmbolden() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div>Hello there</div>");
            Element div = doc.Select("div").First();
            TextNode tn = (TextNode)div.ChildNode(0);
            TextNode tail = tn.SplitText(6);
            tail.Wrap("<b></b>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello <b>there</b>", div.Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestSplitTextValidation() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div>Hello there</div>");
            Element div = doc.ExpectFirst("div");
            TextNode tn = (TextNode)div.ChildNode(0);
            Exception ex = NUnit.Framework.Assert.Catch<ValidationException>(() => tn.SplitText(-5));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Split offset must be not be negative", ex.Message, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            ex = NUnit.Framework.Assert.Catch<ValidationException>(() => tn.SplitText(500));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Split offset must not be greater than current text length"
                , ex.Message, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestWithSupplementaryCharacter() {
            Document doc = Org.Jsoup.Jsoup.Parse(new String(SharpenRuntime.JavaCharacter.ToChars(135361)));
            TextNode t = doc.Body().TextNodes()[0];
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(new String(SharpenRuntime.JavaCharacter.ToChars(135361)
                ), SharpenRuntime.JavaString.Trim(t.OuterHtml()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestLeadNodesHaveNoChildren() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div>Hello there</div>");
            Element div = doc.Select("div").First();
            TextNode tn = (TextNode)div.ChildNode(0);
            IList<Node> nodes = tn.ChildNodes();
            NUnit.Framework.Assert.AreEqual(0, nodes.Count);
        }

        [NUnit.Framework.Test]
        public virtual void TestSpaceNormalise() {
            // https://github.com/jhy/jsoup/issues/1309
            String whole = "Two  spaces";
            String norm = "Two spaces";
            TextNode tn = new TextNode(whole);
            // there are 2 spaces between the words
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(whole, tn.GetWholeText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(norm, tn.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(norm, tn.OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(norm, tn.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element el = new Element("p");
            el.AppendChild(tn);
            // this used to change the context
            //tn.setParentNode(el); // set any parent
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(whole, tn.GetWholeText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(norm, tn.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(norm, tn.OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(norm, tn.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>" + norm + "</p>", el.OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(norm, el.Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(whole, el.WholeText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestClone() {
            // https://github.com/jhy/jsoup/issues/1176
            TextNode x = new TextNode("zzz");
            TextNode y = ((TextNode)x.Clone());
            SharpenRuntime.Testing.JavaAssertions.AssertNotSame(x, y, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(x.OuterHtml(), y.OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            y.Text("yyy");
            SharpenRuntime.Testing.JavaAssertions.AssertNotEquals(x.OuterHtml(), y.OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("zzz", x.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            x.Attributes();
            // already cloned so no impact
            y.Text("xxx");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("zzz", x.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("xxx", y.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestCloneAfterAttributesHit() {
            // https://github.com/jhy/jsoup/issues/1176
            TextNode x = new TextNode("zzz");
            x.Attributes();
            // moves content from leafnode value to attributes, which were missed in clone
            TextNode y = ((TextNode)x.Clone());
            y.Text("xxx");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("zzz", x.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("xxx", y.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestHasTextWhenIterating() {
            // https://github.com/jhy/jsoup/issues/1170
            Document doc = Org.Jsoup.Jsoup.Parse("<div>One <p>Two <p>Three");
            bool foundFirst = false;
            foreach (Element el in doc.GetAllElements()) {
                foreach (Node node in el.ChildNodes()) {
                    if (node is TextNode) {
                        TextNode textNode = (TextNode)node;
                        NUnit.Framework.Assert.IsFalse(StringUtil.IsBlank((String)textNode.Text()));
                        if (!foundFirst) {
                            foundFirst = true;
                            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One ", textNode.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                                , failure.InnerException));
                            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One ", textNode.GetWholeText(), failure => new NUnit.Framework.AssertionException(failure.Message
                                , failure.InnerException));
                        }
                    }
                }
            }
            NUnit.Framework.Assert.IsTrue(foundFirst);
        }

        [NUnit.Framework.Test]
        public virtual void CreateFromEncoded() {
            TextNode tn = TextNode.CreateFromEncoded("&lt;One&gt;");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<One>", tn.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NormaliseWhitespace() {
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(" One Two ", TextNode.NormaliseWhitespace("  One \n Two\n"
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void StripLeadingWhitespace() {
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One Two  ", TextNode.StripLeadingWhitespace("\n One Two  "
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        // Lead Node tests
        [NUnit.Framework.Test]
        public virtual void LeafNodeAttributes() {
            TextNode t = new TextNode("First");
            // will hit the !hasAttributes flow
            t.Attr(t.NodeName(), "One");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One", t.Attr(t.NodeName()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.IsFalse(t.HasAttributes());
            Org.Jsoup.Nodes.Attributes attr = t.Attributes();
            NUnit.Framework.Assert.AreEqual(1, attr.AsList().Count);
            // vivifies 'One' as an attribute
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One", attr.Get(t.NodeName()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            t.CoreValue("Two");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Two", t.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // arbitrary attributes
            NUnit.Framework.Assert.IsFalse(t.HasAttr("foo"));
            t.Attr("foo", "bar");
            NUnit.Framework.Assert.IsTrue(t.HasAttr("foo"));
            t.RemoveAttr("foo");
            NUnit.Framework.Assert.IsFalse(t.HasAttr("foo"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", t.BaseUri(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            t.Attr("href", "/foo.html");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", t.AbsUrl("href"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // cannot abs
            Element p = new Element("p");
            p.DoSetBaseUri("https://example.com/");
            p.AppendChild(t);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("https://example.com/foo.html", t.AbsUrl("href"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual(0, t.ChildNodeSize());
            SharpenRuntime.Testing.JavaAssertions.AssertSame(t, t.Empty(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual(0, t.EnsureChildNodes().Count);
            TextNode clone = ((TextNode)t.Clone());
            NUnit.Framework.Assert.IsTrue(t.HasSameValue(clone));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("/foo.html", clone.Attr("href"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Two", clone.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ParentElement() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>Text</p>");
            TextNode text = doc.SelectNodes<TextNode>("::text").First();
            NUnit.Framework.Assert.IsNotNull(text);
            Element p = ((Element)text.Parent());
            NUnit.Framework.Assert.IsNotNull(p);
            p = (Element)((Node)text).ParentElement();
            NUnit.Framework.Assert.IsNotNull(p);
        }
    }
}
