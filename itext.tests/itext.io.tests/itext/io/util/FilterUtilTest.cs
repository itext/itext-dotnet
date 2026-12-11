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
using System.IO;
using iText.Commons.Internal.Runtime;
using iText.Commons.Utils;
using iText.IO.Codec;
using iText.IO.Exceptions;
using iText.IO.Image;
using iText.IO.Source;
using iText.Test;

namespace iText.IO.Util {
    [NUnit.Framework.Category("UnitTest")]
    public class FilterUtilTest : ExtendedITextTest {
        private const int MAX_DECOMPRESSED_SIZE = 1024 * 1024;

        private static readonly ImageMemoryLimit TEST_MEMORY_LIMIT = new ImageMemoryLimit(MAX_DECOMPRESSED_SIZE);

        [NUnit.Framework.Test]
        public virtual void EmptyFlateDecodeTest() {
            NUnit.Framework.Assert.AreEqual(new byte[0], FilterUtil.FlateDecode(new byte[0]));
        }

        [NUnit.Framework.Test]
        public virtual void LegacyFlateDecodeTest() {
            byte[] compressed = CompressZeros(32);
            byte[] truncated = JavaUtil.ArraysCopyOf(compressed, compressed.Length - 1);
            NUnit.Framework.Assert.AreEqual(new byte[32], FilterUtil.FlateDecode(truncated));
        }

        [NUnit.Framework.Test]
        public virtual void InflateDataTest() {
            byte[] compressed = CompressZeros(5);
            byte[] inflated = new byte[5];
            FilterUtil.InflateData(compressed, inflated);
            NUnit.Framework.Assert.AreEqual(new byte[5], inflated);
        }

        [NUnit.Framework.Test]
        public virtual void InflateDataRejectsMalformedDataTest() {
            NUnit.Framework.Assert.AreEqual(IoExceptionMessageConstant.CANNOT_INFLATE_TIFF_IMAGE, NUnit.Framework.Assert.Catch
                <iText.IO.Exceptions.IOException>(() => FilterUtil.InflateData(new byte[] { 1, 2, 3 }, new byte[5])).Message
                );
        }

        [NUnit.Framework.Test]
        public virtual void InflaterInputStreamDispatchesDataTest() {
            byte[] compressed = CompressZeros(17);
            using (Stream inflater = FilterUtil.GetInflaterInputStream(new MemoryStream(compressed))) {
                NUnit.Framework.Assert.AreEqual(new byte[17], StreamUtil.InputStreamToArray(inflater));
            }
        }

        [NUnit.Framework.Test]
        public virtual void ExplicitQuotaIsSharedTest() {
            byte[] compressed = CompressZeros(32);
            ImageMemoryQuota quota = new ImageMemoryQuota(compressed.Length, new ImageMemoryLimit(10_000));
            long before = quota.GetUsedSize();
            NUnit.Framework.Assert.AreEqual(new byte[32], FilterUtil.FlateDecode(compressed, true, quota));
            long afterFirst = quota.GetUsedSize();
            NUnit.Framework.Assert.AreEqual(new byte[32], FilterUtil.FlateDecode(compressed, true, quota));
            NUnit.Framework.Assert.IsTrue(quota.GetUsedSize() > afterFirst);
            NUnit.Framework.Assert.IsTrue(afterFirst > before);
        }

        [NUnit.Framework.Test]
        public virtual void MalformedFlateWithSmallQuotaTest() {
            byte[] compressed = CompressZeros(1);
            NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => FilterUtil.FlateDecode(compressed, true
                , new ImageMemoryQuota(1)));
        }

        [NUnit.Framework.Test]
        public virtual void FlateDecodeTest() {
            byte[] expected = new byte[8192];
            byte[] compressed = CompressZeros(expected.Length);
            NUnit.Framework.Assert.AreEqual(expected, FilterUtil.FlateDecode(compressed, false, new ImageMemoryQuota(compressed
                .Length, ImageMemoryLimit.DEFAULT)));
            NUnit.Framework.Assert.AreEqual(expected, FilterUtil.FlateDecode(compressed, true, new ImageMemoryQuota(compressed
                .Length, ImageMemoryLimit.DEFAULT)));
        }

        [NUnit.Framework.Test]
        public virtual void CorruptedFlateDecodeTest() {
            byte[] compressed = CompressZeros(1024);
            byte[] truncated = JavaUtil.ArraysCopyOf(compressed, compressed.Length - 4);
            NUnit.Framework.Assert.IsNull(FilterUtil.FlateDecode(truncated, true, new ImageMemoryQuota(truncated.Length
                , ImageMemoryLimit.DEFAULT)));
            NUnit.Framework.Assert.AreEqual(new byte[1024], FilterUtil.FlateDecode(truncated, false, new ImageMemoryQuota
                (truncated.Length, ImageMemoryLimit.DEFAULT)));
        }

        [NUnit.Framework.Test]
        public virtual void FlateDecodeAtLimitTest() {
            byte[] compressed = CompressZeros(256);
            ImageMemoryQuota quota = new ImageMemoryQuota(compressed.Length, ImageMemoryLimit.DEFAULT);
            FilterUtil.FlateDecode(compressed, true, quota);
            byte[] decoded = FilterUtil.FlateDecode(compressed, true, quota);
            NUnit.Framework.Assert.IsNotNull(decoded);
            NUnit.Framework.Assert.AreEqual(256, decoded.Length);
            NUnit.Framework.Assert.IsTrue(quota.GetUsedSize() > compressed.Length);
        }

        [NUnit.Framework.Test]
        public virtual void StrictFlateDecodeOverLimitTest() {
            byte[] compressed = CompressZeros(MAX_DECOMPRESSED_SIZE + 1);
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(IoExceptionMessageConstant.IMAGE_ALLOCATION_EXCEEDS_LIMIT
                , TEST_MEMORY_LIMIT.GetMaxAllocationSize()), NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException
                >(() => FilterUtil.FlateDecode(compressed, true, new ImageMemoryQuota(MAX_DECOMPRESSED_SIZE))).Message
                );
        }

        [NUnit.Framework.Test]
        public virtual void LenientFlateDecodeOverLimitTest() {
            byte[] compressed = CompressZeros(MAX_DECOMPRESSED_SIZE + 1);
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(IoExceptionMessageConstant.IMAGE_ALLOCATION_EXCEEDS_LIMIT
                , TEST_MEMORY_LIMIT.GetMaxAllocationSize()), NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException
                >(() => FilterUtil.FlateDecode(compressed, false, new ImageMemoryQuota(MAX_DECOMPRESSED_SIZE))).Message
                );
        }

        [NUnit.Framework.Test]
        public virtual void OversizedPngIccProfileTest() {
            MemoryStream png = new MemoryStream();
            PngWriter writer = new PngWriter(png);
            writer.WriteHeader(1, 1, 8, 2);
            MemoryStream profile = new MemoryStream();
            profile.Write(new byte[] { (byte)'I', (byte)'C', (byte)'C', 0, 0 });
            profile.Write(CompressZeros(MAX_DECOMPRESSED_SIZE + 1));
            writer.WriteChunk("iCCP".GetBytes(System.Text.Encoding.ASCII), profile.ToArray());
            writer.WriteChunk("IDAT".GetBytes(System.Text.Encoding.ASCII), CompressZeros(4));
            writer.WriteEnd();
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(IoExceptionMessageConstant.IMAGE_ALLOCATION_EXCEEDS_LIMIT
                , TEST_MEMORY_LIMIT.GetMaxAllocationSize()), NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException
                >(() => ImageDataFactory.Create(png.ToArray(), TEST_MEMORY_LIMIT)).Message);
        }

        private static byte[] CompressZeros(int size) {
            MemoryStream compressed = new MemoryStream();
            using (DeflaterOutputStream deflater = new DeflaterOutputStream(compressed)) {
                byte[] buffer = new byte[8192];
                for (int remaining = size; remaining > 0; remaining -= Math.Min(remaining, buffer.Length)) {
                    deflater.Write(buffer, 0, Math.Min(remaining, buffer.Length));
                }
            }
            return compressed.ToArray();
        }
    }
}
