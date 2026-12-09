/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Internal {
    /// <summary>Maps source offsets to line and column coordinates.</summary>
    /// <remarks>Maps source offsets to line and column coordinates. Jsoup internal; API subject to change.</remarks>
    public sealed class LineMap {
        private const int InitialLineCapacity = 16;

        private const int CapacityGrowthFactor = 2;

        private static readonly int[] Empty = new int[0];

        private int[] lineStarts = Empty;

        private int size;

        /// <summary>Creates a shared line map for tracked source ranges.</summary>
        public LineMap() {
        }

        /// <summary>Records the source offset immediately after a newline.</summary>
        public void AddLineStart(int pos) {
            // Buffer scans overlap after compaction, so ignore line starts already recorded.
            if (size == 0 || pos > lineStarts[size - 1]) {
                EnsureCapacity(size + 1);
                lineStarts[size++] = pos;
            }
        }

        /// <summary>Trims the backing array after the parse has completed.</summary>
        public void Complete() {
            if (lineStarts.Length != size) {
                lineStarts = size == 0 ? Empty : JavaArrays.CopyOf(lineStarts, size);
            }
        }

        /// <summary>Gets the 1-based line number for a source offset.</summary>
        public int LineNumber(int pos) {
            if (pos < 0) {
                return -1;
            }
            int lineIndex = LineStartIndex(pos);
            // -1 means before the first newline, so line 1. lineStarts[0] is the start of line 2.
            return lineIndex + 2;
        }

        /// <summary>Gets the 1-based column number for a source offset.</summary>
        public int ColumnNumber(int pos) {
            if (pos < 0) {
                return -1;
            }
            int index = LineStartIndex(pos);
            return index == -1 ? pos + 1 : pos - lineStarts[index] + 1;
        }

        /// <summary>Finds the preceding line-start entry for a source offset.</summary>
        private int LineStartIndex(int pos) {
            int index = JavaArrays.BinarySearch(lineStarts, 0, size, pos);
            return index >= 0 ? index : -index - 2;
        }

        /// <summary>Grows line-start storage with a small initial allocation and doubling growth.</summary>
        private void EnsureCapacity(int minSize) {
            if (lineStarts.Length >= minSize) {
                return;
            }
            int newSize = lineStarts.Length == 0 ? InitialLineCapacity : lineStarts.Length * CapacityGrowthFactor;
            if (newSize < minSize) {
                newSize = minSize;
            }
            lineStarts = JavaArrays.CopyOf(lineStarts, newSize);
        }
    }
}
