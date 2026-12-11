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

namespace iText.IO.Source {
    /// <summary>A byte array output stream which bounds both its size and buffer growth during decompression.</summary>
    public class MemoryLimitOutputStream : MemoryStream {
        /// <summary>The maximum size of array to allocate.
        /// Attempts to allocate larger arrays will result in an exception.</summary>
        private const int DEFAULT_MAX_STREAM_SIZE = int.MaxValue - 8;

        private readonly int maxStreamSize;

        private readonly ImageMemoryQuota imageMemoryQuota;

        /// <summary>Creates an output stream with an image memory quota</summary>
        /// <param name="imageMemoryQuota">image memory quota</param>
        public MemoryLimitOutputStream(ImageMemoryQuota imageMemoryQuota)
            : base() {
            this.imageMemoryQuota = imageMemoryQuota;
            this.maxStreamSize = (int)Math.Min(DEFAULT_MAX_STREAM_SIZE, imageMemoryQuota.GetMaxSize() - imageMemoryQuota.GetUsedSize
                ());
        }

        /// <summary><inheritDoc/></summary>
        public override byte[] ToArray() {
            imageMemoryQuota.AcquireMemory(Length);
            return base.ToArray();
        }

        /// <summary><inheritDoc/></summary>
        public new void Write(int b) {
            Write(new[] {(byte)b}, 0, 1);
        }

        /// <summary><inheritDoc/></summary>
        public override void Write(byte[] b, int off, int len) {
            if (off < 0 || off > b.Length || len < 0 || len > b.Length - off) {
                throw new IndexOutOfRangeException();
            }
            EnsureCapacity(len);
            imageMemoryQuota.AcquireMemory(len);
            base.Write(b, off, len);
        }

        private void EnsureCapacity(int len) {
            // Currently it is a copy/paste from MemoryLimitsAwareOutputStream in kernel
            int minCapacity = checked((int)Length + len);
            if (minCapacity < 0) {
                throw new iText.IO.Exceptions.IOException(IoExceptionMessageConstant.DURING_DECOMPRESSION_SINGLE_STREAM_OCCUPIED_MORE_THAN_MAX_INTEGER_VALUE
                    );
            }
            if (minCapacity > maxStreamSize) {
                throw new iText.IO.Exceptions.IOException(IoExceptionMessageConstant.DURING_DECOMPRESSION_SINGLE_STREAM_OCCUPIED_MORE_MEMORY_THAN_ALLOWED
                    ).SetMessageParams(maxStreamSize);
            }
            // calculate new capacity
            int newCapacity = Capacity;
            // Here we "predict" how buf is going to grow in ByteArrayOutputStream
            // to not allow it to grow over maxStreamSize
            if (newCapacity < minCapacity) {
                newCapacity = Capacity << 1;
                if (newCapacity < 0 || newCapacity - minCapacity < 0) {
                    // overflow
                    newCapacity = minCapacity;
                }
            }
            if (newCapacity - maxStreamSize > 0) {
                newCapacity = maxStreamSize;
                Capacity = newCapacity;
            }
        }
    }
}
