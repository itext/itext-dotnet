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
using iText.Commons.Utils;
using iText.IO.Font;
using iText.IO.Font.Otf;
using iText.Kernel.Font;

namespace iText.Layout.Renderer {
    public sealed class TextPreprocessingUtil {
        // The single list of special whitespaces: ensp, emsp, thinsp and tab
        private static readonly ICollection<int> EMULATED_WHITESPACES = new HashSet<int>(JavaUtil.ArraysAsList<int
            >((int)'\u2002', (int)'\u2003', (int)'\u2009', (int)'\t'));

        private TextPreprocessingUtil() {
        }

        /// <summary>Replaces special whitespace glyphs to new whitespace '\u0020' glyph that has custom width.</summary>
        /// <remarks>
        /// Replaces special whitespace glyphs to new whitespace '\u0020' glyph that has custom width.
        /// Special whitespace glyphs are symbols such as '\u2002', '\u2003', '\u2009' and '\t'.
        /// </remarks>
        /// <param name="line">the string for preprocessing</param>
        /// <param name="font">the font that will be used when displaying the string</param>
        /// <returns>old line with new special whitespace glyphs</returns>
        public static GlyphLine ReplaceSpecialWhitespaceGlyphs(GlyphLine line, PdfFont font) {
            if (null != line) {
                bool isMonospaceFont = font.GetFontProgram().GetFontMetrics().IsFixedPitch();
                Glyph space = font.GetGlyph('\u0020');
                int spaceWidth = space.GetWidth();
                int lineSize = line.Size();
                for (int i = 0; i < lineSize; i++) {
                    Glyph glyph = line.Get(i);
                    // Only glyphs which are absent in the font (code <= 0) are replaced
                    bool isSpecialWhitespaceGlyph = glyph.GetCode() <= 0 && IsEmulatedWhitespace(glyph.GetUnicode());
                    if (isSpecialWhitespaceGlyph) {
                        int xAdvance = CalculateXAdvancement(spaceWidth, isMonospaceFont, glyph.GetUnicode());
                        Glyph newGlyph = new Glyph(space);
                        System.Diagnostics.Debug.Assert(xAdvance <= short.MaxValue && xAdvance >= short.MinValue);
                        newGlyph.SetXAdvance((short)xAdvance);
                        line.Set(i, newGlyph);
                    }
                }
            }
            return line;
        }

        /// <summary>
        /// Checks whether the symbol can be emulated by the regular whitespace '\u0020' glyph with custom width in case
        /// the font doesn't contain a glyph for it.
        /// </summary>
        /// <param name="unicode">the symbol to check</param>
        /// <returns>
        /// 
        /// <see langword="true"/>
        /// if the symbol is a whitespace to be emulated with a usual whitespace glyph,
        /// <see langword="false"/>
        /// otherwise
        /// </returns>
        public static bool IsEmulatedWhitespace(int unicode) {
            return EMULATED_WHITESPACES.Contains(unicode);
        }

//\cond DO_NOT_DOCUMENT
        internal const int NON_MONO_SPACE_ENSP_WIDTH = 500;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal const int NON_MONO_SPACE_THINSP_WIDTH = 200;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal const int AMOUNT_OF_SPACE_IN_TAB = 3;
//\endcond

        private static int CalculateXAdvancement(int spaceWidth, bool isMonospaceFont, int unicode) {
            switch (unicode) {
                // ensp
                case '\u2002': {
                    return isMonospaceFont ? 0 : (NON_MONO_SPACE_ENSP_WIDTH - spaceWidth);
                }

                // emsp
                case '\u2003': {
                    return isMonospaceFont ? 0 : (FontProgram.UNITS_NORMALIZATION - spaceWidth);
                }

                // thinsp
                case '\u2009': {
                    return isMonospaceFont ? 0 : (NON_MONO_SPACE_THINSP_WIDTH - spaceWidth);
                }

                case '\t': {
                    return AMOUNT_OF_SPACE_IN_TAB * spaceWidth;
                }

                default: {
                    // Every symbol from EMULATED_WHITESPACES must be handled above
                    throw new InvalidOperationException("Unhandled special whitespace: " + unicode);
                }
            }
        }
    }
}
