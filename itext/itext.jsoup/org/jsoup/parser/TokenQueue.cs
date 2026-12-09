/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Text;
using Org.Jsoup.Helper;
using Org.Jsoup.Internal;

namespace Org.Jsoup.Parser {
    /// <summary>A character reader with helpers focusing on parsing CSS selectors.</summary>
    /// <remarks>A character reader with helpers focusing on parsing CSS selectors. Used internally by jsoup. API subject to changes.
    ///     </remarks>
    public class TokenQueue : IDisposable {
        private const char Esc = '\\';

        // escape char for chomp balanced.
        private const char Hyphen_Minus = '-';

        private const char Unicode_Null = '\u0000';

        private const char Replacement = '\uFFFD';

        private readonly CharacterReader reader;

        /// <summary>Create a new TokenQueue.</summary>
        /// <param name="data">string of data to back queue.</param>
        public TokenQueue(String data) {
            reader = new CharacterReader(data);
        }

        /// <summary>Is the queue empty?</summary>
        /// <returns>true if no data left in queue.</returns>
        public virtual bool IsEmpty() {
            return reader.IsEmpty();
        }

        /// <summary>Consume one character off queue.</summary>
        /// <returns>first character on queue.</returns>
        public virtual char Consume() {
            return reader.Consume();
        }

        /// <summary>Drops the next character off the queue.</summary>
        public virtual void Advance() {
            if (!IsEmpty()) {
                reader.Advance();
            }
        }

//\cond DO_NOT_DOCUMENT
        internal virtual char Current() {
            return reader.Current();
        }
//\endcond

        /// <summary>Tests if the next characters on the queue match the sequence, case-insensitively.</summary>
        /// <param name="seq">String to check queue for.</param>
        /// <returns>true if the next characters match.</returns>
        public virtual bool Matches(String seq) {
            return reader.MatchesIgnoreCase(seq);
        }

        /// <summary>Tests if the next character on the queue matches the character, case-sensitively.</summary>
        public virtual bool Matches(char c) {
            return reader.Matches(c);
        }

        /// <summary>Tests if the next characters match any of the sequences, case-<b>sensitively</b>.</summary>
        /// <param name="seq">list of chars to case-sensitively check for</param>
        /// <returns>true of any matched, false if none did</returns>
        public virtual bool MatchesAny(params char[] seq) {
            return reader.MatchesAny(seq);
        }

        /// <summary>If the queue case-insensitively matches the supplied string, consume it off the queue.</summary>
        /// <param name="seq">String to search for, and if found, remove from queue.</param>
        /// <returns>true if found and removed, false if not found.</returns>
        public virtual bool MatchChomp(String seq) {
            return reader.MatchConsumeIgnoreCase(seq);
        }

        /// <summary>If the queue matches the supplied (case-sensitive) character, consume it off the queue.</summary>
        public virtual bool MatchChomp(char c) {
            if (reader.Matches(c)) {
                Consume();
                return true;
            }
            return false;
        }

        /// <summary>Tests if queue starts with a whitespace character.</summary>
        /// <returns>if starts with whitespace</returns>
        public virtual bool MatchesWhitespace() {
            return StringUtil.IsWhitespace(reader.Current());
        }

        /// <summary>Test if the queue matches a tag word character (letter or digit).</summary>
        /// <returns>if matches a word character</returns>
        public virtual bool MatchesWord() {
            return char.IsLetterOrDigit(reader.Current());
        }

        /// <summary>Consumes the supplied sequence of the queue, case-insensitively.</summary>
        /// <remarks>
        /// Consumes the supplied sequence of the queue, case-insensitively. If the queue does not start with the supplied
        /// sequence, will throw an illegal state exception -- but you should be running match() against that condition.
        /// </remarks>
        /// <param name="seq">sequence to remove from head of queue.</param>
        public virtual void Consume(String seq) {
            bool found = reader.MatchConsumeIgnoreCase(seq);
            if (!found) {
                throw new InvalidOperationException("Queue did not match expected sequence");
            }
        }

        /// <summary>Pulls a string off the queue, up to but exclusive of the match sequence, or to the queue running out.
        ///     </summary>
        /// <param name="seq">String to end on (and not include in return, but leave on queue). <b>Case-sensitive.</b>
        ///     </param>
        /// <returns>The matched data consumed from queue.</returns>
        public virtual String ConsumeTo(String seq) {
            return reader.ConsumeTo(seq);
        }

        /// <summary>Consumes to the first sequence provided, or to the end of the queue.</summary>
        /// <remarks>Consumes to the first sequence provided, or to the end of the queue. Leaves the terminator on the queue.
        ///     </remarks>
        /// <param name="seq">any number of terminators to consume to. <b>Case-insensitive.</b></param>
        /// <returns>consumed string</returns>
        public virtual String ConsumeToAny(params String[] seq) {
            StringBuilder sb = StringUtil.BorrowBuilder();
            while (!IsEmpty()) {
                foreach (String s in seq) {
                    if (reader.MatchesIgnoreCase(s)) {
                        goto OUT_break;
                    }
                }
                sb.Append(Consume());
OUT_continue: ;
            }
OUT_break: ;
            return StringUtil.ReleaseBuilder(sb);
        }

        /// <summary>Pulls a balanced string off the queue.</summary>
        /// <remarks>
        /// Pulls a balanced string off the queue. E.g. if queue is "(one (two) three) four", (,) will return "one (two) three",
        /// and leave " four" on the queue. Unbalanced openers and closers can be quoted (with ' or ") or escaped (with \).
        /// Those escapes will be left in the returned string, which is suitable for regexes (where we need to preserve the
        /// escape), but unsuitable for contains text strings; use unescape for that.
        /// </remarks>
        /// <param name="open">opener</param>
        /// <param name="close">closer</param>
        /// <returns>data matched from the queue</returns>
        public virtual String ChompBalanced(char open, char close) {
            StringBuilder accum = StringUtil.BorrowBuilder();
            int depth = 0;
            char prev = (char)0;
            bool inSingle = false;
            bool inDouble = false;
            bool inRegexQE = false;
            // regex \Q .. \E escapes from Pattern.quote()
            reader.Mark();
            // mark the initial position to restore if needed
            do {
                if (IsEmpty()) {
                    break;
                }
                char c = Consume();
                if (prev == Esc) {
                    if (c == 'Q') {
                        inRegexQE = true;
                    }
                    else {
                        if (c == 'E') {
                            inRegexQE = false;
                        }
                    }
                    accum.Append(c);
                }
                else {
                    if (c == '\'' && c != open && !inDouble) {
                        inSingle = !inSingle;
                    }
                    else {
                        if (c == '"' && c != open && !inSingle) {
                            inDouble = !inDouble;
                        }
                    }
                    if (inSingle || inDouble || inRegexQE) {
                        accum.Append(c);
                    }
                    else {
                        if (c == open) {
                            depth++;
                            if (depth > 1) {
                                accum.Append(c);
                            }
                        }
                        else {
                            // don't include the outer match pair in the return
                            if (c == close) {
                                depth--;
                                if (depth > 0) {
                                    accum.Append(c);
                                }
                            }
                            else {
                                accum.Append(c);
                            }
                        }
                    }
                }
                prev = c;
            }
            while (depth > 0);
            String @out = StringUtil.ReleaseBuilder(accum);
            if (depth > 0) {
                // ran out of queue before seeing enough )
                reader.RewindToMark();
                // restore position if we don't have a balanced string
                Validate.Fail("Did not find balanced marker at '" + @out + "'");
            }
            return @out;
        }

        /// <summary>Unescape a \ escaped string.</summary>
        /// <param name="in">backslash escaped string</param>
        /// <returns>unescaped string</returns>
        public static String Unescape(String @in) {
            if (@in.IndexOf(Esc) == -1) {
                return @in;
            }
            StringBuilder @out = StringUtil.BorrowBuilder();
            char last = (char)0;
            foreach (char cItem in @in.ToCharArray()) {
                char c = cItem;
                if (c == Esc) {
                    if (last == Esc) {
                        @out.Append(c);
                        c = (char)0;
                    }
                }
                else {
                    @out.Append(c);
                }
                last = c;
            }
            return StringUtil.ReleaseBuilder(@out);
        }

        /// <summary>
        /// Given a CSS identifier (such as a tag, ID, or class), escape any CSS special characters that would otherwise not be
        /// valid in a selector.
        /// </summary>
        /// <seealso><a href="https://www.w3.org/tr/cssom-1/#serialize-an-identifier">CSS Object Model, serialize an identifier</a>
        ///     </seealso>
        public static String EscapeCssIdentifier(String @in) {
            if (String.IsNullOrEmpty(@in)) {
                return @in;
            }
            StringBuilder @out = StringUtil.BorrowBuilder();
            Org.Jsoup.Parser.TokenQueue q = new Org.Jsoup.Parser.TokenQueue(@in);
            char firstChar = q.Current();
            if (firstChar == Hyphen_Minus) {
                q.Advance();
                if (q.IsEmpty()) {
                    // If the character is the first character and is a "-" (U+002D), and there is no second character, then
                    // the escaped character.
                    AppendEscaped(@out, Hyphen_Minus);
                }
                else {
                    @out.Append(Hyphen_Minus);
                    char secondChar = q.Current();
                    if (StringUtil.IsDigit(secondChar)) {
                        // If the character is the second character and is in the range [0-9] (U+0030 to U+0039) and the
                        // first character is a "-" (U+002D), then the character escaped as code point.
                        AppendEscapedCodepoint(@out, q.Consume());
                    }
                }
            }
            else {
                if (StringUtil.IsDigit(firstChar)) {
                    // If the character is the first character and is in the range [0-9] (U+0030 to U+0039), then the character
                    // escaped as code point.
                    AppendEscapedCodepoint(@out, q.Consume());
                }
            }
            while (!q.IsEmpty()) {
                // Note: It's fine to iterate on chars because non-ASCII characters are never escaped. So surrogate pairs
                // are kept intact.
                char c = q.Consume();
                if (c == Unicode_Null) {
                    // If the character is NULL (U+0000), then the REPLACEMENT CHARACTER (U+FFFD).
                    @out.Append(Replacement);
                }
                else {
                    if (c <= '\u001F' || c == '\u007F') {
                        // If the character is in the range [\1-\1f] (U+0001 to U+001F) or is U+007F, then the character
                        // escaped as code point.
                        AppendEscapedCodepoint(@out, c);
                    }
                    else {
                        if (IsIdent(c)) {
                            // If the character is not handled by one of the above rules and is greater than or equal to U+0080,
                            // is "-" (U+002D) or "_" (U+005F), or is in one of the ranges [0-9] (U+0030 to U+0039),
                            // [A-Z] (U+0041 to U+005A), or [a-z] (U+0061 to U+007A), then the character itself.
                            @out.Append(c);
                        }
                        else {
                            // Otherwise, the escaped character.
                            AppendEscaped(@out, c);
                        }
                    }
                }
            }
            q.Close();
            return StringUtil.ReleaseBuilder(@out);
        }

        private static void AppendEscaped(StringBuilder @out, char c) {
            @out.Append(Esc).Append(c);
        }

        private static void AppendEscapedCodepoint(StringBuilder @out, char c) {
            @out.Append(Esc).Append(iText.Sharpen.Runtime.JavaInteger.ToHexString(c)).Append(' ');
        }

        /// <summary>Pulls the next run of whitespace characters of the queue.</summary>
        /// <returns>Whether consuming whitespace or not</returns>
        public virtual bool ConsumeWhitespace() {
            bool seen = false;
            while (MatchesWhitespace()) {
                Advance();
                seen = true;
            }
            return seen;
        }

        /// <summary>Consume a CSS element selector (tag name, but | instead of : for namespaces (or *| for wildcard namespace), to not conflict with :pseudo selects).
        ///     </summary>
        /// <returns>tag name</returns>
        public virtual String ConsumeElementSelector() {
            return ConsumeEscapedCssIdentifier(ElementSelectorChars);
        }

        private static readonly char[] ElementSelectorChars = new char[] { '*', '|', '_', '-' };

        /// <summary>Consume a CSS identifier (ID or class) off the queue.</summary>
        /// <remarks>
        /// Consume a CSS identifier (ID or class) off the queue.
        /// <para />Note: For backwards compatibility this method supports improperly formatted CSS identifiers, e.g.
        /// <c>1</c>
        /// instead
        /// of
        /// <c>\31</c>.
        /// </remarks>
        /// <returns>The unescaped identifier.</returns>
        /// <seealso><a href="https://www.w3.org/tr/css-syntax-3/#consume-name">CSS Syntax Module Level 3, Consume an ident sequence</a>
        ///     </seealso>
        /// <seealso><a href="https://www.w3.org/tr/css-syntax-3/#typedef-ident-token">CSS Syntax Module Level 3, ident-token</a>
        ///     </seealso>
        public virtual String ConsumeCssIdentifier() {
            if (IsEmpty()) {
                throw new ArgumentException("CSS identifier expected, but end of input found");
            }
            // Fast path for CSS identifiers that don't contain escape sequences.
            String identifier = reader.ConsumeMatching(new _LambdaAdapter12256((arg0) => Org.Jsoup.Parser.TokenQueue.IsIdent
                (arg0)));
            char c = Current();
            if (c != Esc && c != Unicode_Null) {
                // If we didn't end on an Esc or a Null, we consumed the whole identifier
                return identifier;
            }
            // An escape sequence was found. Use a StringBuilder to store the decoded CSS identifier.
            StringBuilder @out = StringUtil.BorrowBuilder();
            if (!String.IsNullOrEmpty(identifier)) {
                // Copy the CSS identifier up to the first escape sequence.
                @out.Append(identifier);
            }
            while (!IsEmpty()) {
                c = Current();
                if (IsIdent(c)) {
                    @out.Append(Consume());
                }
                else {
                    if (c == Unicode_Null) {
                        // https://www.w3.org/TR/css-syntax-3/#input-preprocessing
                        Advance();
                        @out.Append(Replacement);
                    }
                    else {
                        if (c == Esc) {
                            Advance();
                            if (!IsEmpty() && IsNewline(Current())) {
                                // Not a valid escape sequence. This is treated as the end of the CSS identifier.
                                reader.Unconsume();
                                break;
                            }
                            else {
                                ConsumeCssEscapeSequenceInto(@out);
                            }
                        }
                        else {
                            break;
                        }
                    }
                }
            }
            return StringUtil.ReleaseBuilder(@out);
        }

        private sealed class _LambdaAdapter12256 : CharacterReader.CharPredicate {
            private System.Func<char, bool> callback;

            public _LambdaAdapter12256(System.Func<char, bool> callback) {
                this.callback = callback;
            }

            public bool Test(char arg0) {
                return callback(arg0);
            }
        }

        private void ConsumeCssEscapeSequenceInto(StringBuilder @out) {
            if (IsEmpty()) {
                @out.Append(Replacement);
                return;
            }
            char firstEscaped = Consume();
            if (!StringUtil.IsHexDigit(firstEscaped)) {
                @out.Append(firstEscaped);
            }
            else {
                reader.Unconsume();
                // put back the first hex digit
                String hexString = reader.ConsumeMatching(new _LambdaAdapter14034((arg0) => StringUtil.IsHexDigit(arg0)), 
                    6);
                // consume up to 6 hex digits
                int codePoint;
                try {
                    codePoint = iText.Sharpen.Runtime.JavaInteger.ParseInt(hexString, 16);
                }
                catch (FormatException e) {
                    throw new ArgumentException("Invalid escape sequence: " + hexString, e);
                }
                if (IsValidCodePoint(codePoint)) {
                    iText.Sharpen.Runtime.JavaStringBuilder.AppendCodePoint(@out, codePoint);
                }
                else {
                    @out.Append(Replacement);
                }
                if (!IsEmpty()) {
                    char c = Current();
                    if (c == '\r') {
                        // Since there's currently no input preprocessing, check for CRLF here.
                        // https://www.w3.org/TR/css-syntax-3/#input-preprocessing
                        Advance();
                        if (!IsEmpty() && Current() == '\n') {
                            Advance();
                        }
                    }
                    else {
                        if (c == ' ' || c == '\t' || IsNewline(c)) {
                            Advance();
                        }
                    }
                }
            }
        }

        private sealed class _LambdaAdapter14034 : CharacterReader.CharPredicate {
            private System.Func<char, bool> callback;

            public _LambdaAdapter14034(System.Func<char, bool> callback) {
                this.callback = callback;
            }

            public bool Test(char arg0) {
                return callback(arg0);
            }
        }

        // statics below specifically for CSS identifiers:
        // https://www.w3.org/TR/css-syntax-3/#non-ascii-code-point
        private static bool IsNonAscii(char c) {
            return c >= '\u0080';
        }

        // https://www.w3.org/TR/css-syntax-3/#ident-start-code-point
        private static bool IsIdentStart(char c) {
            return c == '_' || StringUtil.IsAsciiLetter(c) || IsNonAscii(c);
        }

        // https://www.w3.org/TR/css-syntax-3/#ident-code-point
        private static bool IsIdent(char c) {
            return c == Hyphen_Minus || StringUtil.IsDigit(c) || IsIdentStart(c);
        }

        // https://www.w3.org/TR/css-syntax-3/#newline
        // Note: currently there's no preprocessing happening.
        private static bool IsNewline(char c) {
            return c == '\n' || c == '\r' || c == '\f';
        }

        // https://www.w3.org/TR/css-syntax-3/#consume-an-escaped-code-point
        private static bool IsValidCodePoint(int codePoint) {
            return codePoint != 0 && iText.Sharpen.Runtime.JavaCharacter.IsValidCodePoint(codePoint) && !Char.IsSurrogate
                ((char)codePoint);
        }

        private static readonly char[] CssIdentifierChars = new char[] { '-', '_' };

        private String ConsumeEscapedCssIdentifier(params char[] matches) {
            StringBuilder sb = StringUtil.BorrowBuilder();
            while (!IsEmpty()) {
                char c = Current();
                if (c == Esc) {
                    Advance();
                    if (!IsEmpty()) {
                        sb.Append(Consume());
                    }
                    else {
                        break;
                    }
                }
                else {
                    if (MatchesCssIdentifier(matches)) {
                        sb.Append(c);
                        Advance();
                    }
                    else {
                        break;
                    }
                }
            }
            return StringUtil.ReleaseBuilder(sb);
        }

        private bool MatchesCssIdentifier(params char[] matches) {
            return MatchesWord() || reader.MatchesAny(matches);
        }

        /// <summary>Consume and return whatever is left on the queue.</summary>
        /// <returns>remainder of queue.</returns>
        public virtual String Remainder() {
            return reader.ConsumeToEnd();
        }

        public override String ToString() {
            return reader.ToString();
        }

        public virtual void Close() {
            reader.Close();
        }

        void System.IDisposable.Dispose() {
            Close();
        }
        // releases buffer back to pool
    }
}
