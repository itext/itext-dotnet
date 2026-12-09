/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using System.Text;
using Org.Jsoup.Helper;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Internal {
    /// <summary>A minimal String utility class.</summary>
    /// <remarks>
    /// A minimal String utility class. Designed for <b>internal</b> jsoup use only - the API and outcome may change without
    /// notice.
    /// </remarks>
    public sealed class StringUtil {
//\cond DO_NOT_DOCUMENT
        // memoised padding up to 21 (blocks 0 to 20 spaces)
        internal static readonly String[] padding = new String[] { "", " ", "  ", "   ", "    ", "     ", "      "
            , "       ", "        ", "         ", "          ", "           ", "            ", "             ", "              "
            , "               ", "                ", "                 ", "                  ", "                   "
            , "                    " };
//\endcond

        /// <summary>Join a collection of strings by a separator</summary>
        /// <param name="strings">collection of string objects</param>
        /// <param name="sep">string to place between strings</param>
        /// <returns>joined string</returns>
        public static String Join<_T0>(ICollection<_T0> strings, String sep) {
            return Join(iText.Sharpen.Runtime.JavaCollections.Iterator(strings), sep);
        }

        /// <summary>Join a collection of strings by a separator</summary>
        /// <param name="strings">iterator of string objects</param>
        /// <param name="sep">string to place between strings</param>
        /// <returns>joined string</returns>
        public static String Join<_T0>(JavaIterator<_T0> strings, String sep) {
            if (!strings.HasNext()) {
                return "";
            }
            String start = strings.Next().ToString();
            if (!strings.HasNext()) {
                // only one, avoid builder
                return start;
            }
            StringUtil.StringJoiner j = new StringUtil.StringJoiner(sep);
            j.Add(start);
            while (strings.HasNext()) {
                j.Add(strings.Next());
            }
            return j.Complete();
        }

        /// <summary>Join an array of strings by a separator</summary>
        /// <param name="strings">collection of string objects</param>
        /// <param name="sep">string to place between strings</param>
        /// <returns>joined string</returns>
        public static String Join(String[] strings, String sep) {
            return Join(iText.Sharpen.Runtime.JavaList.AsList<String>(strings), sep);
        }

        /// <summary>A StringJoiner allows incremental / filtered joining of a set of stringable objects.</summary>
        /// <since>1.14.1</since>
        public class StringJoiner {
//\cond DO_NOT_DOCUMENT
            internal StringBuilder sb = (StringBuilder)BorrowBuilder();
//\endcond

//\cond DO_NOT_DOCUMENT
            // sets null on builder release so can't accidentally be reused
            internal readonly String separator;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal bool first = true;
//\endcond

            /// <summary>Create a new joiner, that uses the specified separator.</summary>
            /// <remarks>
            /// Create a new joiner, that uses the specified separator. MUST call
            /// <see cref="Complete()"/>
            /// or will leak a thread
            /// local string builder.
            /// </remarks>
            /// <param name="separator">the token to insert between strings</param>
            public StringJoiner(String separator) {
                this.separator = separator;
            }

            /// <summary>Add another item to the joiner, will be separated</summary>
            public virtual StringUtil.StringJoiner Add(Object stringy) {
                Validate.NotNull(sb);
                // don't reuse
                if (!first) {
                    sb.Append(separator);
                }
                sb.Append(stringy);
                first = false;
                return this;
            }

            /// <summary>Append content to the current item; not separated</summary>
            public virtual StringUtil.StringJoiner Append(Object stringy) {
                Validate.NotNull(sb);
                // don't reuse
                sb.Append(stringy);
                return this;
            }

            /// <summary>Return the joined string, and release the builder back to the pool.</summary>
            /// <remarks>Return the joined string, and release the builder back to the pool. This joiner cannot be reused.
            ///     </remarks>
            public virtual String Complete() {
                String @string = ReleaseBuilder((StringBuilder)sb);
                sb = null;
                return @string;
            }
        }

        /// <summary>Returns space padding (up to the default max of 30).</summary>
        /// <remarks>
        /// Returns space padding (up to the default max of 30). Use
        /// <see cref="Padding(int, int)"/>
        /// to specify a different limit.
        /// </remarks>
        /// <param name="width">amount of padding desired</param>
        /// <returns>string of spaces * width</returns>
        /// <seealso cref="Padding(int, int)"></seealso>
        public static String Padding(int width) {
            return Padding(width, 30);
        }

        /// <summary>Returns space padding, up to a max of maxPaddingWidth.</summary>
        /// <param name="width">amount of padding desired</param>
        /// <param name="maxPaddingWidth">
        /// maximum padding to apply. Set to
        /// <c>-1</c>
        /// for unlimited.
        /// </param>
        /// <returns>string of spaces * width</returns>
        public static String Padding(int width, int maxPaddingWidth) {
            Validate.IsTrue(width >= 0, "width must be >= 0");
            Validate.IsTrue(maxPaddingWidth >= -1);
            if (maxPaddingWidth != -1) {
                width = Math.Min(width, maxPaddingWidth);
            }
            if (width < padding.Length) {
                return padding[width];
            }
            char[] @out = new char[width];
            for (int i = 0; i < width; i++) {
                @out[i] = ' ';
            }
            return iText.Sharpen.Runtime.JavaString.ValueOf(@out);
        }

        /// <summary>Tests if a string is blank: null, empty, or only whitespace (" ", \r\n, \t, etc)</summary>
        /// <param name="string">string to test</param>
        /// <returns>if string is blank</returns>
        public static bool IsBlank(String @string) {
            if (@string == null || String.IsNullOrEmpty(@string)) {
                return true;
            }
            int l = @string.Length;
            for (int i = 0; i < l; i++) {
                if (!StringUtil.IsWhitespace(iText.Sharpen.Runtime.JavaCharacter.CodePointAt(@string, i))) {
                    return false;
                }
            }
            return true;
        }

        /// <summary>Tests if a string starts with a newline character</summary>
        /// <param name="string">string to test</param>
        /// <returns>if its first character is a newline</returns>
        public static bool StartsWithNewline(String @string) {
            if (@string == null || @string.Length == 0) {
                return false;
            }
            return @string[0] == '\n';
        }

        /// <summary>Tests if a string is numeric, i.e. contains only ASCII digit characters</summary>
        /// <param name="string">string to test</param>
        /// <returns>true if only digit chars, false if empty or null or contains non-digit chars</returns>
        public static bool IsNumeric(String @string) {
            if (@string == null || @string.Length == 0) {
                return false;
            }
            int l = @string.Length;
            for (int i = 0; i < l; i++) {
                if (!IsDigit(@string[i])) {
                    return false;
                }
            }
            return true;
        }

        /// <summary>Tests if a code point is "whitespace" as defined in the HTML spec.</summary>
        /// <remarks>Tests if a code point is "whitespace" as defined in the HTML spec. Used for output HTML.</remarks>
        /// <param name="c">code point to test</param>
        /// <returns>true if code point is whitespace, false otherwise</returns>
        /// <seealso cref="IsActuallyWhitespace(int)"/>
        public static bool IsWhitespace(int c) {
            return c == ' ' || c == '\t' || c == '\n' || c == '\f' || c == '\r';
        }

        /// <summary>Tests if a code point is "whitespace" as defined by what it looks like.</summary>
        /// <remarks>Tests if a code point is "whitespace" as defined by what it looks like. Used for Element.text etc.
        ///     </remarks>
        /// <param name="c">code point to test</param>
        /// <returns>true if code point is whitespace, false otherwise</returns>
        public static bool IsActuallyWhitespace(int c) {
            return c == ' ' || c == '\t' || c == '\n' || c == '\f' || c == '\r' || c == 160;
        }

        // 160 is &nbsp; (non-breaking space). Not in the spec but expected.
        public static bool IsInvisibleChar(int c) {
            return c == 8203 || c == 173;
        }

        // zero width sp, soft hyphen
        // previously also included zw non join, zw join - but removing those breaks semantic meaning of text
        /// <summary>
        /// Normalise the whitespace within this string; multiple spaces collapse to a single, and all whitespace characters
        /// (e.g. newline, tab) convert to a simple space.
        /// </summary>
        /// <param name="string">content to normalise</param>
        /// <returns>normalised string</returns>
        public static String NormaliseWhitespace(String @string) {
            StringBuilder sb = StringUtil.BorrowBuilder();
            AppendNormalisedWhitespace(sb, @string, false);
            return StringUtil.ReleaseBuilder(sb);
        }

        /// <summary>After normalizing the whitespace within a string, appends it to a string builder.</summary>
        /// <param name="accum">builder to append to</param>
        /// <param name="string">string to normalize whitespace within</param>
        /// <param name="stripLeading">set to true if you wish to remove any leading whitespace</param>
        public static void AppendNormalisedWhitespace(StringBuilder accum, String @string, bool stripLeading) {
            bool lastWasWhite = false;
            bool reachedNonWhite = false;
            int len = @string.Length;
            int c;
            for (int i = 0; i < len; i += iText.Sharpen.Runtime.JavaCharacter.CharCount(c)) {
                c = iText.Sharpen.Runtime.JavaCharacter.CodePointAt(@string, i);
                if (IsActuallyWhitespace(c)) {
                    if ((stripLeading && !reachedNonWhite) || lastWasWhite) {
                        continue;
                    }
                    accum.Append(' ');
                    lastWasWhite = true;
                }
                else {
                    if (!IsInvisibleChar(c)) {
                        iText.Sharpen.Runtime.JavaStringBuilder.AppendCodePoint(accum, c);
                        lastWasWhite = false;
                        reachedNonWhite = true;
                    }
                }
            }
        }

        public static bool In(String needle, params String[] haystack) {
            int len = haystack.Length;
            for (int i = 0; i < len; i++) {
                if (haystack[i].Equals(needle)) {
                    return true;
                }
            }
            return false;
        }

        public static bool InSorted(String needle, String[] haystack) {
            if (haystack.Length <= 8) {
                // Parser benchmarking showed that it's faster to scan than binary search for these lengths
                for (int i = 0; i < haystack.Length; i++) {
                    if (needle.Equals(haystack[i])) {
                        return true;
                    }
                }
                return false;
            }
            return JavaArrays.BinarySearch(haystack, needle) >= 0;
        }

        /// <summary>Tests that a String contains only ASCII characters.</summary>
        /// <param name="string">scanned string</param>
        /// <returns>true if all characters are in range 0 - 127</returns>
        public static bool IsAscii(String @string) {
            Validate.NotNull(@string);
            for (int i = 0; i < @string.Length; i++) {
                int c = @string[i];
                if (c > 127) {
                    // ascii range
                    return false;
                }
            }
            return true;
        }

        /// <summary>Create a new absolute URL, from a provided existing absolute URL and a relative URL component.</summary>
        /// <param name="base">the existing absolute base URL</param>
        /// <param name="relUrl">the relative URL to resolve. (If it's already absolute, it will be returned)</param>
        /// <returns>the resolved absolute URL</returns>
        public static Uri Resolve(Uri @base, String relUrl) {
            relUrl = StripControlChars(relUrl);
            Uri resolved = new Uri(@base, relUrl);
            ValidateHttpUrl(resolved);
            return resolved;
        }


        /// <summary>Create a new absolute URL, from a provided existing absolute URL and a relative URL component.</summary>
        /// <param name="baseUrl">the existing absolute base URL</param>
        /// <param name="relUrl">the relative URL to resolve. (If it's already absolute, it will be returned)</param>
        /// <returns>an absolute URL if one was able to be generated, or the empty string if not</returns>
        public static String Resolve(String baseUrl, String relUrl) {
            // java will allow control chars in a path URL and may treat as relative, but Chrome / Firefox will
            // strip and may see as a scheme. Normalize to browser's view.
            baseUrl = StripControlChars(baseUrl);
            relUrl = StripControlChars(relUrl);
            Uri @base = ToJavaUrl(baseUrl);
            Uri abs = ToJavaUrl(relUrl);
            try {
                if (abs != null) {
                    // absolute on its own: resolves to itself, kept as given apart from the scheme
                    ValidateHttpUrl(abs);
                    return abs.Scheme + relUrl.Substring(relUrl.IndexOf(':'));
                }
                if (@base != null && relUrl.Length == 0) {
                    // the base itself, without its fragment
                    int fragment = baseUrl.IndexOf('#');
                    String withoutFragment = fragment < 0 ? baseUrl : baseUrl.Substring(0, fragment);
                    return @base.Scheme + withoutFragment.Substring(withoutFragment.IndexOf(':'));
                }
                if (@base != null) {
                    String resolved = Org.Jsoup.Internal.StringUtil.Resolve(@base, relUrl).ToString();
                    // java keeps a file URL without authority (file:/etc/) like that
                    bool noAuthority = @base.Scheme == "file" && !baseUrl.Substring(baseUrl.IndexOf(':') + 1).StartsWith("//");
                    return noAuthority && resolved.StartsWith("file:///") ? "file:/" + resolved.Substring(8) : resolved;
                }
            }
            catch (UriFormatException) {
                // the base is unsuitable, or resolution failed
            }
            // it may still be valid, just that Java doesn't have a registered stream handler for it, e.g. tel
            return validUriScheme.IsMatch(relUrl) && !HasHttpScheme(relUrl) ? relUrl : "";
        }

        // the protocols java.net.URL has a handler for
        private static readonly String[] javaUrlSchemes = { "http", "https", "ftp", "file", "jar", "mailto" };

        private static Uri ToJavaUrl(String url) {
            int colon = url.IndexOf(':');
            if (colon <= 0 || Array.IndexOf(javaUrlSchemes, url.Substring(0, colon).ToLowerInvariant()) < 0) {
                return null;
            }
            // Uri only takes a file URL with an authority: file:/etc/ is file:///etc/
            String rest = url.Substring(colon + 1);
            if (url.Substring(0, colon).ToLowerInvariant() == "file" && rest.StartsWith("/") && !rest.StartsWith("//")) {
                url = "file://" + rest;
            }
            Uri uri;
            return Uri.TryCreate(url, UriKind.Absolute, out uri) ? uri : null;
        }


        private static readonly System.Text.RegularExpressions.Regex validUriScheme = iText.Sharpen.Runtime.Regex.StringUtil.RegexCompile
            ("^[a-zA-Z][a-zA-Z0-9+-.]*:");

        /// <summary>Validates that an HTTP(S) URL has the host required by its scheme.</summary>
        private static void ValidateHttpUrl(Uri url) {
            if (IsHttpScheme(url.Scheme) && String.IsNullOrEmpty(url.Host)) {
                throw new UriFormatException("Invalid URL: host is missing");
            }
        }

        /// <summary>Tests if the supplied scheme is HTTP or HTTPS.</summary>
        public static bool IsHttpScheme(String scheme) {
            return iText.Sharpen.Runtime.JavaString.EqualsIgnoreCase(scheme, "http") || iText.Sharpen.Runtime.JavaString.EqualsIgnoreCase
                (scheme, "https");
        }

        /// <summary>Tests if the supplied value starts with an HTTP or HTTPS scheme.</summary>
        public static bool HasHttpScheme(String value) {
            int colon = value.IndexOf(':');
            return colon > 0 && IsHttpScheme(iText.Sharpen.Runtime.JavaString.SubString(value, 0, colon));
        }

        private static readonly System.Text.RegularExpressions.Regex controlChars = iText.Sharpen.Runtime.Regex.StringUtil.RegexCompile
            ("[\\x00-\\x1f]*");

        // matches ascii 0 - 31, to strip from url
        private static String StripControlChars(String input) {
            return iText.Sharpen.Runtime.Regex.Matcher.Match(controlChars, input).ReplaceAll("");
        }

        private const int InitBuilderSize = 1024;

        private const int MaxBuilderSize = 8 * 1024;

        private static readonly SoftPool<StringBuilder> BuilderPool = new SoftPool<StringBuilder>(() => new StringBuilder
            (InitBuilderSize));

        /// <summary>Concatenates a character and string using a pooled builder.</summary>
        /// <param name="first">the leading character</param>
        /// <param name="second">the following string</param>
        /// <returns>the concatenated string</returns>
        public static String Concat(char first, String second) {
            StringBuilder builder = BorrowBuilder();
            builder.Append(first).Append(second);
            return ReleaseBuilder(builder);
        }

        /// <summary>Maintains cached StringBuilders in a flyweight pattern, to minimize new StringBuilder GCs.</summary>
        /// <remarks>
        /// Maintains cached StringBuilders in a flyweight pattern, to minimize new StringBuilder GCs. The StringBuilder is
        /// prevented from growing too large.
        /// <para />
        /// Care must be taken to release the builder once its work has been completed, with
        /// <see cref="ReleaseBuilder(System.Text.StringBuilder)"/>
        /// </remarks>
        /// <returns>an empty StringBuilder</returns>
        public static StringBuilder BorrowBuilder() {
            return BuilderPool.Borrow();
        }

        /// <summary>Release a borrowed builder.</summary>
        /// <remarks>
        /// Release a borrowed builder. Care must be taken not to use the builder after it has been returned, as its
        /// contents may be changed by this method, or by a concurrent thread.
        /// </remarks>
        /// <param name="sb">the StringBuilder to release.</param>
        /// <returns>the string value of the released String Builder (as an incentive to release it!).</returns>
        public static String ReleaseBuilder(StringBuilder sb) {
            Validate.NotNull(sb);
            String @string = sb.ToString();
            ReleaseBuilderVoid(sb);
            return @string;
        }

        /// <summary>Releases a borrowed builder, but does not call .toString() on it.</summary>
        /// <remarks>Releases a borrowed builder, but does not call .toString() on it. Useful in case you already have that string.
        ///     </remarks>
        /// <param name="sb">the StringBuilder to release.</param>
        /// <seealso cref="ReleaseBuilder(System.Text.StringBuilder)"/>
        public static void ReleaseBuilderVoid(StringBuilder sb) {
            // if it hasn't grown too big, reset it and return it to the pool:
            if (sb.Length <= MaxBuilderSize) {
                iText.Sharpen.Runtime.JavaStringBuilder.Delete(sb, 0, sb.Length);
                // make sure it's emptied on release
                BuilderPool.Release(sb);
            }
        }

        public static bool IsAsciiLetter(char c) {
            return c >= 'a' && c <= 'z' || c >= 'A' && c <= 'Z';
        }

        public static bool IsDigit(char c) {
            return c >= '0' && c <= '9';
        }

        public static bool IsHexDigit(char c) {
            return IsDigit(c) || c >= 'a' && c <= 'f' || c >= 'A' && c <= 'F';
        }
    }
}
