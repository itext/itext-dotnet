/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using Org.Jsoup;
using Org.Jsoup.Internal;
using Org.Jsoup.Nodes;
using Org.Jsoup.Select;
using SharpenRuntime;

namespace Org.Jsoup.Parser {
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
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("You&I", els.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestBeforeTagName() {
            foreach (char c in whiteSpace) {
                String body = SharpenRuntime.JavaString.Format("<div%c>test</div>", c);
                Document doc = Org.Jsoup.Jsoup.Parse(body);
                Elements els = doc.Select("div");
                SharpenRuntime.Testing.JavaAssertions.AssertEquals("test", els.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                    , failure.InnerException));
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
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("hello world</", els.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            body = "<div>hello world</div>";
            doc = Org.Jsoup.Jsoup.Parse(body);
            els = doc.Select("div");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("hello world", els.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            body = "<div>fake</></div>";
            doc = Org.Jsoup.Jsoup.Parse(body);
            els = doc.Select("div");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("fake", els.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            body = "<div>fake</?</div>";
            doc = Org.Jsoup.Jsoup.Parse(body);
            els = doc.Select("div");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("fake", els.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestRcdataLessthanSign() {
            String body;
            Document doc;
            Elements els;
            body = "<textarea><fake></textarea>";
            doc = Org.Jsoup.Jsoup.Parse(body);
            els = doc.Select("textarea");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<fake>", els.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            body = "<textarea><fake></TeXtArEa>";
            doc = Org.Jsoup.Jsoup.Parse(body);
            els = doc.Select("textarea");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<fake>", els.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual(0, doc.Select("fake").Count);
            body = "<title><p>One</TiTlE>";
            doc = Org.Jsoup.Jsoup.Parse(body);
            els = doc.Select("title");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>One", els.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual(0, doc.Select("body p").Count);
            body = "<textarea><open";
            doc = Org.Jsoup.Jsoup.Parse(body);
            els = doc.Select("textarea");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<open", els.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            body = "<textarea>hello world</?fake</textarea>";
            doc = Org.Jsoup.Jsoup.Parse(body);
            els = doc.Select("textarea");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("hello world</?fake", els.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.TestCaseSource("TextEndTagParsingArguments")]
        public virtual void TextEndTagParsing(String input, String expected) {
            Document doc = Org.Jsoup.Jsoup.ParseBodyFragment(input);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(expected, TextUtil.NormalizeSpaces(doc.Body().Html()), 
                failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        private static object[][] TextEndTagParsingArguments() {
            return new object[][] { SharpenRuntime.Testing.JavaArguments.Arguments("<style></t</style><img>", "<style></t</style><img>"
                ), SharpenRuntime.Testing.JavaArguments.Arguments("<style></style</style><img>", "<style></style</style><img>"
                ), SharpenRuntime.Testing.JavaArguments.Arguments("<script></t</script><img>", "<script></t</script><img>"
                ), SharpenRuntime.Testing.JavaArguments.Arguments("<script><!--</t</script><img>", "<script><!--</t</script><img>"
                ), SharpenRuntime.Testing.JavaArguments.Arguments("<textarea></t</textarea><img>", "<textarea>&lt;/t</textarea><img>"
                ), SharpenRuntime.Testing.JavaArguments.Arguments("<textarea><img>", "<textarea>&lt;img&gt;</textarea>"
                ) };
        }

        [NUnit.Framework.Test]
        public virtual void ScriptDoubleEscapeTagAtEof() {
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<!--<script", Org.Jsoup.Jsoup.Parse("<script><!--<script"
                ).ExpectFirst("script").Data(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<!--<script>foo</script", Org.Jsoup.Jsoup.Parse("<script><!--<script>foo</script"
                ).ExpectFirst("script").Data(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestRCDATAEndTagName() {
            foreach (char c in whiteSpace) {
                String body = SharpenRuntime.JavaString.Format("<textarea>data</textarea%c>", c);
                Document doc = Org.Jsoup.Jsoup.Parse(body);
                Elements els = doc.Select("textarea");
                SharpenRuntime.Testing.JavaAssertions.AssertEquals("data", els.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                    , failure.InnerException));
            }
        }

        [NUnit.Framework.Test]
        public virtual void TestCommentEndCoverage() {
            String html = "<html><head></head><body><img src=foo><!-- <table><tr><td></table> --! --- --><p>Hello</p></body></html>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element body = doc.Body();
            Comment comment = (Comment)body.ChildNode(1);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(" <table><tr><td></table> --! --- ", comment.GetData(), 
                failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            Element p = body.Child(1);
            TextNode text = (TextNode)p.ChildNode(0);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello", text.GetWholeText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestCommentEndBangCoverage() {
            String html = "<html><head></head><body><img src=foo><!-- <table><tr><td></table> --!---!>--><p>Hello</p></body></html>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element body = doc.Body();
            Comment comment = (Comment)body.ChildNode(1);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(" <table><tr><td></table> --!-", comment.GetData(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element p = body.Child(1);
            TextNode text = (TextNode)p.ChildNode(0);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello", text.GetWholeText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestPublicIdentifiersWithWhitespace() {
            String expectedOutput = "<!DOCTYPE html PUBLIC \"-//W3C//DTD HTML 4.0//EN\">";
            foreach (char q in quote) {
                foreach (char ws in whiteSpace) {
                    String[] htmls = new String[] { SharpenRuntime.JavaString.Format("<!DOCTYPE html%cPUBLIC %c-//W3C//DTD HTML 4.0//EN%c>"
                        , ws, q, q), SharpenRuntime.JavaString.Format("<!DOCTYPE html %cPUBLIC %c-//W3C//DTD HTML 4.0//EN%c>", 
                        ws, q, q), SharpenRuntime.JavaString.Format("<!DOCTYPE html PUBLIC%c%c-//W3C//DTD HTML 4.0//EN%c>", ws
                        , q, q), SharpenRuntime.JavaString.Format("<!DOCTYPE html PUBLIC %c%c-//W3C//DTD HTML 4.0//EN%c>", ws, 
                        q, q), SharpenRuntime.JavaString.Format("<!DOCTYPE html PUBLIC %c-//W3C//DTD HTML 4.0//EN%c%c>", q, q, 
                        ws), SharpenRuntime.JavaString.Format("<!DOCTYPE html PUBLIC%c-//W3C//DTD HTML 4.0//EN%c%c>", q, q, ws
                        ) };
                    foreach (String html in htmls) {
                        Document doc = Org.Jsoup.Jsoup.Parse(html);
                        SharpenRuntime.Testing.JavaAssertions.AssertEquals(expectedOutput, doc.ChildNode(0).OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                            , failure.InnerException));
                    }
                }
            }
        }

        [NUnit.Framework.Test]
        public virtual void TestSystemIdentifiersWithWhitespace() {
            String expectedOutput = "<!DOCTYPE html SYSTEM \"http://www.w3.org/TR/REC-html40/strict.dtd\">";
            foreach (char q in quote) {
                foreach (char ws in whiteSpace) {
                    String[] htmls = new String[] { SharpenRuntime.JavaString.Format("<!DOCTYPE html%cSYSTEM %chttp://www.w3.org/TR/REC-html40/strict.dtd%c>"
                        , ws, q, q), SharpenRuntime.JavaString.Format("<!DOCTYPE html %cSYSTEM %chttp://www.w3.org/TR/REC-html40/strict.dtd%c>"
                        , ws, q, q), SharpenRuntime.JavaString.Format("<!DOCTYPE html SYSTEM%c%chttp://www.w3.org/TR/REC-html40/strict.dtd%c>"
                        , ws, q, q), SharpenRuntime.JavaString.Format("<!DOCTYPE html SYSTEM %c%chttp://www.w3.org/TR/REC-html40/strict.dtd%c>"
                        , ws, q, q), SharpenRuntime.JavaString.Format("<!DOCTYPE html SYSTEM %chttp://www.w3.org/TR/REC-html40/strict.dtd%c%c>"
                        , q, q, ws), SharpenRuntime.JavaString.Format("<!DOCTYPE html SYSTEM%chttp://www.w3.org/TR/REC-html40/strict.dtd%c%c>"
                        , q, q, ws) };
                    foreach (String html in htmls) {
                        Document doc = Org.Jsoup.Jsoup.Parse(html);
                        SharpenRuntime.Testing.JavaAssertions.AssertEquals(expectedOutput, doc.ChildNode(0).OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                            , failure.InnerException));
                    }
                }
            }
        }

        [NUnit.Framework.Test]
        public virtual void TestPublicAndSystemIdentifiersWithWhitespace() {
            String expectedOutput = "<!DOCTYPE html PUBLIC \"-//W3C//DTD HTML 4.0//EN\"" + " \"http://www.w3.org/TR/REC-html40/strict.dtd\">";
            foreach (char q in quote) {
                foreach (char ws in whiteSpace) {
                    String[] htmls = new String[] { SharpenRuntime.JavaString.Format("<!DOCTYPE html PUBLIC %c-//W3C//DTD HTML 4.0//EN%c"
                         + "%c%chttp://www.w3.org/TR/REC-html40/strict.dtd%c>", q, q, ws, q, q), SharpenRuntime.JavaString.Format
                        ("<!DOCTYPE html PUBLIC %c-//W3C//DTD HTML 4.0//EN%c" + "%chttp://www.w3.org/TR/REC-html40/strict.dtd%c>"
                        , q, q, q, q) };
                    foreach (String html in htmls) {
                        Document doc = Org.Jsoup.Jsoup.Parse(html);
                        SharpenRuntime.Testing.JavaAssertions.AssertEquals(expectedOutput, doc.ChildNode(0).OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                            , failure.InnerException));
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
            String paddedSnippet = SharpenRuntime.JavaString.ValueOf(padding) + triggeringSnippet;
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
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One �Two", doc.Title(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Plaintext() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div>One<plaintext><div>Two</plaintext>\u0000no < Return");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<html><head></head><body><div>One<plaintext>&lt;div&gt;Two&lt;/plaintext&gt;�no &lt; Return</plaintext></div></body></html>"
                , TextUtil.StripNewlines(doc.Html()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NullInTag() {
            Document doc = Org.Jsoup.Jsoup.Parse("<di\u0000v>One</di\u0000v>Two");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<di�v>One</di�v>Two", doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void AttributeValUnquoted() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p name=foo&lt;bar>");
            Element p = doc.SelectFirst("p");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("foo<bar", p.Attr("name"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            doc = Org.Jsoup.Jsoup.Parse("<p foo=");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p foo></p>", doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.TestCaseSource("CustomDataEndTagsArguments")]
        public virtual void CustomDataEndTags(String input, String expected) {
            // https://github.com/jhy/jsoup/issues/2332
            TagSet tagSet = TagSet.Html();
            tagSet.ValueOf("custom-data", Org.Jsoup.Parser.Parser.NamespaceHtml).Set(Org.Jsoup.Parser.Tag.Data);
            Document doc = Org.Jsoup.Jsoup.Parse("<body>" + input, Org.Jsoup.Parser.Parser.HtmlParser().TagSet(tagSet)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(expected, TextUtil.NormalizeSpaces(doc.Body().Html()), 
                failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        private static object[][] CustomDataEndTagsArguments() {
            return new object[][] { SharpenRuntime.Testing.JavaArguments.Arguments("<custom-data>a < > b</custom-data><p>One</p>"
                , "<custom-data>a < > b</custom-data><p>One</p>"), SharpenRuntime.Testing.JavaArguments.Arguments("<custom-data></custom-x</custom-data><p>One</p>"
                , "<custom-data></custom-x</custom-data><p>One</p>"), SharpenRuntime.Testing.JavaArguments.Arguments("<custom-data>x</CUSTOM-DATA><p>One</p>"
                , "<custom-data>x</custom-data><p>One</p>") };
        }

        [NUnit.Framework.Test]
        public virtual void CustomRcdataEndTag() {
            TagSet tagSet = TagSet.Html();
            tagSet.ValueOf("custom-rcdata", Org.Jsoup.Parser.Parser.NamespaceHtml).Set(Org.Jsoup.Parser.Tag.RcData);
            Document doc = Org.Jsoup.Jsoup.Parse("<body><custom-rcdata>a < > b</custom-rcdata><p>One</p>", Org.Jsoup.Parser.Parser
                .HtmlParser().TagSet(tagSet));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<custom-rcdata>a &lt; &gt; b</custom-rcdata><p>One</p>"
                , TextUtil.NormalizeSpaces(doc.Body().Html()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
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
                SharpenRuntime.Testing.JavaAssertions.AssertEquals("p", doc.Body().Child(1).NormalName(), failure => new NUnit.Framework.AssertionException(failure.Message
                    , failure.InnerException));
                SharpenRuntime.Testing.JavaAssertions.AssertEquals("after", doc.Body().Child(1).Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                    , failure.InnerException));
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
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<custom-data><![CDATA[a < > b]]></custom-data><p>One</p><custom-rcdata>a &lt; &gt; b</custom-rcdata><p>Two</p>"
                , TextUtil.NormalizeSpaces(doc.Html()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }
    }
}
