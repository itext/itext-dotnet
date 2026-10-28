/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;

namespace Org.Jsoup.Nodes {
    public class EntitiesTest {
        [NUnit.Framework.Test]
        public virtual void Escape() {
            // escape is maximal (as in the escapes cover use in both text and attributes; vs Element.html() which checks if attribute or text and minimises escapes
            String text = "Hello &<> Å å π 新 there ¾ © » ' \"";
            String escapedAscii = Entities.Escape(text, new Document.OutputSettings().Charset("ascii").EscapeMode(Entities.EscapeMode
                .@base));
            String escapedAsciiFull = Entities.Escape(text, new Document.OutputSettings().Charset("ascii").EscapeMode(
                Entities.EscapeMode.extended));
            String escapedAsciiXhtml = Entities.Escape(text, new Document.OutputSettings().Charset("ascii").EscapeMode
                (Entities.EscapeMode.xhtml));
            String escapedUtfFull = Entities.Escape(text, new Document.OutputSettings().Charset("UTF-8").EscapeMode(Entities.EscapeMode
                .extended));
            String escapedUtfMin = Entities.Escape(text, new Document.OutputSettings().Charset("UTF-8").EscapeMode(Entities.EscapeMode
                .xhtml));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello &amp;&lt;&gt; &Aring; &aring; &#x3c0; &#x65b0; there &frac34; &copy; &raquo; &apos; &quot;"
                , escapedAscii, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello &amp;&lt;&gt; &angst; &aring; &pi; &#x65b0; there &frac34; &copy; &raquo; &apos; &quot;"
                , escapedAsciiFull, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello &amp;&lt;&gt; &#xc5; &#xe5; &#x3c0; &#x65b0; there &#xbe; &#xa9; &#xbb; &#x27; &quot;"
                , escapedAsciiXhtml, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello &amp;&lt;&gt; Å å π 新 there ¾ © » &apos; &quot;"
                , escapedUtfFull, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello &amp;&lt;&gt; Å å π 新 there ¾ © » &#x27; &quot;"
                , escapedUtfMin, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            // odd that it's defined as aring in base but angst in full
            // round trip
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(text, Entities.Unescape(escapedAscii), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(text, Entities.Unescape(escapedAsciiFull), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(text, Entities.Unescape(escapedAsciiXhtml), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(text, Entities.Unescape(escapedUtfFull), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(text, Entities.Unescape(escapedUtfMin), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void EscapeDefaults() {
            String text = "Hello &<> Å å π 新 there ¾ © » ' \"";
            String escaped = Entities.Escape(text);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello &amp;&lt;&gt; Å å π 新 there ¾ © » &apos; &quot;"
                , escaped, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void EscapedSupplementary() {
            String text = "\uD835\uDD59";
            String escapedAscii = Entities.Escape(text, new Document.OutputSettings().Charset("ascii").EscapeMode(Entities.EscapeMode
                .@base));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("&#x1d559;", escapedAscii, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            String escapedAsciiFull = Entities.Escape(text, new Document.OutputSettings().Charset("ascii").EscapeMode(
                Entities.EscapeMode.extended));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("&hopf;", escapedAsciiFull, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            String escapedUtf = Entities.Escape(text, new Document.OutputSettings().Charset("UTF-8").EscapeMode(Entities.EscapeMode
                .extended));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(text, escapedUtf, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void UnescapeMultiChars() {
            String text = "&NestedGreaterGreater; &nGg; &nGt; &nGtv; &Gt; &gg;";
            // gg is not combo, but 8811 could conflict with NestedGreaterGreater or others
            String un = "≫ ⋙̸ ≫⃒ ≫̸ ≫ ≫";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(un, Entities.Unescape(text), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            String escaped = Entities.Escape(un, new Document.OutputSettings().Charset("ascii").EscapeMode(Entities.EscapeMode
                .extended));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("&Gt; &Gg;&#x338; &Gt;&#x20d2; &Gt;&#x338; &Gt; &Gt;", 
                escaped, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(un, Entities.Unescape(escaped), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Xhtml() {
            NUnit.Framework.Assert.AreEqual(38, Entities.EscapeMode.xhtml.CodepointForName("amp"));
            NUnit.Framework.Assert.AreEqual(62, Entities.EscapeMode.xhtml.CodepointForName("gt"));
            NUnit.Framework.Assert.AreEqual(60, Entities.EscapeMode.xhtml.CodepointForName("lt"));
            NUnit.Framework.Assert.AreEqual(34, Entities.EscapeMode.xhtml.CodepointForName("quot"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("amp", Entities.EscapeMode.xhtml.NameForCodepoint(38), 
                failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("gt", Entities.EscapeMode.xhtml.NameForCodepoint(62), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("lt", Entities.EscapeMode.xhtml.NameForCodepoint(60), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("quot", Entities.EscapeMode.xhtml.NameForCodepoint(34), 
                failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void GetByName() {
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("≫⃒", Entities.GetByName("nGt"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("fj", Entities.GetByName("fjlig"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("≫", Entities.GetByName("gg"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("©", Entities.GetByName("copy"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void EscapeSupplementaryCharacter() {
            // Supplementary code points are escaped for ASCII but preserved for UTF-8
            String text = new String(SharpenRuntime.JavaCharacter.ToChars(135361));
            String escapedAscii = Entities.Escape(text, new Document.OutputSettings().Charset("ascii").EscapeMode(Entities.EscapeMode
                .@base));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("&#x210c1;", escapedAscii, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            String escapedUtf = Entities.Escape(text, new Document.OutputSettings().Charset("UTF-8").EscapeMode(Entities.EscapeMode
                .@base));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(text, escapedUtf, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // The low 16 bits of U+1D800 form a surrogate code unit; UTF-8 must still preserve the full code point
            String textWithSurrogateCodeUnit = new String(SharpenRuntime.JavaCharacter.ToChars(0x1D800));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(textWithSurrogateCodeUnit, Entities.Escape(textWithSurrogateCodeUnit
                , new Document.OutputSettings().Charset("UTF-8").EscapeMode(Entities.EscapeMode.@base)), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void EscapeSupplementaryNonUtf() {
            // U+100A3 is supplementary, but its low 16 bits are U+00A3, which ISO-8859-1 can encode
            String text = new String(SharpenRuntime.JavaCharacter.ToChars(0x100A3));
            String escaped = Entities.Escape(text, new Document.OutputSettings().Charset(System.Text.Encoding.GetEncoding("iso-8859-1")).
                EscapeMode(Entities.EscapeMode.@base));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("&#x100a3;", escaped, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void EscapeSupplementarySequenceNonUtf() {
            // A non-UTF encoder must check the complete supplementary character, not just its low 16 bits.
            // before this fix, those low 16-bit checks decided U+100A3 and U+100A9 were encodable, so the original
            // code points were emitted raw rather than escaped
            String text = "A" + new String(SharpenRuntime.JavaCharacter.ToChars(0x100A3)) + " & " + new String(SharpenRuntime.JavaCharacter.ToChars
                (0x100A9)) + " Z";
            String escaped = Entities.Escape(text, new Document.OutputSettings().Charset(System.Text.Encoding.GetEncoding("iso-8859-1")).
                EscapeMode(Entities.EscapeMode.@base));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("A&#x100a3; &amp; &#x100a9; Z", escaped, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NotMissingMultis() {
            String text = "&nparsl;";
            String un = "\u2AFD\u20E5";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(un, Entities.Unescape(text), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NotMissingSupplementals() {
            String text = "&npolint; &qfr;";
            String un = "⨔ \uD835\uDD2E";
            // 𝔮
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(un, Entities.Unescape(text), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Unescape() {
            String text = "Hello &AElig; &amp;&LT&gt; &reg &angst; &angst &#960; &#960 &#x65B0; there &! &frac34; &copy; &COPY;";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello Æ &<> ® Å &angst π π 新 there &! ¾ © ©", Entities
                .Unescape(text), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("&0987654321; &unknown", Entities.Unescape("&0987654321; &unknown"
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void StrictUnescape() {
            // for attributes, enforce strict unescaping (must look like &#xxx; , not just &#xxx)
            String text = "Hello &amp= &amp;";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello &amp= &", Entities.Unescape(text, true), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello &= &", Entities.Unescape(text), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello &= &", Entities.Unescape(text, false), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void PrefixMatch() {
            // https://github.com/jhy/jsoup/issues/2207
            // example from https://html.spec.whatwg.org/multipage/parsing.html#character-reference-state
            String text = "I'm &notit; I tell you. I'm &notin; I tell you.";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("I'm ¬it; I tell you. I'm ∉ I tell you.", Entities.Unescape
                (text, false), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("I'm &notit; I tell you. I'm ∉ I tell you.", Entities.Unescape
                (text, true), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        // not for attributes
        [NUnit.Framework.Test]
        public virtual void CaseSensitive() {
            String unescaped = "Ü ü & &";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("&Uuml; &uuml; &amp; &amp;", Entities.Escape(unescaped, 
                new Document.OutputSettings().Charset("ascii").EscapeMode(Entities.EscapeMode.extended)), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            String escaped = "&Uuml; &uuml; &amp; &AMP";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Ü ü & &", Entities.Unescape(escaped), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void QuoteReplacements() {
            String escaped = "&#92; &#36;";
            String unescaped = "\\ $";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(unescaped, Entities.Unescape(escaped), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void LetterDigitEntities() {
            String html = "<p>&sup1;&sup2;&sup3;&frac14;&frac12;&frac34;</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            doc.GetOutputSettings().Charset("ascii");
            Element p = doc.Select("p").First();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("&sup1;&sup2;&sup3;&frac14;&frac12;&frac34;", p.Html(), 
                failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("¹²³¼½¾", p.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            doc.GetOutputSettings().Charset("UTF-8");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("¹²³¼½¾", p.Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NoSpuriousDecodes() {
            String @string = "http://www.foo.com?a=1&num_rooms=1&children=0&int=VA&b=2";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(@string, Entities.Unescape(@string), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void AlwaysEscapeLtAndGtInAttributeValues() {
            // https://github.com/jhy/jsoup/issues/2337
            String docHtml = "<a title='<p>One</p>'>One</a>";
            Document doc = Org.Jsoup.Jsoup.Parse(docHtml);
            Element element = doc.Select("a").First();
            doc.GetOutputSettings().EscapeMode(Entities.EscapeMode.@base);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a title=\"&lt;p&gt;One&lt;/p&gt;\">One</a>", element.
                OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            doc.GetOutputSettings().EscapeMode(Entities.EscapeMode.xhtml);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a title=\"&lt;p&gt;One&lt;/p&gt;\">One</a>", element.
                OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void ControlCharactersAreEscaped() {
            // https://github.com/jhy/jsoup/issues/1556
            // escape in HTML for legibility; remove from xml
            String input = "<a foo=\"&#x1b;esc&#x7;bell\">Text &#x1b; &#x7;</a>";
            Document doc = Org.Jsoup.Jsoup.Parse(input);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(input, doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Document xml = Org.Jsoup.Jsoup.Parse(input, "", Org.Jsoup.Parser.Parser.XmlParser());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a foo=\"escbell\">Text  </a>", xml.Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void EscapeByClonedOutputSettings() {
            Document.OutputSettings outputSettings = new Document.OutputSettings();
            String text = "Hello &<> Å å π 新 there ¾ © »";
            Document.OutputSettings clone1 = outputSettings.Clone();
            Document.OutputSettings clone2 = outputSettings.Clone();
            String escaped1 = SharpenRuntime.Testing.JavaAssertions.DoesNotThrow<String>(() => Entities.Escape(text, clone1
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            String escaped2 = SharpenRuntime.Testing.JavaAssertions.DoesNotThrow<String>(() => Entities.Escape(text, clone2
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(escaped1, escaped2, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ParseHtmlEncodedEmojiMultipoint() {
            String emoji = Org.Jsoup.Parser.Parser.UnescapeEntities("&#55357;&#56495;", false);
            // 💯
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("\uD83D\uDCAF", emoji, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ParseHtmlEncodedEmoji() {
            String emoji = Org.Jsoup.Parser.Parser.UnescapeEntities("&#128175;", false);
            // 💯
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("\uD83D\uDCAF", emoji, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }
    }
}
