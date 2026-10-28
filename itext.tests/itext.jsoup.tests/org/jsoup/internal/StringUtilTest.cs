/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using SharpenRuntime;

namespace Org.Jsoup.Internal {
    public class StringUtilTest {
        [NUnit.Framework.Test]
        public virtual void Join() {
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", StringUtil.Join(SharpenRuntime.JavaCollections.SingletonList
                (""), " "), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("one", StringUtil.Join(SharpenRuntime.JavaCollections.SingletonList
                ("one"), " "), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("one two three", StringUtil.Join(SharpenRuntime.JavaList.AsList
                ("one", "two", "three"), " "), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void ConcatCharacterAndString() {
            // joins the values without exposing the pooled builder lifecycle
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("_key", StringUtil.Concat('_', "key"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("_", StringUtil.Concat('_', ""), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Padding() {
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", StringUtil.Padding(0), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(" ", StringUtil.Padding(1), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("  ", StringUtil.Padding(2), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("               ", StringUtil.Padding(15), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("                              ", StringUtil.Padding(45
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            // we default to tap out at 30
            // memoization is up to 21 blocks (0 to 20 spaces) and exits early before min checks making maxPaddingWidth unused
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", StringUtil.Padding(0, -1), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("                    ", StringUtil.Padding(20, -1), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // this test escapes memoization and continues through
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("                     ", StringUtil.Padding(21, -1), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // this test escapes memoization and using unlimited length (-1) will allow requested spaces
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("                              ", StringUtil.Padding(30
                , -1), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("                                             ", StringUtil
                .Padding(45, -1), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            // we tap out at 0 for this test
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", StringUtil.Padding(0, 0), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // as memoization is escaped, setting zero for max padding will not allow any requested width
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", StringUtil.Padding(21, 0), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // we tap out at 30 for these tests making > 30 use 30
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", StringUtil.Padding(0, 30), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(" ", StringUtil.Padding(1, 30), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("  ", StringUtil.Padding(2, 30), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("               ", StringUtil.Padding(15, 30), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("                              ", StringUtil.Padding(45
                , 30), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            // max applies regardless of memoized
            NUnit.Framework.Assert.AreEqual(5, StringUtil.Padding(20, 5).Length);
        }

        [NUnit.Framework.Test]
        public virtual void PaddingInACan() {
            String[] padding = StringUtil.padding;
            NUnit.Framework.Assert.AreEqual(21, padding.Length);
            for (int i = 0; i < padding.Length; i++) {
                NUnit.Framework.Assert.AreEqual(i, padding[i].Length);
            }
        }

        [NUnit.Framework.Test]
        public virtual void IsBlank() {
            NUnit.Framework.Assert.IsTrue(StringUtil.IsBlank(null));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsBlank((String)""));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsBlank((String)"      "));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsBlank((String)"   \r\n  "));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsBlank((String)"hello"));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsBlank((String)"   hello   "));
        }

        [NUnit.Framework.Test]
        public virtual void IsNumeric() {
            NUnit.Framework.Assert.IsFalse(StringUtil.IsNumeric(null));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsNumeric(" "));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsNumeric("123 546"));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsNumeric("hello"));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsNumeric("123.334"));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsNumeric("1"));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsNumeric("1234"));
        }

        [NUnit.Framework.Test]
        public virtual void IsWhitespace() {
            NUnit.Framework.Assert.IsTrue(StringUtil.IsWhitespace('\t'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsWhitespace('\n'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsWhitespace('\r'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsWhitespace('\f'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsWhitespace(' '));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsWhitespace('\u00a0'));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsWhitespace('\u2000'));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsWhitespace('\u3000'));
        }

        [NUnit.Framework.Test]
        public virtual void NormaliseWhiteSpace() {
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(" ", StringUtil.NormaliseWhitespace("    \r \n \r\n"), 
                failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(" hello there ", StringUtil.NormaliseWhitespace("   hello   \r \n  there    \n"
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("hello", StringUtil.NormaliseWhitespace("hello"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("hello there", StringUtil.NormaliseWhitespace("hello\nthere"
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NormaliseWhiteSpaceHandlesHighSurrogates() {
            String test71540chars = "\ud869\udeb2\u304b\u309a  1";
            String test71540charsExpectedSingleWhitespace = "\ud869\udeb2\u304b\u309a 1";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(test71540charsExpectedSingleWhitespace, StringUtil.NormaliseWhitespace
                (test71540chars), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            String extractedText = Org.Jsoup.Jsoup.Parse(test71540chars).Text();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(test71540charsExpectedSingleWhitespace, extractedText, 
                failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ResolvesRelativeUrls() {
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("http://example.com/one/two?three", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com", "./one/two?three"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("http://example.com/one/two?three", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com?one", "./one/two?three"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("http://example.com/one/two?three#four", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com", "./one/two?three#four"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("https://example.com/one", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/", "https://example.com/one"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("http://example.com/one/two.html", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/two/", "../one/two.html"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("https://example2.com/one", Org.Jsoup.Internal.StringUtil.Resolve
                ("https://example.com/", "//example2.com/one"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("https://example.com:8080/one", Org.Jsoup.Internal.StringUtil.Resolve
                ("https://example.com:8080", "./one"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("https://example2.com/one", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/", "https://example2.com/one"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("https://example.com/one", Org.Jsoup.Internal.StringUtil.Resolve
                ("wrong", "https://example.com/one"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("https://example.com/one", Org.Jsoup.Internal.StringUtil.Resolve
                ("https://example.com/one", ""), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", Org.Jsoup.Internal.StringUtil.Resolve("wrong", "also wrong"
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("ftp://example.com/one", Org.Jsoup.Internal.StringUtil.Resolve
                ("ftp://example.com/two/", "../one"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("ftp://example.com/one/two.c", Org.Jsoup.Internal.StringUtil.Resolve
                ("ftp://example.com/one/", "./two.c"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("ftp://example.com/one/two.c", Org.Jsoup.Internal.StringUtil.Resolve
                ("ftp://example.com/one/", "two.c"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // examples taken from rfc3986 section 5.4.2
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("http://example.com/g", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "../../../g"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("http://example.com/g", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "../../../../g"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("http://example.com/g", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "/./g"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("http://example.com/g", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "/../g"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("http://example.com/b/c/g.", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "g."), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("http://example.com/b/c/.g", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", ".g"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("http://example.com/b/c/g..", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "g.."), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("http://example.com/b/c/..g", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "..g"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("http://example.com/b/g", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "./../g"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("http://example.com/b/c/g/", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "./g/."), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("http://example.com/b/c/g/h", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "g/./h"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("http://example.com/b/c/h", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "g/../h"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("http://example.com/b/c/g;x=1/y", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "g;x=1/./y"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("http://example.com/b/c/y", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "g;x=1/../y"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("http://example.com/b/c/g?y/./x", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "g?y/./x"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("http://example.com/b/c/g?y/../x", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "g?y/../x"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("http://example.com/b/c/g#s/./x", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "g#s/./x"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("http://example.com/b/c/g#s/../x", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "g#s/../x"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void StripsControlCharsFromUrls() {
            // should resovle to an absolute url:
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("foo:bar", Org.Jsoup.Internal.StringUtil.Resolve("\nhttps://\texample.com/"
                , "\r\nfo\to:ba\br"), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void AllowsSpaceInUrl() {
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("https://example.com/foo bar/", Org.Jsoup.Internal.StringUtil.Resolve
                ("HTTPS://example.com/example/", "../foo bar/"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void RejectsHostlessHttpUrls() {
            Uri httpBase = new Uri("http://example.com/a/b");
            Uri httpsBase = new Uri("https://example.com/a/b");
            // http:/foo resolves from the origin root, not relative to /a/.
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("http://example.com/foo", Org.Jsoup.Internal.StringUtil.Resolve
                (httpBase, "http:/foo").ToString(), failure => new NUnit.Framework.AssertionException(failure.Message, 
                failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("https://example.com/foo/bar", Org.Jsoup.Internal.StringUtil.Resolve
                (httpsBase, "https:/foo/bar").ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.Catch<UriFormatException>(() => Org.Jsoup.Internal.StringUtil.Resolve(httpBase, "https:/foo/bar"
                ));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", Org.Jsoup.Internal.StringUtil.Resolve("http://example.com/a/b"
                , "https:/foo/bar"), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", Org.Jsoup.Internal.StringUtil.Resolve("", "https:/foo/bar"
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", Org.Jsoup.Internal.StringUtil.Resolve("", "https://"
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", Org.Jsoup.Internal.StringUtil.Resolve("", "https://?query"
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("tel:867-5309", Org.Jsoup.Internal.StringUtil.Resolve(""
                , "tel:867-5309"), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("file:/tmp/example", Org.Jsoup.Internal.StringUtil.Resolve
                ("", "file:/tmp/example"), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void IdentifiesHttpSchemes() {
            NUnit.Framework.Assert.IsTrue(StringUtil.IsHttpScheme("http"));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsHttpScheme("HTTPS"));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsHttpScheme("http:"));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsHttpScheme("ftp"));
            NUnit.Framework.Assert.IsTrue(StringUtil.HasHttpScheme("http://example.com"));
            NUnit.Framework.Assert.IsTrue(StringUtil.HasHttpScheme("HTTPS:/foo"));
            NUnit.Framework.Assert.IsFalse(StringUtil.HasHttpScheme("httpx://example.com"));
            NUnit.Framework.Assert.IsFalse(StringUtil.HasHttpScheme("/relative/path"));
        }

        [NUnit.Framework.Test]
        public virtual void IsAscii() {
            NUnit.Framework.Assert.IsTrue(StringUtil.IsAscii(""));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsAscii("example.com"));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsAscii("One Two"));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsAscii("🧔"));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsAscii("测试"));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsAscii("测试.com"));
        }

        [NUnit.Framework.Test]
        public virtual void IsAsciiLetter() {
            NUnit.Framework.Assert.IsTrue(StringUtil.IsAsciiLetter('a'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsAsciiLetter('n'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsAsciiLetter('z'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsAsciiLetter('A'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsAsciiLetter('N'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsAsciiLetter('Z'));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsAsciiLetter(' '));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsAsciiLetter('-'));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsAsciiLetter('0'));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsAsciiLetter('ß'));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsAsciiLetter('Ě'));
        }

        [NUnit.Framework.Test]
        public virtual void IsDigit() {
            NUnit.Framework.Assert.IsTrue(StringUtil.IsDigit('0'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsDigit('1'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsDigit('2'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsDigit('3'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsDigit('4'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsDigit('5'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsDigit('6'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsDigit('7'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsDigit('8'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsDigit('9'));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsDigit('a'));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsDigit('A'));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsDigit('ä'));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsDigit('Ä'));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsDigit('١'));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsDigit('୳'));
        }

        [NUnit.Framework.Test]
        public virtual void IsHexDigit() {
            NUnit.Framework.Assert.IsTrue(StringUtil.IsHexDigit('0'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsHexDigit('1'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsHexDigit('2'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsHexDigit('3'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsHexDigit('4'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsHexDigit('5'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsHexDigit('6'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsHexDigit('7'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsHexDigit('8'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsHexDigit('9'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsHexDigit('a'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsHexDigit('b'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsHexDigit('c'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsHexDigit('d'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsHexDigit('e'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsHexDigit('f'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsHexDigit('A'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsHexDigit('B'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsHexDigit('C'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsHexDigit('D'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsHexDigit('E'));
            NUnit.Framework.Assert.IsTrue(StringUtil.IsHexDigit('F'));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsHexDigit('g'));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsHexDigit('G'));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsHexDigit('ä'));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsHexDigit('Ä'));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsHexDigit('١'));
            NUnit.Framework.Assert.IsFalse(StringUtil.IsHexDigit('୳'));
        }
    }
}
