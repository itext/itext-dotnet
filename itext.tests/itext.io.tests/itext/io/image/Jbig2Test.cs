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
using iText.IO.Source;
using iText.IO.Util;
using iText.Test;
using iText.Test.Attributes;

namespace iText.IO.Image {
    [NUnit.Framework.Category("UnitTest")]
    public class Jbig2Test : ExtendedITextTest {
        private static readonly String SOURCE_FOLDER = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/io/image/Jbig2Test/";

        [NUnit.Framework.Test]
        public virtual void ReadingJbigBytesTest() {
            using (Stream @is = FileUtil.GetInputStreamForFile(SOURCE_FOLDER + "image.jb2")) {
                byte[] inputImage = StreamUtil.InputStreamToArray(@is);
                ImageData imageData = ImageDataFactory.CreateJbig2(inputImage, 1);
                NUnit.Framework.Assert.AreEqual(100, (int)imageData.GetHeight());
                NUnit.Framework.Assert.AreEqual(100, (int)imageData.GetWidth());
                NUnit.Framework.Assert.IsNull(imageData.GetUrl());
                NUnit.Framework.Assert.AreEqual(1, ((Jbig2ImageData)imageData).GetPage());
            }
        }

        [NUnit.Framework.Test]
        public virtual void ReadingJbigExplicitLimitBytesTest() {
            byte[] bytes;
            using (Stream @is = FileUtil.GetInputStreamForFile(SOURCE_FOLDER + "image.jb2")) {
                bytes = StreamUtil.InputStreamToArray(@is);
            }
            ImageMemoryLimit limits = new ImageMemoryLimit(1024 * 1024);
            ImageData imageData = ImageDataFactory.CreateJbig2(bytes, 1, limits);
            NUnit.Framework.Assert.AreEqual(limits.GetMaxAllocationSize(), imageData.GetImageMemoryQuota().GetMaxSize(
                ));
        }

        [NUnit.Framework.Test]
        public virtual void InvalidPageLowLimitTest() {
            byte[] bytes;
            using (Stream @is = FileUtil.GetInputStreamForFile(SOURCE_FOLDER + "image.jb2")) {
                bytes = StreamUtil.InputStreamToArray(@is);
            }
            NUnit.Framework.Assert.Catch<ArgumentException>(() => ImageDataFactory.CreateJbig2(bytes, 0));
            NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => ImageDataFactory.CreateJbig2(bytes, 1, 
                new ImageMemoryLimit(1)));
        }

        [NUnit.Framework.Test]
        public virtual void GetNumberOfPagesFromBytesTest() {
            byte[] bytes;
            using (Stream @is = FileUtil.GetInputStreamForFile(SOURCE_FOLDER + "image.jb2")) {
                bytes = StreamUtil.InputStreamToArray(@is);
            }
            NUnit.Framework.Assert.AreEqual(1, Jbig2ImageData.GetNumberOfPages(bytes));
        }

        [NUnit.Framework.Test]
        public virtual void GetNumberOfPagesFromRandomAccessFileTest() {
            byte[] bytes;
            using (Stream @is = FileUtil.GetInputStreamForFile(SOURCE_FOLDER + "image.jb2")) {
                bytes = StreamUtil.InputStreamToArray(@is);
            }
            RandomAccessFileOrArray raf = new RandomAccessFileOrArray(new RandomAccessSourceFactory().CreateSource(bytes
                ));
            NUnit.Framework.Assert.AreEqual(1, Jbig2ImageData.GetNumberOfPages(raf));
        }

        [NUnit.Framework.Test]
        [LogMessage(iText.IO.Logs.IoLogMessageConstant.IMAGE_HAS_JBIG2DECODE_FILTER)]
        public virtual void Jbig2ImageCannotBeInlineTest() {
            ImageData imageData = ImageDataFactory.CreateJbig2(UrlUtil.ToURL(SOURCE_FOLDER + "image.jb2"), 1);
            NUnit.Framework.Assert.IsFalse(imageData.CanImageBeInline());
        }

        [NUnit.Framework.Test]
        public virtual void ReadingJbigUrlTest() {
            ImageData imageData = ImageDataFactory.CreateJbig2(UrlUtil.ToURL(SOURCE_FOLDER + "image.jb2"), 1);
            NUnit.Framework.Assert.AreEqual("JBIG2Decode", imageData.GetFilter());
            NUnit.Framework.Assert.AreEqual(1, imageData.GetBpc());
            NUnit.Framework.Assert.IsNotNull(imageData.GetUrl());
        }

        [NUnit.Framework.Test]
        public virtual void ReadingJbigExplicitLimitUrlTest() {
            ImageMemoryLimit limits = new ImageMemoryLimit(1024 * 1024);
            ImageData imageData = ImageDataFactory.CreateJbig2(UrlUtil.ToURL(SOURCE_FOLDER + "image.jb2"), 1, limits);
            NUnit.Framework.Assert.AreEqual(limits.GetMaxAllocationSize(), imageData.GetImageMemoryQuota().GetMaxSize(
                ));
        }

        [NUnit.Framework.Test]
        public virtual void CreatingJbigUrlTest() {
            ImageData imageData = ImageDataFactory.Create(UrlUtil.ToURL(SOURCE_FOLDER + "image.jb2"));
            NUnit.Framework.Assert.IsTrue(imageData is Jbig2ImageData);
            NUnit.Framework.Assert.AreEqual(1, ((Jbig2ImageData)imageData).GetPage());
        }

        [NUnit.Framework.Test]
        public virtual void CreatingJbigUrlBytesTest() {
            String imageFilePath = SOURCE_FOLDER + "image.jb2";
            ImageData imageDataFromUrl = ImageDataFactory.Create(UrlUtil.ToURL(imageFilePath));
            using (Stream fis = FileUtil.GetInputStreamForFile(imageFilePath)) {
                byte[] imageBytes = StreamUtil.InputStreamToArray(fis);
                ImageData imageDataFromBytes = ImageDataFactory.Create(imageBytes);
                NUnit.Framework.Assert.AreEqual(imageDataFromBytes.GetData(), imageDataFromUrl.GetData());
            }
        }
    }
}
