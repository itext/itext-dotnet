/*
This file is part of the iText (R) project.
Copyright (c) 1998-2027 Apryse Group NV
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
using iText.Commons.Internal.Runtime;
using iText.Commons.Utils;
using iText.Kernel.Exceptions;
using iText.Test;

namespace iText.Kernel.Pdf {
    [NUnit.Framework.Category("UnitTest")]
    public class MemoryLimitsAwareOutputStreamTest : ExtendedITextTest {
        [NUnit.Framework.Test]
        public virtual void MaxSizeTest() {
            byte[] bigArray = new byte[70];
            byte[] smallArray = new byte[31];
            MemoryLimitsAwareOutputStream stream = new MemoryLimitsAwareOutputStream();
            stream.SetMaxStreamSize(100);
            NUnit.Framework.Assert.AreEqual(100, stream.GetMaxStreamSize());
            stream.Write(bigArray, 0, bigArray.Length);
            NUnit.Framework.Assert.AreEqual(bigArray.Length, stream.Length);
            MemoryLimitsAwareException exception = NUnit.Framework.Assert.Catch<MemoryLimitsAwareException>(() => stream
                .Write(smallArray, 0, smallArray.Length));
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(KernelExceptionMessageConstant.DURING_DECOMPRESSION_SINGLE_STREAM_OCCUPIED_MORE_MEMORY_THAN_ALLOWED
                , "0MB"), exception.Message);
        }

        [NUnit.Framework.Test]
        public virtual void NegativeSizeTest() {
            byte[] zeroArray = new byte[0];
            MemoryLimitsAwareOutputStream stream = new MemoryLimitsAwareOutputStream();
            stream.SetMaxStreamSize(-100);
            NUnit.Framework.Assert.AreEqual(-100, stream.GetMaxStreamSize());
            MemoryLimitsAwareException exception = NUnit.Framework.Assert.Catch<MemoryLimitsAwareException>(() => stream
                .Write(zeroArray, 0, zeroArray.Length));
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(KernelExceptionMessageConstant.DURING_DECOMPRESSION_SINGLE_STREAM_OCCUPIED_MORE_MEMORY_THAN_ALLOWED
                , "0MB"), exception.Message);
        }

        [NUnit.Framework.Test]
        public virtual void IncorrectLengthTest() {
            MemoryLimitsAwareOutputStream stream = new MemoryLimitsAwareOutputStream();
            NUnit.Framework.Assert.Catch<IndexOutOfRangeException>(() => stream.Write(new byte[1], 0, -1));
        }

        [NUnit.Framework.Test]
        public virtual void MaxSizeSingleByteWritesTest() {
            MemoryLimitsAwareOutputStream stream = new MemoryLimitsAwareOutputStream();
            stream.SetMaxStreamSize(100);
            for (int i = 0; i < 100; i++) {
                stream.Write(0);
            }
            NUnit.Framework.Assert.AreEqual(100, stream.Length);
            MemoryLimitsAwareException exception = NUnit.Framework.Assert.Catch<MemoryLimitsAwareException>(() => stream
                .Write(0));
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(KernelExceptionMessageConstant.DURING_DECOMPRESSION_SINGLE_STREAM_OCCUPIED_MORE_MEMORY_THAN_ALLOWED
                , "0MB"), exception.Message);
        }
    }
}
