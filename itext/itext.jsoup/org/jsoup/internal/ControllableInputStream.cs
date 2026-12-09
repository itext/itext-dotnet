/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.IO;
using System.Threading;
using Org.Jsoup;
using Org.Jsoup.Helper;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Internal {
    /// <summary>
    /// A jsoup internal class (so don't use it as there is no contract API) that enables controls on a buffered input stream,
    /// namely a maximum read size, and the ability to Thread.interrupt() the read.
    /// </summary>
    public class ControllableInputStream : JavaFilterInputStream {
        // reimplemented from ConstrainableInputStream for JDK21 - extending BufferedInputStream will pin threads during read
        private readonly SimpleBufferedInput buff;

        // super.in, but typed as SimpleBufferedInput
        private int maxSize;

        // logical cap exposed to callers (0 == unlimited)
        private long startTime;

        // start time for timeout checks, nanos
        private long timeout = 0;

        // optional max time of request
        private int remaining;

        // how many bytes may still be returned to caller under the current cap
        private int markPos;

        // logical readPos snapshot for InputStream.mark/reset (not a buffer cursor)
        private bool interrupted;

        // true if Thread.interrupted() was detected, used to latch interrupted state
        private bool allowClose = true;

        // for cases where we want to re-read the input, can ignore .close() from the parser
        // if we are tracking progress, will have the expected content length and progress callback state
        private int contentLength = -1;

        // expected content length for progress; -1 == unknown
        private int readPos = 0;

        // amount read; can be reset()
        private ControllableInputStream(SimpleBufferedInput @in, int maxSize)
            : base(@in) {
            Validate.IsTrue(maxSize >= 0);
            buff = @in;
            this.maxSize = maxSize;
            remaining = maxSize;
            markPos = -1;
            startTime = System.DateTime.Now.Ticks;
        }

        /// <summary>If this InputStream is not already a ControllableInputStream, let it be one.</summary>
        /// <param name="in">
        /// the input stream to (maybe) wrap. A
        /// <see langword="null"/>
        /// input will create an empty wrapped stream.
        /// </param>
        /// <param name="maxSize">the maximum size to allow to be read. 0 == infinite.</param>
        /// <returns>a controllable input stream</returns>
        public static Org.Jsoup.Internal.ControllableInputStream Wrap(Stream @in, int maxSize) {
            // bufferSize currently unused; consider implementing as a min size in the SoftPool recycler
            if (@in is Org.Jsoup.Internal.ControllableInputStream) {
                return (Org.Jsoup.Internal.ControllableInputStream)@in;
            }
            else {
                return new Org.Jsoup.Internal.ControllableInputStream(new SimpleBufferedInput(@in), maxSize);
            }
        }

        /// <summary>If this InputStream is not already a ControllableInputStream, let it be one.</summary>
        /// <param name="in">the input stream to (maybe) wrap</param>
        /// <param name="bufferSize">the buffer size to use when reading</param>
        /// <param name="maxSize">the maximum size to allow to be read. 0 == infinite.</param>
        /// <returns>a controllable input stream</returns>
        public static Org.Jsoup.Internal.ControllableInputStream Wrap(Stream @in, int bufferSize, int maxSize) {
            // todo - bufferSize currently unused; consider implementing as a min size in the SoftPool recycler; or just deprecate if always DefaultBufferSize
            return Wrap((Stream)@in, maxSize);
        }

        public override int Read(byte[] b, int off, int len) {
            if (readPos == 0) {
            }
            // emits a progress
            bool capped = maxSize != 0;
            if (interrupted || capped && remaining <= 0) {
                return -1;
            }
            if (iText.Sharpen.Runtime.JavaThread.IsInterrupted(System.Threading.Thread.CurrentThread)) {
                // interrupted latches, because parse() may call twice
                interrupted = true;
                return -1;
            }
            if (capped && len > remaining) {
                len = remaining;
            }
            // don't read more than desired, even if available
            buff.CapRemaining(capped ? remaining : int.MaxValue);
            while (true) {
                // loop trying to read until we get some data or hit the overall timeout, if we have one
                if (Expired()) {
                    throw new TimeoutException("Read timeout");
                }
                try {
                    int read = base.Read(b, off, len);
                    if (read == -1) {
                        // completed
                        contentLength = readPos;
                    }
                    else {
                        if (capped && read > 0) {
                            remaining -= read;
                        }
                        // track bytes returned to the caller
                        readPos += read;
                    }
                    return read;
                }
                catch (TimeoutException e) {
                    if (Expired() || timeout == 0) {
                        throw;
                    }
                }
            }
        }

        public override bool MarkSupported() {
            return true;
        }

        /// <summary>Reads this inputstream to a ByteBuffer.</summary>
        /// <remarks>
        /// Reads this inputstream to a ByteBuffer. The supplied max may be less than the inputstream's max, to support
        /// reading just the first bytes.
        /// </remarks>
        public static JavaByteBuffer ReadToByteBuffer(Stream @in, int max) {
            Validate.IsTrue(max >= 0, "maxSize must be 0 (unlimited) or larger");
            Validate.NotNull(@in);
            bool capped = max > 0;
            byte[] readBuf = SimpleBufferedInput.BufferPool.Borrow();
            // Share the same byte[] pool as SBI
            int outSize = capped ? Math.Min(max, SharedConstants.DefaultBufferSize) : SharedConstants.DefaultBufferSize;
            JavaByteBuffer outBuf = JavaByteBuffer.Allocate(outSize);
            try {
                int remaining = max;
                int read;
                while ((read = iText.Sharpen.Runtime.JavaIO.Read(@in, readBuf, 0, capped ? Math.Min(remaining, SharedConstants
                    .DefaultBufferSize) : SharedConstants.DefaultBufferSize)) != -1) {
                    if (outBuf.Remaining() < read) {
                        // needs to grow
                        int newCapacity = (int)Math.Max(outBuf.Capacity() * 1.5, outBuf.Capacity() + read);
                        JavaByteBuffer newBuffer = JavaByteBuffer.Allocate(newCapacity);
                        outBuf.Flip();
                        newBuffer.Put(outBuf);
                        outBuf = newBuffer;
                    }
                    outBuf.Put(readBuf, 0, read);
                    if (capped) {
                        remaining -= read;
                        if (remaining <= 0) {
                            break;
                        }
                    }
                }
                outBuf.Flip();
                // Prepare the buffer for reading
                return outBuf;
            }
            finally {
                SimpleBufferedInput.BufferPool.Release(readBuf);
            }
        }

        public override void Reset() {
            // not synchronized in later JDKs
            if (markPos < 0) {
                throw new IOException("Resetting to invalid mark");
            }
            buff.RewindToMark();
            buff.ClearMark();
            if (maxSize != 0) {
                remaining = maxSize - markPos;
                buff.CapRemaining(remaining);
            }
            else {
                remaining = 0;
                buff.CapRemaining(int.MaxValue);
            }
            readPos = markPos;
            // readPos is used for progress emits
            markPos = -1;
        }

        public override void Mark(int readlimit) {
            // not synchronized in later JDKs
            markPos = readPos;
            buff.SetMark();
        }

        /// <summary>Check if the underlying InputStream has been read fully.</summary>
        /// <remarks>
        /// Check if the underlying InputStream has been read fully. There may still content in buffers to be consumed, and
        /// read methods may return -1 if hit the read limit.
        /// </remarks>
        /// <returns>true if the underlying inputstream has been read fully.</returns>
        public virtual bool BaseReadFully() {
            return buff.BaseReadFully();
        }

        public virtual void ResetFullyRead() {
            buff.ResetFullyRead();
        }

        /// <summary>Get the max size of this stream (how far at most will be read from the underlying stream)</summary>
        /// <returns>the max size</returns>
        public virtual int Max() {
            return maxSize;
        }

        public virtual void Max(int newMax) {
            remaining += newMax - maxSize;
            // update remaining to reflect the difference in the new maxsize
            if (remaining < 0) {
                remaining = 0;
            }
            maxSize = newMax;
            buff.CapRemaining(newMax == 0 ? int.MaxValue : remaining);
        }

        public virtual void AllowClose(bool allowClose) {
            this.allowClose = allowClose;
        }

        public override void Close() {
            if (allowClose) {
                base.Close();
            }
        }

        public virtual Org.Jsoup.Internal.ControllableInputStream Timeout(long startTimeNanos, long timeoutMillis) {
            this.startTime = startTimeNanos;
            this.timeout = timeoutMillis * 1000000;
            return this;
        }

        private bool Expired() {
            if (timeout == 0) {
                return false;
            }
            long now = System.DateTime.Now.Ticks;
            long dur = now - startTime;
            return (dur > timeout);
        }

        private class ProgressState<ProgressContext> {
            private readonly Progress<ProgressContext> callback;

            private readonly ProgressContext context;

//\cond DO_NOT_DOCUMENT
            internal ProgressState(Progress<ProgressContext> callback, ProgressContext context) {
                this.callback = callback;
                this.context = context;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal virtual void Emit(int processed, int total, float percent) {
                callback.OnProgress(processed, total, percent, context);
            }
//\endcond
        }
    }
}
