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
using iText.IO.Image;
using iText.IO.Util;
using iText.Test;

namespace iText.Webpimagesupport {
    [NUnit.Framework.Category("UnitTest")]
    public class WebpUnitTest : ExtendedITextTest {
        public static readonly String SOURCE_FOLDER = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/webpimagesupport/image/";

        [NUnit.Framework.Test]
        public virtual void OversizedCanvasTest() {
            byte[] bytes = File.ReadAllBytes(System.IO.Path.Combine(SOURCE_FOLDER + "oversizedCanvas.webp"));
            iText.IO.Exceptions.IOException exception = NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(
                () => ImageDataFactory.Create(bytes));
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(IoExceptionMessageConstant.IMAGE_ALLOCATION_EXCEEDS_LIMIT
                , 1024 * 1024 * 1024), exception.Message);
            NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => new WebPImageData(UrlUtil.ToURL(SOURCE_FOLDER
                 + "oversizedCanvas.webp"), ImageMemoryLimit.DEFAULT));
        }

        [NUnit.Framework.Test]
        public virtual void FixedLimitGeneratedWebpTest() {
            byte[] bytes = File.ReadAllBytes(System.IO.Path.Combine(SOURCE_FOLDER + "8400x8400.webp"));
            iText.IO.Exceptions.IOException exception = NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(
                () => ImageDataFactory.Create(bytes));
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(IoExceptionMessageConstant.IMAGE_ALLOCATION_EXCEEDS_LIMIT
                , 200L * 1024 * 1024), exception.Message);
        }

        [NUnit.Framework.Test]
        public virtual void WebpExceptionTest() {
            byte[] rawWebPBytes = new byte[] { (byte)'R', (byte)'I', (byte)'F', (byte)'F', 0x00, 0x00, 0x00, 0x00, (byte
                )'W', (byte)'E', (byte)'B', (byte)'P', 55 };
            Exception e = NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => new WebPImageData(rawWebPBytes
                , ImageMemoryLimit.DEFAULT));
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(IoExceptionMessageConstant.WEBP_IMAGE_EXCEPTION), 
                e.Message);
        }

        [NUnit.Framework.Test]
        public virtual void ZeroBytesWebpExceptionTest() {
            byte[] rawWebPBytes = new byte[] {  };
            Exception e = NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => new WebPImageData(rawWebPBytes
                , ImageMemoryLimit.DEFAULT));
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(IoExceptionMessageConstant.WEBP_IMAGE_EXCEPTION), 
                e.Message);
        }

        [NUnit.Framework.Test]
        public virtual void UrlWebpExceptionTest() {
            Uri url = new Uri("https://someNonsense");
            Exception e = NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => new WebPImageData(url, ImageMemoryLimit
                .DEFAULT));
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(IoExceptionMessageConstant.WEBP_IMAGE_EXCEPTION), 
                e.Message);
        }

        [NUnit.Framework.Test]
        public virtual void NotWebpExceptionTest() {
            byte[] rawNotWebpBytes = new byte[] { (byte)'R', (byte)'I', (byte)'F', (byte)'F', 0x00, 0x00, 0x00, 0x00, 
                (byte)'W', (byte)'E', (byte)'B' };
            Exception e = NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => new WebPImageData(rawNotWebpBytes
                , ImageMemoryLimit.DEFAULT));
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(IoExceptionMessageConstant.WEBP_IMAGE_EXCEPTION), 
                e.Message);
        }

        [NUnit.Framework.Test]
        public virtual void WebpTest() {
            String imageFileName = SOURCE_FOLDER + "lossyWebPImage.webp";
            WebPImageData webpImage = new WebPImageData(UrlUtil.ToURL(imageFileName), ImageMemoryLimit.DEFAULT);
            NUnit.Framework.Assert.IsNotNull(webpImage);
            NUnit.Framework.Assert.AreEqual(512, webpImage.GetHeight());
            NUnit.Framework.Assert.AreEqual(512, webpImage.GetWidth());
            NUnit.Framework.Assert.AreEqual(8, webpImage.GetBpc());
            NUnit.Framework.Assert.AreEqual(786432, webpImage.GetData().Length);
            NUnit.Framework.Assert.IsNotNull(webpImage.GetImageMask());
        }

        [NUnit.Framework.Test]
        public virtual void ConfigurableRasterLimitTest() {
            byte[] bytes = File.ReadAllBytes(System.IO.Path.Combine(SOURCE_FOLDER + "lossyWebPImage.webp"));
            ImageData measured = ImageDataFactory.Create(bytes);
            int cumulative = (int)measured.GetImageMemoryQuota().GetUsedSize();
            NUnit.Framework.Assert.AreEqual(3157436, cumulative);
            NUnit.Framework.Assert.AreEqual(512, ImageDataFactory.CreateWebP(UrlUtil.ToURL(SOURCE_FOLDER + "lossyWebPImage.webp"
                ), ImageMemoryLimit.DEFAULT).GetWidth());
            ImageMemoryLimit customLimit = new ImageMemoryLimit(200 * 1024 * 1024 - 1);
            NUnit.Framework.Assert.AreEqual(512, ImageDataFactory.Create(bytes, customLimit).GetWidth());
            NUnit.Framework.Assert.AreEqual(customLimit.GetMaxAllocationSize(), ImageDataFactory.Create(bytes, customLimit
                ).GetImageMemoryQuota().GetMaxSize());
            NUnit.Framework.Assert.AreEqual(512, ImageDataFactory.Create(bytes).GetWidth());
            int restrictiveLimit = cumulative - 1;
            iText.IO.Exceptions.IOException exception = NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(
                () => ImageDataFactory.Create(bytes, new ImageMemoryLimit(restrictiveLimit)));
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(IoExceptionMessageConstant.IMAGE_ALLOCATION_EXCEEDS_LIMIT
                , restrictiveLimit), exception.Message);
        }

        [NUnit.Framework.Test]
        public virtual void WebpIsSupportedTest() {
            NUnit.Framework.Assert.IsTrue(ImageDataFactory.IsSupportedType(ImageType.WEBP));
        }
    }
}
