/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.IO;
using System.Text;
using Org.Jsoup.Nodes;

namespace Org.Jsoup.Parser {
    public class ParserTest {
        [NUnit.Framework.Test]
        public virtual void UnescapeEntities() {
            String s = Org.Jsoup.Parser.Parser.UnescapeEntities("One &amp; Two", false);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One & Two", s, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void UnescapeEntitiesHandlesLargeInput() {
            StringBuilder longBody = new StringBuilder(500000);
            do {
                longBody.Append("SomeNonEncodedInput");
            }
            while (longBody.Length < 64 * 1024);
            String body = longBody.ToString();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(body, Org.Jsoup.Parser.Parser.UnescapeEntities(body, false
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void UnescapeTracksErrors() {
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.SetTrackErrors(10);
            String s = parser.Unescape("One &bogus; &amp; &gt Two", false);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One &bogus; & > Two", s, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            ParseErrorList errors = parser.GetErrors();
            NUnit.Framework.Assert.AreEqual(2, errors.Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<1:6>: Invalid character reference: invalid named reference [bogus]"
                , errors[0].ToString(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<1:22>: Invalid character reference: missing semicolon on [&gt]"
                , errors[1].ToString(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            // can reuse parser; errors will be reset
            s = parser.Unescape("One &amp; &bogus; Two", false);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One & &bogus; Two", s, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual(1, parser.GetErrors().Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<1:12>: Invalid character reference: invalid named reference [bogus]"
                , parser.GetErrors()[0].ToString(), failure => new NUnit.Framework.AssertionException(failure.Message, 
                failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestUtf8() {
            // testcase for https://github.com/jhy/jsoup/issues/1557. no repro.
            Document parsed = Org.Jsoup.Jsoup.Parse(new MemoryStream(SharpenRuntime.JavaString.GetBytes("<p>H\u00E9llo, w\u00F6rld!"
                , Encoding.UTF8)), null, "");
            String text = parsed.SelectFirst("p").WholeText();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(text, "H\u00E9llo, w\u00F6rld!", failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestClone() {
            // Test HTML parser cloning
            Org.Jsoup.Parser.Parser htmlParser = Org.Jsoup.Parser.Parser.HtmlParser();
            Org.Jsoup.Parser.Parser htmlClone = htmlParser.Clone();
            SharpenRuntime.Testing.JavaAssertions.AssertNotSame(htmlParser, htmlClone, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // Ensure the tree builder instances are different
            SharpenRuntime.Testing.JavaAssertions.AssertNotSame(htmlParser.GetTreeBuilder(), htmlClone.GetTreeBuilder(
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            // Check that settings are cloned properly (for example, tag case settings)
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(htmlParser.Settings().PreserveTagCase(), htmlClone.Settings
                ().PreserveTagCase(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(htmlParser.Settings().PreserveAttributeCase(), htmlClone
                .Settings().PreserveAttributeCase(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // Test XML parser cloning
            Org.Jsoup.Parser.Parser xmlParser = Org.Jsoup.Parser.Parser.XmlParser();
            Org.Jsoup.Parser.Parser xmlClone = xmlParser.Clone();
            SharpenRuntime.Testing.JavaAssertions.AssertNotSame(xmlParser, xmlClone, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertNotSame(xmlParser.GetTreeBuilder(), xmlClone.GetTreeBuilder(), 
                failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(xmlParser.Settings().PreserveTagCase(), xmlClone.Settings
                ().PreserveTagCase(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(xmlParser.Settings().PreserveAttributeCase(), xmlClone.
                Settings().PreserveAttributeCase(), failure => new NUnit.Framework.AssertionException(failure.Message, 
                failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestCloneCopyTagSet() {
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.TagSet().Add(new Org.Jsoup.Parser.Tag("foo"));
            parser.TagSet().OnNewTag((tag) => tag.Set(Org.Jsoup.Parser.Tag.SelfClose));
            Org.Jsoup.Parser.Parser clone = parser.Clone();
            // Ensure the tagsets are different instances
            SharpenRuntime.Testing.JavaAssertions.AssertNotSame(clone.TagSet(), parser.TagSet(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // Check that cloned tagset contains same tag
            NUnit.Framework.Assert.IsNotNull(clone.TagSet().Get("foo", Org.Jsoup.Parser.Parser.NamespaceHtml));
            // Ensure onNewTag customizers are retained
            Org.Jsoup.Parser.Tag custom = clone.TagSet().ValueOf("qux", Org.Jsoup.Parser.Parser.NamespaceHtml);
            NUnit.Framework.Assert.IsTrue(custom.IsSelfClosing());
            // Check that cloned tagset does not observe modifications made to the original
            SharpenRuntime.Testing.JavaAssertions.AssertNull(clone.TagSet().Get("bar", Org.Jsoup.Parser.Parser.NamespaceHtml
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            parser.TagSet().Add(new Org.Jsoup.Parser.Tag("bar"));
            SharpenRuntime.Testing.JavaAssertions.AssertNull(clone.TagSet().Get("bar", Org.Jsoup.Parser.Parser.NamespaceHtml
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }
    }
}
