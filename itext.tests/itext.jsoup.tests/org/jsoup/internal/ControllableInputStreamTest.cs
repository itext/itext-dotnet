/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System.IO;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Internal {
    [NUnit.Framework.Category("UnitTest")]
    public class ControllableInputStreamTest {
        [NUnit.Framework.Test]
        public virtual void RespectsMaxCapDuringFill() {
            byte[] data = iText.Sharpen.Runtime.JavaString.GetBytes("0123456789");
            // 10 bytes
            ControllableInputStreamTest.CountingInputStream counting = new ControllableInputStreamTest.CountingInputStream
                (new MemoryStream(data));
            ControllableInputStream @in = ControllableInputStream.Wrap(counting, 5);
            // cap at 5 bytes
            byte[] buf = new byte[10];
            int read = iText.Sharpen.Runtime.JavaIO.Read(@in, buf);
            NUnit.Framework.Assert.AreEqual(5, read, "should only read up to cap");
            NUnit.Framework.Assert.AreEqual(5, counting.count, "underlying stream should not be pulled past cap");
            NUnit.Framework.Assert.IsFalse(@in.BaseReadFully(), "cap hit is not EOF");
            int second = iText.Sharpen.Runtime.JavaIO.Read(@in, buf);
            NUnit.Framework.Assert.AreEqual(-1, second, "further reads return -1 once cap is exhausted");
            NUnit.Framework.Assert.IsFalse(@in.BaseReadFully(), "still not true EOF");
            @in.Close();
        }

        [NUnit.Framework.Test]
        public virtual void CompactsBufferWithActiveMark() {
            int size = SharedConstants.DefaultBufferSize * 2;
            byte[] data = new byte[size];
            for (int i = 0; i < size; i++) {
                data[i] = (byte)(i % 256);
            }
            ControllableInputStream @in = ControllableInputStream.Wrap(new MemoryStream(data), 0);
            byte[] first = new byte[500];
            NUnit.Framework.Assert.AreEqual(500, iText.Sharpen.Runtime.JavaIO.Read(@in, first));
            @in.Mark(SharedConstants.DefaultBufferSize);
            // mark at logical pos 500
            byte[] consume = new byte[SharedConstants.DefaultBufferSize];
            int firstRead = iText.Sharpen.Runtime.JavaIO.Read(@in, consume);
            // serves remainder of current buffer (BufferSize - 500)
            NUnit.Framework.Assert.AreEqual(SharedConstants.DefaultBufferSize - 500, firstRead);
            byte[] more = new byte[1000];
            int secondRead = iText.Sharpen.Runtime.JavaIO.Read(@in, more);
            // triggers fill() with active mark, then consumes from freshly filled buffer
            NUnit.Framework.Assert.AreEqual(SharedConstants.DefaultBufferSize - firstRead, secondRead);
            @in.Reset();
            // should rewind to mark despite prior compaction
            byte[] reread = new byte[1000];
            NUnit.Framework.Assert.AreEqual(1000, iText.Sharpen.Runtime.JavaIO.Read(@in, reread));
            for (int i = 0; i < reread.Length; i++) {
                NUnit.Framework.Assert.AreEqual(data[500 + i], reread[i], "byte mismatch at " + i);
            }
            @in.Close();
        }

        private sealed class CountingInputStream : JavaFilterInputStream {
//\cond DO_NOT_DOCUMENT
            internal int count = 0;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal CountingInputStream(Stream @in)
                : base(@in) {
            }
//\endcond

            public override int Read(byte[] b, int off, int len) {
                int r = base.Read(b, off, len);
                if (r > 0) {
                    count += r;
                }
                return r;
            }

            public override int ReadByte() {
                int r = base.ReadByte();
                if (r != -1) {
                    count++;
                }
                return r;
            }
        }
    }
}
