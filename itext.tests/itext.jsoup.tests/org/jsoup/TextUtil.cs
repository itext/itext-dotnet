/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;

namespace Org.Jsoup {
    /// <summary>Text utils to ease testing</summary>
    /// <author>Jonathan Hedley, jonathan@hedley.net</author>
    public class TextUtil {
//\cond DO_NOT_DOCUMENT
        internal static System.Text.RegularExpressions.Regex stripper = SharpenRuntime.Regex.StringUtil.RegexCompile
            ("\\r?\\n\\s*");
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static System.Text.RegularExpressions.Regex stripLines = SharpenRuntime.Regex.StringUtil.RegexCompile
            ("\\r?\\n?");
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static System.Text.RegularExpressions.Regex spaceCollapse = SharpenRuntime.Regex.StringUtil.RegexCompile
            ("\\s{2,}");
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static System.Text.RegularExpressions.Regex tagSpaceCollapse = SharpenRuntime.Regex.StringUtil.RegexCompile
            (">\\s+<");
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static System.Text.RegularExpressions.Regex stripCRs = SharpenRuntime.Regex.StringUtil.RegexCompile
            ("\\r*");
//\endcond

        public static String StripNewlines(String text) {
            return SharpenRuntime.Regex.Matcher.Match(stripper, text).ReplaceAll("");
        }

        public static String NormalizeSpaces(String text) {
            text = SharpenRuntime.Regex.Matcher.Match(stripLines, text).ReplaceAll("");
            text = SharpenRuntime.Regex.Matcher.Match(stripper, text).ReplaceAll("");
            text = SharpenRuntime.Regex.Matcher.Match(spaceCollapse, text).ReplaceAll(" ");
            text = SharpenRuntime.Regex.Matcher.Match(tagSpaceCollapse, text).ReplaceAll("><");
            return text;
        }

        public static String StripCRs(String text) {
            return SharpenRuntime.Regex.Matcher.Match(stripCRs, text).ReplaceAll("");
        }
    }
}
