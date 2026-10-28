/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using Org.Jsoup.Internal;
using static Org.Jsoup.Parser.Parser;

namespace Org.Jsoup.Parser {
//\cond DO_NOT_DOCUMENT
    /// <summary>Parser-only tag options used by the HTML tree builder.</summary>
    /// <remarks>
    /// Parser-only tag options used by the HTML tree builder.
    /// <para />These are cached on
    /// <see cref="Tag"/>
    /// so hot stack walks can check an option instead of searching
    /// the same sorted arrays repeatedly.
    /// </remarks>
    internal sealed class HtmlTagOptions {
//\cond DO_NOT_DOCUMENT
        internal const int Scope = 1;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal const int ListScope = 1 << 1;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal const int ButtonScope = 1 << 2;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal const int TableScope = 1 << 3;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal const int SelectScopeMember = 1 << 4;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal const int ImpliedEnd = 1 << 5;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal const int ThoroughImpliedEnd = 1 << 6;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal const int Special = 1 << 7;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static readonly String[] ScopeTags = new String[] { 
                // a particular element in scope
                "applet", "caption", "html", "marquee", "object", "select", "table", "td", "template", "th" };
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static readonly String[] MathScopeTags = new String[] { "annotation-xml", "mi", "mn", "mo", "ms", 
            "mtext" };
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static readonly String[] SvgScopeTags = new String[] { "desc", "foreignobject", "title" };
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static readonly String[] ListScopeTags = new String[] { "ol", "ul" };
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static readonly String[] ButtonScopeTags = new String[] { "button" };
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static readonly String[] TableScopeTags = new String[] { "html", "table", "template" };
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static readonly String[] SelectScopeMemberTags = new String[] { "optgroup", "option" };
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static readonly String[] ImpliedEndTags = new String[] { "dd", "dt", "li", "optgroup", "option", 
            "p", "rb", "rp", "rt", "rtc" };
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static readonly String[] ThoroughImpliedEndTags = new String[] { "caption", "colgroup", "dd", "dt"
            , "li", "optgroup", "option", "p", "rb", "rp", "rt", "rtc", "tbody", "td", "tfoot", "th", "thead", "tr"
             };
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static readonly String[] SpecialTags = new String[] { "address", "applet", "area", "article", "aside"
            , "base", "basefont", "bgsound", "blockquote", "body", "br", "button", "caption", "center", "col", "colgroup"
            , "dd", "details", "dir", "div", "dl", "dt", "embed", "fieldset", "figcaption", "figure", "footer", "form"
            , "frame", "frameset", "h1", "h2", "h3", "h4", "h5", "h6", "head", "header", "hgroup", "hr", "html", "iframe"
            , "img", "input", "keygen", "li", "link", "listing", "main", "marquee", "menu", "meta", "nav", "noembed"
            , "noframes", "noscript", "object", "ol", "p", "param", "plaintext", "pre", "script", "search", "section"
            , "select", "source", "style", "summary", "table", "tbody", "td", "template", "textarea", "tfoot", "th"
            , "thead", "title", "tr", "track", "ul", "wbr", "xmp" };
//\endcond

        private HtmlTagOptions() {
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Get parser options for a tag's normalized name and namespace.</summary>
        internal static int OptionsFor(String normalName, String @namespace) {
            int options = 0;
            switch (@namespace) {
                case NamespaceHtml: {
                    if (StringUtil.InSorted(normalName, ImpliedEndTags)) {
                        options |= ImpliedEnd;
                    }
                    if (StringUtil.InSorted(normalName, ThoroughImpliedEndTags)) {
                        options |= ThoroughImpliedEnd;
                    }
                    if (StringUtil.InSorted(normalName, SelectScopeMemberTags)) {
                        options |= SelectScopeMember;
                    }
                    if (StringUtil.InSorted(normalName, ScopeTags)) {
                        options |= Scope;
                    }
                    if (StringUtil.InSorted(normalName, ListScopeTags)) {
                        options |= ListScope;
                    }
                    if (StringUtil.InSorted(normalName, ButtonScopeTags)) {
                        options |= ButtonScope;
                    }
                    if (StringUtil.InSorted(normalName, TableScopeTags)) {
                        options |= TableScope;
                    }
                    if (StringUtil.InSorted(normalName, SpecialTags)) {
                        options |= Special;
                    }
                    break;
                }

                case NamespaceMathml: {
                    if (StringUtil.InSorted(normalName, MathScopeTags)) {
                        options |= Scope | Special;
                    }
                    break;
                }

                case NamespaceSvg: {
                    if (StringUtil.InSorted(normalName, SvgScopeTags)) {
                        options |= Scope | Special;
                    }
                    break;
                }
            }
            return options;
        }
//\endcond
    }
//\endcond
}
