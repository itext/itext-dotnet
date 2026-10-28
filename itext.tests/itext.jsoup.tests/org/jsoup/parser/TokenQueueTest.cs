/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using System.Linq;
using Org.Jsoup.Nodes;

namespace Org.Jsoup.Parser {
    /// <summary>Token queue tests.</summary>
    public class TokenQueueTest {
        [NUnit.Framework.Test]
        public virtual void ChompBalanced() {
            TokenQueue tq = new TokenQueue(":contains(one (two) three) four");
            String pre = tq.ConsumeTo("(");
            String guts = tq.ChompBalanced('(', ')');
            String remainder = tq.Remainder();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(":contains", pre, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("one (two) three", guts, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(" four", remainder, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ChompEscapedBalanced() {
            TokenQueue tq = new TokenQueue(":contains(one (two) \\( \\) \\) three) four");
            String pre = tq.ConsumeTo("(");
            String guts = tq.ChompBalanced('(', ')');
            String remainder = tq.Remainder();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(":contains", pre, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("one (two) \\( \\) \\) three", guts, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("one (two) ( ) ) three", TokenQueue.Unescape(guts), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(" four", remainder, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ChompBalancedMatchesAsMuchAsPossible() {
            TokenQueue tq = new TokenQueue("unbalanced(something(or another)) else");
            tq.ConsumeTo("(");
            String match = tq.ChompBalanced('(', ')');
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("something(or another)", match, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Unescape() {
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("one ( ) \\", TokenQueue.Unescape("one \\( \\) \\\\"), 
                failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Unescape_2() {
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("\\&", TokenQueue.Unescape("\\\\\\&"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.TestCaseSource("EscapeCssIdentifier_WebPlatformTestParameters")]
        [NUnit.Framework.TestCaseSource("EscapeCssIdentifier_additionalParameters")]
        public virtual void EscapeCssIdentifier(String expected, String input) {
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(expected, TokenQueue.EscapeCssIdentifier(input), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        // https://github.com/web-platform-tests/wpt/blob/328fa1c67bf5dfa6f24571d4c41dd10224b6d247/css/cssom/escape.html
        private static IEnumerable<object[]> EscapeCssIdentifier_WebPlatformTestParameters() {
            return SharpenRuntime.JavaStreams.Of(SharpenRuntime.Testing.JavaArguments.Of("", ""), SharpenRuntime.Testing.JavaArguments.Of
                (
                        // Null bytes
                        "\uFFFD", "\u0000"), SharpenRuntime.Testing.JavaArguments.Of("a\uFFFD", "a\u0000"), SharpenRuntime.Testing.JavaArguments.Of
                ("\uFFFDb", "\u0000b"), SharpenRuntime.Testing.JavaArguments.Of("a\uFFFDb", "a\u0000b"), SharpenRuntime.Testing.JavaArguments.Of
                (
                        // Replacement character
                        "\uFFFD", "\uFFFD"), SharpenRuntime.Testing.JavaArguments.Of("a\uFFFD", "a\uFFFD"), SharpenRuntime.Testing.JavaArguments.Of
                ("\uFFFDb", "\uFFFDb"), SharpenRuntime.Testing.JavaArguments.Of("a\uFFFDb", "a\uFFFDb"), SharpenRuntime.Testing.JavaArguments.Of
                (
                        // Number prefix
                        "\\30 a", "0a"), SharpenRuntime.Testing.JavaArguments.Of("\\31 a", "1a"), SharpenRuntime.Testing.JavaArguments.Of
                ("\\32 a", "2a"), SharpenRuntime.Testing.JavaArguments.Of("\\33 a", "3a"), SharpenRuntime.Testing.JavaArguments.Of
                ("\\34 a", "4a"), SharpenRuntime.Testing.JavaArguments.Of("\\35 a", "5a"), SharpenRuntime.Testing.JavaArguments.Of
                ("\\36 a", "6a"), SharpenRuntime.Testing.JavaArguments.Of("\\37 a", "7a"), SharpenRuntime.Testing.JavaArguments.Of
                ("\\38 a", "8a"), SharpenRuntime.Testing.JavaArguments.Of("\\39 a", "9a"), SharpenRuntime.Testing.JavaArguments.Of
                (
                        // Letter number prefix
                        "a0b", "a0b"), SharpenRuntime.Testing.JavaArguments.Of("a1b", "a1b"), SharpenRuntime.Testing.JavaArguments.Of
                ("a2b", "a2b"), SharpenRuntime.Testing.JavaArguments.Of("a3b", "a3b"), SharpenRuntime.Testing.JavaArguments.Of
                ("a4b", "a4b"), SharpenRuntime.Testing.JavaArguments.Of("a5b", "a5b"), SharpenRuntime.Testing.JavaArguments.Of
                ("a6b", "a6b"), SharpenRuntime.Testing.JavaArguments.Of("a7b", "a7b"), SharpenRuntime.Testing.JavaArguments.Of
                ("a8b", "a8b"), SharpenRuntime.Testing.JavaArguments.Of("a9b", "a9b"), SharpenRuntime.Testing.JavaArguments.Of
                (
                        // Dash number prefix
                        "-\\30 a", "-0a"), SharpenRuntime.Testing.JavaArguments.Of("-\\31 a", "-1a"), SharpenRuntime.Testing.JavaArguments.Of
                ("-\\32 a", "-2a"), SharpenRuntime.Testing.JavaArguments.Of("-\\33 a", "-3a"), SharpenRuntime.Testing.JavaArguments.Of
                ("-\\34 a", "-4a"), SharpenRuntime.Testing.JavaArguments.Of("-\\35 a", "-5a"), SharpenRuntime.Testing.JavaArguments.Of
                ("-\\36 a", "-6a"), SharpenRuntime.Testing.JavaArguments.Of("-\\37 a", "-7a"), SharpenRuntime.Testing.JavaArguments.Of
                ("-\\38 a", "-8a"), SharpenRuntime.Testing.JavaArguments.Of("-\\39 a", "-9a"), SharpenRuntime.Testing.JavaArguments.Of
                (
                        // Double dash prefix
                        "--a", "--a"), SharpenRuntime.Testing.JavaArguments.Of(
                        // Various tests
                        "\\1 \\2 \\1e \\1f ", "\u0001\u0002\u001E\u001F"), SharpenRuntime.Testing.JavaArguments.Of("\u0080\u002D\u005F\u00A9"
                , "\u0080\u002D\u005F\u00A9"), SharpenRuntime.Testing.JavaArguments.Of("\\7f \u0080\u0081\u0082\u0083\u0084\u0085\u0086\u0087\u0088\u0089\u008A\u008B\u008C\u008D\u008E\u008F\u0090\u0091\u0092\u0093\u0094\u0095\u0096\u0097\u0098\u0099\u009A\u009B\u009C\u009D\u009E\u009F"
                , "\u007F\u0080\u0081\u0082\u0083\u0084\u0085\u0086\u0087\u0088\u0089\u008A\u008B\u008C\u008D\u008E\u008F\u0090\u0091\u0092\u0093\u0094\u0095\u0096\u0097\u0098\u0099\u009A\u009B\u009C\u009D\u009E\u009F"
                ), SharpenRuntime.Testing.JavaArguments.Of("\u00A0\u00A1\u00A2", "\u00A0\u00A1\u00A2"), SharpenRuntime.Testing.JavaArguments.Of
                ("a0123456789b", "a0123456789b"), SharpenRuntime.Testing.JavaArguments.Of("abcdefghijklmnopqrstuvwxyz"
                , "abcdefghijklmnopqrstuvwxyz"), SharpenRuntime.Testing.JavaArguments.Of("ABCDEFGHIJKLMNOPQRSTUVWXYZ", 
                "ABCDEFGHIJKLMNOPQRSTUVWXYZ"), SharpenRuntime.Testing.JavaArguments.Of("hello\\\\world", "hello\\world"
                ), SharpenRuntime.Testing.JavaArguments.Of(
                        // Backslashes get backslash-escaped
                        "hello\u1234world", "hello\u1234world"), SharpenRuntime.Testing.JavaArguments.Of(
                        // Code points greater than U+0080 are preserved
                        "\\-", "-"), SharpenRuntime.Testing.JavaArguments.Of(
                        // CSS.escape: Single dash escaped
                        "\\ \\!xy", "\u0020\u0021\u0078\u0079"), SharpenRuntime.Testing.JavaArguments.Of(
                        // astral symbol (U+1D306 TETRAGRAM FOR CENTRE)
                        "\uD834\uDF06", "\uD834\uDF06"), SharpenRuntime.Testing.JavaArguments.Of(
                        // lone surrogates
                        "\uDF06", "\uDF06"), SharpenRuntime.Testing.JavaArguments.Of("\uD834", "\uD834"));
        }

        private static IEnumerable<object[]> EscapeCssIdentifier_additionalParameters() {
            return SharpenRuntime.JavaStreams.Of(SharpenRuntime.Testing.JavaArguments.Of("one\\#two\\.three\\/four\\\\five"
                , "one#two.three/four\\five"), SharpenRuntime.Testing.JavaArguments.Of("-a", "-a"), SharpenRuntime.Testing.JavaArguments.Of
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
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("#identifier", Org.Jsoup.Jsoup.Parse(html).Select(selector
                ).First().CssSelector(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void ChompBalancedThrowIllegalArgumentException() {
            try {
                TokenQueue tq = new TokenQueue("unbalanced(something(or another)) else");
                tq.ConsumeTo("(");
                tq.ChompBalanced('(', '+');
                SharpenRuntime.Testing.JavaAssertions.Fail<Object>("should have thrown IllegalArgumentException", failure => new NUnit.Framework.AssertionException(failure.Message
                    , failure.InnerException));
            }
            catch (ArgumentException expected) {
                SharpenRuntime.Testing.JavaAssertions.AssertEquals("Did not find balanced marker at 'something(or another)) else'"
                    , expected.Message, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                    );
            }
        }

        [NUnit.Framework.Test]
        public virtual void TestQuotedPattern() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div>\\) foo1</div><div>( foo2</div><div>1) foo3</div>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("\\) foo1", doc.Select("div:matches(" + System.Text.RegularExpressions.Regex.Escape
                ("\\)") + ")")[0].ChildNode(0).ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("( foo2", doc.Select("div:matches(" + System.Text.RegularExpressions.Regex.Escape
                ("(") + ")")[0].ChildNode(0).ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("1) foo3", doc.Select("div:matches(" + System.Text.RegularExpressions.Regex.Escape
                ("1)") + ")")[0].ChildNode(0).ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ConsumeEscapedTag() {
            TokenQueue q = new TokenQueue("p\\\\p p\\.p p\\:p p\\!p");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("p\\p", q.ConsumeElementSelector(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.IsTrue(q.ConsumeWhitespace());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("p.p", q.ConsumeElementSelector(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.IsTrue(q.ConsumeWhitespace());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("p:p", q.ConsumeElementSelector(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.IsTrue(q.ConsumeWhitespace());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("p!p", q.ConsumeElementSelector(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.IsTrue(q.IsEmpty());
        }

        [NUnit.Framework.Test]
        public virtual void ConsumeEscapedId() {
            TokenQueue q = new TokenQueue("i\\.d i\\\\d");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("i.d", q.ConsumeCssIdentifier(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.IsTrue(q.ConsumeWhitespace());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("i\\d", q.ConsumeCssIdentifier(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.IsTrue(q.IsEmpty());
        }

        [NUnit.Framework.Test]
        public virtual void EscapeAtEof() {
            TokenQueue q = new TokenQueue("Foo\\");
            String s = q.ConsumeElementSelector();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Foo", s, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        // no escape, no eof. Just straight up Foo.
        [NUnit.Framework.TestCaseSource("CssIdentifiers")]
        [NUnit.Framework.TestCaseSource("CssAdditionalIdentifiers")]
        public virtual void ConsumeCssIdentifier_WebPlatformTests(String expected, String cssIdentifier) {
            AssertParsedCssIdentifierEquals(expected, cssIdentifier);
        }

        private static IEnumerable<object[]> CssIdentifiers() {
            return SharpenRuntime.JavaStreams.Of(SharpenRuntime.Testing.JavaArguments.Of(
                        // https://github.com/web-platform-tests/wpt/blob/36036fb5212a3fc15fc5750cecb1923ba4071668/dom/nodes/ParentNode-querySelector-escapes.html
                        
                        // - escape hex digit
                        "0nextIsWhiteSpace", "\\30 nextIsWhiteSpace"), SharpenRuntime.Testing.JavaArguments.Of("0nextIsNotHexLetters"
                , "\\30nextIsNotHexLetters"), SharpenRuntime.Testing.JavaArguments.Of("0connectHexMoreThan6Hex", "\\000030connectHexMoreThan6Hex"
                ), SharpenRuntime.Testing.JavaArguments.Of("0spaceMoreThan6Hex", "\\000030 spaceMoreThan6Hex"), SharpenRuntime.Testing.JavaArguments.Of
                (
                        // - hex digit special replacement
                        
                        // 1. zero points
                        "zero\uFFFD", "zero\\0"), SharpenRuntime.Testing.JavaArguments.Of("zero\uFFFD", "zero\\000000"), SharpenRuntime.Testing.JavaArguments.Of
                (
                        // 2. surrogate points
                        "\uFFFDsurrogateFirst", "\\d83d surrogateFirst"), SharpenRuntime.Testing.JavaArguments.Of("surrogateSecond\uFFFd"
                , "surrogateSecond\\dd11"), SharpenRuntime.Testing.JavaArguments.Of("surrogatePair\uFFFD\uFFFD", "surrogatePair\\d83d\\dd11"
                ), SharpenRuntime.Testing.JavaArguments.Of(
                        // 3. out of range points
                        "outOfRange\uFFFD", "outOfRange\\110000"), SharpenRuntime.Testing.JavaArguments.Of("outOfRange\uFFFD", "outOfRange\\110030"
                ), SharpenRuntime.Testing.JavaArguments.Of("outOfRange\uFFFD", "outOfRange\\555555"), SharpenRuntime.Testing.JavaArguments.Of
                ("outOfRange\uFFFD", "outOfRange\\ffffff"), SharpenRuntime.Testing.JavaArguments.Of(
                        // - escape anything else
                        ".comma", "\\.comma"), SharpenRuntime.Testing.JavaArguments.Of("-minus", "\\-minus"), SharpenRuntime.Testing.JavaArguments.Of
                ("g", "\\g"), SharpenRuntime.Testing.JavaArguments.Of(
                        // non edge cases
                        "aBMPRegular", "\\61 BMPRegular"), SharpenRuntime.Testing.JavaArguments.Of("\uD83D\uDD11nonBMP", "\\1f511 nonBMP"
                ), SharpenRuntime.Testing.JavaArguments.Of("00continueEscapes", "\\30\\30 continueEscapes"), SharpenRuntime.Testing.JavaArguments.Of
                ("00continueEscapes", "\\30 \\30 continueEscapes"), SharpenRuntime.Testing.JavaArguments.Of("continueEscapes00"
                , "continueEscapes\\30 \\30 "), SharpenRuntime.Testing.JavaArguments.Of("continueEscapes00", "continueEscapes\\30 \\30"
                ), SharpenRuntime.Testing.JavaArguments.Of("continueEscapes00", "continueEscapes\\30\\30 "), SharpenRuntime.Testing.JavaArguments.Of
                ("continueEscapes00", "continueEscapes\\30\\30"), SharpenRuntime.Testing.JavaArguments.Of(
                        // ident tests case from CSS tests of chromium source: https://goo.gl/3Cxdov
                        "hello", "hel\\6Co"), SharpenRuntime.Testing.JavaArguments.Of("&B", "\\26 B"), SharpenRuntime.Testing.JavaArguments.Of
                ("hello", "hel\\6C o"), SharpenRuntime.Testing.JavaArguments.Of("spaces", "spac\\65\r\ns"), SharpenRuntime.Testing.JavaArguments.Of
                ("spaces", "sp\\61\tc\\65\fs"), SharpenRuntime.Testing.JavaArguments.Of("test\uD799", "test\\D799"), SharpenRuntime.Testing.JavaArguments.Of
                ("\uE000", "\\E000"), SharpenRuntime.Testing.JavaArguments.Of("test", "te\\s\\t"), SharpenRuntime.Testing.JavaArguments.Of
                ("spaces in\tident", "spaces\\ in\\\tident"), SharpenRuntime.Testing.JavaArguments.Of(".,:!", "\\.\\,\\:\\!"
                ), SharpenRuntime.Testing.JavaArguments.Of("null\uFFFD", "null\\0"), SharpenRuntime.Testing.JavaArguments.Of
                ("null\uFFFD", "null\\0000"), SharpenRuntime.Testing.JavaArguments.Of("large\uFFFD", "large\\110000"), 
                SharpenRuntime.Testing.JavaArguments.Of("large\uFFFD", "large\\23456a"), SharpenRuntime.Testing.JavaArguments.Of
                ("surrogate\uFFFD", "surrogate\\D800"), SharpenRuntime.Testing.JavaArguments.Of("surrogate\uFFFD", "surrogate\\0DBAC"
                ), SharpenRuntime.Testing.JavaArguments.Of("\uFFFDsurrogate", "\\00DFFFsurrogate"), SharpenRuntime.Testing.JavaArguments.Of
                ("\uDBFF\uDFFF", "\\10fFfF"), SharpenRuntime.Testing.JavaArguments.Of("\uDBFF\uDFFF0", "\\10fFfF0"), SharpenRuntime.Testing.JavaArguments.Of
                ("\uDBC0\uDC0000", "\\10000000"), SharpenRuntime.Testing.JavaArguments.Of("eof\uFFFD", "eof\\"), SharpenRuntime.Testing.JavaArguments.Of
                ("simple-ident", "simple-ident"), SharpenRuntime.Testing.JavaArguments.Of("testing123", "testing123"), 
                SharpenRuntime.Testing.JavaArguments.Of("_underscore", "_underscore"), SharpenRuntime.Testing.JavaArguments.Of
                ("-text", "-text"), SharpenRuntime.Testing.JavaArguments.Of("-m", "-\\6d"), SharpenRuntime.Testing.JavaArguments.Of
                ("--abc", "--abc"), SharpenRuntime.Testing.JavaArguments.Of("--", "--"), SharpenRuntime.Testing.JavaArguments.Of
                ("--11", "--11"), SharpenRuntime.Testing.JavaArguments.Of("---", "---"), SharpenRuntime.Testing.JavaArguments.Of
                ("\u2003", "\u2003"), SharpenRuntime.Testing.JavaArguments.Of("\u00A0", "\u00A0"), SharpenRuntime.Testing.JavaArguments.Of
                ("\u1234", "\u1234"), SharpenRuntime.Testing.JavaArguments.Of("\uD808\uDF45", "\uD808\uDF45"), SharpenRuntime.Testing.JavaArguments.Of
                ("\uFFFD", "\u0000"), SharpenRuntime.Testing.JavaArguments.Of("ab\uFFFDc", "ab\u0000c"));
        }

        private static IEnumerable<object[]> CssAdditionalIdentifiers() {
            return SharpenRuntime.JavaStreams.Of(SharpenRuntime.Testing.JavaArguments.Of("1st", "\\31\r\nst"), SharpenRuntime.Testing.JavaArguments.Of
                ("1", "\\31\r"), SharpenRuntime.Testing.JavaArguments.Of("1a", "\\31\ra"), SharpenRuntime.Testing.JavaArguments.Of
                ("1", "\\031"), SharpenRuntime.Testing.JavaArguments.Of("1", "\\0031"), SharpenRuntime.Testing.JavaArguments.Of
                ("1", "\\00031"), SharpenRuntime.Testing.JavaArguments.Of("1", "\\000031"), SharpenRuntime.Testing.JavaArguments.Of
                ("1", "\\000031"), SharpenRuntime.Testing.JavaArguments.Of("a", "a\\\nb"));
        }

        [NUnit.Framework.Test]
        public virtual void ConsumeCssIdentifierWithEmptyInput() {
            TokenQueue emptyQueue = new TokenQueue("");
            Exception exception = NUnit.Framework.Assert.Catch<ArgumentException>(() => emptyQueue.ConsumeCssIdentifier
                ());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("CSS identifier expected, but end of input found", exception
                .Message, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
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
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(expected, ParseCssIdentifier(cssIdentifier), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }
    }
}
