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
using iText.IO.Codec;
using iText.IO.Source;
using iText.IO.Util;
using iText.Test;

namespace iText.IO.Image {
    [NUnit.Framework.Category("UnitTest")]
    public class ImageMemoryLimitTest : ExtendedITextTest {
        private static readonly String SOURCE_FOLDER = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/io/image/";

        private static readonly ImageType[] IMAGE_TYPES = new ImageType[] { ImageType.JPEG, ImageType.PNG, ImageType
            .GIF, ImageType.BMP, ImageType.TIFF, ImageType.WMF, ImageType.PS, ImageType.JPEG2000, ImageType.JBIG2, 
            ImageType.RAW, ImageType.WEBP, ImageType.NONE };

        [NUnit.Framework.Test]
        public virtual void InvalidLimitTest() {
            NUnit.Framework.Assert.Catch<ArgumentException>(() => new ImageMemoryLimit(0));
            NUnit.Framework.Assert.Catch<ArgumentException>(() => new ImageMemoryLimit(-1));
            iText.Test.JUnitAssertions.DoesNotThrow<ImageMemoryLimit>(() => new ImageMemoryLimit(int.MaxValue));
            iText.Test.JUnitAssertions.DoesNotThrow<ImageMemoryLimit>(() => new ImageMemoryLimit(200 * 1024 * 1024 - 1
                ));
            iText.Test.JUnitAssertions.DoesNotThrow<ImageMemoryLimit>(() => new ImageMemoryLimit(100));
        }

        [NUnit.Framework.Test]
        public virtual void UnlimitedLimitTest() {
            NUnit.Framework.Assert.AreEqual(long.MaxValue, ImageMemoryLimit.UNLIMITED.GetMaxAllocationSize());
            ImageMemoryQuota quota = new ImageMemoryQuota(1, ImageMemoryLimit.UNLIMITED);
            NUnit.Framework.Assert.AreEqual(long.MaxValue, quota.GetMaxSize());
            iText.Test.JUnitAssertions.DoesNotThrow<int>(() => quota.AcquireMemory(int.MaxValue));
        }

        [NUnit.Framework.Test]
        public virtual void FiveGigabyteLimitAndLongAccountingTest() {
            long fiveGigabytes = 5L * 1024 * 1024 * 1024;
            ImageMemoryLimit settings = new ImageMemoryLimit(fiveGigabytes);
            ImageMemoryQuota quota = new ImageMemoryQuota(settings.GetMaxAllocationSize());
            NUnit.Framework.Assert.AreEqual(fiveGigabytes, settings.GetMaxAllocationSize());
            NUnit.Framework.Assert.AreEqual(fiveGigabytes, quota.GetMaxSize());
            quota.AcquireMemory(int.MaxValue);
            quota.AcquireMemory(1L * 1024 * 1024 * 1024);
            NUnit.Framework.Assert.AreEqual(int.MaxValue + 1L * 1024 * 1024 * 1024, quota.GetUsedSize());
        }

        [NUnit.Framework.TestCaseSource("PngFormatAwareBoundaryData")]
        public virtual void PngFormatAwareBoundaryTest(int colorType, int bitDepth, int components) {
            int expanded = (((32 * bitDepth * components + 7) / 8) + 1) * 32;
            byte[] bytes = Png(32, 32, colorType, bitDepth, expanded);
            ImageMemoryLimit limits = ImageMemoryLimit.DEFAULT;
            ImageData image = ImageDataFactory.Create(bytes, limits);
            NUnit.Framework.Assert.AreEqual(32, image.GetWidth());
            NUnit.Framework.Assert.AreEqual(new ImageMemoryQuota(bytes.Length, limits, ImageType.PNG).GetMaxSize(), image
                .GetImageMemoryQuota().GetMaxSize());
            if (image.GetImageMask() != null) {
                NUnit.Framework.Assert.AreSame(image.GetImageMemoryQuota(), image.GetImageMask().GetImageMemoryQuota());
            }
            NUnit.Framework.Assert.AreEqual(32, ImageDataFactory.Create(bytes, ImageMemoryLimit.DEFAULT).GetWidth());
            NUnit.Framework.Assert.AreEqual(32, ImageDataFactory.CreatePng(bytes, limits).GetHeight());
        }

        [NUnit.Framework.TestCaseSource("ImageMemoryScaleCoefficientGroupsData")]
        public virtual void ImageMemoryScaleCoefficientGroupsTest(ImageType imageType, int expectedCoefficient) {
            NUnit.Framework.Assert.AreEqual(expectedCoefficient, ImageMemoryLimit.GetMemoryScaleCoefficient(imageType)
                );
        }

        [NUnit.Framework.TestCaseSource("ColorTypePngData")]
        public virtual void SixMegapixelPngTest(int colorType) {
            int components = colorType == 2 ? 3 : 1;
            byte[] bytes = Png(3000, 2000, colorType, 8, (3000 * components + 1) * 2000);
            NUnit.Framework.Assert.AreEqual(3000, ImageDataFactory.Create(bytes, new ImageMemoryLimit(1024 * 1024 * 1024
                )).GetWidth());
        }

        [NUnit.Framework.Test]
        public virtual void EncodedSizeMultiplierLimitsValidPngTest() {
            byte[] bytes = Png(2000, 2000, 2, 16, 12001 * 2000);
            NUnit.Framework.Assert.AreEqual(2000, ImageDataFactory.Create(bytes, new ImageMemoryLimit(1024 * 1024 * 1024
                )).GetWidth());
            ImageMemoryLimit larger = new ImageMemoryLimit(1024 * 1024 * 1024);
            NUnit.Framework.Assert.AreEqual(2000, ImageDataFactory.Create(bytes, larger).GetWidth());
            NUnit.Framework.Assert.AreEqual(2000, ImageDataFactory.Create(bytes, new ImageMemoryLimit(1024 * 1024 * 1024
                )).GetWidth());
        }

        [NUnit.Framework.Test]
        public virtual void PackedBmpTest() {
            int width = 33;
            int height = 32;
            MemoryStream bmp = new MemoryStream(62 + 256);
            bmp.Write('B');
            bmp.Write('M');
            WriteIntLittleEndian(bmp, 62 + 256);
            WriteIntLittleEndian(bmp, 0);
            WriteIntLittleEndian(bmp, 62);
            WriteIntLittleEndian(bmp, 40);
            WriteIntLittleEndian(bmp, width);
            WriteIntLittleEndian(bmp, height);
            WriteShortLittleEndian(bmp, 1);
            WriteShortLittleEndian(bmp, 1);
            WriteIntLittleEndian(bmp, 0);
            WriteIntLittleEndian(bmp, 256);
            WriteIntLittleEndian(bmp, 0);
            WriteIntLittleEndian(bmp, 0);
            WriteIntLittleEndian(bmp, 2);
            WriteIntLittleEndian(bmp, 0);
            WriteIntLittleEndian(bmp, 0);
            WriteIntLittleEndian(bmp, 0x00ffffff);
            bmp.Write(new byte[62 + 256 - bmp.Length]);
            NUnit.Framework.Assert.AreEqual(width, ImageDataFactory.Create(bmp.ToArray(), ImageMemoryLimit.DEFAULT).GetWidth
                ());
        }

        [NUnit.Framework.Test]
        public virtual void TiffDirectoryAndRasterUseSettingsTest() {
            MemoryStream tiff = new MemoryStream(98 + 2048);
            tiff.Write('I');
            tiff.Write('I');
            WriteShortLittleEndian(tiff, 42);
            WriteIntLittleEndian(tiff, 8);
            WriteShortLittleEndian(tiff, 7);
            int[][] fields = new int[][] { new int[] { 256, 4, 64 }, new int[] { 257, 4, 32 }, new int[] { 258, 3, 8 }
                , new int[] { 262, 3, 1 }, new int[] { 273, 4, 98 }, new int[] { 278, 4, 32 }, new int[] { 279, 4, 2048
                 } };
            foreach (int[] field in fields) {
                WriteShortLittleEndian(tiff, field[0]);
                WriteShortLittleEndian(tiff, field[1]);
                WriteIntLittleEndian(tiff, 1);
                WriteIntLittleEndian(tiff, field[2]);
            }
            WriteIntLittleEndian(tiff, 0);
            tiff.Write(new byte[2048]);
            byte[] tiffBytes = tiff.ToArray();
            NUnit.Framework.Assert.AreEqual(64, ImageDataFactory.Create(tiffBytes, ImageMemoryLimit.DEFAULT).GetWidth(
                ));
            NUnit.Framework.Assert.AreEqual(64, ImageDataFactory.Create(tiffBytes, ImageMemoryLimit.DEFAULT).GetWidth(
                ));
        }

        [NUnit.Framework.Test]
        public virtual void FlateUsesExplicitLimitTest() {
            byte[] bytes = Compressed(1025);
            NUnit.Framework.Assert.AreEqual(1025, FilterUtil.FlateDecode(bytes, true, new ImageMemoryQuota()).Length);
        }

        [NUnit.Framework.Test]
        public virtual void CustomLimitIsExactAndIndependentOfImageTypeTest() {
            int customLimit = 100;
            ImageMemoryLimit limits = new ImageMemoryLimit(customLimit);
            foreach (ImageType imageType in IMAGE_TYPES) {
                ImageMemoryQuota quota = new ImageMemoryQuota(1, limits, imageType);
                NUnit.Framework.Assert.AreEqual(customLimit, quota.GetMaxSize(), imageType.ToString());
            }
            NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => new ImageMemoryQuota(101, limits));
        }

        [NUnit.Framework.Test]
        public virtual void QuotaCountBytesRejectsProductOverLimitTest() {
            ImageMemoryQuota quota = new ImageMemoryQuota(10);
            NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => quota.AcquireMemory(2, 6));
            NUnit.Framework.Assert.AreEqual(0, quota.GetUsedSize());
        }

        [NUnit.Framework.Test]
        public virtual void AcquireMemoryRejectsSizeOutsideIntegerRangeTest() {
            ImageMemoryQuota quota = new ImageMemoryQuota(long.MaxValue);
            NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => quota.AcquireMemory((long)int.MaxValue
                 + 1));
            NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => quota.AcquireMemory(-1));
            NUnit.Framework.Assert.AreEqual(0, quota.GetUsedSize());
        }

        [NUnit.Framework.Test]
        public virtual void AcquireMemoryRejectsOperandsOutsideIntegerRangeTest() {
            ImageMemoryQuota quota = new ImageMemoryQuota(long.MaxValue);
            NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => quota.AcquireMemory((long)int.MaxValue
                 + 1, 1));
            NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => quota.AcquireMemory(-1, 1));
            NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => quota.AcquireMemory(1, (long)int.MaxValue
                 + 1));
            NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => quota.AcquireMemory(1, -1));
            NUnit.Framework.Assert.AreEqual(0, quota.GetUsedSize());
        }

        [NUnit.Framework.Test]
        public virtual void QuotaUsesOnlyConfiguredLimit() {
            NUnit.Framework.Assert.AreEqual(100, new ImageMemoryQuota(10, new ImageMemoryLimit(100)).GetMaxSize());
            NUnit.Framework.Assert.AreEqual(200 * 1024 * 1024, new ImageMemoryQuota(10, ImageMemoryLimit.DEFAULT).GetMaxSize
                ());
            NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => new ImageMemoryQuota(101, new ImageMemoryLimit
                (100)));
        }

        [NUnit.Framework.Test]
        public virtual void AllocationsShareOneCumulativeQuotaTest() {
            ImageMemoryLimit settings = ImageMemoryLimit.DEFAULT;
            ImageMemoryQuota quota = new ImageMemoryQuota(10, settings);
            quota.AcquireMemory(40);
            quota.AcquireMemory(25, 2);
            NUnit.Framework.Assert.AreEqual(100, quota.GetUsedSize());
            NUnit.Framework.Assert.AreEqual(200 * 1024 * 1024, quota.GetMaxSize());
            NUnit.Framework.Assert.AreEqual(10, new ImageMemoryQuota(10, settings).GetUsedSize());
        }

        [NUnit.Framework.Test]
        public virtual void RepeatedReadsWithSharedSettingsHaveIndependentQuotasTest() {
            byte[] bytes = Png(8, 8, 6, 8, 33 * 8);
            ImageMemoryLimit settings = ImageMemoryLimit.DEFAULT;
            ImageData first = ImageDataFactory.Create(bytes, settings);
            ImageData second = ImageDataFactory.Create(bytes, settings);
            NUnit.Framework.Assert.AreNotSame(first.GetImageMemoryQuota(), second.GetImageMemoryQuota());
            NUnit.Framework.Assert.AreEqual(first.GetImageMemoryQuota().GetUsedSize(), second.GetImageMemoryQuota().GetUsedSize
                ());
            NUnit.Framework.Assert.AreSame(first.GetImageMemoryQuota(), first.GetImageMask().GetImageMemoryQuota());
        }

        [NUnit.Framework.Test]
        public virtual void MetadataAndPixelsSharequotaTest() {
            ImageMemoryLimit settings = new ImageMemoryLimit(512 * 1024 * 1024);
            NUnit.Framework.Assert.AreEqual(1, ImageDataFactory.Create(PngWithProfiles(1), settings).GetWidth());
            NUnit.Framework.Assert.AreEqual(1, ImageDataFactory.Create(PngWithProfiles(2), settings).GetWidth());
        }

        [NUnit.Framework.TestCaseSource("ImageTypeMemorySpendData")]
        public virtual void ImageTypeMemorySpendTest(String filename, int expectedMemorySpend) {
            byte[] bytes = StreamUtil.InputStreamToArray(FileUtil.GetInputStreamForFile(SOURCE_FOLDER + filename));
            ImageData image = ImageDataFactory.Create(bytes);
            long memorySpend = image.GetImageMemoryQuota().GetUsedSize();
            if (filename.EndsWith(".tif")) {
                // TIFF color images are re-compressed with the runtime's DEFLATE implementation.
                // The output is counted both while writing and when copying it with toByteArray().
                // Exclude both allocations because their sizes differ between Java and .NET.
                memorySpend -= 2L * image.GetData().Length;
            }
            NUnit.Framework.Assert.AreEqual(expectedMemorySpend, memorySpend);
        }

        [NUnit.Framework.Test]
        public virtual void GifFramesShareQuotaTest() {
            MemoryStream bytes = new MemoryStream();
            bytes.Write(new byte[] { (byte)'G', (byte)'I', (byte)'F', (byte)'8', (byte)'9', (byte)'a', 1, 0, 1, 0, (byte
                )128, 0, 0, 0, 0, 0, (byte)255, (byte)255, (byte)255 });
            for (int i = 0; i < 8; ++i) {
                bytes.Write(new byte[] { 0x2c, 0, 0, 0, 0, 1, 0, 1, 0, 0, 2, 2, 0x44, 1, 0 });
            }
            bytes.Write(0x3b);
            byte[] source = bytes.ToArray();
            GifImageData measured = ImageDataFactory.CreateGif(source);
            NUnit.Framework.Assert.AreEqual(8, measured.GetFrames().Count);
            foreach (ImageData frame in measured.GetFrames()) {
                NUnit.Framework.Assert.AreSame(measured.GetImageMemoryQuota(), frame.GetImageMemoryQuota());
            }
            NUnit.Framework.Assert.AreEqual(8, ImageDataFactory.CreateGif(source, ImageMemoryLimit.DEFAULT).GetFrames(
                ).Count);
            NUnit.Framework.Assert.AreEqual(8, ImageDataFactory.CreateGif(source, ImageMemoryLimit.DEFAULT).GetFrames(
                ).Count);
        }

        private static IEnumerable<Object[]> PngFormatAwareBoundaryData() {
            return JavaUtil.ArraysAsList(new Object[] { 0, 1, 1 }, new Object[] { 0, 8, 1 }, new Object[] { 0, 16, 1 }
                , new Object[] { 2, 8, 3 }, new Object[] { 2, 16, 3 }, new Object[] { 4, 8, 2 }, new Object[] { 6, 8, 
                4 });
        }

        private static IEnumerable<Object[]> ImageMemoryScaleCoefficientGroupsData() {
            return JavaUtil.ArraysAsList(new Object[] { ImageType.BMP, 10 }, new Object[] { ImageType.JPEG, 10 }, new 
                Object[] { ImageType.JPEG2000, 10 }, new Object[] { ImageType.JBIG2, 10 }, new Object[] { ImageType.WMF
                , 10 }, new Object[] { ImageType.GIF, 300 }, new Object[] { ImageType.PNG, 300 }, new Object[] { ImageType
                .TIFF, 300 }, new Object[] { ImageType.WEBP, 6500 }, new Object[] { ImageType.NONE, 6500 }, new Object
                [] { ImageType.PS, 6500 }, new Object[] { ImageType.RAW, 6500 });
        }

        private static IEnumerable<Object[]> ColorTypePngData() {
            return JavaUtil.ArraysAsList(new Object[] { 0 }, new Object[] { 2 });
        }

        private static IEnumerable<Object[]> ImageTypeMemorySpendData() {
            return JavaUtil.ArraysAsList(new Object[] { "GifTest/image-2frames.gif", 17300 }, new Object[] { "WP_20140410_001.jpg"
                , 1007247 }, new Object[] { "bee.jpc", 189730 }, new Object[] { "Jbig2Test/image.jb2", 443 }, new Object
                [] { "PngTest/rgb8Bpc.png", 17916 }, new Object[] { "TiffTest/WP_20140410_001.tif", 162810159 });
        }

        private static byte[] PngWithProfiles(int profiles) {
            MemoryStream bytes = new MemoryStream();
            PngWriter writer = new PngWriter(bytes);
            writer.WriteHeader(1, 1, 8, 2);
            for (int i = 0; i < profiles; ++i) {
                MemoryStream profile = new MemoryStream();
                profile.Write(new byte[] { (byte)'I', (byte)'C', (byte)'C', 0, 0 });
                profile.Write(Compressed(4096));
                writer.WriteIccProfile(profile.ToArray());
            }
            writer.WriteData(new byte[4], 4);
            writer.WriteEnd();
            return bytes.ToArray();
        }

        private static byte[] Png(int width, int height, int colorType, int bitDepth, int expanded) {
            MemoryStream bytes = new MemoryStream();
            PngWriter writer = new PngWriter(bytes);
            writer.WriteHeader(width, height, bitDepth, colorType);
            writer.WriteData(new byte[expanded], expanded);
            writer.WriteEnd();
            return bytes.ToArray();
        }

        private static void WriteIntLittleEndian(MemoryStream output, int value) {
            output.Write(value);
            output.Write((int)(((uint)value) >> 8));
            output.Write((int)(((uint)value) >> 16));
            output.Write((int)(((uint)value) >> 24));
        }

        private static void WriteShortLittleEndian(MemoryStream output, int value) {
            output.Write(value);
            output.Write((int)(((uint)value) >> 8));
        }

        private static byte[] Compressed(int size) {
            MemoryStream bytes = new MemoryStream();
            DeflaterOutputStream output = new DeflaterOutputStream(bytes);
            byte[] buffer = new byte[8192];
            for (int remaining = size; remaining > 0; ) {
                int count = Math.Min(remaining, buffer.Length);
                output.Write(buffer, 0, count);
                remaining -= count;
            }
            output.Finish();
            return bytes.ToArray();
        }
    }
}
