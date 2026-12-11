/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using System.Linq;
using Org.Jsoup.Nodes;

namespace Org.Jsoup.Parser {
    /// <summary>Token queue tests.</summary>
    [NUnit.Framework.Category("UnitTest")]
    public class TokenQueueTest {
        [NUnit.Framework.Test]
        public virtual void ChompBalanced() {
            TokenQueue tq = new TokenQueue(":contains(one (two) three) four");
            String pre = tq.ConsumeTo("(");
            String guts = tq.ChompBalanced('(', ')');
            String remainder = tq.Remainder();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":contains", pre, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("one (two) three", guts, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" four", remainder, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ChompEscapedBalanced() {
            TokenQueue tq = new TokenQueue(":contains(one (two) \\( \\) \\) three) four");
            String pre = tq.ConsumeTo("(");
            String guts = tq.ChompBalanced('(', ')');
            String remainder = tq.Remainder();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":contains", pre, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("one (two) \\( \\) \\) three", guts, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("one (two) ( ) ) three", TokenQueue.Unescape(guts
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" four", remainder, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ChompBalancedMatchesAsMuchAsPossible() {
            TokenQueue tq = new TokenQueue("unbalanced(something(or another)) else");
            tq.ConsumeTo("(");
            String match = tq.ChompBalanced('(', ')');
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("something(or another)", match, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Unescape() {
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("one ( ) \\", TokenQueue.Unescape("one \\( \\) \\\\"
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Unescape_2() {
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("\\&", TokenQueue.Unescape("\\\\\\&"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.TestCaseSource("EscapeCssIdentifier_WebPlatformTestParameters")]
        [NUnit.Framework.TestCaseSource("EscapeCssIdentifier_additionalParameters")]
        public virtual void EscapeCssIdentifier(String expected, String input) {
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expected, TokenQueue.EscapeCssIdentifier(input), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        // https://github.com/web-platform-tests/wpt/blob/328fa1c67bf5dfa6f24571d4c41dd10224b6d247/css/cssom/escape.html
        private static IEnumerable<object[]> EscapeCssIdentifier_WebPlatformTestParameters() {
            return iText.Sharpen.Runtime.JavaStreams.Of(iText.Sharpen.Runtime.Testing.JavaArguments.Of("", ""), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                (
                        // Null bytes
                        "\uFFFD", "\u0000"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("a\uFFFD", "a\u0000"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("\uFFFDb", "\u0000b"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("a\uFFFDb", "a\u0000b"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                (
                        // Replacement character
                        "\uFFFD", "\uFFFD"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("a\uFFFD", "a\uFFFD"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("\uFFFDb", "\uFFFDb"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("a\uFFFDb", "a\uFFFDb"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                (
                        // Number prefix
                        "\\30 a", "0a"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("\\31 a", "1a"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("\\32 a", "2a"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("\\33 a", "3a"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("\\34 a", "4a"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("\\35 a", "5a"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("\\36 a", "6a"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("\\37 a", "7a"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("\\38 a", "8a"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("\\39 a", "9a"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                (
                        // Letter number prefix
                        "a0b", "a0b"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("a1b", "a1b"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("a2b", "a2b"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("a3b", "a3b"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("a4b", "a4b"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("a5b", "a5b"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("a6b", "a6b"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("a7b", "a7b"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("a8b", "a8b"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("a9b", "a9b"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                (
                        // Dash number prefix
                        "-\\30 a", "-0a"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("-\\31 a", "-1a"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("-\\32 a", "-2a"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("-\\33 a", "-3a"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("-\\34 a", "-4a"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("-\\35 a", "-5a"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("-\\36 a", "-6a"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("-\\37 a", "-7a"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("-\\38 a", "-8a"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("-\\39 a", "-9a"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                (
                        // Double dash prefix
                        "--a", "--a"), iText.Sharpen.Runtime.Testing.JavaArguments.Of(
                        // Various tests
                        "\\1 \\2 \\1e \\1f ", "\u0001\u0002\u001E\u001F"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("\u0080\u002D\u005F\u00A9"
                , "\u0080\u002D\u005F\u00A9"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("\\7f \u0080\u0081\u0082\u0083\u0084\u0085\u0086\u0087\u0088\u0089\u008A\u008B\u008C\u008D\u008E\u008F\u0090\u0091\u0092\u0093\u0094\u0095\u0096\u0097\u0098\u0099\u009A\u009B\u009C\u009D\u009E\u009F"
                , "\u007F\u0080\u0081\u0082\u0083\u0084\u0085\u0086\u0087\u0088\u0089\u008A\u008B\u008C\u008D\u008E\u008F\u0090\u0091\u0092\u0093\u0094\u0095\u0096\u0097\u0098\u0099\u009A\u009B\u009C\u009D\u009E\u009F"
                ), iText.Sharpen.Runtime.Testing.JavaArguments.Of("\u00A0\u00A1\u00A2", "\u00A0\u00A1\u00A2"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("a0123456789b", "a0123456789b"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("abcdefghijklmnopqrstuvwxyz"
                , "abcdefghijklmnopqrstuvwxyz"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("ABCDEFGHIJKLMNOPQRSTUVWXYZ"
                , "ABCDEFGHIJKLMNOPQRSTUVWXYZ"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("hello\\\\world", "hello\\world"
                ), iText.Sharpen.Runtime.Testing.JavaArguments.Of(
                        // Backslashes get backslash-escaped
                        "hello\u1234world", "hello\u1234world"), iText.Sharpen.Runtime.Testing.JavaArguments.Of(
                        // Code points greater than U+0080 are preserved
                        "\\-", "-"), iText.Sharpen.Runtime.Testing.JavaArguments.Of(
                        // CSS.escape: Single dash escaped
                        "\\ \\!xy", "\u0020\u0021\u0078\u0079"), iText.Sharpen.Runtime.Testing.JavaArguments.Of(
                        // astral symbol (U+1D306 TETRAGRAM FOR CENTRE)
                        "\uD834\uDF06", "\uD834\uDF06"), iText.Sharpen.Runtime.Testing.JavaArguments.Of(
                        // lone surrogates
                        "\uDF06", "\uDF06"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("\uD834", "\uD834"));
        }

        private static IEnumerable<object[]> EscapeCssIdentifier_additionalParameters() {
            return iText.Sharpen.Runtime.JavaStreams.Of(iText.Sharpen.Runtime.Testing.JavaArguments.Of("one\\#two\\.three\\/four\\\\five"
                , "one#two.three/four\\five"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("-a", "-a"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("--", "--"));
        }

        [NUnit.Framework.Test]
        public virtual void TestNestedQuotes() {
            ValidateNestedQuotes("<html><body><a id=\"identifier\" onclick=\"func('arg')\" /></body></html>", "a[onclick*=\"('arg\"]"
                );
            ValidateNestedQuotes("<html><body><a id=\"identifier\" onclick=func('arg') /></body></html>", "a[onclick*=\"('arg\"]"
                );
            ValidateNestedQuotes("<html><body><a id=\"identifier\" onclick='func(\"arg\")' /></body></html>", "a[onclick*='(\"arg']"
                );
            ValidateNestedQuotes("<html><body><a id=\"identifier\" onclick=func(\"arg\") /></body></html>", "a[onclick*='(\"arg']"
                );
        }

        private static void ValidateNestedQuotes(String html, String selector) {
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#identifier", Org.Jsoup.Jsoup.Parse(html).Select
                (selector).First().CssSelector(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ChompBalancedThrowIllegalArgumentException() {
            try {
                TokenQueue tq = new TokenQueue("unbalanced(something(or another)) else");
                tq.ConsumeTo("(");
                tq.ChompBalanced('(', '+');
                iText.Sharpen.Runtime.Testing.JavaAssertions.Fail<Object>("should have thrown IllegalArgumentException", _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
            }
            catch (ArgumentException expected) {
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Did not find balanced marker at 'something(or another)) else'"
                    , expected.Message, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                    );
            }
        }

        [NUnit.Framework.Test]
        public virtual void TestQuotedPattern() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div>\\) foo1</div><div>( foo2</div><div>1) foo3</div>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("\\) foo1", doc.Select("div:matches(" + System.Text.RegularExpressions.Regex.Escape
                ("\\)") + ")")[0].ChildNode(0).ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("( foo2", doc.Select("div:matches(" + System.Text.RegularExpressions.Regex.Escape
                ("(") + ")")[0].ChildNode(0).ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1) foo3", doc.Select("div:matches(" + System.Text.RegularExpressions.Regex.Escape
                ("1)") + ")")[0].ChildNode(0).ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ConsumeEscapedTag() {
            TokenQueue q = new TokenQueue("p\\\\p p\\.p p\\:p p\\!p");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("p\\p", q.ConsumeElementSelector(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsTrue(q.ConsumeWhitespace());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("p.p", q.ConsumeElementSelector(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsTrue(q.ConsumeWhitespace());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("p:p", q.ConsumeElementSelector(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsTrue(q.ConsumeWhitespace());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("p!p", q.ConsumeElementSelector(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsTrue(q.IsEmpty());
        }

        [NUnit.Framework.Test]
        public virtual void ConsumeEscapedId() {
            TokenQueue q = new TokenQueue("i\\.d i\\\\d");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("i.d", q.ConsumeCssIdentifier(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsTrue(q.ConsumeWhitespace());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("i\\d", q.ConsumeCssIdentifier(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsTrue(q.IsEmpty());
        }

        [NUnit.Framework.Test]
        public virtual void EscapeAtEof() {
            TokenQueue q = new TokenQueue("Foo\\");
            String s = q.ConsumeElementSelector();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Foo", s, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        // no escape, no eof. Just straight up Foo.
        [NUnit.Framework.TestCaseSource("CssIdentifiers")]
        [NUnit.Framework.TestCaseSource("CssAdditionalIdentifiers")]
        public virtual void ConsumeCssIdentifier_WebPlatformTests(String expected, String cssIdentifier) {
            AssertParsedCssIdentifierEquals(expected, cssIdentifier);
        }

        private static IEnumerable<object[]> CssIdentifiers() {
            return iText.Sharpen.Runtime.JavaStreams.Of(iText.Sharpen.Runtime.Testing.JavaArguments.Of(
                        // https://github.com/web-platform-tests/wpt/blob/36036fb5212a3fc15fc5750cecb1923ba4071668/dom/nodes/ParentNode-querySelector-escapes.html
                        
                        // - escape hex digit
                        "0nextIsWhiteSpace", "\\30 nextIsWhiteSpace"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("0nextIsNotHexLetters"
                , "\\30nextIsNotHexLetters"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("0connectHexMoreThan6Hex"
                , "\\000030connectHexMoreThan6Hex"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("0spaceMoreThan6Hex"
                , "\\000030 spaceMoreThan6Hex"), iText.Sharpen.Runtime.Testing.JavaArguments.Of(
                        // - hex digit special replacement
                        
                        // 1. zero points
                        "zero\uFFFD", "zero\\0"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("zero\uFFFD", "zero\\000000"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                (
                        // 2. surrogate points
                        "\uFFFDsurrogateFirst", "\\d83d surrogateFirst"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("surrogateSecond\uFFFd"
                , "surrogateSecond\\dd11"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("surrogatePair\uFFFD\uFFFD"
                , "surrogatePair\\d83d\\dd11"), iText.Sharpen.Runtime.Testing.JavaArguments.Of(
                        // 3. out of range points
                        "outOfRange\uFFFD", "outOfRange\\110000"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("outOfRange\uFFFD"
                , "outOfRange\\110030"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("outOfRange\uFFFD", "outOfRange\\555555"
                ), iText.Sharpen.Runtime.Testing.JavaArguments.Of("outOfRange\uFFFD", "outOfRange\\ffffff"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                (
                        // - escape anything else
                        ".comma", "\\.comma"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("-minus", "\\-minus"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("g", "\\g"), iText.Sharpen.Runtime.Testing.JavaArguments.Of(
                        // non edge cases
                        "aBMPRegular", "\\61 BMPRegular"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("\uD83D\uDD11nonBMP", "\\1f511 nonBMP"
                ), iText.Sharpen.Runtime.Testing.JavaArguments.Of("00continueEscapes", "\\30\\30 continueEscapes"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("00continueEscapes", "\\30 \\30 continueEscapes"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("continueEscapes00"
                , "continueEscapes\\30 \\30 "), iText.Sharpen.Runtime.Testing.JavaArguments.Of("continueEscapes00", "continueEscapes\\30 \\30"
                ), iText.Sharpen.Runtime.Testing.JavaArguments.Of("continueEscapes00", "continueEscapes\\30\\30 "), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("continueEscapes00", "continueEscapes\\30\\30"), iText.Sharpen.Runtime.Testing.JavaArguments.Of(
                        // ident tests case from CSS tests of chromium source: https://goo.gl/3Cxdov
                        "hello", "hel\\6Co"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("&B", "\\26 B"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("hello", "hel\\6C o"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("spaces", "spac\\65\r\ns"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("spaces", "sp\\61\tc\\65\fs"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("test\uD799", "test\\D799"
                ), iText.Sharpen.Runtime.Testing.JavaArguments.Of("\uE000", "\\E000"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("test", "te\\s\\t"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("spaces in\tident", "spaces\\ in\\\tident"
                ), iText.Sharpen.Runtime.Testing.JavaArguments.Of(".,:!", "\\.\\,\\:\\!"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("null\uFFFD", "null\\0"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("null\uFFFD", "null\\0000"), 
                iText.Sharpen.Runtime.Testing.JavaArguments.Of("large\uFFFD", "large\\110000"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("large\uFFFD", "large\\23456a"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("surrogate\uFFFD", "surrogate\\D800"
                ), iText.Sharpen.Runtime.Testing.JavaArguments.Of("surrogate\uFFFD", "surrogate\\0DBAC"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("\uFFFDsurrogate", "\\00DFFFsurrogate"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("\uDBFF\uDFFF"
                , "\\10fFfF"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("\uDBFF\uDFFF0", "\\10fFfF0"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("\uDBC0\uDC0000", "\\10000000"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("eof\uFFFD", "eof\\")
                , iText.Sharpen.Runtime.Testing.JavaArguments.Of("simple-ident", "simple-ident"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("testing123", "testing123"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("_underscore", "_underscore"
                ), iText.Sharpen.Runtime.Testing.JavaArguments.Of("-text", "-text"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("-m", "-\\6d"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("--abc", "--abc"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("--", "--"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("--11", "--11"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("---", "---"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("\u2003", "\u2003"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("\u00A0", "\u00A0"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("\u1234", "\u1234"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("\uD808\uDF45", "\uD808\uDF45"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("\uFFFD", "\u0000"), 
                iText.Sharpen.Runtime.Testing.JavaArguments.Of("ab\uFFFDc", "ab\u0000c"));
        }

        private static IEnumerable<object[]> CssAdditionalIdentifiers() {
            return iText.Sharpen.Runtime.JavaStreams.Of(iText.Sharpen.Runtime.Testing.JavaArguments.Of("1st", "\\31\r\nst"
                ), iText.Sharpen.Runtime.Testing.JavaArguments.Of("1", "\\31\r"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("1a", "\\31\ra"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("1", "\\031"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("1", "\\0031"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("1", "\\00031"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("1", "\\000031"), iText.Sharpen.Runtime.Testing.JavaArguments.Of("1", "\\000031"), iText.Sharpen.Runtime.Testing.JavaArguments.Of
                ("a", "a\\\nb"));
        }

        [NUnit.Framework.Test]
        public virtual void ConsumeCssIdentifierWithEmptyInput() {
            TokenQueue emptyQueue = new TokenQueue("");
            Exception exception = NUnit.Framework.Assert.Catch<ArgumentException>(() => emptyQueue.ConsumeCssIdentifier
                ());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("CSS identifier expected, but end of input found"
                , exception.Message, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        // Some of jsoup's tests depend on this behavior
        [NUnit.Framework.Test]
        public virtual void ConsumeCssIdentifier_invalidButSupportedForBackwardsCompatibility() {
            AssertParsedCssIdentifierEquals("1", "1");
            AssertParsedCssIdentifierEquals("-", "-");
            AssertParsedCssIdentifierEquals("-1", "-1");
        }

        private static String ParseCssIdentifier(String text) {
            TokenQueue q = new TokenQueue(text);
            return q.ConsumeCssIdentifier();
        }

        private void AssertParsedCssIdentifierEquals(String expected, String cssIdentifier) {
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expected, ParseCssIdentifier(cssIdentifier), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }
    }
}
