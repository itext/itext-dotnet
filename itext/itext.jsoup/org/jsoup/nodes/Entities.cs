/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using Org.Jsoup.Helper;
using Org.Jsoup.Internal;
using Org.Jsoup.Parser;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Nodes {
    /// <summary>HTML entities, and escape routines.</summary>
    /// <remarks>
    /// HTML entities, and escape routines. Source: <a href="http://www.w3.org/tr/html5/named-character-references.html#named-character-references">W3C
    /// HTML named character references</a>.
    /// </remarks>
    public class Entities {
//\cond DO_NOT_DOCUMENT
        // constants for escape options:
        internal const int ForText = 0x1;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal const int ForAttribute = 0x2;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal const int Normalise = 0x4;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal const int TrimLeading = 0x8;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal const int TrimTrailing = 0x10;
//\endcond

        private const int empty = -1;

        private const String emptyName = "";

//\cond DO_NOT_DOCUMENT
        internal const int codepointRadix = 36;
//\endcond

        private static readonly char[] codeDelims = new char[] { ',', ';' };

        private static readonly JavaDictionary<String, String> multipoints = new JavaDictionary<String, String>();

        // name -> multiple character references
        private const int BaseCount = 106;

        private static readonly List<String> baseSorted = new List<String>(BaseCount);

        // names sorted longest first, for prefix matching
        public sealed class EscapeMode {
            /// <summary>Restricted entities suitable for XHTML output: lt, gt, amp, and quot only.</summary>
            public static readonly Entities.EscapeMode xhtml = new Entities.EscapeMode(EntitiesData.xmlPoints, 4);

            /// <summary>Default HTML output entities.</summary>
            public static readonly Entities.EscapeMode @base = new Entities.EscapeMode(EntitiesData.basePoints, 106);

            /// <summary>Complete HTML entities.</summary>
            public static readonly Entities.EscapeMode extended = new Entities.EscapeMode(EntitiesData.fullPoints, 2125
                );

            static EscapeMode() {
                // sort the base names by length, for prefix matching
                iText.Sharpen.Runtime.JavaCollections.AddAll(baseSorted, Entities.EscapeMode.@base.nameKeys);
                iText.Sharpen.Runtime.JavaCollections.Sort(baseSorted, new _LambdaAdapter2275((a, b) => b.Length - a.Length
                    ));
            }

            private sealed class _LambdaAdapter2275 : IComparer<String> {
                private System.Func<String, String, int> callback;

                public _LambdaAdapter2275(System.Func<String, String, int> callback) {
                    this.callback = callback;
                }

                public int Compare(String arg0, String arg1) {
                    return callback(arg0, arg1);
                }
            }

//\cond DO_NOT_DOCUMENT
            // table of named references to their codepoints. sorted so we can binary search. built by BuildEntities.
            internal String[] nameKeys;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal int[] codeVals;
//\endcond

//\cond DO_NOT_DOCUMENT
            // limitation is the few references with multiple characters; those go into multipoints.
            // table of codepoints to named entities.
            internal int[] codeKeys;
//\endcond

//\cond DO_NOT_DOCUMENT
            // we don't support multicodepoints to single named value currently
            internal String[] nameVals;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal EscapeMode(String file, int size) {
                Load(this, file, size);
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal int CodepointForName(String name) {
                int index = JavaArrays.BinarySearch(nameKeys, name);
                return index >= 0 ? codeVals[index] : empty;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal String NameForCodepoint(int codepoint) {
                int index = JavaArrays.BinarySearch(codeKeys, codepoint);
                if (index >= 0) {
                    // the results are ordered so lower case versions of same codepoint come after uppercase, and we prefer to emit lower
                    // (and binary search for same item with multi results is undefined
                    return (index < nameVals.Length - 1 && codeKeys[index + 1] == codepoint) ? nameVals[index + 1] : nameVals[
                        index];
                }
                return emptyName;
            }
//\endcond
        }

        private Entities() {
        }

        /// <summary>Check if the input is a known named entity</summary>
        /// <param name="name">the possible entity name (e.g. "lt" or "amp")</param>
        /// <returns>true if a known named entity</returns>
        public static bool IsNamedEntity(String name) {
            return Entities.EscapeMode.extended.CodepointForName(name) != empty;
        }

        /// <summary>Check if the input is a known named entity in the base entity set.</summary>
        /// <param name="name">the possible entity name (e.g. "lt" or "amp")</param>
        /// <returns>true if a known named entity in the base set</returns>
        /// <seealso cref="IsNamedEntity(System.String)"/>
        public static bool IsBaseNamedEntity(String name) {
            return Entities.EscapeMode.@base.CodepointForName(name) != empty;
        }

        /// <summary>Get the character(s) represented by the named entity</summary>
        /// <param name="name">entity (e.g. "lt" or "amp")</param>
        /// <returns>the string value of the character(s) represented by this entity, or "" if not defined</returns>
        public static String GetByName(String name) {
            String val = iText.Sharpen.Runtime.JavaMap.Get(multipoints, name);
            if (val != null) {
                return val;
            }
            int codepoint = Entities.EscapeMode.extended.CodepointForName(name);
            if (codepoint != empty) {
                return iText.Sharpen.Runtime.JavaString.FromCodePoints(new int[] { codepoint }, 0, 1);
            }
            return emptyName;
        }

        public static int CodepointsForName(String name, int[] codepoints) {
            String val = iText.Sharpen.Runtime.JavaMap.Get(multipoints, name);
            if (val != null) {
                codepoints[0] = iText.Sharpen.Runtime.JavaCharacter.CodePointAt(val, 0);
                codepoints[1] = iText.Sharpen.Runtime.JavaCharacter.CodePointAt(val, 1);
                return 2;
            }
            int codepoint = Entities.EscapeMode.extended.CodepointForName(name);
            if (codepoint != empty) {
                codepoints[0] = codepoint;
                return 1;
            }
            return 0;
        }

        /// <summary>Finds the longest base named entity that is a prefix of the input.</summary>
        /// <remarks>Finds the longest base named entity that is a prefix of the input. That is, input "notit" would return "not".
        ///     </remarks>
        /// <returns>longest entity name that is a prefix of the input, or "" if no entity matches</returns>
        public static String FindPrefix(String input) {
            foreach (String name in baseSorted) {
                if (input.StartsWith(name, System.StringComparison.Ordinal)) {
                    return name;
                }
            }
            return emptyName;
        }

        // if perf critical, could look at using a Trie vs a scan
        /// <summary>HTML escape an input string.</summary>
        /// <remarks>
        /// HTML escape an input string. That is,
        /// <c>&lt;</c>
        /// is returned as
        /// <c>&amp;lt;</c>
        /// . The escaped string is suitable for use
        /// both in attributes and in text data.
        /// </remarks>
        /// <param name="data">the un-escaped string to escape</param>
        /// <param name="out">
        /// the output settings to use. This configures the character set escaped against (that is, if a
        /// character is supported in the output character set, it doesn't have to be escaped), and also HTML or XML
        /// settings.
        /// </param>
        /// <returns>the escaped string</returns>
        public static String Escape(String data, Document.OutputSettings @out) {
            return EscapeString(data, @out.EscapeMode(), @out.Charset());
        }

        /// <summary>HTML escape an input string, using the default settings (UTF-8, base entities).</summary>
        /// <remarks>
        /// HTML escape an input string, using the default settings (UTF-8, base entities). That is,
        /// <c>&lt;</c>
        /// is
        /// returned as
        /// <c>&amp;lt;</c>
        /// . The escaped string is suitable for use both in attributes and in text data.
        /// </remarks>
        /// <param name="data">the un-escaped string to escape</param>
        /// <returns>the escaped string</returns>
        /// <seealso cref="Escape(System.String, OutputSettings)"/>
        public static String Escape(String data) {
            return EscapeString(data, Entities.EscapeMode.@base, DataUtil.UTF_8);
        }

        private static String EscapeString(String data, Entities.EscapeMode escapeMode, Encoding charset) {
            if (data == null) {
                return "";
            }
            StringBuilder sb = StringUtil.BorrowBuilder();
            DoEscape(data, QuietAppendable.Wrap(sb), escapeMode, charset, ForText | ForAttribute);
            return StringUtil.ReleaseBuilder(sb);
        }

//\cond DO_NOT_DOCUMENT
        internal static void Escape(QuietAppendable accum, String data, Document.OutputSettings @out, int options) {
            DoEscape(data, accum, @out.EscapeMode(), @out.Charset(), options);
        }
//\endcond

        private static void DoEscape(String data, QuietAppendable accum, Entities.EscapeMode mode, Encoding charset
            , int options) {
            Entities.CoreCharset coreCharset = Entities.CoreCharset.ByName(iText.Sharpen.Runtime.JavaCharsets.Name(charset
                ));
            Encoding fallback = EncoderFor(charset);
            int length = data.Length;
            int codePoint;
            bool lastWasWhite = false;
            bool reachedNonWhite = false;
            bool skipped = false;
            for (int offset = 0; offset < length; offset += iText.Sharpen.Runtime.JavaCharacter.CharCount(codePoint)) {
                codePoint = iText.Sharpen.Runtime.JavaCharacter.CodePointAt(data, offset);
                if ((options & Normalise) != 0) {
                    if (StringUtil.IsWhitespace(codePoint)) {
                        if ((options & TrimLeading) != 0 && !reachedNonWhite) {
                            continue;
                        }
                        if (lastWasWhite) {
                            continue;
                        }
                        if ((options & TrimTrailing) != 0) {
                            skipped = true;
                            continue;
                        }
                        accum.Append(' ');
                        lastWasWhite = true;
                        continue;
                    }
                    else {
                        lastWasWhite = false;
                        reachedNonWhite = true;
                        if (skipped) {
                            accum.Append(' ');
                            // wasn't the end, so need to place a normalized space
                            skipped = false;
                        }
                    }
                }
                AppendEscaped(codePoint, accum, options, mode, coreCharset, fallback);
            }
        }

        private static void AppendEscaped(int codePoint, QuietAppendable accum, int options, Entities.EscapeMode escapeMode
            , Entities.CoreCharset coreCharset, Encoding fallback) {
            // specific character range for xml 1.0; drop (not encode) if so
            if (Entities.EscapeMode.xhtml == escapeMode && !IsValidXmlChar(codePoint)) {
                return;
            }
            // surrogate pairs, split implementation for efficiency on single char common case (saves creating strings, char[]):
            char c = (char)codePoint;
            if (codePoint < iText.Sharpen.Runtime.JavaCharacter.MIN_SUPPLEMENTARY_CODE_POINT) {
                // html specific and required escapes:
                switch (c) {
                    case '&': {
                        accum.Append("&amp;");
                        break;
                    }

                    case (char)0xA0: {
                        AppendNbsp(accum, escapeMode);
                        break;
                    }

                    case '<': {
                        accum.Append("&lt;");
                        break;
                    }

                    case '>': {
                        accum.Append("&gt;");
                        break;
                    }

                    case '"': {
                        if ((options & ForAttribute) != 0) {
                            accum.Append("&quot;");
                        }
                        else {
                            accum.Append(c);
                        }
                        break;
                    }

                    case '\'': {
                        // special case for the Entities.escape(string) method when we are maximally escaping. Otherwise, because we output attributes in "", there's no need to escape.
                        AppendApos(accum, options, escapeMode);
                        break;
                    }

                    case (char)
                                        // we escape ascii control <x20 (other than tab, line-feed, carriage return) for XML compliance (required) and HTML ease of reading (not required) - https://www.w3.org/TR/xml/#charsets
                                        0x9:
                    case (char)0xA:
                    case (char)0xD: {
                        accum.Append(c);
                        break;
                    }

                    default: {
                        if (c < 0x20 || !Entities.CanEncode(coreCharset, codePoint, fallback)) {
                            AppendEncoded(accum, escapeMode, codePoint);
                        }
                        else {
                            accum.Append(c);
                        }
                        break;
                    }
                }
            }
            else {
                if (Entities.CanEncode(coreCharset, codePoint, fallback)) {
                    // reads into charBuf - we go through these steps to avoid GC objects as much as possible (would be a new String and a new char[2] for each character)
                    char[] chars = charBuf.Value;
                    int len = iText.Sharpen.Runtime.JavaCharacter.ToChars(codePoint, chars, 0);
                    accum.Append(chars, 0, len);
                }
                else {
                    AppendEncoded(accum, escapeMode, codePoint);
                }
            }
        }

        private static readonly ThreadLocal<char[]> charBuf = iText.Sharpen.Runtime.JavaThreadLocal.WithInitial<char
            []>(() => new char[2]);

        private static void AppendNbsp(QuietAppendable accum, Entities.EscapeMode escapeMode) {
            if (escapeMode != Entities.EscapeMode.xhtml) {
                accum.Append("&nbsp;");
            }
            else {
                accum.Append("&#xa0;");
            }
        }

        private static void AppendApos(QuietAppendable accum, int options, Entities.EscapeMode escapeMode) {
            if ((options & ForAttribute) != 0 && (options & ForText) != 0) {
                if (escapeMode == Entities.EscapeMode.xhtml) {
                    accum.Append("&#x27;");
                }
                else {
                    accum.Append("&apos;");
                }
            }
            else {
                accum.Append('\'');
            }
        }

        private static void AppendEncoded(QuietAppendable accum, Entities.EscapeMode escapeMode, int codePoint) {
            String name = escapeMode.NameForCodepoint(codePoint);
            if (!emptyName.Equals(name)) {
                // ok for identity check
                accum.Append('&').Append(name).Append(';');
            }
            else {
                accum.Append("&#x").Append(iText.Sharpen.Runtime.JavaInteger.ToHexString(codePoint)).Append(';');
            }
        }

        /// <summary>Un-escape an HTML escaped string.</summary>
        /// <remarks>
        /// Un-escape an HTML escaped string. That is,
        /// <c>&amp;lt;</c>
        /// is returned as
        /// <c>&lt;</c>.
        /// </remarks>
        /// <param name="string">the HTML string to un-escape</param>
        /// <returns>the unescaped string</returns>
        public static String Unescape(String @string) {
            return Unescape(@string, false);
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Unescape the input string.</summary>
        /// <param name="string">to un-HTML-escape</param>
        /// <param name="strict">if "strict" (that is, requires trailing ';' char, otherwise that's optional)</param>
        /// <returns>unescaped string</returns>
        internal static String Unescape(String @string, bool strict) {
            return Org.Jsoup.Parser.Parser.UnescapeEntities(@string, strict);
        }
//\endcond

        private static bool CanEncode(Entities.CoreCharset charset, int codePoint, Encoding fallback) {
            if (charset == Entities.CoreCharset.ascii) {
                return codePoint < 0x80;
            }
            if (charset == Entities.CoreCharset.utf) {
                // reject unpaired UTF-16 surrogate code units; valid supplementary code points are outside this range
                return codePoint < iText.Sharpen.Runtime.JavaCharacter.MIN_SURROGATE
                    || codePoint > iText.Sharpen.Runtime.JavaCharacter.MAX_SURROGATE;
            }
            if (codePoint < iText.Sharpen.Runtime.JavaCharacter.MIN_SUPPLEMENTARY_CODE_POINT) {
                return iText.Sharpen.Runtime.JavaCharsets.CanEncode(fallback, (char)codePoint);
            }
            // check the complete UTF-16 pair; checking only the low 16 bits could accept an unencodable code point
            char[] chars = charBuf.Value;
            int len = iText.Sharpen.Runtime.JavaCharacter.ToChars(codePoint, chars, 0);
            return iText.Sharpen.Runtime.JavaCharsets.CanEncode(fallback, iText.Sharpen.Runtime.JavaCharsets.Wrap(chars, 0, len));
        }


        /*
        * Provides a fast-path for Encoder.canEncode, which drastically improves performance on Android post JellyBean.
        * After KitKat, the implementation of canEncode degrades to the point of being useless. For non ASCII or UTF,
        * performance may be bad. We can add more encoders for common character sets that are impacted by performance
        * issues on Android if required.
        *
        * Benchmarks:     *
        * OLD toHtml() impl v New (fastpath) in millis
        * Wiki: 1895, 16
        * CNN: 6378, 55
        * Alterslash: 3013, 28
        * Jsoup: 167, 2
        */
        private static bool IsValidXmlChar(int codePoint) {
            // https://www.w3.org/TR/2006/REC-xml-20060816/Overview.html#charsets
            // Char	   ::=   	#x9 | #xA | #xD | [#x20-#xD7FF] | [#xE000-#xFFFD] | [#x10000-#x10FFFF]	any Unicode character, excluding the surrogate blocks, FFFE, and FFFF.
            return (codePoint == 0x9 || codePoint == 0xA || codePoint == 0xD || (codePoint >= 0x20 && codePoint <= 0xD7FF
                ) || (codePoint >= 0xE000 && codePoint <= 0xFFFD) || (codePoint >= 0x10000 && codePoint <= 0x10FFFF));
        }

//\cond DO_NOT_DOCUMENT
        internal sealed class CoreCharset {
            public static readonly Entities.CoreCharset ascii = new Entities.CoreCharset();

            public static readonly Entities.CoreCharset utf = new Entities.CoreCharset();

            public static readonly Entities.CoreCharset fallback = new Entities.CoreCharset();

//\cond DO_NOT_DOCUMENT
            internal static Entities.CoreCharset ByName(String name) {
                if (name.Equals("US-ASCII")) {
                    return Entities.CoreCharset.ascii;
                }
                if (name.StartsWith("UTF-", System.StringComparison.Ordinal)) {
                    // covers UTF-8, UTF-16, et al
                    return Entities.CoreCharset.utf;
                }
                return Entities.CoreCharset.fallback;
            }
//\endcond
        }
//\endcond

        // cache the last used fallback encoder to save recreating on every use
        private static readonly ThreadLocal<Encoding> LocalEncoder = new ThreadLocal<Encoding>();

        private static Encoding EncoderFor(Encoding charset) {
            Encoding encoder = LocalEncoder.Value;
            if (encoder == null || !encoder.Equals(charset)) {
                encoder = iText.Sharpen.Runtime.JavaCharsets.NewEncoder(charset);
                LocalEncoder.Value = encoder;
            }
            return encoder;
        }

        private static void Load(Entities.EscapeMode e, String pointsData, int size) {
            e.nameKeys = new String[size];
            e.codeVals = new int[size];
            e.codeKeys = new int[size];
            e.nameVals = new String[size];
            int i = 0;
            using (CharacterReader reader = new CharacterReader(pointsData)) {
                while (!reader.IsEmpty()) {
                    // NotNestedLessLess=10913,824;1887&
                    String name = reader.ConsumeTo('=');
                    reader.Advance();
                    int cp1 = iText.Sharpen.Runtime.JavaInteger.ParseInt(reader.ConsumeToAny(codeDelims), codepointRadix);
                    char codeDelim = reader.Current();
                    reader.Advance();
                    int cp2;
                    if (codeDelim == ',') {
                        cp2 = iText.Sharpen.Runtime.JavaInteger.ParseInt(reader.ConsumeTo(';'), codepointRadix);
                        reader.Advance();
                    }
                    else {
                        cp2 = empty;
                    }
                    String indexS = reader.ConsumeTo('&');
                    int index = iText.Sharpen.Runtime.JavaInteger.ParseInt(indexS, codepointRadix);
                    reader.Advance();
                    e.nameKeys[i] = name;
                    e.codeVals[i] = cp1;
                    e.codeKeys[index] = cp1;
                    e.nameVals[index] = name;
                    if (cp2 != empty) {
                        iText.Sharpen.Runtime.JavaMap.Put(multipoints, name, iText.Sharpen.Runtime.JavaString.FromCodePoints(new int
                            [] { cp1, cp2 }, 0, 2));
                    }
                    i++;
                }
                Validate.IsTrue(i == size, "Unexpected count of entities loaded");
            }
        }
    }
}
