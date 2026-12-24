/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.IO;
using System.Text;
using Org.Jsoup.Nodes;

namespace Org.Jsoup.Parser {
    [NUnit.Framework.Category("UnitTest")]
    public class ParserTest {
        [NUnit.Framework.Test]
        public virtual void UnescapeEntities() {
            String s = Org.Jsoup.Parser.Parser.UnescapeEntities("One &amp; Two", false);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One & Two", s, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void UnescapeEntitiesHandlesLargeInput() {
            StringBuilder longBody = new StringBuilder(500000);
            do {
                longBody.Append("SomeNonEncodedInput");
            }
            while (longBody.Length < 64 * 1024);
            String body = longBody.ToString();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(body, Org.Jsoup.Parser.Parser.UnescapeEntities(body
                , false), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void UnescapeTracksErrors() {
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.SetTrackErrors(10);
            String s = parser.Unescape("One &bogus; &amp; &gt Two", false);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One &bogus; & > Two", s, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            ParseErrorList errors = parser.GetErrors();
            NUnit.Framework.Assert.AreEqual(2, errors.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<1:6>: Invalid character reference: invalid named reference [bogus]"
                , errors[0].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<1:22>: Invalid character reference: missing semicolon on [&gt]"
                , errors[1].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            // can reuse parser; errors will be reset
            s = parser.Unescape("One &amp; &bogus; Two", false);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One & &bogus; Two", s, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(1, parser.GetErrors().Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<1:12>: Invalid character reference: invalid named reference [bogus]"
                , parser.GetErrors()[0].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestUtf8() {
            // testcase for https://github.com/jhy/jsoup/issues/1557. no repro.
            Document parsed = Org.Jsoup.Jsoup.Parse(new MemoryStream(iText.Sharpen.Runtime.JavaString.GetBytes("<p>H\u00E9llo, w\u00F6rld!"
                , Encoding.UTF8)), null, "");
            String text = parsed.SelectFirst("p").WholeText();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(text, "H\u00E9llo, w\u00F6rld!", _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestClone() {
            // Test HTML parser cloning
            Org.Jsoup.Parser.Parser htmlParser = Org.Jsoup.Parser.Parser.HtmlParser();
            Org.Jsoup.Parser.Parser htmlClone = htmlParser.Clone();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotSame(htmlParser, htmlClone, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // Ensure the tree builder instances are different
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotSame(htmlParser.GetTreeBuilder(), htmlClone.GetTreeBuilder
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            // Check that settings are cloned properly (for example, tag case settings)
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(htmlParser.Settings().PreserveTagCase(), htmlClone
                .Settings().PreserveTagCase(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, 
                _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(htmlParser.Settings().PreserveAttributeCase(), htmlClone
                .Settings().PreserveAttributeCase(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // Test XML parser cloning
            Org.Jsoup.Parser.Parser xmlParser = Org.Jsoup.Parser.Parser.XmlParser();
            Org.Jsoup.Parser.Parser xmlClone = xmlParser.Clone();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotSame(xmlParser, xmlClone, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotSame(xmlParser.GetTreeBuilder(), xmlClone.GetTreeBuilder
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(xmlParser.Settings().PreserveTagCase(), xmlClone
                .Settings().PreserveTagCase(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, 
                _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(xmlParser.Settings().PreserveAttributeCase(), xmlClone
                .Settings().PreserveAttributeCase(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestCloneCopyTagSet() {
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.TagSet().Add(new Org.Jsoup.Parser.Tag("foo"));
            parser.TagSet().OnNewTag((tag) => tag.Set(Org.Jsoup.Parser.Tag.SelfClose));
            Org.Jsoup.Parser.Parser clone = parser.Clone();
            // Ensure the tagsets are different instances
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotSame(clone.TagSet(), parser.TagSet(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // Check that cloned tagset contains same tag
            NUnit.Framework.Assert.IsNotNull(clone.TagSet().Get("foo", Org.Jsoup.Parser.Parser.NamespaceHtml));
            // Ensure onNewTag customizers are retained
            Org.Jsoup.Parser.Tag custom = clone.TagSet().ValueOf("qux", Org.Jsoup.Parser.Parser.NamespaceHtml);
            NUnit.Framework.Assert.IsTrue(custom.IsSelfClosing());
            // Check that cloned tagset does not observe modifications made to the original
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(clone.TagSet().Get("bar", Org.Jsoup.Parser.Parser.
                NamespaceHtml), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            parser.TagSet().Add(new Org.Jsoup.Parser.Tag("bar"));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(clone.TagSet().Get("bar", Org.Jsoup.Parser.Parser.
                NamespaceHtml), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }
    }
}
