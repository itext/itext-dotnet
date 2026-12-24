/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using Org.Jsoup.Helper;
using Org.Jsoup.Internal;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Parser {
    /// <summary>
    /// A TagSet controls the
    /// <see cref="Tag"/>
    /// configuration for a Document's parse, and its serialization.
    /// </summary>
    /// <remarks>
    /// A TagSet controls the
    /// <see cref="Tag"/>
    /// configuration for a Document's parse, and its serialization. It contains the initial
    /// defaults, and after the parse, any additionally discovered tags.
    /// </remarks>
    /// <seealso cref="Parser.TagSet(TagSet)"/>
    /// <since>1.20.1</since>
    public class TagSet {
//\cond DO_NOT_DOCUMENT
        internal static readonly Org.Jsoup.Parser.TagSet HtmlTagSet = InitHtmlDefault();
//\endcond

        private readonly IDictionary<String, IDictionary<String, Org.Jsoup.Parser.Tag>> tags = new JavaDictionary<
            String, IDictionary<String, Org.Jsoup.Parser.Tag>>();

        // namespace -> tag name -> Tag
        private readonly Org.Jsoup.Parser.TagSet source;

        // internal fallback for lazy tag copies
        private List<Action<Org.Jsoup.Parser.Tag>> customizers;

        // optional onNewTag tag customizer
        /// <summary>Returns a mutable copy of the default HTML tag set.</summary>
        public static Org.Jsoup.Parser.TagSet Html() {
            return new Org.Jsoup.Parser.TagSet(HtmlTagSet, null);
        }

        private TagSet(Org.Jsoup.Parser.TagSet source, List<Action<Org.Jsoup.Parser.Tag>> customizers) {
            this.source = source;
            this.customizers = customizers;
        }

        public TagSet()
            : this(null, null) {
        }

        /// <summary>Creates a new TagSet by copying the current tags and customizers from the provided source TagSet.
        ///     </summary>
        /// <remarks>
        /// Creates a new TagSet by copying the current tags and customizers from the provided source TagSet. Changes made to
        /// one TagSet will not affect the other.
        /// </remarks>
        /// <param name="template">the TagSet to copy</param>
        public TagSet(Org.Jsoup.Parser.TagSet template)
            : this(template.source, CopyCustomizers(template)) {
            // copy tags eagerly; any lazy pull-through should come only from the root source (which would be the HTML defaults), not the template itself.
            // that way the template tagset is not mutated when we do read through
            if (iText.Sharpen.Runtime.JavaMap.IsEmpty(template.tags)) {
                return;
            }
            foreach (KeyValuePair<String, IDictionary<String, Org.Jsoup.Parser.Tag>> namespaceEntry in template.tags) {
                IDictionary<String, Org.Jsoup.Parser.Tag> nsTags = new JavaDictionary<String, Org.Jsoup.Parser.Tag>(namespaceEntry
                    .Value.Count);
                foreach (KeyValuePair<String, Org.Jsoup.Parser.Tag> tagEntry in namespaceEntry.Value) {
                    iText.Sharpen.Runtime.JavaMap.Put(nsTags, tagEntry.Key, tagEntry.Value.Clone());
                }
                iText.Sharpen.Runtime.JavaMap.Put(tags, namespaceEntry.Key, nsTags);
            }
        }

        private static List<Action<Org.Jsoup.Parser.Tag>> CopyCustomizers(Org.Jsoup.Parser.TagSet @base) {
            if (@base.customizers == null) {
                return null;
            }
            return new List<Action<Org.Jsoup.Parser.Tag>>(@base.customizers);
        }

        /// <summary>Insert a tag into this TagSet.</summary>
        /// <remarks>
        /// Insert a tag into this TagSet. If the tag already exists, it is replaced.
        /// <para />Tags explicitly added like this are considered to be known tags (vs those that are dynamically created via
        /// .valueOf() if not already in the set.
        /// </remarks>
        /// <param name="tag">the tag to add</param>
        /// <returns>this TagSet</returns>
        public virtual Org.Jsoup.Parser.TagSet Add(Org.Jsoup.Parser.Tag tag) {
            tag.Set(Org.Jsoup.Parser.Tag.Known);
            DoAdd(tag);
            return this;
        }

        /// <summary>Adds the tag, but does not set defined.</summary>
        /// <remarks>Adds the tag, but does not set defined. Used in .valueOf</remarks>
        private void DoAdd(Org.Jsoup.Parser.Tag tag) {
            if (customizers != null) {
                foreach (Action<Org.Jsoup.Parser.Tag> customizer in customizers) {
                    customizer(tag);
                }
            }
            tag.SetParserOptions();
            iText.Sharpen.Runtime.JavaMap.Put(iText.Sharpen.Runtime.JavaMap.ComputeIfAbsent(tags, tag.@namespace, (ns) =>
                 new JavaDictionary<String, Org.Jsoup.Parser.Tag>()), tag.tagName, tag);
        }

        /// <summary>Get an existing Tag from this TagSet by tagName and namespace.</summary>
        /// <remarks>
        /// Get an existing Tag from this TagSet by tagName and namespace. The tag name is not normalized, to support mixed
        /// instances.
        /// </remarks>
        /// <param name="tagName">the case-sensitive tag name</param>
        /// <param name="namespace">the namespace</param>
        /// <returns>the tag, or null if not found</returns>
        public virtual Org.Jsoup.Parser.Tag Get(String tagName, String @namespace) {
            Validate.NotNull(tagName);
            Validate.NotNull(@namespace);
            // get from our tags
            IDictionary<String, Org.Jsoup.Parser.Tag> nsTags = iText.Sharpen.Runtime.JavaMap.Get(tags, @namespace);
            if (nsTags != null) {
                Org.Jsoup.Parser.Tag tag = iText.Sharpen.Runtime.JavaMap.Get(nsTags, tagName);
                if (tag != null) {
                    return tag;
                }
            }
            // not found; clone on demand from source if exists
            if (source != null) {
                Org.Jsoup.Parser.Tag tag = source.Get(tagName, @namespace);
                if (tag != null) {
                    Org.Jsoup.Parser.Tag copy = tag.Clone();
                    DoAdd(copy);
                    return copy;
                }
            }
            return null;
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Tag.valueOf with the normalName via the token.normalName, to save redundant lower-casing passes.</summary>
        /// <remarks>
        /// Tag.valueOf with the normalName via the token.normalName, to save redundant lower-casing passes.
        /// Provide a null normalName unless we already have one; will be normalized if required from tagName.
        /// </remarks>
        internal virtual Org.Jsoup.Parser.Tag ValueOf(String tagName, String normalName, String @namespace, bool preserveTagCase
            ) {
            Validate.NotNull(tagName);
            Validate.NotNull(@namespace);
            if (normalName == null) {
                tagName = iText.Sharpen.Runtime.JavaString.Trim(tagName);
            }
            // public API input; tokenizer names are already delimited
            Validate.NotEmpty((String)tagName);
            Org.Jsoup.Parser.Tag tag = Get(tagName, @namespace);
            if (tag != null) {
                return tag;
            }
            // not found by tagName, try by normal
            if (normalName == null) {
                normalName = (String)ParseSettings.NormalName(tagName);
            }
            tagName = preserveTagCase ? tagName : normalName;
            tag = (Org.Jsoup.Parser.Tag)Get((String)normalName, @namespace);
            if (tag != null) {
                if (preserveTagCase && !tagName.Equals(normalName)) {
                    tag = tag.Clone();
                    // copy so that the name update doesn't reset all instances
                    tag.tagName = tagName;
                    DoAdd(tag);
                }
                return tag;
            }
            // not defined: return a new one
            tag = new Org.Jsoup.Parser.Tag(tagName, normalName, @namespace);
            DoAdd(tag);
            return tag;
        }
//\endcond

        /// <summary>Get a Tag by name from this TagSet.</summary>
        /// <remarks>
        /// Get a Tag by name from this TagSet. If not previously defined (unknown), returns a new tag.
        /// <para />New tags will be added to this TagSet.
        /// </remarks>
        /// <param name="tagName">Name of tag, e.g. "p".</param>
        /// <param name="namespace">the namespace for the tag.</param>
        /// <param name="settings">used to control tag name sensitivity</param>
        /// <returns>The tag, either defined or new generic.</returns>
        public virtual Org.Jsoup.Parser.Tag ValueOf(String tagName, String @namespace, ParseSettings settings) {
            return ValueOf(tagName, null, @namespace, settings.PreserveTagCase());
        }

        /// <summary>Get a Tag by name from this TagSet.</summary>
        /// <remarks>
        /// Get a Tag by name from this TagSet. If not previously defined (unknown), returns a new tag.
        /// <para />New tags will be added to this TagSet.
        /// </remarks>
        /// <param name="tagName">Name of tag, e.g. "p". <b>Case-sensitive</b>.</param>
        /// <param name="namespace">the namespace for the tag.</param>
        /// <returns>The tag, either defined or new generic.</returns>
        /// <seealso cref="ValueOf(System.String, System.String, ParseSettings)"/>
        public virtual Org.Jsoup.Parser.Tag ValueOf(String tagName, String @namespace) {
            return ValueOf(tagName, @namespace, ParseSettings.preserveCase);
        }

        /// <summary>
        /// Register a callback to customize each
        /// <see cref="Tag"/>
        /// as it's added to this TagSet.
        /// </summary>
        /// <remarks>
        /// Register a callback to customize each
        /// <see cref="Tag"/>
        /// as it's added to this TagSet.
        /// <para />Customizers are invoked once per Tag, when they are added (explicitly or via the valueOf methods).
        /// <para />For example, to allow all unknown tags to be self-closing during when parsing as HTML:
        /// <pre><c>
        /// Parser parser = Parser.htmlParser();
        /// parser.tagSet().onNewTag(tag -&gt; {
        /// if (!tag.isKnownTag())
        /// tag.set(Tag.SelfClose);
        /// });
        /// Document doc = Jsoup.parse(html, parser);
        /// </c></pre>
        /// </remarks>
        /// <param name="customizer">
        /// a
        /// <c>Consumer&lt;Tag&gt;</c>
        /// that will be called for each newly added or cloned Tag; callers can
        /// inspect and modify the Tag's state (e.g. set options)
        /// </param>
        /// <returns>this TagSet, to allow method chaining</returns>
        /// <since>1.21.0</since>
        public virtual Org.Jsoup.Parser.TagSet OnNewTag(Action<Org.Jsoup.Parser.Tag> customizer) {
            Validate.NotNull(customizer);
            if (customizers == null) {
                customizers = (List<Action<Org.Jsoup.Parser.Tag>>)new List<Action<Org.Jsoup.Parser.Tag>>();
            }
            iText.Sharpen.Runtime.JavaList.Add(customizers, customizer);
            return this;
        }

        public override bool Equals(Object o) {
            if (!(o is Org.Jsoup.Parser.TagSet)) {
                return false;
            }
            Org.Jsoup.Parser.TagSet tagSet = (Org.Jsoup.Parser.TagSet)o;
            return iText.Sharpen.Runtime.JavaObjects.Equals(tags, tagSet.tags);
        }

        public override int GetHashCode() {
            return iText.Sharpen.Runtime.JavaObjects.HashCode(tags);
        }

//\cond DO_NOT_DOCUMENT
        // Default HTML initialization
        /// <summary>Initialize the default HTML tag set.</summary>
        internal static Org.Jsoup.Parser.TagSet InitHtmlDefault() {
            String[] blockTags = new String[] { "html", "head", "body", "frameset", "script", "noscript", "style", "meta"
                , "link", "title", "frame", "noframes", "section", "nav", "aside", "hgroup", "header", "footer", "p", 
                "h1", "h2", "h3", "h4", "h5", "h6", "dialog", "search", "ul", "ol", "pre", "div", "blockquote", "hr", 
                "address", "figure", "figcaption", "form", "fieldset", "dl", "dt", "dd", "li", "table", "caption", "thead"
                , "tfoot", "tbody", "colgroup", "col", "tr", "th", "td", "details", "menu", "plaintext", "template", "article"
                , "main", "center", "dir", "applet", "marquee", "listing", 
                        // deprecated but still known / special handling
                        "#root" };
            // the outer Document
            String[] inlineTags = new String[] { "object", "base", "font", "tt", "i", "b", "u", "big", "small", "em", 
                "strong", "dfn", "code", "samp", "kbd", "var", "cite", "abbr", "time", "acronym", "mark", "ruby", "rt"
                , "rp", "rtc", "a", "img", "wbr", "map", "q", "sub", "sup", "bdo", "iframe", "embed", "span", "input", 
                "select", "textarea", "label", "audio", "video", "canvas", "optgroup", "option", "legend", "datalist", 
                "keygen", "output", "progress", "meter", "area", "param", "source", "track", "summary", "command", "device"
                , "basefont", "bgsound", "menuitem", "data", "bdi", "s", "strike", "nobr", "ins", "del", "button", "picture"
                , "slot", "rb" };
            // deprecated but still known / special handling
            String[] inlineContainers = new String[] { 
                        // pretty-print hint: block tags whose inline children should stay inline
                        "title", "p", "h1", "h2", "h3", "h4", "h5", "h6", "pre", "address", "li", "th", "td", "script", "style" };
            String[] voidTags = new String[] { "meta", "link", "base", "frame", "img", "br", "wbr", "embed", "hr", "input"
                , "keygen", "col", "command", "device", "area", "basefont", "bgsound", "menuitem", "param", "source", 
                "track" };
            String[] preserveWhitespaceTags = new String[] { "pre", "plaintext", "title", "textarea", "script" };
            String[] rcdataTags = new String[] { "title", "textarea" };
            String[] dataTags = new String[] { "iframe", "noembed", "noframes", "script", "style", "xmp" };
            String[] formSubmitTags = SharedConstants.FormSubmitTags;
            String[] textBoundaryTags = new String[] { 
                        // text() readability hint for controls, widgets, and embedded objects
                        "button", "input", "select", "textarea", "option", "output", "progress", "meter", "img", "picture", "audio"
                , "video", "canvas", "object", "embed", "iframe" };
            String[] blockMathTags = new String[] { "math" };
            String[] inlineMathTags = new String[] { "mi", "mo", "msup", "mn", "mtext" };
            String[] blockSvgTags = new String[] { "svg", "femerge", "femergenode" };
            // note these are LC versions, but actually preserve case
            String[] inlineSvgTags = new String[] { "text" };
            String[] dataSvgTags = new String[] { "script" };
            return new Org.Jsoup.Parser.TagSet().SetupTags(Org.Jsoup.Parser.Parser.NamespaceHtml, blockTags, (tag) => 
                tag.Set(Org.Jsoup.Parser.Tag.Block)).SetupTags(Org.Jsoup.Parser.Parser.NamespaceHtml, inlineTags, (tag
                ) => tag.Set(0)).SetupTags(Org.Jsoup.Parser.Parser.NamespaceHtml, inlineContainers, (tag) => tag.Set(Org.Jsoup.Parser.Tag
                .InlineContainer)).SetupTags(Org.Jsoup.Parser.Parser.NamespaceHtml, voidTags, (tag) => tag.Set(Org.Jsoup.Parser.Tag
                .Void)).SetupTags(Org.Jsoup.Parser.Parser.NamespaceHtml, preserveWhitespaceTags, (tag) => tag.Set(Org.Jsoup.Parser.Tag
                .PreserveWhitespace)).SetupTags(Org.Jsoup.Parser.Parser.NamespaceHtml, rcdataTags, (tag) => tag.Set(Org.Jsoup.Parser.Tag
                .RcData)).SetupTags(Org.Jsoup.Parser.Parser.NamespaceHtml, dataTags, (tag) => tag.Set(Org.Jsoup.Parser.Tag
                .Data)).SetupTags(Org.Jsoup.Parser.Parser.NamespaceHtml, formSubmitTags, (tag) => tag.Set(Org.Jsoup.Parser.Tag
                .FormSubmittable)).SetupTags(Org.Jsoup.Parser.Parser.NamespaceHtml, textBoundaryTags, (tag) => tag.Set
                (Org.Jsoup.Parser.Tag.TextBoundary)).SetupTags(Org.Jsoup.Parser.Parser.NamespaceMathml, blockMathTags, 
                (tag) => tag.Set(Org.Jsoup.Parser.Tag.Block)).SetupTags(Org.Jsoup.Parser.Parser.NamespaceMathml, inlineMathTags
                , (tag) => tag.Set(0)).SetupTags(Org.Jsoup.Parser.Parser.NamespaceSvg, blockSvgTags, (tag) => tag.Set(
                Org.Jsoup.Parser.Tag.Block)).SetupTags(Org.Jsoup.Parser.Parser.NamespaceSvg, inlineSvgTags, (tag) => tag
                .Set(0)).SetupTags(Org.Jsoup.Parser.Parser.NamespaceSvg, dataSvgTags, (tag) => tag.Set(Org.Jsoup.Parser.Tag
                .Data));
        }
//\endcond

        private Org.Jsoup.Parser.TagSet SetupTags(String @namespace, String[] tagNames, Action<Org.Jsoup.Parser.Tag
            > tagModifier) {
            foreach (String tagName in tagNames) {
                Org.Jsoup.Parser.Tag tag = Get(tagName, @namespace);
                if (tag == null) {
                    tag = new Org.Jsoup.Parser.Tag(tagName, tagName, @namespace);
                    // normal name is already normal here
                    tag.options = 0;
                    // clear defaults
                    Add(tag);
                }
                tagModifier(tag);
            }
            return this;
        }
    }
}
