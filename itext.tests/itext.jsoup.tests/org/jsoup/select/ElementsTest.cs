/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using System.Text;
using Org.Jsoup;
using Org.Jsoup.Nodes;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Select {
    /// <summary>Tests for ElementList.</summary>
    /// <author>Jonathan Hedley, jonathan@hedley.net</author>
    [NUnit.Framework.Category("UnitTest")]
    public class ElementsTest {
        [NUnit.Framework.Test]
        public virtual void Filter() {
            String h = "<p>Excl</p><div class=headline><p>Hello</p><p>There</p></div><div class=headline><h1>Headline</h1></div>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Elements els = doc.Select(".headline").Select("p");
            NUnit.Framework.Assert.AreEqual(2, els.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello", els[0].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("There", els[1].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Attributes() {
            String h = "<p title=foo><p title=bar><p class=foo><p class=bar>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Elements withTitle = doc.Select("p[title]");
            NUnit.Framework.Assert.AreEqual(2, withTitle.Count);
            NUnit.Framework.Assert.IsTrue(withTitle.HasAttr("title"));
            NUnit.Framework.Assert.IsFalse(withTitle.HasAttr("class"));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("foo", withTitle.Attr("title"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            withTitle.RemoveAttr("title");
            NUnit.Framework.Assert.AreEqual(2, withTitle.Count);
            // existing Elements are not reevaluated
            NUnit.Framework.Assert.AreEqual(0, doc.Select("p[title]").Count);
            Elements ps = doc.Select("p").Attr("style", "classy");
            NUnit.Framework.Assert.AreEqual(4, ps.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("classy", ps.Last().Attr("style"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("bar", ps.Last().Attr("class"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HasAttr() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p title=foo><p title=bar><p class=foo><p class=bar>");
            Elements ps = doc.Select("p");
            NUnit.Framework.Assert.IsTrue(ps.HasAttr("class"));
            NUnit.Framework.Assert.IsFalse(ps.HasAttr("style"));
        }

        [NUnit.Framework.Test]
        public virtual void HasAbsAttr() {
            Document doc = Org.Jsoup.Jsoup.Parse("<a id=1 href='/foo'>One</a> <a id=2 href='https://jsoup.org'>Two</a>"
                );
            Elements one = doc.Select("#1");
            Elements two = doc.Select("#2");
            Elements both = doc.Select("a");
            NUnit.Framework.Assert.IsFalse(one.HasAttr("abs:href"));
            NUnit.Framework.Assert.IsTrue(two.HasAttr("abs:href"));
            NUnit.Framework.Assert.IsTrue(both.HasAttr("abs:href"));
        }

        // hits on #2
        [NUnit.Framework.Test]
        public virtual void Attr() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p title=foo><p title=bar><p class=foo><p class=bar>");
            String classVal = doc.Select("p").Attr("class");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("foo", classVal, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void AbsAttr() {
            Document doc = Org.Jsoup.Jsoup.Parse("<a id=1 href='/foo'>One</a> <a id=2 href='https://jsoup.org'>Two</a>"
                );
            Elements one = doc.Select("#1");
            Elements two = doc.Select("#2");
            Elements both = doc.Select("a");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", one.Attr("abs:href"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("https://jsoup.org", two.Attr("abs:href"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("https://jsoup.org", both.Attr("abs:href"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Classes() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p class='mellow yellow'></p><p class='red green'></p>");
            Elements els = doc.Select("p");
            NUnit.Framework.Assert.IsTrue(els.HasClass("red"));
            NUnit.Framework.Assert.IsFalse(els.HasClass("blue"));
            els.AddClass("blue");
            els.RemoveClass("yellow");
            els.ToggleClass("mellow");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("blue", els[0].ClassName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("red green blue mellow", els[1].ClassName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HasClassCaseInsensitive() {
            Elements els = Org.Jsoup.Jsoup.Parse("<p Class=One>One <p class=Two>Two <p CLASS=THREE>THREE").Select("p");
            Element one = els[0];
            Element two = els[1];
            Element thr = els[2];
            NUnit.Framework.Assert.IsTrue(one.HasClass("One"));
            NUnit.Framework.Assert.IsTrue(one.HasClass("ONE"));
            NUnit.Framework.Assert.IsTrue(two.HasClass("TWO"));
            NUnit.Framework.Assert.IsTrue(two.HasClass("Two"));
            NUnit.Framework.Assert.IsTrue(thr.HasClass("ThreE"));
            NUnit.Framework.Assert.IsTrue(thr.HasClass("three"));
        }

        [NUnit.Framework.Test]
        public virtual void Text() {
            String h = "<div><p>Hello<p>there<p>world</div>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello there world", doc.Select("div > *").Text(
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HasText() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>Hello</p></div><div><p></p></div>");
            Elements divs = doc.Select("div");
            NUnit.Framework.Assert.IsTrue(divs.HasText());
            NUnit.Framework.Assert.IsFalse(doc.Select("div + div").HasText());
        }

        [NUnit.Framework.Test]
        public virtual void Html() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>Hello</p></div><div><p>There</p></div>");
            Elements divs = doc.Select("div");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>Hello</p>\n<p>There</p>", divs.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void OuterHtml() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>Hello</p></div><div><p>There</p></div>");
            Elements divs = doc.Select("div");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div><p>Hello</p></div><div><p>There</p></div>"
                , TextUtil.StripNewlines(divs.OuterHtml()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SetHtml() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One</p><p>Two</p><p>Three</p>");
            Elements ps = doc.Select("p");
            ps.Prepend("<b>Bold</b>").Append("<i>Ital</i>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p><b>Bold</b>Two<i>Ital</i></p>", TextUtil.StripNewlines
                (ps[1].OuterHtml()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            ps.Html("<span>Gone</span>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p><span>Gone</span></p>", TextUtil.StripNewlines
                (ps[1].OuterHtml()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void Val() {
            Document doc = Org.Jsoup.Jsoup.Parse("<input value='one' /><textarea>two</textarea>");
            Elements els = doc.Select("input, textarea");
            NUnit.Framework.Assert.AreEqual(2, els.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("one", els.Val(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("two", els.Last().Val(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            els.Val("three");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("three", els.First().Val(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("three", els.Last().Val(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<textarea>three</textarea>", els.Last().OuterHtml
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Before() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>This <a>is</a> <a>jsoup</a>.</p>");
            doc.Select("a").Before("<span>foo</span>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>This <span>foo</span><a>is</a> <span>foo</span><a>jsoup</a>.</p>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void BeforeNode() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>This <a>is</a> <a>jsoup</a>.</p>");
            Element span = new Element("span").Text("foo");
            doc.Select("a").Before(span);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>This <span>foo</span><a>is</a> <span>foo</span><a>jsoup</a>.</p>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(((Element)span.Parent()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // cloned per target; original is left alone
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotSame(span, doc.SelectFirst("span"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void After() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>This <a>is</a> <a>jsoup</a>.</p>");
            doc.Select("a").After("<span>foo</span>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>This <a>is</a><span>foo</span> <a>jsoup</a><span>foo</span>.</p>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void AfterNode() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>This <a>is</a> <a>jsoup</a>.</p>");
            Element span = new Element("span").Text("foo");
            doc.Select("a").After(span);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>This <a>is</a><span>foo</span> <a>jsoup</a><span>foo</span>.</p>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(((Element)span.Parent()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void PrependAppendNode() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One</p><p>Two</p><p>Three</p>");
            Elements ps = doc.Select("p");
            Element bold = new Element("b").Text("Bold");
            Element ital = new Element("i").Text("Ital");
            ps.Prepend(bold).Append(ital);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p><b>Bold</b>Two<i>Ital</i></p>", TextUtil.StripNewlines
                (ps[1].OuterHtml()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(((Element)bold.Parent()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(((Element)ital.Parent()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Wrap() {
            String h = "<p><b>This</b> is <b>jsoup</b></p>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            doc.Select("b").Wrap("<i></i>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p><i><b>This</b></i> is <i><b>jsoup</b></i></p>"
                , doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void WrapDiv() {
            String h = "<p><b>This</b> is <b>jsoup</b>.</p> <p>How do you like it?</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            doc.Select("p").Wrap("<div></div>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div>\n <p><b>This</b> is <b>jsoup</b>.</p>\n</div>\n<div>\n <p>How do you like it?</p>\n</div>"
                , doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void Unwrap() {
            String h = "<div><font>One</font> <font><a href=\"/\">Two</a></font></div";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            doc.Select("font").Unwrap();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div>\n" + " One <a href=\"/\">Two</a>\n" + "</div>"
                , doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void UnwrapP() {
            String h = "<p><a>One</a> Two</p> Three <i>Four</i> <p>Fix <i>Six</i></p>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            doc.Select("p").Unwrap();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<a>One</a> Two Three <i>Four</i> Fix <i>Six</i>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void UnwrapKeepsSpace() {
            String h = "<p>One <span>two</span> <span>three</span> four</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            doc.Select("span").Unwrap();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>One two three four</p>", doc.Body().Html(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Empty() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>Hello <b>there</b></p> <p>now!</p></div>");
            doc.GetOutputSettings().PrettyPrint(false);
            doc.Select("p").Empty();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div><p></p> <p></p></div>", doc.Body().Html(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Remove() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>Hello <b>there</b></p> jsoup <p>now!</p></div>");
            doc.GetOutputSettings().PrettyPrint(false);
            doc.Select("p").Remove();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div> jsoup </div>", doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Eq() {
            String h = "<p>Hello<p>there<p>world";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("there", doc.Select("p").Eq(1).Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("there", doc.Select("p")[1].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Is() {
            String h = "<p>Hello<p title=foo>there<p>world";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Elements ps = doc.Select("p");
            NUnit.Framework.Assert.IsTrue(ps.Is("[title=foo]"));
            NUnit.Framework.Assert.IsFalse(ps.Is("[title=bar]"));
        }

        [NUnit.Framework.Test]
        public virtual void Parents() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>Hello</p></div><p>There</p>");
            Elements parents = doc.Select("p").Parents();
            NUnit.Framework.Assert.AreEqual(3, parents.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("div", parents[0].TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("body", parents[1].TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("html", parents[2].TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Not() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1><p>One</p></div> <div id=2><p><span>Two</span></p></div>");
            Elements div1 = doc.Select("div").Not(":has(p > span)");
            NUnit.Framework.Assert.AreEqual(1, div1.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1", div1.First().Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements div2 = doc.Select("div").Not("#1");
            NUnit.Framework.Assert.AreEqual(1, div2.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2", div2.First().Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TagNameSet() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>Hello <i>there</i> <i>now</i></p>");
            doc.Select("i").TagName("em");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>Hello <em>there</em> <em>now</em></p>", doc.
                Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void Traverse() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>Hello</p></div><div>There</div>");
            StringBuilder accum = new StringBuilder();
            doc.Select("div").Traverse(new _NodeVisitor_312(accum));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div><p><#text></#text></p></div><div><#text></#text></div>"
                , accum.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        private sealed class _NodeVisitor_312 : NodeVisitor {
            public _NodeVisitor_312(StringBuilder accum) {
                this.accum = accum;
            }

            public override void Head(Node node, int depth) {
                accum.Append("<").Append(node.NodeName()).Append(">");
            }

            public override void Tail(Node node, int depth) {
                accum.Append("</").Append(node.NodeName()).Append(">");
            }

            private readonly StringBuilder accum;
        }

        [NUnit.Framework.Test]
        public virtual void Forms() {
            Document doc = Org.Jsoup.Jsoup.Parse("<form id=1><input name=q></form><div /><form id=2><input name=f></form>"
                );
            Elements els = doc.Select("form, div");
            NUnit.Framework.Assert.AreEqual(3, els.Count);
            IList<FormElement> forms = els.Forms();
            NUnit.Framework.Assert.AreEqual(2, forms.Count);
            NUnit.Framework.Assert.IsNotNull(forms[0]);
            NUnit.Framework.Assert.IsNotNull(forms[1]);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1", forms[0].Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2", forms[1].Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Comments() {
            Document doc = Org.Jsoup.Jsoup.Parse("<!-- comment1 --><p><!-- comment2 --><p class=two><!-- comment3 -->"
                );
            IList<Comment> comments = doc.Select("p").Comments();
            NUnit.Framework.Assert.AreEqual(2, comments.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" comment2 ", comments[0].GetData(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" comment3 ", comments[1].GetData(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            IList<Comment> comments1 = doc.Select("p.two").Comments();
            NUnit.Framework.Assert.AreEqual(1, comments1.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" comment3 ", comments1[0].GetData(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TextNodes() {
            Document doc = Org.Jsoup.Jsoup.Parse("One<p>Two<a>Three</a><p>Four</p>Five");
            IList<TextNode> textNodes = doc.Select("p").TextNodes();
            NUnit.Framework.Assert.AreEqual(2, textNodes.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", textNodes[0].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Four", textNodes[1].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void DataNodes() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One</p><script>Two</script><style>Three</style>");
            IList<DataNode> dataNodes = doc.Select("p, script, style").DataNodes();
            NUnit.Framework.Assert.AreEqual(2, dataNodes.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", dataNodes[0].GetWholeData(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Three", dataNodes[1].GetWholeData(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            doc = Org.Jsoup.Jsoup.Parse("<head><script type=application/json><crux></script><script src=foo>Blah</script>"
                );
            Elements script = doc.Select("script[type=application/json]");
            IList<DataNode> scriptNode = script.DataNodes();
            NUnit.Framework.Assert.AreEqual(1, scriptNode.Count);
            DataNode dataNode = scriptNode[0];
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<crux>", dataNode.GetWholeData(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // check if they're live
            dataNode.SetWholeData("<cromulent>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<script type=\"application/json\"><cromulent></script>"
                , script.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void NodesEmpty() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>");
            NUnit.Framework.Assert.AreEqual(0, doc.Select("form").TextNodes().Count);
        }

        [NUnit.Framework.Test]
        public virtual void ClassWithHyphen() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p class='tab-nav'>Check</p>");
            Elements els = doc.GetElementsByClass("tab-nav");
            NUnit.Framework.Assert.AreEqual(1, els.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Check", els.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Siblings() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>1<p>2<p>3<p>4<p>5<p>6</div><div><p>7<p>8<p>9<p>10<p>11<p>12</div>"
                );
            Elements els = doc.Select("p:eq(3)");
            // gets p4 and p10
            NUnit.Framework.Assert.AreEqual(2, els.Count);
            Elements next = els.Next();
            NUnit.Framework.Assert.AreEqual(2, next.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("5", next.First().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("11", next.Last().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(0, els.Next("p:contains(6)").Count);
            Elements nextF = els.Next("p:contains(5)");
            NUnit.Framework.Assert.AreEqual(1, nextF.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("5", nextF.First().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements nextA = els.NextAll();
            NUnit.Framework.Assert.AreEqual(4, nextA.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("5", nextA.First().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("12", nextA.Last().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements nextAF = els.NextAll("p:contains(6)");
            NUnit.Framework.Assert.AreEqual(1, nextAF.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("6", nextAF.First().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements prev = els.Prev();
            NUnit.Framework.Assert.AreEqual(2, prev.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("3", prev.First().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("9", prev.Last().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(0, els.Prev("p:contains(1)").Count);
            Elements prevF = els.Prev("p:contains(3)");
            NUnit.Framework.Assert.AreEqual(1, prevF.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("3", prevF.First().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements prevA = els.PrevAll();
            NUnit.Framework.Assert.AreEqual(6, prevA.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("3", prevA.First().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("7", prevA.Last().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements prevAF = els.PrevAll("p:contains(1)");
            NUnit.Framework.Assert.AreEqual(1, prevAF.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1", prevAF.First().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void EachText() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>1<p>2<p>3<p>4<p>5<p>6</div><div><p>7<p>8<p>9<p>10<p>11<p>12<p></p></div>"
                );
            IList<String> divText = doc.Select("div").EachText();
            NUnit.Framework.Assert.AreEqual(2, divText.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1 2 3 4 5 6", divText[0], _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("7 8 9 10 11 12", divText[1], _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            IList<String> pText = doc.Select("p").EachText();
            Elements ps = doc.Select("p");
            NUnit.Framework.Assert.AreEqual(13, ps.Count);
            NUnit.Framework.Assert.AreEqual(12, pText.Count);
            // not 13, as last doesn't have text
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1", pText[0], _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2", pText[1], _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("5", pText[4], _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("7", pText[6], _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("12", pText[11], _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void EachAttr() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><a href='/foo'>1</a><a href='http://example.com/bar'>2</a><a href=''>3</a><a>4</a>"
                , "http://example.com");
            IList<String> hrefAttrs = doc.Select("a").EachAttr("href");
            NUnit.Framework.Assert.AreEqual(3, hrefAttrs.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("/foo", hrefAttrs[0], _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/bar", hrefAttrs[1], _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", hrefAttrs[2], _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(4, doc.Select("a").Count);
            IList<String> absAttrs = doc.Select("a").EachAttr("abs:href");
            NUnit.Framework.Assert.AreEqual(3, absAttrs.Count);
            NUnit.Framework.Assert.AreEqual(3, absAttrs.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/foo", absAttrs[0], _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/bar", absAttrs[1], _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com", absAttrs[2], _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SetElementByIndex() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One<p>Two<p>Three");
            Element newP = ((Element)doc.CreateElement("p").Text("New").Attr("id", "new"));
            Elements ps = doc.Select("p");
            Element two = ps[1];
            Element old = ps.Set(1, newP);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(old, two, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(newP, ps[1], _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // replaced in list
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>One</p>\n<p id=\"new\">New</p>\n<p>Three</p>"
                , doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        // replaced in dom
        [NUnit.Framework.Test]
        public virtual void RemoveElementByIndex() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One<p>Two<p>Three");
            Elements ps = doc.Select("p");
            Element two = ps[1];
            NUnit.Framework.Assert.IsTrue(ps.Contains(two));
            Element old = iText.Sharpen.Runtime.JavaList.RemoveAt(ps, 1);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(old, two, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(2, ps.Count);
            // removed from list
            NUnit.Framework.Assert.IsFalse(ps.Contains(old));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>One</p>\n<p>Three</p>", doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        // removed from dom
        [NUnit.Framework.Test]
        public virtual void RemoveElementByObject() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One<p>Two<p>Three");
            Elements ps = doc.Select("p");
            Element two = ps[1];
            NUnit.Framework.Assert.IsTrue(ps.Contains(two));
            bool removed = ps.Remove(two);
            NUnit.Framework.Assert.IsTrue(removed);
            NUnit.Framework.Assert.AreEqual(2, ps.Count);
            // removed from list
            NUnit.Framework.Assert.IsFalse(ps.Contains(two));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>One</p>\n<p>Three</p>", doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        // removed from dom
        [NUnit.Framework.Test]
        public virtual void RemoveElementObjectNoops() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One<p>Two<p>Three");
            String origHtml = doc.Html();
            Element newP = doc.CreateElement("p").Text("New");
            Elements ps = doc.Select("p");
            int size = ps.Count;
            NUnit.Framework.Assert.IsFalse(ps.Remove(newP));
            NUnit.Framework.Assert.IsFalse(ps.Remove(newP.ChildNodes()));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(origHtml, doc.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(size, ps.Count);
        }

        [NUnit.Framework.Test]
        public virtual void Clear() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One</p><p>Two</p><div>Three</div>");
            Elements ps = doc.Select("p");
            NUnit.Framework.Assert.AreEqual(2, ps.Count);
            ps.Clear();
            NUnit.Framework.Assert.AreEqual(0, ps.Count);
            NUnit.Framework.Assert.AreEqual(0, doc.Select("p").Count);
        }

        [NUnit.Framework.Test]
        public virtual void RemoveAll() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One<p>Two<p>Three<p>Four</p><div>Div");
            Elements ps = doc.Select("p");
            NUnit.Framework.Assert.AreEqual(4, ps.Count);
            Elements midPs = doc.Select("p:gt(0):lt(3)");
            //Two and Three
            NUnit.Framework.Assert.AreEqual(2, midPs.Count);
            bool removed = iText.Sharpen.Runtime.JavaList.RemoveAll(ps, midPs);
            NUnit.Framework.Assert.AreEqual(2, ps.Count);
            NUnit.Framework.Assert.IsTrue(removed);
            NUnit.Framework.Assert.AreEqual(2, midPs.Count);
            Elements divs = doc.Select("div");
            NUnit.Framework.Assert.AreEqual(1, divs.Count);
            NUnit.Framework.Assert.IsFalse(iText.Sharpen.Runtime.JavaList.RemoveAll(ps, divs));
            NUnit.Framework.Assert.AreEqual(2, ps.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>One</p>\n<p>Four</p>\n<div>Div</div>", doc.Body
                ().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void RetainAll() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One<p>Two<p>Three<p>Four</p><div>Div");
            Elements ps = doc.Select("p");
            NUnit.Framework.Assert.AreEqual(4, ps.Count);
            Elements midPs = doc.Select("p:gt(0):lt(3)");
            //Two and Three
            NUnit.Framework.Assert.AreEqual(2, midPs.Count);
            bool removed = ps.RetainAll(midPs);
            NUnit.Framework.Assert.AreEqual(2, ps.Count);
            NUnit.Framework.Assert.IsTrue(removed);
            NUnit.Framework.Assert.AreEqual(2, midPs.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>Two</p>\n<p>Three</p>\n<div>Div</div>", doc.
                Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Elements psAgain = doc.Select("p");
            NUnit.Framework.Assert.IsFalse(midPs.RetainAll(psAgain));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>Two</p>\n<p>Three</p>\n<div>Div</div>", doc.
                Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void IteratorRemovesFromDom() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One<p>Two<p>Three<p>Four");
            Elements ps = doc.Select("p");
            NUnit.Framework.Assert.AreEqual(4, ps.Count);
            for (JavaIterator<Element> it = iText.Sharpen.Runtime.JavaCollections.Iterator(ps); it.HasNext(); ) {
                Element el = it.Next();
                if (el.Text().Contains("Two")) {
                    it.Remove();
                }
            }
            NUnit.Framework.Assert.AreEqual(3, ps.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>One</p>\n<p>Three</p>\n<p>Four</p>", doc.Body
                ().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void RemoveIf() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One<p>Two<p>Three<p>Four");
            Elements ps = doc.Select("p");
            NUnit.Framework.Assert.AreEqual(4, ps.Count);
            bool removed = ps.RemoveIf((el) => el.Text().Contains("Two"));
            NUnit.Framework.Assert.IsTrue(removed);
            NUnit.Framework.Assert.AreEqual(3, ps.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>One</p>\n<p>Three</p>\n<p>Four</p>", doc.Body
                ().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            NUnit.Framework.Assert.IsFalse(ps.RemoveIf((el) => el.Text().Contains("Five")));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>One</p>\n<p>Three</p>\n<p>Four</p>", doc.Body
                ().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void RemoveIfSupportsConcurrentRead() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One<p>Two<p>Three<p>Four");
            Elements ps = doc.Select("p");
            NUnit.Framework.Assert.AreEqual(4, ps.Count);
            bool removed = ps.RemoveIf((el) => ps.Contains(el));
            NUnit.Framework.Assert.IsTrue(removed);
            NUnit.Framework.Assert.AreEqual(0, ps.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ReplaceAll() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One<p>Two<p>Three<p>Four");
            Elements ps = doc.Select("p");
            NUnit.Framework.Assert.AreEqual(4, ps.Count);
            ps.ReplaceAll((el) => {
                Element div = doc.CreateElement("div");
                div.Text(el.Text());
                return div;
            }
            );
            // Check Elements
            foreach (Element p in ps) {
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("div", p.TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
            }
            // check dom
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div>One</div><div>Two</div><div>Three</div><div>Four</div>"
                , TextUtil.NormalizeSpaces(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SelectFirst() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One</p><p>Two <span>Jsoup</span></p><p><span>Three</span></p>");
            Element span = doc.Children().SelectFirst("span");
            NUnit.Framework.Assert.IsNotNull(span);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Jsoup", span.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SelectFirstNullOnNoMatch() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One</p><p>Two</p><p>Three</p>");
            Element span = doc.Children().SelectFirst("span");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(span, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ExpectFirst() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One</p><p>Two <span>Jsoup</span></p><p><span>Three</span></p>");
            Element span = doc.Children().ExpectFirst("span");
            NUnit.Framework.Assert.IsNotNull(span);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Jsoup", span.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ExpectFirstThrowsOnNoMatch() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One</p><p>Two</p><p>Three</p>");
            bool threw = false;
            try {
                Element span = doc.Children().ExpectFirst("span");
            }
            catch (ArgumentException e) {
                threw = true;
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("No elements matched the query 'span' in the elements."
                    , e.Message, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                    );
            }
            NUnit.Framework.Assert.IsTrue(threw);
        }

        [NUnit.Framework.Test]
        public virtual void SelectFirstFromPreviousSelect() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One</p></div><div><p><span>Two</span></p></div><div><p><span>Three</span></p></div>"
                );
            Elements divs = doc.Select("div");
            NUnit.Framework.Assert.AreEqual(3, divs.Count);
            Element span = divs.SelectFirst("p span");
            NUnit.Framework.Assert.IsNotNull(span);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", span.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // test roots
            NUnit.Framework.Assert.IsNotNull(span.SelectFirst("span"));
            // reselect self
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(span.SelectFirst(">span"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // no span>span
            NUnit.Framework.Assert.IsNotNull(divs.SelectFirst("div"));
            // reselect self, similar to element.select
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(divs.SelectFirst(">div"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }
        // no div>div
    }
}
