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
using iText.Commons.Utils;
using iText.IO.Exceptions;
using iText.IO.Util;
using iText.Test;

namespace iText.IO.Image {
    [NUnit.Framework.Category("UnitTest")]
    public class BmpTest : ExtendedITextTest {
        public static readonly String sourceFolder = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/io/image/";

        [NUnit.Framework.Test]
        public virtual void OpenBmp1() {
            ImageData img = ImageDataFactory.Create(sourceFolder + "WP_20140410_001.bmp");
            NUnit.Framework.Assert.AreEqual(2592, img.GetWidth(), 0);
            NUnit.Framework.Assert.AreEqual(1456, img.GetHeight(), 0);
            NUnit.Framework.Assert.AreEqual(8, img.GetBpc());
        }

        [NUnit.Framework.Test]
        public virtual void OpenBmp2() {
            // Test this a more specific entry point
            ImageData img = ImageDataFactory.CreateBmp(UrlUtil.ToURL(sourceFolder + "WP_20140410_001_gray.bmp"), false
                );
            NUnit.Framework.Assert.AreEqual(2592, img.GetWidth(), 0);
            NUnit.Framework.Assert.AreEqual(1456, img.GetHeight(), 0);
            NUnit.Framework.Assert.AreEqual(8, img.GetBpc());
        }

        [NUnit.Framework.Test]
        public virtual void OpenBmp3() {
            String imageFileName = sourceFolder + "WP_20140410_001_monochrome.bmp";
            using (Stream fis = FileUtil.GetInputStreamForFile(imageFileName)) {
                byte[] imageBytes = StreamUtil.InputStreamToArray(fis);
                // Test this a more specific entry point
                ImageData img = ImageDataFactory.CreateBmp(imageBytes, false);
                NUnit.Framework.Assert.AreEqual(2592, img.GetWidth(), 0);
                NUnit.Framework.Assert.AreEqual(1456, img.GetHeight(), 0);
                NUnit.Framework.Assert.AreEqual(1, img.GetBpc());
            }
        }

        [NUnit.Framework.Test]
        public virtual void Open24BitBmpWithoutPalette() {
            ImageData image = ImageDataFactory.CreateBmp(CreateBmp(24), false);
            NUnit.Framework.Assert.AreEqual(1, image.GetWidth(), 0);
            NUnit.Framework.Assert.AreEqual(1, image.GetHeight(), 0);
            NUnit.Framework.Assert.AreEqual(8, image.GetBpc());
        }

        [NUnit.Framework.Test]
        public virtual void OpenIndexedBmpWithoutPalette() {
            iText.IO.Exceptions.IOException exception = NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(
                () => ImageDataFactory.CreateBmp(CreateBmp(8), false));
            NUnit.Framework.Assert.AreEqual(IoExceptionMessageConstant.INCOMPLETE_PALETTE, exception.Message);
        }

        [NUnit.Framework.Test]
        public virtual void OpenTopDown24BitBmpWithDpiTest() {
            byte[] bmp = CreateBmp(2, -2, 24, 0, 70);
            WriteInt(bmp, 38, 11811);
            WriteInt(bmp, 42, 11811);
            // Top-down rows: blue, white, then red, green (BMP stores BGR).
            bmp[70] = 0;
            bmp[71] = 0;
            bmp[72] = (byte)255;
            bmp[73] = (byte)255;
            bmp[74] = (byte)255;
            bmp[75] = (byte)255;
            bmp[76] = 0;
            bmp[77] = 0;
            bmp[78] = (byte)255;
            bmp[79] = 0;
            bmp[80] = (byte)255;
            bmp[81] = 0;
            ImageData image = ImageDataFactory.CreateBmp(bmp, false);
            NUnit.Framework.Assert.AreEqual(2, image.GetWidth(), 0);
            NUnit.Framework.Assert.AreEqual(2, image.GetHeight(), 0);
            NUnit.Framework.Assert.AreEqual(300, image.GetDpiX());
            NUnit.Framework.Assert.AreEqual(300, image.GetDpiY());
            NUnit.Framework.Assert.AreEqual(12, image.GetData().Length);
        }

        [NUnit.Framework.Test]
        public virtual void Open16BitBitfieldsBmpTest() {
            byte[] bmp = CreateBmp(1, 1, 16, 3, 68);
            WriteInt(bmp, 54, 0x7C00);
            WriteInt(bmp, 58, 0x03E0);
            WriteInt(bmp, 62, 0x001F);
            WriteShort(bmp, 68, 0x7C00);
            ImageData image = ImageDataFactory.CreateBmp(bmp, false);
            NUnit.Framework.Assert.AreEqual(1, image.GetWidth(), 0);
            NUnit.Framework.Assert.AreEqual(1, image.GetHeight(), 0);
            NUnit.Framework.Assert.AreEqual(0, image.GetData()[0]);
        }

        [NUnit.Framework.Test]
        public virtual void OpenBmpWithInvalidMagicValueTest() {
            byte[] bmp = CreateBmp(24);
            bmp[0] = (byte)'X';
            ArgumentException exception = NUnit.Framework.Assert.Catch<ArgumentException>(() => ImageDataFactory.CreateBmp
                (bmp, false));
            NUnit.Framework.Assert.AreEqual("BMP image expected.", exception.Message);
        }

        [NUnit.Framework.Test]
        public virtual void OpenBmpWithInvalidCompressionTest() {
            byte[] bmp = CreateBmp(1, 1, 8, 99, 58);
            iText.IO.Exceptions.IOException exception = NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(
                () => ImageDataFactory.CreateBmp(bmp, false));
            NUnit.Framework.Assert.AreEqual(IoExceptionMessageConstant.INVALID_BMP_FILE_COMPRESSION, exception.Message
                );
        }

        [NUnit.Framework.Test]
        public virtual void BmpByteArrayAndUrlConstructorsTest() {
            byte[] bmp = CreateBmp(24);
            ImageData byteImage = ImageDataFactory.CreateBmp(bmp, false);
            ImageData urlImage = ImageDataFactory.CreateBmp(UrlUtil.ToURL(sourceFolder + "WP_20140410_001.bmp"), false
                );
            NUnit.Framework.Assert.AreEqual(ImageType.BMP, byteImage.GetOriginalType());
            NUnit.Framework.Assert.IsFalse(((BmpImageData)byteImage).IsNoHeader());
            NUnit.Framework.Assert.AreEqual(ImageType.BMP, urlImage.GetOriginalType());
            NUnit.Framework.Assert.IsFalse(((BmpImageData)urlImage).IsNoHeader());
            NUnit.Framework.Assert.IsNotNull(urlImage.GetData());
        }

        [NUnit.Framework.Test]
        public virtual void BmpNoHeaderByteArrayTest() {
            byte[] withHeader = CreateBmp(24);
            byte[] withoutHeader = JavaUtil.ArraysCopyOfRange(withHeader, 14, withHeader.Length);
            ImageData image = ImageDataFactory.CreateBmp(withoutHeader, true);
            NUnit.Framework.Assert.IsTrue(((BmpImageData)image).IsNoHeader());
            NUnit.Framework.Assert.AreEqual(1, image.GetWidth(), 0);
            NUnit.Framework.Assert.AreEqual(1, image.GetHeight(), 0);
        }

        [NUnit.Framework.Test]
        public virtual void BmpExplicitMemoryLimitTest() {
            ImageMemoryLimit limits = new ImageMemoryLimit(512 * 1024 * 1024);
            ImageData byteImage = ImageDataFactory.CreateBmp(CreateBmp(24), false, limits);
            ImageData urlImage = ImageDataFactory.CreateBmp(UrlUtil.ToURL(sourceFolder + "WP_20140410_001.bmp"), false
                , limits);
            NUnit.Framework.Assert.AreEqual(limits.GetMaxAllocationSize(), byteImage.GetImageMemoryQuota().GetMaxSize(
                ));
            NUnit.Framework.Assert.AreEqual(limits.GetMaxAllocationSize(), urlImage.GetImageMemoryQuota().GetMaxSize()
                );
        }

        [NUnit.Framework.Test]
        public virtual void BmpLowExplicitMemoryLimitTest() {
            NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => ImageDataFactory.CreateBmp(CreateBmp(24
                ), false, new ImageMemoryLimit(1)));
        }

        [NUnit.Framework.Test]
        public virtual void OpenRle8BmpTest() {
            byte[] bmp = CreateBmp(2, 1, 8, 1, 1078);
            // Palette entries are BGRA; leave them black and encode two pixels with value 1.
            bmp[1078] = 2;
            bmp[1079] = 1;
            bmp[1080] = 0;
            bmp[1081] = 1;
            ImageData image = ImageDataFactory.CreateBmp(bmp, false);
            NUnit.Framework.Assert.AreEqual(2, image.GetWidth(), 0);
            NUnit.Framework.Assert.AreEqual(1, image.GetHeight(), 0);
            NUnit.Framework.Assert.AreEqual(8, image.GetBpc());
            NUnit.Framework.Assert.AreEqual(2, image.GetData().Length);
        }

        [NUnit.Framework.Test]
        public virtual void OpenRle4BmpTest() {
            byte[] bmp = CreateBmp(2, 1, 4, 2, 118);
            bmp[118] = 2;
            bmp[119] = 0x12;
            bmp[120] = 0;
            bmp[121] = 1;
            ImageData image = ImageDataFactory.CreateBmp(bmp, false);
            NUnit.Framework.Assert.AreEqual(2, image.GetWidth(), 0);
            NUnit.Framework.Assert.AreEqual(1, image.GetHeight(), 0);
            NUnit.Framework.Assert.AreEqual(4, image.GetBpc());
            NUnit.Framework.Assert.AreEqual(1, image.GetData().Length);
        }

        [NUnit.Framework.Test]
        public virtual void Open32BitBmpTest() {
            byte[] bmp = CreateBmp(1, 1, 32, 0, 54);
            WriteInt(bmp, 54, 0x00112233);
            ImageData image = ImageDataFactory.CreateBmp(bmp, false);
            NUnit.Framework.Assert.AreEqual(1, image.GetWidth(), 0);
            NUnit.Framework.Assert.AreEqual(1, image.GetHeight(), 0);
            NUnit.Framework.Assert.AreEqual(3, image.GetData().Length);
        }

        [NUnit.Framework.Test]
        public virtual void OpenBmpMalformedHeaderTest() {
            byte[] bmp = CreateBmp(24);
            bmp[0] = (byte)'X';
            BmpImageData image = new BmpImageData(bmp, false);
            iText.IO.Exceptions.IOException exception = NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(
                () => BmpImageHelper.ProcessImage(image));
            NUnit.Framework.Assert.AreEqual(IoExceptionMessageConstant.INVALID_MAGIC_VALUE_FOR_BMP_FILE_MUST_BE_BM, exception
                .Message);
        }

        [NUnit.Framework.Test]
        public virtual void OpenBmpUnsupportedHeaderTest() {
            byte[] bmp = CreateBmp(24);
            WriteInt(bmp, 14, 124);
            NUnit.Framework.Assert.Catch<Exception>(() => ImageDataFactory.CreateBmp(bmp, false));
        }

        [NUnit.Framework.Test]
        public virtual void OpenBmpV3BitfieldsWithAlphaMaskTest() {
            byte[] bmp = CreateBmpWithHeader(1, 1, 32, 3, 56, 74);
            WriteInt(bmp, 54, 0x00FF0000);
            WriteInt(bmp, 58, 0x0000FF00);
            WriteInt(bmp, 62, 0x000000FF);
            WriteInt(bmp, 66, -16777216);
            WriteInt(bmp, 70, 0x00112233);
            ImageData image = ImageDataFactory.CreateBmp(bmp, false);
            NUnit.Framework.Assert.AreEqual(new byte[] { 0x11, 0x22, 0x33 }, image.GetData());
        }

        [NUnit.Framework.Test]
        public virtual void OpenBmpV4Srgb16BitTest() {
            byte[] bmp = CreateBmpWithHeader(1, 1, 16, 0, 108, 122);
            WriteInt(bmp, 54, 0);
            WriteInt(bmp, 58, 0);
            WriteInt(bmp, 62, 0);
            WriteInt(bmp, 66, 0);
            WriteInt(bmp, 70, 1);
            WriteShort(bmp, 122, 0x7C00);
            ImageData image = ImageDataFactory.CreateBmp(bmp, false);
            NUnit.Framework.Assert.AreEqual(1, image.GetWidth(), 0);
            NUnit.Framework.Assert.AreEqual(3, image.GetData().Length);
        }

        [NUnit.Framework.Test]
        public virtual void OpenBmpV4CalibratedColorSpaceIsNotSupportedTest() {
            byte[] bmp = CreateBmpWithHeader(1, 1, 24, 0, 108, 112);
            WriteInt(bmp, 70, 0);
            NUnit.Framework.Assert.Catch<Exception>(() => ImageDataFactory.CreateBmp(bmp, false));
        }

        [NUnit.Framework.Test]
        public virtual void OpenRle8EscapeModesTest() {
            byte[] bmp = CreateBmp(3, 2, 8, 1, 1078);
            byte[] rle = new byte[] { 0, 3, 1, 2, 3, 0, 0, 0, 0, 1 };
            Array.Copy(rle, 0, bmp, 1078, rle.Length);
            WriteInt(bmp, 34, rle.Length);
            ImageData image = ImageDataFactory.CreateBmp(bmp, false);
            NUnit.Framework.Assert.AreEqual(3, image.GetWidth(), 0);
            NUnit.Framework.Assert.AreEqual(2, image.GetHeight(), 0);
            NUnit.Framework.Assert.AreEqual(6, image.GetData().Length);
        }

        [NUnit.Framework.Test]
        public virtual void OpenRle4DeltaModeTest() {
            byte[] bmp = CreateBmp(4, 2, 4, 2, 118);
            byte[] rle = new byte[] { 0, 2, 1, 0, 0, 4, 0x12, 0x34, 0, 1 };
            Array.Copy(rle, 0, bmp, 118, rle.Length);
            WriteInt(bmp, 34, rle.Length);
            ImageData image = ImageDataFactory.CreateBmp(bmp, false);
            NUnit.Framework.Assert.AreEqual(4, image.GetWidth(), 0);
            NUnit.Framework.Assert.AreEqual(2, image.GetHeight(), 0);
            NUnit.Framework.Assert.AreEqual(4, image.GetBpc());
        }

        private static byte[] CreateBmpWithHeader(int width, int height, int bitsPerPixel, int compression, int headerSize
            , int bitmapOffset) {
            byte[] bmp = new byte[Math.Max(bitmapOffset + 16, 122)];
            bmp[0] = (byte)'B';
            bmp[1] = (byte)'M';
            WriteInt(bmp, 2, bmp.Length);
            WriteInt(bmp, 10, bitmapOffset);
            WriteInt(bmp, 14, headerSize);
            WriteInt(bmp, 18, width);
            WriteInt(bmp, 22, height);
            WriteShort(bmp, 26, 1);
            WriteShort(bmp, 28, bitsPerPixel);
            WriteInt(bmp, 30, compression);
            WriteInt(bmp, 34, bmp.Length - bitmapOffset);
            return bmp;
        }

        private static byte[] CreateBmp(int bitsPerPixel) {
            return JavaUtil.ArraysCopyOf(CreateBmp(1, 1, bitsPerPixel, 0, 54), 58);
        }

        private static byte[] CreateBmp(int width, int height, int bitsPerPixel, int compression, int bitmapOffset
            ) {
            byte[] bmp = new byte[Math.Max(bitmapOffset + 16, 70)];
            bmp[0] = (byte)'B';
            bmp[1] = (byte)'M';
            WriteInt(bmp, 2, bmp.Length);
            WriteInt(bmp, 10, bitmapOffset);
            WriteInt(bmp, 14, 40);
            WriteInt(bmp, 18, width);
            WriteInt(bmp, 22, height);
            WriteShort(bmp, 26, 1);
            WriteShort(bmp, 28, bitsPerPixel);
            WriteInt(bmp, 30, compression);
            WriteInt(bmp, 34, bmp.Length - bitmapOffset);
            return bmp;
        }

        private static void WriteShort(byte[] bytes, int offset, int value) {
            bytes[offset] = (byte)value;
            bytes[offset + 1] = (byte)((int)(((uint)value) >> 8));
        }

        private static void WriteInt(byte[] bytes, int offset, int value) {
            WriteShort(bytes, offset, value);
            WriteShort(bytes, offset + 2, (int)(((uint)value) >> 16));
        }
    }
}
