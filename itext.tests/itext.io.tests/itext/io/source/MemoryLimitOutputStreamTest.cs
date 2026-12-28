/*
This file is part of the iText (R) project.
Copyright (c) 1998-2027 Apryse Group NV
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
using iText.Commons.Internal.Runtime;
using iText.Commons.Utils;
using iText.IO.Exceptions;
using iText.IO.Image;
using iText.Test;

namespace iText.IO.Source {
    [NUnit.Framework.Category("UnitTest")]
    public class MemoryLimitOutputStreamTest : ExtendedITextTest {
        [NUnit.Framework.Test]
        public virtual void CumulativeGrowthAndCopyTest() {
            ImageMemoryQuota quota = new ImageMemoryQuota(1, ImageMemoryLimit.DEFAULT);
            MemoryLimitOutputStream stream = new MemoryLimitOutputStream(quota);
            stream.Write(new byte[33], 0, 33);
            NUnit.Framework.Assert.IsTrue(quota.GetUsedSize() > 1);
            NUnit.Framework.Assert.AreEqual(33, stream.ToArray().Length);
            NUnit.Framework.Assert.IsTrue(quota.GetUsedSize() >= stream.Length);
            stream.JReset();
            stream.Write(new byte[33], 0, 33);
            stream.Write(2);
            NUnit.Framework.Assert.AreEqual(34, stream.ToArray().Length);
            NUnit.Framework.Assert.IsTrue(quota.GetUsedSize() >= stream.Length);
            NUnit.Framework.Assert.AreEqual(34, stream.Length);
        }

        [NUnit.Framework.Test]
        public virtual void ToByteArrayAccountsForCopiedArrayTest() {
            ImageMemoryQuota quota = new ImageMemoryQuota(1, new ImageMemoryLimit(34));
            MemoryLimitOutputStream stream = new MemoryLimitOutputStream(quota);
            stream.Write(new byte[33], 0, 33);
            NUnit.Framework.Assert.AreEqual(33, stream.Length);
            NUnit.Framework.Assert.AreEqual(34, quota.GetUsedSize());
            NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => stream.ToArray());
        }

        [NUnit.Framework.Test]
        public virtual void ToByteArrayTest() {
            ImageMemoryQuota quota = new ImageMemoryQuota(1, new ImageMemoryLimit(100));
            MemoryLimitOutputStream stream = new MemoryLimitOutputStream(quota);
            byte[] data = new byte[] { 1, 2, 3 };
            stream.Write(data, 0, data.Length);
            NUnit.Framework.Assert.AreEqual(data, stream.ToArray());
            NUnit.Framework.Assert.AreEqual(7, quota.GetUsedSize());
        }

        [NUnit.Framework.Test]
        public virtual void ResetRetainsQuotaAccountingTest() {
            ImageMemoryQuota quota = new ImageMemoryQuota(1, new ImageMemoryLimit(100));
            MemoryLimitOutputStream stream = new MemoryLimitOutputStream(quota);
            stream.Write(new byte[8], 0, 8);
            stream.JReset();
            stream.Write(new byte[4], 0, 4);
            NUnit.Framework.Assert.AreEqual(4, stream.Length);
            NUnit.Framework.Assert.AreEqual(13, quota.GetUsedSize());
        }

        [NUnit.Framework.Test]
        public virtual void WriteNegativeOffsetRejectedTest() {
            MemoryLimitOutputStream stream = new MemoryLimitOutputStream(new ImageMemoryQuota(1, new ImageMemoryLimit(
                10)));
            NUnit.Framework.Assert.Catch<IndexOutOfRangeException>(() => stream.Write(new byte[1], -1, 1));
        }

        [NUnit.Framework.Test]
        public virtual void WriteInvalidRangeRejectedTest() {
            MemoryLimitOutputStream stream = new MemoryLimitOutputStream(new ImageMemoryQuota(1, new ImageMemoryLimit(
                10)));
            byte[] data = new byte[3];
            NUnit.Framework.Assert.Catch<IndexOutOfRangeException>(() => stream.Write(data, 4, 0));
            NUnit.Framework.Assert.Catch<IndexOutOfRangeException>(() => stream.Write(data, 0, -1));
            NUnit.Framework.Assert.Catch<IndexOutOfRangeException>(() => stream.Write(data, 2, 2));
        }

        [NUnit.Framework.Test]
        public virtual void WriteEmptyRangeDoesNotChangeStreamTest() {
            MemoryLimitOutputStream stream = new MemoryLimitOutputStream(new ImageMemoryQuota(1, new ImageMemoryLimit(
                10)));
            stream.Write(new byte[] { 1, 2, 3 }, 3, 0);
            NUnit.Framework.Assert.AreEqual(0, stream.Length);
        }

        [NUnit.Framework.Test]
        public virtual void CapacityGrowthIsClampedToMaximumTest() {
            MemoryLimitOutputStream stream = new MemoryLimitOutputStream(new ImageMemoryQuota(1, new ImageMemoryLimit(
                34)));
            stream.Write(new byte[33], 0, 33);
            NUnit.Framework.Assert.AreEqual(33, stream.Length);
        }

        [NUnit.Framework.Test]
        public virtual void WriteArrayExceedingMaximumRejectedTest() {
            MemoryLimitOutputStream stream = new MemoryLimitOutputStream(new ImageMemoryQuota(1, new ImageMemoryLimit(
                3)));
            NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => stream.Write(new byte[4], 0, 4));
            NUnit.Framework.Assert.AreEqual(0, stream.Length);
        }

        [NUnit.Framework.Test]
        public virtual void WriteSingleByteAtExactLimitTest() {
            MemoryLimitOutputStream stream = new MemoryLimitOutputStream(new ImageMemoryQuota(1, new ImageMemoryLimit(
                3)));
            stream.Write(1);
            stream.Write(2);
            NUnit.Framework.Assert.AreEqual(2, stream.Length);
        }

        [NUnit.Framework.Test]
        public virtual void MaxSizeSingleByteWritesTest() {
            int maxSize = 100;
            MemoryLimitOutputStream stream = new MemoryLimitOutputStream(new ImageMemoryQuota(0, new ImageMemoryLimit(
                maxSize)));
            for (int i = 0; i < maxSize; i++) {
                stream.Write(0);
            }
            NUnit.Framework.Assert.AreEqual(maxSize, stream.Length);
            iText.IO.Exceptions.IOException exception = NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(
                () => stream.Write(0));
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(IoExceptionMessageConstant.DURING_DECOMPRESSION_SINGLE_STREAM_OCCUPIED_MORE_MEMORY_THAN_ALLOWED
                , maxSize), exception.Message);
        }

        [NUnit.Framework.Test]
        public virtual void WriteArrayAtExactLimitTest() {
            MemoryLimitOutputStream stream = new MemoryLimitOutputStream(new ImageMemoryQuota(1, new ImageMemoryLimit(
                4)));
            stream.Write(new byte[] { 1, 2, 3 }, 0, 3);
            NUnit.Framework.Assert.AreEqual(3, stream.Length);
        }
    }
}
