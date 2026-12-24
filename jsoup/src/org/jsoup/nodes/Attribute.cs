/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Text;
using Org.Jsoup.Helper;
using Org.Jsoup.Internal;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Nodes {
    /// <summary>A single key + value attribute.</summary>
    /// <remarks>A single key + value attribute. (Only used for presentation.)</remarks>
    public class Attribute
#if !NETSTANDARD2_0
 : ICloneable
#endif
 {
        private static readonly String[] booleanAttributes = new String[] { "allowfullscreen", "async", "autofocus"
            , "checked", "compact", "declare", "default", "defer", "disabled", "formnovalidate", "hidden", "inert"
            , "ismap", "itemscope", "multiple", "muted", "nohref", "noresize", "noshade", "novalidate", "nowrap", 
            "open", "readonly", "required", "reversed", "seamless", "selected", "sortable", "truespeed", "typemustmatch"
             };

        private String key;

        private String val;

//\cond DO_NOT_DOCUMENT
        internal Org.Jsoup.Nodes.Attributes parent;
//\endcond

        // used to update the holding Attributes when the key / value is changed via this interface
        /// <summary>Create a new attribute from unencoded (raw) key and value.</summary>
        /// <param name="key">attribute key; case is preserved.</param>
        /// <param name="value">attribute value (may be null)</param>
        /// <seealso cref="CreateFromEncoded(System.String, System.String)"/>
        public Attribute(String key, String value)
            : this(key, value, null) {
        }

        /// <summary>Create a new attribute from unencoded (raw) key and value.</summary>
        /// <param name="key">attribute key; case is preserved.</param>
        /// <param name="val">attribute value (may be null)</param>
        /// <param name="parent">the containing Attributes (this Attribute is not automatically added to said Attributes)
        ///     </param>
        /// <seealso cref="CreateFromEncoded(System.String, System.String)"/>
        public Attribute(String key, String val, Org.Jsoup.Nodes.Attributes parent) {
            Validate.NotNull(key);
            key = iText.Sharpen.Runtime.JavaString.Trim(key);
            Validate.NotEmpty((String)key);
            // trimming could potentially make empty, so validate here
            this.key = key;
            this.val = val;
            this.parent = parent;
        }

        /// <summary>Get the attribute's key (aka name).</summary>
        /// <returns>the attribute key</returns>
        public virtual String Key {
            get {
                return key;
            }
        }

        /// <summary>Set the attribute key; case is preserved.</summary>
        /// <param name="key">the new key; must not be null</param>
        public virtual void SetKey(String key) {
            Validate.NotNull(key);
            key = iText.Sharpen.Runtime.JavaString.Trim(key);
            Validate.NotEmpty((String)key);
            // trimming could potentially make empty, so validate here
            if (parent != null) {
                int i = parent.IndexOfKey(this.key);
                if (i != Org.Jsoup.Nodes.Attributes.NotFound) {
                    parent.keys[i] = (String)key;
                }
            }
            // Source ranges are index-aligned in the parent, so a key update keeps the same range.
            this.key = key;
        }

        /// <summary>Get the attribute value.</summary>
        /// <remarks>Get the attribute value. Will return an empty string if the value is not set.</remarks>
        /// <returns>the attribute value</returns>
        public virtual String Value {
            get {
                return Org.Jsoup.Nodes.Attributes.CheckNotNull(val);
            }
        }

        /// <summary>Check if this Attribute has a value.</summary>
        /// <remarks>Check if this Attribute has a value. Set boolean attributes have no value.</remarks>
        /// <returns>if this is a boolean attribute / attribute without a value</returns>
        public virtual bool HasDeclaredValue() {
            return val != null;
        }

        /// <summary>Set the attribute value.</summary>
        /// <param name="val">the new attribute value; may be null (to set an enabled boolean attribute)</param>
        /// <returns>the previous value (if was null; an empty string)</returns>
        public virtual String SetValue(String val) {
            String oldVal = this.val;
            if (parent != null) {
                int i = parent.IndexOfKey(this.key);
                if (i != Org.Jsoup.Nodes.Attributes.NotFound) {
                    oldVal = parent.Get(this.key);
                    // trust the container more
                    parent.vals[i] = val;
                }
            }
            this.val = val;
            return Org.Jsoup.Nodes.Attributes.CheckNotNull(oldVal);
        }

        /// <summary>Get this attribute's key prefix, if it has one; else the empty string.</summary>
        /// <remarks>
        /// Get this attribute's key prefix, if it has one; else the empty string.
        /// <para />For example, the attribute
        /// <c>og:title</c>
        /// has prefix
        /// <c>og</c>
        /// , and local
        /// <c>title</c>.
        /// </remarks>
        /// <returns>the tag's prefix</returns>
        /// <since>1.20.1</since>
        public virtual String Prefix() {
            int pos = key.IndexOf(':');
            if (pos == -1) {
                return "";
            }
            else {
                return iText.Sharpen.Runtime.JavaString.SubString(key, 0, pos);
            }
        }

        /// <summary>Get this attribute's local name.</summary>
        /// <remarks>
        /// Get this attribute's local name. The local name is the name without the prefix (if any).
        /// <para />For example, the attribute key
        /// <c>og:title</c>
        /// has local name
        /// <c>title</c>.
        /// </remarks>
        /// <returns>the tag's local name</returns>
        /// <since>1.20.1</since>
        public virtual String LocalName() {
            int pos = key.IndexOf(':');
            if (pos == -1) {
                return key;
            }
            else {
                return iText.Sharpen.Runtime.JavaString.SubString(key, pos + 1);
            }
        }

        /// <summary>Get this attribute's namespace URI, if the attribute was prefixed with a defined namespace name.</summary>
        /// <remarks>
        /// Get this attribute's namespace URI, if the attribute was prefixed with a defined namespace name. Otherwise, returns
        /// the empty string. These will only be defined if using the XML parser.
        /// </remarks>
        /// <returns>the tag's namespace URI, or empty string if not defined</returns>
        /// <since>1.20.1</since>
        public virtual String Namespace() {
            // set as el.attributes.userData(SharedConstants.XmlnsAttr + prefix, ns)
            if (parent != null) {
                String ns = (String)parent.UserData(SharedConstants.XmlnsAttr + Prefix());
                if (ns != null) {
                    return ns;
                }
            }
            return "";
        }

        /// <summary>
        /// Get the HTML representation of this attribute; e.g.
        /// <c>href="index.html"</c>.
        /// </summary>
        /// <returns>HTML</returns>
        public virtual String Html() {
            StringBuilder sb = StringUtil.BorrowBuilder();
            Html(QuietAppendable.Wrap(sb), new Document.OutputSettings());
            return StringUtil.ReleaseBuilder(sb);
        }

        /// <summary>
        /// Get the source ranges (start to end positions) in the original input source from which this attribute's <b>name</b>
        /// and <b>value</b> were parsed.
        /// </summary>
        /// <remarks>
        /// Get the source ranges (start to end positions) in the original input source from which this attribute's <b>name</b>
        /// and <b>value</b> were parsed.
        /// <para />Position tracking must be enabled prior to parsing the content.
        /// </remarks>
        /// <returns>
        /// the ranges for the attribute's name and value, or
        /// <c>untracked</c>
        /// if the attribute does not exist or its range
        /// was not tracked.
        /// </returns>
        /// <seealso cref="Org.Jsoup.Parser.Parser.SetTrackPosition(bool)"/>
        /// <seealso cref="Attributes.SourceRange(System.String)"/>
        /// <seealso cref="Node.SourceRange()"/>
        /// <seealso cref="Element.EndSourceRange()"/>
        /// <since>1.17.1</since>
        public virtual Org.Jsoup.Nodes.Range.AttributeRange SourceRange() {
            if (parent == null) {
                return Org.Jsoup.Nodes.Range.AttributeRange.UntrackedAttr;
            }
            return parent.SourceRange(key);
        }

//\cond DO_NOT_DOCUMENT
        internal virtual void Html(QuietAppendable accum, Document.OutputSettings @out) {
            Html(key, val, accum, @out);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static void Html(String key, String val, QuietAppendable accum, Document.OutputSettings @out) {
            key = GetValidKey(key, @out.GetSyntax());
            HtmlNoValidate(key, val, accum, @out);
        }
//\endcond

        [System.ObsoleteAttribute(@"internal method; use Html(System.String, System.String, Org.Jsoup.Internal.QuietAppendable, OutputSettings) with Org.Jsoup.Internal.QuietAppendable.Wrap(System.Text.StringBuilder) instead. Will be removed in jsoup 1.24.1."
            )]
        protected internal virtual void Html(StringBuilder accum, Document.OutputSettings @out) {
            Html(key, val, accum, @out);
        }

        [System.ObsoleteAttribute(@"internal method; use Html(System.String, System.String, Org.Jsoup.Internal.QuietAppendable, OutputSettings) with Org.Jsoup.Internal.QuietAppendable.Wrap(System.Text.StringBuilder) instead. Will be removed in jsoup 1.24.1."
            )]
        protected internal static void Html(String key, String val, StringBuilder accum, Document.OutputSettings @out
            ) {
            Html(key, val, QuietAppendable.Wrap(accum), @out);
        }

//\cond DO_NOT_DOCUMENT
        internal static void HtmlNoValidate(String key, String val, QuietAppendable accum, Document.OutputSettings
             @out) {
            // structured like this so that Attributes can check we can write first, so it can add whitespace correctly
            accum.Append(key);
            if (!ShouldCollapseAttribute(key, val, @out)) {
                accum.Append("=\"");
                Entities.Escape(accum, Org.Jsoup.Nodes.Attributes.CheckNotNull(val), @out, Entities.ForAttribute);
                // preserves whitespace
                accum.Append('"');
            }
        }
//\endcond

        private static readonly System.Text.RegularExpressions.Regex xmlKeyReplace = iText.Sharpen.Runtime.Regex.StringUtil.RegexCompile
            ("[^-a-zA-Z0-9_:.]+");

        private static readonly System.Text.RegularExpressions.Regex htmlKeyReplace = iText.Sharpen.Runtime.Regex.StringUtil.RegexCompile
            ("[\\x00-\\x1f\\x7f-\\x9f \"'/=]+");

        /// <summary>Get a valid key for the output syntax.</summary>
        /// <remarks>
        /// Get a valid key for the output syntax. Invalid character runs are replaced with
        /// <c>_</c>
        /// , and XML keys with
        /// invalid starts are prefixed with
        /// <c>_</c>.
        /// </remarks>
        /// <param name="key">the input key</param>
        /// <param name="syntax">HTML or XML</param>
        /// <returns>a valid key for the output syntax</returns>
        public static String GetValidKey(String key, Document.OutputSettings.Syntax syntax) {
            if (String.IsNullOrEmpty(key)) {
                return "_";
            }
            if (syntax == Document.OutputSettings.Syntax.xml && !IsValidXmlKey(key)) {
                key = iText.Sharpen.Runtime.Regex.Matcher.Match(xmlKeyReplace, key).ReplaceAll("_");
                if (!IsValidXmlKeyStart(key[0])) {
                    key = StringUtil.Concat('_', key);
                }
            }
            else {
                if (syntax == Document.OutputSettings.Syntax.html && !IsValidHtmlKey(key)) {
                    key = iText.Sharpen.Runtime.Regex.Matcher.Match(htmlKeyReplace, key).ReplaceAll("_");
                }
            }
            return key;
        }

        // perf critical in html() so using manual scan vs regex:
        // note that we aren't using anything in supplemental space, so OK to iter charAt
        private static bool IsValidXmlKey(String key) {
            // =~ [a-zA-Z_:][-a-zA-Z0-9_:.]*
            int length = key.Length;
            if (length == 0) {
                return false;
            }
            char c = key[0];
            if (!IsValidXmlKeyStart(c)) {
                return false;
            }
            for (int i = 1; i < length; i++) {
                c = key[i];
                if (!((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '-' || c == '_' ||
                     c == ':' || c == '.')) {
                    return false;
                }
            }
            return true;
        }

        /// <summary>Check that the character can start an XML name</summary>
        private static bool IsValidXmlKeyStart(char c) {
            return (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || c == '_' || c == ':';
        }

        private static bool IsValidHtmlKey(String key) {
            // =~ [\x00-\x1f\x7f-\x9f "'/=]+
            int length = key.Length;
            if (length == 0) {
                return false;
            }
            for (int i = 0; i < length; i++) {
                char c = key[i];
                if ((c <= 0x1f) || (c >= 0x7f && c <= 0x9f) || c == ' ' || c == '"' || c == '\'' || c == '/' || c == '=') {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Get the string representation of this attribute, implemented as
        /// <see cref="Html()"/>.
        /// </summary>
        /// <returns>string</returns>
        public override String ToString() {
            return Html();
        }

        /// <summary>Create a new Attribute from an unencoded key and a HTML attribute encoded value.</summary>
        /// <param name="unencodedKey">assumes the key is not encoded, as can be only run of simple \w chars.</param>
        /// <param name="encodedValue">HTML attribute encoded value</param>
        /// <returns>attribute</returns>
        public static Org.Jsoup.Nodes.Attribute CreateFromEncoded(String unencodedKey, String encodedValue) {
            String value = Entities.Unescape(encodedValue, true);
            return new Org.Jsoup.Nodes.Attribute(unencodedKey, value, null);
        }

        // parent will get set when Put
        protected internal virtual bool IsDataAttribute() {
            return IsDataAttribute(key);
        }

        protected internal static bool IsDataAttribute(String key) {
            return key.StartsWith(Org.Jsoup.Nodes.Attributes.dataPrefix, System.StringComparison.Ordinal) && key.Length
                 > Org.Jsoup.Nodes.Attributes.dataPrefix.Length;
        }

        /// <summary>Collapsible if it's a boolean attribute and value is empty or same as name</summary>
        /// <param name="out">output settings</param>
        /// <returns>Returns whether collapsible or not</returns>
        [System.ObsoleteAttribute(@"internal method; use ShouldCollapseAttribute(System.String, System.String, OutputSettings) instead. Will be removed in jsoup 1.24.1."
            )]
        protected internal bool ShouldCollapseAttribute(Document.OutputSettings @out) {
            return ShouldCollapseAttribute(key, val, @out);
        }

        // collapse unknown foo=null, known checked=null, checked="", checked=checked; write out others
        protected internal static bool ShouldCollapseAttribute(String key, String val, Document.OutputSettings @out
            ) {
            return (@out.GetSyntax() == Document.OutputSettings.Syntax.html && (val == null || (String.IsNullOrEmpty(val
                ) || iText.Sharpen.Runtime.JavaString.EqualsIgnoreCase(val, key)) && Org.Jsoup.Nodes.Attribute.IsBooleanAttribute
                (key)));
        }

        /// <summary>Checks if this attribute name is defined as a boolean attribute in HTML5</summary>
        public static bool IsBooleanAttribute(String key) {
            return JavaArrays.BinarySearch(booleanAttributes, Normalizer.LowerCase(key)) >= 0;
        }

        public override bool Equals(Object o) {
            // note parent not considered
            if (this == o) {
                return true;
            }
            if (o == null || GetType() != o.GetType()) {
                return false;
            }
            Org.Jsoup.Nodes.Attribute attribute = (Org.Jsoup.Nodes.Attribute)o;
            return iText.Sharpen.Runtime.JavaObjects.Equals(key, attribute.key) && iText.Sharpen.Runtime.JavaObjects.Equals
                (val, attribute.val);
        }

        public override int GetHashCode() {
            // note parent not considered
            return iText.Sharpen.Runtime.JavaObjects.Hash(key, val);
        }

        public virtual Org.Jsoup.Nodes.Attribute Clone() {
            return (Org.Jsoup.Nodes.Attribute)MemberwiseClone();
        }


        /// <summary>This attribute as a map entry, which java.util.Map.Entry is in C#.</summary>
        public static implicit operator System.Collections.Generic.KeyValuePair<String, String>(
            Org.Jsoup.Nodes.Attribute attribute) {
            return new System.Collections.Generic.KeyValuePair<String, String>(attribute.Key, attribute.Value);
        }


#if !NETSTANDARD2_0
        object System.ICloneable.Clone() {
            return Clone();
        }
#endif
    }
}
