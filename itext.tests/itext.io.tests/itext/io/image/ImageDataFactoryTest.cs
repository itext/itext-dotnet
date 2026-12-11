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
using iText.IO.Util;
using iText.Test;
using iText.Test.Attributes;

namespace iText.IO.Image {
    [NUnit.Framework.Category("UnitTest")]
    public class ImageDataFactoryTest : ExtendedITextTest {
        private static readonly String SOURCE_FOLDER = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/io/image/ImageDataFactoryTest/";

        private const String IMAGE_NAME = "image";

        [NUnit.Framework.Test]
        public virtual void GetColorEncodingComponentsNumberTest() {
            byte[] data = new byte[1];
            ImageData raw = ImageDataFactory.Create(1, 1, 1, 8, data, null);
            NUnit.Framework.Assert.AreEqual(1, raw.GetColorEncodingComponentsNumber());
        }

        [NUnit.Framework.Test]
        public virtual void SetColorEncodingComponentsNumberTest() {
            byte[] data = new byte[1];
            ImageData raw = ImageDataFactory.Create(1, 1, 1, 8, data, null);
            raw.SetColorEncodingComponentsNumber(3);
            NUnit.Framework.Assert.AreEqual(3, raw.GetColorEncodingComponentsNumber());
        }

        [NUnit.Framework.Test]
        public virtual void GetColorEncodingComponentsNumberCCITTTest() {
            byte[] data = new byte[1];
            ImageData raw = ImageDataFactory.Create(1, 1, false, 0x100, 1, data, null);
            NUnit.Framework.Assert.AreEqual(1, raw.GetColorEncodingComponentsNumber());
        }

        [NUnit.Framework.Test]
        public virtual void ImageTypeSupportUnknownFileTest() {
            TestImageTypeSupport(UrlUtil.ToURL(SOURCE_FOLDER + IMAGE_NAME + ".txt"), false);
        }

        [NUnit.Framework.Test]
        public virtual void ImageTypeSupportNullSourceTest() {
            NUnit.Framework.Assert.IsFalse(ImageDataFactory.IsSupportedType((byte[])null));
            NUnit.Framework.Assert.IsFalse(ImageDataFactory.IsSupportedType((Uri)null));
        }

        [NUnit.Framework.Test]
        public virtual void CreateRawImageWithLimitTest() {
            byte[] data = new byte[] { 1, 2, 3 };
            ImageMemoryLimit limits = new ImageMemoryLimit(100);
            ImageData image = ImageDataFactory.CreateRawImage(data, limits);
            NUnit.Framework.Assert.IsTrue(image.IsRawImage());
            NUnit.Framework.Assert.AreSame(data, image.GetData());
            NUnit.Framework.Assert.AreEqual(ImageType.RAW, image.GetOriginalType());
        }

        [NUnit.Framework.Test]
        public virtual void CreateRawImageWithSharedQuotaTest() {
            ImageMemoryQuota quota = new ImageMemoryQuota(100);
            byte[] data = new byte[] { 1, 2 };
            ImageData image = ImageDataFactory.CreateRawImage(data, quota);
            NUnit.Framework.Assert.IsTrue(image.IsRawImage());
            NUnit.Framework.Assert.AreSame(data, image.GetData());
            NUnit.Framework.Assert.AreEqual(100, quota.GetMaxSize());
            NUnit.Framework.Assert.AreEqual(0, quota.GetUsedSize());
        }

        [NUnit.Framework.Test]
        public virtual void CreateCcittImageTest() {
            byte[] data = new byte[] { 1, 2 };
            int[] transparency = new int[] { 0, 1 };
            ImageData image = ImageDataFactory.Create(10, 20, true, RawImageData.CCITTG4, RawImageData.CCITT_BLACKIS1, 
                data, transparency);
            NUnit.Framework.Assert.AreEqual(ImageType.RAW, image.GetOriginalType());
            NUnit.Framework.Assert.AreEqual(10, image.GetWidth());
            NUnit.Framework.Assert.AreEqual(20, image.GetHeight());
            NUnit.Framework.Assert.AreEqual(RawImageData.CCITTG4, ((RawImageData)image).GetTypeCcitt());
            NUnit.Framework.Assert.AreEqual(RawImageData.CCITT_BLACKIS1, image.GetColorEncodingComponentsNumber());
            NUnit.Framework.Assert.AreEqual(transparency, image.GetTransparency());
        }

        [NUnit.Framework.Test]
        public virtual void CreateCcittImageRejectsInvalidArgumentsTest() {
            NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => ImageDataFactory.Create(1, 1, false, 0x100
                , 1, new byte[1], new int[] { 0 }));
            NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => ImageDataFactory.Create(1, 1, false, 0x200
                , 1, new byte[1], null));
        }

        [NUnit.Framework.Test]
        public virtual void CreateRawImageRejectsInvalidArgumentsTest() {
            NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => ImageDataFactory.Create(1, 1, 2, 8, new 
                byte[1], new int[] { 0, 1 }));
            NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => ImageDataFactory.Create(1, 1, 1, 3, new 
                byte[1], null));
        }

        [NUnit.Framework.Test]
        public virtual void CreateBmpRejectsWrongImageTypeTest() {
            NUnit.Framework.Assert.Catch<ArgumentException>(() => ImageDataFactory.CreateBmp(new byte[8], false));
        }

        [NUnit.Framework.Test]
        public virtual void CreateImageFromUrlWithLimitTest() {
            Uri url = UrlUtil.ToURL(SOURCE_FOLDER + IMAGE_NAME + ".gif");
            ImageMemoryLimit limits = new ImageMemoryLimit(200 * 1024 * 1024);
            ImageData image = ImageDataFactory.Create(url, limits);
            NUnit.Framework.Assert.AreEqual(ImageType.GIF, image.GetOriginalType());
            NUnit.Framework.Assert.AreEqual(limits.GetMaxAllocationSize(), image.GetImageMemoryQuota().GetMaxSize());
        }

        [NUnit.Framework.Test]
        public virtual void ImageDataStateAccessorsTest() {
            ImageData image = ImageDataFactory.CreateRawImage(new byte[] { 1 });
            Uri url = UrlUtil.ToURL(SOURCE_FOLDER + IMAGE_NAME + ".gif");
            int[] transparency = new int[] { 1, 2 };
            float[] decode = new float[] { 0, 1 };
            IDictionary<String, Object> attributes = new Dictionary<String, Object>();
            attributes.Put("key", "value");
            image.SetUrl(url);
            image.SetTransparency(transparency);
            image.SetInverted(true);
            image.SetRotation(1.5f);
            image.SetDpi(72, 144);
            image.SetColorTransform(0);
            image.SetDeflated(true);
            image.SetWidth(10);
            image.SetHeight(20);
            image.SetBpc(8);
            image.SetInterpolation(true);
            image.SetXYRatio(1.25f);
            image.SetImageAttributes(attributes);
            image.SetFilter("FlateDecode");
            image.SetDecode(decode);
            NUnit.Framework.Assert.AreSame(url, image.GetUrl());
            NUnit.Framework.Assert.AreSame(transparency, image.GetTransparency());
            NUnit.Framework.Assert.IsTrue(image.IsInverted());
            NUnit.Framework.Assert.AreEqual(1.5f, image.GetRotation());
            NUnit.Framework.Assert.AreEqual(72, image.GetDpiX());
            NUnit.Framework.Assert.AreEqual(144, image.GetDpiY());
            NUnit.Framework.Assert.AreEqual(0, image.GetColorTransform());
            NUnit.Framework.Assert.IsTrue(image.IsDeflated());
            NUnit.Framework.Assert.AreEqual(10, image.GetWidth());
            NUnit.Framework.Assert.AreEqual(20, image.GetHeight());
            NUnit.Framework.Assert.AreEqual(8, image.GetBpc());
            NUnit.Framework.Assert.IsTrue(image.IsInterpolation());
            NUnit.Framework.Assert.AreEqual(1.25f, image.GetXYRatio());
            NUnit.Framework.Assert.AreSame(attributes, image.GetImageAttributes());
            NUnit.Framework.Assert.AreEqual("FlateDecode", image.GetFilter());
            NUnit.Framework.Assert.AreSame(decode, image.GetDecode());
            NUnit.Framework.Assert.IsNotNull(image.GetImageMemoryQuota());
        }

        [NUnit.Framework.Test]
        [LogMessage(iText.IO.Logs.IoLogMessageConstant.IMAGE_HAS_MASK)]
        public virtual void ImageMaskAndInlineStateTest() {
            ImageData image = ImageDataFactory.CreateRawImage(new byte[] { 1 });
            image.SetColorEncodingComponentsNumber(1);
            NUnit.Framework.Assert.IsFalse(image.IsMask());
            NUnit.Framework.Assert.IsTrue(image.CanBeMask());
            NUnit.Framework.Assert.IsTrue(image.CanImageBeInline());
            ImageData softMask = ImageDataFactory.CreateRawImage(new byte[] { 1 });
            softMask.SetColorEncodingComponentsNumber(1);
            softMask.SetBpc(8);
            softMask.MakeMask();
            NUnit.Framework.Assert.IsTrue(softMask.IsMask());
            NUnit.Framework.Assert.IsTrue(softMask.IsSoftMask());
            image.SetImageMask(softMask);
            NUnit.Framework.Assert.AreSame(softMask, image.GetImageMask());
            NUnit.Framework.Assert.IsFalse(image.CanImageBeInline());
        }

        [NUnit.Framework.Test]
        public virtual void ImageMaskValidationTest() {
            ImageData image = ImageDataFactory.CreateRawImage(new byte[] { 1 });
            image.SetColorEncodingComponentsNumber(1);
            ImageData notMask = ImageDataFactory.CreateRawImage(new byte[] { 1 });
            NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => image.SetImageMask(notMask));
            image.MakeMask();
            NUnit.Framework.Assert.IsTrue(image.IsMask());
            NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(() => image.SetImageMask(notMask));
        }

        [NUnit.Framework.Test]
        public virtual void ImageTypeSupportGifFileTest() {
            TestImageTypeSupport(UrlUtil.ToURL(SOURCE_FOLDER + IMAGE_NAME + ".gif"), true);
        }

        [NUnit.Framework.Test]
        public virtual void ImageTypeSupportJpegFileTest() {
            TestImageTypeSupport(UrlUtil.ToURL(SOURCE_FOLDER + IMAGE_NAME + ".jpg"), true);
        }

        [NUnit.Framework.Test]
        public virtual void ImageTypeSupportTiffFileTest() {
            TestImageTypeSupport(UrlUtil.ToURL(SOURCE_FOLDER + IMAGE_NAME + ".tiff"), true);
        }

        [NUnit.Framework.Test]
        public virtual void ImageTypeSupportWmfTypeTest() {
            NUnit.Framework.Assert.IsFalse(ImageDataFactory.IsSupportedType(ImageType.WMF));
        }

        [NUnit.Framework.Test]
        [LogMessage(WebPLogMessageConstant.WEBP_NOT_FOUND)]
        public virtual void IsWebPSupportedTypeTest() {
            NUnit.Framework.Assert.IsFalse(ImageDataFactory.IsSupportedType(ImageType.WEBP));
        }

        [NUnit.Framework.Test]
        [LogMessage(WebPLogMessageConstant.WEBP_NOT_FOUND)]
        public virtual void ReadWebPImageTest() {
            byte[] webpImageDummy = new byte[] { (byte)'R', (byte)'I', (byte)'F', (byte)'F', 0x00, 0x00, 0x00, 0x00, (
                byte)'W', (byte)'E', (byte)'B', (byte)'P', 0 };
            ImageData imageData = ImageDataFactory.CreateWebP(webpImageDummy);
            NUnit.Framework.Assert.IsNull(imageData);
        }

        private void TestImageTypeSupport(Uri location, bool expectedResult) {
            NUnit.Framework.Assert.AreEqual(expectedResult, ImageDataFactory.IsSupportedType(location));
            using (Stream inputStream = UrlUtil.Get(location)) {
                NUnit.Framework.Assert.AreEqual(expectedResult, ImageDataFactory.IsSupportedType(StreamUtil.InputStreamToArray
                    (inputStream)));
            }
        }
    }
}
