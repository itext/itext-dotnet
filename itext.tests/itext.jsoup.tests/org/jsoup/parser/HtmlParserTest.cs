/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Org.Jsoup;
using Org.Jsoup.Integration;
using Org.Jsoup.Internal;
using Org.Jsoup.Nodes;
using Org.Jsoup.Safety;
using Org.Jsoup.Select;

namespace Org.Jsoup.Parser {
    /// <summary>Tests for the Parser</summary>
    /// <author>Jonathan Hedley, jonathan@hedley.net</author>
    [NUnit.Framework.Category("UnitTest")]
    public class HtmlParserTest {
        [NUnit.Framework.Test]
        public virtual void ParsesSimpleDocument() {
            String html = "<html><head><title>First!</title></head><body><p>First post! <img src=\"foo.png\" /></p></body></html>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            // need a better way to verify these:
            Element p = doc.Body().Child(0);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("p", p.TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element img = p.Child(0);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("foo.png", img.Attr("src"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("img", img.TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ParsesRoughAttributes() {
            String html = "<html><head><title>First!</title></head><body><p class=\"foo > bar\">First post! <img src=\"foo.png\" /></p></body></html>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            // need a better way to verify these:
            Element p = doc.Body().Child(0);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("p", p.TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("foo > bar", p.Attr("class"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.TestCaseSource("DupeAttributeData")]
        public virtual void DropsDuplicateAttributes(String html, String expected) {
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser().SetTrackErrors(10);
            Document doc = parser.ParseInput(html, "");
            Element el = doc.ExpectFirst("body > *");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expected, el.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // normalized names due to lower casing
            String tag = el.NormalName();
            NUnit.Framework.Assert.AreEqual(1, parser.GetErrors().Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Dropped duplicate attribute(s) in tag [" + tag 
                + "]", parser.GetErrors()[0].GetErrorMessage(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        private static IEnumerable<object[]> DupeAttributeData() {
            return iText.Sharpen.Runtime.JavaStreams.Of(iText.Sharpen.Runtime.Testing.JavaArguments.Of("<p One=One ONE=Two Two=two one=Three One=Four two=Five>Text</p>"
                , "<p one=\"One\" two=\"two\">Text</p>"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("<img One=One ONE=Two Two=two one=Three One=Four two=Five>"
                , "<img one=\"One\" two=\"two\">"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("<form One=One ONE=Two Two=two one=Three One=Four two=Five></form>"
                , "<form one=\"One\" two=\"two\"></form>"));
        }

        [NUnit.Framework.Test]
        public virtual void RetainsAttributesOfDifferentCaseIfSensitive() {
            String html = "<p One=One One=Two one=Three two=Four two=Five Two=Six>Text</p>";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser().Settings(ParseSettings.preserveCase);
            Document doc = parser.ParseInput(html, "");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p One=\"One\" one=\"Three\" two=\"Four\" Two=\"Six\">Text</p>"
                , doc.SelectFirst("p").OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ParsesQuiteRoughAttributes() {
            String html = "<p =a>One<a <p>Something</p>Else";
            // this gets a <p> with attr '=a' and an <a tag with an attribute named '<p'; and then auto-recreated
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            // =a is output as _a
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p _a>One<a <p>Something</a></p><a <p>Else</a>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element p = doc.ExpectFirst("p");
            NUnit.Framework.Assert.IsNotNull(p.Attribute("=a"));
            doc = Org.Jsoup.Jsoup.Parse("<p .....>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p .....></p>", doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ParsesComments() {
            String html = "<html><head></head><body><img src=foo><!-- <table><tr><td></table> --><p>Hello</p></body></html>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element body = doc.Body();
            Comment comment = (Comment)body.ChildNode(1);
            // comment should not be sub of img, as it's an empty tag
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" <table><tr><td></table> ", comment.GetData(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            Element p = body.Child(1);
            TextNode text = (TextNode)p.ChildNode(0);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello", text.GetWholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ParsesUnterminatedComments() {
            String html = "<p>Hello<!-- <tr><td>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element p = doc.GetElementsByTag("p")[0];
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello", p.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            TextNode text = (TextNode)p.ChildNode(0);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello", text.GetWholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Comment comment = (Comment)p.ChildNode(1);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" <tr><td>", comment.GetData(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void AllDashCommentsAreNotParseErrors() {
            // https://github.com/jhy/jsoup/issues/1667
            // <!-----> is not a parse error
            String html = "<!------>";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser().SetTrackErrors(10);
            Document doc = Org.Jsoup.Jsoup.Parse(html, parser);
            Comment comment = (Comment)doc.ChildNode(0);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("--", comment.GetData(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(0, parser.GetErrors().Count);
        }

        [NUnit.Framework.Test]
        public virtual void DropsUnterminatedTag() {
            // jsoup used to parse this to <p>, but whatwg, webkit will drop.
            String h1 = "<p";
            Document doc = Org.Jsoup.Jsoup.Parse(h1);
            NUnit.Framework.Assert.AreEqual(0, doc.GetElementsByTag("p").Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", doc.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            String h2 = "<div id=1<p id='2'";
            doc = Org.Jsoup.Jsoup.Parse(h2);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", doc.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void DropsUnterminatedAttribute() {
            // jsoup used to parse this to <p id="foo">, but whatwg, webkit will drop.
            String h1 = "<p id=\"foo";
            Document doc = Org.Jsoup.Jsoup.Parse(h1);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", doc.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ParsesUnterminatedTextarea() {
            Document doc = Org.Jsoup.Jsoup.Parse("<body><p><textarea>one<p>two");
            Element t = doc.Select("textarea").First();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("one<p>two", t.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(1, doc.Select("p").Count);
        }

        [NUnit.Framework.Test]
        public virtual void ParsesUnterminatedOption() {
            // bit weird this -- browsers and spec get stuck in select until there's a </select>
            Document doc = Org.Jsoup.Jsoup.Parse("<body><p><select><option>One<option>Two</p><p>Three</p>");
            Elements options = doc.Select("option");
            NUnit.Framework.Assert.AreEqual(2, options.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", options.First().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("TwoThree", options.Last().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestSelectWithOption() {
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.SetTrackErrors(10);
            Document document = parser.ParseInput("<select><option>Option 1</option></select>", "http://jsoup.org");
            NUnit.Framework.Assert.AreEqual(0, parser.GetErrors().Count);
        }

        [NUnit.Framework.Test]
        public virtual void TestSpaceAfterTag() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div > <a name=\"top\"></a ><p id=1 >Hello</p></div>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div><a name=\"top\"></a><p id=\"1\">Hello</p></div>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CreatesDocumentStructure() {
            String html = "<meta name=keywords /><link rel=stylesheet /><title>jsoup</title><p>Hello world</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element head = doc.Head();
            Element body = doc.Body();
            NUnit.Framework.Assert.AreEqual(1, doc.Children().Count);
            // root node: contains html node
            NUnit.Framework.Assert.AreEqual(2, doc.Child(0).Children().Count);
            // html node: head and body
            NUnit.Framework.Assert.AreEqual(3, head.Children().Count);
            NUnit.Framework.Assert.AreEqual(1, body.Children().Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("keywords", head.GetElementsByTag("meta")[0].Attr
                ("name"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            NUnit.Framework.Assert.AreEqual(0, body.GetElementsByTag("meta").Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("jsoup", doc.Title(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello world", body.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello world", body.Children()[0].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CreatesStructureFromBodySnippet() {
            // the bar baz stuff naturally goes into the body, but the 'foo' goes into root, and the normalisation routine
            // needs to move into the start of the body
            String html = "foo <b>bar</b> baz";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("foo bar baz", doc.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesEscapedData() {
            String html = "<div title='Surf &amp; Turf'>Reef &amp; Beef</div>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element div = doc.GetElementsByTag("div")[0];
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Surf & Turf", div.Attr("title"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Reef & Beef", div.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesDataOnlyTags() {
            String t = "<style>font-family: bold</style>";
            IList<Element> tels = Org.Jsoup.Jsoup.Parse(t).GetElementsByTag("style");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("font-family: bold", tels[0].Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", tels[0].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            String s = "<p>Hello</p><script>obj.insert('<a rel=\"none\" />');\ni++;</script><p>There</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(s);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello There", doc.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("obj.insert('<a rel=\"none\" />');\ni++;", doc.Data
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesTextAfterData() {
            String h = "<html><body>pre <script>inner</script> aft</body></html>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head></head><body>pre<script>inner</script>aft</body></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesTextArea() {
            Document doc = Org.Jsoup.Jsoup.Parse("<textarea>Hello</textarea>");
            Elements els = doc.Select("textarea");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello", els.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello", els.Val(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void PreservesSpaceInTextArea() {
            // preserve because the tag is marked as preserve white space
            Document doc = Org.Jsoup.Jsoup.Parse("<textarea>\n\tOne\n\tTwo\n\tThree\n</textarea>");
            String expect = "One\n\tTwo\n\tThree";
            // the leading and trailing spaces are dropped as a convenience to authors
            Element el = doc.ExpectFirst("textarea");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expect, el.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expect, el.Val(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expect, el.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<textarea>\n\t" + expect + "\n</textarea>", el.
                OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        // but preserved in round-trip html
        [NUnit.Framework.Test]
        public virtual void PreservesSpaceInScript() {
            // preserve because it's content is a data node
            Document doc = Org.Jsoup.Jsoup.Parse("<script>\nOne\n\tTwo\n\tThree\n</script>");
            String expect = "\nOne\n\tTwo\n\tThree\n";
            Element el = doc.Select("script").First();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expect, el.Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One\n\tTwo\n\tThree", el.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<script>" + expect + "</script>", el.OuterHtml(
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void DoesNotCreateImplicitLists() {
            // old jsoup used to wrap this in <ul>, but that's not to spec
            String h = "<li>Point one<li>Point two";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Elements ol = doc.Select("ul");
            // should NOT have created a default ul.
            NUnit.Framework.Assert.AreEqual(0, ol.Count);
            Elements lis = doc.Select("li");
            NUnit.Framework.Assert.AreEqual(2, lis.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("body", ((Element)lis.First().Parent()).TagName(
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            // no fiddling with non-implicit lists
            String h2 = "<ol><li><p>Point the first<li><p>Point the second";
            Document doc2 = Org.Jsoup.Jsoup.Parse(h2);
            NUnit.Framework.Assert.AreEqual(0, doc2.Select("ul").Count);
            NUnit.Framework.Assert.AreEqual(1, doc2.Select("ol").Count);
            NUnit.Framework.Assert.AreEqual(2, doc2.Select("ol li").Count);
            NUnit.Framework.Assert.AreEqual(2, doc2.Select("ol li p").Count);
            NUnit.Framework.Assert.AreEqual(1, doc2.Select("ol li")[0].Children().Count);
        }

        // one p in first li
        [NUnit.Framework.Test]
        public virtual void DiscardsNakedTds() {
            // jsoup used to make this into an implicit table; but browsers make it into a text run
            String h = "<td>Hello<td><p>There<p>now";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello<p>There</p><p>now</p>", TextUtil.StripNewlines
                (doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        // <tbody> is introduced if no implicitly creating table, but allows tr to be directly under table
        [NUnit.Framework.Test]
        public virtual void HandlesNestedImplicitTable() {
            Document doc = Org.Jsoup.Jsoup.Parse("<table><td>1</td></tr> <td>2</td></tr> <td> <table><td>3</td> <td>4</td></table> <tr><td>5</table>"
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<table><tbody><tr><td>1</td></tr><tr><td>2</td></tr><tr><td><table><tbody><tr><td>3</td><td>4</td></tr></tbody></table></td></tr><tr><td>5</td></tr></tbody></table>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesWhatWgExpensesTableExample() {
            // http://www.whatwg.org/specs/web-apps/current-work/multipage/tabular-data.html#examples-0
            Document doc = Org.Jsoup.Jsoup.Parse("<table> <colgroup> <col> <colgroup> <col> <col> <col> <thead> <tr> <th> <th>2008 <th>2007 <th>2006 <tbody> <tr> <th scope=rowgroup> Research and development <td> $ 1,109 <td> $ 782 <td> $ 712 <tr> <th scope=row> Percentage of net sales <td> 3.4% <td> 3.3% <td> 3.7% <tbody> <tr> <th scope=rowgroup> Selling, general, and administrative <td> $ 3,761 <td> $ 2,963 <td> $ 2,433 <tr> <th scope=row> Percentage of net sales <td> 11.6% <td> 12.3% <td> 12.6% </table>"
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<table><colgroup><col></colgroup><colgroup><col><col><col></colgroup><thead><tr><th></th><th>2008</th><th>2007</th><th>2006</th></tr></thead><tbody><tr><th scope=\"rowgroup\">Research and development</th><td>$ 1,109</td><td>$ 782</td><td>$ 712</td></tr><tr><th scope=\"row\">Percentage of net sales</th><td>3.4%</td><td>3.3%</td><td>3.7%</td></tr></tbody><tbody><tr><th scope=\"rowgroup\">Selling, general, and administrative</th><td>$ 3,761</td><td>$ 2,963</td><td>$ 2,433</td></tr><tr><th scope=\"row\">Percentage of net sales</th><td>11.6%</td><td>12.3%</td><td>12.6%</td></tr></tbody></table>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesTbodyTable() {
            Document doc = Org.Jsoup.Jsoup.Parse("<html><head></head><body><table><tbody><tr><td>aaa</td><td>bbb</td></tr></tbody></table></body></html>"
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<table><tbody><tr><td>aaa</td><td>bbb</td></tr></tbody></table>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesImplicitCaptionClose() {
            Document doc = Org.Jsoup.Jsoup.Parse("<table><caption>A caption<td>One<td>Two");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<table><caption>A caption</caption><tbody><tr><td>One</td><td>Two</td></tr></tbody></table>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NoTableDirectInTable() {
            Document doc = Org.Jsoup.Jsoup.Parse("<table> <td>One <td><table><td>Two</table> <table><td>Three");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<table><tbody><tr><td>One</td><td><table><tbody><tr><td>Two</td></tr></tbody></table><table><tbody><tr><td>Three</td></tr></tbody></table></td></tr></tbody></table>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void IgnoresDupeEndTrTag() {
            Document doc = Org.Jsoup.Jsoup.Parse("<table><tr><td>One</td><td><table><tr><td>Two</td></tr></tr></table></td><td>Three</td></tr></table>"
                );
            // two </tr></tr>, must ignore or will close table
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<table><tbody><tr><td>One</td><td><table><tbody><tr><td>Two</td></tr></tbody></table></td><td>Three</td></tr></tbody></table>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesBaseTags() {
            // only listen to the first base href
            String h = "<a href=1>#</a><base href='/2/'><a href='3'>#</a><base href='http://bar'><a href=/4>#</a>";
            Document doc = Org.Jsoup.Jsoup.Parse(h, "http://foo/");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://foo/2/", doc.BaseUri(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // gets set once, so doc and descendants have first only
            Elements anchors = doc.GetElementsByTag("a");
            NUnit.Framework.Assert.AreEqual(3, anchors.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://foo/2/", anchors[0].BaseUri(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://foo/2/", anchors[1].BaseUri(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://foo/2/", anchors[2].BaseUri(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://foo/2/1", anchors[0].AbsUrl("href"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://foo/2/3", anchors[1].AbsUrl("href"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://foo/4", anchors[2].AbsUrl("href"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesProtocolRelativeUrl() {
            String @base = "https://example.com/";
            String html = "<img src='//example.net/img.jpg'>";
            Document doc = Org.Jsoup.Jsoup.Parse(html, @base);
            Element el = doc.Select("img").First();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("https://example.net/img.jpg", el.AbsUrl("src"), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesCdataAsBogusCommentInHtml() {
            String h = "<div id=1><![CDATA[<html>\n <foo><&amp;]]></div>";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser().SetTrackErrors(1);
            Document doc = Org.Jsoup.Jsoup.Parse(h, "", parser);
            Element div = doc.ExpectFirst("#1");
            Comment comment = iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf<Comment>(div.ChildNode(0), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("[CDATA[<html", comment.GetData(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // closes at the first '>'
            Element foo = div.ExpectFirst("foo");
            // remaining source continues as HTML
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<&]]>", foo.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // reports after the recognized CDATA opener
            NUnit.Framework.Assert.AreEqual(1, parser.GetErrors().Count);
            ParseError error = parser.GetErrors()[0];
            NUnit.Framework.Assert.AreEqual(h.IndexOf("<html>", StringComparison.Ordinal), error.GetPosition());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1:20", error.GetCursorPos(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CdataParsingDependsOnNamespaceAndParser() {
            String htmlInput = "<div id=html><![CDATA[Html > tail]]></div>" + "<svg><![CDATA[Svg > data]]><foreignObject><![CDATA[Integrated SVG > data]]>"
                 + "<p><![CDATA[Foreign HTML > tail]]></p></foreignObject>" + "<g><![CDATA[Nested SVG > data]]></g></svg>"
                 + "<math><![CDATA[Math > data]]></math>";
            Document html = Org.Jsoup.Jsoup.Parse(htmlInput);
            // in the HTML namespace this is a bogus comment, which closes at the first '>'
            Element div = html.ExpectFirst("#html");
            Comment comment = iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf<Comment>(div.ChildNode(0), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("[CDATA[Html ", comment.GetData(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" tail]]>", iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf
                <TextNode>(div.ChildNode(1), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message)).GetWholeText
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            // foreign content recognizes CDATA, including after returning from an HTML integration point
            Element svg = html.ExpectFirst("svg");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Svg > data", iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf
                <CDataNode>(svg.ChildNode(0), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message)).
                GetWholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Element nestedSvg = svg.ExpectFirst("g");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceSvg, nestedSvg.
                Tag().Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Nested SVG > data", iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf
                <CDataNode>(nestedSvg.ChildNode(0), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message)
                ).GetWholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Element math = html.ExpectFirst("math");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceMathml, math.Tag
                ().Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Math > data", iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf
                <CDataNode>(math.ChildNode(0), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message))
                .GetWholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            // direct content uses the SVG namespace, while HTML children return to bogus comment parsing
            Element foreignObject = svg.ExpectFirst("foreignObject");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Integrated SVG > data", iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf
                <CDataNode>(foreignObject.ChildNode(0), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message)
                ).GetWholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Element foreignHtml = foreignObject.ExpectFirst("p");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceHtml, foreignHtml
                .Tag().Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Comment foreignComment = iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf<Comment>(foreignHtml
                .ChildNode(0), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("[CDATA[Foreign HTML ", foreignComment.GetData()
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" tail]]>", iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf
                <TextNode>(foreignHtml.ChildNode(1), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message)
                ).GetWholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            // the XML parser recognizes CDATA even when the element is in the HTML namespace
            String xmlInput = iText.Sharpen.Runtime.JavaString.Format("<p xmlns='%s'><![CDATA[Nine > Ten]]></p>", Org.Jsoup.Parser.Parser
                .NamespaceHtml);
            Document xml = Org.Jsoup.Jsoup.Parse(xmlInput, "", Org.Jsoup.Parser.Parser.XmlParser());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceHtml, xml.ExpectFirst
                ("p").Tag().Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Nine > Ten", iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf
                <CDataNode>(xml.ExpectFirst("p").ChildNode(0), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message)
                ).GetWholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void FragmentParsingUsesContextNamespace() {
            String fragment = "<![CDATA[One > Two]]><child />";
            Element html = Org.Jsoup.Jsoup.Parse("<div></div>").ExpectFirst("div");
            html.Html(fragment);
            Comment comment = iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf<Comment>(html.ChildNode(0)
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("[CDATA[One ", comment.GetData(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" Two]]>", iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf
                <TextNode>(html.ChildNode(1), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message)).
                GetWholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceHtml, html.ExpectFirst
                ("child").Tag().Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            NUnit.Framework.Assert.AreEqual(3, html.ChildNodeSize());
            Element svg = Org.Jsoup.Jsoup.Parse("<svg></svg>").ExpectFirst("svg");
            svg.Html(fragment);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One > Two", iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf
                <CDataNode>(svg.ChildNode(0), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message)).
                GetWholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceSvg, svg.ExpectFirst
                ("child").Tag().Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            NUnit.Framework.Assert.AreEqual(2, svg.ChildNodeSize());
            Element math = Org.Jsoup.Jsoup.Parse("<math></math>").ExpectFirst("math");
            math.Html(fragment);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One > Two", iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf
                <CDataNode>(math.ChildNode(0), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message))
                .GetWholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceMathml, math.ExpectFirst
                ("child").Tag().Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            NUnit.Framework.Assert.AreEqual(2, math.ChildNodeSize());
            Document xmlDoc = Org.Jsoup.Jsoup.Parse("<root />", "", Org.Jsoup.Parser.Parser.XmlParser());
            Element xml = xmlDoc.ExpectFirst("root");
            xml.Html(fragment);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One > Two", iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf
                <CDataNode>(xml.ChildNode(0), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message)).
                GetWholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceXml, xml.ExpectFirst
                ("child").Tag().Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            NUnit.Framework.Assert.AreEqual(2, xml.ChildNodeSize());
        }

        [NUnit.Framework.Test]
        public virtual void FragmentParsingPreservesHtmlIntegrationPoints() {
            Document doc = Org.Jsoup.Jsoup.Parse("<svg><foreignObject></foreignObject></svg>" + "<math><annotation-xml encoding=text/html></annotation-xml></math>"
                );
            Element foreignObject = doc.ExpectFirst("foreignObject");
            foreignObject.Html("<section />");
            NUnit.Framework.Assert.AreEqual(1, foreignObject.ChildNodeSize());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceHtml, foreignObject
                .ExpectFirst("section").Tag().Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element annotation = doc.ExpectFirst("annotation-xml");
            annotation.Html("<section />");
            NUnit.Framework.Assert.AreEqual(1, annotation.ChildNodeSize());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceHtml, annotation
                .ExpectFirst("section").Tag().Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void FragmentTokeniserStateUsesContextNamespace() {
            Document doc = Org.Jsoup.Jsoup.Parse("<svg><noscript id=n></noscript><plaintext id=p></plaintext><script id=ss></script></svg>"
                 + "<math><script id=s></script></math>");
            Element svgNoscript = doc.ExpectFirst("#n");
            svgNoscript.Html("<child></child>");
            Element noscriptChild = iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf<Element>(svgNoscript
                .ChildNode(0), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceSvg, noscriptChild
                .Tag().Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            NUnit.Framework.Assert.AreEqual(1, svgNoscript.ChildNodeSize());
            Element svgPlaintext = doc.ExpectFirst("#p");
            svgPlaintext.Html("<child></child>");
            Element plaintextChild = iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf<Element>(svgPlaintext
                .ChildNode(0), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceSvg, plaintextChild
                .Tag().Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            NUnit.Framework.Assert.AreEqual(1, svgPlaintext.ChildNodeSize());
            Element svgScript = doc.ExpectFirst("#ss");
            svgScript.Html("<child></child>");
            Element svgScriptChild = iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf<Element>(svgScript.
                ChildNode(0), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceSvg, svgScriptChild
                .Tag().Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            NUnit.Framework.Assert.AreEqual(1, svgScript.ChildNodeSize());
            Element mathScript = doc.ExpectFirst("#s");
            mathScript.Html("<child></child>");
            Element scriptChild = iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf<Element>(mathScript.ChildNode
                (0), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceMathml, scriptChild
                .Tag().Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            NUnit.Framework.Assert.AreEqual(1, mathScript.ChildNodeSize());
            Element htmlScript = Org.Jsoup.Jsoup.Parse("<script></script>").ExpectFirst("script");
            htmlScript.Html("<child></child>");
            DataNode scriptData = iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf<DataNode>(htmlScript.ChildNode
                (0), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<child></child>", scriptData.GetWholeData(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(1, htmlScript.ChildNodeSize());
        }

        [NUnit.Framework.Test]
        public virtual void RoundTripsCdata() {
            String h = "<svg id=1><![CDATA[\n<html>\n <foo><&amp;]]></svg>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Element svg = doc.ExpectFirst("#1");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html>\n <foo><&amp;", svg.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(0, svg.Children().Count);
            NUnit.Framework.Assert.AreEqual(1, svg.ChildNodeSize());
            // no elements, one text node
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<svg id=\"1\"><![CDATA[\n<html>\n <foo><&amp;]]></svg>"
                , svg.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            CDataNode cdata = iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf<CDataNode>(svg.TextNodes()
                [0], _failure_ => new NUnit.Framework.AssertionException(_failure_.Message));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("\n<html>\n <foo><&amp;", cdata.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesCdataAcrossBuffer() {
            StringBuilder sb = new StringBuilder();
            while (sb.Length <= CharacterReader.BufferSize) {
                sb.Append("A suitable amount of CData.\n");
            }
            String cdata = sb.ToString();
            String h = "<svg><![CDATA[" + cdata + "]]></svg>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Element svg = doc.ExpectFirst("svg");
            CDataNode node = iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf<CDataNode>(svg.ChildNode(0)
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(cdata, node.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesCdataInScript() {
            String html = "<script type=\"text/javascript\">//<![CDATA[\n\n  foo();\n//]]></script>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            String data = "//<![CDATA[\n\n  foo();\n//]]>";
            Element script = doc.SelectFirst("script");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", script.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // won't be parsed as cdata because in script data section
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(data, script.Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(html, script.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            DataNode dataNode = (DataNode)script.ChildNode(0);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(data, dataNode.GetWholeData(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        // see - not a cdata node, because in script. contrast with XmlTreeBuilder - will be cdata.
        [NUnit.Framework.Test]
        public virtual void HandlesUnclosedBogusCommentAtEOF() {
            // https://github.com/jhy/jsoup/issues/349 would crash, as character reader would try to seek past EOF
            String h = "<![CDATA[]]";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Comment comment = iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf<Comment>(doc.ChildNode(0), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("[CDATA[]]", comment.GetData(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandleCDataInText() {
            String h = "<svg><text>One <![CDATA[Two <&]]> Three</text></svg>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Element text = doc.ExpectFirst("text");
            IList<Node> nodes = text.ChildNodes();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One ", ((TextNode)nodes[0]).GetWholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two <&", ((TextNode)nodes[1]).GetWholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two <&", ((CDataNode)nodes[1]).GetWholeText(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" Three", ((TextNode)nodes[2]).GetWholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<text>One <![CDATA[Two <&]]> Three</text>", text
                .OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void CdataNodesAreTextNodes() {
            String h = "<svg><text>One <![CDATA[ Two <& ]]> Three</text></svg>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Element text = doc.ExpectFirst("text");
            IList<TextNode> nodes = text.TextNodes();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One ", nodes[0].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" Two <& ", nodes[1].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" Three", nodes[2].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesInvalidStartTags() {
            String h = "<div>Hello < There <&amp;></div>";
            // parse to <div {#text=Hello < There <&>}>
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello < There <&>", doc.Select("div").First().Text
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesUnknownTags() {
            String h = "<div><foo title=bar>Hello<foo title=qux>there</foo></div>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Elements foos = doc.Select("foo");
            NUnit.Framework.Assert.AreEqual(2, foos.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("bar", foos.First().Attr("title"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("qux", foos.Last().Attr("title"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("there", foos.Last().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesUnknownInlineTags() {
            String h = "<p><cust>Test</cust></p><p><cust><cust>Test</cust></cust></p>";
            Document doc = Org.Jsoup.Jsoup.ParseBodyFragment(h);
            String @out = doc.Body().Html();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(h, TextUtil.StripNewlines(@out), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ParsesBodyFragment() {
            String h = "<!-- comment --><p><a href='foo'>One</a></p>";
            Document doc = Org.Jsoup.Jsoup.ParseBodyFragment(h, "http://example.com");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<body><!-- comment --><p><a href=\"foo\">One</a></p></body>"
                , TextUtil.StripNewlines(doc.Body().OuterHtml()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/foo", doc.Select("a").First(
                ).AbsUrl("href"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void ParseBodyIsIndexNoAttributes() {
            // https://github.com/jhy/jsoup/issues/1404
            String expectedHtml = "<isindex></isindex>";
            Document doc = Org.Jsoup.Jsoup.Parse("<isindex>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expectedHtml, doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            doc = Org.Jsoup.Jsoup.ParseBodyFragment("<isindex>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expectedHtml, doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            doc = Org.Jsoup.Jsoup.ParseBodyFragment("<table><input></table>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<input>\n<table></table>", doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SiblingIndexFromFragment() {
            Document doc = Org.Jsoup.Jsoup.ParseBodyFragment("<table><input></table>");
            Element input = doc.ExpectFirst("input");
            Element table = doc.ExpectFirst("table");
            NUnit.Framework.Assert.AreEqual(0, input.SiblingIndex());
            NUnit.Framework.Assert.AreEqual(1, table.SiblingIndex());
        }

        [NUnit.Framework.Test]
        public virtual void SiblingIndexFromParse() {
            Document doc = Org.Jsoup.Jsoup.Parse("<table><input></table>");
            Element input = doc.ExpectFirst("input");
            Element table = doc.ExpectFirst("table");
            NUnit.Framework.Assert.AreEqual(0, input.SiblingIndex());
            NUnit.Framework.Assert.AreEqual(1, table.SiblingIndex());
        }

        [NUnit.Framework.Test]
        public virtual void HandlesUnknownNamespaceTags() {
            String h = "<foo:bar id='1' /><abc:def id=2>Foo<p>Hello</p></abc:def><foo:bar>There</foo:bar>";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.TagSet().ValueOf("foo:bar", Org.Jsoup.Parser.Parser.NamespaceHtml).Set(Org.Jsoup.Parser.Tag.SelfClose
                );
            Document doc = Org.Jsoup.Jsoup.Parse(h, parser);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<foo:bar id=\"1\"></foo:bar><abc:def id=\"2\">Foo<p>Hello</p></abc:def><foo:bar>There</foo:bar>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        // we used to allow self-closing for any tag in html, but spec no longer allows
        [NUnit.Framework.Test]
        public virtual void HandlesKnownEmptyBlocks() {
            // by default, self-closing flag has no impact (see detailed tests for self-closing below)
            String h = "<div id='1' /><script src='/foo'></script><div id=2><img /><img></div><a id=3 /><i /><foo /><foo>One</foo> <hr /> hr text <hr> hr text two";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div id=\"1\"><script src=\"/foo\"></script><div id=\"2\"><img><img></div><a id=\"3\"><i><foo><foo>One</foo><hr>hr text<hr>hr text two</foo></i></a></div>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesEmptyNoFrames() {
            // can modify parser to allow self closing
            String h = "<html><head><noframes /><meta name=foo></head><body>One</body></html>";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.TagSet().ValueOf("noframes", Org.Jsoup.Parser.Parser.NamespaceHtml).Set(Org.Jsoup.Parser.Tag.SelfClose
                );
            Document doc = Org.Jsoup.Jsoup.Parse(h, parser);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head><noframes></noframes><meta name=\"foo\"></head><body>One</body></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesKnownEmptyStyle() {
            String h = "<html><head><style /><meta name=foo></head><body>One</body></html>";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.TagSet().ValueOf("style", Org.Jsoup.Parser.Parser.NamespaceHtml).Set(Org.Jsoup.Parser.Tag.SelfClose
                );
            Document doc = Org.Jsoup.Jsoup.Parse(h, parser);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head><style></style><meta name=\"foo\"></head><body>One</body></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesKnownEmptyTitle() {
            String h = "<html><head><title /><meta name=foo></head><body>One</body></html>";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.TagSet().ValueOf("title", Org.Jsoup.Parser.Parser.NamespaceHtml).Set(Org.Jsoup.Parser.Tag.SelfClose
                );
            Document doc = Org.Jsoup.Jsoup.Parse(h, parser);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head><title></title><meta name=\"foo\"></head><body>One</body></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesKnownEmptyIframe() {
            String h = "<p>One</p><iframe id=1 /><p>Two";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.TagSet().ValueOf("iframe", Org.Jsoup.Parser.Parser.NamespaceHtml).Set(Org.Jsoup.Parser.Tag.SelfClose
                );
            Document doc = Org.Jsoup.Jsoup.Parse(h, parser);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head></head><body><p>One</p><iframe id=\"1\"></iframe><p>Two</p></body></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesSolidusAtAttributeEnd() {
            // this test makes sure [<a href=/>link</a>] is parsed as [<a href="/">link</a>], not [<a href="" /><a>link</a>]
            String h = "<a href=/>link</a>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<a href=\"/\">link</a>", doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesMultiClosingBody() {
            String h = "<body><p>Hello</body><p>there</p></body></body></html><p>now";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            NUnit.Framework.Assert.AreEqual(3, doc.Select("p").Count);
            NUnit.Framework.Assert.AreEqual(3, doc.Body().Children().Count);
        }

        [NUnit.Framework.Test]
        public virtual void HandlesUnclosedDefinitionLists() {
            // jsoup used to create a <dl>, but that's not to spec
            String h = "<dt>Foo<dd>Bar<dt>Qux<dd>Zug";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            NUnit.Framework.Assert.AreEqual(0, doc.Select("dl").Count);
            // no auto dl
            NUnit.Framework.Assert.AreEqual(4, doc.Select("dt, dd").Count);
            Elements dts = doc.Select("dt");
            NUnit.Framework.Assert.AreEqual(2, dts.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Zug", dts[1].NextElementSibling().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesBlocksInDefinitions() {
            // per the spec, dt and dd are inline, but in practise are block
            String h = "<dl><dt><div id=1>Term</div></dt><dd><div id=2>Def</div></dd></dl>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("dt", ((Element)doc.Select("#1").First().Parent(
                )).TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("dd", ((Element)doc.Select("#2").First().Parent(
                )).TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<dl><dt><div id=\"1\">Term</div></dt><dd><div id=\"2\">Def</div></dd></dl>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesFrames() {
            String h = "<html><head><script></script><noscript></noscript></head><frameset><frame src=foo></frame><frame src=foo></frameset></html>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head><script></script><noscript></noscript></head><frameset><frame src=\"foo\"><frame src=\"foo\"></frameset></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        // no body auto vivification
        [NUnit.Framework.Test]
        public virtual void IgnoresContentAfterFrameset() {
            String h = "<html><head><title>One</title></head><frameset><frame /><frame /></frameset><table></table></html>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head><title>One</title></head><frameset><frame><frame></frameset></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        // no body, no table. No crash!
        [NUnit.Framework.Test]
        public virtual void PlacesCommentsAfterFrameset() {
            String html = "<html><head></head><frameset><frame></frameset><!--after frameset--></html><!--after html-->";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            doc.GetOutputSettings().PrettyPrint(false);
            Element htmlEl = doc.ExpectFirst("html");
            Comment afterFrameset = iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf<Comment>(htmlEl.ChildNode
                (2), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message));
            Comment afterHtml = iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf<Comment>(doc.ChildNode(1
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(htmlEl, ((Element)afterFrameset.Parent()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(doc, ((Element)afterHtml.Parent()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(html, doc.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesJavadocFont() {
            String h = "<TD BGCOLOR=\"#EEEEFF\" CLASS=\"NavBarCell1\">    <A HREF=\"deprecated-list.html\"><FONT CLASS=\"NavBarFont1\"><B>Deprecated</B></FONT></A>&nbsp;</TD>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Element a = doc.Select("a").First();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Deprecated", a.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("font", a.Child(0).TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("b", a.Child(0).Child(0).TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesBaseWithoutHref() {
            String h = "<head><base target='_blank'></head><body><a href=/foo>Test</a></body>";
            Document doc = Org.Jsoup.Jsoup.Parse(h, "http://example.com/");
            Element a = doc.Select("a").First();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("/foo", a.Attr("href"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/foo", a.Attr("abs:href"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NormalisesDocument() {
            String h = "<!doctype html>One<html>Two<head>Three<link></head>Four<body>Five </body>Six </html>Seven ";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!doctype html><html><head></head><body>OneTwoThree<link>FourFive Six Seven</body></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NormalisesEmptyDocument() {
            Document doc = Org.Jsoup.Jsoup.Parse("");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head></head><body></body></html>", TextUtil
                .StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void NormalisesHeadlessBody() {
            Document doc = Org.Jsoup.Jsoup.Parse("<html><body><span class=\"foo\">bar</span>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head></head><body><span class=\"foo\">bar</span></body></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NormalisedBodyAfterContent() {
            Document doc = Org.Jsoup.Jsoup.Parse("<font face=Arial><body class=name><div>One</div></body></font>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head></head><body class=\"name\"><font face=\"Arial\"><div>One</div></font></body></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void FindsCharsetInMalformedMeta() {
            String h = "<meta http-equiv=Content-Type content=text/html; charset=gb2312>";
            // example cited for reason of html5's <meta charset> element
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("gb2312", doc.Select("meta").Attr("charset"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestHgroup() {
            // jsoup used to not allow hgroup in h{n}, but that's not in spec, and browsers are OK
            Document doc = Org.Jsoup.Jsoup.Parse("<h1>Hello <h2>There <hgroup><h1>Another<h2>headline</hgroup> <hgroup><h1>More</h1><p>stuff</p></hgroup>"
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<h1>Hello</h1><h2>There<hgroup><h1>Another</h1><h2>headline</h2></hgroup><hgroup><h1>More</h1><p>stuff</p></hgroup></h2>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestRelaxedTags() {
            Document doc = Org.Jsoup.Jsoup.Parse("<abc_def id=1>Hello</abc_def> <abc-def>There</abc-def>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<abc_def id=\"1\">Hello</abc_def> <abc-def>There</abc-def>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestHeaderContents() {
            // h* tags (h1 .. h9) in browsers can handle any internal content other than other h*. which is not per any
            // spec, which defines them as containing phrasing content only. so, reality over theory.
            Document doc = Org.Jsoup.Jsoup.Parse("<h1>Hello <div>There</div> now</h1> <h2>More <h3>Content</h3></h2>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<h1>Hello<div>There</div>now</h1><h2>More</h2><h3>Content</h3>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestSpanContents() {
            // like h1 tags, the spec says SPAN is phrasing only, but browsers and publisher treat span as a block tag
            Document doc = Org.Jsoup.Jsoup.Parse("<span>Hello <div>there</div> <span>now</span></span>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<span>Hello <div>there</div> <span>now</span></span>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ParsesImageInNoscriptFallbackInHead() {
            Document doc = Org.Jsoup.Jsoup.Parse("<html><head><noscript><img src='foo'></noscript></head><body><p>Hello</p></body></html>"
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head><noscript><img src=\"foo\"></noscript></head><body><p>Hello</p></body></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ParsesNoscriptFallbackAsContainedDomInHead() {
            Document doc = Org.Jsoup.Jsoup.Parse("<head><noscript><p>head</p><img src=x><title>N</title></noscript><title>After</title></head><body>B</body>"
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head><noscript><p>head</p><img src=\"x\"><title>N</title></noscript><title>After</title></head><body>B</body></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NoscriptFallbackDoesNotCloseOuterHead() {
            Document doc = Org.Jsoup.Jsoup.Parse("<head><noscript></head><p>x</p></noscript><title>T</title></head><body>B</body>"
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head><noscript><p>x</p></noscript><title>T</title></head><body>B</body></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ParsesNoscriptFallbackAsPlainMarkupIsland() {
            Document doc = Org.Jsoup.Jsoup.Parse("<body><noscript><p>one<p>two<ul><li>a<li>b</ul></noscript>B</body>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head></head><body><noscript><p>one<p>two<ul><li>a<li>b</li></li></ul></p></p></noscript>B</body></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void EncodedNoscriptFallbackRemainsText() {
            Document doc = Org.Jsoup.Jsoup.Parse("<body><noscript>&lt;p&gt;x&lt;/p&gt;</noscript></body>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head></head><body><noscript>&lt;p&gt;x&lt;/p&gt;</noscript></body></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NoscriptFallbackUsesTextTokenization() {
            Document doc = Org.Jsoup.Jsoup.Parse("<noscript><script><p>x</p></script><title><i>t</i></title><title /></noscript><p>after</p>"
                );
            Element script = doc.ExpectFirst("noscript script");
            Elements titles = doc.Select("noscript title");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>x</p>", script.Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(script.SelectFirst("p"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("&lt;i&gt;t&lt;/i&gt;", titles[0].Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", titles[1].Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("after", doc.ExpectFirst("body > p").Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.TagSet().ValueOf("x-data", Org.Jsoup.Parser.Parser.NamespaceHtml).Set(Org.Jsoup.Parser.Tag.Data);
            Document custom = Org.Jsoup.Jsoup.Parse("<noscript><x-data><p>x</p></x-data></noscript>", "", parser);
            Element data = custom.ExpectFirst("x-data");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>x</p>", data.Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(data.SelectFirst("p"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void UnclosedTextElementUsesHtmlTokenizationInsideNoscript() {
            // script-data tokenization owns the apparent noscript end tag through EOF (effectively same as spec; unclosed rcdata will eat remaining content)
            Document doc = Org.Jsoup.Jsoup.Parse("<body><noscript><script>bad</noscript><p>after</p>");
            Element script = doc.ExpectFirst("noscript > script");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("bad</noscript><p>after</p>", script.Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(doc.SelectFirst("p"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NoscriptFallbackDoesNotEnterPlaintextMode() {
            Document doc = Org.Jsoup.Jsoup.Parse("<noscript><plaintext><p>x</p></noscript><p>after</p>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head><noscript><plaintext><p>x</p></plaintext></noscript></head><body><p>after</p></body></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NoscriptFallbackHonoursTagSetVoids() {
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.TagSet().ValueOf("fallback", Org.Jsoup.Parser.Parser.NamespaceHtml).Set(Org.Jsoup.Parser.Tag.Void);
            Document doc = Org.Jsoup.Jsoup.Parse("<noscript><fallback><p>x</p></noscript>", "", parser);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head><noscript><fallback><p>x</p></noscript></head><body></body></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void DoesNotEnterTableOrSelectModesInsideNoscript() {
            Document table = Org.Jsoup.Jsoup.Parse("<table><noscript><tr><td>x</td></tr></noscript></table>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head></head><body><table><noscript><tr><td>x</td></tr></noscript></table></body></html>"
                , TextUtil.StripNewlines(table.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Document select = Org.Jsoup.Jsoup.Parse("<select><noscript><option>x</option></noscript></select>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head></head><body><select><noscript><option>x</option></noscript></select></body></html>"
                , TextUtil.StripNewlines(select.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NoscriptFragmentContextUsesIslandParsing() {
            Document doc = Org.Jsoup.Jsoup.Parse("<noscript></noscript>");
            Element noscript = doc.ExpectFirst("noscript");
            noscript.Html("<table><tr><td>x</td></tr></table>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<table><tr><td>x</td></tr></table>", TextUtil.StripNewlines
                (noscript.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void NoscriptFragmentContextCannotBeClosedByInput() {
            // a synthetic fragment context is not part of the input, so its end tag cannot close the island:
            Document doc = Org.Jsoup.Jsoup.Parse("<noscript></noscript>");
            Element noscript = doc.ExpectFirst("noscript");
            noscript.Html("<p>one</noscript><table><tr><td>x</td></tr></table>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>one<table><tr><td>x</td></tr></table></p>", 
                TextUtil.StripNewlines(noscript.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NestedNoscriptCanCloseWithinFragmentContext() {
            // input-created noscript still closes normally above the synthetic context boundary:
            Document doc = Org.Jsoup.Jsoup.Parse("<noscript></noscript>");
            Element noscript = doc.ExpectFirst("noscript");
            noscript.Html("<noscript><b>x</b></noscript><table><tr><td>y</td></tr></table>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<noscript><b>x</b></noscript><table><tr><td>y</td></tr></table>"
                , TextUtil.StripNewlines(noscript.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TreatsForeignContentAsPlainHtmlInsideNoscript() {
            Document doc = Org.Jsoup.Jsoup.Parse("<body><noscript><svg><path d='M0 0'></path><foreignObject><p>x</p></foreignObject></svg><p>y</p></noscript></body>"
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head></head><body><noscript><svg><path d=\"M0 0\"></path><foreignobject><p>x</p></foreignobject></svg><p>y</p></noscript></body></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NoscriptFallbackEndTagInsideCommentIsNotAClose() {
            Document doc = Org.Jsoup.Jsoup.Parse("<noscript><!-- </noscript> --><p>x</p></noscript>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head><noscript><!-- </noscript> --><p>x</p></noscript></head><body></body></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NoscriptFallbackEndTagInsideAttributeIsNotAClose() {
            Document doc = Org.Jsoup.Jsoup.Parse("<noscript><div data='</noscript>'>x</div></noscript>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head><noscript><div data=\"&lt;/noscript&gt;\">x</div></noscript></head><body></body></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NoscriptReconstructsFormattingElementsInBody() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p><b>one</p><noscript>two</noscript>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p><b>one</b></p><b><noscript>two</noscript></b>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NoscriptFallbackContentBlocksFrameset() {
            Document doc = Org.Jsoup.Jsoup.Parse("<head></head><noscript><p>x</p></noscript><frameset><frame src=x></frameset>"
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head></head><body><noscript><p>x</p></noscript></body></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void EmptyNoscriptFallbackDoesNotBlockFrameset() {
            Document doc = Org.Jsoup.Jsoup.Parse("<head></head><noscript><!--x--></noscript><frameset><frame src=x></frameset>"
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head></head><frameset><frame src=\"x\"></frameset></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NoscriptFallbackDoesNotMutateOuterFormattingElement() {
            Document doc = Org.Jsoup.Jsoup.Parse("<a href=1><noscript><a href=2>x</a></noscript>y</a>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<a href=\"1\"><noscript><a href=\"2\">x</a></noscript>y</a>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NoscriptFallbackTemplateDoesNotTrapParser() {
            Document doc = Org.Jsoup.Jsoup.Parse("<body><noscript><template><b>x</noscript><p>after</p>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<noscript><template><b>x</b></template></noscript><p>after</p>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NestedNoscriptStartDoesNotCreateNestedIsland() {
            Document doc = Org.Jsoup.Jsoup.Parse("<noscript><noscript></noscript><p>body</p>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head><noscript><noscript></noscript></noscript></head><body><p>body</p></body></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NoscriptFallbackDoesNotResetToOuterInsertionMode() {
            Document doc = Org.Jsoup.Jsoup.Parse("<head><noscript><select></select><p>x</p></noscript><title>T</title></head>"
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head><noscript><select></select><p>x</p></noscript><title>T</title></head><body></body></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NoscriptFallbackDoesNotLeakFormPointer() {
            Document doc = Org.Jsoup.Jsoup.Parse("<head><noscript><form id=a><p>x</p></noscript></head><body><form id=b><input name=y></form></body>"
                );
            NUnit.Framework.Assert.IsNotNull(doc.SelectFirst("noscript form#a"));
            NUnit.Framework.Assert.IsNotNull(doc.SelectFirst("body form#b"));
        }

        [NUnit.Framework.Test]
        public virtual void NestedNoscriptFallbackDoesNotReparseRecursively() {
            StringBuilder html = new StringBuilder("<noscript>");
            for (int i = 0; i < 2000; i++) {
                html.Append("<noscript>");
            }
            html.Append("</noscript>");
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser().SetMaxDepth(32);
            Document doc = iText.Sharpen.Runtime.Testing.JavaAssertions.DoesNotThrow<Document>(() => Org.Jsoup.Jsoup.Parse
                (html.ToString(), "", parser), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, 
                _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(2001, doc.Select("noscript").Count);
        }

        [NUnit.Framework.Test]
        public virtual void NoscriptFallbackUsesOuterParserBookkeeping() {
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser().SetTrackErrors(10);
            Document doc = Org.Jsoup.Jsoup.Parse("<body>\n<noscript><x-noscript a=1 a=2>One</x-noscript></noscript>", 
                "", parser);
            NUnit.Framework.Assert.IsNotNull(doc.SelectFirst("x-noscript"));
            NUnit.Framework.Assert.IsNotNull(parser.TagSet().Get("x-noscript", Org.Jsoup.Parser.Parser.NamespaceHtml));
            NUnit.Framework.Assert.AreEqual(1, parser.GetErrors().Count);
            AssertErrorsContain("<2:31>: Dropped duplicate attribute(s) in tag [x-noscript]", parser.GetErrors());
        }

        [NUnit.Framework.Test]
        public virtual void TestUnclosedNoscriptInHead() {
            // Was getting "EOF" in html output, because the #anythingElse handler was calling an undefined toString, so used object.toString.
            String[] strings = new String[] { "<noscript>", "<noscript>One" };
            foreach (String html in strings) {
                Document doc = Org.Jsoup.Jsoup.Parse(html);
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(html + "</noscript>", TextUtil.StripNewlines(doc
                    .Head().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                    );
            }
        }

        [NUnit.Framework.Test]
        public virtual void TestAFlowContents() {
            // html5 has <a> as either phrasing or block
            Document doc = Org.Jsoup.Jsoup.Parse("<a>Hello <div>there</div> <span>now</span></a>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<a>Hello \n <div>there</div> \n <span>now</span></a>"
                , (doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestFontFlowContents() {
            // html5 has no definition of <font>; often used as flow
            Document doc = Org.Jsoup.Jsoup.Parse("<font>Hello <div>there</div> <span>now</span></font>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<font>Hello <div>there</div> <span>now</span></font>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesMisnestedTagsBI() {
            // whatwg: <b><i></b></i>
            String h = "<p>1<b>2<i>3</b>4</i>5</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>1<b>2<i>3</i></b><i>4</i>5</p>", doc.Body().
                Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        // adoption agency on </b>, reconstruction of formatters on 4.
        [NUnit.Framework.Test]
        public virtual void HandlesMisnestedTagsBP() {
            //  whatwg: <b><p></b></p>
            String h = "<b>1<p>2</b>3</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<b>1</b>\n<p><b>2</b>3</p>", doc.Body().Html(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesMisnestedAInDivs() {
            String h = "<a 1><div 2><div 3><a 4>child</a></div></div></a>";
            String w = "<a 1></a> <div 2> <a 1></a> <div 3> <a 1></a><a 4>child</a> </div> </div>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(StringUtil.NormaliseWhitespace(w), StringUtil.NormaliseWhitespace
                (doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void HandlesUnexpectedMarkupInTables() {
            // whatwg - tests markers in active formatting (if they didn't work, would get in table)
            // also tests foster parenting
            String h = "<table><b><tr><td>aaa</td></tr>bbb</table>ccc";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<b></b><b>bbb</b><table><tbody><tr><td>aaa</td></tr></tbody></table><b>ccc</b>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesUnclosedFormattingElements() {
            // whatwg: formatting elements get collected and applied, but excess elements are thrown away
            String h = "<!DOCTYPE html>\n" + "<p><b class=x><b class=x><b><b class=x><b class=x><b>X\n" + "<p>X\n" + "<p><b><b class=x><b>X\n"
                 + "<p></b></b></b></b></b></b>X";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            doc.GetOutputSettings().IndentAmount(0);
            String want = "<!doctype html>\n" + "<html>\n" + "<head></head>\n" + "<body>\n" + "<p><b class=\"x\"><b class=\"x\"><b><b class=\"x\"><b class=\"x\"><b>X </b></b></b></b></b></b></p>\n"
                 + "<p><b class=\"x\"><b><b class=\"x\"><b class=\"x\"><b>X </b></b></b></b></b></p>\n" + "<p><b class=\"x\"><b><b class=\"x\"><b class=\"x\"><b><b><b class=\"x\"><b>X </b></b></b></b></b></b></b></b></p>\n"
                 + "<p>X</p>\n" + "</body>\n" + "</html>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(want, doc.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesUnclosedAnchors() {
            String h = "<a href='http://example.com/'>Link<p>Error link</a>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            String want = "<a href=\"http://example.com/\">Link</a>\n<p><a href=\"http://example.com/\">Error link</a></p>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(want, doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ReconstructFormattingElements() {
            // tests attributes and multi b
            String h = "<p><b class=one>One <i>Two <b>Three</p><p>Hello</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p><b class=\"one\">One <i>Two <b>Three</b></i></b></p>\n<p><b class=\"one\"><i><b>Hello</b></i></b></p>"
                , doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void ReconstructFormattingElementsInTable() {
            // tests that tables get formatting markers -- the <b> applies outside the table and does not leak in,
            // and the <i> inside the table and does not leak out.
            String h = "<p><b>One</p> <table><tr><td><p><i>Three<p>Four</i></td></tr></table> <p>Five</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            String want = "<p><b>One</b></p><b> <table><tbody><tr><td><p><i>Three</i></p><p><i>Four</i></p></td></tr></tbody></table> <p>Five</p></b>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(want, TextUtil.StripNewlines(doc.Body().Html()), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CommentBeforeHtml() {
            String h = "<!-- comment --><!-- comment 2 --><p>One</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!-- comment --><!-- comment 2 --><html><head></head><body><p>One</p></body></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void EmptyTdTag() {
            String h = "<table><tr><td>One</td><td id='2' /></tr></table>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<td>One</td>\n<td id=\"2\"></td>", doc.Select("tr"
                ).First().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void HandlesSolidusInA() {
            // test for bug #66
            String h = "<a class=lp href=/lib/14160711/>link text</a>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Element a = doc.Select("a").First();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("link text", a.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("/lib/14160711/", a.Attr("href"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesSpanInTbody() {
            // test for bug 64
            String h = "<table><tbody><span class='1'><tr><td>One</td></tr><tr><td>Two</td></tr></span></tbody></table>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            NUnit.Framework.Assert.AreEqual(doc.Select("span").First().Children().Count, 0);
            // the span gets closed
            NUnit.Framework.Assert.AreEqual(doc.Select("table").Count, 1);
        }

        // only one table
        [NUnit.Framework.Test]
        public virtual void HandlesUnclosedTitleAtEof() {
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Data", Org.Jsoup.Jsoup.Parse("<title>Data").Title
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Data<", Org.Jsoup.Jsoup.Parse("<title>Data<").Title
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Data</", Org.Jsoup.Jsoup.Parse("<title>Data</")
                .Title(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Data</t", Org.Jsoup.Jsoup.Parse("<title>Data</t"
                ).Title(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Data</ti", Org.Jsoup.Jsoup.Parse("<title>Data</ti"
                ).Title(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Data", Org.Jsoup.Jsoup.Parse("<title>Data</title>"
                ).Title(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Data", Org.Jsoup.Jsoup.Parse("<title>Data</title >"
                ).Title(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void HandlesUnclosedTitle() {
            Document one = Org.Jsoup.Jsoup.Parse("<title>One <b>Two <b>Three</TITLE><p>Test</p>");
            // has title, so <b> is plain text
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One <b>Two <b>Three", one.Title(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Test", one.Select("p").First().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Document two = Org.Jsoup.Jsoup.Parse("<title>One<b>Two <p>Test</p>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One<b>Two <p>Test</p>", two.Title(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", two.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesUnclosedScriptAtEof() {
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Data", Org.Jsoup.Jsoup.Parse("<script>Data").Select
                ("script").First().Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Data<", Org.Jsoup.Jsoup.Parse("<script>Data<").
                Select("script").First().Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Data</sc", Org.Jsoup.Jsoup.Parse("<script>Data</sc"
                ).Select("script").First().Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Data</-sc", Org.Jsoup.Jsoup.Parse("<script>Data</-sc"
                ).Select("script").First().Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Data</sc-", Org.Jsoup.Jsoup.Parse("<script>Data</sc-"
                ).Select("script").First().Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Data</sc--", Org.Jsoup.Jsoup.Parse("<script>Data</sc--"
                ).Select("script").First().Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Data", Org.Jsoup.Jsoup.Parse("<script>Data</script>"
                ).Select("script").First().Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Data</script", Org.Jsoup.Jsoup.Parse("<script>Data</script"
                ).Select("script").First().Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Data", Org.Jsoup.Jsoup.Parse("<script>Data</script "
                ).Select("script").First().Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Data", Org.Jsoup.Jsoup.Parse("<script>Data</script n"
                ).Select("script").First().Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Data", Org.Jsoup.Jsoup.Parse("<script>Data</script n="
                ).Select("script").First().Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Data", Org.Jsoup.Jsoup.Parse("<script>Data</script n=\""
                ).Select("script").First().Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Data", Org.Jsoup.Jsoup.Parse("<script>Data</script n=\"p"
                ).Select("script").First().Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesUnclosedRawtextAtEof() {
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Data", Org.Jsoup.Jsoup.Parse("<style>Data").Select
                ("style").First().Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Data</st", Org.Jsoup.Jsoup.Parse("<style>Data</st"
                ).Select("style").First().Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Data", Org.Jsoup.Jsoup.Parse("<style>Data</style>"
                ).Select("style").First().Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Data</style", Org.Jsoup.Jsoup.Parse("<style>Data</style"
                ).Select("style").First().Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Data</-style", Org.Jsoup.Jsoup.Parse("<style>Data</-style"
                ).Select("style").First().Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Data</style-", Org.Jsoup.Jsoup.Parse("<style>Data</style-"
                ).Select("style").First().Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Data</style--", Org.Jsoup.Jsoup.Parse("<style>Data</style--"
                ).Select("style").First().Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NoImplicitFormForTextAreas() {
            // old jsoup parser would create implicit forms for form children like <textarea>, but no more
            Document doc = Org.Jsoup.Jsoup.Parse("<textarea>One</textarea>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<textarea>One</textarea>", doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesEscapedScript() {
            Document doc = Org.Jsoup.Jsoup.Parse("<script><!-- one <script>Blah</script> --></script>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!-- one <script>Blah</script> -->", doc.Select
                ("script").First().Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void Handles0CharacterAsText() {
            Document doc = Org.Jsoup.Jsoup.Parse("0<p>0</p>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("0\n<p>0</p>", doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesNullInData() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p id=\u0000>Blah \u0000</p>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p id=\"\uFFFD\">Blah</p>", doc.Body().Html(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        // replaced in attr, discarded in data
        [NUnit.Framework.Test]
        public virtual void HandlesNullInComments() {
            Document doc = Org.Jsoup.Jsoup.Parse("<body><!-- \u0000 \u0000 -->");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!-- \uFFFD \uFFFD -->", doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesNewlinesAndWhitespaceInTag() {
            Document doc = Org.Jsoup.Jsoup.Parse("<a \n href=\"one\" \r\n id=\"two\" \f >");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<a href=\"one\" id=\"two\"></a>", doc.Body().Html
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesWhitespaceInoDocType() {
            String html = "<!DOCTYPE html\r\n" + "      PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\"\r\n" + "      \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">"
                , doc.ChildNode(0).OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, 
                _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TracksErrorsWhenRequested() {
            String html = "<p>One</p href='no'>\n<!DOCTYPE html>\n&arrgh;<font />&#33 &amp &#x110000;<br /></div><foo";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser().SetTrackErrors(500);
            Document doc = Org.Jsoup.Jsoup.Parse(html, "http://example.com", parser);
            IList<ParseError> errors = parser.GetErrors();
            NUnit.Framework.Assert.AreEqual(10, errors.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<1:21>: Attributes incorrectly present on end tag [/p]"
                , errors[0].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<2:16>: Unexpected Doctype token [<!doctype html>] when in state [InBody]"
                , errors[1].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<3:2>: Invalid character reference: invalid named reference [arrgh]"
                , errors[2].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<3:16>: Tag [font] cannot be self-closing; not a void tag"
                , errors[3].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<3:20>: Invalid character reference: missing semicolon on [&#33]"
                , errors[4].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<3:25>: Invalid character reference: missing semicolon on [&amp]"
                , errors[5].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<3:36>: Invalid character reference: character [1114112] outside of valid range"
                , errors[6].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<3:48>: Unexpected EndTag token [</div>] when in state [InBody]"
                , errors[7].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<3:52>: Unexpectedly reached end of file (EOF) in input state [TagName]"
                , errors[8].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<3:52>: Unexpected EOF token [] when in state [InBody]"
                , errors[9].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TracksLimitedErrorsWhenRequested() {
            String html = "<p>One</p href='no'>\n<!DOCTYPE html>\n&arrgh;<font /><br /><foo";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser().SetTrackErrors(3);
            Document doc = parser.ParseInput(html, "http://example.com");
            IList<ParseError> errors = parser.GetErrors();
            NUnit.Framework.Assert.AreEqual(3, errors.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<1:21>: Attributes incorrectly present on end tag [/p]"
                , errors[0].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<2:16>: Unexpected Doctype token [<!doctype html>] when in state [InBody]"
                , errors[1].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<3:2>: Invalid character reference: invalid named reference [arrgh]"
                , errors[2].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void NoErrorsByDefault() {
            String html = "<p>One</p href='no'>&arrgh;<font /><br /><foo";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            Document doc = Org.Jsoup.Jsoup.Parse(html, "http://example.com", parser);
            IList<ParseError> errors = parser.GetErrors();
            NUnit.Framework.Assert.AreEqual(0, errors.Count);
        }

        [NUnit.Framework.Test]
        public virtual void OptionalPClosersAreNotErrors() {
            String html = "<body><div><p>One<p>Two</div></body>";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser().SetTrackErrors(128);
            Document doc = Org.Jsoup.Jsoup.Parse(html, "", parser);
            ParseErrorList errors = parser.GetErrors();
            NUnit.Framework.Assert.AreEqual(0, errors.Count);
        }

        [NUnit.Framework.Test]
        public virtual void HandlesCommentsInTable() {
            String html = "<table><tr><td>text</td><!-- Comment --></tr></table>";
            Document node = Org.Jsoup.Jsoup.ParseBodyFragment(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head></head><body><table><tbody><tr><td>text</td><!-- Comment --></tr></tbody></table></body></html>"
                , TextUtil.StripNewlines(node.OuterHtml()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesQuotesInCommentsInScripts() {
            String html = "<script>\n" + "  <!--\n" + "    document.write('</scr' + 'ipt>');\n" + "  // -->\n" + "</script>";
            Document node = Org.Jsoup.Jsoup.ParseBodyFragment(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<script>\n" + "  <!--\n" + "    document.write('</scr' + 'ipt>');\n"
                 + "  // -->\n" + "</script>", node.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandleNullContextInParseFragment() {
            String html = "<ol><li>One</li></ol><p>Two</p>";
            IList<Node> nodes = Org.Jsoup.Parser.Parser.ParseFragment(html, null, "http://example.com/");
            NUnit.Framework.Assert.AreEqual(1, nodes.Count);
            // returns <html> node (not document) -- no context means doc gets created
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("html", nodes[0].NodeName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html> <head></head> <body> <ol> <li>One</li> </ol> <p>Two</p> </body> </html>"
                , StringUtil.NormaliseWhitespace(nodes[0].OuterHtml()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void DoesNotFindExtendedPrefixMatchingEntity() {
            // only base entities, not extended entities, should allow prefix match (i.e., those in the spec named list that don't include a trailing ; - https://html.spec.whatwg.org/multipage/named-characters.html)
            String html = "One &clubsuite; &clubsuit;";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(StringUtil.NormaliseWhitespace("One &amp;clubsuite; ♣"
                ), doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void RelaxedBaseEntityMatchAndStrictExtendedMatch() {
            // extended entities need a ; at the end to match, base does not
            String html = "&amp &quot &reg &icy &hopf &icy; &hopf;";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            doc.GetOutputSettings().EscapeMode(Entities.EscapeMode.extended).Charset("ascii");
            // modifies output only to clarify test
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("&amp; \" &reg; &amp;icy &amp;hopf &icy; &hopf;"
                , doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void FindsBasePrefixEntity() {
            // https://github.com/jhy/jsoup/issues/2207
            String html = "a&nbspc&shyc I'm &notit; I tell you. I'm &notin; I tell you.";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            doc.GetOutputSettings().EscapeMode(Entities.EscapeMode.extended).Charset("ascii");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("a&nbsp;c&shy;c I'm &not;it; I tell you. I'm &notin; I tell you."
                , doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("a cc I'm ¬it; I tell you. I'm ∉ I tell you.", doc
                .Body().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            // and in an attribute:
            html = "<a title=\"&nbspc&shyc I'm &notit; I tell you. I'm &notin; I tell you.\">One</a>";
            doc = Org.Jsoup.Jsoup.Parse(html);
            doc.GetOutputSettings().EscapeMode(Entities.EscapeMode.extended).Charset("ascii");
            Element el = doc.ExpectFirst("a");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<a title=\"&amp;nbspc&amp;shyc I'm &amp;notit; I tell you. I'm &notin; I tell you.\">One</a>"
                , el.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("&nbspc&shyc I'm &notit; I tell you. I'm ∉ I tell you."
                , el.Attr("title"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void HandlesXmlDeclarationAsBogusComment() {
            String html = "<?xml encoding='UTF-8' ?><body>One</body>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!--?xml encoding='UTF-8' ?--> <html> <head></head> <body>One</body> </html>"
                , StringUtil.NormaliseWhitespace(doc.OuterHtml()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesTagsInTextarea() {
            String html = "<textarea><p>Jsoup</p></textarea>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<textarea>&lt;p&gt;Jsoup&lt;/p&gt;</textarea>", 
                doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        // form tests
        [NUnit.Framework.Test]
        public virtual void CreatesFormElements() {
            String html = "<body><form><input id=1><input id=2></form></body>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element el = doc.Select("form").First();
            NUnit.Framework.Assert.IsTrue(el is FormElement, "Is form element");
            FormElement form = (FormElement)el;
            Elements controls = form.Elements();
            NUnit.Framework.Assert.AreEqual(2, controls.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1", controls[0].Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2", controls[1].Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void AssociatedFormControlsWithDisjointForms() {
            // form gets closed, isn't parent of controls
            String html = "<table><tr><form><input type=hidden id=1><td><input type=text id=2></td><tr></table>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element el = doc.Select("form").First();
            NUnit.Framework.Assert.IsTrue(el is FormElement, "Is form element");
            FormElement form = (FormElement)el;
            Elements controls = form.Elements();
            NUnit.Framework.Assert.AreEqual(2, controls.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1", controls[0].Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2", controls[1].Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<table><tbody><tr><form></form><input type=\"hidden\" id=\"1\"><td><input type=\"text\" id=\"2\"></td></tr><tr></tr></tbody></table>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesInputInTable() {
            String h = "<body>\n" + "<input type=\"hidden\" name=\"a\" value=\"\">\n" + "<table>\n" + "<input type=\"hidden\" name=\"b\" value=\"\" />\n"
                 + "</table>\n" + "</body>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            NUnit.Framework.Assert.AreEqual(1, doc.Select("table input").Count);
            NUnit.Framework.Assert.AreEqual(2, doc.Select("input").Count);
        }

        [NUnit.Framework.Test]
        public virtual void ConvertsImageToImg() {
            // image to img, unless in a svg. old html cruft.
            String h = "<body><image><svg><image /></svg></body>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<img>\n<svg>\n <image />\n</svg>", doc.Body().Html
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesInvalidDoctypes() {
            // would previously throw invalid name exception on empty doctype
            Document doc = Org.Jsoup.Jsoup.Parse("<!DOCTYPE>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!doctype> <html> <head></head> <body></body> </html>"
                , StringUtil.NormaliseWhitespace(doc.OuterHtml()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            doc = Org.Jsoup.Jsoup.Parse("<!DOCTYPE><html><p>Foo</p></html>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!doctype> <html> <head></head> <body> <p>Foo</p> </body> </html>"
                , StringUtil.NormaliseWhitespace(doc.OuterHtml()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            doc = Org.Jsoup.Jsoup.Parse("<!DOCTYPE \u0000>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!doctype �> <html> <head></head> <body></body> </html>"
                , StringUtil.NormaliseWhitespace(doc.OuterHtml()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesManyChildren() {
            // Arrange
            StringBuilder longBody = new StringBuilder(500000);
            for (int i = 0; i < 25000; i++) {
                longBody.Append(i).Append("<br>");
            }
            // Act
            long start = iText.Sharpen.Runtime.JavaSystem.CurrentTimeMillis();
            Document doc = Org.Jsoup.Parser.Parser.ParseBodyFragment(longBody.ToString(), "");
            // Assert
            NUnit.Framework.Assert.AreEqual(50000, doc.Body().ChildNodeSize());
            NUnit.Framework.Assert.IsTrue(iText.Sharpen.Runtime.JavaSystem.CurrentTimeMillis() - start < 1000);
        }

        [NUnit.Framework.Test]
        public virtual void TestInvalidTableContents() {
            FileInfo @in = Org.Jsoup.Integration.ParseTest.GetFile("/htmltests/table-invalid-elements.html");
            Document doc = Org.Jsoup.Jsoup.Parse(@in, (String)"UTF-8");
            doc.GetOutputSettings().PrettyPrint(true);
            String rendered = doc.ToString();
            int endOfEmail = rendered.IndexOf("Comment", StringComparison.Ordinal);
            int guarantee = rendered.IndexOf("Why am I here?", StringComparison.Ordinal);
            NUnit.Framework.Assert.IsTrue(endOfEmail > -1, "Comment not found");
            NUnit.Framework.Assert.IsTrue(guarantee > -1, "Search text not found");
            NUnit.Framework.Assert.IsTrue(guarantee > endOfEmail, "Search text did not come after comment");
        }

        [NUnit.Framework.Test]
        public virtual void TestNormalisesIsIndex() {
            Document doc = Org.Jsoup.Jsoup.Parse("<body><isindex action='/submit'></body>");
            // There used to be rules so this became: <form action="/submit"> <hr><label>This is a searchable index. Enter search keywords: <input name="isindex"></label> <hr> </form>
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<isindex action=\"/submit\"></isindex>", StringUtil
                .NormaliseWhitespace(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestReinsertionModeForThCelss() {
            String body = "<body> <table> <tr> <th> <table><tr><td></td></tr></table> <div> <table><tr><td></td></tr></table> </div> <div></div> <div></div> <div></div> </th> </tr> </table> </body>";
            Document doc = Org.Jsoup.Jsoup.Parse(body);
            NUnit.Framework.Assert.AreEqual(1, doc.Body().Children().Count);
        }

        [NUnit.Framework.Test]
        public virtual void TestUsingSingleQuotesInQueries() {
            String body = "<body> <div class='main'>hello</div></body>";
            Document doc = Org.Jsoup.Jsoup.Parse(body);
            Elements main = doc.Select("div[class='main']");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("hello", main.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestSupportsNonAsciiTags() {
            String body = "<a進捗推移グラフ>Yes</a進捗推移グラフ><bрусский-тэг>Correct</<bрусский-тэг>";
            Document doc = Org.Jsoup.Jsoup.Parse(body);
            Elements els = doc.Select("a進捗推移グラフ");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Yes", els.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            els = doc.Select("bрусский-тэг");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Correct", els.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestSupportsPartiallyNonAsciiTags() {
            String body = "<div>Check</divá>";
            Document doc = Org.Jsoup.Jsoup.Parse(body);
            Elements els = doc.Select("div");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Check", els.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestFragment() {
            // make sure when parsing a body fragment, a script tag at start goes into the body
            String html = "<script type=\"text/javascript\">console.log('foo');</script>\n" + "<div id=\"somecontent\">some content</div>\n"
                 + "<script type=\"text/javascript\">console.log('bar');</script>";
            Document body = Org.Jsoup.Jsoup.ParseBodyFragment(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<script type=\"text/javascript\">console.log('foo');</script>\n"
                 + "<div id=\"somecontent\">some content</div>\n" + "<script type=\"text/javascript\">console.log('bar');</script>"
                , body.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestHtmlLowerCase() {
            String html = "<!doctype HTML><DIV ID=1>One</DIV>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!doctype html> <html> <head></head> <body> <div id=\"1\">One</div> </body> </html>"
                , StringUtil.NormaliseWhitespace(doc.OuterHtml()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element div = doc.SelectFirst("#1");
            div.After("<TaG>One</TaG>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<tag>One</tag>", TextUtil.StripNewlines(div.NextElementSibling
                ().OuterHtml()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestHtmlLowerCaseAttributesOfVoidTags() {
            String html = "<!doctype HTML><IMG ALT=One></DIV>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!doctype html> <html> <head></head> <body> <img alt=\"One\"> </body> </html>"
                , StringUtil.NormaliseWhitespace(doc.OuterHtml()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestHtmlLowerCaseAttributesForm() {
            String html = "<form NAME=one>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<form name=\"one\"></form>", StringUtil.NormaliseWhitespace
                (doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void CanPreserveTagCase() {
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.Settings(new ParseSettings(true, false));
            Document doc = parser.ParseInput("<div id=1><SPAN ID=2>", "");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html> <head></head> <body> <div id=\"1\"> <SPAN id=\"2\"></SPAN> </div> </body> </html>"
                , StringUtil.NormaliseWhitespace(doc.OuterHtml()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element div = doc.SelectFirst("#1");
            div.After("<TaG ID=one>One</TaG>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<TaG id=\"one\">One</TaG>", TextUtil.StripNewlines
                (div.NextElementSibling().OuterHtml()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CanPreserveAttributeCase() {
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.Settings(new ParseSettings(false, true));
            Document doc = parser.ParseInput("<div id=1><SPAN ID=2>", "");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html> <head></head> <body> <div id=\"1\"> <span ID=\"2\"></span> </div> </body> </html>"
                , StringUtil.NormaliseWhitespace(doc.OuterHtml()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element div = doc.SelectFirst("#1");
            div.After("<TaG ID=one>One</TaG>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<tag ID=\"one\">One</tag>", TextUtil.StripNewlines
                (div.NextElementSibling().OuterHtml()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CanPreserveBothCase() {
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.Settings(new ParseSettings(true, true));
            Document doc = parser.ParseInput("<div id=1><SPAN ID=2>", "");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html> <head></head> <body> <div id=\"1\"> <SPAN ID=\"2\"></SPAN> </div> </body> </html>"
                , StringUtil.NormaliseWhitespace(doc.OuterHtml()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element div = doc.SelectFirst("#1");
            div.After("<TaG ID=one>One</TaG>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<TaG ID=\"one\">One</TaG>", TextUtil.StripNewlines
                (div.NextElementSibling().OuterHtml()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesControlCodeInAttributeName() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p><a \u0006=foo>One</a><a/\u0006=bar><a foo\u0006=bar>Two</a></p>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p><a>One</a><a></a><a foo=\"bar\">Two</a></p>"
                , doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void CaseSensitiveParseTree() {
            String html = "<r><X>A</X><y>B</y></r>";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.Settings(ParseSettings.preserveCase);
            Document doc = parser.ParseInput(html, "");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<r>\n <X>A</X><y>B</y>\n</r>", doc.Body().Html(
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CaseInsensitiveParseTree() {
            String html = "<r><X>A</X><y>B</y></r>";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            Document doc = parser.ParseInput(html, "");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<r>\n <x>A</x><y>B</y>\n</r>", doc.Body().Html(
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void PreservedCaseLinksCantNest() {
            String html = "<A>ONE <A>Two</A></A>";
            Document doc = Org.Jsoup.Parser.Parser.HtmlParser().Settings(ParseSettings.preserveCase).ParseInput(html, 
                "");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<A>ONE </A><A>Two</A>", doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NormalizesDiscordantTags() {
            Document document = Org.Jsoup.Jsoup.Parse("<div>test</DIV><p></p>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div>test</div>\n<p></p>", document.Body().Html
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SelfClosingVoidIsNotAnError() {
            String html = "<p>test<br/>test<br/></p>";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser().SetTrackErrors(5);
            parser.ParseInput(html, "");
            NUnit.Framework.Assert.AreEqual(0, parser.GetErrors().Count);
            NUnit.Framework.Assert.IsTrue(Org.Jsoup.Jsoup.IsValid(html, Safelist.Basic()));
            String clean = Org.Jsoup.Jsoup.Clean(html, Safelist.Basic());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>test\n <br>\n test\n <br></p>", clean, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SelfClosingOnNonvoidIsError() {
            String html = "<p>test</p>\n\n<div /><div>Two</div>";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser().SetTrackErrors(5);
            parser.ParseInput(html, "");
            AssertErrorsContain("<3:8>: Tag [div] cannot be self-closing; not a void tag", parser.GetErrors());
            NUnit.Framework.Assert.IsFalse(Org.Jsoup.Jsoup.IsValid(html, Safelist.Relaxed()));
            String clean = Org.Jsoup.Jsoup.Clean(html, Safelist.Relaxed());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>test</p> <div> <div>Two</div> </div>", StringUtil
                .NormaliseWhitespace(clean), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        // did not close
        [NUnit.Framework.Test]
        public virtual void TestTemplateInsideTable() {
            FileInfo @in = Org.Jsoup.Integration.ParseTest.GetFile("/htmltests/table-polymer-template.html");
            Document doc = Org.Jsoup.Jsoup.Parse(@in, (String)"UTF-8");
            doc.GetOutputSettings().PrettyPrint(true);
            Elements templates = doc.Body().GetElementsByTag("template");
            foreach (Element template in templates) {
                NUnit.Framework.Assert.IsTrue(template.ChildNodes().Count > 1);
            }
        }

        [NUnit.Framework.Test]
        public virtual void TestHandlesDeepSpans() {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < 200; i++) {
                sb.Append("<span>");
            }
            sb.Append("<p>One</p>");
            Document doc = Org.Jsoup.Jsoup.Parse(sb.ToString());
            NUnit.Framework.Assert.AreEqual(200, doc.Select("span").Count);
            NUnit.Framework.Assert.AreEqual(1, doc.Select("p").Count);
        }

        [NUnit.Framework.Test]
        public virtual void CommentAtEnd() {
            Document doc = Org.Jsoup.Jsoup.Parse("<!");
            NUnit.Framework.Assert.IsTrue(doc.ChildNode(0) is Comment);
        }

        [NUnit.Framework.Test]
        public virtual void PreSkipsFirstNewline() {
            Document doc = Org.Jsoup.Jsoup.Parse("<pre>\n\nOne\nTwo\n</pre>");
            Element pre = doc.SelectFirst("pre");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One\nTwo", pre.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("\nOne\nTwo\n", pre.WholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesXmlDeclAndCommentsBeforeDoctype() {
            FileInfo @in = Org.Jsoup.Integration.ParseTest.GetFile("/htmltests/comments.html");
            Document doc = Org.Jsoup.Jsoup.Parse(@in, (String)"UTF-8");
            // split out to confirm comment nodes indent correct
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!--?xml version=\"1.0\" encoding=\"utf-8\"?-->\n"
                 + "<!-- so -->\n" + "<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\n"
                 + "<!-- what -->\n" + "<html xml:lang=\"en\" lang=\"en\" xmlns=\"http://www.w3.org/1999/xhtml\">\n" +
                 " <!-- now -->\n" + " <head>\n" + "  <!-- then -->\n" + "  <meta http-equiv=\"Content-type\" content=\"text/html; charset=utf-8\">\n"
                 + "  <title>A Certain Kind of Test</title>\n" + " </head>\n" + " <body>\n" + "  <h1>Hello</h1>\n" + "  (There is a UTF8 hidden BOM at the top of this file.)\n"
                 + " </body>\n" + "</html>", doc.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("A Certain Kind of Test", doc.Head().Select("title"
                ).Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void CharacterReaderBuffer() {
            FileInfo @in = Org.Jsoup.Integration.ParseTest.GetFile("/htmltests/character-reader-buffer.html.gz");
            Document doc = Org.Jsoup.Jsoup.Parse(@in, (String)"UTF-8");
            String expectedHref = "http://www.domain.com/path?param_one=value&param_two=value";
            Elements links = doc.Select("a");
            NUnit.Framework.Assert.AreEqual(2, links.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expectedHref, links[0].Attr("href"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // passes
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expectedHref, links[1].Attr("href"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        // fails, "but was:<...ath?param_one=value&[]_two-value>"
        [NUnit.Framework.Test]
        public virtual void SelfClosingTextAreaDoesntLeaveDroppings() {
            // https://github.com/jhy/jsoup/issues/1220
            // must be configured to allow self closing
            String html = "<div><div><textarea/></div></div>";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.TagSet().ValueOf("textarea", Org.Jsoup.Parser.Parser.NamespaceHtml).Set(Org.Jsoup.Parser.Tag.SelfClose
                );
            Document doc = Org.Jsoup.Jsoup.Parse(html, parser);
            NUnit.Framework.Assert.IsFalse(doc.Body().Html().Contains("&lt;"));
            NUnit.Framework.Assert.IsFalse(doc.Body().Html().Contains("&gt;"));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div><div><textarea></textarea></div></div>", TextUtil
                .StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestNoSpuriousSpace() {
            Document doc = Org.Jsoup.Jsoup.Parse("Just<a>One</a><a>Two</a>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Just<a>One</a><a>Two</a>", doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("JustOneTwo", doc.Body().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void PTagsGetIndented() {
            String html = "<div><p><a href=one>One</a><p><a href=two>Two</a></p></div>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div>\n" + " <p><a href=\"one\">One</a></p>\n" 
                + " <p><a href=\"two\">Two</a></p>\n" + "</div>", doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void IndentRegardlessOfCase() {
            String html = "<p>1</p><P>2</P>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<body>\n" + " <p>1</p>\n" + " <p>2</p>\n" + "</body>"
                , doc.Body().OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Document caseDoc = Org.Jsoup.Jsoup.Parse(html, "", Org.Jsoup.Parser.Parser.HtmlParser().Settings(ParseSettings
                .preserveCase));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<body>\n" + " <p>1</p>\n" + " <P>2</P>\n" + "</body>"
                , caseDoc.Body().OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestH20() {
            // https://github.com/jhy/jsoup/issues/731
            String html = "H<sub>2</sub>O";
            String clean = Org.Jsoup.Jsoup.Clean(html, Safelist.Basic());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("H<sub>2</sub>O", clean, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("H2O", doc.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestUNewlines() {
            // https://github.com/jhy/jsoup/issues/851
            String html = "t<u>es</u>t <b>on</b> <i>f</i><u>ir</u>e";
            String clean = Org.Jsoup.Jsoup.Clean(html, Safelist.Basic());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("t<u>es</u>t <b>on</b> <i>f</i><u>ir</u>e", clean
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("test on fire", doc.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestFarsi() {
            // https://github.com/jhy/jsoup/issues/1227
            String text = "نیمه\u200Cشب";
            Document doc = Org.Jsoup.Jsoup.Parse("<p>" + text);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(text, doc.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestStartOptGroup() {
            // https://github.com/jhy/jsoup/issues/1313
            String html = "<select>\n" + "  <optgroup label=\"a\">\n" + "  <option>one\n" + "  <option>two\n" + "  <option>three\n"
                 + "  <optgroup label=\"b\">\n" + "  <option>four\n" + "  <option>fix\n" + "  <option>six\n" + "</select>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element select = doc.SelectFirst("select");
            NUnit.Framework.Assert.AreEqual(2, select.ChildrenSize());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<optgroup label=\"a\"> <option>one </option><option>two </option><option>three </option></optgroup><optgroup label=\"b\"> <option>four </option><option>fix </option><option>six </option></optgroup>"
                , select.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void ReaderClosedAfterParse() {
            Document doc = Org.Jsoup.Jsoup.Parse("Hello");
            TreeBuilder treeBuilder = doc.Parser().GetTreeBuilder();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(treeBuilder.reader, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(treeBuilder.tokeniser, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ScriptInDataNode() {
            Document doc = Org.Jsoup.Jsoup.Parse("<script>Hello</script><style>There</style>");
            NUnit.Framework.Assert.IsTrue(doc.SelectFirst("script").ChildNode(0) is DataNode);
            NUnit.Framework.Assert.IsTrue(doc.SelectFirst("style").ChildNode(0) is DataNode);
            doc = Org.Jsoup.Jsoup.Parse("<SCRIPT>Hello</SCRIPT><STYLE>There</STYLE>", "", Org.Jsoup.Parser.Parser.HtmlParser
                ().Settings(ParseSettings.preserveCase));
            NUnit.Framework.Assert.IsTrue(doc.SelectFirst("script").ChildNode(0) is DataNode);
            NUnit.Framework.Assert.IsTrue(doc.SelectFirst("style").ChildNode(0) is DataNode);
        }

        [NUnit.Framework.Test]
        public virtual void TextareaValue() {
            String html = "<TEXTAREA>YES YES</TEXTAREA>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("YES YES", doc.SelectFirst("textarea").Val(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            doc = Org.Jsoup.Jsoup.Parse(html, "", Org.Jsoup.Parser.Parser.HtmlParser().Settings(ParseSettings.preserveCase
                ));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("YES YES", doc.SelectFirst("textarea").Val(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void PreserveWhitespaceInHead() {
            String html = "\n<!doctype html>\n<html>\n<head>\n<title>Hello</title>\n</head>\n<body>\n<p>One</p>\n</body>\n</html>\n";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            doc.GetOutputSettings().PrettyPrint(false);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!doctype html>\n<html>\n<head>\n<title>Hello</title>\n</head>\n<body>\n<p>One</p>\n</body>\n</html>\n"
                , doc.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void HandleContentAfterBody() {
            String html = "<body>One</body>  <p>Hello!</p></html> <p>There</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            doc.GetOutputSettings().PrettyPrint(false);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head></head><body>One<p>Hello!</p><p>There</p></body>  </html> "
                , doc.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void PlacesCommentsAroundDocumentElement() {
            String html = "<!--before html--><html><head></head><body>One</body><!--after body--></html><!--after html-->";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            doc.GetOutputSettings().PrettyPrint(false);
            Comment beforeHtml = iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf<Comment>(doc.ChildNode(
                0), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message));
            Element htmlEl = doc.ExpectFirst("html");
            Comment afterBody = iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf<Comment>(htmlEl.ChildNode
                (2), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message));
            Comment afterHtml = iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf<Comment>(doc.ChildNode(2
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(doc, ((Element)beforeHtml.Parent()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(htmlEl, ((Element)afterBody.Parent()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(doc, ((Element)afterHtml.Parent()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(html, doc.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void PreservesTabs() {
            // testcase to demonstrate tab retention - https://github.com/jhy/jsoup/issues/1240
            String html = "<pre>One\tTwo</pre><span>\tThree\tFour</span>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element pre = doc.SelectFirst("pre");
            Element span = doc.SelectFirst("span");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One\tTwo", pre.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Three Four", span.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // normalized, including overall trim
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("\tThree\tFour", span.WholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // text normalizes, wholeText retains original spaces incl tabs
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One\tTwo Three Four", doc.Body().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<pre>One\tTwo</pre>\n<span> Three Four</span>", 
                doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            // html output provides normalized space, incl tab in pre but not in span
            doc.GetOutputSettings().PrettyPrint(false);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(html, doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        // disabling pretty-printing - round-trips the tab throughout, as no normalization occurs
        [NUnit.Framework.Test]
        public virtual void WholeTextTreatsBRasNewline() {
            String html = "<div>\nOne<br>Two <p>Three<br>Four</div>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element div = doc.SelectFirst("div");
            NUnit.Framework.Assert.IsNotNull(div);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("\nOne\nTwo Three\nFour", div.WholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("\nOne\nTwo ", div.WholeOwnText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CanDetectAutomaticallyAddedElements() {
            String bare = "<script>One</script>";
            String full = "<html><head><title>Check</title></head><body><p>One</p></body></html>";
            NUnit.Framework.Assert.IsTrue(DidAddElements(bare));
            NUnit.Framework.Assert.IsFalse(DidAddElements(full));
        }

        private bool DidAddElements(String input) {
            // two passes, one as XML and one as HTML. XML does not vivify missing/optional tags
            Document html = Org.Jsoup.Jsoup.Parse(input);
            Document xml = Org.Jsoup.Jsoup.Parse(input, "", Org.Jsoup.Parser.Parser.XmlParser());
            int htmlElementCount = html.GetAllElements().Count;
            int xmlElementCount = xml.GetAllElements().Count;
            return htmlElementCount > xmlElementCount;
        }

        [NUnit.Framework.Test]
        public virtual void CanSetHtmlOnCreatedTableElements() {
            // https://github.com/jhy/jsoup/issues/1603
            Element element = new Element("tr");
            element.Html("<tr><td>One</td></tr>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<tr>\n <tr>\n  <td>One</td>\n </tr>\n</tr>", element
                .OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void ParseFragmentOnCreatedDocument() {
            // https://github.com/jhy/jsoup/issues/1601
            String bareFragment = "<h2>text</h2>";
            IList<Node> nodes = new Document("").Parser().ParseFragmentInput(bareFragment, (Element)new Element("p"), 
                "");
            NUnit.Framework.Assert.AreEqual(1, nodes.Count);
            Node node = nodes[0];
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("h2", node.NodeName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>\n <h2>text</h2>\n</p>", node.Parent().OuterHtml
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NestedPFragments() {
            // https://github.com/jhy/jsoup/issues/1602
            String bareFragment = "<p></p><a></a>";
            IList<Node> nodes = new Document("").Parser().ParseFragmentInput(bareFragment, (Element)new Element("p"), 
                "");
            NUnit.Framework.Assert.AreEqual(2, nodes.Count);
            Node node = nodes[0];
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p><p></p><a></a></p>", TextUtil.StripNewlines(
                node.Parent().OuterHtml()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        // mis-nested because fragment forced into the element, OK
        [NUnit.Framework.Test]
        public virtual void NestedAnchorAdoption() {
            // https://github.com/jhy/jsoup/issues/1608
            String html = "<a>\n<b>\n<div>\n<a>test</a>\n</div>\n</b>\n</a>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            NUnit.Framework.Assert.IsNotNull(doc);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<a> <b> </b></a><b><div><a> </a><a>test</a></div> </b>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Adoption() {
            // https://github.com/jhy/jsoup/issues/2267
            FileInfo input = Org.Jsoup.Integration.ParseTest.GetFile("/htmltests/adopt-1.html");
            Document doc = Org.Jsoup.Jsoup.Parse(input);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("TEXT-AAA TEXT-BBB TEXT-CCC TEXT-DDD", doc.Text(
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TagsMustStartWithAscii() {
            // https://github.com/jhy/jsoup/issues/1006
            String[] valid = new String[] { "a一", "a会员挂单金额5", "table(╯°□°)╯" };
            String[] invalid = new String[] { "一", "会员挂单金额5", "(╯°□°)╯" };
            foreach (String tag in valid) {
                Document doc = Org.Jsoup.Jsoup.Parse("<" + tag + ">Text</" + tag + ">");
                Elements els = doc.GetElementsByTag(tag);
                NUnit.Framework.Assert.AreEqual(1, els.Count);
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(tag, els[0].TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Text", els[0].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
            }
            foreach (String tag in invalid) {
                Document doc = Org.Jsoup.Jsoup.Parse("<" + tag + ">Text</" + tag + ">");
                Elements els = doc.GetElementsByTag(tag);
                NUnit.Framework.Assert.AreEqual(0, els.Count);
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("&lt;" + tag + "&gt;Text<!--/" + tag + "-->", doc
                    .Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                    );
            }
        }

        [NUnit.Framework.Test]
        public virtual void HtmlOutputCorrectsInvalidAttributeNames() {
            String html = "<body style=\"color: red\" \" name\"><div =\"\"></div></body>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Document.OutputSettings.Syntax.html, doc.GetOutputSettings
                ().GetSyntax(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            String @out = doc.Body().OuterHtml();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<body style=\"color: red\" _ name_>\n <div _></div>\n</body>"
                , @out, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TemplateInHead() {
            // https://try.jsoup.org/~EGp3UZxQe503TJDHQEQEzm8IeUc
            String html = "<head><template id=1><meta name=tmpl></template><title>Test</title><style>One</style></head><body><p>Two</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            String want = "<html><head><template id=\"1\"><meta name=\"tmpl\"></template><title>Test</title><style>One</style></head><body><p>Two</p></body></html>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(want, TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements template = doc.Select("template#1");
            template.Select("meta").Attr("content", "Yes");
            template.Unwrap();
            want = "<html><head><meta name=\"tmpl\" content=\"Yes\"><title>Test</title><style>One</style></head><body><p>Two</p></body></html>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(want, TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NestedTemplateInBody() {
            String html = "<body><template id=1><table><tr><template id=2><td>One</td><td>Two</td></template></tr></template></body>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            String want = "<html><head></head><body><template id=\"1\"><table><tbody><tr><template id=\"2\"><td>One</td><td>Two</td></template></tr></tbody></table></template></body></html>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(want, TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // todo - will be nice to add some simpler template element handling like clone children etc?
            Element tmplTbl = doc.SelectFirst("template#1");
            Element tmplRow = doc.SelectFirst("template#2");
            NUnit.Framework.Assert.IsNotNull(tmplRow);
            NUnit.Framework.Assert.IsNotNull(tmplTbl);
            tmplRow.AppendChild(((Element)tmplRow.Clone()));
            doc.Select("template").Unwrap();
            want = "<html><head></head><body><table><tbody><tr><td>One</td><td>Two</td><td>One</td><td>Two</td></tr></tbody></table></body></html>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(want, TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CanSelectIntoTemplate() {
            String html = "<body><div><template><p>Hello</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            String want = "<html><head></head><body><div><template><p>Hello</p></template></div></body></html>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(want, TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element p = doc.SelectFirst("div p");
            Element p1 = doc.SelectFirst("template :containsOwn(Hello)");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("p", p.NormalName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(p, p1, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TableRowFragment() {
            Document doc = Org.Jsoup.Jsoup.Parse("<body><table></table></body");
            String html = "<tr><td><img></td></tr>";
            Element table = doc.SelectFirst("table");
            table.Html(html);
            // invokes the fragment parser with table as context
            String want = "<tbody><tr><td><img></td></tr></tbody>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(want, TextUtil.StripNewlines(table.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            want = "<table><tbody><tr><td><img></td></tr></tbody></table>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(want, TextUtil.StripNewlines(doc.Body().Html()), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TemplateTableRowFragment() {
            // https://github.com/jhy/jsoup/issues/1409 (per the fragment <tr> use case)
            Document doc = Org.Jsoup.Jsoup.Parse("<body><table><template></template></table></body");
            String html = "<tr><td><img></td></tr>";
            Element tmpl = doc.SelectFirst("template");
            tmpl.Html(html);
            // invokes the fragment parser with template as context
            String want = "<tr><td><img></td></tr>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(want, TextUtil.StripNewlines(tmpl.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            tmpl.Unwrap();
            want = "<html><head></head><body><table><tr><td><img></td></tr></table></body></html>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(want, TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TemplateNotInTableRowFragment() {
            // https://github.com/jhy/jsoup/issues/1409 (per the fragment <tr> use case)
            Document doc = Org.Jsoup.Jsoup.Parse("<body><template></template></body");
            String html = "<tr><td><img></td></tr>";
            Element tmpl = doc.SelectFirst("template");
            tmpl.Html(html);
            // invokes the fragment parser with template as context
            String want = "<tr><td><img></td></tr>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(want, TextUtil.StripNewlines(tmpl.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            tmpl.Unwrap();
            want = "<html><head></head><body><tr><td><img></td></tr></body></html>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(want, TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TemplateFragmentContextCannotBeClosedByInputAtEof() {
            Document doc = Org.Jsoup.Jsoup.ParseBodyFragment("<template id=context></template>");
            Element template = doc.ExpectFirst("#context");
            template.Html("</template><p><template>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p><template></template></p>", TextUtil.StripNewlines
                (template.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TemplateFragmentCanCloseNestedTemplate() {
            Document doc = Org.Jsoup.Jsoup.ParseBodyFragment("<template id=context></template>");
            Element template = doc.ExpectFirst("#context");
            template.Html("</template><p><template><b>One</b></template><i>Two</i>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p><template><b>One</b></template><i>Two</i></p>"
                , TextUtil.StripNewlines(template.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TemplateFragment() {
            // https://github.com/jhy/jsoup/issues/1315
            String html = "<template id=\"lorem-ipsum\"><tr><td>Lorem</td><td>Ipsum</td></tr></template>";
            Document frag = Org.Jsoup.Jsoup.ParseBodyFragment(html);
            String want = "<template id=\"lorem-ipsum\"><tr><td>Lorem</td><td>Ipsum</td></tr></template>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(want, TextUtil.StripNewlines(frag.Body().Html())
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TemplateInferredForm() {
            // https://github.com/jhy/jsoup/issues/1637 | https://bugs.chromium.org/p/oss-fuzz/issues/detail?id=38987
            Document doc = Org.Jsoup.Jsoup.Parse("<template><isindex action>");
            NUnit.Framework.Assert.IsNotNull(doc);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<template><isindex action></isindex></template>"
                , TextUtil.StripNewlines(doc.Head().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void DoesNotTrimControlCharactersFromTagNames() {
            // https://github.com/jhy/jsoup/issues/1637 | https://bugs.chromium.org/p/oss-fuzz/issues/detail?id=38983
            // The source tag is not a template, so its control character must survive tree building.
            Document doc = Org.Jsoup.Jsoup.Parse("<template\u001E><select><input>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<template\u001E><select></select><input></template\u001E>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("template\u001E", doc.Body().Child(0).NormalName
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TemplateInLi() {
            // https://github.com/jhy/jsoup/issues/2258
            String html = "<ul><li>L1</li><li>L2 <template><li>T1</li><li>T2</template></li><li>L3</ul>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<ul><li>L1</li><li>L2<template><li>T1</li><li>T2</li></template></li><li>L3</li></ul>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TemplateInButton() {
            // https://github.com/jhy/jsoup/issues/2271
            String html = "<button><template><button></button></template></button>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(html, TextUtil.StripNewlines(doc.Body().Html()), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ErrorsBeforeHtml() {
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.SetTrackErrors(10);
            Document doc = Org.Jsoup.Jsoup.Parse("<!doctype html><!doctype something></div>", parser);
            ParseErrorList errors = parser.GetErrors();
            NUnit.Framework.Assert.AreEqual(2, errors.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<1:36>: Unexpected Doctype token [<!doctype something>] when in state [BeforeHtml]"
                , errors[0].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<1:42>: Unexpected EndTag token [</div>] when in state [BeforeHtml]"
                , errors[1].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!doctype html><html><head></head><body></body></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void AfterHeadReAdds() {
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.SetTrackErrors(10);
            Document doc = Org.Jsoup.Jsoup.Parse("<head></head><meta charset=UTF8><p>Hello", parser);
            ParseErrorList errors = parser.GetErrors();
            NUnit.Framework.Assert.AreEqual(1, errors.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<1:33>: Unexpected StartTag token [<meta  charset=\"UTF8\">] when in state [AfterHead]"
                , errors[0].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head><meta charset=\"UTF8\"></head><body><p>Hello</p></body></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        // meta gets added back into head
        [NUnit.Framework.Test]
        public virtual void MergeHtmlAttributesFromBody() {
            Document doc = Org.Jsoup.Jsoup.Parse("<html id=1 class=foo><body><html class=bar data=x><p>One");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html id=\"1\" class=\"foo\" data=\"x\"><head></head><body><p>One</p></body></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void MergeHtmlNoAttributesFromBody() {
            Document doc = Org.Jsoup.Jsoup.Parse("<html id=1 class=foo><body><html><p>One");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html id=\"1\" class=\"foo\"><head></head><body><p>One</p></body></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SupportsRuby() {
            String html = "<ruby><rbc><rb>10</rb><rb>31</rb><rb>2002</rb></rbc><rtc><rt>Month</rt><rt>Day</rt><rt>Year</rt></rtc><rtc><rt>Expiration Date</rt><rp>(*)</rtc></ruby>";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.SetTrackErrors(10);
            Document doc = Org.Jsoup.Jsoup.Parse(html, parser);
            ParseErrorList errors = parser.GetErrors();
            NUnit.Framework.Assert.AreEqual(3, errors.Count);
            Element ruby = doc.ExpectFirst("ruby");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<ruby><rbc><rb>10</rb><rb>31</rb><rb>2002</rb></rbc><rtc><rt>Month</rt><rt>Day</rt><rt>Year</rt></rtc><rtc><rt>Expiration Date</rt><rp>(*)</rp></rtc></ruby>"
                , TextUtil.StripNewlines(ruby.OuterHtml()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<1:38>: Unexpected StartTag token [<rb>] when in state [InBody]"
                , errors[2].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        // 3 errors from rb in rtc as undefined
        [NUnit.Framework.Test]
        public virtual void RubyRpRtImplicitClose() {
            String html = "<ruby><rp>(<rt>Hello<rt>Hello<rp>)</ruby>\n";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.SetTrackErrors(10);
            Document doc = Org.Jsoup.Jsoup.Parse(html, parser);
            NUnit.Framework.Assert.AreEqual(0, parser.GetErrors().Count);
            Element ruby = doc.ExpectFirst("ruby");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<ruby><rp>(</rp><rt>Hello</rt><rt>Hello</rt><rp>)</rp></ruby>"
                , TextUtil.StripNewlines(ruby.OuterHtml()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void RubyScopeError() {
            String html = "<ruby><div><rp>Hello";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.SetTrackErrors(10);
            Document doc = Org.Jsoup.Jsoup.Parse(html, parser);
            ParseErrorList errors = parser.GetErrors();
            NUnit.Framework.Assert.AreEqual(2, errors.Count);
            Element ruby = doc.ExpectFirst("ruby");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<ruby><div><rp>Hello</rp></div></ruby>", TextUtil
                .StripNewlines(ruby.OuterHtml()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<1:16>: Unexpected StartTag token [<rp>] when in state [InBody]"
                , errors[0].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void ErrorOnEofIfOpen() {
            String html = "<div>";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.SetTrackErrors(10);
            Document doc = Org.Jsoup.Jsoup.Parse(html, parser);
            ParseErrorList errors = parser.GetErrors();
            NUnit.Framework.Assert.AreEqual(1, errors.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Unexpected EOF token [] when in state [InBody]"
                , errors[0].GetErrorMessage(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, 
                _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NoErrorOnEofIfBodyOpen() {
            String html = "<body>";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.SetTrackErrors(10);
            Document doc = Org.Jsoup.Jsoup.Parse(html, parser);
            ParseErrorList errors = parser.GetErrors();
            NUnit.Framework.Assert.AreEqual(0, errors.Count);
        }

        [NUnit.Framework.Test]
        public virtual void HtmlClose() {
            // https://github.com/jhy/jsoup/issues/1851
            String html = "<body><div>One</html>Two</div></body>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("OneTwo", doc.ExpectFirst("body > div").Text(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void LargeTextareaContents() {
            // https://github.com/jhy/jsoup/issues/1929
            StringBuilder sb = new StringBuilder();
            int num = 2000;
            for (int i = 0; i <= num; i++) {
                sb.Append("\n<text>foo</text>\n");
            }
            String textContent = sb.ToString();
            String sourceHtml = "<textarea>" + textContent + "</textarea>";
            Document doc = Org.Jsoup.Jsoup.Parse(sourceHtml);
            Element textArea = doc.ExpectFirst("textarea");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(textContent, textArea.WholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SvgParseTest() {
            String html = "<div><svg viewBox=2><foreignObject><p>One</p></foreignObject></svg></div>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            AssertHtmlNamespace(doc);
            Element div = doc.ExpectFirst("div");
            AssertHtmlNamespace(div);
            Element svg = doc.ExpectFirst("svg");
            NUnit.Framework.Assert.IsTrue(svg.Attributes().HasKey("viewBox"));
            AssertSvgNamespace(svg);
            AssertSvgNamespace(doc.ExpectFirst("foreignObject"));
            AssertHtmlNamespace(doc.ExpectFirst("p"));
            String serialized = div.Html();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<svg viewBox=\"2\">\n" + " <foreignObject>\n" +
                 "  <p>One</p>\n" + " </foreignObject>\n" + "</svg>", serialized, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SvgForeignObjectInParagraph() {
            String html = "<p><svg><foreignObject><div><p>One</p></div></foreignObject></svg></p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element foreignObject = doc.ExpectFirst("foreignObject");
            AssertSvgNamespace(foreignObject);
            Element div = foreignObject.SelectFirst("div");
            NUnit.Framework.Assert.IsNotNull(div, "div should stay within foreignObject");
            AssertHtmlNamespace(div);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", div.ExpectFirst("p").Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void PopsForeignElementsForHtmlBreakoutTags() {
            Document doc = Org.Jsoup.Jsoup.Parse("<svg><s><p>One</p></s></svg>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<svg></svg>\n<s>\n <p>One</p>\n</s>", doc.Body(
                ).Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            AssertHtmlNamespace(doc.ExpectFirst("s"));
            Document endTag = Org.Jsoup.Jsoup.Parse("<svg><g></p><circle></circle>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<svg>\n <g></g>\n</svg>\n<p></p>\n<circle></circle>"
                , endTag.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            AssertHtmlNamespace(endTag.ExpectFirst("circle"));
        }

        [NUnit.Framework.Test]
        public virtual void DoesNotPopForeignElementsForOtherEndTags() {
            Document doc = Org.Jsoup.Jsoup.Parse("<svg><g></div><circle></circle></g></svg>");
            Element circle = doc.ExpectFirst("svg > g > circle");
            AssertSvgNamespace(circle);
        }

        [NUnit.Framework.Test]
        public virtual void MathParseText() {
            String html = "<div><math><mi><p>One</p><svg><text>Blah</text></svg></mi><ms></ms></div>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            AssertHtmlNamespace(doc.ExpectFirst("div"));
            AssertMathNamespace(doc.ExpectFirst("math"));
            AssertMathNamespace(doc.ExpectFirst("mi"));
            AssertHtmlNamespace(doc.ExpectFirst("p"));
            AssertSvgNamespace(doc.ExpectFirst("svg"));
            AssertSvgNamespace(doc.ExpectFirst("text"));
            AssertMathNamespace(doc.ExpectFirst("ms"));
            String serialized = doc.ExpectFirst("div").Html();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<math>\n <mi>\n  <p>One</p>\n  <svg>\n   <text>Blah</text>\n  </svg>\n </mi><ms></ms>\n</math>"
                , serialized, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        private static void AssertHtmlNamespace(Element el) {
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceHtml, el.Tag().
                Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        private static void AssertSvgNamespace(Element el) {
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceSvg, el.Tag().Namespace
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        private static void AssertMathNamespace(Element el) {
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceMathml, el.Tag(
                ).Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void MathSvgStyleTest() {
            String html = "<style><img></style><math><svg><style><img></img></style></svg></math>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element htmlStyle = doc.ExpectFirst("style");
            AssertHtmlNamespace(htmlStyle);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<img>", htmlStyle.Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // that's not an element, it's data (textish)
            Element svgStyle = doc.ExpectFirst("svg style");
            AssertMathNamespace(svgStyle);
            // in inherited math namespace as not an HTML integration point
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", svgStyle.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element breakoutImg = doc.ExpectFirst("body > img");
            AssertHtmlNamespace(breakoutImg);
            // img breaks out of foreign content
            AssertMathNamespace(doc.ExpectFirst("svg"));
            AssertMathNamespace(doc.ExpectFirst("math"));
        }

        [NUnit.Framework.Test]
        public virtual void XmlnsAttributeError() {
            String html = "<p><svg></svg></body>";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser().SetTrackErrors(10);
            Document doc = Org.Jsoup.Jsoup.Parse(html, parser);
            NUnit.Framework.Assert.AreEqual(0, doc.Parser().GetErrors().Count);
            String html2 = "<html xmlns='http://www.w3.org/1999/xhtml'><p xmlns='http://www.w3.org/1999/xhtml'><i xmlns='xhtml'></i></body>";
            Document doc2 = Org.Jsoup.Jsoup.Parse(html2, parser);
            NUnit.Framework.Assert.AreEqual(1, doc2.Parser().GetErrors().Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Invalid xmlns attribute [xhtml] on tag [i]", parser
                .GetErrors()[0].GetErrorMessage(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void MathAnnotationSvg() {
            String html = "<math><svg>";
            // not in annotation, svg will be in math ns
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            AssertMathNamespace(doc.ExpectFirst("math"));
            AssertMathNamespace(doc.ExpectFirst("svg"));
            String html2 = "<math><annotation-xml><svg>";
            // svg will be in svg ns
            Document doc2 = Org.Jsoup.Jsoup.Parse(html2);
            AssertMathNamespace(doc2.ExpectFirst("math"));
            AssertMathNamespace(doc2.ExpectFirst("annotation-xml"));
            AssertSvgNamespace(doc2.ExpectFirst("svg"));
        }

        [NUnit.Framework.Test]
        public virtual void MathHtmlIntegrationPoint() {
            String html = "<math><div>Hello";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            AssertMathNamespace(doc.ExpectFirst("math"));
            AssertHtmlNamespace(doc.ExpectFirst("div"));
            String html2 = "<math><divv>Hello";
            Document doc2 = Org.Jsoup.Jsoup.Parse(html2);
            AssertMathNamespace(doc2.ExpectFirst("math"));
            AssertMathNamespace(doc2.ExpectFirst("divv"));
            String html3 = "<math><annotation-xml><divv>Hello";
            Document doc3 = Org.Jsoup.Jsoup.Parse(html3);
            AssertMathNamespace(doc3.ExpectFirst("math"));
            AssertMathNamespace(doc3.ExpectFirst("annotation-xml"));
            AssertMathNamespace(doc3.ExpectFirst("divv"));
            String html4 = "<math><annotation-xml encoding=text/html><divv>Hello";
            Document doc4 = Org.Jsoup.Jsoup.Parse(html4);
            AssertMathNamespace(doc4.ExpectFirst("math"));
            AssertMathNamespace(doc4.ExpectFirst("annotation-xml"));
            AssertHtmlNamespace(doc4.ExpectFirst("divv"));
        }

        [NUnit.Framework.Test]
        public virtual void ParseEmojiFromMultipointEncoded() {
            String html = "<img multi='&#55357;&#56495;' single='&#128175;' hexsingle='&#x1f4af;'>";
            Document document = Org.Jsoup.Jsoup.Parse(html);
            Element img = document.ExpectFirst("img");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("\uD83D\uDCAF", img.Attr("multi"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("\uD83D\uDCAF", img.Attr("single"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("\uD83D\uDCAF", img.Attr("hexsingle"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<img multi=\"\uD83D\uDCAF\" single=\"\uD83D\uDCAF\" hexsingle=\"\uD83D\uDCAF\">"
                , img.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            img.OwnerDocument().GetOutputSettings().Charset("ascii");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<img multi=\"&#x1f4af;\" single=\"&#x1f4af;\" hexsingle=\"&#x1f4af;\">"
                , img.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TableInPInQuirksMode() {
            // https://github.com/jhy/jsoup/issues/2197
            String html = "<p><span><table><tbody><tr><td><span>Hello table data</span></td></tr></tbody></table></span></p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Document.QuirksMode.quirks, doc.GetQuirksMode(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p><span><table><tbody><tr><td><span>Hello table data</span></td></tr></tbody></table></span></p>"
                , TextUtil
                        // quirks, allows table in p
                        .NormalizeSpaces(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // doctype set, no quirks
            html = "<!DOCTYPE html><p><span><table><tbody><tr><td><span>Hello table data</span></td></tr></tbody></table></span></p>";
            doc = Org.Jsoup.Jsoup.Parse(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Document.QuirksMode.noQuirks, doc.GetQuirksMode(
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p><span></span></p><table><tbody><tr><td><span>Hello table data</span></td></tr></tbody></table><p></p>"
                , TextUtil
                        // no quirks, p gets closed
                        .NormalizeSpaces(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void GtAfterTagClose() {
            // https://github.com/jhy/jsoup/issues/2230
            String html = "<div>Div</div<> <a>One<a<b>Hello</b>";
            // this gives us an element "a<b", which is gross, but to the spec & browsers
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element body = doc.Body();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div>\n Div <a>One<a<b>Hello</a<b></a>\n</div>"
                , body.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Elements abs = doc.GetElementsByTag("a<b");
            NUnit.Framework.Assert.AreEqual(1, abs.Count);
            Element ab = abs.First();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello", ab.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("a<b", ab.Tag().NormalName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void LtInAttrStart() {
            // https://github.com/jhy/jsoup/issues/1483
            String html = "<a before='foo' <junk after='bar'>One</a>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<a before=\"foo\" <junk after=\"bar\">One</a>", 
                TextUtil.NormalizeSpaces(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element el = doc.ExpectFirst("a");
            Org.Jsoup.Nodes.Attribute attribute = el.Attribute("<junk");
            NUnit.Framework.Assert.IsNotNull(attribute);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", attribute.Value, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void PseudoAttributeComment() {
            // https://github.com/jhy/jsoup/issues/1938
            String html = "  <h1>before</h1> <div <!--=\"\" id=\"hidden\" --=\"\"> <h1>within</h1> </div> <h1>after</h1>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<h1>before</h1><div <!--=\"\" id=\"hidden\" --=\"\"><h1>within</h1></div><h1>after</h1>"
                , TextUtil.NormalizeSpaces(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element div = doc.ExpectFirst("div");
            NUnit.Framework.Assert.IsNotNull(div.Attribute("<!--"));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("hidden", div.Attr("id"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsNotNull(div.Attribute("--"));
        }

        [NUnit.Framework.Test]
        public virtual void NullStreamReturnsEmptyDoc() {
            // https://github.com/jhy/jsoup/issues/2252
            Stream stream = null;
            Document doc = Org.Jsoup.Jsoup.Parse(stream, null, "");
            // don't want to mark parse(stream) as @Nullable, as it's more useful to show the warning. But support it, for backwards compat
            NUnit.Framework.Assert.IsNotNull(doc);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", doc.Title(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

//\cond DO_NOT_DOCUMENT
        internal static void AssertErrorsContain(String msg, ParseErrorList errors) {
            NUnit.Framework.Assert.IsFalse(iText.Sharpen.Runtime.JavaList.IsEmpty(errors));
            foreach (ParseError error in errors) {
                if (error.ToString().Contains(msg)) {
                    return;
                }
            }
            iText.Sharpen.Runtime.Testing.JavaAssertions.Fail<Object>("Expected to find error message [" + msg + "] in "
                 + errors, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static void AssertErrorsDoNotContain(String msg, ParseErrorList errors) {
            foreach (ParseError error in errors) {
                if (error.ToString().Contains(msg)) {
                    iText.Sharpen.Runtime.Testing.JavaAssertions.Fail<Object>("Did not expect to find error message [" + msg +
                         "] in " + errors, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                        );
                }
            }
        }
//\endcond

        [NUnit.Framework.Test]
        public virtual void SelfClosing() {
            // in HTML spec by default: void tags can be marked self-closing; foreign elements can self close; other instances are errors and the self-close is ignored
            // voids are not serialized as self-closing
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser().SetTrackErrors(10);
            String html = "<div id=1 /><p>Foo";
            Document doc = Org.Jsoup.Jsoup.Parse(html, parser);
            ParseErrorList errors = parser.GetErrors();
            AssertErrorsContain("<1:13>: Tag [div] cannot be self-closing; not a void tag", errors);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div id=\"1\"><p>Foo</p></div>", TextUtil.StripNewlines
                (doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            // voids are OK to be self close, but we don't emit them
            html = "<img /><input />";
            doc = Org.Jsoup.Jsoup.Parse(html, parser);
            errors = parser.GetErrors();
            AssertErrorsDoNotContain("cannot be self-closing", errors);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<img><input>", TextUtil.StripNewlines(doc.Body(
                ).Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            // unknown tags won't be self-closing by default
            html = "<unknown />Foo";
            doc = Org.Jsoup.Jsoup.Parse(html, parser);
            errors = parser.GetErrors();
            AssertErrorsContain("Tag [unknown] cannot be self-closing;", errors);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<unknown>Foo</unknown>", TextUtil.StripNewlines
                (doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            // foreign elements can self close
            html = "<svg /><svg><femerge /><foo /></svg>";
            // femerge is known to tagset, foo is not
            doc = Org.Jsoup.Jsoup.Parse(html, parser);
            errors = parser.GetErrors();
            NUnit.Framework.Assert.AreEqual(0, errors.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<svg /><svg><femerge /><foo /></svg>", TextUtil
                .StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // check namespace of foo
            Element foo = doc.ExpectFirst("foo");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceSvg, foo.Tag().
                Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void CanControlSelfClosing() {
            // by supplying a customized tagset, can allow both known and custom tags to self close during parse
            // to be valid HTML, the emit will not include the self-closing, but user can switch to xml
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser().SetTrackErrors(10).TagSet(TagSet.Html
                ());
            TagSet tags = parser.TagSet();
            Org.Jsoup.Parser.Tag custom = tags.ValueOf("custom", Org.Jsoup.Parser.Parser.NamespaceHtml).Set(Org.Jsoup.Parser.Tag
                .SelfClose);
            Org.Jsoup.Parser.Tag div = tags.ValueOf("div", Org.Jsoup.Parser.Parser.NamespaceHtml).Set(Org.Jsoup.Parser.Tag
                .SelfClose);
            String html = "<div /><custom /><custom>Foo</custom>";
            Document doc = Org.Jsoup.Jsoup.Parse(html, parser);
            ParseErrorList errors = parser.GetErrors();
            NUnit.Framework.Assert.AreEqual(0, errors.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div></div><custom></custom><custom>Foo</custom>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsTrue(custom.Is(Org.Jsoup.Parser.Tag.SeenSelfClose));
            NUnit.Framework.Assert.IsTrue(div.Is(Org.Jsoup.Parser.Tag.SeenSelfClose));
            // in xml syntax will allow those self closes (with customized tagset)
            doc.GetOutputSettings().GetSyntax(Document.OutputSettings.Syntax.xml);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div /><custom /><custom>Foo</custom>", TextUtil
                .StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CustomVoidTagsBehaveLikeHtmlVoids() {
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser().SetTrackErrors(10).TagSet(TagSet.Html
                ());
            TagSet tags = parser.TagSet();
            tags.ValueOf("voidtag", Org.Jsoup.Parser.Parser.NamespaceHtml).Set(Org.Jsoup.Parser.Tag.Void);
            String html = "<p><voidtag>Hello World</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html, parser);
            NUnit.Framework.Assert.AreEqual(0, parser.GetErrors().Count);
            doc.GetOutputSettings().GetSyntax(Document.OutputSettings.Syntax.html);
            String emittedHtml = TextUtil.StripNewlines(doc.Body().Html());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p><voidtag>Hello World</p>", emittedHtml, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello World", doc.Body().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            doc.GetOutputSettings().GetSyntax(Document.OutputSettings.Syntax.xml);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p><voidtag />Hello World</p>", TextUtil.StripNewlines
                (doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void CustomSelfClosingVoidTagsRoundTrip() {
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser().SetTrackErrors(10).TagSet(TagSet.Html
                ());
            TagSet tags = parser.TagSet();
            tags.ValueOf("selfclosingvoidtag", Org.Jsoup.Parser.Parser.NamespaceHtml).Set(Org.Jsoup.Parser.Tag.Void).Set
                (Org.Jsoup.Parser.Tag.SelfClose);
            String html = "<p><selfclosingvoidtag />Hello World</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html, parser);
            NUnit.Framework.Assert.AreEqual(0, parser.GetErrors().Count);
            doc.GetOutputSettings().GetSyntax(Document.OutputSettings.Syntax.html);
            String emittedHtml = TextUtil.StripNewlines(doc.Body().Html());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p><selfclosingvoidtag>Hello World</p>", emittedHtml
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            Document reparsed = Org.Jsoup.Jsoup.Parse(emittedHtml, parser);
            reparsed.GetOutputSettings().GetSyntax(Document.OutputSettings.Syntax.html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(emittedHtml, TextUtil.StripNewlines(reparsed.Body
                ().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            doc.GetOutputSettings().GetSyntax(Document.OutputSettings.Syntax.xml);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p><selfclosingvoidtag />Hello World</p>", TextUtil
                .StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SvgScriptParsedAsScriptData() {
            // https://github.com/jhy/jsoup/issues/2320
            String html = "<svg><script>a < b</script></svg>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element script = doc.ExpectFirst("script");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceSvg, script.Tag
                ().@namespace, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            NUnit.Framework.Assert.IsTrue(script.Tag().Is(Org.Jsoup.Parser.Tag.Data));
            DataNode data = (DataNode)script.ChildNode(0);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("a < b", data.GetWholeData(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void AllowCustomDataInForeignElements() {
            Org.Jsoup.Parser.Tag dataTag = new Org.Jsoup.Parser.Tag("data", Org.Jsoup.Parser.Parser.NamespaceSvg);
            dataTag.Set(Org.Jsoup.Parser.Tag.Data);
            TagSet tagSet = TagSet.HtmlTagSet.Add(dataTag);
            String html = "<svg><data>a < b</data><data id=fragment></data></svg>";
            Document doc = Org.Jsoup.Jsoup.Parse(html, Org.Jsoup.Parser.Parser.HtmlParser().TagSet(tagSet));
            Element data = doc.ExpectFirst("data");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceSvg, data.Tag()
                .@namespace, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", data.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("a < b", data.Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<data>a < b</data>", data.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // custom foreign data tags retain their configured fragment state
            Element fragment = doc.ExpectFirst("#fragment");
            fragment.Html("<child></child>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<child></child>", fragment.Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf<DataNode>(fragment.ChildNode(0), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message)
                );
        }

        [NUnit.Framework.Test]
        public virtual void DropsNullsFromBody() {
            // https://github.com/jhy/jsoup/issues/2395
            String html = "<p>\u0000</p><p>\u0000\u0000</p><p>Hi\u0000</p>";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.SetTrackErrors(10);
            Document doc = Org.Jsoup.Jsoup.Parse(html, parser);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p></p>\n<p></p>\n<p>Hi</p>", doc.Body().Html()
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hi", doc.Body().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            ParseErrorList errors = parser.GetErrors();
            NUnit.Framework.Assert.AreEqual(4, errors.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<1:4>: Unexpected character '\u0000' in input state [Data]"
                , errors[0].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<1:12>: Unexpected character '\u0000' in input state [Data]"
                , errors[1].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<1:13>: Unexpected character '\u0000' in input state [Data]"
                , errors[2].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<1:23>: Unexpected character '\u0000' in input state [Data]"
                , errors[3].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        // todo should we replace that null, for convenience?
        [NUnit.Framework.Test]
        public virtual void ReplacesNullsInForeign() {
            String html = "<svg><text>\u0000</text><text>\u0000\u0000</text><text>Hi\u0000</text></svg>";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.SetTrackErrors(10);
            Document doc = Org.Jsoup.Jsoup.Parse(html, parser);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<svg>\n <text>�</text><text>��</text><text>Hi�</text>\n</svg>"
                , doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("���Hi�", doc.Body().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            ParseErrorList errors = parser.GetErrors();
            NUnit.Framework.Assert.AreEqual(4, errors.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<1:12>: Unexpected character '\u0000' in input state [Data]"
                , errors[0].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<1:26>: Unexpected character '\u0000' in input state [Data]"
                , errors[1].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<1:27>: Unexpected character '\u0000' in input state [Data]"
                , errors[2].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<1:43>: Unexpected character '\u0000' in input state [Data]"
                , errors[3].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Category("UnitTest")]
        public class DeepHtmlTrees {
            private int Depth(Element el) {
                int depth = 0;
                while ((el = (Element)((Element)el.Parent())) != null) {
                    depth++;
                }
                return depth;
            }

            /// <summary>
            /// Parse the HTML code in `contents`, wrapped in enough divs to ensure that the root elements
            /// of contents are at depth `startingDepth`.
            /// </summary>
            private Element ParseDeepHtml(int startingDepth, String contents) {
                StringBuilder html = new StringBuilder();
                html.Append("<html><body>");
                for (int i = 0; i < startingDepth - 4; i++) {
                    html.Append("<div>");
                }
                html.Append("<div id='container'>");
                html.Append(contents);
                Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
                Document doc = Org.Jsoup.Jsoup.Parse(html.ToString(), parser);
                Element container = doc.GetElementById("container");
                NUnit.Framework.Assert.IsNotNull(container);
                NUnit.Framework.Assert.AreEqual(startingDepth - 1, Depth(container));
                return container;
            }

            [NUnit.Framework.Test]
            public virtual void NestedDivs() {
                Element container = ParseDeepHtml(511, "<div><div><div>");
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div>\n <div></div>\n <div></div>\n</div>", container
                    .Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                    );
            }

            [NUnit.Framework.Test]
            public virtual void ClosingTagOfTagClosedByDepthLimit() {
                // The <a></a> tag would be nested too deep, so it first closes the innermost <span>.
                // This means that the first </span> will close the outer <span>, as it's the only
                // one that is currently open. The last </span> is then just ignored, as there is no
                // open <span> left to close.
                Element container = ParseDeepHtml(511, "<span><span><a></a></span><b></b></span>");
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<span><span></span><a></a></span><b></b>", container
                    .Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                    );
            }

            [NUnit.Framework.Test]
            public virtual void TableAtDepthLimitWithDirectTd() {
                Element container = ParseDeepHtml(512, "<table><td>");
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<table></table>\n<tbody></tbody>\n<tr></tr>\n<td></td>"
                    , container.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                    );
            }

            [NUnit.Framework.Test]
            public virtual void TableRightBeforeDepthLimitWithDirectTd() {
                Element container = ParseDeepHtml(511, "<table><td>");
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<table>\n <tbody></tbody>\n <tr></tr>\n <td></td>\n</table>"
                    , container.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                    );
            }

            [NUnit.Framework.Test]
            public virtual void DeepBodyResetWithinMaxDepth() {
                AssertDeepBodyReset(255, 512);
            }

            [NUnit.Framework.Test]
            public virtual void DeepBodyResetBeyondMaxDepth() {
                AssertDeepBodyReset(20, 16);
            }

            private void AssertDeepBodyReset(int nesting, int maxDepth) {
                StringBuilder html = new StringBuilder("<dl><b>");
                for (int i = 0; i < nesting; i++) {
                    html.Append("<r>");
                }
                html.Append("</body>x</b>");
                Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser().SetMaxDepth(maxDepth);
                Document doc = Org.Jsoup.Jsoup.Parse(html.ToString(), "", parser);
                Elements bodies = doc.Select("body");
                NUnit.Framework.Assert.AreEqual(1, bodies.Count);
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("x", bodies.First().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
                NUnit.Framework.Assert.AreEqual(nesting, doc.Select("r").Count);
            }

            [NUnit.Framework.Test]
            public virtual void CustomDepthLimit() {
                Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser().SetMaxDepth(5);
                String input = "<html><body><div><div><div><div><div><div>";
                Document doc = Org.Jsoup.Jsoup.Parse(input, parser);
                String expected = new StringBuilder().Append("<html>\n").Append(" <head></head>\n").Append(" <body>\n").Append
                    ("  <div>\n").Append("   <div>\n").Append("    <div></div>\n").Append("    <div></div>\n").Append("    <div></div>\n"
                    ).Append("    <div></div>\n").Append("   </div>\n").Append("  </div>\n").Append(" </body>\n").Append("</html>"
                    ).ToString();
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expected, doc.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
            }

            [NUnit.Framework.Test]
            public virtual void FormControlsDetachWhenFormTrimmed() {
                Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser().SetMaxDepth(3);
                String input = "<form id='f'><div><input name='foo'></div></form>";
                Document doc = Org.Jsoup.Jsoup.Parse(input, "", parser);
                Element formEl = doc.GetElementById("f");
                NUnit.Framework.Assert.IsNotNull(formEl);
                NUnit.Framework.Assert.IsTrue(formEl is FormElement);
                FormElement form = (FormElement)formEl;
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", form.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
                NUnit.Framework.Assert.AreEqual(0, form.Elements().Count);
            }

            [NUnit.Framework.Test]
            public virtual void TemplateModesClearedWhenTrimmed() {
                Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser().SetMaxDepth(3);
                String input = "<template id='tmpl'><div><span>One</span></div></template><p>Two</p>";
                Document doc = Org.Jsoup.Jsoup.Parse(input, "", parser);
                Element template = doc.GetElementById("tmpl");
                NUnit.Framework.Assert.IsNotNull(template);
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", template.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
                Element paragraph = doc.SelectFirst("p");
                NUnit.Framework.Assert.IsNotNull(paragraph);
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", paragraph.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
            }
        }
    }
}
