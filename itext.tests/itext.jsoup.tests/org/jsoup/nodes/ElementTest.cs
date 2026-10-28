/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Org.Jsoup;
using Org.Jsoup.Helper;
using Org.Jsoup.Internal;
using Org.Jsoup.Parser;
using Org.Jsoup.Select;
using SharpenRuntime;

namespace Org.Jsoup.Nodes {
    /// <summary>Tests for Element (DOM stuff mostly).</summary>
    /// <author>Jonathan Hedley</author>
    public class ElementTest {
        private readonly String reference = "<div id=div1><p>Hello</p><p>Another <b>element</b></p><div id=div2><img src=foo.png></div></div>";

        private static void ValidateScriptContents(String src, Element el) {
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", el.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // it's not text
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", el.OwnText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", el.WholeText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(src, el.Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(src, el.Data(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        private static void ValidateXmlScriptContents(Element el) {
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("var foo = 5 < 2; var bar = 1 && 2;", el.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("var foo = 5 < 2; var bar = 1 && 2;", el.OwnText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("var foo = 5 < 2;\nvar bar = 1 && 2;", el.WholeText(), 
                failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("var foo = 5 &lt; 2;\nvar bar = 1 &amp;&amp; 2;", el.Html
                (), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", el.Data(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestId() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=Foo>");
            Element el = doc.SelectFirst("div");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Foo", el.Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestSetId() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=Boo>");
            Element el = doc.SelectFirst("div");
            el.Id("Foo");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Foo", el.Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void GetElementsByTagName() {
            Document doc = Org.Jsoup.Jsoup.Parse(reference);
            IList<Element> divs = doc.GetElementsByTag("div");
            NUnit.Framework.Assert.AreEqual(2, divs.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("div1", divs[0].Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("div2", divs[1].Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            IList<Element> ps = doc.GetElementsByTag("p");
            NUnit.Framework.Assert.AreEqual(2, ps.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello", ((TextNode)ps[0].ChildNode(0)).GetWholeText(), 
                failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Another ", ((TextNode)ps[1].ChildNode(0)).GetWholeText
                (), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            IList<Element> ps2 = doc.GetElementsByTag("P");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(ps, ps2, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            IList<Element> imgs = doc.GetElementsByTag("img");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("foo.png", imgs[0].Attr("src"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            IList<Element> empty = doc.GetElementsByTag("wtf");
            NUnit.Framework.Assert.AreEqual(0, empty.Count);
        }

        [NUnit.Framework.Test]
        public virtual void GetNamespacedElementsByTag() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><abc:def id=1>Hello</abc:def></div>");
            Elements els = doc.GetElementsByTag("abc:def");
            NUnit.Framework.Assert.AreEqual(1, els.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("1", els.First().Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("abc:def", els.First().TagName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestGetElementById() {
            Document doc = Org.Jsoup.Jsoup.Parse(reference);
            Element div = doc.GetElementById("div1");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("div1", div.Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertNull(doc.GetElementById("none"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Document doc2 = Org.Jsoup.Jsoup.Parse("<div id=1><div id=2><p>Hello <span id=2>world!</span></p></div></div>"
                );
            Element div2 = doc2.GetElementById("2");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("div", div2.TagName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // not the span
            Element span = div2.Child(0).GetElementById("2");
            // called from <p> context should be span
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("span", span.TagName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestGetText() {
            Document doc = Org.Jsoup.Jsoup.Parse(reference);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello Another element", doc.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Another element", doc.GetElementsByTag("p")[1].Text(), 
                failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestGetChildText() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>Hello <b>there</b> now");
            Element p = doc.Select("p").First();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello there now", p.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello now", p.OwnText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestNormalisesText() {
            String h = "<p>Hello<p>There.</p> \n <p>Here <b>is</b> \n s<b>om</b>e text.";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            String text = doc.Text();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello There. Here is some text.", text, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestKeepsPreText() {
            String h = "<p>Hello \n \n there.</p> <div><pre>  What's \n\n  that?</pre>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello there.   What's \n\n  that?", doc.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestKeepsPreTextInCode() {
            String h = "<pre><code>code\n\ncode</code></pre>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("code\n\ncode", doc.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<pre><code>code\n\ncode</code></pre>", doc.Body().Html
                (), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestKeepsPreTextAtDepth() {
            String h = "<pre><code><span><b>code\n\ncode</b></span></code></pre>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("code\n\ncode", doc.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<pre><code><span><b>code\n\ncode</b></span></code></pre>"
                , doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void DoesNotWrapBlocksInPre() {
            // https://github.com/jhy/jsoup/issues/1891
            String h = "<pre><span><foo><div>TEST\n TEST</div></foo></span></pre>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("TEST\n TEST", doc.WholeText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(h, doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestBrHasSpace() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>Hello<br>there</p>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello there", doc.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello there", doc.Select("p").First().OwnText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            doc = Org.Jsoup.Jsoup.Parse("<p>Hello <br> there</p>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello there", doc.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestBrHasSpaceCaseSensitive() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>Hello<br>there<BR>now</p>", Org.Jsoup.Parser.Parser.HtmlParser().
                Settings(ParseSettings.preserveCase));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello there now", doc.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello there now", doc.Select("p").First().OwnText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            doc = Org.Jsoup.Jsoup.Parse("<p>Hello <br> there <BR> now</p>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello there now", doc.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TextHasSpacesAfterBlock() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div>One</div><div>Two</div><span>Three</span><p>Fou<i>r</i></p>");
            String text = doc.Text();
            String wholeText = doc.WholeText();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One Two Three Four", text, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("OneTwoThreeFour", wholeText, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("OneTwo", Org.Jsoup.Jsoup.Parse("<span>One</span><span>Two</span>"
                ).Text(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestWholeText() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p> Hello\nthere &nbsp;  </p>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(" Hello\nthere    ", doc.WholeText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            doc = Org.Jsoup.Jsoup.Parse("<p>Hello  \n  there</p>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello  \n  there", doc.WholeText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            doc = Org.Jsoup.Jsoup.Parse("<p>Hello  <div>\n  there</div></p>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello  \n  there", doc.WholeText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void WholeTextRuns() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p id=1></p><p id=2> </p><p id=3>.  </p>");
            Element p1 = doc.ExpectFirst("#1");
            Element p2 = doc.ExpectFirst("#2");
            Element p3 = doc.ExpectFirst("#3");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", p1.WholeText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(" ", p2.WholeText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(".  ", p3.WholeText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ButtonTextHasSpace() {
            // https://github.com/jhy/jsoup/issues/2105
            Document doc = Org.Jsoup.Jsoup.Parse("<html><button>Reply</button><button>All</button></html>");
            String text = doc.Body().Text();
            String wholetext = doc.Body().WholeText();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Reply All", text, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("ReplyAll", wholetext, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestGetSiblings() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>Hello<p id=1>there<p>this<p>is<p>an<p id=last>element</div>"
                );
            Element p = doc.GetElementById("1");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("there", p.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello", p.PreviousElementSibling().Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("this", p.NextElementSibling().Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello", p.FirstElementSibling().Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("element", p.LastElementSibling().Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertNull(p.LastElementSibling().NextElementSibling(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertNull(p.FirstElementSibling().PreviousElementSibling(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NextElementSibling() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One</p>Two<p>Three</p>");
            Element el = doc.ExpectFirst("p");
            SharpenRuntime.Testing.JavaAssertions.AssertNull(el.PreviousElementSibling(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element next = el.NextElementSibling();
            NUnit.Framework.Assert.IsNotNull(next);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Three", next.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertNull(next.NextElementSibling(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void PrevElementSibling() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One</p>Two<p>Three</p>");
            Element el = doc.ExpectFirst("p:contains(Three)");
            SharpenRuntime.Testing.JavaAssertions.AssertNull(el.NextElementSibling(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element prev = el.PreviousElementSibling();
            NUnit.Framework.Assert.IsNotNull(prev);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One", prev.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertNull(prev.PreviousElementSibling(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestGetSiblingsWithDuplicateContent() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>Hello<p id=1>there<p>this<p>this<p>is<p>an<p id=last>element</div>"
                );
            Element p = doc.GetElementById("1");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("there", p.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello", p.PreviousElementSibling().Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("this", p.NextElementSibling().Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("this", p.NextElementSibling().NextElementSibling().Text
                (), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("is", p.NextElementSibling().NextElementSibling().NextElementSibling
                ().Text(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello", p.FirstElementSibling().Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("element", p.LastElementSibling().Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestFirstElementSiblingOnOrphan() {
            Element p = new Element("p");
            SharpenRuntime.Testing.JavaAssertions.AssertSame(p, p.FirstElementSibling(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertSame(p, p.LastElementSibling(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestFirstAndLastSiblings() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One<p>Two<p>Three");
            Element div = doc.ExpectFirst("div");
            Element one = div.Child(0);
            Element two = div.Child(1);
            Element three = div.Child(2);
            SharpenRuntime.Testing.JavaAssertions.AssertSame(one, one.FirstElementSibling(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertSame(one, two.FirstElementSibling(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertSame(three, three.LastElementSibling(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertSame(three, two.LastElementSibling(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertNull(one.PreviousElementSibling(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertNull(three.NextElementSibling(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestGetParents() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>Hello <span>there</span></div>");
            Element span = doc.Select("span").First();
            Elements parents = span.Parents();
            NUnit.Framework.Assert.AreEqual(4, parents.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("p", parents[0].TagName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("div", parents[1].TagName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("body", parents[2].TagName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("html", parents[3].TagName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element orphan = new Element("p");
            Elements none = orphan.Parents();
            NUnit.Framework.Assert.AreEqual(0, none.Count);
        }

        [NUnit.Framework.Test]
        public virtual void TestElementSiblingIndex() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One</p>...<p>Two</p>...<p>Three</p>");
            Elements ps = doc.Select("p");
            NUnit.Framework.Assert.AreEqual(0, ps[0].ElementSiblingIndex());
            NUnit.Framework.Assert.AreEqual(1, ps[1].ElementSiblingIndex());
            NUnit.Framework.Assert.AreEqual(2, ps[2].ElementSiblingIndex());
        }

        [NUnit.Framework.Test]
        public virtual void TestElementSiblingIndexSameContent() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One</p>...<p>One</p>...<p>One</p>");
            Elements ps = doc.Select("p");
            NUnit.Framework.Assert.AreEqual(0, ps[0].ElementSiblingIndex());
            NUnit.Framework.Assert.AreEqual(1, ps[1].ElementSiblingIndex());
            NUnit.Framework.Assert.AreEqual(2, ps[2].ElementSiblingIndex());
        }

        [NUnit.Framework.Test]
        public virtual void TestGetElementsWithClass() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div class='mellow yellow'><span class=mellow>Hello <b class='yellow'>Yellow!</b></span><p>Empty</p></div>"
                );
            IList<Element> els = doc.GetElementsByClass("mellow");
            NUnit.Framework.Assert.AreEqual(2, els.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("div", els[0].TagName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("span", els[1].TagName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            IList<Element> els2 = doc.GetElementsByClass("yellow");
            NUnit.Framework.Assert.AreEqual(2, els2.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("div", els2[0].TagName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("b", els2[1].TagName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            IList<Element> none = doc.GetElementsByClass("solo");
            NUnit.Framework.Assert.AreEqual(0, none.Count);
        }

        [NUnit.Framework.Test]
        public virtual void TestGetElementsWithAttribute() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div style='bold'><p title=qux><p><b style></b></p></div>");
            IList<Element> els = doc.GetElementsByAttribute("style");
            NUnit.Framework.Assert.AreEqual(2, els.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("div", els[0].TagName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("b", els[1].TagName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            IList<Element> none = doc.GetElementsByAttribute("class");
            NUnit.Framework.Assert.AreEqual(0, none.Count);
        }

        [NUnit.Framework.Test]
        public virtual void TestGetElementsWithAttributeDash() {
            Document doc = Org.Jsoup.Jsoup.Parse("<meta http-equiv=content-type value=utf8 id=1> <meta name=foo content=bar id=2> <div http-equiv=content-type value=utf8 id=3>"
                );
            Elements meta = doc.Select("meta[http-equiv=content-type], meta[charset]");
            NUnit.Framework.Assert.AreEqual(1, meta.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("1", meta.First().Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestGetElementsWithAttributeValue() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div style='bold'><p><p><b style></b></p></div>");
            IList<Element> els = doc.GetElementsByAttributeValue("style", "bold");
            NUnit.Framework.Assert.AreEqual(1, els.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("div", els[0].TagName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            IList<Element> none = doc.GetElementsByAttributeValue("style", "none");
            NUnit.Framework.Assert.AreEqual(0, none.Count);
        }

        [NUnit.Framework.Test]
        public virtual void TestClassDomMethods() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><span class=' mellow yellow '>Hello <b>Yellow</b></span></div>"
                );
            IList<Element> els = doc.GetElementsByAttribute("class");
            Element span = els[0];
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("mellow yellow", span.ClassName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.IsTrue(span.HasClass("mellow"));
            NUnit.Framework.Assert.IsTrue(span.HasClass("yellow"));
            ICollection<String> classes = span.ClassNames();
            NUnit.Framework.Assert.AreEqual(2, classes.Count);
            NUnit.Framework.Assert.IsTrue(classes.Contains("mellow"));
            NUnit.Framework.Assert.IsTrue(classes.Contains("yellow"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", doc.ClassName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            classes = doc.ClassNames();
            NUnit.Framework.Assert.AreEqual(0, classes.Count);
            NUnit.Framework.Assert.IsFalse(doc.HasClass("mellow"));
        }

        [NUnit.Framework.Test]
        public virtual void TestHasClassDomMethods() {
            Org.Jsoup.Parser.Tag tag = Org.Jsoup.Parser.Tag.ValueOf("a");
            Org.Jsoup.Nodes.Attributes attribs = new Org.Jsoup.Nodes.Attributes();
            Element el = new Element(tag, "", attribs);
            attribs.Put("class", (String)"toto");
            bool hasClass = el.HasClass("toto");
            NUnit.Framework.Assert.IsTrue(hasClass);
            attribs.Put("class", (String)" toto");
            hasClass = el.HasClass("toto");
            NUnit.Framework.Assert.IsTrue(hasClass);
            attribs.Put("class", (String)"toto ");
            hasClass = el.HasClass("toto");
            NUnit.Framework.Assert.IsTrue(hasClass);
            attribs.Put("class", (String)"\ttoto ");
            hasClass = el.HasClass("toto");
            NUnit.Framework.Assert.IsTrue(hasClass);
            attribs.Put("class", (String)"  toto ");
            hasClass = el.HasClass("toto");
            NUnit.Framework.Assert.IsTrue(hasClass);
            attribs.Put("class", (String)"ab");
            hasClass = el.HasClass("toto");
            NUnit.Framework.Assert.IsFalse(hasClass);
            attribs.Put("class", (String)"     ");
            hasClass = el.HasClass("toto");
            NUnit.Framework.Assert.IsFalse(hasClass);
            attribs.Put("class", (String)"tototo");
            hasClass = el.HasClass("toto");
            NUnit.Framework.Assert.IsFalse(hasClass);
            attribs.Put("class", (String)"raulpismuth  ");
            hasClass = el.HasClass("raulpismuth");
            NUnit.Framework.Assert.IsTrue(hasClass);
            attribs.Put("class", (String)" abcd  raulpismuth efgh ");
            hasClass = el.HasClass("raulpismuth");
            NUnit.Framework.Assert.IsTrue(hasClass);
            attribs.Put("class", (String)" abcd efgh raulpismuth");
            hasClass = el.HasClass("raulpismuth");
            NUnit.Framework.Assert.IsTrue(hasClass);
            attribs.Put("class", (String)" abcd efgh raulpismuth ");
            hasClass = el.HasClass("raulpismuth");
            NUnit.Framework.Assert.IsTrue(hasClass);
        }

        [NUnit.Framework.Test]
        public virtual void HasClassUsesHtmlWhitespace() {
            // Verifies hasClass() uses the same HTML ASCII whitespace splitter as classNames().
            Element el = new Element("div");
            el.Attr("class", "alpha\tbeta\n\rgamma\fdelta");
            NUnit.Framework.Assert.IsTrue(el.HasClass("BETA"));
            NUnit.Framework.Assert.IsTrue(el.HasClass("gamma"));
            NUnit.Framework.Assert.IsTrue(el.HasClass("delta"));
            el.Attr("class", "alpha\u000Bbeta gamma");
            NUnit.Framework.Assert.IsTrue(el.HasClass("alpha\u000Bbeta"));
            NUnit.Framework.Assert.IsFalse(el.HasClass("beta"));
            NUnit.Framework.Assert.IsTrue(el.HasClass("gamma"));
            el.Attr("class", "alpha\u00A0beta gamma");
            NUnit.Framework.Assert.IsTrue(el.HasClass("alpha\u00A0beta"));
            NUnit.Framework.Assert.IsFalse(el.HasClass("beta"));
            NUnit.Framework.Assert.IsTrue(el.HasClass("gamma"));
        }

        [NUnit.Framework.Test]
        public virtual void TestClassUpdates() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div class='mellow yellow'></div>");
            Element div = doc.Select("div").First();
            div.AddClass("green");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("mellow yellow green", div.ClassName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            div.RemoveClass("red");
            // noop
            div.RemoveClass("yellow");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("mellow green", div.ClassName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            div.ToggleClass("green").ToggleClass("red");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("mellow red", div.ClassName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestOuterHtml() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div title='Tags &amp;c.'><img src=foo.png><p><!-- comment -->Hello<p>there"
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<html><head></head><body><div title=\"Tags &amp;c.\"><img src=\"foo.png\"><p><!-- comment -->Hello</p><p>there</p></div></body></html>"
                , TextUtil.StripNewlines(doc.OuterHtml()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestInnerHtml() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div>\n <p>Hello</p> </div>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>Hello</p>", doc.GetElementsByTag("div")[0].Html(), 
                failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HtmlAppendableWritesInnerAndOuterHtml() {
            Element span = new Element("span");
            span.AppendElement("b").Text("One");
            StringBuilder inner = new StringBuilder("Before ");
            SharpenRuntime.Testing.JavaAssertions.AssertSame(inner, span.Html(inner), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Before <b>One</b>", inner.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            StringBuilder outer = new StringBuilder("Before ");
            SharpenRuntime.Testing.JavaAssertions.AssertSame(outer, span.OuterHtml(outer), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Before <span><b>One</b></span>", outer.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void FormatNoTrailingSpace() {
            // https://github.com/jhy/jsoup/issues/2215
            String html = "<html>\n <head></head>\n <body>\n  a\n  <div>\n  </div>\n </body>\n</html>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<html>\n <head></head>\n <body>\n  a\n  <div></div>\n </body>\n</html>"
                , doc.Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestFormatHtml() {
            Document doc = Org.Jsoup.Jsoup.Parse("<title>Format test</title><div><p>Hello <span>jsoup <span>users</span></span></p><p>Good.</p></div>"
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<html>\n <head>\n  <title>Format test</title>\n </head>\n <body>\n  <div>\n   <p>Hello <span>jsoup <span>users</span></span></p>\n   <p>Good.</p>\n  </div>\n </body>\n</html>"
                , doc.Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestFormatOutline() {
            Document doc = Org.Jsoup.Jsoup.Parse("<title>Format test</title><div><p>Hello <span>jsoup <span>users</span></span></p><p>Good.</p></div>"
                );
            doc.GetOutputSettings().Outline(true);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<html>\n <head>\n  <title>Format test</title>\n </head>\n <body>\n  <div>\n   <p>\n    Hello\n    <span>\n     jsoup\n     <span>users</span>\n    </span>\n   </p>\n   <p>Good.</p>\n  </div>\n </body>\n</html>"
                , doc.Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestSetIndent() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>Hello\nthere</p></div>");
            doc.GetOutputSettings().IndentAmount(0);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<html>\n<head></head>\n<body>\n<div>\n<p>Hello there</p>\n</div>\n</body>\n</html>"
                , doc.Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestIndentLevel() {
            // deep to test default and extended max
            StringBuilder divs = new StringBuilder();
            for (int i = 0; i < 40; i++) {
                divs.Append("<div>");
            }
            divs.Append("Foo");
            Document doc = Org.Jsoup.Jsoup.Parse(divs.ToString());
            Document.OutputSettings settings = doc.GetOutputSettings();
            int defaultMax = 30;
            NUnit.Framework.Assert.AreEqual(defaultMax, settings.MaxPaddingWidth());
            String html = doc.Html();
            NUnit.Framework.Assert.IsTrue(html.Contains("\n" + StringUtil.Padding(defaultMax, -1) + "<div>Foo</div>\n"
                ));
            settings.MaxPaddingWidth(32);
            NUnit.Framework.Assert.AreEqual(32, settings.MaxPaddingWidth());
            html = doc.Html();
            NUnit.Framework.Assert.IsTrue(html.Contains("\n" + StringUtil.Padding(32, -1) + "<div>Foo</div>\n"));
            settings.MaxPaddingWidth(-1);
            NUnit.Framework.Assert.AreEqual(-1, settings.MaxPaddingWidth());
            html = doc.Html();
            NUnit.Framework.Assert.IsTrue(html.Contains("\n" + StringUtil.Padding(41, -1) + "<div>Foo</div>\n"));
        }

        [NUnit.Framework.Test]
        public virtual void TestNotPretty() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div>   \n<p>Hello\n there\n</p></div>");
            doc.GetOutputSettings().PrettyPrint(false);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<html><head></head><body><div>   \n<p>Hello\n there\n</p></div></body></html>"
                , doc.Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            Element div = doc.Select("div").First();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("   \n<p>Hello\n there\n</p>", div.Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestNotPrettyWithEnDashBody() {
            String html = "<div><span>1:15</span>&ndash;<span>2:15</span>&nbsp;p.m.</div>";
            Document document = Org.Jsoup.Jsoup.Parse(html);
            document.GetOutputSettings().PrettyPrint(false);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div><span>1:15</span>–<span>2:15</span>&nbsp;p.m.</div>"
                , document.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestPrettyWithEnDashBody() {
            String html = "<div><span>1:15</span>&ndash;<span>2:15</span>&nbsp;p.m.</div>";
            Document document = Org.Jsoup.Jsoup.Parse(html);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div>\n <span>1:15</span>–<span>2:15</span>&nbsp;p.m.\n</div>"
                , document.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestPrettyAndOutlineWithEnDashBody() {
            String html = "<div><span>1:15</span>&ndash;<span>2:15</span>&nbsp;p.m.</div>";
            Document document = Org.Jsoup.Jsoup.Parse(html);
            document.GetOutputSettings().Outline(true);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div>\n <span>1:15</span>\n –\n <span>2:15</span>\n &nbsp;p.m.\n</div>"
                , document.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.TestCaseSource(nameof(PrettyPrintsInlineEditsWithoutAddingWhitespaceArguments))]
        public virtual void PrettyPrintsInlineEditsWithoutAddingWhitespace(String tagName) {
            String inlineHtml = SharpenRuntime.JavaString.Format("before<%1$s>/</%1$s>after", tagName);
            AssertRoundTripsBodyHtmlAndText(inlineHtml, inlineHtml, "before/after");
            String paragraphHtml = SharpenRuntime.JavaString.Format("<p>%s</p>", inlineHtml);
            AssertRoundTripsBodyHtmlAndText(paragraphHtml, paragraphHtml, "before/after");
        }

        private static readonly object[] PrettyPrintsInlineEditsWithoutAddingWhitespaceArguments = new object[] { 
            "ins", "del" };

        [NUnit.Framework.TestCaseSource(nameof(PrettyPrintsBlockChildrenWithinEditsArguments))]
        public virtual void PrettyPrintsBlockChildrenWithinEdits(String tagName) {
            String html = SharpenRuntime.JavaString.Format("<div><%1$s><p>One</p><p>Two</p></%1$s></div>", tagName);
            String expectedHtml = SharpenRuntime.JavaString.Format("<div>\n <%1$s>\n  <p>One</p>\n  <p>Two</p>\n </%1$s>\n</div>"
                , tagName);
            AssertRoundTripsBodyHtmlAndText(html, expectedHtml, "One Two");
        }

        private static readonly object[] PrettyPrintsBlockChildrenWithinEditsArguments = new object[] { "ins", "del"
             };

        [NUnit.Framework.TestCaseSource(nameof(PrettyPrintsBlockTagsWithinTextArguments))]
        public virtual void PrettyPrintsBlockTagsWithinText(String tagName) {
            String html = SharpenRuntime.JavaString.Format("<div>before<%1$s>text</%1$s>after</div>", tagName);
            String expectedHtml = SharpenRuntime.JavaString.Format("<div>\n before\n <%1$s>text</%1$s>\n after\n</div>"
                , tagName);
            AssertRoundTripsBodyHtmlAndText(html, expectedHtml, "before text after");
        }

        private static readonly object[] PrettyPrintsBlockTagsWithinTextArguments = new object[] { "dialog", "search"
             };

        [NUnit.Framework.Test]
        public virtual void PrettyPrintsBlockChildrenWithinAnchors() {
            String html = "<div><a href=\"/docs\"><div><p>Link text</p></div><div>More text</div></a></div>";
            String expectedHtml = "<div>\n <a href=\"/docs\">\n  <div>\n   <p>Link text</p>\n  </div>\n  <div>More text</div>\n </a>\n</div>";
            AssertRoundTripsBodyHtmlAndText(html, expectedHtml, "Link text More text");
        }

        [NUnit.Framework.TestCaseSource("InlineParagraphCases")]
        public virtual void PrettyPrintsInlineTagsInParagraphs(String html, String expectedText) {
            AssertRoundTripsBodyHtmlAndText(html, html, expectedText);
        }

//\cond DO_NOT_DOCUMENT
        internal static IEnumerable<object[]> InlineParagraphCases() {
            return SharpenRuntime.JavaStreams.Of(SharpenRuntime.Testing.JavaArguments.Of("<p>Read <a href=\"/docs\">the docs</a> now.</p>"
                , "Read the docs now."), SharpenRuntime.Testing.JavaArguments.Of("<p>Current price: <s>$12.00</s> $9.99</p>"
                , "Current price: $12.00 $9.99"), SharpenRuntime.Testing.JavaArguments.Of("<p>Press <button>Go</button> now.</p>"
                , "Press Go now."), SharpenRuntime.Testing.JavaArguments.Of("<p>Listen <audio controls>fallback audio</audio> now.</p>"
                , "Listen fallback audio now."), SharpenRuntime.Testing.JavaArguments.Of("<p>Watch <video controls>fallback video</video> now.</p>"
                , "Watch fallback video now."), SharpenRuntime.Testing.JavaArguments.Of("<p>Draw <canvas>fallback canvas</canvas> now.</p>"
                , "Draw fallback canvas now."), SharpenRuntime.Testing.JavaArguments.Of("<p>See <picture><img src=\"/img.png\"></picture> now.</p>"
                , "See now."), SharpenRuntime.Testing.JavaArguments.Of("<p>Hello <slot>friend</slot>.</p>", "Hello friend."
                ));
        }
//\endcond

        [NUnit.Framework.TestCaseSource("TextBoundaryCases")]
        public virtual void TextSeparatesReadableBoundaryTags(String html, String expectedText, String expectedWholeText
            ) {
            AssertTextAndWholeText(html, expectedText, expectedWholeText);
        }

//\cond DO_NOT_DOCUMENT
        internal static IEnumerable<object[]> TextBoundaryCases() {
            return SharpenRuntime.JavaStreams.Of(SharpenRuntime.Testing.JavaArguments.Of("<p>Before<button>Go</button>after</p>"
                , "Before Go after", "BeforeGoafter"), SharpenRuntime.Testing.JavaArguments.Of("<p>Cat<img src=cat>Dog<img src=dog></p>"
                , "Cat Dog", "CatDog"), SharpenRuntime.Testing.JavaArguments.Of("<p>Cat<picture><img src=cat></picture>Dog</p>"
                , "Cat Dog", "CatDog"), SharpenRuntime.Testing.JavaArguments.Of("<p>Listen<audio controls>fallback audio</audio>now</p>"
                , "Listen fallback audio now", "Listenfallback audionow"), SharpenRuntime.Testing.JavaArguments.Of("<p>Watch<video controls>fallback video</video>now</p>"
                , "Watch fallback video now", "Watchfallback videonow"), SharpenRuntime.Testing.JavaArguments.Of("<p>Draw<canvas>fallback canvas</canvas>now</p>"
                , "Draw fallback canvas now", "Drawfallback canvasnow"), SharpenRuntime.Testing.JavaArguments.Of("<p>Chart<object>fallback object</object>now</p>"
                , "Chart fallback object now", "Chartfallback objectnow"), SharpenRuntime.Testing.JavaArguments.Of("<p>Progress<progress value=\"30\" max=\"100\">30%</progress>now</p>"
                , "Progress 30% now", "Progress30%now"), SharpenRuntime.Testing.JavaArguments.Of("<p>Meter<meter value=\"0.7\">70%</meter>now</p>"
                , "Meter 70% now", "Meter70%now"), SharpenRuntime.Testing.JavaArguments.Of("<p>Choose<select><option>One</option><option>Two</option></select>now</p>"
                , "Choose One Two now", "ChooseOneTwonow"), SharpenRuntime.Testing.JavaArguments.Of("<p>Edit<textarea>Hello</textarea>now</p>"
                , "Edit Hello now", "EditHellonow"), SharpenRuntime.Testing.JavaArguments.Of("<p>Calc<output>42</output>now</p>"
                , "Calc 42 now", "Calc42now"));
        }
//\endcond

        [NUnit.Framework.Test]
        public virtual void TextBoundaryTagsDoNotSynthesizeAttributeText() {
            AssertTextAndWholeText("<p>Field<input value=\"Hello\">now</p>", "Field now", "Fieldnow");
            AssertTextAndWholeText("<p>Image<img alt=\"Logo\">now</p>", "Image now", "Imagenow");
            AssertTextAndWholeText("<p>Clip<iframe src=\"/clip\"></iframe>now</p>", "Clip now", "Clipnow");
        }

        [NUnit.Framework.TestCaseSource("InlineBlockWrapperCases")]
        public virtual void TextSeparatesInlineWrappersWithBlockChildren(String html, String expectedText) {
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(expectedText, doc.Body().Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Document reparsed = Org.Jsoup.Jsoup.Parse(doc.Body().Html());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(expectedText, reparsed.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

//\cond DO_NOT_DOCUMENT
        internal static IEnumerable<object[]> InlineBlockWrapperCases() {
            return SharpenRuntime.JavaStreams.Of(SharpenRuntime.Testing.JavaArguments.Of("<div>Before<ins><p>One</p></ins>After</div>"
                , "Before One After"), SharpenRuntime.Testing.JavaArguments.Of("<div>Before<del><p>One</p></del>After</div>"
                , "Before One After"), SharpenRuntime.Testing.JavaArguments.Of("<div>Before<a href=\"/docs\"><div>One</div></a>After</div>"
                , "Before One After"));
        }
//\endcond

        private static void AssertRoundTripsBodyHtmlAndText(String html, String expectedBodyHtml, String expectedText
            ) {
            Document parsed = Org.Jsoup.Jsoup.Parse(html);
            String printed = parsed.Body().Html();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(expectedBodyHtml, printed, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Document reparsed = Org.Jsoup.Jsoup.Parse(printed);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(expectedText, reparsed.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        private static void AssertTextAndWholeText(String html, String expectedText, String expectedWholeText) {
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(expectedText, doc.Body().Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(expectedWholeText, doc.Body().WholeText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestBasicFormats() {
            String html = "<span>0</span>.<div><span>1</span>-<span>2</span><p> <span>3</span>-<span>4</span><div> 5 </div>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<span>0</span>.\n" + "<div>\n" + " <span>1</span>-<span>2</span>\n"
                 + " <p><span>3</span>-<span>4</span></p>\n" + " <div>5</div>\n" + "</div>", doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestEmptyElementFormatHtml() {
            // don't put newlines into empty blocks
            Document doc = Org.Jsoup.Jsoup.Parse("<section><div></div></section>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<section>\n <div></div>\n</section>", doc.Select("section"
                ).First().OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestNoIndentOnScriptAndStyle() {
            // don't newline+indent closing </script> and </style> tags
            Document doc = Org.Jsoup.Jsoup.Parse("<script>one\ntwo</script>\n<style>three\nfour</style>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<script>one\ntwo</script>\n<style>three\nfour</style>"
                , doc.Head().Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestContainerOutput() {
            Document doc = Org.Jsoup.Jsoup.Parse("<title>Hello there</title> <div><p>Hello</p><p>there</p></div> <div>Another</div>"
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<title>Hello there</title>", doc.Select("title").First
                ().OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div>\n <p>Hello</p>\n <p>there</p>\n</div>", doc.Select
                ("div").First().OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div>\n <p>Hello</p>\n <p>there</p>\n</div>\n<div>Another</div>"
                , doc.Select("body").First().Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestSetText() {
            String h = "<div id=1>Hello <p>there <b>now</b></p></div>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello there now", doc.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // need to sort out node whitespace
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("there now", doc.Select("p")[0].Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element div = doc.GetElementById("1").Text("Gone");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Gone", div.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual(0, doc.Select("p").Count);
        }

        [NUnit.Framework.Test]
        public virtual void TestAddNewElement() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1><p>Hello</p></div>");
            Element div = doc.GetElementById("1");
            div.AppendElement("p").Text("there");
            ((Element)div.AppendElement("P").Attr("CLASS", "second")).Text("now");
            // manually specifying tag and attributes should maintain case based on parser settings
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<html><head></head><body><div id=\"1\"><p>Hello</p><p>there</p><p class=\"second\">now</p></div></body></html>"
                , TextUtil.StripNewlines(doc.Html()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // check sibling index (with short circuit on reindexChildren):
            Elements ps = doc.Select("p");
            for (int i = 0; i < ps.Count; i++) {
                NUnit.Framework.Assert.AreEqual(i, ps[i].siblingIndex);
            }
        }

        [NUnit.Framework.Test]
        public virtual void TestAddBooleanAttribute() {
            Element div = new Element(Org.Jsoup.Parser.Tag.ValueOf("div"), "");
            div.Attr("true", true);
            div.Attr("false", "value");
            div.Attr("false", false);
            NUnit.Framework.Assert.IsTrue(div.HasAttr("true"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", div.Attr("true"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            IList<Org.Jsoup.Nodes.Attribute> attributes = div.Attributes().AsList();
            NUnit.Framework.Assert.AreEqual(1, attributes.Count, "There should be one attribute");
            NUnit.Framework.Assert.IsFalse(div.HasAttr("false"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div true></div>", div.OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestAppendRowToTable() {
            Document doc = Org.Jsoup.Jsoup.Parse("<table><tr><td>1</td></tr></table>");
            Element table = doc.Select("tbody").First();
            table.Append("<tr><td>2</td></tr>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<table><tbody><tr><td>1</td></tr><tr><td>2</td></tr></tbody></table>"
                , TextUtil.StripNewlines(doc.Body().Html()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestPrependRowToTable() {
            Document doc = Org.Jsoup.Jsoup.Parse("<table><tr><td>1</td></tr></table>");
            Element table = doc.Select("tbody").First();
            table.Prepend("<tr><td>2</td></tr>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<table><tbody><tr><td>2</td></tr><tr><td>1</td></tr></tbody></table>"
                , TextUtil.StripNewlines(doc.Body().Html()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // check sibling index (reindexChildren):
            Elements ps = doc.Select("tr");
            for (int i = 0; i < ps.Count; i++) {
                NUnit.Framework.Assert.AreEqual(i, ps[i].siblingIndex);
            }
        }

        [NUnit.Framework.Test]
        public virtual void TestPrependElement() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1><p>Hello</p></div>");
            Element div = doc.GetElementById("1");
            div.PrependElement("p").Text("Before");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Before", div.Child(0).Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello", div.Child(1).Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestAddNewText() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1><p>Hello</p></div>");
            Element div = doc.GetElementById("1");
            div.AppendText(" there & now >");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello there & now >", div.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>Hello</p>there &amp; now &gt;", TextUtil.StripNewlines
                (div.Html()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void EscapesSupplementaryTextForNonUtf() {
            Document doc = Document.CreateShell("");
            doc.GetOutputSettings().Charset(System.Text.Encoding.GetEncoding("iso-8859-1")).PrettyPrint(false);
            doc.Body().AppendElement("p").Text(new String(SharpenRuntime.JavaCharacter.ToChars(0x100A3)));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>&#x100a3;</p>", doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void EscapesSupplementaryAttributeForNonUtf() {
            Document doc = Document.CreateShell("");
            doc.GetOutputSettings().Charset(System.Text.Encoding.GetEncoding("iso-8859-1")).PrettyPrint(false);
            doc.Body().AppendElement("p").Attr("data-probe", new String(SharpenRuntime.JavaCharacter.ToChars(0x100A3))
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p data-probe=\"&#x100a3;\"></p>", doc.Body().Html(), 
                failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestPrependText() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1><p>Hello</p></div>");
            Element div = doc.GetElementById("1");
            div.PrependText("there & now > ");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("there & now > Hello", div.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("there &amp; now &gt;\n<p>Hello</p>", div.Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestThrowsOnAddNullText() {
            NUnit.Framework.Assert.Catch<ArgumentException>(() => {
                Document doc = Org.Jsoup.Jsoup.Parse("<div id=1><p>Hello</p></div>");
                Element div = doc.GetElementById("1");
                div.AppendText(null);
            }
            );
        }

        [NUnit.Framework.Test]
        public virtual void TestThrowsOnPrependNullText() {
            NUnit.Framework.Assert.Catch<ArgumentException>(() => {
                Document doc = Org.Jsoup.Jsoup.Parse("<div id=1><p>Hello</p></div>");
                Element div = doc.GetElementById("1");
                div.PrependText(null);
            }
            );
        }

        [NUnit.Framework.Test]
        public virtual void TestAddNewHtml() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1><p>Hello</p></div>");
            Element div = doc.GetElementById("1");
            div.Append("<p>there</p><p>now</p>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>Hello</p><p>there</p><p>now</p>", TextUtil.StripNewlines
                (div.Html()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            // check sibling index (no reindexChildren):
            Elements ps = doc.Select("p");
            for (int i = 0; i < ps.Count; i++) {
                NUnit.Framework.Assert.AreEqual(i, ps[i].siblingIndex);
            }
        }

        [NUnit.Framework.Test]
        public virtual void TestPrependNewHtml() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1><p>Hello</p></div>");
            Element div = doc.GetElementById("1");
            div.Prepend("<p>there</p><p>now</p>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>there</p><p>now</p><p>Hello</p>", TextUtil.StripNewlines
                (div.Html()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            // check sibling index (reindexChildren):
            Elements ps = doc.Select("p");
            for (int i = 0; i < ps.Count; i++) {
                NUnit.Framework.Assert.AreEqual(i, ps[i].siblingIndex);
            }
        }

        [NUnit.Framework.Test]
        public virtual void PrependNodes() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1><p>Hello</p></div>");
            Element p = doc.ExpectFirst("p");
            p.Prepend("Text <!-- comment --> ");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Text <!-- comment --> Hello", TextUtil.StripNewlines(p
                .Html()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void AppendNodes() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1><p>Hello</p></div>");
            Element p = doc.ExpectFirst("p");
            p.Append(" Text <!-- comment -->");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello Text <!-- comment -->", TextUtil.StripNewlines(p
                .Html()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestSetHtml() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1><p>Hello</p></div>");
            Element div = doc.GetElementById("1");
            div.Html("<p>there</p><p>now</p>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>there</p><p>now</p>", TextUtil.StripNewlines(div.Html
                ()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestSetHtmlTitle() {
            Document doc = Org.Jsoup.Jsoup.Parse("<html><head id=2><title id=1></title></head></html>");
            Element title = doc.GetElementById("1");
            title.Html("good");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("good", title.Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            title.Html("<i>bad</i>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("&lt;i&gt;bad&lt;/i&gt;", title.Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element head = doc.GetElementById("2");
            head.Html("<title><i>bad</i></title>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<title>&lt;i&gt;bad&lt;/i&gt;</title>", head.Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestWrap() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>Hello</p><p>There</p></div>");
            Element p = doc.Select("p").First();
            p.Wrap("<div class='head'></div>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div><div class=\"head\"><p>Hello</p></div><p>There</p></div>"
                , TextUtil.StripNewlines(doc.Body().Html()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element ret = ((Element)p.Wrap("<div><div class=foo></div><p>What?</p></div>"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div><div class=\"head\"><div><div class=\"foo\"><p>Hello</p></div><p>What?</p></div></div><p>There</p></div>"
                , TextUtil.StripNewlines(doc.Body().Html()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(ret, p, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestWrapNoop() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>Hello</p></div>");
            Node p = doc.Select("p").First();
            Node wrapped = p.Wrap("Some junk");
            SharpenRuntime.Testing.JavaAssertions.AssertSame(p, wrapped, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div><p>Hello</p></div>", TextUtil.StripNewlines(doc.Body
                ().Html()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        // should be a NOOP
        [NUnit.Framework.Test]
        public virtual void TestWrapOnOrphan() {
            Element orphan = new Element("span").Text("Hello!");
            NUnit.Framework.Assert.IsFalse(orphan.HasParent());
            Element wrapped = ((Element)orphan.Wrap("<div></div> There!"));
            SharpenRuntime.Testing.JavaAssertions.AssertSame(orphan, wrapped, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.IsTrue(orphan.HasParent());
            // should now be in the DIV
            NUnit.Framework.Assert.IsNotNull(((Element)orphan.Parent()));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("div", ((Element)orphan.Parent()).TagName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div>\n <span>Hello!</span>\n</div>", ((Element)orphan
                .Parent()).OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestWrapArtificialStructure() {
            // div normally couldn't get into a p, but explicitly want to wrap
            Document doc = Org.Jsoup.Jsoup.Parse("<p>Hello <i>there</i> now.");
            Element i = doc.ExpectFirst("i");
            i.Wrap("<div id=id1></div> quite");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("div", ((Element)i.Parent()).TagName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>Hello\n <div id=\"id1\">\n  <i>there</i>\n </div>\n quite now.</p>"
                , (doc.Body().Html()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        // gives us a TextNode seq of "quite" and " now"; make sure not to collapse to "quitenow" when pretty print.
        [NUnit.Framework.Test]
        public virtual void Before() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>Hello</p><p>There</p></div>");
            Element p1 = doc.Select("p").First();
            p1.Before("<div>one</div><div>two</div>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div><div>one</div><div>two</div><p>Hello</p><p>There</p></div>"
                , TextUtil.StripNewlines(doc.Body().Html()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            doc.Select("p").Last().Before("<p>Three</p><!-- four -->");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div><div>one</div><div>two</div><p>Hello</p><p>Three</p><!-- four --><p>There</p></div>"
                , TextUtil.StripNewlines(doc.Body().Html()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void After() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>Hello</p><p>There</p></div>");
            Element p1 = doc.Select("p").First();
            p1.After("<div>one</div><div>two</div>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div><p>Hello</p><div>one</div><div>two</div><p>There</p></div>"
                , TextUtil.StripNewlines(doc.Body().Html()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            doc.Select("p").Last().After("<p>Three</p><!-- four -->");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div><p>Hello</p><div>one</div><div>two</div><p>There</p><p>Three</p><!-- four --></div>"
                , TextUtil.StripNewlines(doc.Body().Html()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestWrapWithRemainder() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>Hello</p></div>");
            Element p = doc.Select("p").First();
            p.Wrap("<div class='head'></div><p>There!</p>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div><div class=\"head\"><p>Hello</p></div><p>There!</p></div>"
                , TextUtil.StripNewlines(doc.Body().Html()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestWrapWithSimpleRemainder() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>Hello");
            Element p = doc.SelectFirst("p");
            Element body = ((Element)p.Parent());
            NUnit.Framework.Assert.IsNotNull(body);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("body", body.TagName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            p.Wrap("<div></div> There");
            Element div = ((Element)p.Parent());
            NUnit.Framework.Assert.IsNotNull(div);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("div", div.TagName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertSame(div, ((Element)p.Parent()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertSame(body, ((Element)div.Parent()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div><p>Hello</p></div>There", TextUtil.StripNewlines(
                doc.Body().Html()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestHasText() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>Hello</p><p></p></div>");
            Element div = doc.Select("div").First();
            Elements ps = doc.Select("p");
            NUnit.Framework.Assert.IsTrue(div.HasText());
            NUnit.Framework.Assert.IsTrue(ps.First().HasText());
            NUnit.Framework.Assert.IsFalse(ps.Last().HasText());
        }

        [NUnit.Framework.Test]
        public virtual void Dataset() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1 data-name=jsoup class=new data-package=jar>Hello</div><p id=2>Hello</p>"
                );
            Element div = doc.Select("div").First();
            IDictionary<String, String> dataset = div.Dataset();
            Org.Jsoup.Nodes.Attributes attributes = div.Attributes();
            // size, get, set, add, remove
            NUnit.Framework.Assert.AreEqual(2, dataset.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("jsoup", SharpenRuntime.JavaMap.Get(dataset, "name"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("jar", SharpenRuntime.JavaMap.Get(dataset, "package"), 
                failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.JavaMap.Put(dataset, "name", "jsoup updated");
            SharpenRuntime.JavaMap.Put(dataset, "language", "java");
            SharpenRuntime.JavaMap.Remove(dataset, "package");
            NUnit.Framework.Assert.AreEqual(2, dataset.Count);
            NUnit.Framework.Assert.AreEqual(4, attributes.Size());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("jsoup updated", attributes.Get("data-name"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("jsoup updated", SharpenRuntime.JavaMap.Get(dataset, "name"
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("java", attributes.Get("data-language"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("java", SharpenRuntime.JavaMap.Get(dataset, "language")
                , failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            attributes.Put("data-food", (String)"bacon");
            NUnit.Framework.Assert.AreEqual(3, dataset.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("bacon", SharpenRuntime.JavaMap.Get(dataset, "food"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            attributes.Put("data-", (String)"empty");
            SharpenRuntime.Testing.JavaAssertions.AssertNull(SharpenRuntime.JavaMap.Get(dataset, ""), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // data- is not a data attribute
            Element p = doc.Select("p").First();
            NUnit.Framework.Assert.AreEqual(0, p.Dataset().Count);
        }

        [NUnit.Framework.Test]
        public virtual void ParentlessToString() {
            Document doc = Org.Jsoup.Jsoup.Parse("<img src='foo'>");
            Element img = doc.Select("img").First();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<img src=\"foo\">", img.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            img.Remove();
            // lost its parent
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<img src=\"foo\">", img.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void OrphanDivToString() {
            Element orphan = new Element("div").Id("foo").Text("Hello");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div id=\"foo\">Hello</div>", orphan.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestClone() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One<p><span>Two</div>");
            Element p = doc.Select("p")[1];
            Element clone = ((Element)p.Clone());
            NUnit.Framework.Assert.IsNotNull(clone.parentNode);
            // should be a cloned document just containing this clone
            NUnit.Framework.Assert.AreEqual(1, clone.parentNode.ChildNodeSize());
            SharpenRuntime.Testing.JavaAssertions.AssertSame(clone.OwnerDocument(), clone.parentNode, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual(0, clone.siblingIndex);
            NUnit.Framework.Assert.AreEqual(1, p.siblingIndex);
            NUnit.Framework.Assert.IsNotNull(((Element)p.Parent()));
            clone.Append("<span>Three");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p><span>Two</span><span>Three</span></p>", TextUtil.StripNewlines
                (clone.OuterHtml()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div><p>One</p><p><span>Two</span></p></div>", TextUtil
                .StripNewlines(doc.Body().Html()), failure => new NUnit.Framework.AssertionException(failure.Message, 
                failure.InnerException));
            // not modified
            doc.Body().AppendChild(clone);
            // adopt
            NUnit.Framework.Assert.IsNotNull(((Element)clone.Parent()));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div><p>One</p><p><span>Two</span></p></div><p><span>Two</span><span>Three</span></p>"
                , TextUtil.StripNewlines(doc.Body().Html()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestClonesClassnames() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div class='one two'></div>");
            Element div = doc.Select("div").First();
            ICollection<String> classes = div.ClassNames();
            NUnit.Framework.Assert.AreEqual(2, classes.Count);
            NUnit.Framework.Assert.IsTrue(classes.Contains("one"));
            NUnit.Framework.Assert.IsTrue(classes.Contains("two"));
            Element copy = ((Element)div.Clone());
            ICollection<String> copyClasses = copy.ClassNames();
            NUnit.Framework.Assert.AreEqual(2, copyClasses.Count);
            NUnit.Framework.Assert.IsTrue(copyClasses.Contains("one"));
            NUnit.Framework.Assert.IsTrue(copyClasses.Contains("two"));
            SharpenRuntime.JavaSet.Add(copyClasses, "three");
            copyClasses.Remove("one");
            NUnit.Framework.Assert.IsTrue(classes.Contains("one"));
            NUnit.Framework.Assert.IsFalse(classes.Contains("three"));
            NUnit.Framework.Assert.IsFalse(copyClasses.Contains("one"));
            NUnit.Framework.Assert.IsTrue(copyClasses.Contains("three"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", div.Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", copy.Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestShallowClone() {
            String @base = "http://example.com/";
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1 class=one><p id=2 class=two>One", @base);
            Element d = doc.SelectFirst("div");
            Element p = doc.SelectFirst("p");
            TextNode t = p.TextNodes()[0];
            Element d2 = ((Element)d.ShallowClone());
            Element p2 = ((Element)p.ShallowClone());
            TextNode t2 = (TextNode)t.ShallowClone();
            NUnit.Framework.Assert.AreEqual(1, d.ChildNodeSize());
            NUnit.Framework.Assert.AreEqual(0, d2.ChildNodeSize());
            NUnit.Framework.Assert.AreEqual(1, p.ChildNodeSize());
            NUnit.Framework.Assert.AreEqual(0, p2.ChildNodeSize());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", p2.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One", t2.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("two", p2.ClassName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            p2.RemoveClass("two");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("two", p.ClassName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            d2.Append("<p id=3>Three");
            NUnit.Framework.Assert.AreEqual(1, d2.ChildNodeSize());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Three", d2.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One", d.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(@base, d2.BaseUri(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CloneRetainsParser() {
            Document htmlDoc = Org.Jsoup.Jsoup.Parse("<div><script></script></div>", Org.Jsoup.Parser.Parser.HtmlParser
                ());
            Document xmlDoc = Org.Jsoup.Jsoup.Parse("<div><script></script></div>", Org.Jsoup.Parser.Parser.XmlParser(
                ));
            Element hEl = htmlDoc.ExpectFirst("script");
            Element hEl2 = ((Element)hEl.Clone());
            SharpenRuntime.Testing.JavaAssertions.AssertNotSame(hEl, hEl2, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertNotSame(hEl.OwnerDocument(), hEl2.OwnerDocument(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertSame(hEl.OwnerDocument().Parser(), hEl2.OwnerDocument().Parser
                (), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            Document doc2 = ((Document)htmlDoc.Clone());
            SharpenRuntime.Testing.JavaAssertions.AssertNotSame(htmlDoc, doc2, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertSame(htmlDoc.Parser(), doc2.Parser(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            hEl2.Append("<foo></foo>");
            // we are inside a script, should be parsed as data
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<foo></foo>", hEl2.Data(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element xEl = xmlDoc.ExpectFirst("script");
            Element xEl2 = ((Element)xEl.Clone());
            xEl2.Append("<foo></foo>");
            // in XML, script doesn't mean anything, and so will be parsed as xml
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<script><foo></foo></script>", xEl2.OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestTagNameSet() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><i>Hello</i>");
            doc.Select("i").First().TagName("em");
            NUnit.Framework.Assert.AreEqual(0, doc.Select("i").Count);
            NUnit.Framework.Assert.AreEqual(1, doc.Select("em").Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<em>Hello</em>", doc.Select("div").First().Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestSetTag() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><em>Hello</em></div>");
            Element el = doc.ExpectFirst("em");
            el.Tag(new Org.Jsoup.Parser.Tag("I", Org.Jsoup.Parser.Parser.NamespaceHtml));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<I>Hello</I>", el.OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        // case-sensitive path
        [NUnit.Framework.Test]
        public virtual void TestHtmlContainsOuter() {
            Document doc = Org.Jsoup.Jsoup.Parse("<title>Check</title> <div>Hello there</div>");
            doc.GetOutputSettings().IndentAmount(0);
            NUnit.Framework.Assert.IsTrue(doc.Html().Contains(doc.Select("title").OuterHtml()));
            NUnit.Framework.Assert.IsTrue(doc.Html().Contains(doc.Select("div").OuterHtml()));
        }

        [NUnit.Framework.Test]
        public virtual void TestGetTextNodes() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One <span>Two</span> Three <br> Four</p>");
            IList<TextNode> textNodes = doc.Select("p").First().TextNodes();
            NUnit.Framework.Assert.AreEqual(3, textNodes.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One ", textNodes[0].Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(" Three ", textNodes[1].Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(" Four", textNodes[2].Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual(0, doc.Select("br").First().TextNodes().Count);
        }

        [NUnit.Framework.Test]
        public virtual void TestManipulateTextNodes() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One <span>Two</span> Three <br> Four</p>");
            Element p = doc.Select("p").First();
            IList<TextNode> textNodes = p.TextNodes();
            textNodes[1].Text(" three-more ");
            textNodes[2].SplitText(3).Text("-ur");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One Two three-more Fo-ur", p.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One three-more Fo-ur", p.OwnText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual(4, p.TextNodes().Count);
        }

        // grew because of split
        [NUnit.Framework.Test]
        public virtual void TestGetDataNodes() {
            Document doc = Org.Jsoup.Jsoup.Parse("<script>One Two</script> <style>Three Four</style> <p>Fix Six</p>");
            Element script = doc.Select("script").First();
            Element style = doc.Select("style").First();
            Element p = doc.Select("p").First();
            IList<DataNode> scriptData = script.DataNodes();
            NUnit.Framework.Assert.AreEqual(1, scriptData.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One Two", scriptData[0].GetWholeData(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            IList<DataNode> styleData = style.DataNodes();
            NUnit.Framework.Assert.AreEqual(1, styleData.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Three Four", styleData[0].GetWholeData(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            IList<DataNode> pData = p.DataNodes();
            NUnit.Framework.Assert.AreEqual(0, pData.Count);
        }

        [NUnit.Framework.Test]
        public virtual void ElementIsNotASiblingOfItself() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One<p>Two<p>Three</div>");
            Element p2 = doc.Select("p")[1];
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Two", p2.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Elements els = p2.SiblingElements();
            NUnit.Framework.Assert.AreEqual(2, els.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>One</p>", els[0].OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>Three</p>", els[1].OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestChildThrowsIndexOutOfBoundsOnMissing() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One</p><p>Two</p></div>");
            Element div = doc.Select("div").First();
            NUnit.Framework.Assert.AreEqual(2, div.Children().Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One", div.Child(0).Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            try {
                div.Child(3);
                SharpenRuntime.Testing.JavaAssertions.Fail<Object>("Should throw index out of bounds", failure => new NUnit.Framework.AssertionException(failure.Message
                    , failure.InnerException));
            }
            catch (ArgumentOutOfRangeException) {
            }
        }

        [NUnit.Framework.Test]
        public virtual void MoveByAppend() {
            // test for https://github.com/jhy/jsoup/issues/239
            // can empty an element and append its children to another element
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1>Text <p>One</p> Text <p>Two</p></div><div id=2></div>");
            Element div1 = doc.Select("div")[0];
            Element div2 = doc.Select("div")[1];
            NUnit.Framework.Assert.AreEqual(4, div1.ChildNodeSize());
            IList<Node> children = div1.ChildNodes();
            NUnit.Framework.Assert.AreEqual(4, children.Count);
            div2.InsertChildren(0, children);
            NUnit.Framework.Assert.AreEqual(4, children.Count);
            // children is NOT backed by div1.childNodes but a wrapper, so should still be 4 (but re-parented)
            NUnit.Framework.Assert.AreEqual(0, div1.ChildNodeSize());
            NUnit.Framework.Assert.AreEqual(4, div2.ChildNodeSize());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div id=\"1\"></div>\n<div id=\"2\">\n Text\n <p>One</p>\n Text\n <p>Two</p>\n</div>"
                , doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void InsertChildrenArgumentValidation() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1>Text <p>One</p> Text <p>Two</p></div><div id=2></div>");
            Element div1 = doc.Select("div")[0];
            Element div2 = doc.Select("div")[1];
            IList<Node> children = div1.ChildNodes();
            try {
                div2.InsertChildren(6, children);
                SharpenRuntime.Testing.JavaAssertions.Fail<Object>(failure => new NUnit.Framework.AssertionException(failure.Message
                    , failure.InnerException));
            }
            catch (ArgumentException) {
            }
            try {
                div2.InsertChildren(-5, children);
                SharpenRuntime.Testing.JavaAssertions.Fail<Object>(failure => new NUnit.Framework.AssertionException(failure.Message
                    , failure.InnerException));
            }
            catch (ArgumentException) {
            }
            try {
                div2.InsertChildren(0, SharpenRuntime.JavaCollections.ToCollection<Node>((System.Collections.Generic.IEnumerable
                    <Node>)null));
                SharpenRuntime.Testing.JavaAssertions.Fail<Object>(failure => new NUnit.Framework.AssertionException(failure.Message
                    , failure.InnerException));
            }
            catch (ArgumentException) {
            }
        }

        [NUnit.Framework.Test]
        public virtual void InsertChildrenAtPosition() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1>Text1 <p>One</p> Text2 <p>Two</p></div><div id=2>Text3 <p>Three</p></div>"
                );
            Element div1 = doc.Select("div")[0];
            Elements p1s = div1.Select("p");
            Element div2 = doc.Select("div")[1];
            NUnit.Framework.Assert.AreEqual(2, div2.ChildNodeSize());
            div2.InsertChildren(-1, p1s);
            NUnit.Framework.Assert.AreEqual(2, div1.ChildNodeSize());
            // moved two out
            NUnit.Framework.Assert.AreEqual(4, div2.ChildNodeSize());
            NUnit.Framework.Assert.AreEqual(3, p1s[1].SiblingIndex());
            // should be last
            IList<Node> els = new List<Node>();
            Element el1 = new Element(Org.Jsoup.Parser.Tag.ValueOf("span"), "").Text("Span1");
            Element el2 = new Element(Org.Jsoup.Parser.Tag.ValueOf("span"), "").Text("Span2");
            TextNode tn1 = new TextNode("Text4");
            SharpenRuntime.JavaList.Add(els, el1);
            SharpenRuntime.JavaList.Add(els, el2);
            SharpenRuntime.JavaList.Add(els, tn1);
            SharpenRuntime.Testing.JavaAssertions.AssertNull(((Element)el1.Parent()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            div2.InsertChildren(-2, els);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(div2, ((Element)el1.Parent()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual(7, div2.ChildNodeSize());
            NUnit.Framework.Assert.AreEqual(3, el1.SiblingIndex());
            NUnit.Framework.Assert.AreEqual(4, el2.SiblingIndex());
            NUnit.Framework.Assert.AreEqual(5, tn1.SiblingIndex());
        }

        [NUnit.Framework.Test]
        public virtual void InsertChildrenAsCopy() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1>Text <p>One</p> Text <p>Two</p></div><div id=2></div>");
            Element div1 = doc.Select("div")[0];
            Element div2 = doc.Select("div")[1];
            Elements ps = ((Elements)doc.Select("p").Clone());
            ps.First().Text("One cloned");
            div2.InsertChildren(-1, ps);
            NUnit.Framework.Assert.AreEqual(4, div1.ChildNodeSize());
            // not moved -- cloned
            NUnit.Framework.Assert.AreEqual(2, div2.ChildNodeSize());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div id=\"1\">\n Text\n <p>One</p>\n Text\n <p>Two</p>\n</div>\n<div id=\"2\">\n <p>One cloned</p>\n <p>Two</p>\n</div>"
                , doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestCssPath() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=\"id1\">A</div><div>B</div><div class=\"c1 c2\">C</div>");
            Element divA = doc.Select("div")[0];
            Element divB = doc.Select("div")[1];
            Element divC = doc.Select("div")[2];
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(divA.CssSelector(), "#id1", failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(divB.CssSelector(), "html > body > div:nth-child(2)", failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(divC.CssSelector(), "html > body > div.c1.c2", failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertSame(divA, doc.Select(divA.CssSelector()).First(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertSame(divB, doc.Select(divB.CssSelector()).First(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertSame(divC, doc.Select(divC.CssSelector()).First(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestCssPathDuplicateIds() {
            // https://github.com/jhy/jsoup/issues/1147 - multiple elements with same ID, use the non-ID form
            Document doc = Org.Jsoup.Jsoup.Parse("<article><div id=dupe>A</div><div id=dupe>B</div><div id=dupe class=c1>"
                );
            Element divA = doc.Select("div")[0];
            Element divB = doc.Select("div")[1];
            Element divC = doc.Select("div")[2];
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(divA.CssSelector(), "html > body > article > div:nth-child(1)"
                , failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(divB.CssSelector(), "html > body > article > div:nth-child(2)"
                , failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(divC.CssSelector(), "html > body > article > div.c1", failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertSame(divA, doc.Select(divA.CssSelector()).First(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertSame(divB, doc.Select(divB.CssSelector()).First(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertSame(divC, doc.Select(divC.CssSelector()).First(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CssSelectorEscaped() {
            // https://github.com/jhy/jsoup/issues/1742
            Document doc = Org.Jsoup.Jsoup.Parse("<p\\p>One</p\\p> <p id='one.two'>Two</p> <p class='one.two:three/four'>Three</p>"
                );
            Element one = doc.ExpectFirst("p\\\\p");
            Elements ps = doc.Select("p");
            Element two = ps[0];
            Element three = ps[1];
            String oneSelect = one.CssSelector();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("html > body > p\\\\p", oneSelect, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(one, doc.ExpectFirst(oneSelect), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            String twoSelect = two.CssSelector();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("#one\\.two", twoSelect, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(two, doc.ExpectFirst(twoSelect), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            String threeSelect = three.CssSelector();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("html > body > p.one\\.two\\:three\\/four", threeSelect
                , failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(three, doc.ExpectFirst(threeSelect), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CssEscapedAmp() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p class='\\&'>One</p>");
            Element one = doc.ExpectFirst(".\\\\\\&");
            // tested matches js querySelector
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One", one.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            String q = one.CssSelector();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("html > body > p.\\\\\\&", q, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(one, doc.ExpectFirst(q), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CssSelectorEscapedClass() {
            // example in https://github.com/jhy/jsoup/issues/838
            String html = "<div class='B\\&W\\?'><div class=test>Text</div></div>";
            Document parse = Org.Jsoup.Jsoup.Parse(html);
            Element el = parse.ExpectFirst(".test");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Text", el.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            String q = el.CssSelector();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("html > body > div.B\\\\\\&W\\\\\\? > div.test", q, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element found = parse.ExpectFirst(q);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(found, el, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestClassNames() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div class=\"c1 c2\">C</div>");
            Element div = doc.Select("div")[0];
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("c1 c2", div.ClassName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            ICollection<String> set1 = div.ClassNames();
            Object[] arr1 = set1.ToArray();
            NUnit.Framework.Assert.AreEqual(2, arr1.Length);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("c1", arr1[0], failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("c2", arr1[1], failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // Changes to the set should not be reflected in the Elements getters
            SharpenRuntime.JavaSet.Add(set1, "c3");
            NUnit.Framework.Assert.AreEqual(2, div.ClassNames().Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("c1 c2", div.ClassName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // Update the class names to a fresh set
            ICollection<String> newSet = new LinkedSet<String>();
            SharpenRuntime.JavaList.AddAll(newSet, set1);
            SharpenRuntime.JavaSet.Add(newSet, "c3");
            div.ClassNames(newSet);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("c1 c2 c3", div.ClassName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            ICollection<String> set2 = div.ClassNames();
            Object[] arr2 = set2.ToArray();
            NUnit.Framework.Assert.AreEqual(3, arr2.Length);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("c1", arr2[0], failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("c2", arr2[1], failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("c3", arr2[2], failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ClassNamesHandlesRoughWhitespaceAndDuplicates() {
            // Verifies classNames() uses HTML ASCII whitespace while handling rough class attributes.
            AssertClassNames(null);
            AssertClassNames("");
            AssertClassNames(" \t\n\r\f ");
            AssertClassNames("alpha", "alpha");
            AssertClassNames("  alpha  ", "alpha");
            AssertClassNames("alpha beta gamma", "alpha", "beta", "gamma");
            AssertClassNames("alpha  beta    gamma", "alpha", "beta", "gamma");
            AssertClassNames("alpha\tbeta\n\rgamma", "alpha", "beta", "gamma");
            AssertClassNames("alpha\r\nbeta\r\n\r\ngamma", "alpha", "beta", "gamma");
            AssertClassNames("alpha\fbeta\f\f gamma", "alpha", "beta", "gamma");
            AssertClassNames("alpha\u000Bbeta gamma", "alpha\u000Bbeta", "gamma");
            AssertClassNames("alpha beta alpha gamma beta", "alpha", "beta", "gamma");
            AssertClassNames("alpha\u00A0beta gamma", "alpha\u00A0beta", "gamma");
        }

        [NUnit.Framework.Test]
        public virtual void ClassListReturnsRawTokens() {
            // Verifies classList() uses HTML ASCII whitespace while preserving duplicate tokens.
            AssertClassList(null);
            AssertClassList("");
            AssertClassList(" \t\n\r\f ");
            AssertClassList("alpha", "alpha");
            AssertClassList("  alpha  ", "alpha");
            AssertClassList("alpha beta gamma", "alpha", "beta", "gamma");
            AssertClassList("alpha  beta    gamma", "alpha", "beta", "gamma");
            AssertClassList("alpha\tbeta\n\rgamma", "alpha", "beta", "gamma");
            AssertClassList("alpha\r\nbeta\r\n\r\ngamma", "alpha", "beta", "gamma");
            AssertClassList("alpha\fbeta\f\f gamma", "alpha", "beta", "gamma");
            AssertClassList("alpha\u000Bbeta gamma", "alpha\u000Bbeta", "gamma");
            AssertClassList("alpha beta alpha gamma beta", "alpha", "beta", "alpha", "gamma", "beta");
            AssertClassList("alpha\u00A0beta gamma", "alpha\u00A0beta", "gamma");
        }

        [NUnit.Framework.Test]
        public virtual void ClassListIsImmutable() {
            // Checks classList() returns immutable snapshots for empty, single, and multi-token results.
            Element empty = new Element("div");
            Element single = ((Element)new Element("div").Attr("class", "alpha"));
            Element multiple = ((Element)new Element("div").Attr("class", "alpha beta"));
            NUnit.Framework.Assert.Catch<NotSupportedException>(() => SharpenRuntime.JavaList.Add(empty.ClassList(), "gamma"
                ));
            NUnit.Framework.Assert.Catch<NotSupportedException>(() => SharpenRuntime.JavaList.Add(single.ClassList(), 
                "gamma"));
            NUnit.Framework.Assert.Catch<NotSupportedException>(() => SharpenRuntime.JavaList.Add(multiple.ClassList()
                , "gamma"));
        }

        /// <summary>Checks classNames() output order for a single raw class attribute value.</summary>
        private static void AssertClassNames(String classAttr, params String[] expected) {
            Element div = new Element("div");
            if (classAttr != null) {
                div.Attr("class", classAttr);
            }
            NUnit.Framework.Assert.AreEqual(expected, div.ClassNames().ToArray());
        }

        /// <summary>Checks classList() output order for a single raw class attribute value.</summary>
        private static void AssertClassList(String classAttr, params String[] expected) {
            Element div = new Element("div");
            if (classAttr != null) {
                div.Attr("class", classAttr);
            }
            NUnit.Framework.Assert.AreEqual(expected, div.ClassList().ToArray());
        }

        [NUnit.Framework.Test]
        public virtual void TestHashAndEqualsAndValue() {
            // .equals and hashcode are identity. value is content.
            String doc1 = "<div id=1><p class=one>One</p><p class=one>One</p><p class=one>Two</p><p class=two>One</p></div>"
                 + "<div id=2><p class=one>One</p><p class=one>One</p><p class=one>Two</p><p class=two>One</p></div>";
            Document doc = Org.Jsoup.Jsoup.Parse(doc1);
            Elements els = doc.Select("p");
            /*
            for (Element el : els) {
            System.out.println(el.hashCode() + " - " + el.outerHtml());
            }
            
            0 1534787905 - <p class="one">One</p>
            1 1534787905 - <p class="one">One</p>
            2 1539683239 - <p class="one">Two</p>
            3 1535455211 - <p class="two">One</p>
            4 1534787905 - <p class="one">One</p>
            5 1534787905 - <p class="one">One</p>
            6 1539683239 - <p class="one">Two</p>
            7 1535455211 - <p class="two">One</p>
            */
            NUnit.Framework.Assert.AreEqual(8, els.Count);
            Element e0 = els[0];
            Element e1 = els[1];
            Element e2 = els[2];
            Element e3 = els[3];
            Element e4 = els[4];
            Element e5 = els[5];
            Element e6 = els[6];
            Element e7 = els[7];
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(e0, e0, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.IsTrue(e0.HasSameValue(e1));
            NUnit.Framework.Assert.IsTrue(e0.HasSameValue(e4));
            NUnit.Framework.Assert.IsTrue(e0.HasSameValue(e5));
            SharpenRuntime.Testing.JavaAssertions.AssertNotEquals(e0, e2, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.IsFalse(e0.HasSameValue(e2));
            NUnit.Framework.Assert.IsFalse(e0.HasSameValue(e3));
            NUnit.Framework.Assert.IsFalse(e0.HasSameValue(e6));
            NUnit.Framework.Assert.IsFalse(e0.HasSameValue(e7));
            NUnit.Framework.Assert.AreEqual(e0.GetHashCode(), e0.GetHashCode());
            NUnit.Framework.Assert.AreNotEqual(e0.GetHashCode(), (e2.GetHashCode()));
            NUnit.Framework.Assert.AreNotEqual(e0.GetHashCode(), (e3).GetHashCode());
            NUnit.Framework.Assert.AreNotEqual(e0.GetHashCode(), (e6).GetHashCode());
            NUnit.Framework.Assert.AreNotEqual(e0.GetHashCode(), (e7).GetHashCode());
        }

        [NUnit.Framework.Test]
        public virtual void TestRelativeUrls() {
            String html = "<body><a href='./one.html'>One</a> <a href='two.html'>two</a> <a href='../three.html'>Three</a> <a href='//example2.com/four/'>Four</a> <a href='https://example2.com/five/'>Five</a> <a>Six</a> <a href=''>Seven</a>";
            Document doc = Org.Jsoup.Jsoup.Parse(html, "http://example.com/bar/");
            Elements els = doc.Select("a");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("http://example.com/bar/one.html", els[0].AbsUrl("href"
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("http://example.com/bar/two.html", els[1].AbsUrl("href"
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("http://example.com/three.html", els[2].AbsUrl("href"), 
                failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("http://example2.com/four/", els[3].AbsUrl("href"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("https://example2.com/five/", els[4].AbsUrl("href"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", els[5].AbsUrl("href"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("http://example.com/bar/", els[6].AbsUrl("href"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestRelativeIdnUrls() {
            String idn = "https://www.测试.测试/";
            String idnFoo = idn + "foo.html?bar";
            Document doc = Org.Jsoup.Jsoup.Parse("<a href=''>One</a><a href='/bar.html?qux'>Two</a>", idnFoo);
            Elements els = doc.Select("a");
            Element one = els[0];
            Element two = els[1];
            String hrefOne = one.AbsUrl("href");
            String hrefTwo = two.AbsUrl("href");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(idnFoo, hrefOne, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("https://www.测试.测试/bar.html?qux", hrefTwo, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void AppendMustCorrectlyMoveChildrenInsideOneParentElement() {
            Document doc = new Document("");
            Element body = doc.AppendElement("body");
            body.AppendElement("div1");
            body.AppendElement("div2");
            Element div3 = body.AppendElement("div3");
            div3.Text("Check");
            Element div4 = body.AppendElement("div4");
            List<Element> toMove = new List<Element>();
            SharpenRuntime.JavaList.Add(toMove, div3);
            SharpenRuntime.JavaList.Add(toMove, div4);
            body.InsertChildren(0, toMove);
            String result = SharpenRuntime.JavaString.ReplaceAll(doc.ToString(), "\\s+", "");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<body><div3>Check</div3><div4></div4><div1></div1><div2></div2></body>"
                , result, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestHashcodeIsStableWithContentChanges() {
            Element root = new Element(Org.Jsoup.Parser.Tag.ValueOf("root"), "");
            HashSet<Element> set = new HashSet<Element>();
            // Add root node:
            SharpenRuntime.JavaSet.Add(set, root);
            root.AppendChild(new Element(Org.Jsoup.Parser.Tag.ValueOf("a"), ""));
            NUnit.Framework.Assert.IsTrue(set.Contains(root));
        }

        [NUnit.Framework.Test]
        public virtual void TestNamespacedElements() {
            // Namespaces with ns:tag in HTML must be translated to ns|tag in CSS.
            String html = "<html><body><fb:comments /></body></html>";
            Document doc = Org.Jsoup.Jsoup.Parse(html, "http://example.com/bar/");
            Elements els = doc.Select("fb|comments");
            NUnit.Framework.Assert.AreEqual(1, els.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("html > body > fb|comments", els[0].CssSelector(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestChainedRemoveAttributes() {
            String html = "<a one two three four>Text</a>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element a = doc.Select("a").First();
            ((Element)((Element)((Element)((Element)((Element)a.RemoveAttr("zero")).RemoveAttr("one")).RemoveAttr("two"
                )).RemoveAttr("three")).RemoveAttr("four")).RemoveAttr("five");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a>Text</a>", a.OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestLoopedRemoveAttributes() {
            String html = "<a one two three four>Text</a><p foo>Two</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            foreach (Element el in doc.GetAllElements()) {
                el.ClearAttributes();
            }
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a>Text</a>\n<p>Two</p>", doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestIs() {
            String html = "<div><p>One <a class=big>Two</a> Three</p><p>Another</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element p = doc.Select("p").First();
            NUnit.Framework.Assert.IsTrue(p.Is("p"));
            NUnit.Framework.Assert.IsFalse(p.Is("div"));
            NUnit.Framework.Assert.IsTrue(p.Is("p:has(a)"));
            NUnit.Framework.Assert.IsFalse(p.Is("a"));
            // does not descend
            NUnit.Framework.Assert.IsTrue(p.Is("p:first-child"));
            NUnit.Framework.Assert.IsFalse(p.Is("p:last-child"));
            NUnit.Framework.Assert.IsTrue(p.Is("*"));
            NUnit.Framework.Assert.IsTrue(p.Is("div p"));
            Element q = doc.Select("p").Last();
            NUnit.Framework.Assert.IsTrue(q.Is("p"));
            NUnit.Framework.Assert.IsTrue(q.Is("p ~ p"));
            NUnit.Framework.Assert.IsTrue(q.Is("p + p"));
            NUnit.Framework.Assert.IsTrue(q.Is("p:last-child"));
            NUnit.Framework.Assert.IsFalse(q.Is("p a"));
            NUnit.Framework.Assert.IsFalse(q.Is("a"));
        }

        [NUnit.Framework.Test]
        public virtual void TestEvalMethods() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One <a class=big>Two</a> Three</p><p>Another</p>");
            Element p = doc.SelectFirst(QueryParser.Parse(("p")));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One Three", p.OwnText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.IsTrue(p.Is(QueryParser.Parse("p")));
            Evaluator aEval = QueryParser.Parse("a");
            NUnit.Framework.Assert.IsFalse(p.Is(aEval));
            Element a = p.SelectFirst(aEval);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("div", a.Closest(QueryParser.Parse("div:has( > p)")).TagName
                (), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            Element body = p.Closest(QueryParser.Parse("body"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("body", body.NodeName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestClosest() {
            String html = "<article>\n" + "  <div id=div-01>Here is div-01\n" + "    <div id=div-02>Here is div-02\n" 
                + "      <div id=div-03>Here is div-03</div>\n" + "    </div>\n" + "  </div>\n" + "</article>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element el = doc.SelectFirst("#div-03");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Here is div-03", el.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("div-03", el.Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("div-02", el.Closest("#div-02").Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(el, el.Closest("div div"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // closest div in a div is itself
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("div-01", el.Closest("article > div").Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("article", el.Closest(":not(div)").TagName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertNull(el.Closest("p"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ElementByTagName() {
            Element a = new Element("P");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("P", a.TagName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestChildrenElements() {
            String html = "<div><p><a>One</a></p><p><a>Two</a></p>Three</div><span>Four</span><foo></foo><img>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element div = doc.Select("div").First();
            Element p = doc.Select("p").First();
            Element span = doc.Select("span").First();
            Element foo = doc.Select("foo").First();
            Element img = doc.Select("img").First();
            Elements docChildren = div.Children();
            NUnit.Framework.Assert.AreEqual(2, docChildren.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p><a>One</a></p>", docChildren[0].OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p><a>Two</a></p>", docChildren[1].OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual(3, div.ChildNodes().Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Three", div.ChildNodes()[2].OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual(1, p.Children().Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One", p.Children().Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual(0, span.Children().Count);
            NUnit.Framework.Assert.AreEqual(1, span.ChildNodes().Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Four", span.ChildNodes()[0].OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual(0, foo.Children().Count);
            NUnit.Framework.Assert.AreEqual(0, foo.ChildNodes().Count);
            NUnit.Framework.Assert.AreEqual(0, img.Children().Count);
            NUnit.Framework.Assert.AreEqual(0, img.ChildNodes().Count);
        }

        [NUnit.Framework.Test]
        public virtual void TestShadowElementsAreUpdated() {
            String html = "<div><p><a>One</a></p><p><a>Two</a></p>Three</div><span>Four</span><foo></foo><img>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element div = doc.Select("div").First();
            Elements els = div.Children();
            IList<Node> nodes = div.ChildNodes();
            NUnit.Framework.Assert.AreEqual(2, els.Count);
            // the two Ps
            NUnit.Framework.Assert.AreEqual(3, nodes.Count);
            // the "Three" textnode
            Element p3 = new Element("p").Text("P3");
            Element p4 = new Element("p").Text("P4");
            div.InsertChildren(1, p3);
            div.InsertChildren(3, p4);
            Elements els2 = div.Children();
            // first els should not have changed
            NUnit.Framework.Assert.AreEqual(2, els.Count);
            NUnit.Framework.Assert.AreEqual(4, els2.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p><a>One</a></p>\n" + "<p>P3</p>\n" + "<p><a>Two</a></p>\n"
                 + "<p>P4</p>\nThree", div.Html(), failure => new NUnit.Framework.AssertionException(failure.Message, 
                failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("P3", els2[1].Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("P4", els2[3].Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            p3.After("<span>Another</span");
            Elements els3 = div.Children();
            NUnit.Framework.Assert.AreEqual(5, els3.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("span", els3[2].TagName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Another", els3[2].Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p><a>One</a></p>\n" + "<p>P3</p>\n" + "<span>Another</span>\n"
                 + "<p><a>Two</a></p>\n" + "<p>P4</p>\n" + "Three", div.Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ShadowChildrenOnClone() {
            // https://github.com/jhy/jsoup/issues/2334
            String listHtml = "<ul>" + "<li><h2>initial1</h2></li>" + "</ul>";
            Document origDoc = Org.Jsoup.Jsoup.ParseBodyFragment(listHtml);
            origDoc.Body().Children().First();
            Document cloneDoc = ((Document)origDoc.Clone());
            Element ulEl = cloneDoc.Body().ExpectFirst("ul");
            for (int i = 0; i < ulEl.Children().Count; i++) {
                ulEl.Child(i).Children();
            }
            int growthSize = 3;
            Element liEl = ulEl.FirstElementChild();
            NUnit.Framework.Assert.IsNotNull(liEl);
            while (ulEl.Children().Count < growthSize) {
                ulEl.AppendChild(((Element)liEl.Clone()));
            }
            Elements listItems = ulEl.Children();
            for (int i = 0; i < listItems.Count; i++) {
                Element item = listItems[i];
                Element h2 = item.Child(0);
                h2.Text("other text " + i);
            }
            NUnit.Framework.Assert.IsFalse(ulEl.Text().Contains("initial"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("other text 0 other text 1 other text 2", ulEl.Text(), 
                failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ClassNamesAndAttributeNameIsCaseInsensitive() {
            String html = "<p Class='SomeText AnotherText'>One</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element p = doc.Select("p").First();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("SomeText AnotherText", p.ClassName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.IsTrue(p.ClassNames().Contains("SomeText"));
            NUnit.Framework.Assert.IsTrue(p.ClassNames().Contains("AnotherText"));
            NUnit.Framework.Assert.IsTrue(p.HasClass("SomeText"));
            NUnit.Framework.Assert.IsTrue(p.HasClass("sometext"));
            NUnit.Framework.Assert.IsTrue(p.HasClass("AnotherText"));
            NUnit.Framework.Assert.IsTrue(p.HasClass("anothertext"));
            Element p1 = doc.Select(".SomeText").First();
            Element p2 = doc.Select(".sometext").First();
            Element p3 = doc.Select("[class=SomeText AnotherText]").First();
            Element p4 = doc.Select("[Class=SomeText AnotherText]").First();
            Element p5 = doc.Select("[class=sometext anothertext]").First();
            Element p6 = doc.Select("[class=SomeText AnotherText]").First();
            Element p7 = doc.Select("[class^=sometext]").First();
            Element p8 = doc.Select("[class$=nothertext]").First();
            Element p9 = doc.Select("[class^=sometext]").First();
            Element p10 = doc.Select("[class$=AnotherText]").First();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One", p1.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(p1, p2, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(p1, p3, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(p1, p4, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(p1, p5, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(p1, p6, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(p1, p7, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(p1, p8, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(p1, p9, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(p1, p10, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestAppendTo() {
            String parentHtml = "<div class='a'></div>";
            String childHtml = "<div class='b'></div><p>Two</p>";
            Document parentDoc = Org.Jsoup.Jsoup.Parse(parentHtml);
            Element parent = parentDoc.Body();
            Document childDoc = Org.Jsoup.Jsoup.Parse(childHtml);
            Element div = childDoc.Select("div").First();
            Element p = childDoc.Select("p").First();
            Element appendTo1 = div.AppendTo(parent);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(div, appendTo1, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element appendTo2 = p.AppendTo(div);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(p, appendTo2, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div class=\"a\"></div>\n<div class=\"b\">\n <p>Two</p>\n</div>"
                , parentDoc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", childDoc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        // got moved out
        [NUnit.Framework.Test]
        public virtual void TestNormalizesNbspInText() {
            String escaped = "You can't always get what you&nbsp;want.";
            String withNbsp = "You can't always get what you want.";
            // there is an nbsp char in there
            Document doc = Org.Jsoup.Jsoup.Parse("<p>" + escaped);
            Element p = doc.Select("p").First();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("You can't always get what you want.", p.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // text is normalized
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>" + escaped + "</p>", p.OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // html / whole text keeps &nbsp;
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(withNbsp, p.TextNodes()[0].GetWholeText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual(160, withNbsp[29]);
            Element matched = doc.Select("p:contains(get what you want)").First();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("p", matched.NodeName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.IsTrue(matched.Is(":containsOwn(get what you want)"));
        }

        [NUnit.Framework.Test]
        public virtual void TestNormalizesInvisiblesInText() {
            String escaped = "This&shy;is&#x200b;one&shy;long&shy;word";
            String decoded = "This\u00ADis\u200Bone\u00ADlong\u00ADword";
            // browser would not display those soft hyphens / other chars, so we don't want them in the text
            Document doc = Org.Jsoup.Jsoup.Parse("<p>" + escaped);
            Element p = doc.Select("p").First();
            doc.GetOutputSettings().Charset("ascii");
            // so that the outer html is easier to see with escaped invisibles
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Thisisonelongword", p.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // text is normalized
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>" + escaped + "</p>", p.OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // html / whole text keeps &shy etc;
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(decoded, p.TextNodes()[0].GetWholeText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element matched = doc.Select("p:contains(Thisisonelongword)").First();
            // really just oneloneword, no invisibles
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("p", matched.NodeName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.IsTrue(matched.Is(":containsOwn(Thisisonelongword)"));
        }

        [NUnit.Framework.Test]
        public virtual void TestRemoveBeforeIndex() {
            Document doc = Org.Jsoup.Jsoup.Parse("<html><body><div><p>before1</p><p>before2</p><p>XXX</p><p>after1</p><p>after2</p></div></body></html>"
                , "");
            Element body = doc.Select("body").First();
            Elements elems = body.Select("p:matchesOwn(XXX)");
            Element xElem = elems.First();
            Elements beforeX = ((Element)xElem.Parent()).GetElementsByIndexLessThan(xElem.ElementSiblingIndex());
            foreach (Element p in beforeX) {
                p.Remove();
            }
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<body><div><p>XXX</p><p>after1</p><p>after2</p></div></body>"
                , TextUtil.StripNewlines(body.OuterHtml()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestRemoveAfterIndex() {
            Document doc2 = Org.Jsoup.Jsoup.Parse("<html><body><div><p>before1</p><p>before2</p><p>XXX</p><p>after1</p><p>after2</p></div></body></html>"
                , "");
            Element body = doc2.Select("body").First();
            Elements elems = body.Select("p:matchesOwn(XXX)");
            Element xElem = elems.First();
            Elements afterX = ((Element)xElem.Parent()).GetElementsByIndexGreaterThan(xElem.ElementSiblingIndex());
            foreach (Element p in afterX) {
                p.Remove();
            }
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<body><div><p>before1</p><p>before2</p><p>XXX</p></div></body>"
                , TextUtil.StripNewlines(body.OuterHtml()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void WhiteSpaceClassElement() {
            Org.Jsoup.Parser.Tag tag = Org.Jsoup.Parser.Tag.ValueOf("a");
            Org.Jsoup.Nodes.Attributes attribs = new Org.Jsoup.Nodes.Attributes();
            Element el = new Element(tag, "", attribs);
            attribs.Put("class", (String)"abc ");
            bool hasClass = el.HasClass("ab");
            NUnit.Framework.Assert.IsFalse(hasClass);
        }

        [NUnit.Framework.Test]
        public virtual void TestNextElementSiblingAfterClone() {
            // via https://github.com/jhy/jsoup/issues/951
            String html = "<!DOCTYPE html><html lang=\"en\"><head></head><body><div>Initial element</div></body></html>";
            String expectedText = "New element";
            String cloneExpect = "New element in clone";
            Document original = Org.Jsoup.Jsoup.Parse(html);
            Document clone = ((Document)original.Clone());
            Element originalElement = original.Body().Child(0);
            originalElement.After("<div>" + expectedText + "</div>");
            Element originalNextElementSibling = originalElement.NextElementSibling();
            Element originalNextSibling = (Element)originalElement.NextSibling();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(expectedText, originalNextElementSibling.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(expectedText, originalNextSibling.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element cloneElement = clone.Body().Child(0);
            cloneElement.After("<div>" + cloneExpect + "</div>");
            Element cloneNextElementSibling = cloneElement.NextElementSibling();
            Element cloneNextSibling = (Element)cloneElement.NextSibling();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(cloneExpect, cloneNextElementSibling.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(cloneExpect, cloneNextSibling.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestRemovingEmptyClassAttributeWhenLastClassRemoved() {
            // https://github.com/jhy/jsoup/issues/947
            Document doc = Org.Jsoup.Jsoup.Parse("<img class=\"one two\" />");
            Element img = doc.Select("img").First();
            img.RemoveClass("one");
            img.RemoveClass("two");
            NUnit.Framework.Assert.IsFalse(doc.Body().Html().Contains("class=\"\""));
        }

        [NUnit.Framework.Test]
        public virtual void BooleanAttributeOutput() {
            Document doc = Org.Jsoup.Jsoup.Parse("<img src=foo noshade='' nohref async=async autofocus=false>");
            Element img = doc.SelectFirst("img");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<img src=\"foo\" noshade nohref async autofocus=\"false\">"
                , img.OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TextHasSpaceAfterBlockTags() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div>One</div>Two");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One Two", doc.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TextHasSpaceBetweenDivAndCenterTags() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div>One</div><div>Two</div><center>Three</center><center>Four</center>"
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One Two Three Four", doc.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestNextElementSiblings() {
            Document doc = Org.Jsoup.Jsoup.Parse("<ul id='ul'>" + "<li id='a'>a</li>" + "<li id='b'>b</li>" + "<li id='c'>c</li>"
                 + "</ul> Not An Element but a node" + "<div id='div'>" + "<li id='d'>d</li>" + "</div>");
            Element element = doc.GetElementById("a");
            Elements elementSiblings = element.NextElementSiblings();
            NUnit.Framework.Assert.IsNotNull(elementSiblings);
            NUnit.Framework.Assert.AreEqual(2, elementSiblings.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("b", elementSiblings[0].Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("c", elementSiblings[1].Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element element1 = doc.GetElementById("b");
            IList<Element> elementSiblings1 = element1.NextElementSiblings();
            NUnit.Framework.Assert.IsNotNull(elementSiblings1);
            NUnit.Framework.Assert.AreEqual(1, elementSiblings1.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("c", elementSiblings1[0].Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element element2 = doc.GetElementById("c");
            IList<Element> elementSiblings2 = element2.NextElementSiblings();
            NUnit.Framework.Assert.AreEqual(0, elementSiblings2.Count);
            Element ul = doc.GetElementById("ul");
            IList<Element> elementSiblings3 = ul.NextElementSiblings();
            NUnit.Framework.Assert.IsNotNull(elementSiblings3);
            NUnit.Framework.Assert.AreEqual(1, elementSiblings3.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("div", elementSiblings3[0].Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element div = doc.GetElementById("div");
            IList<Element> elementSiblings4 = div.NextElementSiblings();
            NUnit.Framework.Assert.AreEqual(0, elementSiblings4.Count);
        }

        [NUnit.Framework.Test]
        public virtual void TestPreviousElementSiblings() {
            Document doc = Org.Jsoup.Jsoup.Parse("<ul id='ul'>" + "<li id='a'>a</li>" + "<li id='b'>b</li>" + "<li id='c'>c</li>"
                 + "</ul>" + "<div id='div'>" + "<li id='d'>d</li>" + "</div>");
            Element element = doc.GetElementById("b");
            Elements elementSiblings = element.PreviousElementSiblings();
            NUnit.Framework.Assert.IsNotNull(elementSiblings);
            NUnit.Framework.Assert.AreEqual(1, elementSiblings.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("a", elementSiblings[0].Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element element1 = doc.GetElementById("a");
            IList<Element> elementSiblings1 = element1.PreviousElementSiblings();
            NUnit.Framework.Assert.AreEqual(0, elementSiblings1.Count);
            Element element2 = doc.GetElementById("c");
            IList<Element> elementSiblings2 = element2.PreviousElementSiblings();
            NUnit.Framework.Assert.IsNotNull(elementSiblings2);
            NUnit.Framework.Assert.AreEqual(2, elementSiblings2.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("b", elementSiblings2[0].Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("a", elementSiblings2[1].Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element ul = doc.GetElementById("ul");
            IList<Element> elementSiblings3 = ul.PreviousElementSiblings();
            NUnit.Framework.Assert.AreEqual(0, elementSiblings3.Count);
        }

        [NUnit.Framework.Test]
        public virtual void TestClearAttributes() {
            Element el = ((Element)new Element("a").Attr("href", "http://example.com")).Text("Hello");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a href=\"http://example.com\">Hello</a>", el.OuterHtml
                (), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            Element el2 = ((Element)el.ClearAttributes());
            // really just force testing the return type is Element
            SharpenRuntime.Testing.JavaAssertions.AssertSame(el, el2, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a>Hello</a>", el2.OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestRemoveAttr() {
            Element el = ((Element)((Element)new Element("a").Attr("href", "http://example.com")).Attr("id", "1")).Text
                ("Hello");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a href=\"http://example.com\" id=\"1\">Hello</a>", el
                .OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            Element el2 = ((Element)el.RemoveAttr("href"));
            // really just force testing the return type is Element
            SharpenRuntime.Testing.JavaAssertions.AssertSame(el, el2, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a id=\"1\">Hello</a>", el2.OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestRoot() {
            Element el = new Element("a");
            el.Append("<span>Hello</span>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a><span>Hello</span></a>", el.OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element span = el.SelectFirst("span");
            NUnit.Framework.Assert.IsNotNull(span);
            Element el2 = ((Element)span.Root());
            SharpenRuntime.Testing.JavaAssertions.AssertSame(el, el2, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One<p>Two<p>Three");
            Element div = doc.SelectFirst("div");
            SharpenRuntime.Testing.JavaAssertions.AssertSame(doc, ((Element)div.Root()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertSame(doc, div.OwnerDocument(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestTraverse() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One<p>Two<p>Three");
            Element div = doc.SelectFirst("div");
            NUnit.Framework.Assert.IsNotNull(div);
            SharpenRuntime.JavaAtomicInteger counter = new SharpenRuntime.JavaAtomicInteger(0);
            Element div2 = ((Element)div.Traverse(new _NodeVisitor_2232(counter)));
            NUnit.Framework.Assert.AreEqual(7, counter.Get());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(div2, div, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        private sealed class _NodeVisitor_2232 : NodeVisitor {
            public _NodeVisitor_2232(SharpenRuntime.JavaAtomicInteger counter) {
                this.counter = counter;
            }

            public override void Head(Node node, int depth) {
                counter.IncrementAndGet();
            }

            public override void Tail(Node node, int depth) {
            }

            private readonly SharpenRuntime.JavaAtomicInteger counter;
        }

        [NUnit.Framework.Test]
        public virtual void TestTraverseLambda() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One<p>Two<p>Three");
            Element div = doc.SelectFirst("div");
            NUnit.Framework.Assert.IsNotNull(div);
            SharpenRuntime.JavaAtomicInteger counter = new SharpenRuntime.JavaAtomicInteger(0);
            Element div2 = ((Element)div.Traverse(new _LambdaAdapter89953((node, depth) => counter.IncrementAndGet()))
                );
            NUnit.Framework.Assert.AreEqual(7, counter.Get());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(div2, div, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        private sealed class _LambdaAdapter89953 : NodeVisitor {
            private System.Action<Node, int> callback;

            public _LambdaAdapter89953(System.Action<Node, int> callback) {
                this.callback = callback;
            }

            public override void Head(Node arg0, int arg1) {
                callback(arg0, arg1);
            }
        }

        [NUnit.Framework.Test]
        public virtual void TestFilterCallReturnsElement() {
            // doesn't actually test the filter so much as the return type for Element. See node.nodeFilter for an actual test
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One<p>Two<p>Three");
            Element div = doc.SelectFirst("div");
            NUnit.Framework.Assert.IsNotNull(div);
            Element div2 = ((Element)div.Filter(new _NodeFilter_2267()));
            SharpenRuntime.Testing.JavaAssertions.AssertSame(div, div2, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        private sealed class _NodeFilter_2267 : NodeFilter {
            public _NodeFilter_2267() {
            }

            public override NodeFilter.FilterResult Head(Node node, int depth) {
                return NodeFilter.FilterResult.CONTINUE;
            }

            public override NodeFilter.FilterResult Tail(Node node, int depth) {
                return NodeFilter.FilterResult.CONTINUE;
            }
        }

        [NUnit.Framework.Test]
        public virtual void TestFilterAsLambda() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One<p id=2>Two<p>Three");
            doc.Filter(new _LambdaAdapter90918((node, depth) => node.Attr("id").Equals("2") ? NodeFilter.FilterResult.
                REMOVE : NodeFilter.FilterResult.CONTINUE));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div><p>One</p><p>Three</p></div>", TextUtil.StripNewlines
                (doc.Body().Html()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        private sealed class _LambdaAdapter90918 : NodeFilter {
            private System.Func<Node, int, NodeFilter.FilterResult> callback;

            public _LambdaAdapter90918(System.Func<Node, int, NodeFilter.FilterResult> callback) {
                this.callback = callback;
            }

            public override NodeFilter.FilterResult Head(Node arg0, int arg1) {
                return callback(arg0, arg1);
            }
        }

        [NUnit.Framework.Test]
        public virtual void TestForEach() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>Hello</p></div><div>There</div><div id=1>Gone<p></div>");
            SharpenRuntime.JavaCollections.ForEach(doc, (el) => {
                if (el.Id().Equals("1")) {
                    el.Remove();
                }
                else {
                    if (el.Text().Equals("There")) {
                        el.Text("There Now");
                        el.Append("<p>Another</p>");
                    }
                }
            }
            );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div><p>Hello</p></div><div>There Now<p>Another</p></div>"
                , TextUtil.StripNewlines(doc.Body().Html()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void DoesntDeleteZWJWhenNormalizingText() {
            String text = "\uD83D\uDC69\u200D\uD83D\uDCBB\uD83E\uDD26\uD83C\uDFFB\u200D\u2642\uFE0F";
            Document doc = Org.Jsoup.Jsoup.Parse("<p>" + text + "</p><div>One&zwj;Two</div>");
            Element p = doc.SelectFirst("p");
            Element d = doc.SelectFirst("div");
            NUnit.Framework.Assert.AreEqual(12, p.Text().Length);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(text, p.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual(7, d.Text().Length);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One\u200DTwo", d.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element found = doc.SelectFirst("div:contains(One\u200DTwo)");
            NUnit.Framework.Assert.IsTrue(found.HasSameValue(d));
        }

        [NUnit.Framework.Test]
        public virtual void TestReparentSeperateNodes() {
            String html = "<div><p>One<p>Two";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element new1 = new Element("p").Text("Three");
            Element new2 = new Element("p").Text("Four");
            doc.Body().InsertChildren(-1, new1, new2);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div><p>One</p><p>Two</p></div><p>Three</p><p>Four</p>"
                , TextUtil.StripNewlines(doc.Body().Html()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // note that these get moved from the above - as not copied
            doc.Body().InsertChildren(0, new1, new2);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>Three</p><p>Four</p><div><p>One</p><p>Two</p></div>"
                , TextUtil.StripNewlines(doc.Body().Html()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            doc.Body().InsertChildren(0, ((Element)new2.Clone()), ((Element)new1.Clone()));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>Four</p><p>Three</p><p>Three</p><p>Four</p><div><p>One</p><p>Two</p></div>"
                , TextUtil.StripNewlines(doc.Body().Html()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // shifted to end
            doc.Body().AppendChild(new1);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>Four</p><p>Three</p><p>Four</p><div><p>One</p><p>Two</p></div><p>Three</p>"
                , TextUtil.StripNewlines(doc.Body().Html()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestNotActuallyAReparent() {
            // prep
            String html = "<div>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element div = doc.SelectFirst("div");
            Element new1 = new Element("p").Text("One");
            Element new2 = new Element("p").Text("Two");
            div.AddChildren(new1, new2);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div><p>One</p><p>Two</p></div>", TextUtil.StripNewlines
                (div.OuterHtml()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            // and the issue setup:
            Element new3 = new Element("p").Text("Three");
            Element wrap = new Element("nav");
            wrap.AddChildren(0, new1, new3);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<nav><p>One</p><p>Three</p></nav>", TextUtil.StripNewlines
                (wrap.OuterHtml()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            div.AddChildren(wrap);
            // now should be that One moved into wrap, leaving Two in div.
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div><p>Two</p><nav><p>One</p><p>Three</p></nav></div>"
                , TextUtil.StripNewlines(div.OuterHtml()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div><p>Two</p><nav><p>One</p><p>Three</p></nav></div>"
                , TextUtil.StripNewlines(div.OuterHtml()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestChildSizeWithMixedContent() {
            Document doc = Org.Jsoup.Jsoup.Parse("<table><tbody>\n<tr>\n<td>15:00</td>\n<td>sport</td>\n</tr>\n</tbody></table>"
                );
            Element row = doc.SelectFirst("table tbody tr");
            NUnit.Framework.Assert.AreEqual(2, row.ChildrenSize());
            NUnit.Framework.Assert.AreEqual(5, row.ChildNodeSize());
        }

        [NUnit.Framework.Test]
        public virtual void IsBlock() {
            String html = "<div><p><span>Hello</span>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            NUnit.Framework.Assert.IsTrue(doc.SelectFirst("div").IsBlock());
            NUnit.Framework.Assert.IsTrue(doc.SelectFirst("p").IsBlock());
            NUnit.Framework.Assert.IsFalse(doc.SelectFirst("span").IsBlock());
        }

        [NUnit.Framework.Test]
        public virtual void TestScriptTextHtmlSetAsData() {
            String src = "var foo = 5 < 2;\nvar bar = 1 && 2;";
            String html = "<script>" + src + "</script>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element el = doc.SelectFirst("script");
            NUnit.Framework.Assert.IsNotNull(el);
            ValidateScriptContents(src, el);
            src = "var foo = 4 < 2;\nvar bar > 1 && 2;";
            el.Html(src);
            ValidateScriptContents(src, el);
            // special case for .text (in HTML; in XML will just be regular text)
            el.Text(src);
            ValidateScriptContents(src, el);
            // XML, no special treatment, get escaped correctly
            Document xml = Org.Jsoup.Parser.Parser.XmlParser().ParseInput(html, "");
            Element xEl = xml.SelectFirst("script");
            NUnit.Framework.Assert.IsNotNull(xEl);
            src = "var foo = 5 < 2;\nvar bar = 1 && 2;";
            String escaped = "var foo = 5 &lt; 2;\nvar bar = 1 &amp;&amp; 2;";
            ValidateXmlScriptContents(xEl);
            xEl.Text(src);
            ValidateXmlScriptContents(xEl);
            xEl.Html(src);
            ValidateXmlScriptContents(xEl);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<script>var foo = 4 < 2;\nvar bar > 1 && 2;</script>", 
                el.OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<script>" + escaped + "</script>", xEl.OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        // escaped in xml as no special treatment
        [NUnit.Framework.Test]
        public virtual void TestShallowCloneToString() {
            // https://github.com/jhy/jsoup/issues/1410
            Document doc = Org.Jsoup.Jsoup.Parse("<p><i>Hello</i></p>");
            Element p = doc.SelectFirst("p");
            Element i = doc.SelectFirst("i");
            String pH = ((Element)p.ShallowClone()).ToString();
            String iH = ((Element)i.ShallowClone()).ToString();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p></p>", pH, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // shallow, so no I
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<i></i>", iH, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(p.OuterHtml(), p.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(i.OuterHtml(), i.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void StyleHtmlRoundTrips() {
            String styleContents = "foo < bar > qux {color:white;}";
            String html = "<head><style>" + styleContents + "</style></head>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element head = doc.Head();
            Element style = head.SelectFirst("style");
            NUnit.Framework.Assert.IsNotNull(style);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(styleContents, style.Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            style.Html(styleContents);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(styleContents, style.Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", style.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            style.Text(styleContents);
            // pushes the HTML, not the Text
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", style.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(styleContents, style.Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void MoveChildren() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One<p>Two<p>Three</div><div></div>");
            Elements divs = doc.Select("div");
            Element a = divs[0];
            Element b = divs[1];
            b.InsertChildren(-1, a.ChildNodes());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div></div>\n<div>\n <p>One</p>\n <p>Two</p>\n <p>Three</p>\n</div>"
                , doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void MoveChildrenToOuter() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One<p>Two<p>Three</div><div></div>");
            Elements divs = doc.Select("div");
            Element a = divs[0];
            Element b = doc.Body();
            b.InsertChildren(-1, a.ChildNodes());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div></div>\n<div></div>\n<p>One</p>\n<p>Two</p>\n<p>Three</p>"
                , doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void AppendChildren() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One<p>Two<p>Three</div><div><p>Four</div>");
            Elements divs = doc.Select("div");
            Element a = divs[0];
            Element b = divs[1];
            b.AppendChildren(a.ChildNodes());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div></div>\n<div>\n <p>Four</p>\n <p>One</p>\n <p>Two</p>\n <p>Three</p>\n</div>"
                , doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void PrependChildren() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One<p>Two<p>Three</div><div><p>Four</div>");
            Elements divs = doc.Select("div");
            Element a = divs[0];
            Element b = divs[1];
            b.PrependChildren(a.ChildNodes());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div></div>\n<div>\n <p>One</p>\n <p>Two</p>\n <p>Three</p>\n <p>Four</p>\n</div>"
                , doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void LoopMoveChildren() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One<p>Two<p>Three</div><div><p>Four</div>");
            Elements divs = doc.Select("div");
            Element a = divs[0];
            Element b = divs[1];
            Element outer = ((Element)b.Parent());
            NUnit.Framework.Assert.IsNotNull(outer);
            foreach (Node node in a.ChildNodes()) {
                outer.AppendChild(node);
            }
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div></div>\n<div>\n <p>Four</p>\n</div>\n<p>One</p>\n<p>Two</p>\n<p>Three</p>"
                , doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void AccessorsDoNotVivifyAttributes() {
            // internally, we don't want to create empty Attribute objects unless actually used for something
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p><a href=foo>One</a>");
            Element div = doc.SelectFirst("div");
            Element p = doc.SelectFirst("p");
            Element a = doc.SelectFirst("a");
            // should not create attributes
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", div.Attr("href"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            p.RemoveAttr("href");
            Elements hrefs = doc.Select("[href]");
            NUnit.Framework.Assert.AreEqual(1, hrefs.Count);
            NUnit.Framework.Assert.IsFalse(div.HasAttributes());
            NUnit.Framework.Assert.IsFalse(p.HasAttributes());
            NUnit.Framework.Assert.IsTrue(a.HasAttributes());
        }

        [NUnit.Framework.Test]
        public virtual void ChildNodesAccessorDoesNotVivify() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p></p>");
            Element p = doc.SelectFirst("p");
            NUnit.Framework.Assert.IsFalse(p.HasChildNodes());
            NUnit.Framework.Assert.AreEqual(0, p.ChildNodeSize());
            NUnit.Framework.Assert.AreEqual(0, p.ChildrenSize());
            IList<Node> childNodes = p.ChildNodes();
            NUnit.Framework.Assert.AreEqual(0, childNodes.Count);
            Elements children = p.Children();
            NUnit.Framework.Assert.AreEqual(0, children.Count);
            NUnit.Framework.Assert.IsFalse(p.HasChildNodes());
        }

        [NUnit.Framework.Test]
        public virtual void EmptyChildrenElementsIsModifiable() {
            // using unmodifiable empty in childElementList as short circuit, but people may be modifying Elements.
            Element p = new Element("p");
            Elements els = p.Children();
            NUnit.Framework.Assert.AreEqual(0, els.Count);
            SharpenRuntime.JavaList.Add(els, new Element("a"));
            NUnit.Framework.Assert.AreEqual(1, els.Count);
        }

        [NUnit.Framework.Test]
        public virtual void AttributeSizeDoesNotAutoVivify() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p></p>");
            Element p = doc.SelectFirst("p");
            NUnit.Framework.Assert.IsNotNull(p);
            NUnit.Framework.Assert.IsFalse(p.HasAttributes());
            NUnit.Framework.Assert.AreEqual(0, p.AttributesSize());
            NUnit.Framework.Assert.IsFalse(p.HasAttributes());
            p.Attr("foo", "bar");
            NUnit.Framework.Assert.AreEqual(1, p.AttributesSize());
            NUnit.Framework.Assert.IsTrue(p.HasAttributes());
            p.RemoveAttr("foo");
            NUnit.Framework.Assert.AreEqual(0, p.AttributesSize());
        }

        [NUnit.Framework.Test]
        public virtual void ClonedElementsHaveOwnerDocsAndIndependentSettings() {
            // https://github.com/jhy/jsoup/issues/763
            Document doc = Org.Jsoup.Jsoup.Parse("<div>Text</div><div>Two</div>");
            doc.GetOutputSettings().PrettyPrint(false);
            Element div = doc.SelectFirst("div");
            NUnit.Framework.Assert.IsNotNull(div);
            Node text = div.ChildNode(0);
            NUnit.Framework.Assert.IsNotNull(text);
            Element divClone = ((Element)div.Clone());
            Document docClone = divClone.OwnerDocument();
            NUnit.Framework.Assert.IsNotNull(docClone);
            NUnit.Framework.Assert.IsFalse(docClone.GetOutputSettings().PrettyPrint());
            SharpenRuntime.Testing.JavaAssertions.AssertNotSame(doc, docClone, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertSame(docClone, divClone.ChildNode(0).OwnerDocument(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // the cloned text has same owner doc as the cloned div
            doc.GetOutputSettings().PrettyPrint(true);
            NUnit.Framework.Assert.IsTrue(doc.GetOutputSettings().PrettyPrint());
            NUnit.Framework.Assert.IsFalse(docClone.GetOutputSettings().PrettyPrint());
            NUnit.Framework.Assert.AreEqual(1, docClone.Children().Count);
            // check did not get the second div as the owner's children
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(divClone, docClone.Child(0), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        // note not the head or the body -- not normalized
        private static IEnumerable<Document.OutputSettings> TestOutputSettings() {
            return SharpenRuntime.JavaStreams.Of(new Document.OutputSettings().PrettyPrint(true).IndentAmount(4), new 
                Document.OutputSettings().PrettyPrint(true).IndentAmount(1), new Document.OutputSettings().PrettyPrint
                (true).IndentAmount(4).Outline(true), new Document.OutputSettings().PrettyPrint(false));
        }

        [NUnit.Framework.TestCaseSource("TestOutputSettings")]
        public virtual void PrettySerializationRoundTrips(Document.OutputSettings settings) {
            // https://github.com/jhy/jsoup/issues/1688
            // tests that repeated html() and parse() does not accumulate errant spaces / newlines
            Document doc = Org.Jsoup.Jsoup.Parse("<div>\nFoo\n<p>\nBar\nqux</p></div>\n<script>\n alert('Hello!');\n</script>"
                );
            doc.GetOutputSettings(settings);
            String html = doc.Html();
            Document doc2 = Org.Jsoup.Jsoup.Parse(html);
            doc2.GetOutputSettings(settings);
            String html2 = doc2.Html();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(html, html2, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void PrettyPrintScriptsDoesNotGrowOnRepeat() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div>\nFoo\n<p>\nBar\nqux</p></div>\n<script>\n alert('Hello!');\n</script>"
                );
            Document.OutputSettings settings = doc.GetOutputSettings();
            settings.PrettyPrint(true).Outline(true).IndentAmount(4);
            String html = doc.Html();
            Document doc2 = Org.Jsoup.Jsoup.Parse(html);
            doc2.GetOutputSettings(settings);
            String html2 = doc2.Html();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(html, html2, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ElementBrText() {
            // testcase for https://github.com/jhy/jsoup/issues/1437
            String html = "<p>Hello<br>World</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            doc.GetOutputSettings().PrettyPrint(false);
            // otherwise html serializes as Hello<br>\n World.
            Element p = doc.Select("p").First();
            NUnit.Framework.Assert.IsNotNull(p);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(html, p.OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello World", p.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello\nWorld", p.WholeText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void WrapTextAfterBr() {
            // https://github.com/jhy/jsoup/issues/1858
            String html = "<p>Hello<br>there<br>now.</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>Hello\n <br>\n there\n <br>\n now.</p>", doc.Body()
                .Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void PrettyprintBrInBlock() {
            String html = "<div><br> </div>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div>\n <br>\n</div>", doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        // not div\n br\n \n/div
        [NUnit.Framework.Test]
        public virtual void PrettyprintBrWhenNotFirstChild() {
            // https://github.com/jhy/jsoup/issues/1911
            String h = "<div><p><br>Foo</p><br></div>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div>\n <p>\n  <br>\n  Foo\n </p>\n <br>\n</div>", doc
                .Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        // br gets wrapped
        [NUnit.Framework.Test]
        public virtual void PreformatFlowsToChildTextNodes() {
            // https://github.com/jhy/jsoup/issues/1776
            String html = "<div><pre>One\n<span>\nTwo</span>\n <span>  \nThree</span>\n <span>Four <span>Five</span>\n  Six\n</pre>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            doc.GetOutputSettings().IndentAmount(2).PrettyPrint(true);
            Element div = doc.SelectFirst("div");
            NUnit.Framework.Assert.IsNotNull(div);
            String actual = div.OuterHtml();
            String expect = "<div>\n" + "  <pre>One\n" + "<span>\n" + "Two</span>\n" + " <span>  \n" + "Three</span>\n"
                 + " <span>Four <span>Five</span>\n" + "  Six\n" + "</span></pre>\n" + "</div>";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(expect, actual, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            String expectText = "One\n" + "\n" + "Two\n" + "   \n" + "Three\n" + " Four Five\n" + "  Six\n";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(expectText, div.WholeText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            String expectOwn = "One\n" + "\n" + " \n" + " ";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(expectOwn, div.Child(0).WholeOwnText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void InlineInBlockShouldIndent() {
            // was inconsistent between <div>\n<span> and <div><span> - former would print inline, latter would wrap(!)
            String html = "<div>One <span>Hello</span><span>!</span></div><div>\n<span>There</span></div><div> <span>Now</span></div>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div>\n" + " One <span>Hello</span><span>!</span>\n" +
                 "</div>\n" + "<div>\n" + " <span>There</span>\n" + "</div>\n" + "<div>\n" + " <span>Now</span>\n" + "</div>"
                , doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestExpectFirst() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One</p><p>Two <span>Three</span> <span>Four</span>");
            Element span = doc.ExpectFirst("span");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Three", span.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertNull(doc.SelectFirst("div"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            bool threw = false;
            try {
                Element div = doc.ExpectFirst("div");
            }
            catch (ArgumentException) {
                threw = true;
            }
            NUnit.Framework.Assert.IsTrue(threw);
        }

        [NUnit.Framework.Test]
        public virtual void TestExpectFirstMessage() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One</p><p>Two <span>Three</span> <span>Four</span>");
            bool threw = false;
            Element p = doc.ExpectFirst("P");
            try {
                Element span = p.ExpectFirst("span.doesNotExist");
            }
            catch (ValidationException e) {
                threw = true;
                SharpenRuntime.Testing.JavaAssertions.AssertEquals("No elements matched the query 'span.doesNotExist' on element 'p'."
                    , e.Message, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                    );
            }
            NUnit.Framework.Assert.IsTrue(threw);
        }

        [NUnit.Framework.Test]
        public virtual void TestExpectFirstMessageDoc() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One</p><p>Two <span>Three</span> <span>Four</span>");
            bool threw = false;
            Element p = doc.ExpectFirst("P");
            try {
                Element span = doc.ExpectFirst("span.doesNotExist");
            }
            catch (ValidationException e) {
                threw = true;
                SharpenRuntime.Testing.JavaAssertions.AssertEquals("No elements matched the query 'span.doesNotExist' in the document."
                    , e.Message, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                    );
            }
            NUnit.Framework.Assert.IsTrue(threw);
        }

        [NUnit.Framework.Test]
        public virtual void SpanRunsMaintainSpace() {
            // https://github.com/jhy/jsoup/issues/1787
            Document doc = Org.Jsoup.Jsoup.Parse("<p><span>One</span>\n<span>Two</span>\n<span>Three</span></p>");
            String text = "One Two Three";
            Element body = doc.Body();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(text, body.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element p = doc.ExpectFirst("p");
            String html = p.Html();
            p.Html(html);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(text, body.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p><span>One</span> <span>Two</span> <span>Three</span></p>"
                , body.Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void DoctypeIsPrettyPrinted() {
            // resolves underlying issue raised in https://github.com/jhy/jsoup/pull/1664
            Document doc1 = Org.Jsoup.Jsoup.Parse("<!--\nlicense\n-->\n \n<!doctype html>\n<html>");
            Document doc2 = Org.Jsoup.Jsoup.Parse("\n  <!doctype html><html>");
            Document doc3 = Org.Jsoup.Jsoup.Parse("<!doctype html>\n<html>");
            Document doc4 = Org.Jsoup.Jsoup.Parse("\n<!doctype html>\n<html>");
            Document doc5 = Org.Jsoup.Jsoup.Parse("\n<!--\n comment \n -->  <!doctype html>\n<html>");
            Document doc6 = Org.Jsoup.Jsoup.Parse("<!--\n comment \n -->  <!doctype html>\n<html>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<!--\nlicense\n-->\n<!doctype html>\n<html>\n <head></head>\n <body></body>\n</html>"
                , doc1.Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            doc1.GetOutputSettings().PrettyPrint(false);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<!--\nlicense\n--><!doctype html>\n<html><head></head><body></body></html>"
                , doc1.Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            // note that the whitespace between the comment and the doctype is not retained, in Initial state
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<!doctype html>\n<html>\n <head></head>\n <body></body>\n</html>"
                , doc2.Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<!doctype html>\n<html>\n <head></head>\n <body></body>\n</html>"
                , doc3.Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<!doctype html>\n<html>\n <head></head>\n <body></body>\n</html>"
                , doc4.Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<!--\n comment \n -->\n<!doctype html>\n<html>\n <head></head>\n <body></body>\n</html>"
                , doc5.Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<!--\n comment \n -->\n<!doctype html>\n<html>\n <head></head>\n <body></body>\n</html>"
                , doc6.Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TextnodeInBlockIndent() {
            String html = "<div>\nmsg \n </div>\n<div>\nmsg \n </div><div><div>msg</div></div><div>msg<p>msg</p></div>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div>msg</div>\n<div>msg</div>\n<div>\n <div>msg</div>\n</div>\n<div>\n msg\n <p>msg</p>\n</div>"
                , doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void StripTrailing() {
            String html = "<p> This <span>is </span>fine. </p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>This <span>is </span>fine.</p>", doc.Body().Html(), 
                failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ElementIndentAndSpaceTrims() {
            String html = "<body><div> <p> One Two </p> <a>  Hello </a><p>\nSome text \n</p>\n </div>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div>\n" + " <p>One Two</p>\n" + " <a> Hello </a>\n" +
                 " <p>Some text</p>\n" + "</div>", doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void DivAInlineable() {
            String html = "<body><div> <a>Text</a>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div>\n" + " <a>Text</a>\n" + "</div>", doc.Body().Html
                (), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NoDanglingSpaceAfterCustomElement() {
            // https://github.com/jhy/jsoup/issues/1852
            String html = "<bar><p/>\n</bar>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<bar>\n <p></p>\n</bar>", doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            html = "<foo>\n  <bar /></foo>";
            doc = Org.Jsoup.Jsoup.Parse(html);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<foo>\n <bar></bar>\n</foo>", doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SpanInBlockTrims() {
            String html = "<p>Lorem ipsum</p>\n<span>Thanks</span>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            String outHtml = doc.Body().Html();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>Lorem ipsum</p>\n<span>Thanks</span>", outHtml, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ReplaceWithSelf() {
            // https://github.com/jhy/jsoup/issues/1843
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One<p>Two");
            Elements ps = doc.Select("p");
            Element first = ps.First();
            NUnit.Framework.Assert.IsNotNull(first);
            first.ReplaceWith(first);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(ps[1], first.NextSibling(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>One</p>\n<p>Two</p>", ((Element)first.Parent()).Html
                (), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Select() {
            Evaluator eval = QueryParser.Parse("div");
            Document doc = Org.Jsoup.Jsoup.Parse(reference);
            Elements els = doc.Select("div");
            Elements els2 = doc.Select(eval);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(els, els2, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void InsertChildrenValidation() {
            Document doc = Org.Jsoup.Jsoup.Parse(reference);
            Element div = doc.ExpectFirst("div");
            Exception ex = NUnit.Framework.Assert.Catch<ValidationException>(() => div.InsertChildren(20, new Element(
                "div")));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Insert position out of bounds.", ex.Message, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CssSelectorNoDoc() {
            Element el = new Element("div");
            el.Id("one");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("#one", el.CssSelector(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CssSelectorNoParent() {
            Element el = new Element("div");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("div", el.CssSelector(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CssSelectorParentWithId() {
            // https://github.com/jhy/jsoup/issues/2282
            Document doc = Org.Jsoup.Jsoup.Parse("<div><div id=id1><p>A</p></div><div><p>B</p></div><div class='c1 c2'><p>C</p></div></div>"
                );
            Elements els = doc.Select("p");
            Element pA = els[0];
            Element pB = els[1];
            Element pC = els[2];
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("#id1 > p", pA.CssSelector(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("html > body > div > div:nth-child(2) > p", pB.CssSelector
                (), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("html > body > div > div.c1.c2 > p", pC.CssSelector(), 
                failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CssSelectorWithNonUniqueId() {
            Document doc = Org.Jsoup.Jsoup.Parse("<main id=out><div><div id=in>One</div><div id=in>Two</div></div></main>"
                );
            Element two = doc.ExpectFirst("div:containsOwn(Two)");
            String selector = two.CssSelector();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("#out > div > div:nth-child(2)", selector, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Elements found = doc.Select(selector);
            NUnit.Framework.Assert.AreEqual(1, found.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(two, found.First(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CssSelectorDoesntStackOverflow() {
            // https://github.com/jhy/jsoup/issues/2001
            Element element = new Element("element");
            Element root = element;
            // Create a long chain of elements
            for (int i = 0; i < 5000; i++) {
                Element elem2 = new Element("element" + i);
                element.AppendChild(elem2);
                element = elem2;
            }
            String selector = element.CssSelector();
            // would overflow in cssSelector parent() recurse
            Evaluator eval = QueryParser.Parse(selector);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(eval.ToString(), selector, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.IsTrue(selector.StartsWith("element > element0 >", System.StringComparison.Ordinal)
                );
            NUnit.Framework.Assert.IsTrue(selector.EndsWith("8 > element4999", System.StringComparison.Ordinal));
            Elements elements = root.Select(selector);
            // would overflow in nested And ImmediateParent chain eval
            NUnit.Framework.Assert.AreEqual(1, elements.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(element, elements.First(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CssSelectorWithBracket() {
            // https://github.com/jhy/jsoup/issues/2146
            Document doc = Org.Jsoup.Jsoup.Parse("<div class='a[foo]'>One</div><div class='b[bar]'>Two</div>");
            Element div = doc.ExpectFirst("div");
            String selector = div.CssSelector();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("html > body > div.a\\[foo\\]", selector, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // would fail with "Did not find balanced marker", consumeSubquery was not handling escapes
            Elements selected = doc.Select(selector);
            NUnit.Framework.Assert.AreEqual(1, selected.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(selected.First(), div, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CssSelectorUnbalanced() {
            // https://github.com/jhy/jsoup/issues/2146
            Document doc = Org.Jsoup.Jsoup.Parse("<div class='a(foo'>One</div><div class='a-bar'>Two</div>");
            Element div = doc.ExpectFirst("div");
            String selector = div.CssSelector();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("html > body > div.a\\(foo", selector, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Elements selected = doc.Select(selector);
            NUnit.Framework.Assert.AreEqual(1, selected.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(selected.First(), div, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CssSelectorWithAsterisk() {
            // https://github.com/jhy/jsoup/issues/2169
            Document doc = Org.Jsoup.Jsoup.Parse("<div class='vds-items_flex-end [&amp;_>_*:first-child]:vds-pt_0'>One</div><div class='vds-items_flex-end'>Two</div>"
                );
            Element div = doc.ExpectFirst("div");
            String selector = div.CssSelector();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("html > body > div.vds-items_flex-end.\\[\\&_\\>_\\*\\:first-child\\]\\:vds-pt_0"
                , selector, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            Elements selected = doc.Select(selector);
            NUnit.Framework.Assert.AreEqual(1, selected.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(selected.First(), div, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CssSelectorWithPipe() {
            // https://github.com/jhy/jsoup/issues/1998
            Document doc = Org.Jsoup.Jsoup.Parse("<div><span class='|'>One</div>");
            Element span = doc.ExpectFirst("div span");
            String selector = span.CssSelector();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("html > body > div > span.\\|", selector, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Elements selected = doc.Select(selector);
            SelectorTest.AssertSelectedOwnText(selected, "One");
        }

        [NUnit.Framework.Test]
        public virtual void CssSelectorCombined() {
            // https://github.com/jhy/jsoup/issues/1984
            Document doc = Org.Jsoup.Jsoup.Parse("<img class='e\u0301'><p class=👨‍👨‍👧‍👧></p><a class='\uD83D\uDC68\u200D\uD83D\uDC68\u200D\uD83D\uDC67\u200D\uD83D\uDC67'></a>"
                );
            Element img = doc.ExpectFirst("img");
            Element p = doc.ExpectFirst("p");
            Element a = doc.ExpectFirst("a");
            String imgQ = img.CssSelector();
            String pQ = p.CssSelector();
            String aQ = a.CssSelector();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("html > body > img.é", imgQ, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // previously was img.e\́; chrome gives literal body > img.e\\u0301
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("html > body > p.👨‍👨‍👧‍👧", pQ, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // chrome gives body > p.👨‍👨‍👧‍👧
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("html > body > a.👨‍👨‍👧‍👧", aQ, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // body > a.👨‍👨‍👧‍👧
            SharpenRuntime.Testing.JavaAssertions.AssertSame(img, doc.ExpectFirst(imgQ), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertSame(p, doc.ExpectFirst(pQ), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertSame(a, doc.ExpectFirst(aQ), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void OrphanSiblings() {
            Element el = new Element("div");
            NUnit.Framework.Assert.AreEqual(0, el.SiblingElements().Count);
            NUnit.Framework.Assert.AreEqual(0, el.NextElementSiblings().Count);
            NUnit.Framework.Assert.AreEqual(0, el.PreviousElementSiblings().Count);
            SharpenRuntime.Testing.JavaAssertions.AssertNull(el.NextElementSibling(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertNull(el.PreviousElementSibling(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void GetElementsByAttributeStarting() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div data-one=1 data-two=2 id=1><p data-one=3 id=2>Text</div><div>");
            Elements els = doc.GetElementsByAttributeStarting(" data- ");
            NUnit.Framework.Assert.AreEqual(2, els.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("1", els[0].Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("2", els[1].Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual(0, doc.GetElementsByAttributeStarting("not-data").Count);
        }

        [NUnit.Framework.Test]
        public virtual void GetElementsByAttributeValueNot() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div data-one=1 data-two=2 id=1><p data-one=3 id=2>Text</div><div id=3>"
                );
            Elements els = doc.Body().GetElementsByAttributeValueNot("data-one", "1");
            NUnit.Framework.Assert.AreEqual(3, els.Count);
            // the body, p, and last div
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("body", els[0].NormalName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("2", els[1].Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("3", els[2].Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void GetElementsByAttributeValueStarting() {
            Document doc = Org.Jsoup.Jsoup.Parse("<a href=one1></a><a href=one2></a><a href=else</a>");
            Elements els = doc.GetElementsByAttributeValueStarting("href", "one");
            NUnit.Framework.Assert.AreEqual(2, els.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("one1", els[0].Attr("href"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("one2", els[1].Attr("href"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void GetElementsByAttributeValueEnding() {
            Document doc = Org.Jsoup.Jsoup.Parse("<a href=1one></a><a href=2one></a><a href=else</a>");
            Elements els = doc.GetElementsByAttributeValueEnding("href", "one");
            NUnit.Framework.Assert.AreEqual(2, els.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("1one", els[0].Attr("href"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("2one", els[1].Attr("href"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void GetElementsByAttributeValueContaining() {
            Document doc = Org.Jsoup.Jsoup.Parse("<a href=1one></a><a href=2one></a><a href=else</a>");
            Elements els = doc.GetElementsByAttributeValueContaining("href", "on");
            NUnit.Framework.Assert.AreEqual(2, els.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("1one", els[0].Attr("href"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("2one", els[1].Attr("href"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void GetElementsByAttributeValueMatchingPattern() {
            Document doc = Org.Jsoup.Jsoup.Parse("<a href=1one></a><a href=2one></a><a href=else</a>");
            Elements els = doc.GetElementsByAttributeValueMatching("href", SharpenRuntime.Regex.StringUtil.RegexCompile
                ("^\\d\\w+"));
            NUnit.Framework.Assert.AreEqual(2, els.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("1one", els[0].Attr("href"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("2one", els[1].Attr("href"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void GetElementsByAttributeValueMatching() {
            Document doc = Org.Jsoup.Jsoup.Parse("<a href=1one></a><a href=2one></a><a href=else</a>");
            Elements els = doc.GetElementsByAttributeValueMatching("href", "^\\d\\w+");
            NUnit.Framework.Assert.AreEqual(2, els.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("1one", els[0].Attr("href"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("2one", els[1].Attr("href"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void GetElementsByAttributeValueMatchingValidation() {
            Document doc = Org.Jsoup.Jsoup.Parse(reference);
            Exception ex = NUnit.Framework.Assert.Catch<ArgumentException>(() => doc.GetElementsByAttributeValueMatching
                ("key", "\\x"));
            NUnit.Framework.Assert.IsTrue(ex.Message.Contains("Pattern syntax error"));
        }

        [NUnit.Framework.Test]
        public virtual void GetElementsByIndexEquals() {
            Document doc = Org.Jsoup.Jsoup.Parse("<a href=1one></a><a href=2one></a><a href=else</a>");
            Elements els = doc.Body().GetElementsByIndexEquals(1);
            NUnit.Framework.Assert.AreEqual(2, els.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("body", els[0].NormalName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("2one", els[1].Attr("href"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void GetElementsContainingText() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1>One</div><div>Two</div>");
            Elements els = doc.Body().GetElementsContainingText("one");
            NUnit.Framework.Assert.AreEqual(2, els.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("body", els[0].NormalName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("1", els[1].Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void GetElementsContainingOwnText() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1>One</div><div>Two</div>");
            Elements els = doc.Body().GetElementsContainingOwnText("one");
            NUnit.Framework.Assert.AreEqual(1, els.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("1", els[0].Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void GetElementsMatchingTextValidation() {
            Document doc = Org.Jsoup.Jsoup.Parse(reference);
            Exception ex = NUnit.Framework.Assert.Catch<ArgumentException>(() => doc.GetElementsMatchingText("\\x"));
            NUnit.Framework.Assert.IsTrue(ex.Message.Contains("Pattern syntax error:"));
        }

        [NUnit.Framework.Test]
        public virtual void GetElementsMatchingText() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1>One</div><div>Two</div>");
            Elements els = doc.Body().GetElementsMatchingText("O\\w+");
            NUnit.Framework.Assert.AreEqual(2, els.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("body", els[0].NormalName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("1", els[1].Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void GetElementsMatchingOwnText() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1>One</div><div>Two</div>");
            Elements els = doc.Body().GetElementsMatchingOwnText("O\\w+");
            NUnit.Framework.Assert.AreEqual(1, els.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("1", els[0].Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void GetElementsMatchingOwnTextValidation() {
            Document doc = Org.Jsoup.Jsoup.Parse(reference);
            Exception ex = NUnit.Framework.Assert.Catch<ArgumentException>(() => doc.GetElementsMatchingOwnText("\\x")
                );
            NUnit.Framework.Assert.IsTrue(ex.Message.Contains("Pattern syntax error:"));
        }

        [NUnit.Framework.Test]
        public virtual void HasText() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1><p><i>One</i></p></div><div id=2>Two</div><div id=3><script>data</script> </div>"
                );
            NUnit.Framework.Assert.IsTrue(doc.GetElementById("1").HasText());
            NUnit.Framework.Assert.IsTrue(doc.GetElementById("2").HasText());
            NUnit.Framework.Assert.IsFalse(doc.GetElementById("3").HasText());
        }

        [NUnit.Framework.Test]
        public virtual void DataInCdataNode() {
            Element el = new Element("div");
            CDataNode cdata = new CDataNode("Some CData");
            el.AppendChild(cdata);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Some CData", el.Data(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Document xml = Org.Jsoup.Jsoup.Parse("One <![CDATA[Hello]]>", "", Org.Jsoup.Parser.Parser.XmlParser());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello", xml.Data(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void DatanodesOutputCdataInXhtml() {
            String html = "<p><script>1 && 2</script><style>3 && 4</style> 5 &amp;&amp; 6</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            // parsed as HTML
            String @out = TextUtil.NormalizeSpaces(doc.Body().Html());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(html, @out, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element scriptEl = doc.ExpectFirst("script");
            DataNode scriptDataNode = (DataNode)scriptEl.ChildNode(0);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("1 && 2", scriptDataNode.GetWholeData(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            doc.GetOutputSettings().GetSyntax(Document.OutputSettings.Syntax.xml);
            Element p = doc.ExpectFirst("p");
            String xml = p.Html();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<script>//<![CDATA[\n" + "1 && 2\n" + "//]]></script>\n"
                 + "<style>/*<![CDATA[*/\n" + "3 && 4\n" + "/*]]>*/</style>\n" + "5 &amp;&amp; 6", xml, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Document xmlDoc = Org.Jsoup.Jsoup.Parse(xml, Org.Jsoup.Parser.Parser.XmlParser());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(xml, xmlDoc.Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element scriptXmlEl = xmlDoc.ExpectFirst("script");
            TextNode scriptText = (TextNode)scriptXmlEl.ChildNode(0);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("//", scriptText.GetWholeText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            CDataNode scriptCdata = (CDataNode)scriptXmlEl.ChildNode(1);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("\n1 && 2\n//", scriptCdata.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void DatanodesOutputExistingCdataInXhtml() {
            String html = "<p><script>//<![CDATA[\n1 && 2\n//]]></script><style>\n/*<![CDATA[*/3 && 4\n/*]]>*/</style> 5 &amp;&amp; 6</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            // parsed as HTML
            String @out = TextUtil.NormalizeSpaces(doc.Body().Html());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p><script>//<![CDATA[1 && 2//]]></script><style>/*<![CDATA[*/3 && 4/*]]>*/</style> 5 &amp;&amp; 6</p>"
                , @out, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            Element scriptEl = doc.ExpectFirst("script");
            DataNode scriptDataNode = (DataNode)scriptEl.ChildNode(0);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("//<![CDATA[\n" + "1 && 2\n" + "//]]>", scriptDataNode.
                GetWholeData(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            doc.GetOutputSettings().GetSyntax(Document.OutputSettings.Syntax.xml);
            Element p = doc.ExpectFirst("p");
            String xml = p.Html();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<script>//<![CDATA[\n" + "1 && 2\n" + "//]]></script>\n"
                 + "<style>\n" + "/*<![CDATA[*/3 && 4\n" + "/*]]>*/</style>\n" + "5 &amp;&amp; 6", xml, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Document xmlDoc = Org.Jsoup.Jsoup.Parse(xml, Org.Jsoup.Parser.Parser.XmlParser());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(xml, xmlDoc.Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element scriptXmlEl = xmlDoc.ExpectFirst("script");
            TextNode scriptText = (TextNode)scriptXmlEl.ChildNode(0);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("//", scriptText.GetWholeText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            CDataNode scriptCdata = (CDataNode)scriptXmlEl.ChildNode(1);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("\n1 && 2\n//", scriptCdata.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void OuterHtmlAppendable() {
            // tests not string builder flow
            Document doc = Org.Jsoup.Jsoup.Parse("<div>One</div>");
            StringBuilder buffer = new StringBuilder();
            doc.Body().OuterHtml(buffer);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<body>\n <div>One</div>\n</body>", buffer.ToString(), 
                failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            StringBuilder builder = new StringBuilder();
            doc.Body().OuterHtml(builder);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<body>\n <div>One</div>\n</body>", builder.ToString(), 
                failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void RubyInline() {
            String html = "<ruby>T<rp>(</rp><rtc>!</rtc><rt>)</rt></ruby>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(html, doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NestedFormatAsInlinePrintsAsBlock() {
            // https://github.com/jhy/jsoup/issues/1926
            String h = "        <table>\n" + "            <tr>\n" + "                <td>\n" + "                    <p style=\"display:inline;\">A</p>\n"
                 + "                    <p style=\"display:inline;\">B</p>\n" + "                </td>\n" + "            </tr>\n"
                 + "        </table>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            String @out = doc.Body().Html();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<table>\n" + " <tbody>\n" + "  <tr>\n" + "   <td>\n" +
                 "    <p style=\"display:inline;\">A</p>\n" + "    <p style=\"display:inline;\">B</p>\n" + "   </td>\n"
                 + "  </tr>\n" + " </tbody>\n" + "</table>", @out, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void EmptyDetachesChildren() {
            String html = "<div><p>One<p>Two</p>Three</div>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element div = doc.ExpectFirst("div");
            NUnit.Framework.Assert.AreEqual(3, div.ChildNodeSize());
            IList<Node> childNodes = div.ChildNodes();
            div.Empty();
            NUnit.Framework.Assert.AreEqual(0, div.ChildNodeSize());
            NUnit.Framework.Assert.AreEqual(3, childNodes.Count);
            // copied before removing
            foreach (Node childNode in childNodes) {
                SharpenRuntime.Testing.JavaAssertions.AssertNull(childNode.parentNode, failure => new NUnit.Framework.AssertionException(failure.Message
                    , failure.InnerException));
            }
            Element p = (Element)childNodes[0];
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(p, p.ChildNode(0).ParentNode(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        // TextNode "One" still has parent p, as detachment is only on div element
        [NUnit.Framework.Test]
        public virtual void EmptyAndAddPreviousChild() {
            String html = "<div><p>One<p>Two<p>Three</div>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element div = doc.ExpectFirst("div");
            Element p = div.ExpectFirst("p");
            ((Element)div.Empty()).AppendChild(p);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>One</p>", div.Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void EmptyAndAddPreviousDescendant() {
            String html = "<header><div><p>One<p>Two<p>Three</div></header>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element header = doc.ExpectFirst("header");
            Element p = header.ExpectFirst("p");
            ((Element)header.Empty()).AppendChild(p);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>One</p>", header.Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void XmlSyntaxSetsEscapeMode() {
            String html = "Foo&nbsp;&Succeeds;";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            doc.GetOutputSettings().Charset("ascii");
            // so we can see the zws
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Foo&nbsp;&#x227b;", doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            doc.GetOutputSettings().GetSyntax(Document.OutputSettings.Syntax.xml);
            String @out = doc.Body().Html();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Foo&#xa0;&#x227b;", @out, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // can set back if desired
            doc.GetOutputSettings().EscapeMode(Entities.EscapeMode.extended);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Foo&nbsp;&succ;", doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        // succ is alias for Succeeds, and first hit in entities
        [NUnit.Framework.Test]
        public virtual void Attribute() {
            String html = "<p CLASS='yes'>One</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element p = doc.ExpectFirst("p");
            Org.Jsoup.Nodes.Attribute attr = p.Attribute("class");
            // HTML parse lower-cases names
            NUnit.Framework.Assert.IsNotNull(attr);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("class", attr.Key, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("yes", attr.Value, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.IsFalse(attr.SourceRange().NameRange().Start().IsTracked());
            // tracking disabled
            SharpenRuntime.Testing.JavaAssertions.AssertNull(p.Attribute("CLASS"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // no such key
            attr.SetKey("CLASS");
            // set preserves input case
            attr.SetValue((String)"YES");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p CLASS=\"YES\">One</p>", p.OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("CLASS=\"YES\"", attr.Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestSelectStream() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div>Hello world</div>");
            Element div = doc.Select("div").FirstOrDefault();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello world", div.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            div = doc.SelectStream("div").FirstOrDefault();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello world", div.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ElementIsIterable() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><a id=1>One</a> Two <a id=2>Three<b>Four</a><a id=3>Five</a></div>"
                );
            String expect = "div;a#1;a#2;b;b;a#3;";
            // elements only, in doc order
            Element div = doc.ExpectFirst("div");
            // for each pattern
            StringBuilder seen = new StringBuilder();
            foreach (Element el in div) {
                NodeIteratorTest.TrackSeen(el, seen);
            }
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(expect, seen.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // iterator
            seen = new StringBuilder();
            JavaIterator<Element> iterator = SharpenRuntime.JavaCollections.Iterator(div);
            NodeIteratorTest.AssertIterates(iterator, expect);
        }

        [NUnit.Framework.Test]
        public virtual void HtmlToXmlNormalizes() {
            // https://github.com/jhy/jsoup/issues/1496
            String @in = "<p\u226F\u0322>One</p\u226F\u0322>";
            Document doc = Org.Jsoup.Jsoup.Parse(@in);
            doc.GetOutputSettings().PrettyPrint(false);
            String html = doc.Body().Html();
            doc.GetOutputSettings().GetSyntax(Document.OutputSettings.Syntax.xml);
            String xml = doc.Body().Html();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p≯̢>One</p≯̢>", html, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p_>One</p_>", xml, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NormalizesElementNamesWithInvalidXmlStarts() {
            // programmatic elements can hold names the XML parser would reject
            Document doc = new Document("");
            doc.GetOutputSettings().GetSyntax(Document.OutputSettings.Syntax.xml);
            doc.AppendChild(new Element("1root").Text("One"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<_1root>One</_1root>", doc.Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void InvalidCharactersDiscardedInXml() {
            // https://github.com/jhy/jsoup/issues/1743
            String invalid = "AAA&#xc;BBB\fCCC\uFFFE\uFFFFDDD";
            Document doc = Org.Jsoup.Jsoup.ParseBodyFragment(invalid);
            doc.GetOutputSettings().GetSyntax(Document.OutputSettings.Syntax.xml).PrettyPrint(false);
            String cleaned = doc.Body().Html();
            NUnit.Framework.Assert.IsFalse(cleaned.Contains("\f"));
            NUnit.Framework.Assert.IsFalse(cleaned.Contains("&#xc;"));
            NUnit.Framework.Assert.IsFalse(cleaned.Contains("\uFFFE"));
            NUnit.Framework.Assert.IsFalse(cleaned.Contains("\uFFFF"));
            NUnit.Framework.Assert.IsTrue(SharpenRuntime.JavaString.Matches(cleaned, "AAA *BBB *CCC *DDD"));
        }

        [NUnit.Framework.Test]
        public virtual void AsList() {
            // supports https://github.com/jhy/jsoup/issues/2100
            Document doc = Org.Jsoup.Jsoup.Parse("<p id=1>One</p><p>Two</p><p>Three</p>");
            Elements els = doc.Select("p");
            List<Element> list = els.AsList();
            NUnit.Framework.Assert.AreEqual(els.Count, list.Count);
            // does not modify backing DOM
            SharpenRuntime.JavaList.RemoveAt(list, 0);
            NUnit.Framework.Assert.AreEqual(3, els.Count);
            NUnit.Framework.Assert.AreEqual(2, list.Count);
            Element el = doc.ExpectFirst("#1");
            SharpenRuntime.Testing.JavaAssertions.AssertSame(doc, el.OwnerDocument(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Deselect() {
            // supports https://github.com/jhy/jsoup/issues/2100
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One</p><p>Two</p><p>Three</p></div>");
            Elements els = doc.Select("p");
            Element parent = doc.ExpectFirst("div");
            Element removedByIndex = els.Deselect(1);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Two", removedByIndex.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual(2, els.Count);
            NUnit.Framework.Assert.AreEqual(3, parent.ChildrenSize());
            Element toRemove = doc.ExpectFirst("p:contains(Three)");
            bool removedByObject = els.Deselect(toRemove);
            NUnit.Framework.Assert.IsTrue(removedByObject);
            NUnit.Framework.Assert.AreEqual(1, els.Count);
            NUnit.Framework.Assert.AreEqual(3, parent.ChildrenSize());
        }

        [NUnit.Framework.Test]
        public virtual void DeselectAll() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One</p><p>Two</p><p>Three</p></div>");
            Elements els = doc.Select("p");
            Element parent = doc.ExpectFirst("div");
            els.DeselectAll();
            NUnit.Framework.Assert.AreEqual(0, els.Count);
            NUnit.Framework.Assert.AreEqual(3, parent.ChildrenSize());
        }

        [NUnit.Framework.Test]
        public virtual void SelectDescendents() {
            String html = "<div id=out><div id=1><div id=2></div></div><div id=3></div>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element div = doc.ExpectFirst("#out");
            Elements childs = div.Select("> div");
            SelectorTest.AssertSelectedIds(childs, "1", "3");
            Elements descendents = div.Select("* div");
            SelectorTest.AssertSelectedIds(descendents, "1", "2", "3");
            Elements all = div.Select("div");
            SelectorTest.AssertSelectedIds(all, "out", "1", "2", "3");
        }

        [NUnit.Framework.Test]
        public virtual void SetTextOnSvgScriptSetsDataNode() {
            // calling .text() on svg script will create a datanode, as defined in TagSet
            String html = "<svg><script></script></svg>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element script = doc.ExpectFirst("script");
            script.Text("a < b");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<script>a < b</script>", script.OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // not encoded
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("a < b", script.Data(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ExpectFirstNode() {
            Document doc = Org.Jsoup.Jsoup.Parse("<span id=1>One</span> <span id=2>Two</span>");
            TextNode text = doc.ExpectFirstNode<TextNode>("::text");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("1", ((Element)text.Parent()).Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            TextNode text2 = doc.SelectFirstNode<TextNode>("::text");
            SharpenRuntime.Testing.JavaAssertions.AssertSame(text, text2, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertNull(doc.SelectFirstNode<Comment>("::comment"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ExpectFirstThrows() {
            Document doc = Org.Jsoup.Jsoup.Parse("<span id=1>One</span> <span id=2>Two</span>");
            bool threw = false;
            try {
                doc.ExpectFirstNode<Comment>("::comment");
            }
            catch (ArgumentException e) {
                threw = true;
                SharpenRuntime.Testing.JavaAssertions.AssertEquals("No nodes matched the query '::comment' in the document."
                    , e.Message, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                    );
            }
            NUnit.Framework.Assert.IsTrue(threw);
        }

        [NUnit.Framework.Test]
        public virtual void ChildByIndex() {
            // uncached, cached paths
            Element el = Org.Jsoup.Jsoup.Parse("<div>One <p>Two</p> Three <p>Four</p> Five <p>Six</p>").ExpectFirst("div"
                );
            // uncached
            Element p0 = el.Child(0);
            Element p1 = el.Child(1);
            Element p2 = el.Child(2);
            SharpenRuntime.Testing.JavaAssertions.AssertNull(el.CachedChildren(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Two", p0.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Four", p1.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Six", p2.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // cached
            Elements children = el.Children();
            NUnit.Framework.Assert.IsNotNull(el.CachedChildren());
            SharpenRuntime.Testing.JavaAssertions.AssertSame(p0, el.Child(0), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertSame(p1, el.Child(1), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertSame(p2, el.Child(2), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestChildThrowsIndexOutOfBoundsWhenCachedChildrenIsNull() {
            Element el = Org.Jsoup.Jsoup.Parse("<div><p>One</p></div>").ExpectFirst("div");
            SharpenRuntime.Testing.JavaAssertions.AssertNull(el.CachedChildren(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Exception exception = NUnit.Framework.Assert.Catch<ArgumentOutOfRangeException>(() => {
                el.Child(5);
            }
            );
            NUnit.Framework.Assert.IsTrue(exception.Message.Contains("No child at index: 5"));
        }

        [NUnit.Framework.Test]
        public virtual void TestChildrenSizeUncachedAndCached() {
            Element el = Org.Jsoup.Jsoup.Parse("<div>One <p>Two</p> Three <p>Four</p> Five <p>Six</p>").ExpectFirst("div"
                );
            // uncached
            SharpenRuntime.Testing.JavaAssertions.AssertNull(el.CachedChildren(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual(3, el.ChildrenSize());
            // gets cached. As we have to iter elements anyway, might as well make and cache the list, so later child(i) is fast. supports for(i=0;i<el.childrenSize()){child=el.child(i)} case. (But better just to for el.children() ).
            NUnit.Framework.Assert.IsNotNull(el.CachedChildren());
            el = Org.Jsoup.Jsoup.Parse("<div>One <p>Two</p> Three <p>Four</p> Five <p>Six</p> <b></b>").ExpectFirst("div"
                );
            // resest
            SharpenRuntime.Testing.JavaAssertions.AssertNull(el.CachedChildren(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            el.Children();
            NUnit.Framework.Assert.IsNotNull(el.CachedChildren());
            NUnit.Framework.Assert.AreEqual(4, el.ChildrenSize());
            Element empty = el.ExpectFirst("b");
            NUnit.Framework.Assert.AreEqual(0, empty.ChildrenSize());
            SharpenRuntime.Testing.JavaAssertions.AssertNull(empty.CachedChildren(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        // 0 node fast path, does not create list
        [NUnit.Framework.Test]
        public virtual void TestReplaceInvalidates() {
            // https://github.com/jhy/jsoup/issues/2391
            String html = "<div>test</div>";
            Document doc = Org.Jsoup.Jsoup.ParseBodyFragment(html);
            Element div = doc.ExpectFirst("div");
            // Cached
            Elements divChildren = div.Children();
            // 0 child elements, 1 node
            int origCount = divChildren.Count;
            // Modify child
            TextNode text = (TextNode)div.ChildNode(0);
            Element p = doc.CreateElement("p");
            text.ReplaceWith(p);
            p.AppendChild(text);
            int reported = div.ChildrenSize();
            // invalidated ^^
            long actualSize = div.ChildNodes().Where((node) => node is Element).Count();
            NUnit.Framework.Assert.AreEqual(0, origCount);
            NUnit.Framework.Assert.AreEqual(1, actualSize);
            NUnit.Framework.Assert.AreEqual(1, reported);
        }
        // was 0 via cache
    }
}
