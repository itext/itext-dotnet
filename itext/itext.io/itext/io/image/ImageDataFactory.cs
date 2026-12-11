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
#if !NETSTANDARD2_0
using System.Drawing;
#endif // !NETSTANDARD2_0
using System.IO;
using System.Reflection;
using iText.Commons.Internal.Runtime;
using iText.Commons.Logs;
using iText.Commons.Utils;
using iText.IO.Codec;
using iText.IO.Exceptions;
using iText.IO.Util;

namespace iText.IO.Image {
    /// <summary>
    /// Creates
    /// <see cref="ImageData"/>
    /// instances from encoded image sources.
    /// </summary>
    /// <remarks>
    /// Creates
    /// <see cref="ImageData"/>
    /// instances from encoded image sources.
    /// <para />
    /// Use the overloads that accept
    /// <see cref="ImageMemoryLimit"/>
    /// to set an image memory limit.
    /// </remarks>
    public sealed class ImageDataFactory {
        private static AbstractWebPLoader webpLoader = null;

        private const String WEBP_PACKAGE = "iText.Webpimagesupport.";

        private const String WEBP_APPLIER = "WebPLoader,itext.webp-image-support";

        private const String WEBP_APPLIER_INITIALIZE = "RegisterForIo";

        private ImageDataFactory() {
        }

        static ImageDataFactory() {
            // Android-Conversion-Skip-Block-Start
            try {
                Type type = GetWebPClass(WEBP_PACKAGE + WEBP_APPLIER);
                if (type != null) {
                    MethodInfo method = type.GetMethod(WEBP_APPLIER_INITIALIZE, new Type[] {  });
                    if (method != null) {
                        method.Invoke(null, new Object[] {  });
                    }
                }
            }
            catch (Exception) {
            }
            // do nothing
            // Android-Conversion-Skip-Block-End
            if (webpLoader == null) {
                webpLoader = new NoWebPLoader();
            }
        }

        /// <summary>Sets the WebP loader used by this factory.</summary>
        /// <param name="newInstance">WebP loader</param>
        public static void SetWebPLoaderInstance(AbstractWebPLoader newInstance) {
            webpLoader = newInstance;
        }

        /// <summary>Create an ImageData instance representing the image from the image bytes.</summary>
        /// <param name="bytes">byte representation of the image.</param>
        /// <param name="recoverImage">whether to recover from a image error (for TIFF-images)</param>
        /// <returns>The created ImageData object.</returns>
        public static ImageData Create(byte[] bytes, bool recoverImage) {
            return Create(bytes, recoverImage, ImageMemoryLimit.DEFAULT);
        }

        /// <summary>Reads an encoded image using allocation limits.</summary>
        /// <param name="bytes">encoded image bytes</param>
        /// <param name="limits">allocation limit</param>
        /// <returns>decoded or embeddable image data</returns>
        public static ImageData Create(byte[] bytes, ImageMemoryLimit limits) {
            return Create(bytes, false, limits);
        }

        /// <summary>Reads an encoded image using allocation limits.</summary>
        /// <param name="bytes">encoded image bytes</param>
        /// <param name="recoverImage">whether to recover TIFF decoding errors</param>
        /// <param name="limits">allocation limit</param>
        /// <returns>decoded or embeddable image data</returns>
        public static ImageData Create(byte[] bytes, bool recoverImage, ImageMemoryLimit limits) {
            return CreateImageInstance(bytes, recoverImage, limits);
        }

        /// <summary>Create an ImageData instance representing the image from the image bytes.</summary>
        /// <param name="bytes">byte representation of the image.</param>
        /// <returns>The created ImageData object.</returns>
        public static ImageData Create(byte[] bytes) {
            return Create(bytes, false);
        }

        /// <summary>Create an ImageData instance representing the image from the file located at the specified url.</summary>
        /// <param name="url">location of the image</param>
        /// <param name="recoverImage">whether to recover from a image error (for TIFF-images)</param>
        /// <returns>The created ImageData object.</returns>
        public static ImageData Create(Uri url, bool recoverImage) {
            return Create(url, recoverImage, ImageMemoryLimit.DEFAULT);
        }

        /// <summary>Reads an image URL using allocation limits.</summary>
        /// <param name="url">source URL</param>
        /// <param name="limits">allocation limit</param>
        /// <returns>decoded or embeddable image data</returns>
        public static ImageData Create(Uri url, ImageMemoryLimit limits) {
            return Create(url, false, limits);
        }

        /// <summary>Reads an image URL using allocation limits.</summary>
        /// <param name="url">source URL</param>
        /// <param name="recoverImage">whether to recover TIFF decoding errors</param>
        /// <param name="limits">allocation limit</param>
        /// <returns>decoded or embeddable image data</returns>
        public static ImageData Create(Uri url, bool recoverImage, ImageMemoryLimit limits) {
            return CreateImageInstance(url, recoverImage, limits);
        }

        /// <summary>Create an ImageData instance representing the image from the file located at the specified url.</summary>
        /// <param name="url">location of the image</param>
        /// <returns>The created ImageData object.</returns>
        public static ImageData Create(Uri url) {
            return Create(url, false);
        }

        /// <summary>Create an ImageData instance representing the image from the specified file.</summary>
        /// <param name="filename">filename of the file containing the image</param>
        /// <param name="recoverImage">whether to recover from a image error (for TIFF-images)</param>
        /// <returns>The created ImageData object.</returns>
        public static ImageData Create(String filename, bool recoverImage) {
            return Create(UrlUtil.ToURL(filename), recoverImage);
        }

        /// <summary>Create an ImageData instance representing the image from the specified file.</summary>
        /// <param name="filename">filename of the file containing the image</param>
        /// <returns>The created ImageData object.</returns>
        public static ImageData Create(String filename) {
            return Create(filename, false);
        }

        /// <summary>Reads an image file using allocation limits.</summary>
        /// <param name="filename">source filename</param>
        /// <param name="limits">allocation limit</param>
        /// <returns>decoded or embeddable image data</returns>
        public static ImageData Create(String filename, ImageMemoryLimit limits) {
            return Create(filename, false, limits);
        }

        /// <summary>Reads an image file using per-operation allocation limits.</summary>
        /// <param name="filename">source filename</param>
        /// <param name="recoverImage">whether to recover TIFF decoding errors</param>
        /// <param name="limits">allocation limit</param>
        /// <returns>decoded or embeddable image data</returns>
        public static ImageData Create(String filename, bool recoverImage, ImageMemoryLimit limits) {
            return Create(UrlUtil.ToURL(filename), recoverImage, limits);
        }

        /// <summary>Create an ImageData instance from the passed parameters.</summary>
        /// <param name="width">width of the image in pixels</param>
        /// <param name="height">height of the image in pixels</param>
        /// <param name="reverseBits">whether to reverse the bits stored in data (TIFF images).</param>
        /// <param name="typeCCITT">Type of CCITT encoding</param>
        /// <param name="parameters">colour space parameters</param>
        /// <param name="data">array containing raw image data</param>
        /// <param name="transparency">array containing transparency information</param>
        /// <returns>created ImageData object.</returns>
        public static ImageData Create(int width, int height, bool reverseBits, int typeCCITT, int parameters, byte
            [] data, int[] transparency) {
            if (transparency != null && transparency.Length != 2) {
                throw new iText.IO.Exceptions.IOException(IoExceptionMessageConstant.TRANSPARENCY_LENGTH_MUST_BE_EQUAL_TO_2_WITH_CCITT_IMAGES
                    );
            }
            if (typeCCITT != RawImageData.CCITTG4 && typeCCITT != RawImageData.CCITTG3_1D && typeCCITT != RawImageData
                .CCITTG3_2D) {
                throw new iText.IO.Exceptions.IOException(IoExceptionMessageConstant.CCITT_COMPRESSION_TYPE_MUST_BE_CCITTG4_CCITTG3_1D_OR_CCITTG3_2D
                    );
            }
            if (reverseBits) {
                TIFFFaxDecoder.ReverseBits(data);
            }
            RawImageData image = new RawImageData(data, ImageType.RAW, ImageMemoryLimit.DEFAULT);
            image.SetTypeCcitt(typeCCITT);
            image.height = height;
            image.width = width;
            image.colorEncodingComponentsNumber = parameters;
            image.transparency = transparency;
            return image;
        }

        /// <summary>Create an ImageData instance from the passed parameters.</summary>
        /// <param name="width">width of the image in pixels</param>
        /// <param name="height">height of the image in pixels</param>
        /// <param name="components">colour space components</param>
        /// <param name="bpc">bits per colour.</param>
        /// <param name="data">array containing raw image data</param>
        /// <param name="transparency">array containing transparency information</param>
        /// <returns>created ImageData object.</returns>
        public static ImageData Create(int width, int height, int components, int bpc, byte[] data, int[] transparency
            ) {
            if (transparency != null && transparency.Length != components * 2) {
                throw new iText.IO.Exceptions.IOException(IoExceptionMessageConstant.TRANSPARENCY_LENGTH_MUST_BE_EQUAL_TO_2_WITH_CCITT_IMAGES
                    );
            }
            if (components == 1 && bpc == 1) {
                byte[] g4 = CCITTG4Encoder.Compress(data, width, height);
                return iText.IO.Image.ImageDataFactory.Create(width, height, false, RawImageData.CCITTG4, RawImageData.CCITT_BLACKIS1
                    , g4, transparency);
            }
            RawImageData image = new RawImageData(data, ImageType.RAW, ImageMemoryLimit.DEFAULT);
            image.height = height;
            image.width = width;
            if (components != 1 && components != 3 && components != 4) {
                throw new iText.IO.Exceptions.IOException(IoExceptionMessageConstant.COMPONENTS_MUST_BE_1_3_OR_4);
            }
            if (bpc != 1 && bpc != 2 && bpc != 4 && bpc != 8) {
                throw new iText.IO.Exceptions.IOException(IoExceptionMessageConstant.BITS_PER_COMPONENT_MUST_BE_1_2_4_OR_8
                    );
            }
            image.colorEncodingComponentsNumber = components;
            image.bpc = bpc;
            image.data = data;
            image.transparency = transparency;
            return image;
        }

#if !NETSTANDARD2_0
        // Android-Conversion-Skip-Block-Start (java.awt library isn't available on Android)
        /// <summary>Gets an instance of an Image from a java.awt.Image.</summary>
        /// <param name="image">the java.awt.Image to convert</param>
        /// <param name="color">if different from <c>null</c> the transparency pixels are replaced by this color</param>
        /// <returns>RawImage</returns>
        public static ImageData Create(System.Drawing.Image image, Color? color) {
            return iText.IO.Image.ImageDataFactory.Create(image, color, false);
        }
#endif // !NETSTANDARD2_0

#if !NETSTANDARD2_0
        /// <summary>Gets an instance of an Image from a java.awt.Image.</summary>
        /// <param name="image">the <c>java.awt.Image</c> to convert</param>
        /// <param name="color">if different from <c>null</c> the transparency pixels are replaced by this color</param>
        /// <param name="forceBW">if <c>true</c> the image is treated as black and white</param>
        /// <returns>RawImage</returns>
        public static ImageData Create(System.Drawing.Image image, Color? color, bool forceBW) {
            return DrawingImageFactory.GetImage(image, color, forceBW);
        }
#endif // !NETSTANDARD2_0

        // Android-Conversion-Skip-Block-End
        /// <summary>Gets a bitmap ImageData instance from the specified URL.</summary>
        /// <param name="url">location of the image</param>
        /// <param name="noHeader">whether the image contains a header</param>
        /// <returns>created ImageData</returns>
        public static ImageData CreateBmp(Uri url, bool noHeader) {
            return CreateBmp(url, noHeader, ImageMemoryLimit.DEFAULT);
        }

        /// <summary>Reads BMP data with explicit allocation limits.</summary>
        /// <param name="url">source URL</param>
        /// <param name="noHeader">whether the file header is absent</param>
        /// <param name="limits">allocation limit</param>
        /// <returns>image data</returns>
        public static ImageData CreateBmp(Uri url, bool noHeader, ImageMemoryLimit limits) {
            ValidateImageType(url, ImageType.BMP);
            ImageData image = new BmpImageData(url, noHeader, limits);
            BmpImageHelper.ProcessImage(image);
            return image;
        }

        /// <summary>Gets a bitmap ImageData instance from the provided bytes.</summary>
        /// <param name="bytes">array containing the raw image data</param>
        /// <param name="noHeader">Whether the image contains a header.</param>
        /// <returns>created ImageData</returns>
        public static ImageData CreateBmp(byte[] bytes, bool noHeader) {
            return CreateBmp(bytes, noHeader, ImageMemoryLimit.DEFAULT);
        }

        /// <summary>Reads BMP bytes with explicit allocation limits.</summary>
        /// <param name="bytes">encoded image</param>
        /// <param name="noHeader">whether the file header is absent</param>
        /// <param name="limits">allocation limit</param>
        /// <returns>image data</returns>
        public static ImageData CreateBmp(byte[] bytes, bool noHeader, ImageMemoryLimit limits) {
            if (noHeader || ImageTypeDetector.DetectImageType(bytes) == ImageType.BMP) {
                ImageData image = new BmpImageData(bytes, noHeader, limits);
                BmpImageHelper.ProcessImage(image);
                return image;
            }
            throw new ArgumentException("BMP image expected.");
        }

        /// <summary>Return a GifImage object.</summary>
        /// <remarks>Return a GifImage object. This object cannot be added to a document</remarks>
        /// <param name="bytes">array containing the raw image data</param>
        /// <returns>GifImageData instance.</returns>
        public static GifImageData CreateGif(byte[] bytes) {
            return CreateGif(bytes, ImageMemoryLimit.DEFAULT);
        }

        /// <summary>Reads all GIF frames with explicit allocation limits.</summary>
        /// <param name="bytes">encoded image</param>
        /// <param name="limits">allocation limit</param>
        /// <returns>GIF data</returns>
        public static GifImageData CreateGif(byte[] bytes, ImageMemoryLimit limits) {
            ValidateImageType(bytes, ImageType.GIF);
            GifImageData image = new GifImageData(bytes, limits);
            GifImageHelper.ProcessImage(image);
            return image;
        }

        /// <summary>Returns a specified frame of the gif image.</summary>
        /// <param name="url">url of gif image</param>
        /// <param name="frame">number of frame to be returned, 1-based</param>
        /// <returns>GifImageData instance.</returns>
        public static ImageData CreateGifFrame(Uri url, int frame) {
            return CreateGifFrames(url, new int[] { frame })[0];
        }

        /// <summary>Reads a GIF frame with explicit allocation limits.</summary>
        /// <param name="url">input URL</param>
        /// <param name="frame">one-based frame number</param>
        /// <param name="limits">allocation limit</param>
        /// <returns>frame image</returns>
        public static ImageData CreateGifFrame(Uri url, int frame, ImageMemoryLimit limits) {
            return CreateGifFrames(url, new int[] { frame }, limits)[0];
        }

        /// <summary>Returns a specified frame of the gif image.</summary>
        /// <param name="bytes">byte array of gif image</param>
        /// <param name="frame">number of frame to be returned, 1-based</param>
        /// <returns>GifImageData instance</returns>
        public static ImageData CreateGifFrame(byte[] bytes, int frame) {
            return CreateGifFrames(bytes, new int[] { frame })[0];
        }

        /// <summary>Reads a GIF frame with explicit allocation limits.</summary>
        /// <param name="bytes">encoded image</param>
        /// <param name="frame">one-based frame number</param>
        /// <param name="limits">allocation limit</param>
        /// <returns>frame image</returns>
        public static ImageData CreateGifFrame(byte[] bytes, int frame, ImageMemoryLimit limits) {
            return CreateGifFrames(bytes, new int[] { frame }, limits)[0];
        }

        /// <summary>Returns <c>List</c> of gif image frames.</summary>
        /// <param name="bytes">byte array of gif image</param>
        /// <param name="frameNumbers">array of frame numbers of gif image, 1-based</param>
        /// <returns>all frames of gif image</returns>
        public static IList<ImageData> CreateGifFrames(byte[] bytes, int[] frameNumbers) {
            return CreateGifFrames(bytes, frameNumbers, ImageMemoryLimit.DEFAULT);
        }

        /// <summary>Reads selected GIF frames with explicit allocation limits.</summary>
        /// <param name="bytes">encoded image</param>
        /// <param name="frameNumbers">one-based frame numbers</param>
        /// <param name="limits">allocation limit</param>
        /// <returns>selected frames</returns>
        public static IList<ImageData> CreateGifFrames(byte[] bytes, int[] frameNumbers, ImageMemoryLimit limits) {
            ValidateImageType(bytes, ImageType.GIF);
            GifImageData image = new GifImageData(bytes, limits);
            return ProcessGifImageAndExtractFrames(frameNumbers, image);
        }

        /// <summary>Returns <c>List</c> of gif image frames.</summary>
        /// <param name="url">url of gif image</param>
        /// <param name="frameNumbers">array of frame numbers of gif image, 1-based</param>
        /// <returns>all frames of gif image</returns>
        public static IList<ImageData> CreateGifFrames(Uri url, int[] frameNumbers) {
            return CreateGifFrames(url, frameNumbers, ImageMemoryLimit.DEFAULT);
        }

        /// <summary>Reads selected GIF frames with explicit allocation limits.</summary>
        /// <param name="url">input URL</param>
        /// <param name="frameNumbers">one-based frame numbers</param>
        /// <param name="limits">allocation limit</param>
        /// <returns>selected frames</returns>
        public static IList<ImageData> CreateGifFrames(Uri url, int[] frameNumbers, ImageMemoryLimit limits) {
            ValidateImageType(url, ImageType.GIF);
            GifImageData image = new GifImageData(url, limits);
            return ProcessGifImageAndExtractFrames(frameNumbers, image);
        }

        /// <summary>Returns <c>List</c> of gif image frames.</summary>
        /// <param name="bytes">byte array of gif image</param>
        /// <returns>all frames of gif image</returns>
        public static IList<ImageData> CreateGifFrames(byte[] bytes) {
            return CreateGifFrames(bytes, ImageMemoryLimit.DEFAULT);
        }

        /// <summary>Reads all GIF frames with explicit allocation limits.</summary>
        /// <param name="bytes">encoded image</param>
        /// <param name="limits">allocation limit</param>
        /// <returns>decoded frames</returns>
        public static IList<ImageData> CreateGifFrames(byte[] bytes, ImageMemoryLimit limits) {
            ValidateImageType(bytes, ImageType.GIF);
            GifImageData image = new GifImageData(bytes, limits);
            GifImageHelper.ProcessImage(image);
            return image.GetFrames();
        }

        /// <summary>Returns <c>List</c> of gif image frames.</summary>
        /// <param name="url">url of gif image</param>
        /// <returns>all frames of gif image</returns>
        public static IList<ImageData> CreateGifFrames(Uri url) {
            return CreateGifFrames(url, ImageMemoryLimit.DEFAULT);
        }

        /// <summary>Reads all GIF frames with explicit allocation limits.</summary>
        /// <param name="url">input URL</param>
        /// <param name="limits">allocation limit</param>
        /// <returns>decoded frames</returns>
        public static IList<ImageData> CreateGifFrames(Uri url, ImageMemoryLimit limits) {
            ValidateImageType(url, ImageType.GIF);
            GifImageData image = new GifImageData(url, limits);
            GifImageHelper.ProcessImage(image);
            return image.GetFrames();
        }

        /// <summary>Creates image data for a page in a JBIG2 image from a URL.</summary>
        /// <param name="url">URL of the JBIG2 image</param>
        /// <param name="page">page number</param>
        /// <returns>processed image data for the requested page</returns>
        public static ImageData CreateJbig2(Uri url, int page) {
            return CreateJbig2(url, page, ImageMemoryLimit.DEFAULT);
        }

        /// <summary>Reads a JBIG2 page with explicit allocation limits.</summary>
        /// <param name="url">input URL</param>
        /// <param name="page">one-based page number</param>
        /// <param name="limits">allocation limit</param>
        /// <returns>image data</returns>
        public static ImageData CreateJbig2(Uri url, int page, ImageMemoryLimit limits) {
            if (page < 1) {
                throw new ArgumentException("The page number must be greater than 0");
            }
            ValidateImageType(url, ImageType.JBIG2);
            ImageData image = new Jbig2ImageData(url, page, limits);
            Jbig2ImageHelper.ProcessImage(image);
            return image;
        }

        /// <summary>Creates image data for a page in a JBIG2 image from encoded bytes.</summary>
        /// <param name="bytes">encoded JBIG2 bytes</param>
        /// <param name="page">one-based page number</param>
        /// <returns>processed image data for the requested page</returns>
        public static ImageData CreateJbig2(byte[] bytes, int page) {
            return CreateJbig2(bytes, page, ImageMemoryLimit.DEFAULT);
        }

        /// <summary>Reads a JBIG2 page with explicit allocation limits.</summary>
        /// <param name="bytes">encoded image</param>
        /// <param name="page">one-based page number</param>
        /// <param name="limits">allocation limit</param>
        /// <returns>image data</returns>
        public static ImageData CreateJbig2(byte[] bytes, int page, ImageMemoryLimit limits) {
            if (page < 1) {
                throw new ArgumentException("The page number must be greater than 0");
            }
            ValidateImageType(bytes, ImageType.JBIG2);
            ImageData image = new Jbig2ImageData(bytes, page, limits);
            Jbig2ImageHelper.ProcessImage(image);
            return image;
        }

        /// <summary>
        /// Create an
        /// <see cref="ImageData"/>
        /// instance from a JPEG image URL.
        /// </summary>
        /// <param name="url">URL to create JPEG image data from</param>
        /// <returns>the created JPEG image</returns>
        public static ImageData CreateJpeg(Uri url) {
            return CreateJpeg(url, ImageMemoryLimit.DEFAULT);
        }

        /// <summary>Reads JPEG data with explicit allocation limits.</summary>
        /// <param name="url">input URL</param>
        /// <param name="limits">allocation limit</param>
        /// <returns>image data</returns>
        public static ImageData CreateJpeg(Uri url, ImageMemoryLimit limits) {
            ValidateImageType(url, ImageType.JPEG);
            ImageData image = new JpegImageData(url, limits);
            JpegImageHelper.ProcessImage(image);
            return image;
        }

        /// <summary>
        /// Creates an
        /// <see cref="ImageData"/>
        /// instance from a JPEG image raw bytes.
        /// </summary>
        /// <param name="bytes">raw bytes to create JPEG image data from</param>
        /// <returns>the created JPEG image</returns>
        public static ImageData CreateJpeg(byte[] bytes) {
            return CreateJpeg(bytes, ImageMemoryLimit.DEFAULT);
        }

        /// <summary>Reads JPEG data with explicit allocation limits.</summary>
        /// <param name="bytes">encoded image</param>
        /// <param name="limits">allocation limit</param>
        /// <returns>image data</returns>
        public static ImageData CreateJpeg(byte[] bytes, ImageMemoryLimit limits) {
            ValidateImageType(bytes, ImageType.JPEG);
            ImageData image = new JpegImageData(bytes, limits);
            JpegImageHelper.ProcessImage(image);
            return image;
        }

        /// <summary>
        /// Creates an
        /// <see cref="ImageData"/>
        /// instance from a JPEG2000 image URL.
        /// </summary>
        /// <param name="url">URL to create JPEG2000 image data from</param>
        /// <returns>the created JPEG2000 image</returns>
        public static ImageData CreateJpeg2000(Uri url) {
            return CreateJpeg2000(url, ImageMemoryLimit.DEFAULT);
        }

        /// <summary>Reads JPEG 2000 data with explicit allocation limits.</summary>
        /// <param name="url">input URL</param>
        /// <param name="limits">allocation limit</param>
        /// <returns>image data</returns>
        public static ImageData CreateJpeg2000(Uri url, ImageMemoryLimit limits) {
            ValidateImageType(url, ImageType.JPEG2000);
            ImageData image = new Jpeg2000ImageData(url, limits);
            Jpeg2000ImageHelper.ProcessImage(image);
            return image;
        }

        /// <summary>
        /// Creates an
        /// <see cref="ImageData"/>
        /// instance from a JPEG2000 image raw bytes.
        /// </summary>
        /// <param name="bytes">raw bytes to create JPEG2000 image data from</param>
        /// <returns>the created JPEG2000 image</returns>
        public static ImageData CreateJpeg2000(byte[] bytes) {
            return CreateJpeg2000(bytes, ImageMemoryLimit.DEFAULT);
        }

        /// <summary>Reads JPEG 2000 data with explicit allocation limits.</summary>
        /// <param name="bytes">encoded image</param>
        /// <param name="limits">allocation limit</param>
        /// <returns>image data</returns>
        public static ImageData CreateJpeg2000(byte[] bytes, ImageMemoryLimit limits) {
            ValidateImageType(bytes, ImageType.JPEG2000);
            ImageData image = new Jpeg2000ImageData(bytes, limits);
            Jpeg2000ImageHelper.ProcessImage(image);
            return image;
        }

        /// <summary>
        /// Creates an
        /// <see cref="ImageData"/>
        /// instance from a PNG image URL.
        /// </summary>
        /// <param name="url">URL to create PNG image data from</param>
        /// <returns>the created PNG image</returns>
        public static ImageData CreatePng(Uri url) {
            return CreatePng(url, ImageMemoryLimit.DEFAULT);
        }

        /// <summary>Reads PNG data with explicit allocation limits.</summary>
        /// <param name="url">input URL</param>
        /// <param name="limits">allocation limit</param>
        /// <returns>image data</returns>
        public static ImageData CreatePng(Uri url, ImageMemoryLimit limits) {
            ValidateImageType(url, ImageType.PNG);
            ImageData image = new PngImageData(url, limits);
            PngImageHelper.ProcessImage(image);
            return image;
        }

        /// <summary>
        /// Creates an
        /// <see cref="ImageData"/>
        /// instance from a PNG image raw bytes.
        /// </summary>
        /// <param name="bytes">raw bytes to create PNG image data from</param>
        /// <returns>the created PNG image</returns>
        public static ImageData CreatePng(byte[] bytes) {
            return CreatePng(bytes, ImageMemoryLimit.DEFAULT);
        }

        /// <summary>Reads PNG data with explicit allocation limits.</summary>
        /// <param name="bytes">encoded image</param>
        /// <param name="limits">allocation limit</param>
        /// <returns>image data</returns>
        public static ImageData CreatePng(byte[] bytes, ImageMemoryLimit limits) {
            ValidateImageType(bytes, ImageType.PNG);
            ImageData image = new PngImageData(bytes, limits);
            PngImageHelper.ProcessImage(image);
            return image;
        }

        /// <summary>Creates image data for a TIFF page from a URL.</summary>
        /// <param name="url">URL of the TIFF image</param>
        /// <param name="recoverFromImageError">whether to recover from malformed image data</param>
        /// <param name="page">page number</param>
        /// <param name="direct">whether to preserve directly embeddable TIFF data</param>
        /// <returns>processed image data for the requested page</returns>
        public static ImageData CreateTiff(Uri url, bool recoverFromImageError, int page, bool direct) {
            return CreateTiff(url, recoverFromImageError, page, direct, ImageMemoryLimit.DEFAULT);
        }

        /// <summary>Reads a TIFF page with explicit allocation limits.</summary>
        /// <param name="url">input URL</param>
        /// <param name="recoverFromImageError">whether to recover decoding errors</param>
        /// <param name="page">one-based page number</param>
        /// <param name="direct">whether to retain directly embeddable data</param>
        /// <param name="limits">allocation limit</param>
        /// <returns>image data</returns>
        public static ImageData CreateTiff(Uri url, bool recoverFromImageError, int page, bool direct, ImageMemoryLimit
             limits) {
            ValidateImageType(url, ImageType.TIFF);
            ImageData image = new TiffImageData(url, recoverFromImageError, page, direct, limits);
            TiffImageHelper.ProcessImage(image);
            return image;
        }

        /// <summary>Creates image data for a TIFF page from encoded bytes.</summary>
        /// <param name="bytes">encoded TIFF bytes</param>
        /// <param name="recoverFromImageError">whether to recover from malformed image data</param>
        /// <param name="page">one-based page number</param>
        /// <param name="direct">whether to preserve directly embeddable TIFF data</param>
        /// <returns>processed image data for the requested page</returns>
        public static ImageData CreateTiff(byte[] bytes, bool recoverFromImageError, int page, bool direct) {
            return CreateTiff(bytes, recoverFromImageError, page, direct, ImageMemoryLimit.DEFAULT);
        }

        /// <summary>Reads a TIFF page with explicit allocation limits.</summary>
        /// <param name="bytes">encoded image</param>
        /// <param name="recoverFromImageError">whether to recover decoding errors</param>
        /// <param name="page">one-based page number</param>
        /// <param name="direct">whether to retain directly embeddable data</param>
        /// <param name="limits">allocation limit</param>
        /// <returns>image data</returns>
        public static ImageData CreateTiff(byte[] bytes, bool recoverFromImageError, int page, bool direct, ImageMemoryLimit
             limits) {
            ValidateImageType(bytes, ImageType.TIFF);
            ImageData image = new TiffImageData(bytes, recoverFromImageError, page, direct, limits);
            TiffImageHelper.ProcessImage(image);
            return image;
        }

        /// <summary>Creates unprocessed raw image data.</summary>
        /// <param name="bytes">raw image bytes; the array is retained</param>
        /// <returns>raw image data with no dimensions or color information set</returns>
        public static ImageData CreateRawImage(byte[] bytes) {
            return CreateRawImage(bytes, ImageMemoryLimit.DEFAULT);
        }

        /// <summary>Creates unprocessed raw data retaining limits for subsequent image processing.</summary>
        /// <param name="bytes">raw image bytes; may be null until populated</param>
        /// <param name="limits">allocation limit</param>
        /// <returns>raw image data</returns>
        public static ImageData CreateRawImage(byte[] bytes, ImageMemoryLimit limits) {
            return new RawImageData(bytes, ImageType.RAW, limits);
        }

        /// <summary>Creates unprocessed raw data sharing an existing quota with a parent image.</summary>
        /// <param name="bytes">raw image bytes; the array is retained</param>
        /// <param name="quota">quota to share with the parent image</param>
        /// <returns>raw image data</returns>
        public static ImageData CreateRawImage(byte[] bytes, ImageMemoryQuota quota) {
            return new RawImageData(bytes, ImageType.RAW, quota);
        }

        /// <summary>
        /// Creates an
        /// <see cref="ImageData"/>
        /// instance from a WebP image URL.
        /// </summary>
        /// <param name="url">URL to create WebP image data from</param>
        /// <returns>the created WebP image</returns>
        public static ImageData CreateWebP(Uri url) {
            return CreateWebP(url, ImageMemoryLimit.DEFAULT);
        }

        /// <summary>Reads WebP data with explicit allocation limits.</summary>
        /// <param name="url">input URL</param>
        /// <param name="limits">allocation limit</param>
        /// <returns>image data</returns>
        public static ImageData CreateWebP(Uri url, ImageMemoryLimit limits) {
            ValidateImageType(url, ImageType.WEBP);
            return webpLoader.GetImageData(url, limits);
        }

        /// <summary>
        /// Creates an
        /// <see cref="ImageData"/>
        /// instance from a WebP image raw bytes.
        /// </summary>
        /// <param name="bytes">raw bytes to create WebP image data from</param>
        /// <returns>the created WebP image</returns>
        public static ImageData CreateWebP(byte[] bytes) {
            return CreateWebP(bytes, ImageMemoryLimit.DEFAULT);
        }

        /// <summary>Reads WebP data with explicit allocation limits.</summary>
        /// <param name="bytes">encoded image</param>
        /// <param name="limits">allocation limit</param>
        /// <returns>image data</returns>
        public static ImageData CreateWebP(byte[] bytes, ImageMemoryLimit limits) {
            ValidateImageType(bytes, ImageType.WEBP);
            return webpLoader.GetImageData(bytes, limits);
        }

        /// <summary>Checks if the type of image (based on first 8 bytes) is supported by factory.</summary>
        /// <remarks>
        /// Checks if the type of image (based on first 8 bytes) is supported by factory.
        /// <br />
        /// <b>Note:</b> if this method returns
        /// <see langword="true"/>
        /// it doesn't means that
        /// <see cref="Create(byte[])"/>
        /// won't throw exception
        /// </remarks>
        /// <param name="source">image raw bytes</param>
        /// <returns>
        /// 
        /// <see langword="true"/>
        /// if first eight bytes are recognised by factory as valid image type and
        /// <see langword="false"/>
        /// otherwise
        /// </returns>
        public static bool IsSupportedType(byte[] source) {
            if (source == null) {
                return false;
            }
            ImageType imageType = ImageTypeDetector.DetectImageType(source);
            return IsSupportedType(imageType);
        }

        /// <summary>Checks if the type of image (based on first 8 bytes) is supported by factory.</summary>
        /// <remarks>
        /// Checks if the type of image (based on first 8 bytes) is supported by factory.
        /// <br />
        /// <b>Note:</b> if this method returns
        /// <see langword="true"/>
        /// it doesn't means that
        /// <see cref="Create(byte[])"/>
        /// won't throw exception
        /// </remarks>
        /// <param name="source">image URL</param>
        /// <returns>
        /// 
        /// <see langword="true"/>
        /// if first eight bytes are recognised by factory as valid image type and
        /// <see langword="false"/>
        /// otherwise
        /// </returns>
        public static bool IsSupportedType(Uri source) {
            if (source == null) {
                return false;
            }
            ImageType imageType = ImageTypeDetector.DetectImageType(source);
            return IsSupportedType(imageType);
        }

        /// <summary>Checks if the type of image is supported by factory.</summary>
        /// <remarks>
        /// Checks if the type of image is supported by factory.
        /// <br />
        /// <b>Note:</b> if this method returns
        /// <see langword="true"/>
        /// it doesn't means that
        /// <see cref="Create(byte[])"/>
        /// won't throw exception
        /// </remarks>
        /// <param name="imageType">image type</param>
        /// <returns>
        /// 
        /// <see langword="true"/>
        /// if image type is supported and
        /// <see langword="false"/>
        /// otherwise
        /// </returns>
        public static bool IsSupportedType(ImageType imageType) {
            return imageType == ImageType.GIF || imageType == ImageType.JPEG || imageType == ImageType.JPEG2000 || imageType
                 == ImageType.PNG || imageType == ImageType.BMP || imageType == ImageType.TIFF || imageType == ImageType
                .JBIG2 || (imageType == ImageType.WEBP && webpLoader.IsWebPSupported());
        }

        private static ImageData CreateImageInstance(Uri source, bool recoverImage, ImageMemoryLimit limits) {
            ImageType imageType = ImageTypeDetector.DetectImageType(source);
            switch (imageType) {
                case ImageType.GIF: {
                    GifImageData image = new GifImageData(source, limits);
                    GifImageHelper.ProcessImage(image, 0);
                    return image.GetFrames()[0];
                }

                case ImageType.JPEG: {
                    ImageData image = new JpegImageData(source, limits);
                    JpegImageHelper.ProcessImage(image);
                    return image;
                }

                case ImageType.JPEG2000: {
                    ImageData image = new Jpeg2000ImageData(source, limits);
                    Jpeg2000ImageHelper.ProcessImage(image);
                    return image;
                }

                case ImageType.PNG: {
                    ImageData image = new PngImageData(source, limits);
                    PngImageHelper.ProcessImage(image);
                    return image;
                }

                case ImageType.BMP: {
                    ImageData image = new BmpImageData(source, false, limits);
                    BmpImageHelper.ProcessImage(image);
                    return image;
                }

                case ImageType.TIFF: {
                    ImageData image = new TiffImageData(source, recoverImage, 1, false, limits);
                    TiffImageHelper.ProcessImage(image);
                    return image;
                }

                case ImageType.JBIG2: {
                    ImageData image = new Jbig2ImageData(source, 1, limits);
                    Jbig2ImageHelper.ProcessImage(image);
                    return image;
                }

                case ImageType.WEBP: {
                    return webpLoader.GetImageData(source, limits);
                }

                default: {
                    throw new iText.IO.Exceptions.IOException(IoExceptionMessageConstant.IMAGE_FORMAT_CANNOT_BE_RECOGNIZED);
                }
            }
        }

        private static ImageData CreateImageInstance(byte[] bytes, bool recoverImage, ImageMemoryLimit limits) {
            ImageType imageType = ImageTypeDetector.DetectImageType(bytes);
            switch (imageType) {
                case ImageType.GIF: {
                    GifImageData image = new GifImageData(bytes, limits);
                    GifImageHelper.ProcessImage(image, 0);
                    return image.GetFrames()[0];
                }

                case ImageType.JPEG: {
                    ImageData image = new JpegImageData(bytes, limits);
                    JpegImageHelper.ProcessImage(image);
                    return image;
                }

                case ImageType.JPEG2000: {
                    ImageData image = new Jpeg2000ImageData(bytes, limits);
                    Jpeg2000ImageHelper.ProcessImage(image);
                    return image;
                }

                case ImageType.PNG: {
                    ImageData image = new PngImageData(bytes, limits);
                    PngImageHelper.ProcessImage(image);
                    return image;
                }

                case ImageType.BMP: {
                    ImageData image = new BmpImageData(bytes, false, limits);
                    BmpImageHelper.ProcessImage(image);
                    return image;
                }

                case ImageType.TIFF: {
                    ImageData image = new TiffImageData(bytes, recoverImage, 1, false, limits);
                    TiffImageHelper.ProcessImage(image);
                    return image;
                }

                case ImageType.JBIG2: {
                    ImageData image = new Jbig2ImageData(bytes, 1, limits);
                    Jbig2ImageHelper.ProcessImage(image);
                    return image;
                }

                case ImageType.WEBP: {
                    return webpLoader.GetImageData(bytes, limits);
                }

                default: {
                    throw new iText.IO.Exceptions.IOException(IoExceptionMessageConstant.IMAGE_FORMAT_CANNOT_BE_RECOGNIZED);
                }
            }
        }

        private static IList<ImageData> ProcessGifImageAndExtractFrames(int[] frameNumbers, GifImageData image) {
            JavaUtil.Sort(frameNumbers);
            GifImageHelper.ProcessImage(image, frameNumbers[frameNumbers.Length - 1] - 1);
            IList<ImageData> frames = new List<ImageData>();
            foreach (int frame in frameNumbers) {
                frames.Add(image.GetFrames()[frame - 1]);
            }
            return frames;
        }

        private static void ValidateImageType(byte[] image, ImageType expectedType) {
            ImageType detectedType = ImageTypeDetector.DetectImageType(image);
            if (detectedType != expectedType) {
                throw new ArgumentException(expectedType.ToString() + " image expected. Detected image type: " + detectedType
                    .ToString());
            }
        }

        private static void ValidateImageType(Uri imageUrl, ImageType expectedType) {
            ImageType detectedType = ImageTypeDetector.DetectImageType(imageUrl);
            if (detectedType != expectedType) {
                throw new ArgumentException(expectedType.ToString() + " image expected. Detected image type: " + detectedType
                    .ToString());
            }
        }

        private static Type GetWebPClass(String partialName) {
            String classFullName = null;

            Assembly ioAssembly = typeof(ImageDataFactory).GetAssembly();
            try {
                string webPVersion = ioAssembly.GetName().Version.ToString();
                string format = "{0}, Version={1}, Culture=neutral, PublicKeyToken=8354ae6d2174ddca";
                classFullName = String.Format(format, partialName, webPVersion);
            } catch (Exception ignored) {
            }

            Type type = null;
            if (classFullName != null) {
                String fileLoadExceptionMessage = null;
                try {
                    type = System.Type.GetType(classFullName);
                } catch (FileLoadException fileLoadException) {
                    fileLoadExceptionMessage = fileLoadException.Message;
                }
                if (type == null) {
                    // try to find webp-image-support assembly by it's partial name and check if it refers to current version of itext core
                    try {
                        type = System.Type.GetType(partialName);
                    } catch {
                        // ignore
                    }
                    if (type != null) {
                        bool doesReferToCurrentVersionOfCore = false;
                        foreach (AssemblyName assemblyName in type.GetAssembly().GetReferencedAssemblies()) {
                            if ("itext.io".Equals(assemblyName.Name)) {
                                doesReferToCurrentVersionOfCore = assemblyName.Version.Equals(ioAssembly.GetName().Version);
                                break;
                            }
                        }
                        if (!doesReferToCurrentVersionOfCore) {
                            type = null;
                        }
                    }
                    if (type == null && fileLoadExceptionMessage != null) {
                        LazyLogger logger = new LazyLogger(typeof(ImageDataFactory));
                        logger.Error(() => fileLoadExceptionMessage);
                    }
                }
            }

            return type;
        }
    }
}
