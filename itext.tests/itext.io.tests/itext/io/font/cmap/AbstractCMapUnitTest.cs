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
using iText.Commons.Internal.Runtime;
using iText.Commons.Utils;
using iText.Test;
using iText.Test.Attributes;

namespace iText.IO.Font.Cmap {
    [NUnit.Framework.Category("UnitTest")]
    public class AbstractCMapUnitTest : ExtendedITextTest {
        [NUnit.Framework.Test]
        public virtual void RangeOfMaxSizeIsAllowedTest() {
            AbstractCMapUnitTest.TestDummyCMap cmap = new AbstractCMapUnitTest.TestDummyCMap();
            // 3-byte codes: the limit is on the number of codes in the range, not on the code length
            cmap.AddRange(Str(0x00, 0x00, 0x00), Str(0x00, 0xFF, 0xFF), new CMapObject(CMapObject.NUMBER, 0));
            NUnit.Framework.Assert.AreEqual(65536, cmap.marks.Count);
        }

        [NUnit.Framework.Test]
        [LogMessage(iText.IO.Logs.IoLogMessageConstant.CMAP_RANGE_IS_TOO_LARGE)]
        public virtual void RangeOverMaxSizeIsRejectedTest() {
            AbstractCMapUnitTest.TestDummyCMap cmap = new AbstractCMapUnitTest.TestDummyCMap();
            CMapObject code = new CMapObject(CMapObject.NUMBER, 0);
            cmap.AddRange(Str(0x00, 0x00, 0x00), Str(0x01, 0x00, 0x00), code);
            NUnit.Framework.Assert.IsTrue(cmap.marks.IsEmpty());
        }

        [NUnit.Framework.Test]
        public virtual void NarrowFourByteRangeCrossingSignBoundaryTest() {
            AbstractCMapUnitTest.TestDummyCMap cmap = new AbstractCMapUnitTest.TestDummyCMap();
            // The range is tiny, but start is positive and end is negative if interpreted as a signed int
            cmap.AddRange(Str(0x7F, 0xFF, 0xFF, 0xFF), Str(0x80, 0x00, 0x00, 0x00), new CMapObject(CMapObject.NUMBER, 
                0));
            NUnit.Framework.Assert.AreEqual(JavaUtil.ArraysAsList(Str(0x7F, 0xFF, 0xFF, 0xFF), Str(0x80, 0x00, 0x00, 0x00
                )), cmap.marks);
        }

        /// <summary>Converts unsigned byte values to a string with one char per byte, which is how codes are passed around in CMaps.
        ///     </summary>
        private static String Str(params int[] unsignedBytes) {
            StringBuilder sb = new StringBuilder();
            foreach (int b in unsignedBytes) {
                sb.Append((char)b);
            }
            return sb.ToString();
        }

        /// <summary>
        /// Minimalistic
        /// <see cref="AbstractCMap"/>
        /// that only records the chars passed to
        /// <see cref="AddChar(System.String, CMapObject)"/>.
        /// </summary>
        private class TestDummyCMap : AbstractCMap {
//\cond DO_NOT_DOCUMENT
            internal readonly IList<String> marks = new List<String>();
//\endcond

//\cond DO_NOT_DOCUMENT
            internal override void AddChar(String passedChar, CMapObject code) {
                marks.Add(passedChar);
            }
//\endcond
        }
    }
}
