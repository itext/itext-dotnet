/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using Org.Jsoup;
using Org.Jsoup.Internal;
using Org.Jsoup.Nodes;
using Org.Jsoup.Select;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Parser {
    [NUnit.Framework.Category("UnitTest")]
    public class TokeniserStateTest {
//\cond DO_NOT_DOCUMENT
        internal readonly char[] whiteSpace = new char[] { '\t', '\n', '\r', '\f', ' ' };
//\endcond

//\cond DO_NOT_DOCUMENT
        internal readonly char[] quote = new char[] { '\'', '"' };
//\endcond

        [NUnit.Framework.Test]
        public virtual void EnsureSearchArraysAreSorted() {
            char[][] arrays = new char[][] { TokeniserState.attributeNameCharsSorted, TokeniserState.attributeValueUnquoted
                 };
            foreach (char[] array in arrays) {
                char[] copy = JavaArrays.CopyOf(array, array.Length);
                JavaArrays.Sort(array);
                NUnit.Framework.Assert.AreEqual(array, copy);
            }
        }

        [NUnit.Framework.Test]
        public virtual void TestCharacterReferenceInRcdata() {
            String body = "<textarea>You&I</textarea>";
            Document doc = Org.Jsoup.Jsoup.Parse(body);
            Elements els = doc.Select("textarea");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("You&I", els.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestBeforeTagName() {
            foreach (char c in whiteSpace) {
                String body = iText.Sharpen.Runtime.JavaString.Format("<div%c>test</div>", c);
                Document doc = Org.Jsoup.Jsoup.Parse(body);
                Elements els = doc.Select("div");
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("test", els.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
            }
        }

        [NUnit.Framework.Test]
        public virtual void TestEndTagOpen() {
            String body;
            Document doc;
            Elements els;
            body = "<div>hello world</";
            doc = Org.Jsoup.Jsoup.Parse(body);
            els = doc.Select("div");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("hello world</", els.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            body = "<div>hello world</div>";
            doc = Org.Jsoup.Jsoup.Parse(body);
            els = doc.Select("div");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("hello world", els.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            body = "<div>fake</></div>";
            doc = Org.Jsoup.Jsoup.Parse(body);
            els = doc.Select("div");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("fake", els.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            body = "<div>fake</?</div>";
            doc = Org.Jsoup.Jsoup.Parse(body);
            els = doc.Select("div");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("fake", els.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestRcdataLessthanSign() {
            String body;
            Document doc;
            Elements els;
            body = "<textarea><fake></textarea>";
            doc = Org.Jsoup.Jsoup.Parse(body);
            els = doc.Select("textarea");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<fake>", els.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            body = "<textarea><fake></TeXtArEa>";
            doc = Org.Jsoup.Jsoup.Parse(body);
            els = doc.Select("textarea");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<fake>", els.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(0, doc.Select("fake").Count);
            body = "<title><p>One</TiTlE>";
            doc = Org.Jsoup.Jsoup.Parse(body);
            els = doc.Select("title");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>One", els.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(0, doc.Select("body p").Count);
            body = "<textarea><open";
            doc = Org.Jsoup.Jsoup.Parse(body);
            els = doc.Select("textarea");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<open", els.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            body = "<textarea>hello world</?fake</textarea>";
            doc = Org.Jsoup.Jsoup.Parse(body);
            els = doc.Select("textarea");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("hello world</?fake", els.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.TestCaseSource("TextEndTagParsingArguments")]
        public virtual void TextEndTagParsing(String input, String expected) {
            Document doc = Org.Jsoup.Jsoup.ParseBodyFragment(input);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expected, TextUtil.NormalizeSpaces(doc.Body().Html
                ()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        private static object[][] TextEndTagParsingArguments() {
            return new object[][] { iText.Sharpen.Runtime.Testing.JavaArguments.Arguments("<style></t</style><img>", "<style></t</style><img>"
                ), iText.Sharpen.Runtime.Testing.JavaArguments.Arguments("<style></style</style><img>", "<style></style</style><img>"
                ), iText.Sharpen.Runtime.Testing.JavaArguments.Arguments("<script></t</script><img>", "<script></t</script><img>"
                ), iText.Sharpen.Runtime.Testing.JavaArguments.Arguments("<script><!--</t</script><img>", "<script><!--</t</script><img>"
                ), iText.Sharpen.Runtime.Testing.JavaArguments.Arguments("<textarea></t</textarea><img>", "<textarea>&lt;/t</textarea><img>"
                ), iText.Sharpen.Runtime.Testing.JavaArguments.Arguments("<textarea><img>", "<textarea>&lt;img&gt;</textarea>"
                ) };
        }

        [NUnit.Framework.Test]
        public virtual void ScriptDoubleEscapeTagAtEof() {
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!--<script", Org.Jsoup.Jsoup.Parse("<script><!--<script"
                ).ExpectFirst("script").Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, 
                _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!--<script>foo</script", Org.Jsoup.Jsoup.Parse
                ("<script><!--<script>foo</script").ExpectFirst("script").Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestRCDATAEndTagName() {
            foreach (char c in whiteSpace) {
                String body = iText.Sharpen.Runtime.JavaString.Format("<textarea>data</textarea%c>", c);
                Document doc = Org.Jsoup.Jsoup.Parse(body);
                Elements els = doc.Select("textarea");
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("data", els.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
            }
        }

        [NUnit.Framework.Test]
        public virtual void TestCommentEndCoverage() {
            String html = "<html><head></head><body><img src=foo><!-- <table><tr><td></table> --! --- --><p>Hello</p></body></html>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element body = doc.Body();
            Comment comment = (Comment)body.ChildNode(1);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" <table><tr><td></table> --! --- ", comment.GetData
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            Element p = body.Child(1);
            TextNode text = (TextNode)p.ChildNode(0);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello", text.GetWholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestCommentEndBangCoverage() {
            String html = "<html><head></head><body><img src=foo><!-- <table><tr><td></table> --!---!>--><p>Hello</p></body></html>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element body = doc.Body();
            Comment comment = (Comment)body.ChildNode(1);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" <table><tr><td></table> --!-", comment.GetData
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            Element p = body.Child(1);
            TextNode text = (TextNode)p.ChildNode(0);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello", text.GetWholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestPublicIdentifiersWithWhitespace() {
            String expectedOutput = "<!DOCTYPE html PUBLIC \"-//W3C//DTD HTML 4.0//EN\">";
            foreach (char q in quote) {
                foreach (char ws in whiteSpace) {
                    String[] htmls = new String[] { iText.Sharpen.Runtime.JavaString.Format("<!DOCTYPE html%cPUBLIC %c-//W3C//DTD HTML 4.0//EN%c>"
                        , ws, q, q), iText.Sharpen.Runtime.JavaString.Format("<!DOCTYPE html %cPUBLIC %c-//W3C//DTD HTML 4.0//EN%c>"
                        , ws, q, q), iText.Sharpen.Runtime.JavaString.Format("<!DOCTYPE html PUBLIC%c%c-//W3C//DTD HTML 4.0//EN%c>"
                        , ws, q, q), iText.Sharpen.Runtime.JavaString.Format("<!DOCTYPE html PUBLIC %c%c-//W3C//DTD HTML 4.0//EN%c>"
                        , ws, q, q), iText.Sharpen.Runtime.JavaString.Format("<!DOCTYPE html PUBLIC %c-//W3C//DTD HTML 4.0//EN%c%c>"
                        , q, q, ws), iText.Sharpen.Runtime.JavaString.Format("<!DOCTYPE html PUBLIC%c-//W3C//DTD HTML 4.0//EN%c%c>"
                        , q, q, ws) };
                    foreach (String html in htmls) {
                        Document doc = Org.Jsoup.Jsoup.Parse(html);
                        iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expectedOutput, doc.ChildNode(0).OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                            , _failure_.InnerException));
                    }
                }
            }
        }

        [NUnit.Framework.Test]
        public virtual void TestSystemIdentifiersWithWhitespace() {
            String expectedOutput = "<!DOCTYPE html SYSTEM \"http://www.w3.org/TR/REC-html40/strict.dtd\">";
            foreach (char q in quote) {
                foreach (char ws in whiteSpace) {
                    String[] htmls = new String[] { iText.Sharpen.Runtime.JavaString.Format("<!DOCTYPE html%cSYSTEM %chttp://www.w3.org/TR/REC-html40/strict.dtd%c>"
                        , ws, q, q), iText.Sharpen.Runtime.JavaString.Format("<!DOCTYPE html %cSYSTEM %chttp://www.w3.org/TR/REC-html40/strict.dtd%c>"
                        , ws, q, q), iText.Sharpen.Runtime.JavaString.Format("<!DOCTYPE html SYSTEM%c%chttp://www.w3.org/TR/REC-html40/strict.dtd%c>"
                        , ws, q, q), iText.Sharpen.Runtime.JavaString.Format("<!DOCTYPE html SYSTEM %c%chttp://www.w3.org/TR/REC-html40/strict.dtd%c>"
                        , ws, q, q), iText.Sharpen.Runtime.JavaString.Format("<!DOCTYPE html SYSTEM %chttp://www.w3.org/TR/REC-html40/strict.dtd%c%c>"
                        , q, q, ws), iText.Sharpen.Runtime.JavaString.Format("<!DOCTYPE html SYSTEM%chttp://www.w3.org/TR/REC-html40/strict.dtd%c%c>"
                        , q, q, ws) };
                    foreach (String html in htmls) {
                        Document doc = Org.Jsoup.Jsoup.Parse(html);
                        iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expectedOutput, doc.ChildNode(0).OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                            , _failure_.InnerException));
                    }
                }
            }
        }

        [NUnit.Framework.Test]
        public virtual void TestPublicAndSystemIdentifiersWithWhitespace() {
            String expectedOutput = "<!DOCTYPE html PUBLIC \"-//W3C//DTD HTML 4.0//EN\"" + " \"http://www.w3.org/TR/REC-html40/strict.dtd\">";
            foreach (char q in quote) {
                foreach (char ws in whiteSpace) {
                    String[] htmls = new String[] { iText.Sharpen.Runtime.JavaString.Format("<!DOCTYPE html PUBLIC %c-//W3C//DTD HTML 4.0//EN%c"
                         + "%c%chttp://www.w3.org/TR/REC-html40/strict.dtd%c>", q, q, ws, q, q), iText.Sharpen.Runtime.JavaString.Format
                        ("<!DOCTYPE html PUBLIC %c-//W3C//DTD HTML 4.0//EN%c" + "%chttp://www.w3.org/TR/REC-html40/strict.dtd%c>"
                        , q, q, q, q) };
                    foreach (String html in htmls) {
                        Document doc = Org.Jsoup.Jsoup.Parse(html);
                        iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expectedOutput, doc.ChildNode(0).OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                            , _failure_.InnerException));
                    }
                }
            }
        }

        [NUnit.Framework.Test]
        public virtual void TestUnconsumeAtBufferBoundary() {
            // test for #1251: put the malformed post-quote attribute character at the reader refill boundary
            String triggeringSnippet = "<a href=\"\"foo";
            char[] padding = new char[CharacterReader.RefillPoint - triggeringSnippet.Length + 2];
            // The "foo" part must be just at the limit.
            JavaArrays.Fill(padding, ' ');
            String paddedSnippet = iText.Sharpen.Runtime.JavaString.ValueOf(padding) + triggeringSnippet;
            ParseErrorList errorList = ParseErrorList.Tracking(1);
            Org.Jsoup.Parser.Parser.ParseFragment(paddedSnippet, null, "", errorList);
            NUnit.Framework.Assert.AreEqual(CharacterReader.RefillPoint - 1, errorList[0].GetPosition());
        }

        [NUnit.Framework.Test]
        public virtual void TestOpeningAngleBracketInsteadOfAttribute() {
            String triggeringSnippet = "<html <";
            ParseErrorList errorList = ParseErrorList.Tracking(1);
            Org.Jsoup.Parser.Parser.ParseFragment(triggeringSnippet, null, "", errorList);
            NUnit.Framework.Assert.AreEqual(7, errorList[0].GetPosition());
        }

        [NUnit.Framework.Test]
        public virtual void TestMalformedSelfClosingTag() {
            String triggeringSnippet = "<html /ouch";
            ParseErrorList errorList = ParseErrorList.Tracking(1);
            Org.Jsoup.Parser.Parser.ParseFragment(triggeringSnippet, null, "", errorList);
            NUnit.Framework.Assert.AreEqual(7, errorList[0].GetPosition());
        }

        [NUnit.Framework.Test]
        public virtual void RcData() {
            Document doc = Org.Jsoup.Jsoup.Parse("<title>One \u0000Two</title>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One �Two", doc.Title(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Plaintext() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div>One<plaintext><div>Two</plaintext>\u0000no < Return");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head></head><body><div>One<plaintext>&lt;div&gt;Two&lt;/plaintext&gt;�no &lt; Return</plaintext></div></body></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NullInTag() {
            Document doc = Org.Jsoup.Jsoup.Parse("<di\u0000v>One</di\u0000v>Two");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<di�v>One</di�v>Two", doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void AttributeValUnquoted() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p name=foo&lt;bar>");
            Element p = doc.SelectFirst("p");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("foo<bar", p.Attr("name"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            doc = Org.Jsoup.Jsoup.Parse("<p foo=");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p foo></p>", doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.TestCaseSource("CustomDataEndTagsArguments")]
        public virtual void CustomDataEndTags(String input, String expected) {
            // https://github.com/jhy/jsoup/issues/2332
            TagSet tagSet = TagSet.Html();
            tagSet.ValueOf("custom-data", Org.Jsoup.Parser.Parser.NamespaceHtml).Set(Org.Jsoup.Parser.Tag.Data);
            Document doc = Org.Jsoup.Jsoup.Parse("<body>" + input, Org.Jsoup.Parser.Parser.HtmlParser().TagSet(tagSet)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expected, TextUtil.NormalizeSpaces(doc.Body().Html
                ()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        private static object[][] CustomDataEndTagsArguments() {
            return new object[][] { iText.Sharpen.Runtime.Testing.JavaArguments.Arguments("<custom-data>a < > b</custom-data><p>One</p>"
                , "<custom-data>a < > b</custom-data><p>One</p>"), iText.Sharpen.Runtime.Testing.JavaArguments.Arguments
                ("<custom-data></custom-x</custom-data><p>One</p>", "<custom-data></custom-x</custom-data><p>One</p>")
                , iText.Sharpen.Runtime.Testing.JavaArguments.Arguments("<custom-data>x</CUSTOM-DATA><p>One</p>", "<custom-data>x</custom-data><p>One</p>"
                ) };
        }

        [NUnit.Framework.Test]
        public virtual void CustomRcdataEndTag() {
            TagSet tagSet = TagSet.Html();
            tagSet.ValueOf("custom-rcdata", Org.Jsoup.Parser.Parser.NamespaceHtml).Set(Org.Jsoup.Parser.Tag.RcData);
            Document doc = Org.Jsoup.Jsoup.Parse("<body><custom-rcdata>a < > b</custom-rcdata><p>One</p>", Org.Jsoup.Parser.Parser
                .HtmlParser().TagSet(tagSet));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<custom-rcdata>a &lt; &gt; b</custom-rcdata><p>One</p>"
                , TextUtil.NormalizeSpaces(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CustomTextEndTagAcrossBufferBoundary() {
            String prefix = "custom-";
            String name = prefix + StringUtil.Padding(CharacterReader.BufferSize + 1 - prefix.Length, -1).Replace(' ', 
                'x');
            AssertCustomTextEndTag(name);
        }

        [NUnit.Framework.Test]
        public virtual void CustomTextEndTagWithNonAsciiLetter() {
            AssertCustomTextEndTag("custom-ã");
        }

        private static void AssertCustomTextEndTag(String name) {
            foreach (int textMode in new int[] { Org.Jsoup.Parser.Tag.Data, Org.Jsoup.Parser.Tag.RcData }) {
                TagSet tagSet = TagSet.Html();
                tagSet.ValueOf(name, Org.Jsoup.Parser.Parser.NamespaceHtml).Set(textMode);
                Document doc = Org.Jsoup.Jsoup.Parse("<body><" + name + ">x</" + name + "><p>after</p>", Org.Jsoup.Parser.Parser
                    .HtmlParser().TagSet(tagSet));
                NUnit.Framework.Assert.AreEqual(2, doc.Body().ChildrenSize());
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("p", doc.Body().Child(1).NormalName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("after", doc.Body().Child(1).Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
            }
        }

        [NUnit.Framework.Test]
        public virtual void CustomDataTagWithHyphenXml() {
            String xml = "<custom-data>a < > b</custom-data><p>One</p><custom-rcdata>a < > b</custom-rcdata><p>Two</p>";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.XmlParser();
            TagSet tagSet = parser.TagSet();
            tagSet.ValueOf("custom-data", Org.Jsoup.Parser.Parser.NamespaceXml).Set(Org.Jsoup.Parser.Tag.Data);
            tagSet.ValueOf("custom-rcdata", Org.Jsoup.Parser.Parser.NamespaceXml).Set(Org.Jsoup.Parser.Tag.RcData);
            Document doc = Org.Jsoup.Jsoup.Parse(xml, parser);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<custom-data><![CDATA[a < > b]]></custom-data><p>One</p><custom-rcdata>a &lt; &gt; b</custom-rcdata><p>Two</p>"
                , TextUtil.NormalizeSpaces(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }
    }
}
