/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Org.Jsoup.Helper;
using Org.Jsoup.Internal;
using Org.Jsoup.Parser;
using Org.Jsoup.Select;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Nodes {
    /// <summary>An HTML Element consists of a tag name, attributes, and child nodes (including text nodes and other elements).
    ///     </summary>
    /// <remarks>
    /// An HTML Element consists of a tag name, attributes, and child nodes (including text nodes and other elements).
    /// <para />
    /// From an Element, you can extract data, traverse the node graph, and manipulate the HTML.
    /// </remarks>
    public class Element : Node, IEnumerable<Org.Jsoup.Nodes.Element> {
        private static readonly IList<Org.Jsoup.Nodes.Element> EmptyChildren = iText.Sharpen.Runtime.JavaCollections.EmptyList
            <Org.Jsoup.Nodes.Element>();

        private static readonly Element.NodeList EmptyNodeList = new Element.NodeList(0);

//\cond DO_NOT_DOCUMENT
        internal static readonly String BaseUriKey = Org.Jsoup.Nodes.Attributes.InternalKey("baseUri");
//\endcond

//\cond DO_NOT_DOCUMENT
        internal Org.Jsoup.Parser.Tag tag;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal Element.NodeList childNodes;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal Org.Jsoup.Nodes.Attributes attributes;
//\endcond

        // field is nullable but all methods for attributes are non-null
        /// <summary>Create a new, standalone element, in the specified namespace.</summary>
        /// <param name="tag">tag name</param>
        /// <param name="namespace">namespace for this element</param>
        public Element(String tag, String @namespace)
            : this(Org.Jsoup.Parser.Tag.ValueOf(tag, @namespace, ParseSettings.preserveCase), null) {
        }

        /// <summary>Create a new, standalone element, in the HTML namespace.</summary>
        /// <param name="tag">tag name</param>
        /// <seealso cref="Element(System.String, System.String)"/>
        public Element(String tag)
            : this(tag, Org.Jsoup.Parser.Parser.NamespaceHtml) {
        }

        /// <summary>Create a new, standalone Element.</summary>
        /// <remarks>Create a new, standalone Element. (Standalone in that it has no parent.)</remarks>
        /// <param name="tag">tag of this element</param>
        /// <param name="baseUri">the base URI (optional, may be null to inherit from parent, or "" to clear parent's)
        ///     </param>
        /// <param name="attributes">initial attributes (optional, may be null)</param>
        /// <seealso cref="AppendChild(Node)"/>
        /// <seealso cref="AppendElement(System.String)"/>
        public Element(Org.Jsoup.Parser.Tag tag, String baseUri, Org.Jsoup.Nodes.Attributes attributes) {
            Validate.NotNull(tag);
            childNodes = EmptyNodeList;
            this.attributes = attributes;
            this.tag = tag;
            if (!StringUtil.IsBlank(baseUri)) {
                this.SetBaseUri((String)baseUri);
            }
        }

        /// <summary>Create a new Element from a Tag and a base URI.</summary>
        /// <param name="tag">element tag</param>
        /// <param name="baseUri">the base URI of this element. Optional, and will inherit from its parent, if any.</param>
        /// <seealso cref="Org.Jsoup.Parser.Tag.ValueOf(System.String, Org.Jsoup.Parser.ParseSettings)"/>
        public Element(Org.Jsoup.Parser.Tag tag, String baseUri)
            : this(tag, baseUri, null) {
        }

        /// <summary>Internal test to check if a nodelist object has been created.</summary>
        protected internal virtual bool HasChildNodes() {
            return childNodes != EmptyNodeList;
        }

        protected internal override IList<Node> EnsureChildNodes() {
            if (childNodes == EmptyNodeList) {
                childNodes = new Element.NodeList(4);
            }
            return childNodes;
        }

        protected internal override bool HasAttributes() {
            return attributes != null;
        }

        public override Org.Jsoup.Nodes.Attributes Attributes() {
            if (attributes == null) {
                // not using hasAttributes, as doesn't clear warning
                attributes = (Org.Jsoup.Nodes.Attributes)new Org.Jsoup.Nodes.Attributes();
            }
            return attributes;
        }

        public override String BaseUri() {
            String baseUri = SearchUpForAttribute(this, BaseUriKey);
            return baseUri != null ? baseUri : "";
        }

//\cond DO_NOT_DOCUMENT
        internal static String SearchUpForAttribute(Org.Jsoup.Nodes.Element start, String key) {
            Org.Jsoup.Nodes.Element el = start;
            while (el != null) {
                if (el.attributes != null && el.attributes.HasKey(key)) {
                    return el.attributes.Get(key);
                }
                el = (Org.Jsoup.Nodes.Element)((Org.Jsoup.Nodes.Element)el.Parent());
            }
            return null;
        }
//\endcond

        protected internal override void DoSetBaseUri(String baseUri) {
            Attributes().Put(BaseUriKey, (String)baseUri);
        }

        public override int ChildNodeSize() {
            return childNodes.Count;
        }

        public override String NodeName() {
            return tag.GetName();
        }

        /// <summary>Get the name of the tag for this element.</summary>
        /// <remarks>
        /// Get the name of the tag for this element. E.g.
        /// <c>div</c>
        /// . If you are using
        /// <see cref="Org.Jsoup.Parser.ParseSettings.preserveCase">case preserving parsing</see>
        /// , this will return the source's original case.
        /// </remarks>
        /// <returns>the tag name</returns>
        public virtual String TagName() {
            return tag.GetName();
        }

        /// <summary>Get the normalized name of this Element's tag.</summary>
        /// <remarks>
        /// Get the normalized name of this Element's tag. This will always be the lower-cased version of the tag, regardless
        /// of the tag case preserving setting of the parser. For e.g.,
        /// <c>&lt;DIV&gt;</c>
        /// and
        /// <c>&lt;div&gt;</c>
        /// both have a
        /// normal name of
        /// <c>div</c>.
        /// </remarks>
        /// <returns>normal name</returns>
        public override String NormalName() {
            return tag.NormalName();
        }

        /// <summary>Test if this Element has the specified normalized name, and is in the specified namespace.</summary>
        /// <param name="normalName">
        /// a normalized element name (e.g.
        /// <c>div</c>
        /// ).
        /// </param>
        /// <param name="namespace">the namespace</param>
        /// <returns>true if the element's normal name matches exactly, and is in the specified namespace</returns>
        /// <since>1.17.2</since>
        public virtual bool ElementIs(String normalName, String @namespace) {
            return tag.NormalName().Equals(normalName) && tag.Namespace().Equals(@namespace);
        }

        /// <summary>Change (rename) the tag of this element.</summary>
        /// <remarks>
        /// Change (rename) the tag of this element. For example, convert a
        /// <c>&lt;span&gt;</c>
        /// to a
        /// <c>&lt;div&gt;</c>
        /// with
        /// <c>el.tagName("div");</c>.
        /// </remarks>
        /// <param name="tagName">new tag name for this element</param>
        /// <returns>this element, for chaining</returns>
        /// <seealso cref="Org.Jsoup.Select.Elements.TagName(System.String)"/>
        public virtual Org.Jsoup.Nodes.Element TagName(String tagName) {
            return TagName(tagName, tag.Namespace());
        }

        /// <summary>Change (rename) the tag of this element.</summary>
        /// <remarks>
        /// Change (rename) the tag of this element. For example, convert a
        /// <c>&lt;span&gt;</c>
        /// to a
        /// <c>&lt;div&gt;</c>
        /// with
        /// <c>el.tagName("div");</c>.
        /// </remarks>
        /// <param name="tagName">new tag name for this element</param>
        /// <param name="namespace">the new namespace for this element</param>
        /// <returns>this element, for chaining</returns>
        /// <seealso cref="Org.Jsoup.Select.Elements.TagName(System.String)"/>
        public virtual Org.Jsoup.Nodes.Element TagName(String tagName, String @namespace) {
            Validate.NotEmptyParam((String)tagName, "tagName");
            Validate.NotEmptyParam((String)@namespace, "namespace");
            Org.Jsoup.Parser.Parser parser = NodeUtils.Parser(this);
            tag = parser.TagSet().ValueOf(tagName, @namespace, parser.Settings());
            // maintains the case option of the original parse
            return this;
        }

        /// <summary>Get the Tag for this element.</summary>
        /// <returns>the tag object</returns>
        public virtual Org.Jsoup.Parser.Tag Tag() {
            return tag;
        }

        /// <summary>Change the Tag of this element.</summary>
        /// <param name="tag">the new tag</param>
        /// <returns>this element, for chaining</returns>
        /// <since>1.20.1</since>
        public virtual Org.Jsoup.Nodes.Element Tag(Org.Jsoup.Parser.Tag tag) {
            Validate.NotNull(tag);
            this.tag = tag;
            return this;
        }

        /// <summary>Test if this element is a block-level element.</summary>
        /// <remarks>
        /// Test if this element is a block-level element. (E.g.
        /// <c>&lt;div&gt; == true</c>
        /// or an inline element
        /// <c>&lt;span&gt; == false</c>
        /// ).
        /// </remarks>
        /// <returns>true if block, false if not (and thus inline)</returns>
        public virtual bool IsBlock() {
            return tag.IsBlock();
        }

        /// <summary>
        /// Get the
        /// <c>id</c>
        /// attribute of this element.
        /// </summary>
        /// <returns>The id attribute, if present, or an empty string if not.</returns>
        public virtual String Id() {
            return attributes != null ? attributes.GetIgnoreCase("id") : "";
        }

        /// <summary>
        /// Set the
        /// <paramref name="id"/>
        /// attribute of this element.
        /// </summary>
        /// <param name="id">the ID value to use</param>
        /// <returns>this Element, for chaining</returns>
        public virtual Org.Jsoup.Nodes.Element Id(String id) {
            Validate.NotNull(id);
            Attr("id", id);
            return this;
        }

        /// <summary>Set an attribute value on this element.</summary>
        /// <remarks>
        /// Set an attribute value on this element. If this element already has an attribute with the
        /// key, its value is updated; otherwise, a new attribute is added.
        /// </remarks>
        /// <returns>this element</returns>
        public override Node Attr(String attributeKey, String attributeValue) {
            base.Attr(attributeKey, attributeValue);
            return this;
        }

        /// <summary>Set a boolean attribute value on this element.</summary>
        /// <remarks>
        /// Set a boolean attribute value on this element. Setting to <c>true</c> sets the attribute value to "" and
        /// marks the attribute as boolean so no value is written out. Setting to <c>false</c> removes the attribute
        /// with the same key if it exists.
        /// </remarks>
        /// <param name="attributeKey">the attribute key</param>
        /// <param name="attributeValue">the attribute value</param>
        /// <returns>this element</returns>
        public virtual Org.Jsoup.Nodes.Element Attr(String attributeKey, bool attributeValue) {
            Attributes().Put(attributeKey, attributeValue);
            return this;
        }

        /// <summary>Get an Attribute by key.</summary>
        /// <remarks>
        /// Get an Attribute by key. Changes made via
        /// <see cref="Attribute.SetKey(System.String)"/>
        /// ,
        /// <see cref="Attribute.SetValue(System.String)"/>
        /// etc
        /// will cascade back to this Element.
        /// </remarks>
        /// <param name="key">the (case-sensitive) attribute key</param>
        /// <returns>the Attribute for this key, or null if not present.</returns>
        /// <since>1.17.2</since>
        public virtual Org.Jsoup.Nodes.Attribute Attribute(String key) {
            return HasAttributes() ? Attributes().Attribute(key) : null;
        }

        /// <summary>Get this element's HTML5 custom data attributes.</summary>
        /// <remarks>
        /// Get this element's HTML5 custom data attributes. Each attribute in the element that has a key
        /// starting with "data-" is included the dataset.
        /// <para />
        /// E.g., the element
        /// <c>&lt;div data-package="jsoup" data-language="Java" class="group"&gt;...</c>
        /// has the dataset
        /// <c>package=jsoup, language=java</c>.
        /// <para />
        /// This map is a filtered view of the element's attribute map. Changes to one map (add, remove, update) are reflected
        /// in the other map.
        /// <para />
        /// You can find elements that have data attributes using the
        /// <c>[^data-]</c>
        /// attribute key prefix selector.
        /// </remarks>
        /// <returns>
        /// a map of
        /// <c>key=value</c>
        /// custom data attributes.
        /// </returns>
        public virtual IDictionary<String, String> Dataset() {
            return Attributes().GetDataset();
        }

        public sealed override Node Parent() {
            return (Org.Jsoup.Nodes.Element)parentNode;
        }

        /// <summary>Get this element's parent and ancestors, up to the document root.</summary>
        /// <returns>this element's stack of parents, starting with the closest first.</returns>
        public virtual Elements Parents() {
            Elements parents = new Elements();
            Org.Jsoup.Nodes.Element parent = ((Org.Jsoup.Nodes.Element)this.Parent());
            while (parent != null && !parent.NameIs("#root")) {
                iText.Sharpen.Runtime.JavaList.Add(parents, parent);
                parent = (Org.Jsoup.Nodes.Element)((Org.Jsoup.Nodes.Element)parent.Parent());
            }
            return parents;
        }

        /// <summary>Get a child element of this element, by its 0-based index number.</summary>
        /// <remarks>
        /// Get a child element of this element, by its 0-based index number.
        /// <para />
        /// Note that an element can have both mixed Nodes and Elements as children. This method inspects
        /// a filtered list of children that are elements, and the index is based on that filtered list.
        /// 
        /// </remarks>
        /// <param name="index">the index number of the element to retrieve</param>
        /// <returns>
        /// the child element, if it exists, otherwise throws an
        /// <c>IndexOutOfBoundsException</c>
        /// </returns>
        /// <seealso cref="Node.ChildNode(int)"/>
        public virtual Org.Jsoup.Nodes.Element Child(int index) {
            Validate.IsTrue(index >= 0, "Index must be >= 0");
            IList<Org.Jsoup.Nodes.Element> cached = CachedChildren();
            if (cached != null) {
                return cached[index];
            }
            // otherwise, iter on elementChild; saves creating list
            int size = childNodes.Count;
            int i = 0;
            int e = 0;
            for (; i < size; i++) {
                // direct iter is faster than chasing firstElSib, nextElSibd
                Node node = childNodes[i];
                if (node is Org.Jsoup.Nodes.Element) {
                    if (e++ == index) {
                        return (Org.Jsoup.Nodes.Element)node;
                    }
                }
            }
            throw new ArgumentOutOfRangeException(null, "No child at index: " + index);
        }

        /// <summary>Get the number of child nodes of this element that are elements.</summary>
        /// <remarks>
        /// Get the number of child nodes of this element that are elements.
        /// <para />
        /// This method works on the same filtered list like
        /// <see cref="Child(int)"/>
        /// . Use
        /// <see cref="Node.ChildNodes()"/>
        /// and
        /// <see cref="ChildNodeSize()"/>
        /// to get the unfiltered Nodes (e.g. includes TextNodes etc.)
        /// 
        /// </remarks>
        /// <returns>the number of child nodes that are elements</returns>
        /// <seealso cref="Children()"/>
        /// <seealso cref="Child(int)"/>
        public virtual int ChildrenSize() {
            if (ChildNodeSize() == 0) {
                return 0;
            }
            return ChildElementsList().Count;
        }

        // gets children into cache; faster subsequent child(i) if unmodified
        /// <summary>Get this element's child elements.</summary>
        /// <remarks>
        /// Get this element's child elements.
        /// <para />
        /// This is effectively a filter on
        /// <see cref="Node.ChildNodes()"/>
        /// to get Element nodes.
        /// 
        /// </remarks>
        /// <returns>child elements. If this element has no children, returns an empty list.</returns>
        /// <seealso cref="Node.ChildNodes()"/>
        public virtual Elements Children() {
            return new Elements(ChildElementsList());
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Maintains a shadow copy of this element's child elements.</summary>
        /// <remarks>Maintains a shadow copy of this element's child elements. If the nodelist is changed, this cache is invalidated.
        ///     </remarks>
        /// <returns>a list of child elements</returns>
        internal virtual IList<Org.Jsoup.Nodes.Element> ChildElementsList() {
            if (ChildNodeSize() == 0) {
                return EmptyChildren;
            }
            // short circuit creating empty
            // set atomically, so works in multi-thread. Calling methods look like reads, so should be thread-safe
            lock (childNodes) {
                // sync vs re-entrant lock, to save another field
                IList<Org.Jsoup.Nodes.Element> children = CachedChildren();
                if (children == null) {
                    children = FilterNodes<Org.Jsoup.Nodes.Element>();
                    StashChildren(children);
                }
                return children;
            }
        }
//\endcond

        private const String childElsKey = "jsoup.childEls";

        private const String childElsMod = "jsoup.childElsMod";

//\cond DO_NOT_DOCUMENT
        /// <summary>returns the cached child els, if they exist, and the modcount of our childnodes matches the stashed modcount
        ///     </summary>
        internal virtual IList<Org.Jsoup.Nodes.Element> CachedChildren() {
            if (attributes == null || !attributes.HasUserData()) {
                return null;
            }
            // don't create empty userdata
            IDictionary<String, Object> userData = attributes.UserData();
            JavaWeakReference<IList<Org.Jsoup.Nodes.Element>> @ref = (JavaWeakReference<IList<Org.Jsoup.Nodes.Element>
                >)iText.Sharpen.Runtime.JavaMap.Get(userData, childElsKey);
            if (@ref != null) {
                IList<Org.Jsoup.Nodes.Element> els = @ref.Target;
                if (els != null) {
                    int? modCount = (int?)iText.Sharpen.Runtime.JavaMap.Get(userData, childElsMod);
                    if (modCount != null && (int)modCount == childNodes.ModCount()) {
                        return els;
                    }
                }
            }
            return null;
        }
//\endcond

        /// <summary>caches the child els into the Attribute user data.</summary>
        private void StashChildren(IList<Org.Jsoup.Nodes.Element> els) {
            IDictionary<String, Object> userData = Attributes().UserData();
            JavaWeakReference<IList<Org.Jsoup.Nodes.Element>> @ref = new JavaWeakReference<IList<Org.Jsoup.Nodes.Element
                >>(els);
            iText.Sharpen.Runtime.JavaMap.Put(userData, childElsKey, @ref);
            iText.Sharpen.Runtime.JavaMap.Put(userData, childElsMod, childNodes.ModCount());
        }

        /// <summary>Returns a Stream of this Element and all of its descendant Elements.</summary>
        /// <remarks>Returns a Stream of this Element and all of its descendant Elements. The stream has document order.
        ///     </remarks>
        /// <returns>a stream of this element and its descendants.</returns>
        /// <seealso cref="Node.NodeStream()"/>
        /// <since>1.17.1</since>
        public virtual IEnumerable<Org.Jsoup.Nodes.Element> Stream() {
            return NodeUtils.Stream<Org.Jsoup.Nodes.Element>(this);
        }

        private IList<T> FilterNodes<T>() {
            System.Type clazz = typeof(T);
            return childNodes.Where((arg0) => clazz.IsInstanceOfType(arg0)).Select((arg0) => (T)(object)arg0).ToList();
        }

        /// <summary>Get this element's child text nodes.</summary>
        /// <remarks>
        /// Get this element's child text nodes. The list is unmodifiable but the text nodes may be manipulated.
        /// <para />
        /// This is effectively a filter on
        /// <see cref="Node.ChildNodes()"/>
        /// to get Text nodes.
        /// </remarks>
        /// <returns>
        /// child text nodes. If this element has no text nodes, returns an
        /// empty list.
        /// 
        /// For example, with the input HTML:
        /// <c>&lt;p&gt;One &lt;span&gt;Two&lt;/span&gt; Three &lt;br&gt; Four&lt;/p&gt;</c>
        /// with the
        /// <c>p</c>
        /// element selected:
        /// <list type="bullet">
        /// <item><description>
        /// <c>p.text()</c>
        /// =
        /// <c>"One Two Three Four"</c>
        /// 
        /// </description></item>
        /// <item><description>
        /// <c>p.ownText()</c>
        /// =
        /// <c>"One Three Four"</c>
        /// 
        /// </description></item>
        /// <item><description>
        /// <c>p.children()</c>
        /// =
        /// <c>Elements[&lt;span&gt;, &lt;br&gt;]</c>
        /// 
        /// </description></item>
        /// <item><description>
        /// <c>p.childNodes()</c>
        /// =
        /// <c>List&lt;Node&gt;["One ", &lt;span&gt;, " Three ", &lt;br&gt;, " Four"]</c>
        /// 
        /// </description></item>
        /// <item><description>
        /// <c>p.textNodes()</c>
        /// =
        /// <c>List&lt;TextNode&gt;["One ", " Three ", " Four"]</c>
        /// 
        /// </description></item>
        /// </list>
        /// </returns>
        public virtual IList<TextNode> TextNodes() {
            return FilterNodes<TextNode>();
        }

        /// <summary>Get this element's child data nodes.</summary>
        /// <remarks>
        /// Get this element's child data nodes. The list is unmodifiable but the data nodes may be manipulated.
        /// <para />
        /// This is effectively a filter on
        /// <see cref="Node.ChildNodes()"/>
        /// to get Data nodes.
        /// 
        /// </remarks>
        /// <returns>
        /// child data nodes. If this element has no data nodes, returns an
        /// empty list.
        /// </returns>
        /// <seealso cref="Data()"/>
        public virtual IList<DataNode> DataNodes() {
            return FilterNodes<DataNode>();
        }

        /// <summary>
        /// Find elements that match the
        /// <see cref="Org.Jsoup.Select.Selector"/>
        /// CSS query, with this element as the starting context.
        /// </summary>
        /// <remarks>
        /// Find elements that match the
        /// <see cref="Org.Jsoup.Select.Selector"/>
        /// CSS query, with this element as the starting context. Matched elements
        /// may include this element, or any of its descendents.
        /// <para />If the query starts with a combinator (e.g.
        /// <c>*</c>
        /// or
        /// <c>&gt;</c>
        /// ), that will combine to this element.
        /// <para />This method is generally more powerful to use than the DOM-type
        /// <c>getElementBy*</c>
        /// methods, because
        /// multiple filters can be combined, e.g.:
        /// <list type="bullet">
        /// <item><description>
        /// <c>el.select("a[href]")</c>
        /// - finds links (
        /// <c>a</c>
        /// tags with
        /// <c>href</c>
        /// attributes)
        /// </description></item>
        /// <item><description>
        /// <c>el.select("a[href*=example.com]")</c>
        /// - finds links pointing to example.com (loosely)
        /// </description></item>
        /// <item><description>
        /// <c>el.select("* div")</c>
        /// - finds all divs that descend from this element (and excludes this element)
        /// </description></item>
        /// <item><description>
        /// <c>el.select("&gt; div")</c>
        /// - finds all divs that are direct children of this element (and excludes this element)
        /// </description></item>
        /// </list>
        /// <para />See the query syntax documentation in
        /// <see cref="Org.Jsoup.Select.Selector"/>.
        /// <para />Also known as
        /// <c>querySelectorAll()</c>
        /// in the Web DOM.
        /// </remarks>
        /// <param name="cssQuery">
        /// a
        /// <see cref="Org.Jsoup.Select.Selector"/>
        /// CSS-like query
        /// </param>
        /// <returns>
        /// an
        /// <see cref="Org.Jsoup.Select.Elements"/>
        /// list containing elements that match the query (empty if none match)
        /// </returns>
        /// <seealso cref="Org.Jsoup.Select.Selector">selector query syntax</seealso>
        /// <seealso cref="Select(Org.Jsoup.Select.Evaluator)"/>
        public virtual Elements Select(String cssQuery) {
            return Selector.Select(cssQuery, this);
        }

        /// <summary>Find elements that match the supplied Evaluator.</summary>
        /// <remarks>
        /// Find elements that match the supplied Evaluator. This has the same functionality as
        /// <see cref="Select(System.String)"/>
        /// , but
        /// may be useful if you are running the same query many times (on many documents) and want to save the overhead of
        /// repeatedly parsing the CSS query.
        /// </remarks>
        /// <param name="evaluator">an element evaluator</param>
        /// <returns>
        /// an
        /// <see cref="Org.Jsoup.Select.Elements"/>
        /// list containing elements that match the query (empty if none match)
        /// </returns>
        /// <seealso cref="Org.Jsoup.Select.Selector.EvaluatorOf(System.String)"/>
        public virtual Elements Select(Evaluator evaluator) {
            return Selector.Select(evaluator, this);
        }

        /// <summary>
        /// Selects elements from the given root that match the specified
        /// <see cref="Org.Jsoup.Select.Selector"/>
        /// CSS query, with this element as the
        /// starting context, and returns them as a lazy Stream.
        /// </summary>
        /// <remarks>
        /// Selects elements from the given root that match the specified
        /// <see cref="Org.Jsoup.Select.Selector"/>
        /// CSS query, with this element as the
        /// starting context, and returns them as a lazy Stream. Matched elements may include this element, or any of its
        /// children.
        /// <para />
        /// Unlike
        /// <see cref="Select(System.String)"/>
        /// , which returns a complete list of all matching elements, this method returns a
        /// <see cref="System.Linq.Stream{T}"/>
        /// that processes elements lazily as they are needed. The stream operates in a "pull" model — elements
        /// are fetched from the root as the stream is traversed. You can use standard
        /// <c>Stream</c>
        /// operations such as
        /// <c>filter</c>
        /// ,
        /// <c>map</c>
        /// , or
        /// <c>findFirst</c>
        /// to process elements on demand.
        /// 
        /// </remarks>
        /// <param name="cssQuery">
        /// a
        /// <see cref="Org.Jsoup.Select.Selector"/>
        /// CSS-like query
        /// </param>
        /// <returns>
        /// a
        /// <see cref="System.Linq.Stream{T}"/>
        /// containing elements that match the query (empty if none match)
        /// </returns>
        /// <seealso cref="Org.Jsoup.Select.Selector">selector query syntax</seealso>
        /// <seealso cref="SelectStream(Org.Jsoup.Select.Evaluator)"/>
        /// <since>1.19.1</since>
        public virtual IEnumerable<Org.Jsoup.Nodes.Element> SelectStream(String cssQuery) {
            return Selector.SelectStream(cssQuery, this);
        }

        /// <summary>Find a Stream of elements that match the supplied Evaluator.</summary>
        /// <param name="evaluator">an element Evaluator</param>
        /// <returns>
        /// a
        /// <see cref="System.Linq.Stream{T}"/>
        /// containing elements that match the query (empty if none match)
        /// </returns>
        /// <seealso cref="Org.Jsoup.Select.Selector.EvaluatorOf(System.String)"/>
        /// <since>1.19.1</since>
        public virtual IEnumerable<Org.Jsoup.Nodes.Element> SelectStream(Evaluator evaluator) {
            return Selector.SelectStream(evaluator, this);
        }

        /// <summary>
        /// Find the first Element that matches the
        /// <see cref="Org.Jsoup.Select.Selector"/>
        /// CSS query, with this element as the starting context.
        /// </summary>
        /// <remarks>
        /// Find the first Element that matches the
        /// <see cref="Org.Jsoup.Select.Selector"/>
        /// CSS query, with this element as the starting context.
        /// <para />This is effectively the same as calling
        /// <c>element.select(query).first()</c>
        /// , but is more efficient as query
        /// execution stops on the first hit.
        /// <para />Also known as
        /// <c>querySelector()</c>
        /// in the Web DOM.
        /// </remarks>
        /// <param name="cssQuery">
        /// cssQuery a
        /// <see cref="Org.Jsoup.Select.Selector"/>
        /// CSS-like query
        /// </param>
        /// <returns>
        /// the first matching element, or <b>
        /// <see langword="null"/>
        /// </b> if there is no match.
        /// </returns>
        /// <seealso cref="ExpectFirst(System.String)"/>
        public virtual Org.Jsoup.Nodes.Element SelectFirst(String cssQuery) {
            return Selector.SelectFirst(cssQuery, this);
        }

        /// <summary>
        /// Finds the first Element that matches the supplied Evaluator, with this element as the starting context, or
        /// <see langword="null"/>
        /// if none match.
        /// </summary>
        /// <param name="evaluator">an element evaluator</param>
        /// <returns>
        /// the first matching element (walking down the tree, starting from this element), or
        /// <see langword="null"/>
        /// if none
        /// match.
        /// </returns>
        public virtual Org.Jsoup.Nodes.Element SelectFirst(Evaluator evaluator) {
            return Collector.FindFirst(evaluator, this);
        }

        /// <summary>
        /// Just like
        /// <see cref="SelectFirst(System.String)"/>
        /// , but if there is no match, throws an
        /// <see cref="System.ArgumentException"/>.
        /// </summary>
        /// <remarks>
        /// Just like
        /// <see cref="SelectFirst(System.String)"/>
        /// , but if there is no match, throws an
        /// <see cref="System.ArgumentException"/>
        /// . This
        /// is useful if you want to simply abort processing on a failed match.
        /// </remarks>
        /// <param name="cssQuery">
        /// a
        /// <see cref="Org.Jsoup.Select.Selector"/>
        /// CSS-like query
        /// </param>
        /// <returns>the first matching element</returns>
        /// <since>1.15.2</since>
        public virtual Org.Jsoup.Nodes.Element ExpectFirst(String cssQuery) {
            return Validate.ExpectNotNull((Org.Jsoup.Nodes.Element)Selector.SelectFirst(cssQuery, this), ((Org.Jsoup.Nodes.Element
                )Parent()) != null ? "No elements matched the query '%s' on element '%s'." : "No elements matched the query '%s' in the document."
                , cssQuery, this.TagName());
        }

        /// <summary>
        /// Find nodes that match the supplied
        /// <see cref="Org.Jsoup.Select.Evaluator"/>
        /// , with this element as the starting context.
        /// </summary>
        /// <remarks>
        /// Find nodes that match the supplied
        /// <see cref="Org.Jsoup.Select.Evaluator"/>
        /// , with this element as the starting context. Matched
        /// nodes may include this element, or any of its descendents.
        /// </remarks>
        /// <param name="evaluator">an evaluator</param>
        /// <returns>a list of nodes that match the query (empty if none match)</returns>
        /// <since>1.21.1</since>
        public virtual Org.Jsoup.Select.Nodes<Node> SelectNodes(Evaluator evaluator) {
            return SelectNodes<Node>(evaluator);
        }

        /// <summary>
        /// Find nodes that match the supplied
        /// <see cref="Org.Jsoup.Select.Selector"/>
        /// CSS query, with this element as the starting context.
        /// </summary>
        /// <remarks>
        /// Find nodes that match the supplied
        /// <see cref="Org.Jsoup.Select.Selector"/>
        /// CSS query, with this element as the starting context. Matched
        /// nodes may include this element, or any of its descendents.
        /// <para />To select leaf nodes, the query should specify the node type, e.g.
        /// <c>::text</c>
        /// ,
        /// <c>::comment</c>
        /// ,
        /// <c>::data</c>
        /// ,
        /// <c>::leafnode</c>.
        /// </remarks>
        /// <param name="cssQuery">
        /// a
        /// <see cref="Org.Jsoup.Select.Selector"/>
        /// CSS query
        /// </param>
        /// <returns>a list of nodes that match the query (empty if none match)</returns>
        /// <since>1.21.1</since>
        public virtual Org.Jsoup.Select.Nodes<Node> SelectNodes(String cssQuery) {
            return SelectNodes<Node>(cssQuery);
        }

        /// <summary>Find nodes that match the supplied Evaluator, with this element as the starting context.</summary>
        /// <remarks>
        /// Find nodes that match the supplied Evaluator, with this element as the starting context. Matched
        /// nodes may include this element, or any of its descendents.
        /// </remarks>
        /// <param name="evaluator">an evaluator</param>
        /// <typeparam name="T">the type of node to collect</typeparam>
        /// <returns>a list of nodes that match the query (empty if none match)</returns>
        /// <since>1.21.1</since>
        public virtual Org.Jsoup.Select.Nodes<T> SelectNodes<T>(Evaluator evaluator)
            where T : Node {
            System.Type type = typeof(T);
            Validate.NotNull(evaluator);
            return Collector.CollectNodes<T>(evaluator, this);
        }

        /// <summary>
        /// Find nodes that match the supplied
        /// <see cref="Org.Jsoup.Select.Selector"/>
        /// CSS query, with this element as the starting context.
        /// </summary>
        /// <remarks>
        /// Find nodes that match the supplied
        /// <see cref="Org.Jsoup.Select.Selector"/>
        /// CSS query, with this element as the starting context. Matched
        /// nodes may include this element, or any of its descendents.
        /// <para />To select specific node types, use
        /// <c>::text</c>
        /// ,
        /// <c>::comment</c>
        /// ,
        /// <c>::leafnode</c>
        /// , etc. For example, to
        /// select all text nodes under
        /// <c>p</c>
        /// elements:
        /// <pre>    Nodes&lt;TextNode&gt; textNodes = doc.selectNodes("p ::text", TextNode.class);</pre>
        /// </remarks>
        /// <param name="cssQuery">
        /// a
        /// <see cref="Org.Jsoup.Select.Selector"/>
        /// CSS query
        /// </param>
        /// <typeparam name="T">the type of node to collect</typeparam>
        /// <returns>a list of nodes that match the query (empty if none match)</returns>
        /// <since>1.21.1</since>
        public virtual Org.Jsoup.Select.Nodes<T> SelectNodes<T>(String cssQuery)
            where T : Node {
            System.Type type = typeof(T);
            Validate.NotEmpty((String)cssQuery);
            return SelectNodes<T>(Selector.EvaluatorOf(cssQuery));
        }

        /// <summary>
        /// Find the first Node that matches the
        /// <see cref="Org.Jsoup.Select.Selector"/>
        /// CSS query, with this element as the starting context.
        /// </summary>
        /// <remarks>
        /// Find the first Node that matches the
        /// <see cref="Org.Jsoup.Select.Selector"/>
        /// CSS query, with this element as the starting context.
        /// <para />This is effectively the same as calling
        /// <c>element.selectNodes(query).first()</c>
        /// , but is more efficient as
        /// query
        /// execution stops on the first hit.
        /// <para />Also known as
        /// <c>querySelector()</c>
        /// in the Web DOM.
        /// </remarks>
        /// <param name="cssQuery">
        /// cssQuery a
        /// <see cref="Org.Jsoup.Select.Selector"/>
        /// CSS-like query
        /// </param>
        /// <returns>
        /// the first matching node, or <b>
        /// <see langword="null"/>
        /// </b> if there is no match.
        /// </returns>
        /// <since>1.21.1</since>
        /// <seealso cref="ExpectFirst(System.String)"/>
        public virtual T SelectFirstNode<T>(String cssQuery)
            where T : Node {
            System.Type type = typeof(T);
            return SelectFirstNode<T>(Selector.EvaluatorOf(cssQuery));
        }

        /// <summary>
        /// Finds the first Node that matches the supplied Evaluator, with this element as the starting context, or
        /// <see langword="null"/>
        /// if none match.
        /// </summary>
        /// <param name="evaluator">an element evaluator</param>
        /// <returns>
        /// the first matching node (walking down the tree, starting from this element), or
        /// <see langword="null"/>
        /// if none
        /// match.
        /// </returns>
        /// <since>1.21.1</since>
        public virtual T SelectFirstNode<T>(Evaluator evaluator)
            where T : Node {
            System.Type type = typeof(T);
            return Collector.FindFirstNode<T>(evaluator, this);
        }

        /// <summary>
        /// Just like
        /// <see cref="SelectFirstNode{T}(System.String, System.Type{T})"/>
        /// , but if there is no match, throws an
        /// <see cref="System.ArgumentException"/>.
        /// </summary>
        /// <remarks>
        /// Just like
        /// <see cref="SelectFirstNode{T}(System.String, System.Type{T})"/>
        /// , but if there is no match, throws an
        /// <see cref="System.ArgumentException"/>
        /// . This is useful if you want to simply abort processing on a failed match.
        /// </remarks>
        /// <param name="cssQuery">
        /// a
        /// <see cref="Org.Jsoup.Select.Selector"/>
        /// CSS-like query
        /// </param>
        /// <returns>the first matching node</returns>
        /// <since>1.21.1</since>
        public virtual T ExpectFirstNode<T>(String cssQuery)
            where T : Node {
            System.Type type = typeof(T);
            return Validate.ExpectNotNull(SelectFirstNode<T>(cssQuery), ((Org.Jsoup.Nodes.Element)Parent()) != null ? 
                "No nodes matched the query '%s' on element '%s'." : "No nodes matched the query '%s' in the document."
                , cssQuery, this.TagName());
        }

        /// <summary>
        /// Checks if this element matches the given
        /// <see cref="Org.Jsoup.Select.Selector"/>
        /// CSS query.
        /// </summary>
        /// <remarks>
        /// Checks if this element matches the given
        /// <see cref="Org.Jsoup.Select.Selector"/>
        /// CSS query. Also knows as
        /// <c>matches()</c>
        /// in the Web
        /// DOM.
        /// </remarks>
        /// <param name="cssQuery">
        /// a
        /// <see cref="Org.Jsoup.Select.Selector"/>
        /// CSS query
        /// </param>
        /// <returns>if this element matches the query</returns>
        public virtual bool Is(String cssQuery) {
            return Is(Selector.EvaluatorOf(cssQuery));
        }

        /// <summary>Check if this element matches the given evaluator.</summary>
        /// <param name="evaluator">an element evaluator</param>
        /// <returns>if this element matches</returns>
        public virtual bool Is(Evaluator evaluator) {
            return evaluator.GetMatches(((Org.Jsoup.Nodes.Element)this.Root()), this);
        }

        /// <summary>Find the closest element up the tree of parents that matches the specified CSS query.</summary>
        /// <remarks>
        /// Find the closest element up the tree of parents that matches the specified CSS query. Will return itself, an
        /// ancestor, or
        /// <see langword="null"/>
        /// if there is no such matching element.
        /// </remarks>
        /// <param name="cssQuery">
        /// a
        /// <see cref="Org.Jsoup.Select.Selector"/>
        /// CSS query
        /// </param>
        /// <returns>
        /// the closest ancestor element (possibly itself) that matches the provided evaluator.
        /// <see langword="null"/>
        /// if not
        /// found.
        /// </returns>
        public virtual Org.Jsoup.Nodes.Element Closest(String cssQuery) {
            return Closest(Selector.EvaluatorOf(cssQuery));
        }

        /// <summary>Find the closest element up the tree of parents that matches the specified evaluator.</summary>
        /// <remarks>
        /// Find the closest element up the tree of parents that matches the specified evaluator. Will return itself, an
        /// ancestor, or
        /// <see langword="null"/>
        /// if there is no such matching element.
        /// </remarks>
        /// <param name="evaluator">a query evaluator</param>
        /// <returns>
        /// the closest ancestor element (possibly itself) that matches the provided evaluator.
        /// <see langword="null"/>
        /// if not
        /// found.
        /// </returns>
        public virtual Org.Jsoup.Nodes.Element Closest(Evaluator evaluator) {
            Validate.NotNull(evaluator);
            Org.Jsoup.Nodes.Element el = this;
            Org.Jsoup.Nodes.Element root = ((Org.Jsoup.Nodes.Element)Root());
            do {
                if (evaluator.GetMatches(root, el)) {
                    return el;
                }
                el = (Org.Jsoup.Nodes.Element)((Org.Jsoup.Nodes.Element)el.Parent());
            }
            while (el != null);
            return null;
        }

        /// <summary>Insert a node to the end of this Element's children.</summary>
        /// <remarks>Insert a node to the end of this Element's children. The incoming node will be re-parented.</remarks>
        /// <param name="child">node to add.</param>
        /// <returns>this Element, for chaining</returns>
        /// <seealso cref="PrependChild(Node)"/>
        /// <seealso cref="InsertChildren(int, System.Collections.Generic.ICollection{E})"/>
        public virtual Org.Jsoup.Nodes.Element AppendChild(Node child) {
            Validate.NotNull(child);
            // was - Node#addChildren(child). short-circuits an array create and a loop.
            ReparentChild(child);
            EnsureChildNodes();
            iText.Sharpen.Runtime.JavaList.Add(childNodes, child);
            child.SetSiblingIndex(childNodes.Count - 1);
            return this;
        }

        /// <summary>Insert the given nodes to the end of this Element's children.</summary>
        /// <param name="children">nodes to add</param>
        /// <returns>this Element, for chaining</returns>
        /// <seealso cref="InsertChildren(int, System.Collections.Generic.ICollection{E})"/>
        public virtual Org.Jsoup.Nodes.Element AppendChildren<_T0>(ICollection<_T0> children)
            where _T0 : Node {
            InsertChildren(-1, children);
            return this;
        }

        /// <summary>Add this element to the supplied parent element, as its next child.</summary>
        /// <param name="parent">element to which this element will be appended</param>
        /// <returns>this element, so that you can continue modifying the element</returns>
        public virtual Org.Jsoup.Nodes.Element AppendTo(Org.Jsoup.Nodes.Element parent) {
            Validate.NotNull(parent);
            parent.AppendChild(this);
            return this;
        }

        /// <summary>Add a node to the start of this element's children.</summary>
        /// <param name="child">node to add.</param>
        /// <returns>this element, so that you can add more child nodes or elements.</returns>
        public virtual Org.Jsoup.Nodes.Element PrependChild(Node child) {
            Validate.NotNull(child);
            AddChildren(0, child);
            return this;
        }

        /// <summary>Insert the given nodes to the start of this Element's children.</summary>
        /// <param name="children">nodes to add</param>
        /// <returns>this Element, for chaining</returns>
        /// <seealso cref="InsertChildren(int, System.Collections.Generic.ICollection{E})"/>
        public virtual Org.Jsoup.Nodes.Element PrependChildren<_T0>(ICollection<_T0> children)
            where _T0 : Node {
            InsertChildren(0, children);
            return this;
        }

        /// <summary>Inserts the given child nodes into this element at the specified index.</summary>
        /// <remarks>
        /// Inserts the given child nodes into this element at the specified index. Current nodes will be shifted to the
        /// right. The inserted nodes will be moved from their current parent. To prevent moving, copy the nodes first.
        /// </remarks>
        /// <param name="index">
        /// 0-based index to insert children at. Specify
        /// <c>0</c>
        /// to insert at the start,
        /// <c>-1</c>
        /// at the
        /// end
        /// </param>
        /// <param name="children">child nodes to insert</param>
        /// <returns>this element, for chaining.</returns>
        public virtual Org.Jsoup.Nodes.Element InsertChildren<_T0>(int index, ICollection<_T0> children)
            where _T0 : Node {
            Validate.NotNull(children, "Children collection to be inserted must not be null.");
            int currentSize = ChildNodeSize();
            if (index < 0) {
                index += currentSize + 1;
            }
            // roll around
            Validate.IsTrue(index >= 0 && index <= currentSize, "Insert position out of bounds.");
            AddChildren(index, iText.Sharpen.Runtime.JavaCollections.ToArray<Node>(children, new Node[0]));
            return this;
        }

        /// <summary>Inserts the given child nodes into this element at the specified index.</summary>
        /// <remarks>
        /// Inserts the given child nodes into this element at the specified index. Current nodes will be shifted to the
        /// right. The inserted nodes will be moved from their current parent. To prevent moving, copy the nodes first.
        /// </remarks>
        /// <param name="index">
        /// 0-based index to insert children at. Specify
        /// <c>0</c>
        /// to insert at the start,
        /// <c>-1</c>
        /// at the
        /// end
        /// </param>
        /// <param name="children">child nodes to insert</param>
        /// <returns>this element, for chaining.</returns>
        public virtual Org.Jsoup.Nodes.Element InsertChildren(int index, params Node[] children) {
            Validate.NotNull(children, "Children collection to be inserted must not be null.");
            int currentSize = ChildNodeSize();
            if (index < 0) {
                index += currentSize + 1;
            }
            // roll around
            Validate.IsTrue(index >= 0 && index <= currentSize, "Insert position out of bounds.");
            AddChildren(index, children);
            return this;
        }

        /// <summary>Create a new element by tag name, and add it as this Element's last child.</summary>
        /// <param name="tagName">
        /// the name of the tag (e.g.
        /// <c>div</c>
        /// ).
        /// </param>
        /// <returns>
        /// the new element, to allow you to add content to it, e.g.:
        /// <c>parent.appendElement("h1").attr("id", "header").text("Welcome");</c>
        /// </returns>
        public virtual Org.Jsoup.Nodes.Element AppendElement(String tagName) {
            return AppendElement(tagName, tag.Namespace());
        }

        /// <summary>Create a new element by tag name and namespace, add it as this Element's last child.</summary>
        /// <param name="tagName">
        /// the name of the tag (e.g.
        /// <c>div</c>
        /// ).
        /// </param>
        /// <param name="namespace">
        /// the namespace of the tag (e.g.
        /// <see cref="Org.Jsoup.Parser.Parser.NamespaceHtml"/>
        /// )
        /// </param>
        /// <returns>the new element, in the specified namespace</returns>
        public virtual Org.Jsoup.Nodes.Element AppendElement(String tagName, String @namespace) {
            Org.Jsoup.Parser.Parser parser = NodeUtils.Parser(this);
            Org.Jsoup.Nodes.Element child = new Org.Jsoup.Nodes.Element(parser.TagSet().ValueOf(tagName, @namespace, parser
                .Settings()), BaseUri());
            AppendChild(child);
            return child;
        }

        /// <summary>Create a new element by tag name, and add it as this Element's first child.</summary>
        /// <param name="tagName">
        /// the name of the tag (e.g.
        /// <c>div</c>
        /// ).
        /// </param>
        /// <returns>
        /// the new element, to allow you to add content to it, e.g.:
        /// <c>parent.prependElement("h1").attr("id", "header").text("Welcome");</c>
        /// </returns>
        public virtual Org.Jsoup.Nodes.Element PrependElement(String tagName) {
            return PrependElement(tagName, tag.Namespace());
        }

        /// <summary>Create a new element by tag name and namespace, and add it as this Element's first child.</summary>
        /// <param name="tagName">
        /// the name of the tag (e.g.
        /// <c>div</c>
        /// ).
        /// </param>
        /// <param name="namespace">
        /// the namespace of the tag (e.g.
        /// <see cref="Org.Jsoup.Parser.Parser.NamespaceHtml"/>
        /// )
        /// </param>
        /// <returns>the new element, in the specified namespace</returns>
        public virtual Org.Jsoup.Nodes.Element PrependElement(String tagName, String @namespace) {
            Org.Jsoup.Parser.Parser parser = NodeUtils.Parser(this);
            Org.Jsoup.Nodes.Element child = new Org.Jsoup.Nodes.Element(parser.TagSet().ValueOf(tagName, @namespace, parser
                .Settings()), BaseUri());
            PrependChild(child);
            return child;
        }

        /// <summary>Create and append a new TextNode to this element.</summary>
        /// <param name="text">the (un-encoded) text to add</param>
        /// <returns>this element</returns>
        public virtual Org.Jsoup.Nodes.Element AppendText(String text) {
            Validate.NotNull(text);
            TextNode node = new TextNode(text);
            AppendChild(node);
            return this;
        }

        /// <summary>Create and prepend a new TextNode to this element.</summary>
        /// <param name="text">the decoded text to add</param>
        /// <returns>this element</returns>
        public virtual Org.Jsoup.Nodes.Element PrependText(String text) {
            Validate.NotNull(text);
            TextNode node = new TextNode(text);
            PrependChild(node);
            return this;
        }

        /// <summary>Add inner HTML to this element.</summary>
        /// <remarks>Add inner HTML to this element. The supplied HTML will be parsed, and each node appended to the end of the children.
        ///     </remarks>
        /// <param name="html">HTML to add inside this element, after the existing HTML</param>
        /// <returns>this element</returns>
        /// <seealso cref="Html(System.String)"/>
        public virtual Org.Jsoup.Nodes.Element Append(String html) {
            Validate.NotNull(html);
            IList<Node> nodes = NodeUtils.Parser(this).ParseFragmentInput(html, (Org.Jsoup.Nodes.Element)this, BaseUri
                ());
            AddChildren(iText.Sharpen.Runtime.JavaCollections.ToArray<Node>(nodes, new Node[0]));
            return this;
        }

        /// <summary>Add inner HTML into this element.</summary>
        /// <remarks>Add inner HTML into this element. The supplied HTML will be parsed, and each node prepended to the start of the element's children.
        ///     </remarks>
        /// <param name="html">HTML to add inside this element, before the existing HTML</param>
        /// <returns>this element</returns>
        /// <seealso cref="Html(System.String)"/>
        public virtual Org.Jsoup.Nodes.Element Prepend(String html) {
            Validate.NotNull(html);
            IList<Node> nodes = NodeUtils.Parser(this).ParseFragmentInput(html, (Org.Jsoup.Nodes.Element)this, BaseUri
                ());
            AddChildren(0, iText.Sharpen.Runtime.JavaCollections.ToArray<Node>(nodes, new Node[0]));
            return this;
        }

        /// <summary>Insert the specified HTML into the DOM before this element (as a preceding sibling).</summary>
        /// <param name="html">HTML to add before this element</param>
        /// <returns>this element, for chaining</returns>
        /// <seealso cref="After(System.String)"/>
        public override Node Before(String html) {
            return (Org.Jsoup.Nodes.Element)base.Before(html);
        }

        /// <summary>Insert the specified node into the DOM before this node (as a preceding sibling).</summary>
        /// <param name="node">to add before this element</param>
        /// <returns>this Element, for chaining</returns>
        /// <seealso cref="After(Node)"/>
        public override Node Before(Node node) {
            return (Org.Jsoup.Nodes.Element)base.Before(node);
        }

        /// <summary>Insert the specified HTML into the DOM after this element (as a following sibling).</summary>
        /// <param name="html">HTML to add after this element</param>
        /// <returns>this element, for chaining</returns>
        /// <seealso cref="Before(System.String)"/>
        public override Node After(String html) {
            return (Org.Jsoup.Nodes.Element)base.After(html);
        }

        /// <summary>Insert the specified node into the DOM after this node (as a following sibling).</summary>
        /// <param name="node">to add after this element</param>
        /// <returns>this element, for chaining</returns>
        /// <seealso cref="Before(Node)"/>
        public override Node After(Node node) {
            return (Org.Jsoup.Nodes.Element)base.After(node);
        }

        /// <summary>Remove all the element's child nodes.</summary>
        /// <remarks>
        /// Remove all the element's child nodes. Any attributes are left as-is. Each child node has its parent set to
        /// <see langword="null"/>.
        /// </remarks>
        /// <returns>this element</returns>
        public override Node Empty() {
            // Detach each of the children -> parent links:
            int size = childNodes.Count;
            for (int i = 0; i < size; i++) {
                childNodes[i].parentNode = null;
            }
            childNodes.Clear();
            return this;
        }

        /// <summary>Wrap the supplied HTML around this element.</summary>
        /// <param name="html">
        /// HTML to wrap around this element, e.g.
        /// <c>&lt;div class="head"&gt;&lt;/div&gt;</c>
        /// . Can be arbitrarily deep.
        /// </param>
        /// <returns>this element, for chaining.</returns>
        public override Node Wrap(String html) {
            return (Org.Jsoup.Nodes.Element)base.Wrap(html);
        }

        /// <summary>Gets an #id selector for this element, if it has a unique ID.</summary>
        /// <remarks>Gets an #id selector for this element, if it has a unique ID. Otherwise, returns an empty string.
        ///     </remarks>
        /// <param name="ownerDoc">the document that owns this element, if there is one</param>
        private String UniqueIdSelector(Document ownerDoc) {
            String id = Id();
            if (!String.IsNullOrEmpty(id)) {
                // check if the ID is unique and matches this
                String idSel = "#" + TokenQueue.EscapeCssIdentifier(id);
                if (ownerDoc != null) {
                    Elements els = ownerDoc.Select(idSel);
                    if (els.Count == 1 && els[0] == this) {
                        return idSel;
                    }
                }
                else {
                    return idSel;
                }
            }
            return EmptyString;
        }

        /// <summary>Get a CSS selector that will uniquely select this element.</summary>
        /// <remarks>
        /// Get a CSS selector that will uniquely select this element.
        /// <para />
        /// If the element has an ID, returns #id; otherwise returns the parent (if any) CSS selector, followed by
        /// <c>'&gt;'</c>
        /// , followed by a unique selector for the element (tag.class.class:nth-child(n)).
        /// 
        /// </remarks>
        /// <returns>the CSS Path that can be used to retrieve the element in a selector.</returns>
        public virtual String CssSelector() {
            Document ownerDoc = OwnerDocument();
            String idSel = UniqueIdSelector((Document)ownerDoc);
            if (!String.IsNullOrEmpty(idSel)) {
                return idSel;
            }
            // No unique ID, work up the parent stack and find either a unique ID to hang from, or just a GP > Parent > Child chain
            StringBuilder selector = StringUtil.BorrowBuilder();
            Org.Jsoup.Nodes.Element el = this;
            while (el != null && !(el is Document)) {
                idSel = el.UniqueIdSelector((Document)ownerDoc);
                if (!String.IsNullOrEmpty(idSel)) {
                    selector.Insert(0, idSel);
                    break;
                }
                // found a unique ID to use as ancestor; stop
                selector.Insert(0, el.CssSelectorComponent());
                el = (Org.Jsoup.Nodes.Element)((Org.Jsoup.Nodes.Element)el.Parent());
            }
            return StringUtil.ReleaseBuilder(selector);
        }

        private String CssSelectorComponent() {
            // Escape tagname, and translate HTML namespace ns:tag to CSS namespace syntax ns|tag
            String tagName = TokenQueue.EscapeCssIdentifier(TagName()).Replace("\\:", "|");
            StringBuilder selector = StringUtil.BorrowBuilder().Append(tagName);
            String classes = string.Join(".", ClassNames().Select((arg0) => TokenQueue.EscapeCssIdentifier(arg0)));
            if (!String.IsNullOrEmpty(classes)) {
                selector.Append('.').Append(classes);
            }
            if (((Org.Jsoup.Nodes.Element)Parent()) == null || ((Org.Jsoup.Nodes.Element)Parent()) is Document) {
                // don't add Document to selector, as will always have a html node
                return StringUtil.ReleaseBuilder(selector);
            }
            selector.Insert(0, " > ");
            if (((Org.Jsoup.Nodes.Element)Parent()).Select(selector.ToString()).Count > 1) {
                selector.Append(iText.Sharpen.Runtime.JavaString.Format(":nth-child(%d)", ElementSiblingIndex() + 1));
            }
            return StringUtil.ReleaseBuilder(selector);
        }

        /// <summary>Get sibling elements.</summary>
        /// <remarks>
        /// Get sibling elements. If the element has no sibling elements, returns an empty list. An element is not a sibling
        /// of itself, so will not be included in the returned list.
        /// </remarks>
        /// <returns>sibling elements</returns>
        public virtual Elements SiblingElements() {
            if (parentNode == null) {
                return new Elements(0);
            }
            IList<Org.Jsoup.Nodes.Element> elements = ((Org.Jsoup.Nodes.Element)Parent()).ChildElementsList();
            Elements siblings = new Elements(elements.Count - 1);
            foreach (Org.Jsoup.Nodes.Element el in elements) {
                if (el != this) {
                    iText.Sharpen.Runtime.JavaList.Add(siblings, el);
                }
            }
            return siblings;
        }

        /// <summary>Get each of the sibling elements that come after this element.</summary>
        /// <returns>each of the element siblings after this element, or an empty list if there are no next sibling elements
        ///     </returns>
        public virtual Elements NextElementSiblings() {
            return NextElementSiblings(true);
        }

        /// <summary>Get each of the element siblings before this element.</summary>
        /// <returns>the previous element siblings, or an empty list if there are none.</returns>
        public virtual Elements PreviousElementSiblings() {
            return NextElementSiblings(false);
        }

        private Elements NextElementSiblings(bool next) {
            Elements els = new Elements();
            if (parentNode == null) {
                return els;
            }
            iText.Sharpen.Runtime.JavaList.Add(els, this);
            return next ? els.NextAll() : els.PrevAll();
        }

        /// <summary>Gets the first Element sibling of this element.</summary>
        /// <remarks>Gets the first Element sibling of this element. That may be this element.</remarks>
        /// <returns>the first sibling that is an element (aka the parent's first element child)</returns>
        public virtual Org.Jsoup.Nodes.Element FirstElementSibling() {
            if (((Org.Jsoup.Nodes.Element)Parent()) != null) {
                //noinspection DataFlowIssue (not nullable, would be this is no other sibs)
                return ((Org.Jsoup.Nodes.Element)Parent()).FirstElementChild();
            }
            else {
                return this;
            }
        }

        // orphan is its own first sibling
        /// <summary>Get the list index of this element in its element sibling list.</summary>
        /// <remarks>
        /// Get the list index of this element in its element sibling list. I.e. if this is the first element
        /// sibling, returns 0.
        /// </remarks>
        /// <returns>position in element sibling list</returns>
        public virtual int ElementSiblingIndex() {
            if (((Org.Jsoup.Nodes.Element)Parent()) == null) {
                return 0;
            }
            return IndexInList(this, ((Org.Jsoup.Nodes.Element)Parent()).ChildElementsList());
        }

        /// <summary>Gets the last element sibling of this element.</summary>
        /// <remarks>Gets the last element sibling of this element. That may be this element.</remarks>
        /// <returns>the last sibling that is an element (aka the parent's last element child)</returns>
        public virtual Org.Jsoup.Nodes.Element LastElementSibling() {
            if (((Org.Jsoup.Nodes.Element)Parent()) != null) {
                //noinspection DataFlowIssue (not nullable, would be this if no other sibs)
                return ((Org.Jsoup.Nodes.Element)Parent()).LastElementChild();
            }
            else {
                return this;
            }
        }

        private static int IndexInList<E>(Org.Jsoup.Nodes.Element search, IList<E> elements)
            where E : Org.Jsoup.Nodes.Element {
            int size = elements.Count;
            for (int i = 0; i < size; i++) {
                if (elements[i] == search) {
                    return i;
                }
            }
            return 0;
        }

        /// <summary>
        /// Gets the first child of this Element that is an Element, or
        /// <see langword="null"/>
        /// if there is none.
        /// </summary>
        /// <returns>the first Element child node, or null.</returns>
        /// <seealso cref="Node.FirstChild()"/>
        /// <seealso cref="LastElementChild()"/>
        /// <since>1.15.2</since>
        public virtual Org.Jsoup.Nodes.Element FirstElementChild() {
            int size = childNodes.Count;
            for (int i = 0; i < size; i++) {
                Node node = childNodes[i];
                if (node is Org.Jsoup.Nodes.Element) {
                    return (Org.Jsoup.Nodes.Element)node;
                }
            }
            return null;
        }

        /// <summary>Gets the last child of this Element that is an Element, or @{code null} if there is none.</summary>
        /// <returns>the last Element child node, or null.</returns>
        /// <seealso cref="Node.LastChild()"/>
        /// <seealso cref="FirstElementChild()"/>
        /// <since>1.15.2</since>
        public virtual Org.Jsoup.Nodes.Element LastElementChild() {
            for (int i = childNodes.Count - 1; i >= 0; i--) {
                Node node = childNodes[i];
                if (node is Org.Jsoup.Nodes.Element) {
                    return (Org.Jsoup.Nodes.Element)node;
                }
            }
            return null;
        }

        // DOM type methods
        /// <summary>Finds elements, including and recursively under this element, with the specified tag name.</summary>
        /// <param name="tagName">The tag name to search for (case insensitively).</param>
        /// <returns>a matching unmodifiable list of elements. Will be empty if this element and none of its children match.
        ///     </returns>
        public virtual Elements GetElementsByTag(String tagName) {
            Validate.NotEmpty((String)tagName);
            tagName = Normalizer.Normalize(tagName);
            return Collector.Collect(new Evaluator.Tag(tagName), this);
        }

        /// <summary>Find an element by ID, including or under this element.</summary>
        /// <remarks>
        /// Find an element by ID, including or under this element.
        /// <para />
        /// Note that this finds the first matching ID, starting with this element. If you search down from a different
        /// starting point, it is possible to find a different element by ID. For unique element by ID within a Document,
        /// use
        /// <see cref="GetElementById(System.String)"/>
        /// </remarks>
        /// <param name="id">The ID to search for.</param>
        /// <returns>The first matching element by ID, starting with this element, or null if none found.</returns>
        public virtual Org.Jsoup.Nodes.Element GetElementById(String id) {
            Validate.NotEmpty((String)id);
            return Collector.FindFirst(new Evaluator.Id(id), this);
        }

        /// <summary>Find elements that have this class, including or under this element.</summary>
        /// <remarks>
        /// Find elements that have this class, including or under this element. Case-insensitive.
        /// <para />
        /// Elements can have multiple classes (e.g.
        /// <c>&lt;div class="header round first"&gt;</c>
        /// ). This method
        /// checks each class, so you can find the above with
        /// <c>el.getElementsByClass("header");</c>.
        /// </remarks>
        /// <param name="className">the name of the class to search for.</param>
        /// <returns>elements with the supplied class name, empty if none</returns>
        /// <seealso cref="HasClass(System.String)"/>
        /// <seealso cref="ClassNames()"/>
        public virtual Elements GetElementsByClass(String className) {
            Validate.NotEmpty((String)className);
            return Collector.Collect(new Evaluator.Class(className), this);
        }

        /// <summary>Find elements that have a named attribute set.</summary>
        /// <remarks>Find elements that have a named attribute set. Case-insensitive.</remarks>
        /// <param name="key">
        /// name of the attribute, e.g.
        /// <c>href</c>
        /// </param>
        /// <returns>elements that have this attribute, empty if none</returns>
        public virtual Elements GetElementsByAttribute(String key) {
            Validate.NotEmpty((String)key);
            key = iText.Sharpen.Runtime.JavaString.Trim(key);
            return Collector.Collect(new Evaluator.Attribute(key), this);
        }

        /// <summary>Find elements that have an attribute name starting with the supplied prefix.</summary>
        /// <remarks>
        /// Find elements that have an attribute name starting with the supplied prefix. Use
        /// <c>data-</c>
        /// to find elements
        /// that have HTML5 datasets.
        /// </remarks>
        /// <param name="keyPrefix">
        /// name prefix of the attribute e.g.
        /// <c>data-</c>
        /// </param>
        /// <returns>elements that have attribute names that start with the prefix, empty if none.</returns>
        public virtual Elements GetElementsByAttributeStarting(String keyPrefix) {
            Validate.NotEmpty((String)keyPrefix);
            keyPrefix = iText.Sharpen.Runtime.JavaString.Trim(keyPrefix);
            return Collector.Collect(new Evaluator.AttributeStarting(keyPrefix), this);
        }

        /// <summary>Find elements that have an attribute with the specific value.</summary>
        /// <remarks>Find elements that have an attribute with the specific value. Case-insensitive.</remarks>
        /// <param name="key">name of the attribute</param>
        /// <param name="value">value of the attribute</param>
        /// <returns>elements that have this attribute with this value, empty if none</returns>
        public virtual Elements GetElementsByAttributeValue(String key, String value) {
            return Collector.Collect(new Evaluator.AttributeWithValue(key, value), this);
        }

        /// <summary>Find elements that either do not have this attribute, or have it with a different value.</summary>
        /// <remarks>Find elements that either do not have this attribute, or have it with a different value. Case-insensitive.
        ///     </remarks>
        /// <param name="key">name of the attribute</param>
        /// <param name="value">value of the attribute</param>
        /// <returns>elements that do not have a matching attribute</returns>
        public virtual Elements GetElementsByAttributeValueNot(String key, String value) {
            return Collector.Collect(new Evaluator.AttributeWithValueNot(key, value), this);
        }

        /// <summary>Find elements that have attributes that start with the value prefix.</summary>
        /// <remarks>Find elements that have attributes that start with the value prefix. Case-insensitive.</remarks>
        /// <param name="key">name of the attribute</param>
        /// <param name="valuePrefix">start of attribute value</param>
        /// <returns>elements that have attributes that start with the value prefix</returns>
        public virtual Elements GetElementsByAttributeValueStarting(String key, String valuePrefix) {
            return Collector.Collect(new Evaluator.AttributeWithValueStarting(key, valuePrefix), this);
        }

        /// <summary>Find elements that have attributes that end with the value suffix.</summary>
        /// <remarks>Find elements that have attributes that end with the value suffix. Case-insensitive.</remarks>
        /// <param name="key">name of the attribute</param>
        /// <param name="valueSuffix">end of the attribute value</param>
        /// <returns>elements that have attributes that end with the value suffix</returns>
        public virtual Elements GetElementsByAttributeValueEnding(String key, String valueSuffix) {
            return Collector.Collect(new Evaluator.AttributeWithValueEnding(key, valueSuffix), this);
        }

        /// <summary>Find elements that have attributes whose value contains the match string.</summary>
        /// <remarks>Find elements that have attributes whose value contains the match string. Case-insensitive.</remarks>
        /// <param name="key">name of the attribute</param>
        /// <param name="match">substring of value to search for</param>
        /// <returns>elements that have attributes containing this text</returns>
        public virtual Elements GetElementsByAttributeValueContaining(String key, String match) {
            return Collector.Collect(new Evaluator.AttributeWithValueContaining(key, match), this);
        }

        /// <summary>Find elements that have an attribute whose value matches the supplied regular expression.</summary>
        /// <param name="key">name of the attribute</param>
        /// <param name="pattern">compiled regular expression to match against attribute values</param>
        /// <returns>elements that have attributes matching this regular expression</returns>
        public virtual Elements GetElementsByAttributeValueMatching(String key, System.Text.RegularExpressions.Regex
             pattern) {
            return Collector.Collect(new Evaluator.AttributeWithValueMatching(key, pattern), this);
        }

        /// <summary>Find elements that have attributes whose values match the supplied regular expression.</summary>
        /// <param name="key">name of the attribute</param>
        /// <param name="regex">
        /// regular expression to match against attribute values. You can use <a href="http://java.sun.com/docs/books/tutorial/essential/regex/pattern.html#embedded">embedded flags</a> (such as
        /// <c>(?i)</c>
        /// and
        /// <c>(?m)</c>
        /// ) to control regex options.
        /// </param>
        /// <returns>elements that have attributes matching this regular expression</returns>
        public virtual Elements GetElementsByAttributeValueMatching(String key, String regex) {
            Org.Jsoup.Helper.Regex pattern;
            try {
                pattern = Org.Jsoup.Helper.Regex.Compile(regex);
            }
            catch (ArgumentException e) {
                throw new ArgumentException("Pattern syntax error: " + regex, e);
            }
            return Collector.Collect(new Evaluator.AttributeWithValueMatching(key, pattern), this);
        }

        /// <summary>Find elements whose sibling index is less than the supplied index.</summary>
        /// <param name="index">0-based index</param>
        /// <returns>elements less than index</returns>
        public virtual Elements GetElementsByIndexLessThan(int index) {
            return Collector.Collect(new Evaluator.IndexLessThan(index), this);
        }

        /// <summary>Find elements whose sibling index is greater than the supplied index.</summary>
        /// <param name="index">0-based index</param>
        /// <returns>elements greater than index</returns>
        public virtual Elements GetElementsByIndexGreaterThan(int index) {
            return Collector.Collect(new Evaluator.IndexGreaterThan(index), this);
        }

        /// <summary>Find elements whose sibling index is equal to the supplied index.</summary>
        /// <param name="index">0-based index</param>
        /// <returns>elements equal to index</returns>
        public virtual Elements GetElementsByIndexEquals(int index) {
            return Collector.Collect(new Evaluator.IndexEquals(index), this);
        }

        /// <summary>Find elements that contain the specified string.</summary>
        /// <remarks>
        /// Find elements that contain the specified string. The search is case-insensitive. The text may appear directly
        /// in the element, or in any of its descendants.
        /// </remarks>
        /// <param name="searchText">to look for in the element's text</param>
        /// <returns>elements that contain the string, case-insensitive.</returns>
        /// <seealso cref="Text()"/>
        public virtual Elements GetElementsContainingText(String searchText) {
            return Collector.Collect(new Evaluator.ContainsText(searchText), this);
        }

        /// <summary>Find elements that directly contain the specified string.</summary>
        /// <remarks>
        /// Find elements that directly contain the specified string. The search is case-insensitive. The text must appear directly
        /// in the element, not in any of its descendants.
        /// </remarks>
        /// <param name="searchText">to look for in the element's own text</param>
        /// <returns>elements that contain the string, case-insensitive.</returns>
        /// <seealso cref="OwnText()"/>
        public virtual Elements GetElementsContainingOwnText(String searchText) {
            return Collector.Collect(new Evaluator.ContainsOwnText(searchText), this);
        }

        /// <summary>Find elements whose text matches the supplied regular expression.</summary>
        /// <param name="pattern">regular expression to match text against</param>
        /// <returns>elements matching the supplied regular expression.</returns>
        /// <seealso cref="Text()"/>
        public virtual Elements GetElementsMatchingText(System.Text.RegularExpressions.Regex pattern) {
            return Collector.Collect(new Evaluator.Matches(pattern), this);
        }

        /// <summary>Find elements whose text matches the supplied regular expression.</summary>
        /// <param name="regex">
        /// regular expression to match text against. You can use <a href="http://java.sun.com/docs/books/tutorial/essential/regex/pattern.html#embedded">embedded flags</a> (such as
        /// <c>(?i)</c>
        /// and
        /// <c>(?m)</c>
        /// ) to control regex options.
        /// </param>
        /// <returns>elements matching the supplied regular expression.</returns>
        /// <seealso cref="Text()"/>
        public virtual Elements GetElementsMatchingText(String regex) {
            Org.Jsoup.Helper.Regex pattern;
            try {
                pattern = Org.Jsoup.Helper.Regex.Compile(regex);
            }
            catch (ArgumentException e) {
                throw new ArgumentException("Pattern syntax error: " + regex, e);
            }
            return Collector.Collect(new Evaluator.Matches(pattern), this);
        }

        /// <summary>Find elements whose own text matches the supplied regular expression.</summary>
        /// <param name="pattern">regular expression to match text against</param>
        /// <returns>elements matching the supplied regular expression.</returns>
        /// <seealso cref="OwnText()"/>
        public virtual Elements GetElementsMatchingOwnText(System.Text.RegularExpressions.Regex pattern) {
            return Collector.Collect(new Evaluator.MatchesOwn(pattern), this);
        }

        /// <summary>Find elements whose own text matches the supplied regular expression.</summary>
        /// <param name="regex">
        /// regular expression to match text against. You can use <a href="http://java.sun.com/docs/books/tutorial/essential/regex/pattern.html#embedded">embedded flags</a> (such as
        /// <c>(?i)</c>
        /// and
        /// <c>(?m)</c>
        /// ) to control regex options.
        /// </param>
        /// <returns>elements matching the supplied regular expression.</returns>
        /// <seealso cref="OwnText()"/>
        public virtual Elements GetElementsMatchingOwnText(String regex) {
            Org.Jsoup.Helper.Regex pattern;
            try {
                pattern = Org.Jsoup.Helper.Regex.Compile(regex);
            }
            catch (ArgumentException e) {
                throw new ArgumentException("Pattern syntax error: " + regex, e);
            }
            return Collector.Collect(new Evaluator.MatchesOwn(pattern), this);
        }

        /// <summary>Find all elements under this element (including self, and children of children).</summary>
        /// <returns>all elements</returns>
        public virtual Elements GetAllElements() {
            return Collector.Collect(new Evaluator.AllElements(), this);
        }

        /// <summary>Gets the <b>normalized, combined text</b> of this element and all its children.</summary>
        /// <remarks>
        /// Gets the <b>normalized, combined text</b> of this element and all its children. Whitespace is normalized and
        /// trimmed.
        /// <para />For example, given HTML
        /// <c>&lt;p&gt;Hello  &lt;b&gt;there&lt;/b&gt; now! &lt;/p&gt;</c>
        /// ,
        /// <c>p.text()</c>
        /// returns
        /// <c>
        /// "Hello there
        /// now!"
        /// </c>
        /// <para />If you do not want normalized text, use
        /// <see cref="WholeText()"/>
        /// . If you want just the text of this node (and not
        /// children), use
        /// <see cref="OwnText()"/>.
        /// <para />This method returns normalized, readable plain text for downstream uses such as data extraction,
        /// indexing, and accessibility-oriented processing. The contents of data nodes (such as
        /// <c>&lt;script&gt;</c>
        /// tags) are not considered text. Use
        /// <see cref="Data()"/>
        /// or
        /// <see cref="Html()"/>
        /// to retrieve
        /// that content.
        /// </remarks>
        /// <returns>decoded, normalized text, or empty string if none.</returns>
        /// <seealso cref="WholeText()"/>
        /// <seealso cref="OwnText()"/>
        /// <seealso cref="TextNodes()"/>
        public virtual String Text() {
            StringBuilder accum = StringUtil.BorrowBuilder();
            new Element.TextAccumulator(accum).Traverse(this);
            return iText.Sharpen.Runtime.JavaString.Trim(StringUtil.ReleaseBuilder(accum));
        }

        private class TextAccumulator : NodeVisitor {
            private readonly StringBuilder accum;

            public TextAccumulator(StringBuilder accum) {
                this.accum = accum;
            }

            public override void Head(Node node, int depth) {
                if (node is TextNode) {
                    TextNode textNode = (TextNode)node;
                    AppendNormalisedText(accum, textNode);
                }
                else {
                    if (node is Element) {
                        Element element = (Element)node;
                        // add a synthetic space before leading blocks and readable boundaries when text would otherwise run together
                        if (accum.Length > 0 && NeedsLeadingTextSeparator(element) && !TextNode.LastCharIsWhitespace(accum)) {
                            accum.Append(' ');
                        }
                    }
                }
            }

            public override void Tail(Node node, int depth) {
                // make sure there is a space between block or readable-boundary tags and immediately following text nodes or inline elements.
                if (node is Element) {
                    Element element = (Element)node;
                    Node next = node.NextSibling();
                    if (NeedsTrailingTextSeparator(element) && (next is TextNode || next is Element && ((Element)next).tag.IsInline
                        ()) && !TextNode.LastCharIsWhitespace(accum)) {
                        accum.Append(' ');
                    }
                }
            }

            /// <summary>check if an element should separate preceding text during text()</summary>
            private static bool NeedsLeadingTextSeparator(Element element) {
                return element.IsBlock() || element.NameIs("br") || element.tag.Is(Org.Jsoup.Parser.Tag.TextBoundary) && element
                    .ChildNodeSize() > 0 && element.HasText();
            }

            /// <summary>check if an element should separate following text during text()</summary>
            private static bool NeedsTrailingTextSeparator(Element element) {
                return element.tag.Is(Org.Jsoup.Parser.Tag.TextBoundary) || !element.tag.IsInline() || HasBlockChild(element
                    );
            }

            /// <summary>check if an inline wrapper contains direct block children and should close with a separator</summary>
            private static bool HasBlockChild(Element element) {
                for (int i = 0; i < element.ChildNodeSize(); i++) {
                    Node child = element.ChildNode(i);
                    if (child is Element && ((Element)child).IsBlock()) {
                        return true;
                    }
                }
                return false;
            }
        }

        /// <summary>Get the decoded text of this element and its children, preserving source whitespace and newlines from text nodes.
        ///     </summary>
        /// <remarks>
        /// Get the decoded text of this element and its children, preserving source whitespace and newlines from text nodes.
        /// Unlike
        /// <see cref="Text()"/>
        /// , no separators are inferred around element boundaries;
        /// <c>&lt;br&gt;</c>
        /// elements are returned
        /// as newlines.
        /// </remarks>
        /// <returns>decoded, non-normalized text</returns>
        /// <seealso cref="Text()"/>
        /// <seealso cref="WholeOwnText()"/>
        public virtual String WholeText() {
            return WholeTextOf(NodeStream());
        }

        /// <summary>An Element's nodeValue is its whole own text.</summary>
        public override String NodeValue() {
            return WholeOwnText();
        }

        private static String WholeTextOf(IEnumerable<Node> stream) {
            return string.Join("", stream.Select((node) => {
                if (node is TextNode) {
                    return ((TextNode)node).GetWholeText();
                }
                if (node.NameIs("br")) {
                    return "\n";
                }
                return "";
            }
            ));
        }

        /// <summary>
        /// Get the non-normalized, decoded text of this element, <b>not including</b> any child elements, including any
        /// newlines and spaces present in the original source.
        /// </summary>
        /// <returns>decoded, non-normalized text that is a direct child of this Element</returns>
        /// <seealso cref="Text()"/>
        /// <seealso cref="WholeText()"/>
        /// <seealso cref="OwnText()"/>
        /// <since>1.15.1</since>
        public virtual String WholeOwnText() {
            return WholeTextOf(childNodes);
        }

        /// <summary>Gets the (normalized) text owned by this element only; does not get the combined text of all children.
        ///     </summary>
        /// <remarks>
        /// Gets the (normalized) text owned by this element only; does not get the combined text of all children.
        /// <para />
        /// For example, given HTML
        /// <c>&lt;p&gt;Hello &lt;b&gt;there&lt;/b&gt; now!&lt;/p&gt;</c>
        /// ,
        /// <c>p.ownText()</c>
        /// returns
        /// <c>"Hello now!"</c>
        /// ,
        /// whereas
        /// <c>p.text()</c>
        /// returns
        /// <c>"Hello there now!"</c>.
        /// Note that the text within the
        /// <c>b</c>
        /// element is not returned, as it is not a direct child of the
        /// <c>p</c>
        /// element.
        /// </remarks>
        /// <returns>decoded text, or empty string if none.</returns>
        /// <seealso cref="Text()"/>
        /// <seealso cref="TextNodes()"/>
        public virtual String OwnText() {
            StringBuilder sb = StringUtil.BorrowBuilder();
            OwnText(sb);
            return iText.Sharpen.Runtime.JavaString.Trim(StringUtil.ReleaseBuilder(sb));
        }

        private void OwnText(StringBuilder accum) {
            for (int i = 0; i < ChildNodeSize(); i++) {
                Node child = childNodes[i];
                if (child is TextNode) {
                    TextNode textNode = (TextNode)child;
                    AppendNormalisedText(accum, textNode);
                }
                else {
                    if (child.NameIs("br") && !TextNode.LastCharIsWhitespace(accum)) {
                        accum.Append(" ");
                    }
                }
            }
        }

        private static void AppendNormalisedText(StringBuilder accum, TextNode textNode) {
            String text = textNode.GetWholeText();
            if (PreserveWhitespace(textNode.parentNode) || textNode is CDataNode) {
                accum.Append(text);
            }
            else {
                StringUtil.AppendNormalisedWhitespace(accum, text, TextNode.LastCharIsWhitespace(accum));
            }
        }

//\cond DO_NOT_DOCUMENT
        internal static bool PreserveWhitespace(Node node) {
            // looks only at this element and five levels up, to prevent recursion & needless stack searches
            if (node is Element) {
                Element el = (Element)node;
                int i = 0;
                do {
                    if (el.tag.IsPreserveWhitespace()) {
                        return true;
                    }
                    el = (Element)((Element)el.Parent());
                    i++;
                }
                while (i < 6 && el != null);
            }
            return false;
        }
//\endcond

        /// <summary>Set the text of this element.</summary>
        /// <remarks>
        /// Set the text of this element. Any existing contents (text or elements) will be cleared.
        /// <para />As a special case, for
        /// <c>&lt;script&gt;</c>
        /// and
        /// <c>&lt;style&gt;</c>
        /// tags, the input text will be treated as data,
        /// not visible text.
        /// </remarks>
        /// <param name="text">decoded text</param>
        /// <returns>this element</returns>
        public virtual Element Text(String text) {
            Validate.NotNull(text);
            Empty();
            // special case for script/style in HTML (or customs): should be data node
            if (Tag().Is(Org.Jsoup.Parser.Tag.Data)) {
                AppendChild(new DataNode(text));
            }
            else {
                AppendChild(new TextNode(text));
            }
            return this;
        }

        /// <summary>Checks if the current element or any of its child elements contain non-whitespace text.</summary>
        /// <returns>
        /// 
        /// <see langword="true"/>
        /// if the element has non-blank text content,
        /// <see langword="false"/>
        /// otherwise.
        /// </returns>
        public virtual bool HasText() {
            iText.Sharpen.Runtime.JavaAtomicBoolean hasText = new iText.Sharpen.Runtime.JavaAtomicBoolean(false);
            Filter(new _LambdaAdapter67556((node, depth) => {
                if (node is TextNode) {
                    TextNode textNode = (TextNode)node;
                    if (!textNode.IsBlank()) {
                        hasText.Set(true);
                        return NodeFilter.FilterResult.STOP;
                    }
                }
                return NodeFilter.FilterResult.CONTINUE;
            }
            ));
            return hasText.Get();
        }

        private sealed class _LambdaAdapter67556 : NodeFilter {
            private System.Func<Node, int, NodeFilter.FilterResult> callback;

            public _LambdaAdapter67556(System.Func<Node, int, NodeFilter.FilterResult> callback) {
                this.callback = callback;
            }

            public override NodeFilter.FilterResult Head(Node arg0, int arg1) {
                return callback(arg0, arg1);
            }
        }

        /// <summary>Get the combined data of this element.</summary>
        /// <remarks>
        /// Get the combined data of this element. Data is e.g. the inside of a
        /// <c>&lt;script&gt;</c>
        /// tag. Note that data is NOT the
        /// plain text of the element. Use
        /// <see cref="Text()"/>
        /// to get normalized, readable text for extraction, indexing, or
        /// accessibility-oriented processing, and
        /// <c>data()</c>
        /// for the contents of scripts, comments, CSS styles, etc.
        /// </remarks>
        /// <returns>the data, or empty string if none</returns>
        /// <seealso cref="DataNodes()"/>
        public virtual String Data() {
            StringBuilder sb = StringUtil.BorrowBuilder();
            Traverse(new _LambdaAdapter68481((childNode, depth) => {
                if (childNode is DataNode) {
                    DataNode data = (DataNode)childNode;
                    sb.Append(data.GetWholeData());
                }
                else {
                    if (childNode is Comment) {
                        Comment comment = (Comment)childNode;
                        sb.Append(comment.GetData());
                    }
                    else {
                        if (childNode is CDataNode) {
                            // this shouldn't really happen because the html parser won't see the cdata as anything special when parsing script.
                            // but in case another type gets through.
                            CDataNode cDataNode = (CDataNode)childNode;
                            sb.Append(cDataNode.GetWholeText());
                        }
                    }
                }
            }
            ));
            return StringUtil.ReleaseBuilder(sb);
        }

        private sealed class _LambdaAdapter68481 : NodeVisitor {
            private System.Action<Node, int> callback;

            public _LambdaAdapter68481(System.Action<Node, int> callback) {
                this.callback = callback;
            }

            public override void Head(Node arg0, int arg1) {
                callback(arg0, arg1);
            }
        }

        /// <summary>
        /// Gets the literal value of this element's "class" attribute, which may include multiple class names, space
        /// separated.
        /// </summary>
        /// <remarks>
        /// Gets the literal value of this element's "class" attribute, which may include multiple class names, space
        /// separated. (E.g. on <c>&lt;div class="header gray"&gt;</c> returns, "<c>header gray</c>")
        /// </remarks>
        /// <returns>The literal class attribute, or <b>empty string</b> if no class attribute set.</returns>
        public virtual String ClassName() {
            return iText.Sharpen.Runtime.JavaString.Trim(Attr("class"));
        }

        /// <summary>Get each of the element's class names.</summary>
        /// <remarks>
        /// Get each of the element's class names. E.g. on element
        /// <c>&lt;div class="header gray"&gt;</c>
        /// ,
        /// returns a set of two elements
        /// <c>"header", "gray"</c>.
        /// <para />Note that modifications to this set are not pushed to the backing
        /// <c>class</c>
        /// attribute; use
        /// <see cref="ClassNames(System.Collections.Generic.ICollection{E})"/>
        /// to persist them.
        /// <para />Use
        /// <see cref="ClassList()"/>
        /// for a more efficient, read-only list that preserves duplicate class names.
        /// </remarks>
        /// <returns>set of class names, empty if no class attribute</returns>
        /// <seealso cref="ClassNames(System.Collections.Generic.ICollection{E})"/>
        /// <seealso cref="HasClass(System.String)"></seealso>
        /// <seealso cref="ClassList()"/>
        public virtual ICollection<String> ClassNames() {
            ICollection<String> classNames = new LinkedSet<String>();
            if (attributes == null) {
                return classNames;
            }
            String classAttr = attributes.GetIgnoreCase("class");
            int len = classAttr.Length;
            for (int i = 0; i < len; ) {
                int start = NextClassStart(classAttr, i, len);
                if (start == len) {
                    break;
                }
                int end = NextClassEnd(classAttr, start, len);
                iText.Sharpen.Runtime.JavaSet.Add(classNames, ClassToken(classAttr, start, end));
                i = end;
            }
            return classNames;
        }

        /// <summary>Get each of the element's class names, in attribute order.</summary>
        /// <remarks>
        /// Get each of the element's class names, in attribute order. E.g. on element
        /// <c>&lt;div class="header gray"&gt;</c>
        /// , returns a list of two elements
        /// <c>"header", "gray"</c>.
        /// <para />This immutable snapshot preserves duplicate class names, and is more memory efficient than
        /// <see cref="ClassNames()"/>
        /// when a read-only result is sufficient, particularly for elements without class names.
        /// Use
        /// <see cref="ClassNames()"/>
        /// for a mutable set of unique class names.
        /// </remarks>
        /// <returns>immutable list of class names, empty if no class attribute</returns>
        /// <seealso cref="ClassNames()"/>
        /// <seealso cref="HasClass(System.String)"/>
        /// <since>1.23.1</since>
        public virtual IList<String> ClassList() {
            if (attributes == null) {
                return iText.Sharpen.Runtime.JavaCollections.EmptyList<String>();
            }
            String attr = attributes.GetIgnoreCase("class");
            int len = attr.Length;
            int start = NextClassStart(attr, 0, len);
            if (start == len) {
                return iText.Sharpen.Runtime.JavaCollections.EmptyList<String>();
            }
            int end = NextClassEnd(attr, start, len);
            String first = ClassToken(attr, start, end);
            start = NextClassStart(attr, end, len);
            if (start == len) {
                return iText.Sharpen.Runtime.JavaCollections.SingletonList(first);
            }
            IList<String> classes = new List<String>(4);
            iText.Sharpen.Runtime.JavaList.Add(classes, first);
            do {
                end = NextClassEnd(attr, start, len);
                iText.Sharpen.Runtime.JavaList.Add(classes, ClassToken(attr, start, end));
                start = NextClassStart(attr, end, len);
            }
            while (start < len);
            return iText.Sharpen.Runtime.JavaCollections.UnmodifiableList(classes);
        }

        /// <summary>Find the next class token start.</summary>
        private static int NextClassStart(String classAttr, int offset, int len) {
            while (offset < len && StringUtil.IsWhitespace(classAttr[offset])) {
                offset++;
            }
            return offset;
        }

        /// <summary>Find the next class token end.</summary>
        private static int NextClassEnd(String classAttr, int offset, int len) {
            while (offset < len && !StringUtil.IsWhitespace(classAttr[offset])) {
                offset++;
            }
            return offset;
        }

        /// <summary>Returns the class token while preserving the original string for a single unpadded class.</summary>
        private static String ClassToken(String classAttr, int start, int end) {
            return start == 0 && end == classAttr.Length ? classAttr : iText.Sharpen.Runtime.JavaString.SubString(classAttr
                , start, end);
        }

        /// <summary>
        /// Set the element's
        /// <c>class</c>
        /// attribute to the supplied class names.
        /// </summary>
        /// <param name="classNames">set of classes</param>
        /// <returns>this element, for chaining</returns>
        public virtual Element ClassNames(ICollection<String> classNames) {
            Validate.NotNull(classNames);
            if (iText.Sharpen.Runtime.JavaList.IsEmpty(classNames)) {
                Attributes().Remove("class");
            }
            else {
                Attributes().Put("class", (String)StringUtil.Join(classNames, " "));
            }
            return this;
        }

        /// <summary>Tests if this element has a class.</summary>
        /// <remarks>Tests if this element has a class. Case-insensitive.</remarks>
        /// <param name="className">name of class to check for</param>
        /// <returns>true if it does, false if not</returns>
        public virtual bool HasClass(String className) {
            // performance sensitive
            if (attributes == null) {
                return false;
            }
            String classAttr = attributes.GetIgnoreCase("class");
            int len = classAttr.Length;
            int wantLen = className.Length;
            if (len == 0 || len < wantLen) {
                return false;
            }
            // if both lengths are equal, only need to compare the className with the attribute
            if (len == wantLen) {
                return iText.Sharpen.Runtime.JavaString.EqualsIgnoreCase(className, classAttr);
            }
            // otherwise, scan for whitespace and compare regions (with no string or list allocations)
            for (int i = 0; i < len; ) {
                int start = NextClassStart(classAttr, i, len);
                if (start == len) {
                    return false;
                }
                int end = NextClassEnd(classAttr, start, len);
                if (end - start == wantLen && iText.Sharpen.Runtime.JavaString.RegionMatches(classAttr, true, start, className
                    , 0, wantLen)) {
                    return true;
                }
                i = end;
            }
            return false;
        }

        /// <summary>
        /// Add a class name to this element's
        /// <c>class</c>
        /// attribute.
        /// </summary>
        /// <param name="className">class name to add</param>
        /// <returns>this element</returns>
        public virtual Element AddClass(String className) {
            Validate.NotNull(className);
            ICollection<String> classes = ClassNames();
            iText.Sharpen.Runtime.JavaSet.Add(classes, className);
            ClassNames(classes);
            return this;
        }

        /// <summary>
        /// Remove a class name from this element's
        /// <c>class</c>
        /// attribute.
        /// </summary>
        /// <param name="className">class name to remove</param>
        /// <returns>this element</returns>
        public virtual Element RemoveClass(String className) {
            Validate.NotNull(className);
            ICollection<String> classes = ClassNames();
            classes.Remove(className);
            ClassNames(classes);
            return this;
        }

        /// <summary>
        /// Toggle a class name on this element's
        /// <c>class</c>
        /// attribute: if present, remove it; otherwise add it.
        /// </summary>
        /// <param name="className">class name to toggle</param>
        /// <returns>this element</returns>
        public virtual Element ToggleClass(String className) {
            Validate.NotNull(className);
            ICollection<String> classes = ClassNames();
            if (classes.Contains(className)) {
                classes.Remove(className);
            }
            else {
                iText.Sharpen.Runtime.JavaSet.Add(classes, className);
            }
            ClassNames(classes);
            return this;
        }

        /// <summary>Get the value of a form element (input, textarea, etc).</summary>
        /// <returns>the value of the form element, or empty string if not set.</returns>
        public virtual String Val() {
            if (ElementIs("textarea", Org.Jsoup.Parser.Parser.NamespaceHtml)) {
                return Text();
            }
            else {
                return Attr("value");
            }
        }

        /// <summary>Set the value of a form element (input, textarea, etc).</summary>
        /// <param name="value">value to set</param>
        /// <returns>this element (for chaining)</returns>
        public virtual Element Val(String value) {
            if (ElementIs("textarea", Org.Jsoup.Parser.Parser.NamespaceHtml)) {
                Text(value);
            }
            else {
                Attr("value", value);
            }
            return this;
        }

        /// <summary>Get the source range (start and end positions) of the end (closing) tag for this Element.</summary>
        /// <remarks>
        /// Get the source range (start and end positions) of the end (closing) tag for this Element. Position tracking must be
        /// enabled before parsing the content.
        /// </remarks>
        /// <returns>
        /// the range of the closing tag for this element, or
        /// <c>untracked</c>
        /// if its range was not tracked.
        /// </returns>
        /// <seealso cref="Org.Jsoup.Parser.Parser.SetTrackPosition(bool)"/>
        /// <seealso cref="Node.SourceRange()"/>
        /// <seealso cref="Range.IsImplicit()"/>
        /// <since>1.15.2</since>
        public virtual Org.Jsoup.Nodes.Range EndSourceRange() {
            return Org.Jsoup.Nodes.Range.OfEnd(this);
        }

//\cond DO_NOT_DOCUMENT
        internal override void OuterHtmlHead(QuietAppendable accum, Document.OutputSettings @out) {
            String tagName = SafeTagName(@out.GetSyntax());
            accum.Append('<').Append(tagName);
            if (attributes != null) {
                attributes.Html(accum, @out);
            }
            if (iText.Sharpen.Runtime.JavaList.IsEmpty(childNodes)) {
                bool xmlMode = @out.GetSyntax() == Document.OutputSettings.Syntax.xml || !tag.Namespace().Equals(Org.Jsoup.Parser.Parser
                    .NamespaceHtml);
                if (xmlMode && (tag.Is(Org.Jsoup.Parser.Tag.SeenSelfClose) || (tag.IsKnownTag() && (tag.IsEmpty() || tag.IsSelfClosing
                    ())))) {
                    accum.Append(" />");
                }
                else {
                    if (!xmlMode && tag.IsEmpty()) {
                        // html void element
                        accum.Append('>');
                    }
                    else {
                        accum.Append("></").Append(tagName).Append('>');
                    }
                }
            }
            else {
                accum.Append('>');
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal override void OuterHtmlTail(QuietAppendable accum, Document.OutputSettings @out) {
            if (!iText.Sharpen.Runtime.JavaList.IsEmpty(childNodes)) {
                accum.Append("</").Append(SafeTagName(@out.GetSyntax())).Append('>');
            }
        }
//\endcond

        // if empty, we have already closed in htmlHead
        /// <summary>Gets the tag name normalized for the output syntax.</summary>
        private String SafeTagName(Document.OutputSettings.Syntax syntax) {
            return syntax == Document.OutputSettings.Syntax.xml ? Org.Jsoup.Nodes.Attribute.GetValidKey(TagName(), Document.OutputSettings.Syntax
                .xml) : TagName();
        }

        /// <summary>Get the inner HTML of this element.</summary>
        /// <remarks>
        /// Get the inner HTML of this element. For example, on a
        /// <c>&lt;div&gt;</c>
        /// with one empty
        /// <c>&lt;p&gt;</c>
        /// , this returns
        /// <c>&lt;p&gt;&lt;/p&gt;</c>
        /// , whereas
        /// <see cref="Node.OuterHtml()"/>
        /// returns
        /// <c>&lt;div&gt;&lt;p&gt;&lt;/p&gt;&lt;/div&gt;</c>.
        /// </remarks>
        /// <returns>the inner HTML of this element</returns>
        /// <seealso cref="Html{T}(System.Text.StringBuilder)"/>
        /// <seealso cref="Node.OuterHtml()"/>
        public virtual String Html() {
            StringBuilder sb = StringUtil.BorrowBuilder();
            Html(sb);
            String html = StringUtil.ReleaseBuilder(sb);
            return NodeUtils.OutputSettings(this).PrettyPrint() ? iText.Sharpen.Runtime.JavaString.Trim(html) : html;
        }

        /// <summary>Write this element's inner HTML to the given StringBuilder.</summary>
        /// <param name="appendable">the StringBuilder to write to</param>
        /// <returns>the supplied StringBuilder, for chaining</returns>
        public override StringBuilder Html(StringBuilder appendable) {
            Html(QuietAppendable.Wrap(appendable));
            return appendable;
        }


//\cond DO_NOT_DOCUMENT
        /// <summary>
        /// Append the inner HTML of this element to the supplied
        /// <see cref="Org.Jsoup.Internal.QuietAppendable"/>.
        /// </summary>
        internal virtual void Html(QuietAppendable accum) {
            Node child = FirstChild();
            if (child != null) {
                Printer printer = Printer.PrinterFor(child, accum);
                while (child != null) {
                    printer.Traverse(child);
                    child = (Node)child.NextSibling();
                }
            }
        }
//\endcond

        /// <summary>Set this element's inner HTML.</summary>
        /// <remarks>Set this element's inner HTML. Clears the existing HTML first.</remarks>
        /// <param name="html">HTML to parse and set into this element</param>
        /// <returns>this element</returns>
        /// <seealso cref="Append(System.String)"/>
        public virtual Element Html(String html) {
            Empty();
            Append(html);
            return this;
        }

        public override Node Clone() {
            return (Element)base.Clone();
        }

        public override Node ShallowClone() {
            // simpler than implementing a clone version with no child copy
            String baseUri = BaseUri();
            if (String.IsNullOrEmpty(baseUri)) {
                baseUri = null;
            }
            // saves setting a blank internal attribute
            return new Element(tag, baseUri, attributes == null ? null : attributes.Clone());
        }

        protected internal override Node DoClone(Node parent) {
            Element clone = (Element)base.DoClone(parent);
            clone.childNodes = new Element.NodeList(childNodes.Count);
            iText.Sharpen.Runtime.JavaList.AddAll(clone.childNodes, childNodes);
            // the children then get iterated and cloned in Node.clone
            if (attributes != null) {
                clone.attributes = (Org.Jsoup.Nodes.Attributes)attributes.Clone();
                // clear any cached children
                clone.attributes.UserData(childElsKey, null);
            }
            return clone;
        }

        // overrides of Node for call chaining
        public override Node ClearAttributes() {
            if (attributes != null) {
                base.ClearAttributes();
                // keeps internal attributes via iterator
                if (attributes.size == 0) {
                    attributes = null;
                }
            }
            // only remove entirely if no internal attributes
            return this;
        }

        public override Node RemoveAttr(String attributeKey) {
            return (Element)base.RemoveAttr(attributeKey);
        }

        public override Node Root() {
            return (Element)base.Root();
        }

        // probably a document, but always at least an element
        public override Node Traverse(NodeVisitor nodeVisitor) {
            return (Element)base.Traverse(nodeVisitor);
        }

        public override Node ForEachNode(Action<Node> action) {
            return (Element)base.ForEachNode(action);
        }

        /// <summary>Perform the supplied action on this Element and each of its descendant Elements, during a depth-first traversal.
        ///     </summary>
        /// <remarks>
        /// Perform the supplied action on this Element and each of its descendant Elements, during a depth-first traversal.
        /// Elements may be inspected, changed, added, replaced, or removed.
        /// </remarks>
        /// <param name="action">the function to perform on the element</param>
        /// <seealso cref="Node.ForEachNode(System.Action{T})"/>
        public virtual void ForEach(Action<Element> action) {
            iText.Sharpen.Runtime.JavaCollections.ForEach(Stream(), action);
        }

        /// <summary>Returns an Iterator that iterates this Element and each of its descendant Elements, in document order.
        ///     </summary>
        /// <returns>an Iterator</returns>
        public virtual JavaIterator<Element> Iterator() {
            return new NodeIterator<Element>(this, typeof(Element));
        }

        public override Node Filter(NodeFilter nodeFilter) {
            return (Element)base.Filter(nodeFilter);
        }

//\cond DO_NOT_DOCUMENT
        internal sealed class NodeList : iText.Sharpen.Runtime.JavaArrayList<Org.Jsoup.Nodes.Node> {
//\cond DO_NOT_DOCUMENT
            /// <summary>Tracks if the children have valid sibling indices.</summary>
            /// <remarks>Tracks if the children have valid sibling indices. We only need to reindex on siblingIndex() demand.
            ///     </remarks>
            internal bool validChildren = true;
//\endcond

            public NodeList(int size)
                : base(size) {
            }

//\cond DO_NOT_DOCUMENT
            /// <summary>The modCount is used to invalidate the cached element children.</summary>
            internal int ModCount() {
                return this.modCount;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal void IncrementMod() {
                this.modCount++;
            }
//\endcond
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void ReindexChildren() {
            int size = childNodes.Count;
            for (int i = 0; i < size; i++) {
                childNodes[i].SetSiblingIndex(i);
            }
            childNodes.validChildren = true;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void InvalidateChildren() {
            childNodes.validChildren = false;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual bool HasValidChildren() {
            return childNodes.validChildren;
        }
//\endcond

        public System.Collections.Generic.IEnumerator<Element> GetEnumerator() {
            return Iterator();
        }
        
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() {
            return GetEnumerator();
        }
    }
}
