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
using System.IO;
using iText.Commons.Internal.Runtime;
using iText.Commons.Utils;
using iText.IO.Exceptions;
using iText.IO.Source;
using iText.Test;

namespace iText.IO.Image {
    [NUnit.Framework.Category("UnitTest")]
    public class ImageDecoderLimitsTest : ExtendedITextTest {
        private static readonly String SOURCE_FOLDER = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/io/image/ImageDecoderLimitsTest/";

        [NUnit.Framework.TestCaseSource("MalformedHeaderData")]
        public virtual void MalformedHeaderTest(String filename) {
            byte[] data = Read(filename);
            NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => ImageDataFactory.Create(data));
            NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => ImageDataFactory.Create(SOURCE_FOLDER 
                + filename));
        }

        [NUnit.Framework.Test]
        public virtual void TruncatedJpeg2000HeaderTest() {
            byte[] data = new byte[] { 0, 0, 0, 12, (byte)'j', (byte)'P', (byte)' ', (byte)' ', 0x0d, 0x0a, (byte)0x87
                , 0x0a, 0, 0, 0 };
            iText.IO.Exceptions.IOException exception = NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(
                () => ImageDataFactory.CreateJpeg2000(data));
            NUnit.Framework.Assert.IsTrue(exception.InnerException is EndOfStreamException);
        }

        [NUnit.Framework.Test]
        public virtual void OversizedTiffStripTest() {
            byte[] data = TiffHeader(1, 2, int.MaxValue);
            NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => ImageDataFactory.Create(data));
        }

        [NUnit.Framework.Test]
        public virtual void PngWrappedPositiveSizeTest() {
            byte[] data = Read("png_oom.png");
            PutInt(data, 16, 65536);
            PutInt(data, 20, 65536);
            iText.IO.Exceptions.IOException exception = NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(
                () => ImageDataFactory.Create(data));
            NUnit.Framework.Assert.AreEqual(IoExceptionMessageConstant.PNG_IMAGE_EXCEPTION, exception.Message);
        }

        [NUnit.Framework.Test]
        public virtual void BmpDimensionProductOverflowTest() {
            byte[] data = Read("bmp_oom.bmp");
            PutIntLittleEndian(data, 18, 50_000);
            PutIntLittleEndian(data, 22, 50_000);
            iText.IO.Exceptions.IOException exception = NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(
                () => ImageDataFactory.Create(data));
            NUnit.Framework.Assert.AreEqual(IoExceptionMessageConstant.IMAGE_ALLOCATION_EXCEEDS_INT_CALCULATION, exception
                .Message);
        }

        [NUnit.Framework.Test]
        public virtual void BmpPaletteOverflowTest() {
            byte[] data = Read("bmp_oom.bmp");
            PutIntLittleEndian(data, 18, 1);
            PutIntLittleEndian(data, 22, 1);
            PutIntLittleEndian(data, 10, int.MaxValue);
            NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => ImageDataFactory.Create(data));
        }

        [NUnit.Framework.Test]
        public virtual void TiffUnsignedCountTest() {
            byte[] data = Read("tiff_oom.tif");
            PutIntLittleEndian(data, 14, -1);
            NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => ImageDataFactory.Create(data, true));
        }

        [NUnit.Framework.Test]
        public virtual void Jbig2TruncatedReferencesTest() {
            byte[] data = Read("jbig2_oom.jb2");
            PutInt(data, 18, unchecked((int)(0xe0000100)));
            NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => ImageDataFactory.Create(data));
        }

        [NUnit.Framework.Test]
        public virtual void InvalidJpegSegmentLengthTest() {
            byte[] data = Read("jpeg_oob.jpg");
            data[4] = 0;
            data[5] = 1;
            NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => ImageDataFactory.Create(data));
        }

        private static IEnumerable<Object[]> MalformedHeaderData() {
            return JavaUtil.ArraysAsList(new Object[] { "bmp_oom.bmp" }, new Object[] { "bmp_neg.bmp" }, new Object[] 
                { "gif_oom.gif" }, new Object[] { "gif_neg.gif" }, new Object[] { "png_oom.png" }, new Object[] { "jbig2_oom.jb2"
                 }, new Object[] { "jbig2_neg.jb2" }, new Object[] { "tiff_oom.tif" });
        }

        private static byte[] Read(String filename) {
            return File.ReadAllBytes(System.IO.Path.Combine(SOURCE_FOLDER + filename));
        }

        private static byte[] TiffHeader(int width, int height, int stripSize) {
            ByteArrayOutputStream header = new ByteArrayOutputStream(99);
            header.Write('I');
            header.Write('I');
            WriteShortLittleEndian(header, 42);
            WriteIntLittleEndian(header, 8);
            WriteShortLittleEndian(header, 7);
            int[][] fields = new int[][] { new int[] { 256, 4, width }, new int[] { 257, 4, height }, new int[] { 258, 
                3, 8 }, new int[] { 262, 3, 1 }, new int[] { 273, 4, 98 }, new int[] { 278, 4, 1 }, new int[] { 279, 4
                , stripSize } };
            foreach (int[] field in fields) {
                WriteShortLittleEndian(header, field[0]);
                WriteShortLittleEndian(header, field[1]);
                WriteIntLittleEndian(header, 1);
                WriteIntLittleEndian(header, field[2]);
            }
            WriteIntLittleEndian(header, 0);
            return header.ToArray();
        }

        private static void PutInt(byte[] data, int offset, int value) {
            data[offset] = (byte)((int)(((uint)value) >> 24));
            data[offset + 1] = (byte)((int)(((uint)value) >> 16));
            data[offset + 2] = (byte)((int)(((uint)value) >> 8));
            data[offset + 3] = (byte)value;
        }

        private static void PutIntLittleEndian(byte[] data, int offset, int value) {
            data[offset] = (byte)value;
            data[offset + 1] = (byte)((int)(((uint)value) >> 8));
            data[offset + 2] = (byte)((int)(((uint)value) >> 16));
            data[offset + 3] = (byte)((int)(((uint)value) >> 24));
        }

        private static void WriteIntLittleEndian(ByteArrayOutputStream output, int value) {
            output.Write(value);
            output.Write((int)(((uint)value) >> 8));
            output.Write((int)(((uint)value) >> 16));
            output.Write((int)(((uint)value) >> 24));
        }

        private static void WriteShortLittleEndian(ByteArrayOutputStream output, int value) {
            output.Write(value);
            output.Write((int)(((uint)value) >> 8));
        }
    }
}
