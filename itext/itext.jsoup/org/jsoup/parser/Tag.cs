/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using Org.Jsoup.Helper;
using Org.Jsoup.Internal;

namespace Org.Jsoup.Parser {
    /// <summary>A Tag represents an Element's name and configured options, common throughout the Document.</summary>
    /// <remarks>
    /// A Tag represents an Element's name and configured options, common throughout the Document. Options may affect the parse
    /// and output.
    /// </remarks>
    /// <seealso cref="TagSet"/>
    /// <seealso cref="Parser.TagSet(TagSet)"></seealso>
    public class Tag
#if !NETSTANDARD2_0
 : ICloneable
#endif
 {
        /// <summary>Tag option: the tag is known (specifically defined).</summary>
        /// <remarks>
        /// Tag option: the tag is known (specifically defined). This impacts if options may need to be inferred (when not
        /// known) in, e.g., the pretty-printer. Set when a tag is added to a TagSet, or when settings are set().
        /// </remarks>
        public static int Known = 1;

        /// <summary>
        /// Tag option: the tag is a void tag (e.g.,
        /// <c>&lt;img&gt;</c>
        /// ), that can contain no children, and in HTML does not require closing.
        /// </summary>
        public static int Void = 1 << 1;

        /// <summary>
        /// Tag option: the tag is a block tag (e.g.,
        /// <c>&lt;div&gt;</c>
        /// ,
        /// <c>&lt;p&gt;</c>
        /// ).
        /// </summary>
        /// <remarks>
        /// Tag option: the tag is a block tag (e.g.,
        /// <c>&lt;div&gt;</c>
        /// ,
        /// <c>&lt;p&gt;</c>
        /// ). Causes the element to be indented when pretty-printing. If not a block, it is inline.
        /// </remarks>
        public static int Block = 1 << 2;

        /// <summary>Tag option: pretty-print hint for block tags whose inline children should stay inline.</summary>
        /// <remarks>Tag option: pretty-print hint for block tags whose inline children should stay inline. (Must also set Block.)
        ///     </remarks>
        public static int InlineContainer = 1 << 3;

        /// <summary>
        /// Tag option: the tag can self-close (e.g.,
        /// <c>&lt;foo /&gt;</c>
        /// ).
        /// </summary>
        public static int SelfClose = 1 << 4;

        /// <summary>Tag option: the tag has been seen self-closing in this parse.</summary>
        public static int SeenSelfClose = 1 << 5;

        /// <summary>
        /// Tag option: the tag preserves whitespace (e.g.,
        /// <c>&lt;pre&gt;</c>
        /// ).
        /// </summary>
        public static int PreserveWhitespace = 1 << 6;

        /// <summary>
        /// Tag option: the tag is an RCDATA element that can have text and character references (e.g.,
        /// <c>&lt;title&gt;</c>
        /// ,
        /// <c>&lt;textarea&gt;</c>
        /// ).
        /// </summary>
        public static int RcData = 1 << 7;

        /// <summary>
        /// Tag option: the tag is a Data element that can have text but not character references (e.g.,
        /// <c>&lt;style&gt;</c>
        /// ,
        /// <c>&lt;script&gt;</c>
        /// ).
        /// </summary>
        public static int Data = 1 << 8;

        /// <summary>
        /// Tag option: the tag's value will be included when submitting a form (e.g.,
        /// <c>&lt;input&gt;</c>
        /// ).
        /// </summary>
        public static int FormSubmittable = 1 << 9;

        /// <summary>
        /// Tag option: readable text boundary for
        /// <c>Element.text()</c>
        /// , used for controls, widgets, and embedded objects.
        /// </summary>
        public static int TextBoundary = 1 << 10;

//\cond DO_NOT_DOCUMENT
        internal String @namespace;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal String tagName;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal String normalName;
//\endcond

//\cond DO_NOT_DOCUMENT
        // always the lower case version of this tag, regardless of case preservation mode
        internal int options = 0;
//\endcond

        private int parserOptions = 0;

        // internal tree-builder options; see HtmlTagOptions
        /// <summary>Create a new Tag, with the given name and namespace.</summary>
        /// <remarks>
        /// Create a new Tag, with the given name and namespace.
        /// <para />The tag is not implicitly added to any TagSet.
        /// </remarks>
        /// <param name="tagName">the name of the tag. Case-sensitive.</param>
        /// <param name="namespace">the namespace for the tag.</param>
        /// <seealso cref="TagSet.ValueOf(System.String, System.String)"/>
        /// <since>1.20.1</since>
        public Tag(String tagName, String @namespace)
            : this(tagName, ParseSettings.NormalName(tagName), @namespace) {
        }

        /// <summary>Create a new Tag, with the given name, in the HTML namespace.</summary>
        /// <remarks>
        /// Create a new Tag, with the given name, in the HTML namespace.
        /// <para />The tag is not implicitly added to any TagSet.
        /// </remarks>
        /// <param name="tagName">the name of the tag. Case-sensitive.</param>
        /// <seealso cref="TagSet.ValueOf(System.String, System.String)"/>
        /// <since>1.20.1</since>
        public Tag(String tagName)
            : this(tagName, ParseSettings.NormalName(tagName), Org.Jsoup.Parser.Parser.NamespaceHtml) {
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Path for TagSet defaults, no options set; normal name is already LC.</summary>
        internal Tag(String tagName, String normalName, String @namespace) {
            this.tagName = tagName;
            this.normalName = normalName;
            this.@namespace = @namespace;
            SetParserOptions();
        }
//\endcond

        /// <summary>Get this tag's name.</summary>
        /// <returns>the tag's name</returns>
        public virtual String GetName() {
            return tagName;
        }

        /// <summary>Get this tag's name.</summary>
        /// <returns>the tag's name</returns>
        public virtual String Name() {
            return tagName;
        }

        /// <summary>Change the tag's name.</summary>
        /// <remarks>Change the tag's name. As Tags are reused throughout a Document, this will change the name for all uses of this tag.
        ///     </remarks>
        /// <param name="tagName">the new name of the tag. Case-sensitive.</param>
        /// <returns>this tag</returns>
        /// <since>1.20.1</since>
        public virtual Org.Jsoup.Parser.Tag Name(String tagName) {
            if (Is(RcData) || Is(Data)) {
                ValidateTextTagName(tagName);
            }
            this.tagName = tagName;
            this.normalName = ParseSettings.NormalName(tagName);
            SetParserOptions();
            return this;
        }

        /// <summary>Get this tag's prefix, if it has one; else the empty string.</summary>
        /// <remarks>
        /// Get this tag's prefix, if it has one; else the empty string.
        /// <para />For example,
        /// <c>&lt;book:title&gt;</c>
        /// has prefix
        /// <c>book</c>
        /// , and tag name
        /// <c>book:title</c>.
        /// </remarks>
        /// <returns>the tag's prefix</returns>
        /// <since>1.20.1</since>
        public virtual String Prefix() {
            int pos = tagName.IndexOf(':');
            if (pos == -1) {
                return "";
            }
            else {
                return iText.Sharpen.Runtime.JavaString.SubString(tagName, 0, pos);
            }
        }

        /// <summary>Get this tag's local name.</summary>
        /// <remarks>
        /// Get this tag's local name. The local name is the name without the prefix (if any).
        /// <para />For exmaple,
        /// <c>&lt;book:title&gt;</c>
        /// has local name
        /// <c>title</c>
        /// , and tag name
        /// <c>book:title</c>.
        /// </remarks>
        /// <returns>the tag's local name</returns>
        /// <since>1.20.1</since>
        public virtual String LocalName() {
            int pos = tagName.IndexOf(':');
            if (pos == -1) {
                return tagName;
            }
            else {
                return iText.Sharpen.Runtime.JavaString.SubString(tagName, pos + 1);
            }
        }

        /// <summary>Get this tag's normalized (lowercased) name.</summary>
        /// <returns>the tag's normal name.</returns>
        public virtual String NormalName() {
            return normalName;
        }

        /// <summary>Get this tag's namespace.</summary>
        /// <returns>the tag's namespace</returns>
        public virtual String Namespace() {
            return @namespace;
        }

        /// <summary>Set the tag's namespace.</summary>
        /// <remarks>Set the tag's namespace. As Tags are reused throughout a Document, this will change the namespace for all uses of this tag.
        ///     </remarks>
        /// <param name="namespace">the new namespace of the tag.</param>
        /// <returns>this tag</returns>
        /// <since>1.20.1</since>
        public virtual Org.Jsoup.Parser.Tag Namespace(String @namespace) {
            this.@namespace = @namespace;
            SetParserOptions();
            return this;
        }

        /// <summary>Set an option on this tag.</summary>
        /// <remarks>
        /// Set an option on this tag.
        /// <para />Once a tag has a setting applied, it will be considered a known tag.
        /// </remarks>
        /// <param name="option">the option to set</param>
        /// <returns>this tag</returns>
        /// <since>1.20.1</since>
        public virtual Org.Jsoup.Parser.Tag Set(int option) {
            if ((option & (RcData | Data)) != 0) {
                ValidateTextTagName(tagName);
            }
            options |= option;
            options |= Org.Jsoup.Parser.Tag.Known;
            // considered known if touched
            return this;
        }

        /// <summary>Ensures a text-mode tag has an unambiguous tokenizer end tag.</summary>
        private static void ValidateTextTagName(String name) {
            bool valid = !String.IsNullOrEmpty(name) && StringUtil.IsAsciiLetter(name[0]);
            for (int i = 0; valid && i < name.Length; i++) {
                char c = name[i];
                valid = c != '<' && c != '>' && c != '/' && c != '\0' && c != '\uFFFD' && !StringUtil.IsWhitespace(c);
            }
            Validate.IsTrue(valid, "Data and RcData tag names must start with an ASCII letter and contain no whitespace, '<', '>', '/', null, or replacement characters"
                );
        }

        /// <summary>Test if an option is set on this tag.</summary>
        /// <param name="option">the option to test</param>
        /// <returns>true if the option is set</returns>
        /// <since>1.20.1</since>
        public virtual bool Is(int option) {
            return (options & option) != 0;
        }

        /// <summary>Clear (unset) an option from this tag.</summary>
        /// <param name="option">the option to clear</param>
        /// <returns>this tag</returns>
        /// <since>1.20.1</since>
        public virtual Org.Jsoup.Parser.Tag Clear(int option) {
            options &= ~option;
            // considered known if touched, unless explicitly clearing known
            if (option != Org.Jsoup.Parser.Tag.Known) {
                options |= Org.Jsoup.Parser.Tag.Known;
            }
            return this;
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Set the cached parser options from the current name and namespace.</summary>
        internal virtual void SetParserOptions() {
            parserOptions = HtmlTagOptions.OptionsFor(normalName, @namespace);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Test if this tag has the given parser option.</summary>
        internal virtual bool HasParserOption(int option) {
            return (parserOptions & option) != 0;
        }
//\endcond

        /// <summary>Get a Tag by name.</summary>
        /// <remarks>
        /// Get a Tag by name. If not previously defined (unknown), returns a new generic tag, that can do anything.
        /// <para />
        /// Pre-defined tags (p, div etc) will be ==, but unknown tags are not registered and will only .equals().
        /// 
        /// </remarks>
        /// <param name="tagName">Name of tag, e.g. "p". Case-insensitive.</param>
        /// <param name="namespace">the namespace for the tag.</param>
        /// <param name="settings">used to control tag name sensitivity</param>
        /// <seealso cref="TagSet"/>
        /// <returns>The tag, either defined or new generic.</returns>
        public static Org.Jsoup.Parser.Tag ValueOf(String tagName, String @namespace, ParseSettings settings) {
            return TagSet.Html().ValueOf(tagName, null, @namespace, settings.PreserveTagCase());
        }

        /// <summary>Get a Tag by name.</summary>
        /// <remarks>
        /// Get a Tag by name. If not previously defined (unknown), returns a new generic tag, that can do anything.
        /// <para />
        /// Pre-defined tags (P, DIV etc) will be ==, but unknown tags are not registered and will only .equals().
        /// 
        /// </remarks>
        /// <param name="tagName">Name of tag, e.g. "p". <b>Case sensitive</b>.</param>
        /// <returns>The tag, either defined or new generic.</returns>
        /// <seealso cref="ValueOf(System.String, System.String, ParseSettings)"/>
        public static Org.Jsoup.Parser.Tag ValueOf(String tagName) {
            return ValueOf(tagName, Org.Jsoup.Parser.Parser.NamespaceHtml, ParseSettings.preserveCase);
        }

        /// <summary>Get a Tag by name.</summary>
        /// <remarks>
        /// Get a Tag by name. If not previously defined (unknown), returns a new generic tag, that can do anything.
        /// <para />
        /// Pre-defined tags (P, DIV etc) will be ==, but unknown tags are not registered and will only .equals().
        /// 
        /// </remarks>
        /// <param name="tagName">Name of tag, e.g. "p". <b>Case sensitive</b>.</param>
        /// <param name="settings">used to control tag name sensitivity</param>
        /// <returns>The tag, either defined or new generic.</returns>
        /// <seealso cref="ValueOf(System.String, System.String, ParseSettings)"/>
        public static Org.Jsoup.Parser.Tag ValueOf(String tagName, ParseSettings settings) {
            return ValueOf(tagName, Org.Jsoup.Parser.Parser.NamespaceHtml, settings);
        }

        /// <summary>Gets if this is a block tag.</summary>
        /// <returns>if block tag</returns>
        public virtual bool IsBlock() {
            return (options & Block) != 0;
        }

        /// <summary>Get if this is an InlineContainer tag.</summary>
        /// <returns>true if this tag has the InlineContainer pretty-print hint.</returns>
        [System.ObsoleteAttribute(@"internal pretty-printing flag; use IsInline() or IsBlock() to check layout intent. Will be removed in jsoup 1.24.1."
            )]
        public virtual bool FormatAsBlock() {
            return (options & InlineContainer) != 0;
        }

        /// <summary>Gets if this tag is an inline tag.</summary>
        /// <remarks>Gets if this tag is an inline tag. Just the opposite of isBlock.</remarks>
        /// <returns>if this tag is an inline tag.</returns>
        public virtual bool IsInline() {
            return (options & Block) == 0;
        }

        /// <summary>Get if this is void (aka empty) tag.</summary>
        /// <returns>true if this is a void tag</returns>
        public virtual bool IsEmpty() {
            return (options & Void) != 0;
        }

        /// <summary>Get if this tag is self-closing.</summary>
        /// <returns>if this tag should be output as self-closing.</returns>
        public virtual bool IsSelfClosing() {
            return (options & SelfClose) != 0 || (options & Void) != 0;
        }

        /// <summary>Get if this is a pre-defined tag in the TagSet, or was auto created on parsing.</summary>
        /// <returns>if a known tag</returns>
        public virtual bool IsKnownTag() {
            return (options & Known) != 0;
        }

        /// <summary>Check if this tag name is a known HTML tag.</summary>
        /// <param name="tagName">name of tag</param>
        /// <returns>if known HTML tag</returns>
        public static bool IsKnownTag(String tagName) {
            return TagSet.HtmlTagSet.Get(tagName, Org.Jsoup.Parser.Parser.NamespaceHtml) != null;
        }

        /// <summary>Get if this tag should preserve whitespace within child text nodes.</summary>
        /// <returns>if preserve whitespace</returns>
        public virtual bool IsPreserveWhitespace() {
            return (options & PreserveWhitespace) != 0;
        }

        /// <summary>Get if this tag represents an element that should be submitted with a form.</summary>
        /// <remarks>Get if this tag represents an element that should be submitted with a form. E.g. input, option</remarks>
        /// <returns>if submittable with a form</returns>
        public virtual bool IsFormSubmittable() {
            return (options & FormSubmittable) != 0;
        }

//\cond DO_NOT_DOCUMENT
        internal virtual void SetSeenSelfClose() {
            options |= Org.Jsoup.Parser.Tag.SeenSelfClose;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        // does not change known status
        /// <summary>If this Tag uses a specific text TokeniserState for its content, returns that; otherwise null.</summary>
        internal virtual TokeniserState TextState() {
            if (Is(RcData)) {
                return TokeniserState.Rcdata;
            }
            if (Is(Data)) {
                return TokeniserState.Rawtext;
            }
            else {
                return null;
            }
        }
//\endcond

        public override bool Equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o is Org.Jsoup.Parser.Tag)) {
                return false;
            }
            Org.Jsoup.Parser.Tag tag = (Org.Jsoup.Parser.Tag)o;
            return iText.Sharpen.Runtime.JavaObjects.Equals(tagName, tag.tagName) && iText.Sharpen.Runtime.JavaObjects.Equals
                (@namespace, tag.@namespace) && iText.Sharpen.Runtime.JavaObjects.Equals(normalName, tag.normalName) &&
                 options == tag.options;
        }

        /// <summary>Hashcode of this Tag, consisting of the tag name and namespace.</summary>
        public override int GetHashCode() {
            return iText.Sharpen.Runtime.JavaObjects.Hash(tagName, @namespace);
        }

        // options not included so that mutations do not prevent use as a key
        public override String ToString() {
            return tagName;
        }

        protected internal virtual Org.Jsoup.Parser.Tag Clone() {
            return (Org.Jsoup.Parser.Tag)MemberwiseClone();
        }


#if !NETSTANDARD2_0
        object System.ICloneable.Clone() {
            return Clone();
        }
#endif
    }
}
