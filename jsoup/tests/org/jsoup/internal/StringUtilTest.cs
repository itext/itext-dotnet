/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Internal {
    [NUnit.Framework.Category("UnitTest")]
    public class StringUtilTest {
        [NUnit.Framework.Test]
        public virtual void Join() {
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", StringUtil.Join(iText.Sharpen.Runtime.JavaCollections.SingletonList
                (""), " "), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("one", StringUtil.Join(iText.Sharpen.Runtime.JavaCollections.SingletonList
                ("one"), " "), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("one two three", StringUtil.Join(iText.Sharpen.Runtime.JavaList.AsList
                ("one", "two", "three"), " "), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, 
                _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ConcatCharacterAndString() {
            // joins the values without exposing the pooled builder lifecycle
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("_key", StringUtil.Concat('_', "key"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("_", StringUtil.Concat('_', ""), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Padding() {
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", StringUtil.Padding(0), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" ", StringUtil.Padding(1), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("  ", StringUtil.Padding(2), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("               ", StringUtil.Padding(15), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("                              ", StringUtil.Padding
                (45), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            // we default to tap out at 30
            // memoization is up to 21 blocks (0 to 20 spaces) and exits early before min checks making maxPaddingWidth unused
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", StringUtil.Padding(0, -1), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("                    ", StringUtil.Padding(20, -
                1), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            // this test escapes memoization and continues through
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("                     ", StringUtil.Padding(21, 
                -1), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            // this test escapes memoization and using unlimited length (-1) will allow requested spaces
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("                              ", StringUtil.Padding
                (30, -1), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("                                             ", 
                StringUtil.Padding(45, -1), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            // we tap out at 0 for this test
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", StringUtil.Padding(0, 0), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // as memoization is escaped, setting zero for max padding will not allow any requested width
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", StringUtil.Padding(21, 0), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // we tap out at 30 for these tests making > 30 use 30
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", StringUtil.Padding(0, 30), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" ", StringUtil.Padding(1, 30), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("  ", StringUtil.Padding(2, 30), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("               ", StringUtil.Padding(15, 30), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("                              ", StringUtil.Padding
                (45, 30), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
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
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" ", StringUtil.NormaliseWhitespace("    \r \n \r\n"
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" hello there ", StringUtil.NormaliseWhitespace(
                "   hello   \r \n  there    \n"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("hello", StringUtil.NormaliseWhitespace("hello")
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("hello there", StringUtil.NormaliseWhitespace("hello\nthere"
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NormaliseWhiteSpaceHandlesHighSurrogates() {
            String test71540chars = "\ud869\udeb2\u304b\u309a  1";
            String test71540charsExpectedSingleWhitespace = "\ud869\udeb2\u304b\u309a 1";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(test71540charsExpectedSingleWhitespace, StringUtil.NormaliseWhitespace
                (test71540chars), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            String extractedText = Org.Jsoup.Jsoup.Parse(test71540chars).Text();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(test71540charsExpectedSingleWhitespace, extractedText
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ResolvesRelativeUrls() {
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/one/two?three", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com", "./one/two?three"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/one/two?three", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com?one", "./one/two?three"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/one/two?three#four", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com", "./one/two?three#four"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("https://example.com/one", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/", "https://example.com/one"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/one/two.html", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/two/", "../one/two.html"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("https://example2.com/one", Org.Jsoup.Internal.StringUtil.Resolve
                ("https://example.com/", "//example2.com/one"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("https://example.com:8080/one", Org.Jsoup.Internal.StringUtil.Resolve
                ("https://example.com:8080", "./one"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("https://example2.com/one", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/", "https://example2.com/one"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("https://example.com/one", Org.Jsoup.Internal.StringUtil.Resolve
                ("wrong", "https://example.com/one"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("https://example.com/one", Org.Jsoup.Internal.StringUtil.Resolve
                ("https://example.com/one", ""), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", Org.Jsoup.Internal.StringUtil.Resolve("wrong"
                , "also wrong"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("ftp://example.com/one", Org.Jsoup.Internal.StringUtil.Resolve
                ("ftp://example.com/two/", "../one"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("ftp://example.com/one/two.c", Org.Jsoup.Internal.StringUtil.Resolve
                ("ftp://example.com/one/", "./two.c"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("ftp://example.com/one/two.c", Org.Jsoup.Internal.StringUtil.Resolve
                ("ftp://example.com/one/", "two.c"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // examples taken from rfc3986 section 5.4.2
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/g", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "../../../g"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/g", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "../../../../g"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/g", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "/./g"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/g", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "/../g"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/b/c/g.", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "g."), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/b/c/.g", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", ".g"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/b/c/g..", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "g.."), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/b/c/..g", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "..g"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/b/g", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "./../g"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/b/c/g/", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "./g/."), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/b/c/g/h", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "g/./h"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/b/c/h", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "g/../h"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/b/c/g;x=1/y", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "g;x=1/./y"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/b/c/y", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "g;x=1/../y"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/b/c/g?y/./x", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "g?y/./x"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/b/c/g?y/../x", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "g?y/../x"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/b/c/g#s/./x", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "g#s/./x"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/b/c/g#s/../x", Org.Jsoup.Internal.StringUtil.Resolve
                ("http://example.com/b/c/d;p?q", "g#s/../x"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void StripsControlCharsFromUrls() {
            // should resovle to an absolute url:
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("foo:bar", Org.Jsoup.Internal.StringUtil.Resolve
                ("\nhttps://\texample.com/", "\r\nfo\to:ba\br"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void AllowsSpaceInUrl() {
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("https://example.com/foo bar/", Org.Jsoup.Internal.StringUtil.Resolve
                ("HTTPS://example.com/example/", "../foo bar/"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void RejectsHostlessHttpUrls() {
            Uri httpBase = new Uri("http://example.com/a/b");
            Uri httpsBase = new Uri("https://example.com/a/b");
            // http:/foo resolves from the origin root, not relative to /a/.
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/foo", Org.Jsoup.Internal.StringUtil.Resolve
                (httpBase, "http:/foo").ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("https://example.com/foo/bar", Org.Jsoup.Internal.StringUtil.Resolve
                (httpsBase, "https:/foo/bar").ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.Catch<UriFormatException>(() => Org.Jsoup.Internal.StringUtil.Resolve(httpBase, "https:/foo/bar"
                ));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", Org.Jsoup.Internal.StringUtil.Resolve("http://example.com/a/b"
                , "https:/foo/bar"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", Org.Jsoup.Internal.StringUtil.Resolve("", "https:/foo/bar"
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", Org.Jsoup.Internal.StringUtil.Resolve("", "https://"
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", Org.Jsoup.Internal.StringUtil.Resolve("", "https://?query"
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("tel:867-5309", Org.Jsoup.Internal.StringUtil.Resolve
                ("", "tel:867-5309"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("file:/tmp/example", Org.Jsoup.Internal.StringUtil.Resolve
                ("", "file:/tmp/example"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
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
