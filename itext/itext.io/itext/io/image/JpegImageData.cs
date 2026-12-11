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

namespace iText.IO.Image {
    /// <summary>Image data originating from a JPEG image.</summary>
    public class JpegImageData : ImageData {
        /// <summary>Creates JPEG image data to be loaded from a URL.</summary>
        /// <param name="url">
        /// source URL, not
        /// <see langword="null"/>
        /// </param>
        [System.ObsoleteAttribute(@"use JpegImageData(System.Uri, ImageMemoryLimit) instead")]
        protected internal JpegImageData(Uri url)
            : this(url, ImageMemoryLimit.DEFAULT) {
        }

        /// <summary>Creates JPEG image data to be loaded from a URL.</summary>
        /// <param name="url">
        /// source URL, not
        /// <see langword="null"/>
        /// </param>
        /// <param name="limits">memory limits for the image</param>
        protected internal JpegImageData(Uri url, ImageMemoryLimit limits)
            : base(url, ImageType.JPEG, limits) {
        }

        /// <summary>Creates JPEG image data from encoded bytes.</summary>
        /// <param name="bytes">encoded JPEG bytes; the array is retained</param>
        [System.ObsoleteAttribute(@"use JpegImageData(byte[], ImageMemoryLimit) instead")]
        protected internal JpegImageData(byte[] bytes)
            : this(bytes, ImageMemoryLimit.DEFAULT) {
        }

        /// <summary>Creates JPEG image data from encoded bytes.</summary>
        /// <param name="bytes">encoded JPEG bytes; the array is retained</param>
        /// <param name="limits">memory limits for the image</param>
        protected internal JpegImageData(byte[] bytes, ImageMemoryLimit limits)
            : base(bytes, ImageType.JPEG, limits) {
        }
    }
}
