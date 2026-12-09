/*
This file is part of the iText (R) project.
Copyright (c) 1998-2026 Apryse Group NV
Authors: Apryse Software.

This program is offered under a commercial and under the AGPL license.
For commercial licensing, contact us at https://itextpdf.com/sales.  For AGPL licensing, see below.

AGPL licensing:
This program is free software: you can redistribute it and/or modify
it under the terms of the GNU Affero General Public License as published by
the Free Software Foundation, either version 3 of the License, or
(at your option) any later version.

This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU Affero General Public License for more details.

You should have received a copy of the GNU Affero General Public License
along with this program.  If not, see <https://www.gnu.org/licenses/>.
*/
using System;
using System.Collections.Generic;
using System.Text;
using iText.Commons.Datastructures;
using iText.IO.Font.Otf;
using iText.Kernel.Font;
using iText.Test;

namespace iText.Layout.Font.Selectorstrategy {
    [NUnit.Framework.Category("UnitTest")]
    public class BestMatchFontSelectorStrategyTest : ExtendedITextTest {
        [NUnit.Framework.Test]
        public virtual void TwoDiacriticsInRowTest() {
            IFontSelectorStrategy strategy = FontSelectorTestsUtil.CreateStrategyWithFreeSansAndTNR(new BestMatchFontSelectorStrategy.BestMatchFontSelectorStrategyFactory
                ());
            IList<Tuple2<GlyphLine, PdfFont>> result = strategy.GetGlyphLines("L with accent: \u004f\u0301\u0302 abc");
            NUnit.Framework.Assert.AreEqual(3, result.Count);
            NUnit.Framework.Assert.AreEqual("L with accent: ", result[0].GetFirst().ToString());
            NUnit.Framework.Assert.AreEqual("\u004f\u0301\u0302", result[1].GetFirst().ToString());
            NUnit.Framework.Assert.AreEqual(" abc", result[2].GetFirst().ToString());
            // Diacritics and symbol were separated, but the font is the same
            NUnit.Framework.Assert.AreEqual(result[0].GetSecond(), result[2].GetSecond());
        }

        [NUnit.Framework.Test]
        public virtual void OneDiacriticTest() {
            IFontSelectorStrategy strategy = FontSelectorTestsUtil.CreateStrategyWithFreeSansAndTNR(new BestMatchFontSelectorStrategy.BestMatchFontSelectorStrategyFactory
                ());
            IList<Tuple2<GlyphLine, PdfFont>> result = strategy.GetGlyphLines("L with accent: \u004f\u0302 abc");
            NUnit.Framework.Assert.AreEqual(3, result.Count);
            NUnit.Framework.Assert.AreEqual("L with accent: ", result[0].GetFirst().ToString());
            NUnit.Framework.Assert.AreEqual("\u004f\u0302", result[1].GetFirst().ToString());
            NUnit.Framework.Assert.AreEqual(" abc", result[2].GetFirst().ToString());
            NUnit.Framework.Assert.AreNotEqual(result[0].GetSecond(), result[1].GetSecond());
        }

        [NUnit.Framework.Test]
        public virtual void OneDiacriticWithUnsupportedFontTest() {
            IFontSelectorStrategy strategy = FontSelectorTestsUtil.CreateStrategyWithTNR(new BestMatchFontSelectorStrategy.BestMatchFontSelectorStrategyFactory
                ());
            IList<Tuple2<GlyphLine, PdfFont>> result = strategy.GetGlyphLines("L with accent: \u004f\u0302 abc");
            NUnit.Framework.Assert.AreEqual(1, result.Count);
            NUnit.Framework.Assert.AreEqual("L with accent: \u004f abc", result[0].GetFirst().ToString());
        }

        [NUnit.Framework.Test]
        public virtual void DiacriticFontDoesnotContainPreviousSymbolTest() {
            IFontSelectorStrategy strategy = FontSelectorTestsUtil.CreateStrategyWithNotoSans(new BestMatchFontSelectorStrategy.BestMatchFontSelectorStrategyFactory
                ());
            IList<Tuple2<GlyphLine, PdfFont>> result = strategy.GetGlyphLines("Ми\u0301ръ (mírə)");
            NUnit.Framework.Assert.AreEqual(5, result.Count);
            NUnit.Framework.Assert.AreEqual("Ми", result[0].GetFirst().ToString());
            NUnit.Framework.Assert.AreEqual("\u0301", result[1].GetFirst().ToString());
            NUnit.Framework.Assert.AreEqual("ръ (mír", result[2].GetFirst().ToString());
            NUnit.Framework.Assert.AreEqual("ə", result[3].GetFirst().ToString());
            NUnit.Framework.Assert.AreEqual(")", result[4].GetFirst().ToString());
            NUnit.Framework.Assert.AreEqual(result[0].GetSecond(), result[2].GetSecond());
        }

        [NUnit.Framework.Test]
        public virtual void OneDiacriticWithOneSupportedFontTest() {
            IFontSelectorStrategy strategy = FontSelectorTestsUtil.CreateStrategyWithFreeSans(new BestMatchFontSelectorStrategy.BestMatchFontSelectorStrategyFactory
                ());
            IList<Tuple2<GlyphLine, PdfFont>> result = strategy.GetGlyphLines("L with accent: \u004f\u0302 abc");
            NUnit.Framework.Assert.AreEqual(1, result.Count);
            NUnit.Framework.Assert.AreEqual("L with accent: \u004f\u0302 abc", result[0].GetFirst().ToString());
        }

        [NUnit.Framework.Test]
        public virtual void SurrogatePairsTest() {
            IFontSelectorStrategy strategy = FontSelectorTestsUtil.CreateStrategyWithOldItalic(new BestMatchFontSelectorStrategy.BestMatchFontSelectorStrategyFactory
                ());
            // this text contains three successive surrogate pairs
            IList<Tuple2<GlyphLine, PdfFont>> result = strategy.GetGlyphLines("text \uD800\uDF10\uD800\uDF00\uD800\uDF11 text"
                );
            NUnit.Framework.Assert.AreEqual(3, result.Count);
            NUnit.Framework.Assert.AreEqual("text", result[0].GetFirst().ToString());
            NUnit.Framework.Assert.AreEqual(" \uD800\uDF10\uD800\uDF00\uD800\uDF11 ", result[1].GetFirst().ToString());
            NUnit.Framework.Assert.AreEqual("text", result[2].GetFirst().ToString());
            NUnit.Framework.Assert.AreEqual(result[0].GetSecond(), result[2].GetSecond());
        }

        [NUnit.Framework.Test]
        public virtual void SimpleThreeFontTest() {
            IFontSelectorStrategy strategy = FontSelectorTestsUtil.CreateStrategyWithLimitedThreeFonts(new BestMatchFontSelectorStrategy.BestMatchFontSelectorStrategyFactory
                ());
            IList<Tuple2<GlyphLine, PdfFont>> result = strategy.GetGlyphLines("abcdefxyz");
            NUnit.Framework.Assert.AreEqual(3, result.Count);
            NUnit.Framework.Assert.AreEqual("abc", result[0].GetFirst().ToString());
            NUnit.Framework.Assert.AreEqual("def", result[1].GetFirst().ToString());
            NUnit.Framework.Assert.AreEqual("xyz", result[2].GetFirst().ToString());
        }

        [NUnit.Framework.Test]
        public virtual void ThreeFontWithSpacesTest() {
            IFontSelectorStrategy strategy = FontSelectorTestsUtil.CreateStrategyWithLimitedThreeFonts(new BestMatchFontSelectorStrategy.BestMatchFontSelectorStrategyFactory
                ());
            IList<Tuple2<GlyphLine, PdfFont>> result = strategy.GetGlyphLines(" axadefa ");
            NUnit.Framework.Assert.AreEqual(5, result.Count);
            NUnit.Framework.Assert.AreEqual(" a", result[0].GetFirst().ToString());
            NUnit.Framework.Assert.AreEqual("x", result[1].GetFirst().ToString());
            NUnit.Framework.Assert.AreEqual("a", result[2].GetFirst().ToString());
            NUnit.Framework.Assert.AreEqual("def", result[3].GetFirst().ToString());
            NUnit.Framework.Assert.AreEqual("a ", result[4].GetFirst().ToString());
        }

        [NUnit.Framework.Test]
        public virtual void WindowsLineEndingsTest() {
            IFontSelectorStrategy strategy = FontSelectorTestsUtil.CreateStrategyWithFreeSans(new BestMatchFontSelectorStrategy.BestMatchFontSelectorStrategyFactory
                ());
            IList<Tuple2<GlyphLine, PdfFont>> result = strategy.GetGlyphLines("Hello\r\n   World!\r\n ");
            NUnit.Framework.Assert.AreEqual(1, result.Count);
            NUnit.Framework.Assert.AreEqual("Hello\r\n   World!\r\n ", result[0].GetFirst().ToString());
        }

        [NUnit.Framework.Test]
        public virtual void WindowsLineEndings2Test() {
            String text = "Hello\r\n   World!\r\n ";
            foreach (IFontSelectorStrategy strategy in CreateFreeSansAndCjkStrategies()) {
                IList<Tuple2<GlyphLine, PdfFont>> result = strategy.GetGlyphLines(text);
                NUnit.Framework.Assert.AreEqual(1, result.Count);
                NUnit.Framework.Assert.AreEqual(text, result[0].GetFirst().ToString());
            }
        }

        [NUnit.Framework.Test]
        public virtual void ChineseNotSymbolTest() {
            IFontSelectorStrategy strategy = FontSelectorTestsUtil.CreateStrategyWithSymbolFont(new BestMatchFontSelectorStrategy.BestMatchFontSelectorStrategyFactory
                ());
            String chinese = "佗";
            IList<Tuple2<GlyphLine, PdfFont>> result = strategy.GetGlyphLines(chinese);
            NUnit.Framework.Assert.AreEqual(1, result.Count);
            String resultedString = result[0].GetFirst().ToString();
            NUnit.Framework.Assert.AreNotEqual(chinese, resultedString);
            NUnit.Framework.Assert.AreEqual("", resultedString);
        }

        [NUnit.Framework.Test]
        public virtual void NonSignificantRequiresFontChangeToRightTest() {
            IList<IFontSelectorStrategy> strategies = CreateFreeSansAndCjkStrategies();
            for (int i = 0; i < strategies.Count; i++) {
                IList<Tuple2<GlyphLine, PdfFont>> result = strategies[i].GetGlyphLines(
                                // u3000 is ideographicSpace from CJK, the same as u5F53 and u65B9
                                "EC50:\u3000\u5F53\u65B9");
                if (i == 0) {
                    NUnit.Framework.Assert.AreEqual(2, result.Count);
                    NUnit.Framework.Assert.AreEqual("EC50:", result[0].GetFirst().ToString());
                    NUnit.Framework.Assert.AreEqual("\u3000\u5F53\u65B9", result[1].GetFirst().ToString());
                }
                else {
                    NUnit.Framework.Assert.AreEqual(1, result.Count);
                    NUnit.Framework.Assert.AreEqual("EC50:\u3000\u5F53\u65B9", result[0].GetFirst().ToString());
                }
            }
        }

        [NUnit.Framework.Test]
        public virtual void NonSignificantRequiresFontChangeToLeftTest() {
            IList<IFontSelectorStrategy> strategies = CreateFreeSansAndCjkStrategies();
            for (int i = 0; i < strategies.Count; i++) {
                IList<Tuple2<GlyphLine, PdfFont>> result = strategies[i].GetGlyphLines(
                                // u3000 is ideographicSpace from CJK, the same as u5F53 and u65B9
                                "\u5F53\u65B9\u3000:EC50");
                if (i == 0) {
                    NUnit.Framework.Assert.AreEqual(2, result.Count);
                    NUnit.Framework.Assert.AreEqual("\u5F53\u65B9\u3000", result[0].GetFirst().ToString());
                    NUnit.Framework.Assert.AreEqual(":EC50", result[1].GetFirst().ToString());
                }
                else {
                    NUnit.Framework.Assert.AreEqual(1, result.Count);
                    NUnit.Framework.Assert.AreEqual("\u5F53\u65B9\u3000:EC50", result[0].GetFirst().ToString());
                }
            }
        }

        [NUnit.Framework.Test]
        public virtual void NonSignificantRequiresFontChangeBetweenSameFontsTest() {
            IList<IFontSelectorStrategy> strategies = CreateFreeSansAndCjkStrategies();
            for (int i = 0; i < strategies.Count; i++) {
                IList<Tuple2<GlyphLine, PdfFont>> result = strategies[i].GetGlyphLines(
                                // u3000 is ideographicSpace from CJK
                                "EC50:\u3000:EC50");
                if (i == 0) {
                    NUnit.Framework.Assert.AreEqual(3, result.Count);
                    NUnit.Framework.Assert.AreEqual("EC50:", result[0].GetFirst().ToString());
                    NUnit.Framework.Assert.AreEqual("\u3000", result[1].GetFirst().ToString());
                    NUnit.Framework.Assert.AreEqual(":EC50", result[2].GetFirst().ToString());
                }
                else {
                    NUnit.Framework.Assert.AreEqual(1, result.Count);
                    NUnit.Framework.Assert.AreEqual("EC50:\u3000:EC50", result[0].GetFirst().ToString());
                }
            }
        }

        [NUnit.Framework.Test]
        public virtual void NonSignificantAtStartRequiresFontChangeTest() {
            IList<IFontSelectorStrategy> strategies = CreateFreeSansAndCjkStrategies();
            for (int i = 0; i < strategies.Count; i++) {
                IList<Tuple2<GlyphLine, PdfFont>> result = strategies[i].GetGlyphLines(
                                // u3000 is ideographicSpace from CJK
                                "\u3000\u3000:EC50");
                if (i == 0) {
                    NUnit.Framework.Assert.AreEqual(2, result.Count);
                    NUnit.Framework.Assert.AreEqual("\u3000\u3000", result[0].GetFirst().ToString());
                    NUnit.Framework.Assert.AreEqual(":EC50", result[1].GetFirst().ToString());
                }
                else {
                    NUnit.Framework.Assert.AreEqual(1, result.Count);
                    NUnit.Framework.Assert.AreEqual("\u3000\u3000:EC50", result[0].GetFirst().ToString());
                }
            }
        }

        [NUnit.Framework.Test]
        public virtual void LineEndDoesNotRequireFontChangeBetweenSameFontsTest() {
            foreach (IFontSelectorStrategy strategy in CreateFreeSansAndCjkStrategies()) {
                IList<Tuple2<GlyphLine, PdfFont>> result = strategy.GetGlyphLines("EC50:\n:EC50");
                NUnit.Framework.Assert.AreEqual(1, result.Count);
                NUnit.Framework.Assert.AreEqual("EC50:\n:EC50", result[0].GetFirst().ToString());
            }
        }

        [NUnit.Framework.Test]
        public virtual void ZeroWidthJoinerDoesNotRequireFontChangeTest() {
            IFontSelectorStrategy strategy = FontSelectorTestsUtil.CreateStrategyWithTNRAndNotoSans(new BestMatchFontSelectorStrategy.BestMatchFontSelectorStrategyFactory
                ());
            IList<Tuple2<GlyphLine, PdfFont>> result = strategy.GetGlyphLines(
                        // u200D (zero width joiner) is invisible, so no other font is required for it
                        "EC50:\u200D:EC50");
            NUnit.Framework.Assert.AreEqual(1, result.Count);
            NUnit.Framework.Assert.AreEqual("EC50:\u200D:EC50", result[0].GetFirst().ToString());
        }

        [NUnit.Framework.Test]
        public virtual void EmulatedSpaceDoesNotRequireFontChangeTest() {
            IList<IFontSelectorStrategy> strategies = CreateFreeSansAndCjkStrategies();
            for (int i = 0; i < strategies.Count; i++) {
                IList<Tuple2<GlyphLine, PdfFont>> result = strategies[i].GetGlyphLines(
                                // u2002 (en space) is absent in FreeSans, but present in CJK. It is emulated by the regular space
                                
                                // glyph, so no font change is required
                                "EC50:\u2002:EC50");
                NUnit.Framework.Assert.AreEqual(1, result.Count);
                if (i == 0) {
                    NUnit.Framework.Assert.AreEqual("EC50: :EC50", result[0].GetFirst().ToString());
                }
                else {
                    NUnit.Framework.Assert.AreEqual("EC50:\u2002:EC50", result[0].GetFirst().ToString());
                }
            }
        }

        [NUnit.Framework.Test]
        public virtual void NonSignificantScriptAtStartDoesNotSplitTextTest() {
            foreach (IFontSelectorStrategy strategy in CreateFreeSansAndCjkStrategies()) {
                IList<Tuple2<GlyphLine, PdfFont>> result = strategy.GetGlyphLines(
                                // u1680 (ogham space mark) is whitespace, its script must not split the text
                                "\u1680EC50 here");
                NUnit.Framework.Assert.AreEqual(1, result.Count);
                NUnit.Framework.Assert.AreEqual("\u1680EC50 here", result[0].GetFirst().ToString());
            }
        }

        [NUnit.Framework.Test]
        public virtual void NonSignificantRequiresFontChangeToNullFontTest() {
            foreach (IFontSelectorStrategy strategy in CreateFreeSansAndCjkStrategies()) {
                IList<Tuple2<GlyphLine, PdfFont>> result = strategy.GetGlyphLines(
                                // u3000 is ideographicSpace from CJK, uD800 + uDF10 is surrogate pair with no font
                                "EC50:\u3000\uD800\uDF10");
                NUnit.Framework.Assert.AreEqual(1, result.Count);
                NUnit.Framework.Assert.AreEqual("EC50:\u3000\uD800\uDF10", result[0].GetFirst().ToString());
            }
        }

        [NUnit.Framework.Test]
        public virtual void LeadingSpaceBeforeIdeographicSpaceIsWrittenByNextFontTest() {
            // CJK is the first font (contains the space and u3000), FreeSans (hebrew) doesn't contain u3000
            IFontSelectorStrategy strategy = FontSelectorTestsUtil.CreateStrategyWithNotoSansCJKAndFreeSans(new BestMatchFontSelectorStrategy.BestMatchFontSelectorStrategyFactory
                ());
            // u05D0 is hebrew letter, u3000 is ideographicSpace from CJK
            String text = "\u05D0 \u3000\u05D0";
            IList<Tuple2<GlyphLine, PdfFont>> result = strategy.GetGlyphLines(text);
            StringBuilder resultText = new StringBuilder();
            foreach (Tuple2<GlyphLine, PdfFont> line in result) {
                resultText.Append(line.GetFirst().ToString());
            }
            NUnit.Framework.Assert.AreEqual(text, resultText.ToString());
            // The space and u3000 must be written by the font which contains them
            NUnit.Framework.Assert.AreEqual(3, result.Count);
            NUnit.Framework.Assert.AreEqual("\u05D0", result[0].GetFirst().ToString());
            NUnit.Framework.Assert.AreEqual(" \u3000", result[1].GetFirst().ToString());
            NUnit.Framework.Assert.AreEqual("\u05D0", result[2].GetFirst().ToString());
            NUnit.Framework.Assert.AreNotEqual(result[0].GetSecond(), result[1].GetSecond());
            NUnit.Framework.Assert.AreEqual(result[0].GetSecond(), result[2].GetSecond());
        }

        [NUnit.Framework.Test]
        public virtual void IdeographicSpaceAtTextEndRequiresFontChangeTest() {
            // FreeSans is the best match font, but it doesn't contain u3000 (ideographicSpace from CJK)
            IFontSelectorStrategy strategy = FontSelectorTestsUtil.CreateStrategyWithFreeSansAndNotoSansCJK(new BestMatchFontSelectorStrategy.BestMatchFontSelectorStrategyFactory
                ());
            IList<Tuple2<GlyphLine, PdfFont>> result = strategy.GetGlyphLines("EC50:\u3000");
            NUnit.Framework.Assert.AreEqual(2, result.Count);
            NUnit.Framework.Assert.AreEqual("EC50:", result[0].GetFirst().ToString());
            NUnit.Framework.Assert.AreEqual("\u3000", result[1].GetFirst().ToString());
            NUnit.Framework.Assert.AreNotEqual(result[0].GetSecond(), result[1].GetSecond());
            NUnit.Framework.Assert.IsTrue(result[1].GetSecond().ContainsGlyph(0x3000));
        }

        [NUnit.Framework.Test]
        public virtual void OnlyIdeographicSpaceRequiresFontChangeTest() {
            foreach (IFontSelectorStrategy strategy in CreateFreeSansAndCjkStrategies()) {
                IList<Tuple2<GlyphLine, PdfFont>> result = strategy.GetGlyphLines("\u3000");
                NUnit.Framework.Assert.AreEqual(1, result.Count);
                NUnit.Framework.Assert.AreEqual("\u3000", result[0].GetFirst().ToString());
                NUnit.Framework.Assert.IsTrue(result[0].GetSecond().ContainsGlyph(0x3000));
            }
        }

        private static IList<IFontSelectorStrategy> CreateFreeSansAndCjkStrategies() {
            IList<IFontSelectorStrategy> strategies = new List<IFontSelectorStrategy>();
            strategies.Add(FontSelectorTestsUtil.CreateStrategyWithFreeSansAndNotoSansCJK(new BestMatchFontSelectorStrategy.BestMatchFontSelectorStrategyFactory
                ()));
            strategies.Add(FontSelectorTestsUtil.CreateStrategyWithNotoSansCJKAndFreeSans(new BestMatchFontSelectorStrategy.BestMatchFontSelectorStrategyFactory
                ()));
            return strategies;
        }
    }
}
