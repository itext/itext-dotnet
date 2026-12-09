/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using Org.Jsoup.Helper;
using Org.Jsoup.Internal;
using Org.Jsoup.Nodes;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Safety {
    /*
    Thank you to Ryan Grove (wonko.com) for the Ruby HTML cleaner http://github.com/rgrove/sanitize/, which inspired
    this safe-list configuration, and the initial defaults.
    */
    /// <summary>
    /// Safelists define what HTML (elements and attributes) to allow through a
    /// <see cref="Cleaner"/>.
    /// </summary>
    /// <remarks>
    /// Safelists define what HTML (elements and attributes) to allow through a
    /// <see cref="Cleaner"/>
    /// . Everything else is removed.
    /// <para />
    /// Start with one of the defaults:
    /// 
    /// <list type="bullet">
    /// <item><description>
    /// <see cref="None()"/>
    /// </description></item>
    /// <item><description>
    /// <see cref="SimpleText()"/>
    /// </description></item>
    /// <item><description>
    /// <see cref="Basic()"/>
    /// </description></item>
    /// <item><description>
    /// <see cref="BasicWithImages()"/>
    /// </description></item>
    /// <item><description>
    /// <see cref="Relaxed()"/>
    /// </description></item>
    /// </list>
    /// <para />
    /// If you need to allow more through (please be careful!), tweak a base safelist with:
    /// 
    /// <list type="bullet">
    /// <item><description>
    /// <see cref="AddTags(System.String[])"/>
    /// </description></item>
    /// <item><description>
    /// <see cref="AddAttributes(System.String, System.String[])"/>
    /// </description></item>
    /// <item><description>
    /// <see cref="AddEnforcedAttribute(System.String, System.String, System.String)"/>
    /// </description></item>
    /// <item><description>
    /// <see cref="AddProtocols(System.String, System.String, System.String[])"/>
    /// </description></item>
    /// </list>
    /// <para />
    /// You can remove any setting from an existing safelist with:
    /// 
    /// <list type="bullet">
    /// <item><description>
    /// <see cref="RemoveTags(System.String[])"/>
    /// </description></item>
    /// <item><description>
    /// <see cref="RemoveAttributes(System.String, System.String[])"/>
    /// </description></item>
    /// <item><description>
    /// <see cref="RemoveEnforcedAttribute(System.String, System.String)"/>
    /// </description></item>
    /// <item><description>
    /// <see cref="RemoveProtocols(System.String, System.String, System.String[])"/>
    /// </description></item>
    /// </list>
    /// <para />
    /// The
    /// <see cref="Cleaner"/>
    /// and these safelists assume that you want to clean a <c>body</c> fragment of HTML (to add user
    /// supplied HTML into a templated page), and not to clean a full HTML document. If the latter is the case, you could wrap
    /// the templated document HTML around the cleaned body HTML.
    /// 
    /// <para />
    /// Safelists are mutable. A
    /// <see cref="Cleaner"/>
    /// uses the supplied safelist directly, so later changes affect later cleaning
    /// calls. If you want to share a safelist across threads, finish configuring it first and do not mutate it while it is in
    /// use. To build a variant from an existing configuration, use
    /// <see cref="Safelist(Safelist)"/>
    /// to make a copy.
    /// 
    /// <para />
    /// If you are going to extend a safelist, please be very careful. Make sure you understand what attributes may lead to
    /// XSS attack vectors. URL attributes are particularly vulnerable and require careful validation. See
    /// the <a href="https://owasp.org/www-community/xss-filter-evasion-cheatsheet">XSS Filter Evasion Cheat Sheet</a> for some
    /// XSS attack examples (that jsoup will safeguard against with the default Cleaner and Safelist configuration).
    /// 
    /// </remarks>
    public class Safelist {
        private const String All = ":all";

        private static readonly Safelist.TagName AllTag = Safelist.TagName.ValueOf(All);

        private readonly ICollection<Safelist.TagName> tagNames;

        // tags allowed, lower case. e.g. [p, br, span]
        private readonly IDictionary<Safelist.TagName, ICollection<Safelist.AttributeKey>> attributes;

        // tag -> attribute[]. allowed attributes [href] for a tag.
        private readonly IDictionary<Safelist.TagName, IDictionary<Safelist.AttributeKey, Safelist.AttributeValue>
            > enforcedAttributes;

        // always set these attribute values
        private readonly IDictionary<Safelist.TagName, IDictionary<Safelist.AttributeKey, ICollection<Safelist.Protocol
            >>> protocols;

        // allowed URL protocols for attributes
        private bool preserveRelativeLinks;

        // option to preserve relative links
        /// <summary>This safelist allows only text nodes: any HTML Element or any Node other than a TextNode will be removed.
        ///     </summary>
        /// <remarks>
        /// This safelist allows only text nodes: any HTML Element or any Node other than a TextNode will be removed.
        /// <para />
        /// Note that the output of
        /// <see cref="Org.Jsoup.Jsoup.Clean(System.String, Safelist)"/>
        /// is still <b>HTML</b> even when using
        /// this Safelist, and so any HTML entities in the output will be appropriately escaped. If you want plain text, not
        /// HTML, you should use a text method such as
        /// <see cref="Org.Jsoup.Nodes.Element.Text()"/>
        /// instead, after cleaning the document.
        /// 
        /// <para />Example:
        /// <pre>
        /// <c>
        /// String sourceBodyHtml = "&lt;p&gt;5 is &amp;lt; 6.&lt;/p&gt;";
        /// String html = Jsoup.clean(sourceBodyHtml, Safelist.none());
        /// Cleaner cleaner = new Cleaner(Safelist.none());
        /// String text = cleaner.clean(Jsoup.parse(sourceBodyHtml)).text();
        /// // html is: 5 is &amp;lt; 6.
        /// // text is: 5 is &lt; 6.
        /// </c>
        /// </pre>
        /// </remarks>
        /// <returns>safelist</returns>
        public static Org.Jsoup.Safety.Safelist None() {
            return new Org.Jsoup.Safety.Safelist();
        }

        /// <summary>This safelist allows only simple text formatting: <c>b, em, i, strong, u</c>.</summary>
        /// <remarks>
        /// This safelist allows only simple text formatting: <c>b, em, i, strong, u</c>. All other HTML (tags and
        /// attributes) will be removed.
        /// </remarks>
        /// <returns>safelist</returns>
        public static Org.Jsoup.Safety.Safelist SimpleText() {
            return new Org.Jsoup.Safety.Safelist().AddTags("b", "em", "i", "strong", "u");
        }

        /// <summary>
        /// <para />
        /// This safelist allows a fuller range of text nodes: <c>a, b, blockquote, br, cite, code, dd, dl, dt, em, i, li,
        /// ol, p, pre, q, small, span, strike, strong, sub, sup, u, ul</c>, and appropriate attributes.
        /// </summary>
        /// <remarks>
        /// <para />
        /// This safelist allows a fuller range of text nodes: <c>a, b, blockquote, br, cite, code, dd, dl, dt, em, i, li,
        /// ol, p, pre, q, small, span, strike, strong, sub, sup, u, ul</c>, and appropriate attributes.
        /// 
        /// <para />
        /// Links (<c>a</c> elements) can point to <c>http, https, ftp, mailto</c>, and have an enforced
        /// <c>rel=nofollow</c> attribute if they link offsite (as indicated by the specified base URI).
        /// 
        /// <para />
        /// Does not allow images.
        /// 
        /// </remarks>
        /// <returns>safelist</returns>
        public static Org.Jsoup.Safety.Safelist Basic() {
            return new Org.Jsoup.Safety.Safelist().AddTags("a", "b", "blockquote", "br", "cite", "code", "dd", "dl", "dt"
                , "em", "i", "li", "ol", "p", "pre", "q", "small", "span", "strike", "strong", "sub", "sup", "u", "ul"
                ).AddAttributes("a", "href").AddAttributes("blockquote", "cite").AddAttributes("q", "cite").AddProtocols
                ("a", "href", "ftp", "http", "https", "mailto").AddProtocols("blockquote", "cite", "http", "https").AddProtocols
                ("cite", "cite", "http", "https").AddEnforcedAttribute("a", "rel", "nofollow");
        }

        // has special handling for external links, in Cleaner
        /// <summary>
        /// This safelist allows the same text tags as
        /// <see cref="Basic()"/>
        /// , and also allows <c>img</c> tags, with appropriate
        /// attributes, with <c>src</c> pointing to <c>http</c> or <c>https</c>.
        /// </summary>
        /// <returns>safelist</returns>
        public static Org.Jsoup.Safety.Safelist BasicWithImages() {
            return Basic().AddTags("img").AddAttributes("img", "align", "alt", "height", "src", "title", "width").AddProtocols
                ("img", "src", "http", "https");
        }

        /// <summary>
        /// This safelist allows a full range of text and structural body HTML: <c>a, b, blockquote, br, caption, cite,
        /// code, col, colgroup, dd, div, dl, dt, em, h1, h2, h3, h4, h5, h6, i, img, li, ol, p, pre, q, small, span, strike, strong, sub,
        /// sup, table, tbody, td, tfoot, th, thead, tr, u, ul</c>
        /// </summary>
        /// <remarks>
        /// This safelist allows a full range of text and structural body HTML: <c>a, b, blockquote, br, caption, cite,
        /// code, col, colgroup, dd, div, dl, dt, em, h1, h2, h3, h4, h5, h6, i, img, li, ol, p, pre, q, small, span, strike, strong, sub,
        /// sup, table, tbody, td, tfoot, th, thead, tr, u, ul</c>
        /// <para />
        /// Links do not have an enforced <c>rel=nofollow</c> attribute, but you can add that if desired.
        /// 
        /// </remarks>
        /// <returns>safelist</returns>
        public static Org.Jsoup.Safety.Safelist Relaxed() {
            return new Org.Jsoup.Safety.Safelist().AddTags("a", "b", "blockquote", "br", "caption", "cite", "code", "col"
                , "colgroup", "dd", "div", "dl", "dt", "em", "h1", "h2", "h3", "h4", "h5", "h6", "i", "img", "li", "ol"
                , "p", "pre", "q", "small", "span", "strike", "strong", "sub", "sup", "table", "tbody", "td", "tfoot", 
                "th", "thead", "tr", "u", "ul").AddAttributes("a", "href", "title").AddAttributes("blockquote", "cite"
                ).AddAttributes("col", "span", "width").AddAttributes("colgroup", "span", "width").AddAttributes("img"
                , "align", "alt", "height", "src", "title", "width").AddAttributes("ol", "start", "type").AddAttributes
                ("q", "cite").AddAttributes("table", "summary", "width").AddAttributes("td", "abbr", "axis", "colspan"
                , "rowspan", "width").AddAttributes("th", "abbr", "axis", "colspan", "rowspan", "scope", "width").AddAttributes
                ("ul", "type").AddProtocols("a", "href", "ftp", "http", "https", "mailto").AddProtocols("blockquote", 
                "cite", "http", "https").AddProtocols("cite", "cite", "http", "https").AddProtocols("img", "src", "http"
                , "https").AddProtocols("q", "cite", "http", "https");
        }

        /// <summary>Create a new, empty safelist.</summary>
        /// <remarks>Create a new, empty safelist. Generally it will be better to start with a default prepared safelist instead.
        ///     </remarks>
        /// <seealso cref="Basic()"/>
        /// <seealso cref="BasicWithImages()"/>
        /// <seealso cref="SimpleText()"/>
        /// <seealso cref="Relaxed()"/>
        public Safelist() {
            tagNames = new HashSet<Safelist.TagName>();
            attributes = new JavaDictionary<Safelist.TagName, ICollection<Safelist.AttributeKey>>();
            enforcedAttributes = new JavaDictionary<Safelist.TagName, IDictionary<Safelist.AttributeKey, Safelist.AttributeValue
                >>();
            protocols = new JavaDictionary<Safelist.TagName, IDictionary<Safelist.AttributeKey, ICollection<Safelist.Protocol
                >>>();
            preserveRelativeLinks = false;
        }

        /// <summary>Deep copy an existing Safelist to a new Safelist.</summary>
        /// <param name="copy">the Safelist to copy</param>
        public Safelist(Org.Jsoup.Safety.Safelist copy)
            : this() {
            iText.Sharpen.Runtime.JavaList.AddAll(tagNames, copy.tagNames);
            foreach (KeyValuePair<Safelist.TagName, ICollection<Safelist.AttributeKey>> copyTagAttributes in copy.attributes
                ) {
                iText.Sharpen.Runtime.JavaMap.Put(attributes, copyTagAttributes.Key, new HashSet<Safelist.AttributeKey>(copyTagAttributes
                    .Value));
            }
            foreach (KeyValuePair<Safelist.TagName, IDictionary<Safelist.AttributeKey, Safelist.AttributeValue>> enforcedEntry
                 in copy.enforcedAttributes) {
                iText.Sharpen.Runtime.JavaMap.Put(enforcedAttributes, enforcedEntry.Key, new JavaDictionary<Safelist.AttributeKey
                    , Safelist.AttributeValue>(enforcedEntry.Value));
            }
            foreach (KeyValuePair<Safelist.TagName, IDictionary<Safelist.AttributeKey, ICollection<Safelist.Protocol>>
                > protocolsEntry in copy.protocols) {
                IDictionary<Safelist.AttributeKey, ICollection<Safelist.Protocol>> attributeProtocolsCopy = new JavaDictionary
                    <Safelist.AttributeKey, ICollection<Safelist.Protocol>>();
                foreach (KeyValuePair<Safelist.AttributeKey, ICollection<Safelist.Protocol>> attributeProtocols in protocolsEntry
                    .Value) {
                    iText.Sharpen.Runtime.JavaMap.Put(attributeProtocolsCopy, attributeProtocols.Key, new HashSet<Safelist.Protocol
                        >(attributeProtocols.Value));
                }
                iText.Sharpen.Runtime.JavaMap.Put(protocols, protocolsEntry.Key, attributeProtocolsCopy);
            }
            preserveRelativeLinks = copy.preserveRelativeLinks;
        }

        /// <summary>Add a list of allowed elements to a safelist.</summary>
        /// <remarks>Add a list of allowed elements to a safelist. (If a tag is not allowed, it will be removed from the HTML.)
        ///     </remarks>
        /// <param name="tags">tag names to allow</param>
        /// <returns>this (for chaining)</returns>
        public virtual Org.Jsoup.Safety.Safelist AddTags(params String[] tags) {
            Validate.NotNull(tags);
            foreach (String tagName in tags) {
                Validate.NotEmpty((String)tagName);
                Validate.IsFalse(iText.Sharpen.Runtime.JavaString.EqualsIgnoreCase(tagName, "noscript"), "noscript is unsupported in Safelists, due to incompatibilities between parsers with and without script-mode enabled"
                    );
                iText.Sharpen.Runtime.JavaSet.Add(tagNames, Safelist.TagName.ValueOf(tagName));
            }
            return this;
        }

        /// <summary>Remove a list of allowed elements from a safelist.</summary>
        /// <remarks>Remove a list of allowed elements from a safelist. (If a tag is not allowed, it will be removed from the HTML.)
        ///     </remarks>
        /// <param name="tags">tag names to disallow</param>
        /// <returns>this (for chaining)</returns>
        public virtual Org.Jsoup.Safety.Safelist RemoveTags(params String[] tags) {
            Validate.NotNull(tags);
            foreach (String tag in tags) {
                Validate.NotEmpty((String)tag);
                Safelist.TagName tagName = Safelist.TagName.ValueOf(tag);
                if (tagNames.Remove(tagName)) {
                    // Only look in sub-maps if tag was allowed
                    iText.Sharpen.Runtime.JavaMap.Remove(attributes, tagName);
                    iText.Sharpen.Runtime.JavaMap.Remove(enforcedAttributes, tagName);
                    iText.Sharpen.Runtime.JavaMap.Remove(protocols, tagName);
                }
            }
            return this;
        }

        /// <summary>Add a list of allowed attributes to a tag.</summary>
        /// <remarks>
        /// Add a list of allowed attributes to a tag. (If an attribute is not allowed on an element, it will be removed.)
        /// <para />
        /// E.g.: <c>addAttributes("a", "href", "class")</c> allows <c>href</c> and <c>class</c> attributes
        /// on <c>a</c> tags.
        /// 
        /// <para />
        /// To make an attribute valid for <b>all tags</b>, use the pseudo tag <c>:all</c>, e.g.
        /// <c>addAttributes(":all", "class")</c>.
        /// 
        /// </remarks>
        /// <param name="tag">The tag the attributes are for. The tag will be added to the allowed tag list if necessary.
        ///     </param>
        /// <param name="attributes">List of valid attributes for the tag</param>
        /// <returns>this (for chaining)</returns>
        public virtual Org.Jsoup.Safety.Safelist AddAttributes(String tag, params String[] attributes) {
            Validate.NotEmpty((String)tag);
            Validate.NotNull(attributes);
            Validate.IsTrue(attributes.Length > 0, "No attribute names supplied.");
            AddTags(tag);
            Safelist.TagName tagName = Safelist.TagName.ValueOf(tag);
            ICollection<Safelist.AttributeKey> attributeSet = new HashSet<Safelist.AttributeKey>();
            foreach (String key in attributes) {
                Validate.NotEmpty((String)key);
                iText.Sharpen.Runtime.JavaSet.Add(attributeSet, Safelist.AttributeKey.ValueOf(key));
            }
            ICollection<Safelist.AttributeKey> currentSet = iText.Sharpen.Runtime.JavaMap.ComputeIfAbsent(this.attributes
                , tagName, (k) => new HashSet<Safelist.AttributeKey>());
            iText.Sharpen.Runtime.JavaList.AddAll(currentSet, attributeSet);
            return this;
        }

        /// <summary>Remove a list of allowed attributes from a tag.</summary>
        /// <remarks>
        /// Remove a list of allowed attributes from a tag. (If an attribute is not allowed on an element, it will be removed.)
        /// <para />
        /// E.g.: <c>removeAttributes("a", "href", "class")</c> disallows <c>href</c> and <c>class</c>
        /// attributes on <c>a</c> tags.
        /// 
        /// <para />
        /// To make an attribute invalid for <b>all tags</b>, use the pseudo tag <c>:all</c>, e.g.
        /// <c>removeAttributes(":all", "class")</c>.
        /// 
        /// </remarks>
        /// <param name="tag">The tag the attributes are for.</param>
        /// <param name="attributes">List of invalid attributes for the tag</param>
        /// <returns>this (for chaining)</returns>
        public virtual Org.Jsoup.Safety.Safelist RemoveAttributes(String tag, params String[] attributes) {
            Validate.NotEmpty((String)tag);
            Validate.NotNull(attributes);
            Validate.IsTrue(attributes.Length > 0, "No attribute names supplied.");
            Safelist.TagName tagName = Safelist.TagName.ValueOf(tag);
            ICollection<Safelist.AttributeKey> attributeSet = new HashSet<Safelist.AttributeKey>();
            foreach (String key in attributes) {
                Validate.NotEmpty((String)key);
                iText.Sharpen.Runtime.JavaSet.Add(attributeSet, Safelist.AttributeKey.ValueOf(key));
            }
            if (tagNames.Contains(tagName) && this.attributes.ContainsKey(tagName)) {
                // Only look in sub-maps if tag was allowed
                ICollection<Safelist.AttributeKey> currentSet = iText.Sharpen.Runtime.JavaMap.Get(this.attributes, tagName
                    );
                iText.Sharpen.Runtime.JavaList.RemoveAll(currentSet, attributeSet);
                if (iText.Sharpen.Runtime.JavaList.IsEmpty(currentSet)) {
                    // Remove tag from attribute map if no attributes are allowed for tag
                    iText.Sharpen.Runtime.JavaMap.Remove(this.attributes, tagName);
                }
            }
            if (tag.Equals(All)) {
                // Attribute needs to be removed from all individually set tags
                JavaIterator<KeyValuePair<Safelist.TagName, ICollection<Safelist.AttributeKey>>> it = iText.Sharpen.Runtime.JavaCollections.Iterator
                    (this.attributes);
                while (it.HasNext()) {
                    KeyValuePair<Safelist.TagName, ICollection<Safelist.AttributeKey>> entry = it.Next();
                    ICollection<Safelist.AttributeKey> currentSet = entry.Value;
                    iText.Sharpen.Runtime.JavaList.RemoveAll(currentSet, attributeSet);
                    if (iText.Sharpen.Runtime.JavaList.IsEmpty(currentSet)) {
                        // Remove tag from attribute map if no attributes are allowed for tag
                        it.Remove();
                    }
                }
            }
            return this;
        }

        /// <summary>Add an enforced attribute to a tag.</summary>
        /// <remarks>
        /// Add an enforced attribute to a tag. An enforced attribute will always be added to the element. If the element
        /// already has the attribute set, it will be overridden with this value.
        /// <para />
        /// E.g.: <c>addEnforcedAttribute("a", "rel", "nofollow")</c> will make all <c>a</c> tags output as
        /// <c>&lt;a href="..." rel="nofollow"&gt;</c>
        /// 
        /// </remarks>
        /// <param name="tag">The tag the enforced attribute is for. The tag will be added to the allowed tag list if necessary.
        ///     </param>
        /// <param name="attribute">The attribute name</param>
        /// <param name="value">The enforced attribute value</param>
        /// <returns>this (for chaining)</returns>
        public virtual Org.Jsoup.Safety.Safelist AddEnforcedAttribute(String tag, String attribute, String value) {
            Validate.NotEmpty((String)tag);
            Validate.NotEmpty((String)attribute);
            Validate.NotEmpty((String)value);
            Safelist.TagName tagName = Safelist.TagName.ValueOf(tag);
            iText.Sharpen.Runtime.JavaSet.Add(tagNames, tagName);
            Safelist.AttributeKey attrKey = Safelist.AttributeKey.ValueOf(attribute);
            Safelist.AttributeValue attrVal = Safelist.AttributeValue.ValueOf(value);
            IDictionary<Safelist.AttributeKey, Safelist.AttributeValue> attrMap = iText.Sharpen.Runtime.JavaMap.ComputeIfAbsent
                (enforcedAttributes, tagName, (k) => new JavaDictionary<Safelist.AttributeKey, Safelist.AttributeValue
                >());
            iText.Sharpen.Runtime.JavaMap.Put(attrMap, attrKey, attrVal);
            return this;
        }

        /// <summary>Remove a previously configured enforced attribute from a tag.</summary>
        /// <param name="tag">The tag the enforced attribute is for.</param>
        /// <param name="attribute">The attribute name</param>
        /// <returns>this (for chaining)</returns>
        public virtual Org.Jsoup.Safety.Safelist RemoveEnforcedAttribute(String tag, String attribute) {
            Validate.NotEmpty((String)tag);
            Validate.NotEmpty((String)attribute);
            Safelist.TagName tagName = Safelist.TagName.ValueOf(tag);
            if (tagNames.Contains(tagName) && enforcedAttributes.ContainsKey(tagName)) {
                Safelist.AttributeKey attrKey = Safelist.AttributeKey.ValueOf(attribute);
                IDictionary<Safelist.AttributeKey, Safelist.AttributeValue> attrMap = iText.Sharpen.Runtime.JavaMap.Get(enforcedAttributes
                    , tagName);
                iText.Sharpen.Runtime.JavaMap.Remove(attrMap, attrKey);
                if (iText.Sharpen.Runtime.JavaMap.IsEmpty(attrMap)) {
                    // Remove tag from enforced attribute map if no enforced attributes are present
                    iText.Sharpen.Runtime.JavaMap.Remove(enforcedAttributes, tagName);
                }
            }
            return this;
        }

        /// <summary>
        /// Configure this Safelist to preserve relative links in an element's URL attribute, or convert them to absolute
        /// links.
        /// </summary>
        /// <remarks>
        /// Configure this Safelist to preserve relative links in an element's URL attribute, or convert them to absolute
        /// links. By default, this is <b>false</b>: URLs will be  made absolute (e.g. start with an allowed protocol, like
        /// e.g.
        /// <c>http://</c>.
        /// </remarks>
        /// <param name="preserve">
        /// 
        /// <see langword="true"/>
        /// to allow relative links,
        /// <see langword="false"/>
        /// (default) to deny
        /// </param>
        /// <returns>this Safelist, for chaining.</returns>
        /// <seealso cref="AddProtocols(System.String, System.String, System.String[])"/>
        public virtual Org.Jsoup.Safety.Safelist PreserveRelativeLinks(bool preserve) {
            preserveRelativeLinks = preserve;
            return this;
        }

        /// <summary>Get the current setting for preserving relative links.</summary>
        /// <returns>
        /// 
        /// <see langword="true"/>
        /// if relative links are preserved,
        /// <see langword="false"/>
        /// if they are converted to absolute.
        /// </returns>
        public virtual bool PreserveRelativeLinks() {
            return preserveRelativeLinks;
        }

        /// <summary>Add allowed URL protocols for an element's URL attribute.</summary>
        /// <remarks>
        /// Add allowed URL protocols for an element's URL attribute. This restricts the possible values of the attribute to
        /// URLs with the defined protocol.
        /// <para />
        /// E.g.: <c>addProtocols("a", "href", "ftp", "http", "https")</c>
        /// 
        /// <para />
        /// To allow a link to an in-page URL anchor (i.e. <c>&lt;a href="#anchor"&gt;</c>, add a <c>#</c>:<br />
        /// E.g.: <c>addProtocols("a", "href", "#")</c>
        /// 
        /// </remarks>
        /// <param name="tag">Tag the URL protocol is for</param>
        /// <param name="attribute">Attribute name</param>
        /// <param name="protocols">List of valid protocols</param>
        /// <returns>this, for chaining</returns>
        public virtual Org.Jsoup.Safety.Safelist AddProtocols(String tag, String attribute, params String[] protocols
            ) {
            Validate.NotEmpty((String)tag);
            Validate.NotEmpty((String)attribute);
            Validate.NotNull(protocols);
            Safelist.TagName tagName = Safelist.TagName.ValueOf(tag);
            Safelist.AttributeKey attrKey = Safelist.AttributeKey.ValueOf(attribute);
            IDictionary<Safelist.AttributeKey, ICollection<Safelist.Protocol>> attrMap = iText.Sharpen.Runtime.JavaMap.ComputeIfAbsent
                (this.protocols, tagName, (k) => new JavaDictionary<Safelist.AttributeKey, ICollection<Safelist.Protocol
                >>());
            ICollection<Safelist.Protocol> protSet = iText.Sharpen.Runtime.JavaMap.ComputeIfAbsent(attrMap, attrKey, (
                k) => new HashSet<Safelist.Protocol>());
            foreach (String protocol in protocols) {
                Validate.NotEmpty((String)protocol);
                Safelist.Protocol prot = Safelist.Protocol.ValueOf(protocol);
                iText.Sharpen.Runtime.JavaSet.Add(protSet, prot);
            }
            return this;
        }

        /// <summary>Remove allowed URL protocols for an element's URL attribute.</summary>
        /// <remarks>
        /// Remove allowed URL protocols for an element's URL attribute. If you remove all protocols for an attribute, that
        /// attribute will allow any protocol.
        /// <para />
        /// E.g.: <c>removeProtocols("a", "href", "ftp")</c>
        /// 
        /// </remarks>
        /// <param name="tag">Tag the URL protocol is for</param>
        /// <param name="attribute">Attribute name</param>
        /// <param name="removeProtocols">List of invalid protocols</param>
        /// <returns>this, for chaining</returns>
        public virtual Org.Jsoup.Safety.Safelist RemoveProtocols(String tag, String attribute, params String[] removeProtocols
            ) {
            Validate.NotEmpty((String)tag);
            Validate.NotEmpty((String)attribute);
            Validate.NotNull(removeProtocols);
            Safelist.TagName tagName = Safelist.TagName.ValueOf(tag);
            Safelist.AttributeKey attr = Safelist.AttributeKey.ValueOf(attribute);
            // make sure that what we're removing actually exists; otherwise can open the tag to any data and that can
            // be surprising
            Validate.IsTrue(protocols.ContainsKey(tagName), "Cannot remove a protocol that is not set.");
            IDictionary<Safelist.AttributeKey, ICollection<Safelist.Protocol>> tagProtocols = iText.Sharpen.Runtime.JavaMap.Get
                (protocols, tagName);
            Validate.IsTrue(tagProtocols.ContainsKey(attr), "Cannot remove a protocol that is not set.");
            ICollection<Safelist.Protocol> attrProtocols = iText.Sharpen.Runtime.JavaMap.Get(tagProtocols, attr);
            foreach (String protocol in removeProtocols) {
                Validate.NotEmpty((String)protocol);
                attrProtocols.Remove(Safelist.Protocol.ValueOf(protocol));
            }
            if (iText.Sharpen.Runtime.JavaList.IsEmpty(attrProtocols)) {
                // Remove protocol set if empty
                iText.Sharpen.Runtime.JavaMap.Remove(tagProtocols, attr);
                if (iText.Sharpen.Runtime.JavaMap.IsEmpty(tagProtocols)) {
                    // Remove entry for tag if empty
                    iText.Sharpen.Runtime.JavaMap.Remove(protocols, tagName);
                }
            }
            return this;
        }

        /// <summary>Test if the supplied tag is allowed by this safelist.</summary>
        /// <param name="tag">test tag</param>
        /// <returns>true if allowed</returns>
        public virtual bool IsSafeTag(String tag) {
            return tagNames.Contains(Safelist.TagName.ValueOf(tag));
        }

        /// <summary>Test if the supplied attribute is allowed by this safelist for this tag.</summary>
        /// <remarks>
        /// Test if the supplied attribute is allowed by this safelist for this tag.
        /// <para />This method does not modify the input element or attribute.
        /// </remarks>
        /// <param name="tagName">tag to consider allowing the attribute in</param>
        /// <param name="el">element under test, to confirm protocol</param>
        /// <param name="attr">attribute under test</param>
        /// <returns>true if allowed</returns>
        public virtual bool IsSafeAttribute(String tagName, Element el, Org.Jsoup.Nodes.Attribute attr) {
            Safelist.TagName tag = Safelist.TagName.ValueOf(tagName);
            Safelist.AttributeKey key = Safelist.AttributeKey.ValueOf(attr.Key);
            ICollection<Safelist.AttributeKey> okSet = iText.Sharpen.Runtime.JavaMap.Get(attributes, tag);
            if (okSet != null && okSet.Contains(key)) {
                if (protocols.ContainsKey(tag)) {
                    IDictionary<Safelist.AttributeKey, ICollection<Safelist.Protocol>> attrProts = iText.Sharpen.Runtime.JavaMap.Get
                        (protocols, tag);
                    // ok if not defined protocol; otherwise test
                    return !attrProts.ContainsKey(key) || IsSafeProtocol(GetProtocolValue(el, attr), iText.Sharpen.Runtime.JavaMap.Get
                        (attrProts, key));
                }
                else {
                    // attribute found, no protocols defined, so OK
                    return true;
                }
            }
            IDictionary<Safelist.AttributeKey, Safelist.AttributeValue> enforcedSet = iText.Sharpen.Runtime.JavaMap.Get
                (enforcedAttributes, tag);
            if (enforcedSet != null && enforcedSet.ContainsKey(key)) {
                // enforced attr key was LCed via AttributeKey.valueOf(attr.getKey()),
                // if the input already has that exact value, treat it as safe
                return iText.Sharpen.Runtime.JavaMap.Get(enforcedSet, key).Equals(Safelist.AttributeValue.ValueOf(attr.Value
                    ));
            }
            // no attributes defined for tag, try :all tag
            return !tagName.Equals(All) && IsSafeAttribute(All, el, attr);
        }

        private String GetProtocolValue(Element el, Org.Jsoup.Nodes.Attribute attr) {
            String value = el.AbsUrl(attr.Key);
            if (String.IsNullOrEmpty(value) && !StringUtil.HasHttpScheme(attr.Value)) {
                value = attr.Value;
            }
            // if it could not be made abs, run as-is to allow custom unknown protocols
            return value;
        }

        private bool IsSafeProtocol(String value, ICollection<Safelist.Protocol> protocols) {
            foreach (Safelist.Protocol protocol in protocols) {
                String prot = protocol.ToString();
                if (prot.Equals("#")) {
                    // allows anchor links
                    if (IsValidAnchor(value)) {
                        return true;
                    }
                    else {
                        continue;
                    }
                }
                String lc = Normalizer.LowerCase(value);
                if (lc.StartsWith(prot, System.StringComparison.Ordinal) && lc.Length > prot.Length && lc[prot.Length] == 
                    ':') {
                    return true;
                }
            }
            return false;
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Check if a URL attribute should be normalized to an absolute URL in the cleaned output.</summary>
        /// <remarks>
        /// Check if a URL attribute should be normalized to an absolute URL in the cleaned output. Uses the configured
        /// protocols for that tag+attribute pair, falling back to
        /// <c>:all</c>
        /// only if the tag does not define the
        /// attribute.
        /// </remarks>
        internal virtual bool ShouldAbsUrl(String tagName, String attrKey) {
            if (preserveRelativeLinks) {
                return false;
            }
            return ShouldAbsUrl(Safelist.TagName.ValueOf(tagName), Safelist.AttributeKey.ValueOf(attrKey));
        }
//\endcond

        private bool ShouldAbsUrl(Safelist.TagName tag, Safelist.AttributeKey key) {
            ICollection<Safelist.AttributeKey> allowedAttrs = iText.Sharpen.Runtime.JavaMap.Get(attributes, tag);
            if (allowedAttrs != null && allowedAttrs.Contains(key)) {
                IDictionary<Safelist.AttributeKey, ICollection<Safelist.Protocol>> protocolsByAttr = iText.Sharpen.Runtime.JavaMap.Get
                    (protocols, tag);
                return protocolsByAttr != null && protocolsByAttr.ContainsKey(key);
            }
            IDictionary<Safelist.AttributeKey, Safelist.AttributeValue> enforcedAttrs = iText.Sharpen.Runtime.JavaMap.Get
                (enforcedAttributes, tag);
            if (enforcedAttrs != null && enforcedAttrs.ContainsKey(key)) {
                return false;
            }
            return !tag.Equals(AllTag) && ShouldAbsUrl(AllTag, key);
        }

        private static bool IsValidAnchor(String value) {
            return value.StartsWith("#", System.StringComparison.Ordinal) && !iText.Sharpen.Runtime.JavaString.Matches
                (value, ".*\\s.*");
        }

        /// <summary>Gets the Attributes that should be enforced for a given tag</summary>
        /// <param name="tagName">the tag</param>
        /// <returns>the attributes that will be enforced; empty if none are set for the given tag</returns>
        public virtual Org.Jsoup.Nodes.Attributes GetEnforcedAttributes(String tagName) {
            Org.Jsoup.Nodes.Attributes attrs = new Org.Jsoup.Nodes.Attributes();
            Safelist.TagName tag = Safelist.TagName.ValueOf(tagName);
            if (enforcedAttributes.ContainsKey(tag)) {
                IDictionary<Safelist.AttributeKey, Safelist.AttributeValue> keyVals = iText.Sharpen.Runtime.JavaMap.Get(enforcedAttributes
                    , tag);
                foreach (KeyValuePair<Safelist.AttributeKey, Safelist.AttributeValue> entry in keyVals) {
                    attrs.Put(entry.Key.ToString(), (String)entry.Value.ToString());
                }
            }
            return attrs;
        }

//\cond DO_NOT_DOCUMENT
        // named types for config. All just hold strings, but here for my sanity.
        internal class TagName : Safelist.TypedValue {
//\cond DO_NOT_DOCUMENT
            internal TagName(String value)
                : base(value) {
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static Safelist.TagName ValueOf(String value) {
                return new Safelist.TagName(Normalizer.LowerCase(value));
            }
//\endcond
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal class AttributeKey : Safelist.TypedValue {
//\cond DO_NOT_DOCUMENT
            internal AttributeKey(String value)
                : base(value) {
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static Safelist.AttributeKey ValueOf(String value) {
                return new Safelist.AttributeKey(Normalizer.LowerCase(value));
            }
//\endcond
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal class AttributeValue : Safelist.TypedValue {
//\cond DO_NOT_DOCUMENT
            internal AttributeValue(String value)
                : base(value) {
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static Safelist.AttributeValue ValueOf(String value) {
                return new Safelist.AttributeValue(value);
            }
//\endcond
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal class Protocol : Safelist.TypedValue {
//\cond DO_NOT_DOCUMENT
            internal Protocol(String value)
                : base(value) {
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static Safelist.Protocol ValueOf(String value) {
                return new Safelist.Protocol(value);
            }
//\endcond
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal abstract class TypedValue {
            private readonly String value;

//\cond DO_NOT_DOCUMENT
            internal TypedValue(String value) {
                Validate.NotNull(value);
                this.value = value;
            }
//\endcond

            public override int GetHashCode() {
                return value.GetHashCode();
            }

            public override bool Equals(Object obj) {
                if (this == obj) {
                    return true;
                }
                if (obj == null || GetType() != obj.GetType()) {
                    return false;
                }
                Safelist.TypedValue other = (Safelist.TypedValue)obj;
                return iText.Sharpen.Runtime.JavaObjects.Equals(value, other.value);
            }

            public override String ToString() {
                return value;
            }
        }
//\endcond
    }
}
