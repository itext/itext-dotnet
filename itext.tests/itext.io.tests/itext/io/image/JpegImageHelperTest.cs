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
using iText.IO.Exceptions;
using iText.IO.Util;
using iText.Test;
using iText.Test.Attributes;

namespace iText.IO.Image {
    [NUnit.Framework.Category("UnitTest")]
    public class JpegImageHelperTest : ExtendedITextTest {
        public static readonly String SOURCE_FOLDER = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/io/image/";

        [NUnit.Framework.Test]
        public virtual void ProcessValidJpegSetsImageAttributesTest() {
            using (Stream fis = FileUtil.GetInputStreamForFile(SOURCE_FOLDER + "WP_20140410_001.jpg")) {
                ImageData image = ImageDataFactory.CreateJpeg(StreamUtil.InputStreamToArray(fis));
                NUnit.Framework.Assert.AreEqual("DCTDecode", image.GetFilter());
                NUnit.Framework.Assert.AreEqual(8, image.GetBpc());
                NUnit.Framework.Assert.IsTrue(image.GetWidth() > 0);
                NUnit.Framework.Assert.IsTrue(image.GetHeight() > 0);
                NUnit.Framework.Assert.AreEqual(3, image.GetColorEncodingComponentsNumber());
            }
        }

        [NUnit.Framework.Test]
        public virtual void ProcessInvalidJpegThrowsExceptionTest() {
            JpegImageData image = new JpegImageData(new byte[] { 0, 1, 2, 3 });
            iText.IO.Exceptions.IOException exception = NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(
                () => JpegImageHelper.ProcessImage(image));
            NUnit.Framework.Assert.AreEqual("Byte array is not a valid jpeg file.", exception.Message);
        }

        [NUnit.Framework.Test]
        public virtual void ProcessJpegWithZeroColorTransformSetsDecodeParametersTest() {
            using (Stream fis = FileUtil.GetInputStreamForFile(SOURCE_FOLDER + "WP_20140410_001.jpg")) {
                JpegImageData image = new JpegImageData(StreamUtil.InputStreamToArray(fis));
                image.SetColorTransform(0);
                JpegImageHelper.ProcessImage(image);
                NUnit.Framework.Assert.AreEqual(0, image.GetColorTransform());
                NUnit.Framework.Assert.IsNotNull(image.GetDecodeParms());
                NUnit.Framework.Assert.AreEqual(0, image.GetDecodeParms().Get("ColorTransform"));
            }
        }

        [NUnit.Framework.Test]
        public virtual void IccProfileMemoryLimitTest() {
            using (Stream fis = FileUtil.GetInputStreamForFile(SOURCE_FOLDER + "WP_20140410_001.jpg")) {
                long limit = 200L * 1024 * 1024;
                ImageMemoryLimit memoryLimit = new ImageMemoryLimit(limit);
                ImageData image = ImageDataFactory.CreateJpeg(StreamUtil.InputStreamToArray(fis), memoryLimit);
                int chunkSize = 65535;
                int chunkCount = (int)(limit / (chunkSize - 14)) + 1;
                byte[][] icc = new byte[chunkCount][];
                for (int i = 0; i < chunkCount; i++) {
                    icc[i] = new byte[chunkSize];
                    icc[i][0] = (byte)'I';
                    icc[i][1] = (byte)'C';
                    icc[i][2] = (byte)'C';
                    icc[i][3] = (byte)'_';
                    icc[i][4] = (byte)'P';
                    icc[i][5] = (byte)'R';
                    icc[i][6] = (byte)'O';
                    icc[i][7] = (byte)'F';
                    icc[i][8] = (byte)'I';
                    icc[i][9] = (byte)'L';
                    icc[i][10] = (byte)'E';
                }
                iText.IO.Exceptions.IOException exception = NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(
                    () => JpegImageHelper.AttemptToSetIccProfileToImage(icc, image));
                NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(IoExceptionMessageConstant.IMAGE_ALLOCATION_EXCEEDS_LIMIT
                    , limit), exception.Message);
            }
        }

        [NUnit.Framework.Test]
        [LogMessage(iText.IO.Logs.IoLogMessageConstant.DURING_CONSTRUCTION_OF_ICC_PROFILE_ERROR_OCCURRED, LogLevel
             = LogLevelConstants.ERROR)]
        public virtual void AttemptToSetInvalidIccProfileToImageTest() {
            using (Stream fis = FileUtil.GetInputStreamForFile(SOURCE_FOLDER + "WP_20140410_001.jpg")) {
                ImageData img = ImageDataFactory.CreateJpeg(StreamUtil.InputStreamToArray(fis));
                int size = 100;
                // Instantiate new byte[size][] instead new byte[size][size] necessary for autoporting
                byte[][] icc = new byte[size][];
                for (int i = 0; i < size; i++) {
                    icc[i] = new byte[size];
                    for (int j = 0; j < size; j++) {
                        icc[i][j] = (byte)j;
                    }
                }
                NUnit.Framework.Assert.DoesNotThrow(() => JpegImageHelper.AttemptToSetIccProfileToImage(icc, img));
            }
        }

        [NUnit.Framework.Test]
        public virtual void InvalidIccProfileSegmentOrderTest() {
            using (Stream fis = FileUtil.GetInputStreamForFile(SOURCE_FOLDER + "WP_20140410_001.jpg")) {
                byte[] jpeg = StreamUtil.InputStreamToArray(fis);
                MemoryStream malformedJpeg = new MemoryStream();
                malformedJpeg.Write(jpeg, 0, 2);
                malformedJpeg.Write(new byte[] { (byte)0xFF, (byte)0xE2, 0, 16 });
                malformedJpeg.Write(new byte[] { (byte)'I', (byte)'C', (byte)'C', (byte)'_', (byte)'P', (byte)'R', (byte)'O'
                    , (byte)'F', (byte)'I', (byte)'L', (byte)'E', 0, 2, 1 });
                malformedJpeg.Write(jpeg, 2, jpeg.Length - 2);
                iText.IO.Exceptions.IOException exception = NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(
                    () => ImageDataFactory.CreateJpeg(malformedJpeg.ToArray()));
                NUnit.Framework.Assert.AreEqual(IoExceptionMessageConstant.INVALID_ICC_PROFILE, exception.Message);
            }
        }

        [NUnit.Framework.Test]
        public virtual void AttemptToSetNullIccProfileToImageTest() {
            using (Stream fis = FileUtil.GetInputStreamForFile(SOURCE_FOLDER + "WP_20140410_001.jpg")) {
                byte[][] icc = new byte[][] { null, null };
                ImageData img = ImageDataFactory.CreateJpeg(StreamUtil.InputStreamToArray(fis));
                NUnit.Framework.Assert.DoesNotThrow(() => JpegImageHelper.AttemptToSetIccProfileToImage(icc, img));
            }
        }
    }
}
