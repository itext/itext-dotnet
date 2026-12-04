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
using System.Collections.Generic;

namespace iText.IO.Font.Otf {
    /// <summary>Represents the chaining contextual table component of an OpenType font.</summary>
    /// <typeparam name="T">the contextual rule type stored by this table</typeparam>
    public abstract class ChainingContextualTable<T> : ContextualTable<T>
        where T : ContextualRule {
        /// <summary>Creates a new chaining contextual table.</summary>
        /// <param name="openReader">the OpenType font reader</param>
        /// <param name="lookupFlag">
        /// specifies processing options, e.g. whether to skip base glyphs, marks or
        /// ligatures during glyph substitution or positioning. See
        /// <a href="https://learn.microsoft.com/en-us/typography/opentype/spec/chapter2#lookup-table">Lookup table</a>
        /// </param>
        protected internal ChainingContextualTable(OpenTypeFontTableReader openReader, int lookupFlag)
            : base(openReader, lookupFlag) {
        }

        /// <summary>Returns the matching context rule.</summary>
        /// <param name="line">the glyph line</param>
        /// <returns>the matching context rule</returns>
        public override T GetMatchingContextRule(GlyphLine line) {
            if (line.GetIdx() >= line.GetEnd()) {
                return default(T);
            }
            Glyph g = line.Get(line.GetIdx());
            IList<T> rules = GetSetOfRulesForStartGlyph(g.GetCode());
            foreach (T rule in rules) {
                int lastGlyphIndex = CheckIfContextMatch(line, rule);
                if (lastGlyphIndex != -1 && CheckIfLookaheadContextMatch(line, rule, lastGlyphIndex) && CheckIfBacktrackContextMatch
                    (line, rule)) {
                    line.SetStart(line.GetIdx());
                    line.SetEnd(lastGlyphIndex + 1);
                    return rule;
                }
            }
            return default(T);
        }

        /// <summary>Checks if given glyph line at the given position matches given rule.</summary>
        /// <param name="line">glyph line to be checked</param>
        /// <param name="rule">rule to be compared with a given line</param>
        /// <param name="startIdx">glyph line position</param>
        /// <returns>true if given glyph line at the given position matches given rule</returns>
        protected internal virtual bool CheckIfLookaheadContextMatch(GlyphLine line, T rule, int startIdx) {
            OpenTableLookup.GlyphIndexer gidx = new OpenTableLookup.GlyphIndexer();
            gidx.SetLine(line);
            gidx.SetIdx(startIdx);
            for (int j = 0; j < rule.GetLookaheadContextLength(); ++j) {
                gidx.NextGlyph(openReader, lookupFlag);
                if (gidx.GetGlyph() == null || !rule.IsGlyphMatchesLookahead(gidx.GetGlyph().GetCode(), j)) {
                    return false;
                }
            }
            return true;
        }

        /// <summary>Checks if given glyph line at the given position matches given rule.</summary>
        /// <param name="line">glyph line to be checked</param>
        /// <param name="rule">rule to be compared with a given line</param>
        /// <returns>true if given glyph line matches given rule</returns>
        protected internal virtual bool CheckIfBacktrackContextMatch(GlyphLine line, T rule) {
            OpenTableLookup.GlyphIndexer gidx = new OpenTableLookup.GlyphIndexer();
            gidx.SetLine(line);
            gidx.SetIdx(line.GetIdx());
            for (int j = 0; j < rule.GetBacktrackContextLength(); ++j) {
                gidx.PreviousGlyph(openReader, lookupFlag);
                if (gidx.GetGlyph() == null || !rule.IsGlyphMatchesBacktrack(gidx.GetGlyph().GetCode(), j)) {
                    return false;
                }
            }
            return true;
        }
    }
}
