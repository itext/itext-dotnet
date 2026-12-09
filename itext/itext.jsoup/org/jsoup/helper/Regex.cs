/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using Org.Jsoup.Internal;

namespace Org.Jsoup.Helper {
    /// <summary>A regular expression abstraction.</summary>
    /// <remarks>
    /// A regular expression abstraction. Allows jsoup to optionally use the re2j regular expression engine (linear time)
    /// instead of the JDK's backtracking regex implementation.
    /// <para />If the
    /// <c>com.google.re2j</c>
    /// library is found on the classpath, by default it will be used. You can override this
    /// by setting
    /// <c>-Djsoup.useRe2j=false</c>
    /// to explicitly disable, and use the JDK regex engine.
    /// <para />(Currently this a simplified implementation for jsoup's specific use; can extend as required.)
    /// </remarks>
    public class Regex {
        private static readonly bool hasRe2j = HasRe2j();

        private readonly System.Text.RegularExpressions.Regex jdkPattern;

//\cond DO_NOT_DOCUMENT
        internal Regex(System.Text.RegularExpressions.Regex jdkPattern) {
            this.jdkPattern = jdkPattern;
        }
//\endcond

        /// <summary>Compile a regex.</summary>
        /// <param name="regex">the regex to compile</param>
        /// <returns>the compiled regex</returns>
        public static Org.Jsoup.Helper.Regex Compile(String regex) {
            try {
                return new Org.Jsoup.Helper.Regex(iText.Sharpen.Runtime.Regex.StringUtil.RegexCompile(regex));
            }
            catch (ArgumentException e) {
                throw new ValidationException("Pattern syntax error: " + e.Message);
            }
        }


        /// <summary>Wraps an existing JDK Pattern (for API compat); doesn't switch</summary>
        public static Org.Jsoup.Helper.Regex FromPattern(System.Text.RegularExpressions.Regex pattern) {
            return new Org.Jsoup.Helper.Regex(pattern);
        }

        /// <summary>Checks if re2j is available (on classpath) and enabled (via system property).</summary>
        /// <returns>true if re2j is available and enabled</returns>
        public static bool UsingRe2j() {
            return hasRe2j && WantsRe2j();
        }

//\cond DO_NOT_DOCUMENT
        internal static bool WantsRe2j() {
            return iText.Sharpen.Runtime.JavaBoolean.ParseBoolean(iText.Sharpen.Runtime.JavaSystem.GetProperty(SharedConstants
                .UseRe2j, "true"));
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static void WantsRe2j(bool use) {
            Environment.SetEnvironmentVariable(SharedConstants.UseRe2j, iText.Sharpen.Runtime.JavaBoolean.ToString(use
                ));
        }
//\endcond

        internal static bool HasRe2j() {
            return false;
        }


        public virtual Regex.Matcher GetMatcher(String input) {
            return new Regex.JdkMatcher(iText.Sharpen.Runtime.Regex.Matcher.Match(jdkPattern, input));
        }

        public override String ToString() {
            return jdkPattern.ToString();
        }

        public interface Matcher {
            bool Find();
        }

        private sealed class JdkMatcher : Regex.Matcher {
            private readonly iText.Sharpen.Runtime.Regex.Matcher delegate_;

//\cond DO_NOT_DOCUMENT
            internal JdkMatcher(iText.Sharpen.Runtime.Regex.Matcher delegate_) {
                this.delegate_ = delegate_;
            }
//\endcond

            public bool Find() {
                return delegate_.Find();
            }
        }
    }
}
