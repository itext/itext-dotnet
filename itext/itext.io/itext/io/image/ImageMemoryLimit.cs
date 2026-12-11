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
    /// <summary>Sets the memory limits used while reading an image.</summary>
    public sealed class ImageMemoryLimit {
//\cond DO_NOT_DOCUMENT
        internal const long MINIMUM_IMAGE_MEMORY_LIMIT = 200L * 1024 * 1024;
//\endcond

        private const long DEFAULT_MAX_ALLOCATION_SIZE = 1024L * 1024 * 1024;

        private const int SMALL_SCALE_MEMORY_COEFFICIENT = 10;

        private const int MEDIUM_SCALE_MEMORY_COEFFICIENT = 300;

        private const int LARGE_SCALE_MEMORY_COEFFICIENT = 6500;

        private readonly long maxAllocationSize;

        private readonly bool useDefaultScaling;

        /// <summary>Default Limit.</summary>
        public static readonly iText.IO.Image.ImageMemoryLimit DEFAULT = new iText.IO.Image.ImageMemoryLimit(DEFAULT_MAX_ALLOCATION_SIZE
            , true);

        /// <summary>Unlimited image memory.</summary>
        public static readonly iText.IO.Image.ImageMemoryLimit UNLIMITED = new iText.IO.Image.ImageMemoryLimit(long.MaxValue
            , false);

        /// <summary>
        /// Creates a new
        /// <see cref="ImageMemoryLimit"/>.
        /// </summary>
        /// <remarks>
        /// Creates a new
        /// <see cref="ImageMemoryLimit"/>.
        /// <para />
        /// Notice that iText can use more memory to process the image than its original size due to compressed data handling
        /// and other processes. High-resolution images might require a higher setting than 1GB which is default top limit.
        /// Rapidly expanding formats like WEBP or PNG can also exceed this limit.
        /// </remarks>
        /// <param name="maxAllocationSize">maximum size for image's cumulative quota</param>
        public ImageMemoryLimit(long maxAllocationSize)
            : this(maxAllocationSize, false) {
        }

        private ImageMemoryLimit(long maxAllocationSize, bool useDefaultScaling) {
            if (maxAllocationSize <= 0) {
                throw new ArgumentException("Image allocation limit must be positive");
            }
            this.maxAllocationSize = maxAllocationSize;
            this.useDefaultScaling = useDefaultScaling;
        }

        /// <summary>Gets maximum size for an image's cumulative memory quota.</summary>
        /// <remarks>
        /// Gets maximum size for an image's cumulative memory quota.
        /// The effective limit also depends on the encoded source size.
        /// </remarks>
        /// <returns>maximum size in bytes</returns>
        public long GetMaxAllocationSize() {
            return maxAllocationSize;
        }

//\cond DO_NOT_DOCUMENT
        internal bool UsesDefaultScaling() {
            return useDefaultScaling;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static int GetMemoryScaleCoefficient(ImageType imageType) {
            switch (imageType) {
                case ImageType.BMP:
                case ImageType.JPEG:
                case ImageType.JPEG2000:
                case ImageType.JBIG2:
                case ImageType.WMF: {
                    return SMALL_SCALE_MEMORY_COEFFICIENT;
                }

                case ImageType.GIF:
                case ImageType.PNG:
                case ImageType.TIFF: {
                    return MEDIUM_SCALE_MEMORY_COEFFICIENT;
                }

                case ImageType.WEBP:
                default: {
                    return LARGE_SCALE_MEMORY_COEFFICIENT;
                }
            }
        }
//\endcond
    }
}
