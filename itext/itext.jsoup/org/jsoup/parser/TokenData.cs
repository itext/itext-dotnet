/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Text;
using Org.Jsoup.Internal;

namespace Org.Jsoup.Parser {
    /// <summary>A value holder for Tokens, as the stream is Tokenized.</summary>
    /// <remarks>
    /// A value holder for Tokens, as the stream is Tokenized. Can hold a String or a StringBuilder.
    /// <para />The goal is to minimize String copies -- the tokenizer tries to read the entirety of the token's data in one it, and
    /// set that as the simple String value. But if it turns out we need to append, fall back to a StringBuilder, which we get
    /// out of the pool (to reduce the GC load).
    /// </remarks>
    public class TokenData {
        private String value;

        private StringBuilder builder;

//\cond DO_NOT_DOCUMENT
        internal TokenData() {
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void Set(String str) {
            Reset();
            value = (String)str;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void Append(String str) {
            if (builder != null) {
                builder.Append(str);
            }
            else {
                if (value != null) {
                    FlipToBuilder();
                    builder.Append(str);
                }
                else {
                    value = (String)str;
                }
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void Append(char c) {
            if (builder != null) {
                builder.Append(c);
            }
            else {
                if (value != null) {
                    FlipToBuilder();
                    builder.Append(c);
                }
                else {
                    value = (String)c.ToString();
                }
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void AppendCodePoint(int codepoint) {
            if (builder != null) {
                iText.Sharpen.Runtime.JavaStringBuilder.AppendCodePoint(builder, codepoint);
            }
            else {
                if (value != null) {
                    FlipToBuilder();
                    iText.Sharpen.Runtime.JavaStringBuilder.AppendCodePoint(builder, codepoint);
                }
                else {
                    value = (String)iText.Sharpen.Runtime.JavaString.ValueOf(iText.Sharpen.Runtime.JavaCharacter.ToChars(codepoint
                        ));
                }
            }
        }
//\endcond

        private void FlipToBuilder() {
            builder = (StringBuilder)StringUtil.BorrowBuilder();
            builder.Append(value);
            value = null;
        }

//\cond DO_NOT_DOCUMENT
        internal virtual bool HasData() {
            return builder != null || value != null;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void Reset() {
            if (builder != null) {
                StringUtil.ReleaseBuilderVoid((StringBuilder)builder);
                builder = null;
            }
            value = null;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual String Value() {
            if (builder != null) {
                // in rare case we get hit twice, don't toString the builder twice
                value = (String)StringUtil.ReleaseBuilder((StringBuilder)builder);
                builder = null;
                return value;
            }
            return value != null ? value : "";
        }
//\endcond

        public override String ToString() {
            // for debug views; no side effects
            if (builder != null) {
                return builder.ToString();
            }
            return value != null ? value : "";
        }
    }
}
