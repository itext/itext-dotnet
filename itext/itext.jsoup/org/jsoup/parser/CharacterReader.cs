/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.IO;
using Org.Jsoup.Helper;
using Org.Jsoup.Internal;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Parser {
    /// <summary>CharacterReader consumes tokens off a string.</summary>
    /// <remarks>
    /// CharacterReader consumes tokens off a string. Used internally by jsoup. API subject to changes.
    /// <para />If the underlying reader throws an IOException during any operation, the CharacterReader will throw an
    /// <see cref="iText.Sharpen.Runtime.JavaUncheckedIOException"/>
    /// . That won't happen with String / StringReader inputs.
    /// </remarks>
    public sealed class CharacterReader : IDisposable {
        internal const char EOF = '\uffff';


        private const int MaxStringCacheLen = 12;

        private const int StringCacheSize = 512;

        private String[] stringCache;

        // holds reused strings in this doc, to lessen garbage
        private static readonly SoftPool<String[]> StringPool = new SoftPool<String[]>(() => new String[StringCacheSize
            ]);

//\cond DO_NOT_DOCUMENT
        // reuse cache between iterations
        internal const int BufferSize = 1024 * 2;
//\endcond

//\cond DO_NOT_DOCUMENT
        // visible for testing
        internal const int RefillPoint = BufferSize / 2;
//\endcond

        // when bufPos characters read, refill; visible for testing
        private const int RewindLimit = 1024;

        // the maximum we can rewind. No HTML entities can be larger than this.
        private TextReader reader;

        // underlying Reader, will be backed by a buffered+controlled input stream, or StringReader
        private char[] charBuf;

        // character buffer we consume from; filled from Reader
        private int bufPos;

        // position in charBuf that's been consumed to
        private int bufLength;

        // the num of characters actually buffered in charBuf, <= charBuf.length
        private int fillPoint = 0;

        // how far into the charBuf we read before re-filling. 0.5 of charBuf.length after bufferUp
        private int consumed;

        // how many characters total have been consumed from this CharacterReader (less the current bufPos)
        private int bufMark = -1;

        // if not -1, the marked rewind position
        private bool readFully;

        // if the underlying stream has been completely read, no value in further buffering
        private static readonly SoftPool<char[]> BufferPool = new SoftPool<char[]>(() => new char[BufferSize]);

        // recycled char buffer
        private Org.Jsoup.Internal.LineMap lineMap = null;

        // optionally maps source offsets to line and column positions
        public CharacterReader(TextReader input, int sz)
            : this(input) {
        }

        // sz is no longer used
        public CharacterReader(TextReader input) {
            Validate.NotNull(input);
            reader = input;
            charBuf = BufferPool.Borrow();
            stringCache = StringPool.Borrow();
            BufferUp();
        }

        public CharacterReader(String input)
            : this(new StringReader(input)) {
        }

        public void Close() {
            if (reader == null) {
                return;
            }
            try {
                reader.Close();
            }
            catch (IOException) {
            }
            finally {
                reader = null;
                JavaArrays.Fill(charBuf, (char)0);
                // before release, clear the buffer. Not required, but acts as a safety net, and makes debug view clearer
                BufferPool.Release(charBuf);
                charBuf = null;
                StringPool.Release(stringCache);
                // conversely, we don't clear the string cache, so we can reuse the contents
                stringCache = null;
                lineMap = null;
            }
        }

        private void BufferUp() {
            if (readFully || bufPos < fillPoint || bufMark != -1) {
                return;
            }
            DoBufferUp();
        }

        // structured so bufferUp may become an intrinsic candidate
        /// <summary>Reads into the buffer.</summary>
        /// <remarks>Reads into the buffer. Will throw an UncheckedIOException if the underling reader throws an IOException.
        ///     </remarks>
        private void DoBufferUp() {
            /*
            The flow:
            - if read fully, or if bufPos < fillPoint, or if marked - do not fill.
            - update readerPos (total amount consumed from this CharacterReader) += bufPos
            - shift charBuf contents such that bufPos = 0; set next read offset (bufLength) -= shift amount
            - loop read the Reader until we fill charBuf. bufLength += read.
            - readFully = true when read = -1
            */
            consumed += bufPos;
            bufLength -= bufPos;
            if (bufLength > 0) {
                Array.Copy(charBuf, bufPos, charBuf, 0, bufLength);
            }
            bufPos = 0;
            while (bufLength < BufferSize) {
                try {
                    int read = iText.Sharpen.Runtime.JavaIO.Read(reader, charBuf, bufLength, charBuf.Length - bufLength);
                    if (read == -1) {
                        readFully = true;
                        break;
                    }
                    if (read == 0) {
                        break;
                    }
                    // if we have a surrogate on the buffer boundary and trying to read 1; will have enough in our buffer to proceed
                    bufLength += read;
                }
                catch (IOException e) {
                    throw new iText.Sharpen.Runtime.JavaUncheckedIOException(e);
                }
            }
            fillPoint = Math.Min(bufLength, RefillPoint);
            ScanBufferForNewlines();
        }

//\cond DO_NOT_DOCUMENT
        // if enabled, we index newline positions for line number tracking
        internal void Mark() {
            // make sure there is enough look ahead capacity
            if (bufLength - bufPos < RewindLimit) {
                fillPoint = 0;
            }
            BufferUp();
            bufMark = bufPos;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal void Unmark() {
            bufMark = -1;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal void RewindToMark() {
            if (bufMark == -1) {
                throw new iText.Sharpen.Runtime.JavaUncheckedIOException(new IOException("Mark invalid"));
            }
            bufPos = bufMark;
            Unmark();
        }
//\endcond

        /// <summary>Gets the position currently read to in the content.</summary>
        /// <remarks>Gets the position currently read to in the content. Starts at 0.</remarks>
        /// <returns>current position</returns>
        public int Pos() {
            // consuming EOF advances to a virtual position so it can be unconsumed; don't expose that beyond the input
            return consumed + Math.Min(bufPos, bufLength);
        }

        /// <summary>Enables or disables line number tracking.</summary>
        /// <remarks>
        /// Enables or disables line number tracking. By default, will be <b>off</b>.Tracking line numbers improves the
        /// legibility of parser error messages, for example. Tracking should be enabled before any content is read to be of
        /// use.
        /// </remarks>
        /// <param name="track">set tracking on|off</param>
        /// <since>1.14.3</since>
        public void TrackNewlines(bool track) {
            if (track && lineMap == null) {
                lineMap = (Org.Jsoup.Internal.LineMap)new Org.Jsoup.Internal.LineMap();
                ScanBufferForNewlines();
            }
            else {
                // first pass when enabled; subsequently called during bufferUp
                if (!track) {
                    lineMap = null;
                }
            }
        }

        /// <summary>Check if the tracking of newlines is enabled.</summary>
        /// <returns>the current newline tracking state</returns>
        /// <since>1.14.3</since>
        public bool IsTrackNewlines() {
            return lineMap != null;
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>
        /// Get the line map enabled by
        /// <see cref="TrackNewlines(bool)"/>.
        /// </summary>
        internal Org.Jsoup.Internal.LineMap LineMap() {
            System.Diagnostics.Debug.Assert(lineMap != null);
            return lineMap;
        }
//\endcond

        /// <summary>Get the current line number (that the reader has consumed to).</summary>
        /// <remarks>Get the current line number (that the reader has consumed to). Starts at line #1.</remarks>
        /// <returns>the current line number, or 1 if line tracking is not enabled.</returns>
        /// <since>1.14.3</since>
        /// <seealso cref="TrackNewlines(bool)"/>
        public int LineNumber() {
            return LineNumber(Pos());
        }

//\cond DO_NOT_DOCUMENT
        internal int LineNumber(int pos) {
            if (!IsTrackNewlines()) {
                return 1;
            }
            return LineMap().LineNumber(pos);
        }
//\endcond

        /// <summary>Get the current column number (that the reader has consumed to).</summary>
        /// <remarks>Get the current column number (that the reader has consumed to). Starts at column #1.</remarks>
        /// <returns>the current column number</returns>
        /// <since>1.14.3</since>
        /// <seealso cref="TrackNewlines(bool)"/>
        public int ColumnNumber() {
            return ColumnNumber(Pos());
        }

//\cond DO_NOT_DOCUMENT
        internal int ColumnNumber(int pos) {
            if (!IsTrackNewlines()) {
                return pos + 1;
            }
            return LineMap().ColumnNumber(pos);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Get a formatted string representing the current line and column positions.</summary>
        /// <remarks>
        /// Get a formatted string representing the current line and column positions. E.g. <c>5:10</c> indicating line
        /// number 5 and column number 10.
        /// </remarks>
        /// <returns>line:col position</returns>
        /// <since>1.14.3</since>
        /// <seealso cref="TrackNewlines(bool)"/>
        internal String PosLineCol() {
            return LineNumber() + ":" + ColumnNumber();
        }
//\endcond

        /// <summary>Scans the buffer for newline positions and records line starts.</summary>
        private void ScanBufferForNewlines() {
            if (!IsTrackNewlines()) {
                return;
            }
            for (int i = bufPos; i < bufLength; i++) {
                if (charBuf[i] == '\n') {
                    int lineStart = 1 + consumed + i;
                    LineMap().AddLineStart(lineStart);
                }
            }
        }

        /// <summary>Tests if all the content has been read.</summary>
        /// <returns>true if nothing left to read.</returns>
        public bool IsEmpty() {
            BufferUp();
            return bufPos >= bufLength;
        }

        private bool IsEmptyNoBufferUp() {
            return bufPos >= bufLength;
        }

        /// <summary>Get the char at the current position.</summary>
        /// <returns>char</returns>
        public char Current() {
            BufferUp();
            return IsEmptyNoBufferUp() ? EOF : charBuf[bufPos];
        }

        /// <summary>Consume one character off the queue.</summary>
        /// <returns>first character on queue, or EOF if the queue is empty.</returns>
        public char Consume() {
            BufferUp();
            char val = IsEmptyNoBufferUp() ? EOF : charBuf[bufPos];
            bufPos++;
            return val;
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Unconsume one character (bufPos--).</summary>
        /// <remarks>Unconsume one character (bufPos--). MUST only be called directly after a consume(), and no chance of a bufferUp.
        ///     </remarks>
        internal void Unconsume() {
            if (bufPos < 1) {
                throw new iText.Sharpen.Runtime.JavaUncheckedIOException(new IOException("WTF: No buffer left to unconsume."
                    ));
            }
            // a bug if this fires, need to trace it.
            bufPos--;
        }
//\endcond

        /// <summary>Moves the current position by one.</summary>
        public void Advance() {
            bufPos++;
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Returns the number of characters between the current position and the next instance of the input char
        ///     </summary>
        /// <param name="c">scan target</param>
        /// <returns>offset between current position and next instance of target. -1 if not found.</returns>
        internal int NextIndexOf(char c) {
            // doesn't handle scanning for surrogates
            BufferUp();
            for (int i = bufPos; i < bufLength; i++) {
                if (c == charBuf[i]) {
                    return i - bufPos;
                }
            }
            return -1;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Returns the number of characters between the current position and the next instance of the input sequence
        ///     </summary>
        /// <param name="seq">scan target</param>
        /// <returns>offset between current position and next instance of target. -1 if not found.</returns>
        internal int NextIndexOf(String seq) {
            BufferUp();
            // doesn't handle scanning for surrogates
            char startChar = seq[0];
            for (int offset = bufPos; offset < bufLength; offset++) {
                // scan to first instance of startchar:
                if (startChar != charBuf[offset]) {
                    while (++offset < bufLength && startChar != charBuf[offset]) {
                    }
                }
                /* empty */
                int i = offset + 1;
                int last = i + seq.Length - 1;
                if (offset < bufLength && last <= bufLength) {
                    for (int j = 1; i < last && seq[j] == charBuf[i]; i++, j++) {
                    }
                    /* empty */
                    if (i == last) {
                        // found full sequence
                        return offset - bufPos;
                    }
                }
            }
            return -1;
        }
//\endcond

        /// <summary>Reads characters up to the specific char.</summary>
        /// <param name="c">the delimiter</param>
        /// <returns>the chars read</returns>
        public String ConsumeTo(char c) {
            int offset = NextIndexOf(c);
            if (offset != -1) {
                String consumed = CacheString(charBuf, stringCache, bufPos, offset);
                bufPos += offset;
                return consumed;
            }
            else {
                return ConsumeToEnd();
            }
        }

        /// <summary>Reads the characters up to (but not including) the specified case-sensitive string.</summary>
        /// <remarks>
        /// Reads the characters up to (but not including) the specified case-sensitive string.
        /// <para />If the sequence is not found in the buffer, will return the remainder of the current buffered amount, less the
        /// length of the sequence, such that this call may be repeated.
        /// </remarks>
        /// <param name="seq">the delimiter</param>
        /// <returns>the chars read</returns>
        public String ConsumeTo(String seq) {
            int offset = NextIndexOf(seq);
            if (offset != -1) {
                String consumed = CacheString(charBuf, stringCache, bufPos, offset);
                bufPos += offset;
                return consumed;
            }
            else {
                if (bufLength - bufPos < seq.Length) {
                    // nextIndexOf() did a bufferUp(), so if the buffer is shorter than the search string, we must be at EOF
                    return ConsumeToEnd();
                }
                else {
                    // the string we're looking for may be straddling a buffer boundary, so keep (length - 1) characters
                    // unread in case they contain the beginning of the search string
                    int endPos = bufLength - seq.Length + 1;
                    String consumed = CacheString(charBuf, stringCache, bufPos, endPos - bufPos);
                    bufPos = endPos;
                    return consumed;
                }
            }
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Read characters while the input predicate returns true.</summary>
        /// <returns>characters read</returns>
        internal String ConsumeMatching(CharacterReader.CharPredicate func) {
            return ConsumeMatching(func, -1);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Read characters while the input predicate returns true, up to a maximum length.</summary>
        /// <param name="func">predicate to test</param>
        /// <param name="maxLength">maximum length to read. -1 indicates no maximum</param>
        /// <returns>characters read</returns>
        internal String ConsumeMatching(CharacterReader.CharPredicate func, int maxLength) {
            BufferUp();
            int pos = bufPos;
            int start = pos;
            int remaining = bufLength;
            char[] val = charBuf;
            while (pos < remaining && (maxLength == -1 || pos - start < maxLength) && func.Test(val[pos])) {
                pos++;
            }
            bufPos = pos;
            return pos > start ? CacheString(charBuf, stringCache, start, pos - start) : "";
        }
//\endcond

        /// <summary>Read characters until the first of any delimiters is found.</summary>
        /// <param name="chars">delimiters to scan for</param>
        /// <returns>characters read up to the matched delimiter.</returns>
        public String ConsumeToAny(params char[] chars) {
            BufferUp();
            int pos = bufPos;
            int start = pos;
            int remaining = bufLength;
            char[] val = charBuf;
            while (pos < remaining) {
                char c = val[pos];
                foreach (char seek in chars) {
                    if (c == seek) {
                        goto scan_break;
                    }
                }
                pos++;
scan_continue: ;
            }
scan_break: ;
            return ConsumeRange(start, pos);
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Read characters until either delimiter is found.</summary>
        internal String ConsumeToAny(char c1, char c2) {
            // monomorhpic to allow JIT to avoid virtual dispatch of e.g. consumeMatching(CharPredicate func)
            BufferUp();
            int pos = bufPos;
            int start = pos;
            int remaining = bufLength;
            char[] val = charBuf;
            while (pos < remaining) {
                char c = val[pos];
                if (c == c1 || c == c2) {
                    break;
                }
                pos++;
            }
            return ConsumeRange(start, pos);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Read characters until any delimiter is found.</summary>
        internal String ConsumeToAny(char c1, char c2, char c3) {
            BufferUp();
            int pos = bufPos;
            int start = pos;
            int remaining = bufLength;
            char[] val = charBuf;
            while (pos < remaining) {
                char c = val[pos];
                if (c == c1 || c == c2 || c == c3) {
                    break;
                }
                pos++;
            }
            return ConsumeRange(start, pos);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal String ConsumeToAnySorted(params char[] chars) {
            BufferUp();
            int pos = bufPos;
            int start = pos;
            int remaining = bufLength;
            char[] val = charBuf;
            while (pos < remaining && JavaArrays.BinarySearch(chars, val[pos]) < 0) {
                pos++;
            }
            return ConsumeRange(start, pos);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal String ConsumeData() {
            // consumes until &, <, null
            return ConsumeToAny('&', '<', TokeniserState.nullChar);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal String ConsumeAttributeQuoted(bool single) {
            // null, " or ', &
            char quote = single ? '\'' : '"';
            return ConsumeToAny(TokeniserState.nullChar, '&', quote);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal String ConsumeRawData() {
            // <, null
            return ConsumeToAny('<', TokeniserState.nullChar);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal String ConsumeTagName() {
            // '\t', '\n', '\r', '\f', ' ', '/', '>'
            // NOTE: out of spec; does not stop and append on nullChar but eats
            BufferUp();
            int pos = bufPos;
            int start = pos;
            int remaining = bufLength;
            char[] val = charBuf;
            while (pos < remaining) {
                char c = val[pos];
                switch (c) {
                    case '\t':
                    case '\n':
                    case '\r':
                    case '\f':
                    case ' ':
                    case '/':
                    case '>': {
                        return ConsumeRange(start, pos);
                    }
                }
                pos++;
            }
            return ConsumeRange(start, pos);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal String ConsumeToEnd() {
            BufferUp();
            String data = CacheString(charBuf, stringCache, bufPos, bufLength - bufPos);
            bufPos = bufLength;
            return data;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Consumes ASCII letters used by the HTML tokenizer's name states.</summary>
        internal String ConsumeLetterSequence() {
            return ConsumeMatching(new _LambdaAdapter17688((arg0) => StringUtil.IsAsciiLetter(arg0)));
        }
//\endcond

        private sealed class _LambdaAdapter17688 : CharacterReader.CharPredicate {
            private System.Func<char, bool> callback;

            public _LambdaAdapter17688(System.Func<char, bool> callback) {
                this.callback = callback;
            }

            public bool Test(char arg0) {
                return callback(arg0);
            }
        }

//\cond DO_NOT_DOCUMENT
        internal String ConsumeLetterThenDigitSequence() {
            BufferUp();
            int start = bufPos;
            while (bufPos < bufLength) {
                if (StringUtil.IsAsciiLetter(charBuf[bufPos])) {
                    bufPos++;
                }
                else {
                    break;
                }
            }
            while (!IsEmptyNoBufferUp()) {
                if (StringUtil.IsDigit(charBuf[bufPos])) {
                    bufPos++;
                }
                else {
                    break;
                }
            }
            return CacheString(charBuf, stringCache, start, bufPos - start);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal String ConsumeHexSequence() {
            return ConsumeMatching(new _LambdaAdapter18239((arg0) => StringUtil.IsHexDigit(arg0)));
        }
//\endcond

        private sealed class _LambdaAdapter18239 : CharacterReader.CharPredicate {
            private System.Func<char, bool> callback;

            public _LambdaAdapter18239(System.Func<char, bool> callback) {
                this.callback = callback;
            }

            public bool Test(char arg0) {
                return callback(arg0);
            }
        }

//\cond DO_NOT_DOCUMENT
        internal String ConsumeDigitSequence() {
            return ConsumeMatching(new _LambdaAdapter18338((c) => c >= '0' && c <= '9'));
        }
//\endcond

        private sealed class _LambdaAdapter18338 : CharacterReader.CharPredicate {
            private System.Func<char, bool> callback;

            public _LambdaAdapter18338(System.Func<char, bool> callback) {
                this.callback = callback;
            }

            public bool Test(char arg0) {
                return callback(arg0);
            }
        }

        /// <summary>Complete a scan by moving the reader and returning the matched range.</summary>
        private String ConsumeRange(int start, int pos) {
            bufPos = pos;
            return pos > start ? CacheString(charBuf, stringCache, start, pos - start) : "";
        }

//\cond DO_NOT_DOCUMENT
        internal bool Matches(char c) {
            return !IsEmpty() && charBuf[bufPos] == c;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal bool Matches(String seq) {
            BufferUp();
            int scanLength = seq.Length;
            if (scanLength > bufLength - bufPos) {
                return false;
            }
            for (int offset = 0; offset < scanLength; offset++) {
                if (seq[offset] != charBuf[bufPos + offset]) {
                    return false;
                }
            }
            return true;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Checks if the current buffer position matches the sequence case-insensitively.</summary>
        internal bool MatchesIgnoreCase(String seq) {
            BufferUp();
            int scanLength = seq.Length;
            if (scanLength > bufLength - bufPos) {
                return false;
            }
            return RangeMatchesIgnoreCase(seq, bufPos);
        }
//\endcond

        private bool RangeMatchesIgnoreCase(String seq, int start) {
            for (int offset = 0; offset < seq.Length; offset++) {
                char scan = seq[offset];
                char target = charBuf[start + offset];
                if (scan == target) {
                    continue;
                }
                scan = char.ToUpper(scan);
                target = char.ToUpper(target);
                if (scan != target) {
                    return false;
                }
            }
            return true;
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Tests if the next character in the queue matches any of the characters in the sequence, case sensitively.
        ///     </summary>
        /// <param name="seq">list of characters to check for</param>
        /// <returns>true if any matched, false if none did</returns>
        internal bool MatchesAny(params char[] seq) {
            if (IsEmpty()) {
                return false;
            }
            BufferUp();
            char c = charBuf[bufPos];
            foreach (char seek in seq) {
                if (seek == c) {
                    return true;
                }
            }
            return false;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal bool MatchesAnySorted(char[] seq) {
            BufferUp();
            return !IsEmpty() && JavaArrays.BinarySearch(seq, charBuf[bufPos]) >= 0;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Checks if the current pos matches an ascii alpha (A-Z a-z) per https://infra.spec.whatwg.org/#ascii-alpha
        ///     </summary>
        /// <returns>if it matches or not</returns>
        internal bool MatchesAsciiAlpha() {
            if (IsEmpty()) {
                return false;
            }
            return StringUtil.IsAsciiLetter(charBuf[bufPos]);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal bool MatchesDigit() {
            if (IsEmpty()) {
                return false;
            }
            return StringUtil.IsDigit(charBuf[bufPos]);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal bool MatchConsume(String seq) {
            BufferUp();
            if (Matches(seq)) {
                bufPos += seq.Length;
                return true;
            }
            else {
                return false;
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal bool MatchConsumeIgnoreCase(String seq) {
            if (MatchesIgnoreCase(seq)) {
                bufPos += seq.Length;
                return true;
            }
            else {
                return false;
            }
        }
//\endcond

        public override String ToString() {
            if (bufLength - bufPos < 0) {
                return "";
            }
            return new String(charBuf, bufPos, bufLength - bufPos);
        }

        /// <summary>Caches short strings, as a flyweight pattern, to reduce GC load.</summary>
        /// <remarks>
        /// Caches short strings, as a flyweight pattern, to reduce GC load. Just for this doc, to prevent leaks.
        /// <p />
        /// Simplistic, and on hash collisions just falls back to creating a new string, vs a full HashMap with Entry list.
        /// That saves both having to create objects as hash keys, and running through the entry list, at the expense of
        /// some more duplicates.
        /// </remarks>
        private static String CacheString(char[] charBuf, String[] stringCache, int start, int count) {
            if (count > MaxStringCacheLen) {
                // don't cache strings that are too big
                return new String(charBuf, start, count);
            }
            if (count < 1) {
                return "";
            }
            // calculate hash:
            int hash = 0;
            int end = count + start;
            for (int i = start; i < end; i++) {
                hash = 31 * hash + charBuf[i];
            }
            // get from cache
            int index = hash & StringCacheSize - 1;
            String cached = stringCache[index];
            if (cached != null && RangeEquals(charBuf, start, count, cached)) {
                // positive hit
                return cached;
            }
            else {
                cached = new String(charBuf, start, count);
                stringCache[index] = cached;
            }
            // add or replace, assuming most recently used are most likely to recur next
            return cached;
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Check if the value of the provided range equals the string.</summary>
        internal static bool RangeEquals(char[] charBuf, int start, int count, String cached) {
            if (count == cached.Length) {
                int i = start;
                int j = 0;
                while (count-- != 0) {
                    if (charBuf[i++] != cached[j++]) {
                        return false;
                    }
                }
                return true;
            }
            return false;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        // just used for testing
        internal bool RangeEquals(int start, int count, String cached) {
            return RangeEquals(charBuf, start, count, cached);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal interface CharPredicate {
            bool Test(char c);
        }
//\endcond

        void System.IDisposable.Dispose() {
            Close();
        }
    }
}
