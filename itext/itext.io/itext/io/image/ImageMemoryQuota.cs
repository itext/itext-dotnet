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
using iText.IO.Exceptions;

namespace iText.IO.Image {
    /// <summary>Tracks the memory charged while one image is being read.</summary>
    public sealed class ImageMemoryQuota {
        private readonly long maxSize;

        private long used = 0;

        /// <summary>Creates an independent quota.</summary>
        /// <param name="encodedSize">complete encoded source size in bytes</param>
        /// <param name="limits">settings containing the absolute ceiling</param>
        public ImageMemoryQuota(long encodedSize, ImageMemoryLimit limits)
            : this(encodedSize, limits, ImageType.NONE) {
        }

        /// <summary>Creates an independent quota.</summary>
        /// <param name="encodedSize">complete encoded source size in bytes</param>
        /// <param name="limits">settings containing the absolute ceiling</param>
        /// <param name="imageType">image type</param>
        public ImageMemoryQuota(long encodedSize, ImageMemoryLimit limits, ImageType imageType) {
            maxSize = limits.UsesDefaultScaling() ? CalculateImageMemoryLimit(encodedSize, ImageMemoryLimit.MINIMUM_IMAGE_MEMORY_LIMIT
                , limits.GetMaxAllocationSize(), ImageMemoryLimit.GetMemoryScaleCoefficient(imageType)) : limits.GetMaxAllocationSize
                ();
            AcquireMemory(encodedSize);
        }

        /// <summary>Creates an independent quota with default 1 GB limit.</summary>
        public ImageMemoryQuota()
            : this(ImageMemoryLimit.DEFAULT.GetMaxAllocationSize()) {
        }

        /// <summary>Creates an independent quota with the provided max allocation size.</summary>
        /// <param name="maxSize">maximum memory in bytes</param>
        public ImageMemoryQuota(long maxSize) {
            this.maxSize = maxSize;
        }

        /// <summary>Gets the maximum cumulative memory allowed for the image.</summary>
        /// <returns>maximum memory in bytes</returns>
        public long GetMaxSize() {
            return maxSize;
        }

        /// <summary>Gets the memory charged so far.</summary>
        /// <returns>charged memory in bytes</returns>
        public long GetUsedSize() {
            return used;
        }

        /// <summary>Acquires memory.</summary>
        /// <param name="size">bytes to acquire</param>
        /// <returns>the acquired size</returns>
        public int AcquireMemory(long size) {
            IsIntegerExceeded(size);
            AllocateMemory(size);
            return (int)size;
        }

        /// <summary>Acquires memory for an array of elements.</summary>
        /// <param name="count">number of elements</param>
        /// <param name="bytesPerElement">bytes per element</param>
        /// <returns>count</returns>
        public int AcquireMemory(long count, long bytesPerElement) {
            IsIntegerExceeded(count);
            IsIntegerExceeded(bytesPerElement);
            AllocateMemory(count * bytesPerElement);
            return (int)count;
        }

//\cond DO_NOT_DOCUMENT
        internal static iText.IO.Image.ImageMemoryQuota ForSourceRead(ImageMemoryLimit limits) {
            return new iText.IO.Image.ImageMemoryQuota(limits.GetMaxAllocationSize());
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal iText.IO.Image.ImageMemoryQuota FinishSourceRead(int encodedSize, ImageMemoryLimit limits, ImageType
             imageType) {
            iText.IO.Image.ImageMemoryQuota result = new iText.IO.Image.ImageMemoryQuota(encodedSize, limits, imageType
                );
            // - encodedSize because it is already allocated in the constructor above
            result.AcquireMemory(GetUsedSize() - encodedSize);
            return result;
        }
//\endcond

        private static void IsIntegerExceeded(long value) {
            if (value > int.MaxValue || value < 0) {
                throw new iText.IO.Exceptions.IOException(IoExceptionMessageConstant.IMAGE_ALLOCATION_EXCEEDS_INT_CALCULATION
                    );
            }
        }

        private void AllocateMemory(long size) {
            if (size > maxSize - used) {
                throw new iText.IO.Exceptions.IOException(IoExceptionMessageConstant.IMAGE_ALLOCATION_EXCEEDS_LIMIT).SetMessageParams
                    (maxSize);
            }
            used += size;
        }

        /// <summary>Calculates an image quota with a lower floor and an upper limit.</summary>
        /// <param name="encodedSize">encoded image size in bytes</param>
        /// <param name="minimumLimit">minimum image quota in bytes</param>
        /// <param name="absoluteLimit">maximum image quota in bytes</param>
        /// <param name="scaleCoefficient">a multiplier</param>
        /// <returns>the scaled quota bounded by the minimum and maximum limits</returns>
        private static long CalculateImageMemoryLimit(long encodedSize, long minimumLimit, long absoluteLimit, int
             scaleCoefficient) {
            long scaledLimit = encodedSize * scaleCoefficient;
            return Math.Min(absoluteLimit, Math.Max(minimumLimit, scaledLimit));
        }
    }
}
