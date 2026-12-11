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
using iText.IO.Codec;
using iText.IO.Exceptions;
using iText.IO.Source;
using iText.IO.Util;
using iText.Test;

namespace iText.IO.Image {
    [NUnit.Framework.Category("UnitTest")]
    public class TiffTest : ExtendedITextTest {
        private const double DELTA = 1e-5;

        private static readonly ImageMemoryLimit TRUSTED_LZW_LIMITS = new ImageMemoryLimit(512 * 1024 * 1024);

        public static readonly String SOURCE_FOLDER = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/io/image/TiffTest/";

        [NUnit.Framework.Test]
        public virtual void ProcessImageRejectsNonTiffImageTest() {
            ImageData image = ImageDataFactory.CreateRawImage(new byte[0]);
            NUnit.Framework.Assert.Catch<ArgumentException>(() => TiffImageHelper.ProcessImage(image));
        }

        [NUnit.Framework.Test]
        public virtual void ProcessImageRejectsInvalidPageTest() {
            byte[] bytes = File.ReadAllBytes(System.IO.Path.Combine(SOURCE_FOLDER, "group4CompressionImage.tif"));
            TiffImageData image = new TiffImageData(bytes, false, 0, false);
            iText.IO.Exceptions.IOException exception = NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(
                () => TiffImageHelper.ProcessImage(image));
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(IoExceptionMessageConstant.PAGE_NUMBER_MUST_BE_GT_EQ_1
                ), exception.Message);
        }

        [NUnit.Framework.Test]
        public virtual void ProcessDirectTiffImageTest() {
            byte[] bytes = File.ReadAllBytes(System.IO.Path.Combine(SOURCE_FOLDER, "group4CompressionImage.tif"));
            TiffImageData image = new TiffImageData(bytes, false, 1, true);
            TiffImageHelper.ProcessImage(image);
            NUnit.Framework.Assert.AreEqual(1024, image.GetWidth(), 0);
            NUnit.Framework.Assert.AreEqual(768, image.GetHeight(), 0);
            NUnit.Framework.Assert.IsTrue(image.IsInverted());
            NUnit.Framework.Assert.AreEqual(RawImageData.CCITTG4, image.GetTypeCcitt());
        }

        [NUnit.Framework.Test]
        public virtual void OpenTiff1() {
            byte[] imageBytes = StreamUtil.InputStreamToArray(FileUtil.GetInputStreamForFile(SOURCE_FOLDER + "WP_20140410_001.tif"
                ));
            // Test a more specific entry point
            ImageData img = ImageDataFactory.CreateTiff(imageBytes, false, 1, false, TRUSTED_LZW_LIMITS);
            NUnit.Framework.Assert.AreEqual(2592, img.GetWidth(), 0);
            NUnit.Framework.Assert.AreEqual(1456, img.GetHeight(), 0);
            NUnit.Framework.Assert.AreEqual(8, img.GetBpc());
        }

        [NUnit.Framework.Test]
        public virtual void OpenTiff2() {
            // Test a more specific entry point
            String sourceFile = SOURCE_FOLDER + "WP_20140410_001_gray.tiff";
            CreateTiff(sourceFile, 8, 2592D, 1456D);
        }

        [NUnit.Framework.Test]
        public virtual void OpenTiff3() {
            ImageData img = ImageDataFactory.Create(SOURCE_FOLDER + "WP_20140410_001_monochrome.tiff");
            NUnit.Framework.Assert.AreEqual(2592, img.GetWidth(), 0);
            NUnit.Framework.Assert.AreEqual(1456, img.GetHeight(), 0);
            NUnit.Framework.Assert.AreEqual(8, img.GetBpc());
        }

        [NUnit.Framework.Test]
        public virtual void OpenTiff4() {
            ImageData img = ImageDataFactory.Create(SOURCE_FOLDER + "WP_20140410_001_negate.tiff", TRUSTED_LZW_LIMITS);
            NUnit.Framework.Assert.AreEqual(2592, img.GetWidth(), 0);
            NUnit.Framework.Assert.AreEqual(1456, img.GetHeight(), 0);
            NUnit.Framework.Assert.AreEqual(8, img.GetBpc());
        }

        [NUnit.Framework.Test]
        public virtual void OpenTiff5() {
            ImageData img = ImageDataFactory.Create(SOURCE_FOLDER + "WP_20140410_001_year1900.tiff", TRUSTED_LZW_LIMITS
                );
            NUnit.Framework.Assert.AreEqual(2592, img.GetWidth(), 0);
            NUnit.Framework.Assert.AreEqual(1456, img.GetHeight(), 0);
            NUnit.Framework.Assert.AreEqual(8, img.GetBpc());
        }

        [NUnit.Framework.Test]
        public virtual void OpenTiff6() {
            ImageData img = ImageDataFactory.Create(SOURCE_FOLDER + "WP_20140410_001_year1980.tiff", TRUSTED_LZW_LIMITS
                );
            NUnit.Framework.Assert.AreEqual(2592, img.GetWidth(), 0);
            NUnit.Framework.Assert.AreEqual(1456, img.GetHeight(), 0);
            NUnit.Framework.Assert.AreEqual(8, img.GetBpc());
        }

        [NUnit.Framework.Test]
        public virtual void CumulativeLzwAllocationsStayWithinConfiguredQuotaTest() {
            ImageData image = ImageDataFactory.Create(SOURCE_FOLDER + "WP_20140410_001_negate.tiff", new ImageMemoryLimit
                (200 * 1024 * 1024));
            NUnit.Framework.Assert.IsTrue(image.GetImageMemoryQuota().GetUsedSize() <= 200 * 1024 * 1024);
            NUnit.Framework.Assert.AreEqual(2592, image.GetWidth(), 0);
            NUnit.Framework.Assert.AreEqual(1456, image.GetHeight(), 0);
        }

        [NUnit.Framework.Test]
        public virtual void GetStringDataFromTiff() {
            byte[] bytes = File.ReadAllBytes(System.IO.Path.Combine(SOURCE_FOLDER, "img_cmyk.tif"));
            RandomAccessFileOrArray stream = new RandomAccessFileOrArray(new RandomAccessSourceFactory().CreateSource(
                bytes));
            TIFFDirectory dir = new TIFFDirectory(stream, 0, new ImageMemoryQuota(stream.Length(), ImageMemoryLimit.DEFAULT
                ));
            String[] stringArray = new String[] { "iText? 7.1.7-SNAPSHOT ?2000-2019 iText Group NV (AGPL-version)\u0000"
                 };
            NUnit.Framework.Assert.AreEqual(stringArray, dir.GetField(305).GetAsStrings());
        }

        [NUnit.Framework.Test]
        public virtual void TiffFieldShortAccessorTest() {
            TIFFField shortField = new TIFFField(2, TIFFField.TIFF_SHORT, 1, new char[] { (char)0xffff });
            NUnit.Framework.Assert.AreEqual(65535, shortField.GetAsInt(0));
        }

        [NUnit.Framework.Test]
        public virtual void TiffFieldRationalAccessorTest() {
            TIFFField rationalField = new TIFFField(3, TIFFField.TIFF_RATIONAL, 1, new long[][] { new long[] { 3, 2 } }
                );
            NUnit.Framework.Assert.AreEqual(1.5, rationalField.GetAsDouble(0), DELTA);
        }

        [NUnit.Framework.Test]
        public virtual void TiffFieldSignedRationalAccessorTest() {
            TIFFField signedRationalField = new TIFFField(4, TIFFField.TIFF_SRATIONAL, 1, new int[][] { new int[] { -3
                , 2 } });
            NUnit.Framework.Assert.AreEqual(-1.5f, signedRationalField.GetAsFloat(0), DELTA);
        }

        [NUnit.Framework.Test]
        public virtual void TiffDirectoryMetadataAndPageCountTest() {
            byte[] bytes = File.ReadAllBytes(System.IO.Path.Combine(SOURCE_FOLDER, "img_cmyk.tif"));
            RandomAccessFileOrArray stream = new RandomAccessFileOrArray(new RandomAccessSourceFactory().CreateSource(
                bytes));
            TIFFDirectory directory = new TIFFDirectory(stream, 0, new ImageMemoryQuota(stream.Length(), ImageMemoryLimit
                .DEFAULT));
            NUnit.Framework.Assert.AreEqual(1, TiffImageData.GetNumberOfPages(bytes));
            NUnit.Framework.Assert.IsTrue(directory.GetNumEntries() > 0);
            NUnit.Framework.Assert.IsTrue(directory.IsTagPresent(305));
            NUnit.Framework.Assert.IsNotNull(directory.GetField(305));
            NUnit.Framework.Assert.AreEqual(directory.GetNumEntries(), directory.GetFields().Length);
            NUnit.Framework.Assert.AreEqual(4, directory.GetFieldAsLong(277));
            NUnit.Framework.Assert.IsTrue(directory.GetTags().Length > 0);
            NUnit.Framework.Assert.AreEqual(0, directory.GetNextIFDOffset());
        }

        [NUnit.Framework.Test]
        public virtual void TiffImageHelperLoadsAdditionalFixture() {
            ImageData image = ImageDataFactory.Create(SOURCE_FOLDER + "img_cmyk.tif");
            NUnit.Framework.Assert.AreEqual(ImageType.TIFF, image.GetOriginalType());
            NUnit.Framework.Assert.AreEqual(8, image.GetBpc());
            NUnit.Framework.Assert.AreEqual(4, image.GetColorEncodingComponentsNumber());
        }

        [NUnit.Framework.Test]
        public virtual void Group3CompressionCreateTiffImageTest() {
            String sourceFile = SOURCE_FOLDER + "group3CompressionImage.tif";
            CreateTiff(sourceFile, 1, 1024D, 768D);
        }

        [NUnit.Framework.Test]
        public virtual void Group3CompressionBECreateTiffImageTest() {
            String sourceFile = SOURCE_FOLDER + "group3CompressionImageBE.tif";
            CreateTiff(sourceFile, 1, 1024D, 768D);
        }

        [NUnit.Framework.Test]
        public virtual void Group3Compression2DCreateTiffImageTest() {
            String sourceFile = SOURCE_FOLDER + "group3CompressionImage2d.tif";
            CreateTiff(sourceFile, 1, 1024D, 768D);
        }

        [NUnit.Framework.Test]
        public virtual void Group3CompressionEolErrorCreateTiffImageTest() {
            String sourceFile = SOURCE_FOLDER + "group3CompressionImageWithEolError.tif";
            Exception e = NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => CreateTiff(sourceFile, 1
                , 1024D, 768D));
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(IoExceptionMessageConstant.CANNOT_READ_TIFF_IMAGE
                ), e.Message);
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(IoExceptionMessageConstant.ALL_FILL_BITS_PRECEDING_EOL_CODE_MUST_BE_0
                ), e.InnerException.Message);
        }

        [NUnit.Framework.Test]
        public virtual void Group3CompressionCreateImageDataTest() {
            String sourceFile = SOURCE_FOLDER + "group3CompressionImage.tif";
            ImageData img = ImageDataFactory.Create(UrlUtil.ToURL(SOURCE_FOLDER + "group3CompressionImage.tif"));
            NUnit.Framework.Assert.AreEqual(1024, img.GetWidth(), 0);
            NUnit.Framework.Assert.AreEqual(768, img.GetHeight(), 0);
            NUnit.Framework.Assert.AreEqual(1, img.GetBpc());
        }

        [NUnit.Framework.Test]
        public virtual void Group4CompressionTiffImageTest() {
            String sourceFile = SOURCE_FOLDER + "group4CompressionImage.tif";
            CreateTiff(sourceFile, 1, 1024D, 768D);
        }

        [NUnit.Framework.Test]
        public virtual void AdobeDeflateCompression1BitMinIsBlackTest() {
            String sourceFile = SOURCE_FOLDER + "adobeDeflateCompression1BitMinIsBlack.tif";
            CreateTiff(sourceFile, 1, 1024D, 768D);
        }

        [NUnit.Framework.Test]
        public virtual void AdobeDeflateCompression1BitMinIsWhiteTest() {
            String sourceFile = SOURCE_FOLDER + "adobeDeflateCompression1BitMinIsWhite.tif";
            CreateTiff(sourceFile, 1, 1024D, 768D);
        }

        [NUnit.Framework.Test]
        public virtual void AdobeDeflateCompression8BitMinIsBlackTest() {
            String sourceFile = SOURCE_FOLDER + "adobeDeflateCompression8BitMinIsBlack.tif";
            CreateTiff(sourceFile, 8, 1024D, 768D);
        }

        [NUnit.Framework.Test]
        public virtual void AdobeDeflateCompression8BitMinIsWhiteTest() {
            String sourceFile = SOURCE_FOLDER + "adobeDeflateCompression8BitMinIsWhite.tif";
            CreateTiff(sourceFile, 8, 1024D, 768D);
        }

        [NUnit.Framework.Test]
        public virtual void AdobeDeflateCompression8BitRgbTest() {
            String sourceFile = SOURCE_FOLDER + "adobeDeflateCompression8BitRgb.tif";
            CreateTiff(sourceFile, 8, 1024D, 768D);
        }

        [NUnit.Framework.Test]
        public virtual void AdobeDeflateComp16BitMinIsBlackCreateTiffTest() {
            // TODO: DEVSIX-5791 (update test when support for adobeDeflate compression tiff image will be realized)
            Exception e = NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => ImageDataFactory.CreateTiff
                (UrlUtil.ToURL(SOURCE_FOLDER + "adobeDeflateCompression16BitMinIsBlack.tif"), false, 1, false));
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(IoExceptionMessageConstant.CANNOT_READ_TIFF_IMAGE
                ), e.Message);
        }

        [NUnit.Framework.Test]
        public virtual void AdobeDeflateComp16BitMinIsBlackCreateImageTest() {
            // TODO: DEVSIX-5791 (update test when support for adobeDeflate compression tiff image will be realized)
            Exception e = NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => ImageDataFactory.Create(
                UrlUtil.ToURL(SOURCE_FOLDER + "adobeDeflateCompression16BitMinIsBlack.tif")));
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(IoExceptionMessageConstant.CANNOT_READ_TIFF_IMAGE
                ), e.Message);
        }

        [NUnit.Framework.Test]
        public virtual void AdobeDeflateComp16BitMinIsWhiteCreateTiffTest() {
            // TODO: DEVSIX-5791 (update test when support for adobeDeflate compression tiff image will be realized)
            Exception e = NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => ImageDataFactory.CreateTiff
                (UrlUtil.ToURL(SOURCE_FOLDER + "adobeDeflateCompression16BitMinIsWhite.tif"), false, 1, false));
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(IoExceptionMessageConstant.CANNOT_READ_TIFF_IMAGE
                ), e.Message);
        }

        [NUnit.Framework.Test]
        public virtual void AdobeDeflateComp16BitMinIsWhiteCreateImageTest() {
            // TODO: DEVSIX-5791 (update test when support for adobeDeflate compression tiff image will be realized)
            Exception e = NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => ImageDataFactory.Create(
                UrlUtil.ToURL(SOURCE_FOLDER + "adobeDeflateCompression16BitMinIsWhite.tif")));
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(IoExceptionMessageConstant.CANNOT_READ_TIFF_IMAGE
                ), e.Message);
        }

        [NUnit.Framework.Test]
        public virtual void AdobeDeflateCompression16BitRgbCreateTiffTest() {
            // TODO: DEVSIX-5791 (update test when support for adobeDeflate compression tiff image will be realized)
            Exception e = NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => ImageDataFactory.CreateTiff
                (UrlUtil.ToURL(SOURCE_FOLDER + "adobeDeflateCompression16BitRgb.tif"), false, 1, false));
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(IoExceptionMessageConstant.CANNOT_READ_TIFF_IMAGE
                ), e.Message);
        }

        [NUnit.Framework.Test]
        public virtual void AdobeDeflateCompression16BitRgbCreateImageTest() {
            // TODO: DEVSIX-5791 (update test when support for adobeDeflate compression tiff image will be realized)
            Exception e = NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => ImageDataFactory.Create(
                UrlUtil.ToURL(SOURCE_FOLDER + "adobeDeflateCompression16BitRgb.tif")));
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(IoExceptionMessageConstant.CANNOT_READ_TIFF_IMAGE
                ), e.Message);
        }

        [NUnit.Framework.Test]
        public virtual void CcittRleCompressionTest() {
            String sourceFile = SOURCE_FOLDER + "ccittRleCompression.tif";
            CreateTiff(sourceFile, 1, 1024D, 768D);
        }

        [NUnit.Framework.Test]
        public virtual void DeflateCompression8BitRgbTest() {
            String sourceFile = SOURCE_FOLDER + "deflateCompression8BitRgb.tif";
            CreateTiff(sourceFile, 8, 1024D, 768D);
        }

        [NUnit.Framework.Test]
        public virtual void DeflateCompression8BitPaletteTest() {
            String sourceFile = SOURCE_FOLDER + "deflateCompression8BitPalette.tif";
            CreateTiff(sourceFile, 8, 1024D, 768D);
        }

        [NUnit.Framework.Test]
        public virtual void JpegCompression8BitYcbcrTest() {
            String sourceFile = SOURCE_FOLDER + "jpegCompression8BitYcbcr.tif";
            CreateTiff(sourceFile, 8, 1024D, 768D);
        }

        [NUnit.Framework.Test]
        public virtual void OldJpegCompression8BitYcbcrTest() {
            String sourceFile = SOURCE_FOLDER + "oldJpegCompression8BitYcbcr.tif";
            CreateTiff(sourceFile, 8, 1024D, 768D);
        }

        [NUnit.Framework.Test]
        public virtual void LzwCompression8BitRgbTest() {
            String sourceFile = SOURCE_FOLDER + "lzwCompression8BitRgb.tif";
            CreateTiff(sourceFile, 8, 1024D, 768D);
        }

        [NUnit.Framework.Test]
        public virtual void LzwCompression8BitPaletteTest() {
            String sourceFile = SOURCE_FOLDER + "lzwCompression8BitPalette.tif";
            CreateTiff(sourceFile, 8, 1024D, 768D);
        }

        [NUnit.Framework.Test]
        public virtual void PackbitsCompression8BitMinIsBlackTest() {
            String sourceFile = SOURCE_FOLDER + "packbitsCompression8BitMinIsBlack.tif";
            CreateTiff(sourceFile, 8, 1024D, 768D);
        }

        [NUnit.Framework.Test]
        public virtual void PackbitsCompression8BitMinIsWhiteTest() {
            String sourceFile = SOURCE_FOLDER + "packbitsCompression8BitMinIsWhite.tif";
            CreateTiff(sourceFile, 8, 1024D, 768D);
        }

        private static void CreateTiff(String sourceFile, int bpc, double width, double height) {
            ImageData img = ImageDataFactory.CreateTiff(UrlUtil.ToURL(sourceFile), false, 1, false);
            NUnit.Framework.Assert.AreEqual(bpc, img.GetBpc(), DELTA);
            NUnit.Framework.Assert.AreEqual(width, img.GetWidth(), DELTA);
            NUnit.Framework.Assert.AreEqual(height, img.GetHeight(), DELTA);
        }
    }
}
