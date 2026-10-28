/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.IO;
using System.Text;
using Org.Jsoup;

namespace Org.Jsoup.Internal {
    /// <summary>A jsoup internal class to wrap an Appendable and throw IOExceptions as SerializationExceptions.</summary>
    /// <remarks>
    /// A jsoup internal class to wrap an Appendable and throw IOExceptions as SerializationExceptions.
    /// <para />Only implements the appendable methods we actually use.
    /// </remarks>
    public abstract class QuietAppendable {
        public abstract QuietAppendable Append(String csq);

        public abstract QuietAppendable Append(char c);

        public abstract QuietAppendable Append(char[] chars, int offset, int len);

//\cond DO_NOT_DOCUMENT
        // via StringBuilder, not Appendable
        internal sealed class BaseAppendable : QuietAppendable {
            private readonly StringBuilder a;

            private interface Action {
                void Append();
            }

//\cond DO_NOT_DOCUMENT
            internal BaseAppendable(StringBuilder appendable) {
                this.a = appendable;
            }
//\endcond

            private QuietAppendable.BaseAppendable Quiet(QuietAppendable.BaseAppendable.Action action) {
                try {
                    action.Append();
                }
                catch (IOException e) {
                    throw new SerializationException(e);
                }
                return this;
            }

            public override QuietAppendable Append(String csq) {
                return Quiet(new _LambdaAdapter1211(() => a.Append(csq)));
            }

            private sealed class _LambdaAdapter1211 : QuietAppendable.BaseAppendable.Action {
                private System.Action callback;

                public _LambdaAdapter1211(System.Action callback) {
                    this.callback = callback;
                }

                public void Append() {
                    callback();
                }
            }

            public override QuietAppendable Append(char c) {
                return Quiet(new _LambdaAdapter1334(() => a.Append(c)));
            }

            private sealed class _LambdaAdapter1334 : QuietAppendable.BaseAppendable.Action {
                private System.Action callback;

                public _LambdaAdapter1334(System.Action callback) {
                    this.callback = callback;
                }

                public void Append() {
                    callback();
                }
            }

            public override QuietAppendable Append(char[] chars, int offset, int len) {
                return Quiet(new _LambdaAdapter1483(() => a.Append(new String(chars, offset, len))));
            }

            private sealed class _LambdaAdapter1483 : QuietAppendable.BaseAppendable.Action {
                private System.Action callback;

                public _LambdaAdapter1483(System.Action callback) {
                    this.callback = callback;
                }

                public void Append() {
                    callback();
                }
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>A version that wraps a StringBuilder, and so doesn't need the exception wrap.</summary>
        internal sealed class StringBuilderAppendable : QuietAppendable {
            private readonly StringBuilder sb;

//\cond DO_NOT_DOCUMENT
            internal StringBuilderAppendable(StringBuilder sb) {
                this.sb = sb;
            }
//\endcond

            public override QuietAppendable Append(String csq) {
                sb.Append(csq);
                return this;
            }

            public override QuietAppendable Append(char c) {
                sb.Append(c);
                return this;
            }

            public override QuietAppendable Append(char[] chars, int offset, int len) {
                sb.Append(chars, offset, len);
                return this;
            }

            public override String ToString() {
                return sb.ToString();
            }
        }
//\endcond

        public static QuietAppendable Wrap(StringBuilder a) {
            if (a is StringBuilder) {
                return new QuietAppendable.StringBuilderAppendable((StringBuilder)a);
            }
            else {
                return new QuietAppendable.BaseAppendable(a);
            }
        }
    }
}
