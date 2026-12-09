/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.IO;
using Org.Jsoup.Helper;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Internal {
//\cond DO_NOT_DOCUMENT
    /// <summary>A simple implementation of a buffered input stream, in which we can control the byte[] buffer to recycle it.
    ///     </summary>
    /// <remarks>
    /// A simple implementation of a buffered input stream, in which we can control the byte[] buffer to recycle it. Not safe for
    /// use between threads; no sync or locks. The buffer is borrowed on initial demand in fill.
    /// </remarks>
    /// <since>1.18.2</since>
    internal class SimpleBufferedInput : JavaFilterInputStream {
//\cond DO_NOT_DOCUMENT
        internal const int BufferSize = SharedConstants.DefaultBufferSize;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static readonly SoftPool<byte[]> BufferPool = new SoftPool<byte[]>(() => new byte[BufferSize]);
//\endcond

        private int capRemaining = int.MaxValue;

        // how many bytes we are allowed to pull from the underlying stream
        private byte[] byteBuf;

        // the byte buffer; recycled via SoftPool. Created in fill if required
        private int bufPos;

        private int bufLength;

        private int bufMark = -1;

        // mark set by ControllableInputStream; -1 when unset
        private bool inReadFully = false;

//\cond DO_NOT_DOCUMENT
        // true when the underlying inputstream has been read fully
        internal SimpleBufferedInput(Stream @in)
            : base(@in) {
            if (@in == null) {
                inReadFully = true;
            }
        }
//\endcond

        // effectively an empty stream
        public override int ReadByte() {
            if (bufPos >= bufLength) {
                Fill();
                if (bufPos >= bufLength) {
                    return -1;
                }
            }
            return GetBuf()[bufPos++] & 0xff;
        }

        public override int Read(byte[] dest, int offset, int desiredLen) {
            Validate.NotNull(dest);
            if (offset < 0 || desiredLen < 0 || desiredLen > dest.Length - offset) {
                throw new ArgumentOutOfRangeException();
            }
            else {
                if (desiredLen == 0) {
                    return 0;
                }
            }
            int bufAvail = bufLength - bufPos;
            if (bufAvail <= 0) {
                // can't serve from the buffer
                Fill();
                bufAvail = bufLength - bufPos;
            }
            int read = Math.Min(bufAvail, desiredLen);
            if (read <= 0) {
                return -1;
            }
            Array.Copy(GetBuf(), bufPos, dest, offset, read);
            bufPos += read;
            return read;
        }

        private void Fill() {
            if (inReadFully) {
                return;
            }
            if (byteBuf == null) {
                // get one on first demand
                byteBuf = (byte[])BufferPool.Borrow();
            }
            Compact();
            bufLength = bufPos;
            int toRead = Math.Min(byteBuf.Length - bufPos, capRemaining);
            if (toRead <= 0) {
                return;
            }
            int read = iText.Sharpen.Runtime.JavaIO.Read(@in, byteBuf, bufPos, toRead);
            if (read > 0) {
                bufLength = read + bufPos;
                capRemaining -= read;
                while (byteBuf.Length - bufLength > 0 && capRemaining > 0) {
                    // read in more if we have space, without blocking
                    try {
                        if (iText.Sharpen.Runtime.JavaIO.Available(@in) < 1) {
                            break;
                        }
                    }
                    catch (IOException) {
                        break;
                    }
                    // available() is advisory; keep the bytes we've already buffered
                    toRead = Math.Min(byteBuf.Length - bufLength, capRemaining);
                    if (toRead <= 0) {
                        break;
                    }
                    read = iText.Sharpen.Runtime.JavaIO.Read(@in, byteBuf, bufLength, toRead);
                    if (read <= 0) {
                        break;
                    }
                    bufLength += read;
                    capRemaining -= read;
                }
            }
            if (read == -1) {
                inReadFully = true;
            }
        }

//\cond DO_NOT_DOCUMENT
        internal virtual byte[] GetBuf() {
            Validate.NotNull(byteBuf);
            return byteBuf;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Check if the underlying InputStream has been read fully.</summary>
        /// <remarks>Check if the underlying InputStream has been read fully. There may still content in this buffer to be consumed.
        ///     </remarks>
        /// <returns>true if the underlying inputstream has been read fully.</returns>
        internal virtual bool BaseReadFully() {
            return inReadFully;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void ResetFullyRead() {
            if (@in != null) {
                // for null-wrapped streams, leave as fully read to avoid fill() on a null input
                inReadFully = false;
            }
        }
//\endcond

        public override int Available() {
            int buffered = (byteBuf != null) ? (bufLength - bufPos) : 0;
            if (buffered > 0) {
                return buffered;
            }
            // doesn't include those in.available(), but mostly used as a block test
            return inReadFully ? 0 : iText.Sharpen.Runtime.JavaIO.Available(@in);
        }

//\cond DO_NOT_DOCUMENT
        internal virtual void CapRemaining(int newRemaining) {
            capRemaining = Math.Max(0, newRemaining);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void SetMark() {
            bufMark = bufPos;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void RewindToMark() {
            if (bufMark < 0) {
                throw new IOException("Resetting to invalid mark");
            }
            bufPos = bufMark;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void ClearMark() {
            bufMark = -1;
        }
//\endcond

        private void Compact() {
            if (byteBuf == null || bufPos == 0) {
                return;
            }
            int keepFrom = bufMark >= 0 ? bufMark : bufPos;
            if (keepFrom <= 0) {
                return;
            }
            int remaining = bufLength - keepFrom;
            if (remaining > 0) {
                Array.Copy(byteBuf, keepFrom, byteBuf, 0, remaining);
            }
            bufLength = remaining;
            bufPos -= keepFrom;
            if (bufMark >= 0) {
                bufMark -= keepFrom;
            }
        }

        public override void Close() {
            if (@in != null) {
                base.Close();
            }
            if (byteBuf == null) {
                return;
            }
            // already closed, or never allocated
            BufferPool.Release((byte[])byteBuf);
            // return the buffer to the pool
            byteBuf = null;
        }
        // NPE further attempts to read
    }
//\endcond
}
