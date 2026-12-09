/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Text;
using Org.Jsoup.Internal;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Nodes {
    /// <summary>A Range tracks the source offsets where a Node starts or ends.</summary>
    /// <remarks>
    /// A Range tracks the source offsets where a Node starts or ends. Line and column coordinates are derived from the
    /// line map retained during parsing. To track these positions, enable
    /// <see cref="Org.Jsoup.Parser.Parser.SetTrackPosition(bool)"/>
    /// before parsing.
    /// </remarks>
    /// <seealso cref="Node.SourceRange()"/>
    /// <since>1.15.2</since>
    public class Range {
        // sentinels
        private static readonly LineMap UnsetLineMap = new LineMap();

        private static readonly int[] UnsetAttrRanges = new int[0];

        private static readonly Org.Jsoup.Nodes.Range.Position UntrackedPos = new Org.Jsoup.Nodes.Range.Position(-
            1, -1, -1);

        private static readonly Org.Jsoup.Nodes.Range Untracked = new Org.Jsoup.Nodes.Range();

        private readonly LineMap lineMap;

        private readonly int startPos;

        private readonly int endPos;

        /// <summary>Creates the untracked source range sentinel.</summary>
        private Range() {
            lineMap = UnsetLineMap;
            startPos = -1;
            endPos = -1;
        }

        /// <summary>Creates a new Range from source offsets.</summary>
        private Range(LineMap lineMap, int startPos, int endPos) {
            this.lineMap = lineMap;
            if (startPos < 0 || endPos < 0) {
                throw new ArgumentException("Range positions must be non-negative");
            }
            this.startPos = startPos;
            this.endPos = endPos;
        }

        /// <summary>Deprecated parser-internal source range setup method, retained for source compatibility.</summary>
        /// <remarks>
        /// Deprecated parser-internal source range setup method, retained for source compatibility. The line and column values
        /// in the supplied Positions are not retained; they are derived from source offsets. If either supplied Position is
        /// untracked, this Range will also be untracked.
        /// </remarks>
        /// <param name="start">the start position</param>
        /// <param name="end">the end position</param>
        [System.ObsoleteAttribute(@"Use parser position tracking instead. Will be removed in jsoup 1.24.1.")]
        public Range(Org.Jsoup.Nodes.Range.Position start, Org.Jsoup.Nodes.Range.Position end) {
            iText.Sharpen.Runtime.JavaObjects.RequireNonNull(start);
            iText.Sharpen.Runtime.JavaObjects.RequireNonNull(end);
            if (start.pos < -1 || end.pos < -1) {
                throw new ArgumentException("Range positions must be non-negative, or -1 for untracked");
            }
            if (start.pos == -1 || end.pos == -1) {
                lineMap = UnsetLineMap;
                startPos = -1;
                endPos = -1;
            }
            else {
                lineMap = new LineMap();
                startPos = start.pos;
                endPos = end.pos;
            }
        }

        /// <summary>Get the start position of this range, with 1-based line and column coordinates.</summary>
        /// <returns>the start position.</returns>
        public virtual Org.Jsoup.Nodes.Range.Position Start() {
            return startPos == -1 ? UntrackedPos : GetPosition(startPos);
        }

        /// <summary>Get the starting source offset of this range.</summary>
        /// <returns>the 0-based start source offset.</returns>
        /// <since>1.17.1</since>
        public virtual int StartPos() {
            return startPos;
        }

        /// <summary>Get the end position of this range, with 1-based line and column coordinates.</summary>
        /// <returns>the end position.</returns>
        public virtual Org.Jsoup.Nodes.Range.Position End() {
            return endPos == -1 ? UntrackedPos : GetPosition(endPos);
        }

        /// <summary>Get the ending source offset of this range.</summary>
        /// <returns>the 0-based ending source offset.</returns>
        /// <since>1.17.1</since>
        public virtual int EndPos() {
            return endPos;
        }

        /// <summary>Test if this range has source offsets available.</summary>
        /// <returns>
        /// true if this range has source offsets, false otherwise (and all fields will be
        /// <c>-1</c>
        /// ).
        /// </returns>
        public virtual bool IsTracked() {
            return startPos != -1;
        }

        /// <summary>Checks if the range represents a node that was implicitly created / closed.</summary>
        /// <remarks>
        /// Checks if the range represents a node that was implicitly created / closed.
        /// <para />For example, with HTML of
        /// <c>&lt;p&gt;One&lt;p&gt;Two</c>
        /// , both
        /// <c>p</c>
        /// elements will have an explicit
        /// <see cref="Node.SourceRange()"/>
        /// but an implicit
        /// <see cref="Element.EndSourceRange()"/>
        /// marking the end position, as neither
        /// have closing
        /// <c>&lt;/p&gt;</c>
        /// tags. The TextNodes will have explicit sourceRanges.
        /// <para />A range is considered implicit if its start and end positions are the same.
        /// </remarks>
        /// <returns>true if the range is tracked and its start and end positions are the same, false otherwise.</returns>
        /// <since>1.17.1</since>
        public virtual bool IsImplicit() {
            return IsTracked() && startPos == endPos;
        }

        /// <summary>Creates a Position from a source offset and this Range's line map.</summary>
        private Org.Jsoup.Nodes.Range.Position GetPosition(int pos) {
            return new Org.Jsoup.Nodes.Range.Position(pos, lineMap.LineNumber(pos), lineMap.ColumnNumber(pos));
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Retrieves the start source range for a given Node.</summary>
        /// <param name="node">the node to retrieve the position for</param>
        /// <returns>the Range, or the Untracked (-1) position if tracking is disabled.</returns>
        internal static Org.Jsoup.Nodes.Range OfStart(Node node) {
            Range.Spans rangeSpans = node.Spans();
            return rangeSpans != null ? rangeSpans.SourceRange() : Untracked;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Retrieves the end source range for a given Element.</summary>
        /// <param name="element">the element to retrieve the end tag position for</param>
        /// <returns>the Range, or the Untracked (-1) position if tracking is disabled.</returns>
        internal static Org.Jsoup.Nodes.Range OfEnd(Element element) {
            Range.Spans rangeSpans = element.Spans();
            return rangeSpans != null ? rangeSpans.EndSourceRange() : Untracked;
        }
//\endcond

        public override bool Equals(Object o) {
            if (this == o) {
                return true;
            }
            if (o == null || GetType() != o.GetType()) {
                return false;
            }
            Org.Jsoup.Nodes.Range range = (Org.Jsoup.Nodes.Range)o;
            return startPos == range.startPos && endPos == range.endPos;
        }

        public override int GetHashCode() {
            int result = startPos;
            result = 31 * result + endPos;
            return result;
        }

        /// <summary>
        /// Gets a String representation of this Range, in the format
        /// <c>line,column:pos-line,column:pos</c>.
        /// </summary>
        /// <returns>a String</returns>
        public override String ToString() {
            StringBuilder sb = StringUtil.BorrowBuilder().Append(Start()).Append('-').Append(End());
            return StringUtil.ReleaseBuilder(sb);
        }

        /// <summary>A Position describes a source offset and its line and column coordinates.</summary>
        /// <remarks>
        /// A Position describes a source offset and its line and column coordinates. Positions are available when position
        /// tracking is enabled with
        /// <see cref="Org.Jsoup.Parser.Parser.SetTrackPosition(bool)"/>
        /// before parsing.
        /// </remarks>
        /// <seealso cref="Node.SourceRange()"/>
        public class Position {
//\cond DO_NOT_DOCUMENT
            internal readonly int pos;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal readonly int lineNumber;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal readonly int columnNumber;
//\endcond

            /// <summary>Deprecated parser-internal position setup method, retained for source compatibility.</summary>
            /// <remarks>
            /// Deprecated parser-internal position setup method, retained for source compatibility. Position objects are
            /// normally derived from a Range's retained source offsets.
            /// </remarks>
            /// <param name="pos">position index</param>
            /// <param name="lineNumber">line number</param>
            /// <param name="columnNumber">column number</param>
            [System.ObsoleteAttribute(@"Use parser position tracking instead. Will be removed in jsoup 1.24.1.")]
            public Position(int pos, int lineNumber, int columnNumber) {
                this.pos = pos;
                this.lineNumber = lineNumber;
                this.columnNumber = columnNumber;
            }

            /// <summary>Gets the position index (0-based) of the original input source that this Position was read at.</summary>
            /// <remarks>
            /// Gets the position index (0-based) of the original input source that this Position was read at. This tracks the
            /// total number of characters read into the source at this position, regardless of the number of preceding lines.
            /// </remarks>
            /// <returns>
            /// the position, or
            /// <c>-1</c>
            /// if untracked.
            /// </returns>
            public virtual int Pos() {
                return pos;
            }

            /// <summary>Gets the line number (1-based) of the original input source that this Position was read at.</summary>
            /// <returns>
            /// the line number, or
            /// <c>-1</c>
            /// if untracked.
            /// </returns>
            public virtual int LineNumber() {
                return lineNumber;
            }

            /// <summary>Gets the cursor number (1-based) of the original input source that this Position was read at.</summary>
            /// <remarks>
            /// Gets the cursor number (1-based) of the original input source that this Position was read at. The cursor number
            /// resets to 1 on every new line.
            /// </remarks>
            /// <returns>
            /// the cursor number, or
            /// <c>-1</c>
            /// if untracked.
            /// </returns>
            public virtual int ColumnNumber() {
                return columnNumber;
            }

            /// <summary>Test if this position was tracked during parsing.</summary>
            /// <returns>
            /// true if this was tracked during parsing, false otherwise (and all fields will be
            /// <c>-1</c>
            /// ).
            /// </returns>
            public virtual bool IsTracked() {
                return pos != -1;
            }

            /// <summary>
            /// Gets a String presentation of this Position, in the format
            /// <c>line,column:pos</c>.
            /// </summary>
            /// <returns>a String</returns>
            public override String ToString() {
                StringBuilder sb = StringUtil.BorrowBuilder().Append(lineNumber).Append(',').Append(columnNumber).Append(':'
                    ).Append(pos);
                return StringUtil.ReleaseBuilder(sb);
            }

            public override bool Equals(Object o) {
                if (this == o) {
                    return true;
                }
                if (o == null || GetType() != o.GetType()) {
                    return false;
                }
                Org.Jsoup.Nodes.Range.Position position = (Org.Jsoup.Nodes.Range.Position)o;
                if (pos != position.pos) {
                    return false;
                }
                if (lineNumber != position.lineNumber) {
                    return false;
                }
                return columnNumber == position.columnNumber;
            }

            public override int GetHashCode() {
                return iText.Sharpen.Runtime.JavaObjects.Hash(pos, lineNumber, columnNumber);
            }
        }

        public class AttributeRange {
//\cond DO_NOT_DOCUMENT
            internal static readonly Org.Jsoup.Nodes.Range.AttributeRange UntrackedAttr = new Org.Jsoup.Nodes.Range.AttributeRange
                ();
//\endcond

//\cond DO_NOT_DOCUMENT
            internal readonly LineMap lineMap;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal readonly int nameStartPos;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal readonly int nameEndPos;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal readonly int valueStartPos;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal readonly int valueEndPos;
//\endcond

            /// <summary>Creates the untracked attribute source range sentinel.</summary>
            private AttributeRange() {
                lineMap = UnsetLineMap;
                nameStartPos = -1;
                nameEndPos = -1;
                valueStartPos = -1;
                valueEndPos = -1;
            }

//\cond DO_NOT_DOCUMENT
            /// <summary>Creates a new AttributeRange from source offsets.</summary>
            internal AttributeRange(LineMap lineMap, int nameStartPos, int nameEndPos, int valueStartPos, int valueEndPos
                ) {
                this.lineMap = lineMap;
                if (nameStartPos < 0 || nameEndPos < 0 || valueStartPos < 0 || valueEndPos < 0) {
                    throw new ArgumentException("Attribute range positions must be non-negative");
                }
                this.nameStartPos = nameStartPos;
                this.nameEndPos = nameEndPos;
                this.valueStartPos = valueStartPos;
                this.valueEndPos = valueEndPos;
            }
//\endcond

            /// <summary>Deprecated parser-internal source range setup method, retained for source compatibility.</summary>
            /// <remarks>
            /// Deprecated parser-internal source range setup method, retained for source compatibility. Source ranges are
            /// normally produced by enabling parser position tracking before parsing. If either supplied Range is untracked,
            /// this AttributeRange will also be untracked.
            /// </remarks>
            [System.ObsoleteAttribute(@"Use parser position tracking instead. Will be removed in jsoup 1.24.1.")]
            public AttributeRange(Org.Jsoup.Nodes.Range nameRange, Org.Jsoup.Nodes.Range valueRange) {
                iText.Sharpen.Runtime.JavaObjects.RequireNonNull(nameRange);
                iText.Sharpen.Runtime.JavaObjects.RequireNonNull(valueRange);
                if (!nameRange.IsTracked() || !valueRange.IsTracked()) {
                    lineMap = UnsetLineMap;
                    nameStartPos = -1;
                    nameEndPos = -1;
                    valueStartPos = -1;
                    valueEndPos = -1;
                }
                else {
                    lineMap = nameRange.lineMap;
                    nameStartPos = nameRange.startPos;
                    nameEndPos = nameRange.endPos;
                    valueStartPos = valueRange.startPos;
                    valueEndPos = valueRange.endPos;
                }
            }

            /// <summary>Get the source range for the attribute's name.</summary>
            public virtual Org.Jsoup.Nodes.Range NameRange() {
                return IsTracked() ? new Org.Jsoup.Nodes.Range(lineMap, nameStartPos, nameEndPos) : Org.Jsoup.Nodes.Range.
                    Untracked;
            }

            /// <summary>Get the source range for the attribute's value.</summary>
            public virtual Org.Jsoup.Nodes.Range ValueRange() {
                return IsTracked() ? new Org.Jsoup.Nodes.Range(lineMap, valueStartPos, valueEndPos) : Org.Jsoup.Nodes.Range
                    .Untracked;
            }

            /// <summary>Tests if this attribute range has tracked name and value offsets.</summary>
            /// <returns>true if the attribute's name and value ranges were tracked; false otherwise.</returns>
            /// <since>1.23.1</since>
            public virtual bool IsTracked() {
                return nameStartPos != -1;
            }

            /// <summary>
            /// Get a String representation of this Attribute range, in the form
            /// <c>line,column:pos-line,column:pos=line,column:pos-line,column:pos</c>
            /// (name start - name end = val start - val end)
            /// </summary>
            public override String ToString() {
                StringBuilder sb = StringUtil.BorrowBuilder().Append(NameRange()).Append('=').Append(ValueRange());
                return StringUtil.ReleaseBuilder(sb);
            }

            public override bool Equals(Object o) {
                if (this == o) {
                    return true;
                }
                if (o == null || GetType() != o.GetType()) {
                    return false;
                }
                Org.Jsoup.Nodes.Range.AttributeRange that = (Org.Jsoup.Nodes.Range.AttributeRange)o;
                if (nameStartPos != that.nameStartPos) {
                    return false;
                }
                if (nameEndPos != that.nameEndPos) {
                    return false;
                }
                if (valueStartPos != that.valueStartPos) {
                    return false;
                }
                return valueEndPos == that.valueEndPos;
            }

            public override int GetHashCode() {
                int result = nameStartPos;
                result = 31 * result + nameEndPos;
                result = 31 * result + valueStartPos;
                result = 31 * result + valueEndPos;
                return result;
            }
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Internal range span storage attached to a Node or Attributes object.</summary>
        /// <remarks>
        /// Internal range span storage attached to a Node or Attributes object.
        /// <para />Unset records use
        /// <c>-1</c>
        /// ; once written, a node, end-tag, or attribute range record is complete.
        /// </remarks>
        internal sealed class Spans {
            private const int AttrRangeWidth = 4;

            private LineMap lineMap = UnsetLineMap;

            private int nodeStartPos = -1;

            private int nodeEndPos = -1;

            private int endTagStartPos = -1;

            private int endTagEndPos = -1;

            private int[] attrRanges = UnsetAttrRanges;

//\cond DO_NOT_DOCUMENT
            /// <summary>Gets the node start source range.</summary>
            internal Org.Jsoup.Nodes.Range SourceRange() {
                return Range(nodeStartPos, nodeEndPos);
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            /// <summary>Gets the element end tag source range.</summary>
            internal Org.Jsoup.Nodes.Range EndSourceRange() {
                return Range(endTagStartPos, endTagEndPos);
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            /// <summary>Sets the node start source range.</summary>
            internal void SourceRange(LineMap lineMap, int startPos, int endPos) {
                UseLineMap(lineMap);
                nodeStartPos = startPos;
                nodeEndPos = endPos;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            /// <summary>Sets the element end tag source range.</summary>
            internal void EndSourceRange(LineMap lineMap, int startPos, int endPos) {
                UseLineMap(lineMap);
                endTagStartPos = startPos;
                endTagEndPos = endPos;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            /// <summary>Clears the end-tag range when a parser-created element is recreated from an earlier start token.</summary>
            internal void ClearEndSourceRange() {
                endTagStartPos = -1;
                endTagEndPos = -1;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            /// <summary>Gets the source ranges for an attribute slot.</summary>
            internal Org.Jsoup.Nodes.Range.AttributeRange AttributeRange(int index) {
                if (index < 0) {
                    return Org.Jsoup.Nodes.Range.AttributeRange.UntrackedAttr;
                }
                int[] ranges = attrRanges;
                int nameIndex = AttrNameStartIndex(index);
                int valueIndex = AttrValueStartIndex(index);
                int valueEndIndex = valueIndex + 1;
                if (valueEndIndex >= ranges.Length) {
                    return Org.Jsoup.Nodes.Range.AttributeRange.UntrackedAttr;
                }
                int nameStart = ranges[nameIndex];
                int nameEnd = ranges[nameIndex + 1];
                int valueStart = ranges[valueIndex];
                int valueEnd = ranges[valueEndIndex];
                if (nameStart == -1) {
                    return Org.Jsoup.Nodes.Range.AttributeRange.UntrackedAttr;
                }
                return new Org.Jsoup.Nodes.Range.AttributeRange(lineMap, nameStart, nameEnd, valueStart, valueEnd);
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            /// <summary>Sets the source ranges for an attribute slot.</summary>
            internal void AttributeRange(int index, Org.Jsoup.Nodes.Range.AttributeRange range) {
                AttributeRange(index, range.lineMap, range.nameStartPos, range.nameEndPos, range.valueStartPos, range.valueEndPos
                    );
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            /// <summary>Sets source range offsets for an attribute slot.</summary>
            internal void AttributeRange(int index, LineMap lineMap, int nameStart, int nameEnd, int valueStart, int valueEnd
                ) {
                if (nameStart < 0 || nameEnd < 0 || valueStart < 0 || valueEnd < 0) {
                    throw new ArgumentException("Attribute range positions must be non-negative");
                }
                UseLineMap(lineMap);
                int nameIndex = AttrNameStartIndex(index);
                int valueIndex = AttrValueStartIndex(index);
                EnsureAttributeCapacity(valueIndex + 2);
                attrRanges[nameIndex] = nameStart;
                attrRanges[nameIndex + 1] = nameEnd;
                attrRanges[valueIndex] = valueStart;
                attrRanges[valueIndex + 1] = valueEnd;
            }
//\endcond

            /// <summary>Retains the first line map and rejects mixed-source ranges.</summary>
            private void UseLineMap(LineMap lineMap) {
                if (this.lineMap == UnsetLineMap) {
                    this.lineMap = lineMap;
                }
                else {
                    if (this.lineMap != lineMap) {
                        throw new ArgumentException("Source ranges must come from the same parse");
                    }
                }
            }

//\cond DO_NOT_DOCUMENT
            /// <summary>Removes an attribute slot and shifts following source ranges.</summary>
            internal void RemoveAttributeRange(int index) {
                if (index < 0) {
                    return;
                }
                int[] ranges = attrRanges;
                int removeIndex = AttrNameStartIndex(index);
                if (removeIndex >= ranges.Length) {
                    return;
                }
                int nextIndex = removeIndex + AttrRangeWidth;
                int shifted = ranges.Length - nextIndex;
                if (shifted > 0) {
                    Array.Copy(ranges, nextIndex, ranges, removeIndex, shifted);
                }
                JavaArrays.Fill(ranges, ranges.Length - AttrRangeWidth, ranges.Length, -1);
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            /// <summary>Returns a copy whose source range arrays can mutate independently.</summary>
            internal Range.Spans Copy() {
                Range.Spans copy = new Range.Spans();
                copy.lineMap = lineMap;
                copy.nodeStartPos = nodeStartPos;
                copy.nodeEndPos = nodeEndPos;
                copy.endTagStartPos = endTagStartPos;
                copy.endTagEndPos = endTagEndPos;
                copy.attrRanges = attrRanges.Length == 0 ? UnsetAttrRanges : (int[])attrRanges.Clone();
                return copy;
            }
//\endcond

            /// <summary>Grows attribute range storage to hold the requested slot count.</summary>
            private void EnsureAttributeCapacity(int minLength) {
                if (attrRanges.Length >= minLength) {
                    return;
                }
                int oldLength = attrRanges.Length;
                attrRanges = JavaArrays.CopyOf(attrRanges, minLength);
                JavaArrays.Fill(attrRanges, oldLength, attrRanges.Length, -1);
            }

            /// <summary>Creates a Range from stored offsets.</summary>
            private Org.Jsoup.Nodes.Range Range(int startPos, int endPos) {
                if (startPos == -1) {
                    return Org.Jsoup.Nodes.Range.Untracked;
                }
                return new Org.Jsoup.Nodes.Range(lineMap, startPos, endPos);
            }

            /// <summary>Maps an attribute slot to its stored name range start slot.</summary>
            private static int AttrNameStartIndex(int index) {
                return index * AttrRangeWidth;
            }

            /// <summary>Maps an attribute slot to its stored value range start slot.</summary>
            private static int AttrValueStartIndex(int index) {
                return index * AttrRangeWidth + 2;
            }

            public override bool Equals(Object o) {
                if (this == o) {
                    return true;
                }
                if (o == null || GetType() != o.GetType()) {
                    return false;
                }
                Range.Spans spans = (Range.Spans)o;
                return nodeStartPos == spans.nodeStartPos && nodeEndPos == spans.nodeEndPos && endTagStartPos == spans.endTagStartPos
                     && endTagEndPos == spans.endTagEndPos && JavaArrays.Equals(attrRanges, spans.attrRanges);
            }

            public override int GetHashCode() {
                int result = iText.Sharpen.Runtime.JavaObjects.Hash(nodeStartPos, nodeEndPos, endTagStartPos, endTagEndPos
                    );
                result = 31 * result + JavaArrays.HashCode(attrRanges);
                return result;
            }
        }
//\endcond
    }
}
