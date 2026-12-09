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
    /// <summary>The base, abstract Node model.</summary>
    /// <remarks>
    /// The base, abstract Node model.
    /// <see cref="Element"/>
    /// ,
    /// <see cref="Document"/>
    /// ,
    /// <see cref="Comment"/>
    /// ,
    /// <see cref="TextNode"/>
    /// , et al.,
    /// are instances of Node.
    /// </remarks>
    /// <author>Jonathan Hedley, jonathan@hedley.net</author>
    public abstract class Node
#if !NETSTANDARD2_0
 : ICloneable
#endif
 {
//\cond DO_NOT_DOCUMENT
        internal static readonly IList<Org.Jsoup.Nodes.Node> EmptyNodes = iText.Sharpen.Runtime.JavaCollections.EmptyList
            <Org.Jsoup.Nodes.Node>();
//\endcond

//\cond DO_NOT_DOCUMENT
        internal const String EmptyString = "";
//\endcond

//\cond DO_NOT_DOCUMENT
        internal Element parentNode;
//\endcond

//\cond DO_NOT_DOCUMENT
        // Nodes don't always have parents
        internal int siblingIndex;
//\endcond

        /// <summary>Default constructor.</summary>
        /// <remarks>Default constructor. Doesn't set up base uri, children, or attributes; use with caution.</remarks>
        protected internal Node() {
        }

        /// <summary>Get the node name of this node.</summary>
        /// <remarks>Get the node name of this node. Use for debugging purposes and not logic switching (for that, use instanceof).
        ///     </remarks>
        /// <returns>node name</returns>
        public abstract String NodeName();

        /// <summary>Get the normalized name of this node.</summary>
        /// <remarks>
        /// Get the normalized name of this node. For node types other than Element, this is the same as
        /// <see cref="NodeName()"/>.
        /// For an Element, will be the lower-cased tag name.
        /// </remarks>
        /// <returns>normalized node name</returns>
        /// <since>1.15.4.</since>
        public virtual String NormalName() {
            return NodeName();
        }

        /// <summary>Get the node's value.</summary>
        /// <remarks>
        /// Get the node's value. For a TextNode, the whole text; for a Comment, the comment data; for an Element,
        /// wholeOwnText. Returns "" if there is no value.
        /// </remarks>
        /// <returns>the node's value</returns>
        public virtual String NodeValue() {
            return "";
        }

        /// <summary>Test if this node has the specified normalized name, in any namespace.</summary>
        /// <param name="normalName">
        /// a normalized element name (e.g.
        /// <c>div</c>
        /// ).
        /// </param>
        /// <returns>true if the element's normal name matches exactly</returns>
        /// <since>1.17.2</since>
        public virtual bool NameIs(String normalName) {
            return NormalName().Equals(normalName);
        }

        /// <summary>Test if this node's parent has the specified normalized name.</summary>
        /// <param name="normalName">
        /// a normalized name (e.g.
        /// <c>div</c>
        /// ).
        /// </param>
        /// <returns>true if the parent element's normal name matches exactly</returns>
        /// <since>1.17.2</since>
        public virtual bool ParentNameIs(String normalName) {
            return parentNode != null && parentNode.NormalName().Equals(normalName);
        }

        /// <summary>Test if this node's parent is an Element with the specified normalized name and namespace.</summary>
        /// <param name="normalName">
        /// a normalized element name (e.g.
        /// <c>div</c>
        /// ).
        /// </param>
        /// <param name="namespace">the namespace</param>
        /// <returns>true if the parent element's normal name matches exactly, and that element is in the specified namespace
        ///     </returns>
        /// <since>1.17.2</since>
        public virtual bool ParentElementIs(String normalName, String @namespace) {
            return parentNode != null && parentNode is Element && ((Element)parentNode).ElementIs(normalName, @namespace
                );
        }

        /// <summary>Check if this Node has an actual Attributes object.</summary>
        protected internal abstract bool HasAttributes();

        /// <summary>Checks if this node has a parent.</summary>
        /// <remarks>
        /// Checks if this node has a parent. Nodes won't have parents if (e.g.) they are newly created and not added as a child
        /// to an existing node, or if they are a
        /// <see cref="ShallowClone()"/>
        /// . In such cases,
        /// <see cref="Parent()"/>
        /// will return
        /// <see langword="null"/>.
        /// </remarks>
        /// <returns>if this node has a parent.</returns>
        public virtual bool HasParent() {
            return parentNode != null;
        }

        /// <summary>Get an attribute's value by its key.</summary>
        /// <remarks>
        /// Get an attribute's value by its key. <b>Case insensitive</b>
        /// <para />
        /// To get an absolute URL from an attribute that may be a relative URL, prefix the key with <c><b>abs:</b></c>,
        /// which is a shortcut to the
        /// <see cref="AbsUrl(System.String)"/>
        /// method.
        /// 
        /// E.g.:
        /// <blockquote><c>String url = a.attr("abs:href");</c></blockquote>
        /// </remarks>
        /// <param name="attributeKey">The attribute key.</param>
        /// <returns>The attribute, or empty string if not present (to avoid nulls).</returns>
        /// <seealso cref="Attributes()"/>
        /// <seealso cref="HasAttr(System.String)"/>
        /// <seealso cref="AbsUrl(System.String)"/>
        public virtual String Attr(String attributeKey) {
            Validate.NotNull(attributeKey);
            if (!HasAttributes()) {
                return EmptyString;
            }
            String val = Attributes().GetIgnoreCase(attributeKey);
            if (val.Length > 0) {
                return val;
            }
            else {
                if (attributeKey.StartsWith("abs:", System.StringComparison.Ordinal)) {
                    return AbsUrl(iText.Sharpen.Runtime.JavaString.SubString(attributeKey, "abs:".Length));
                }
                else {
                    return "";
                }
            }
        }

        /// <summary>Get each of the Element's attributes.</summary>
        /// <returns>attributes (which implements Iterable, with the same order as presented in the original HTML).</returns>
        public abstract Org.Jsoup.Nodes.Attributes Attributes();

        /// <summary>Get the number of attributes that this Node has.</summary>
        /// <returns>the number of attributes</returns>
        /// <since>1.14.2</since>
        public virtual int AttributesSize() {
            // added so that we can test how many attributes exist without implicitly creating the Attributes object
            return HasAttributes() ? Attributes().Size() : 0;
        }

        /// <summary>Set an attribute (key=value).</summary>
        /// <remarks>
        /// Set an attribute (key=value). If the attribute already exists, it is replaced. The attribute key comparison is
        /// <b>case insensitive</b>. The key will be set with case sensitivity as set in the parser settings.
        /// </remarks>
        /// <param name="attributeKey">The attribute key.</param>
        /// <param name="attributeValue">The attribute value.</param>
        /// <returns>this (for chaining)</returns>
        public virtual Org.Jsoup.Nodes.Node Attr(String attributeKey, String attributeValue) {
            Document doc = OwnerDocument();
            ParseSettings settings = doc != null ? doc.Parser().Settings() : ParseSettings.htmlDefault;
            attributeKey = settings.NormalizeAttribute(attributeKey);
            Attributes().PutIgnoreCase(attributeKey, (String)attributeValue);
            return this;
        }

        /// <summary>Test if this Node has an attribute.</summary>
        /// <remarks>Test if this Node has an attribute. <b>Case insensitive</b>.</remarks>
        /// <param name="attributeKey">The attribute key to check.</param>
        /// <returns>true if the attribute exists, false if not.</returns>
        public virtual bool HasAttr(String attributeKey) {
            Validate.NotNull(attributeKey);
            if (!HasAttributes()) {
                return false;
            }
            if (attributeKey.StartsWith("abs:", System.StringComparison.Ordinal)) {
                String key = iText.Sharpen.Runtime.JavaString.SubString(attributeKey, "abs:".Length);
                if (Attributes().HasKeyIgnoreCase(key) && !String.IsNullOrEmpty(AbsUrl(key))) {
                    return true;
                }
            }
            return Attributes().HasKeyIgnoreCase(attributeKey);
        }

        /// <summary>Remove an attribute from this node.</summary>
        /// <param name="attributeKey">The attribute to remove.</param>
        /// <returns>this (for chaining)</returns>
        public virtual Org.Jsoup.Nodes.Node RemoveAttr(String attributeKey) {
            Validate.NotNull(attributeKey);
            if (HasAttributes()) {
                Attributes().RemoveIgnoreCase(attributeKey);
            }
            return this;
        }

        /// <summary>Clear (remove) each of the attributes in this node.</summary>
        /// <returns>this, for chaining</returns>
        public virtual Org.Jsoup.Nodes.Node ClearAttributes() {
            if (HasAttributes()) {
                JavaIterator<Org.Jsoup.Nodes.Attribute> it = iText.Sharpen.Runtime.JavaCollections.Iterator(Attributes());
                while (it.HasNext()) {
                    it.Next();
                    it.Remove();
                }
            }
            return this;
        }

        /// <summary>Get the base URI that applies to this node.</summary>
        /// <remarks>
        /// Get the base URI that applies to this node. Will return an empty string if not defined. Used to make relative links
        /// absolute.
        /// </remarks>
        /// <returns>base URI</returns>
        /// <seealso cref="AbsUrl(System.String)"/>
        public abstract String BaseUri();

        /// <summary>Set the baseUri for just this node (not its descendants), if this Node tracks base URIs.</summary>
        /// <param name="baseUri">new URI</param>
        protected internal abstract void DoSetBaseUri(String baseUri);

        /// <summary>Update the base URI of this node and all of its descendants.</summary>
        /// <param name="baseUri">base URI to set</param>
        public virtual void SetBaseUri(String baseUri) {
            Validate.NotNull(baseUri);
            DoSetBaseUri(baseUri);
        }

        /// <summary>
        /// Get an absolute URL from a URL attribute that may be relative (such as an <c>&lt;a href&gt;</c> or
        /// <c>&lt;img src&gt;</c>).
        /// </summary>
        /// <remarks>
        /// Get an absolute URL from a URL attribute that may be relative (such as an <c>&lt;a href&gt;</c> or
        /// <c>&lt;img src&gt;</c>).
        /// <para />
        /// E.g.: <c>String absUrl = linkEl.absUrl("href");</c>
        /// 
        /// <para />
        /// If the attribute value is already absolute (i.e. it starts with a protocol, like
        /// <c>http://</c> or <c>https://</c> etc), and it successfully parses as a URL, the attribute is
        /// returned directly. Otherwise, it is treated as a URL relative to the element's
        /// <see cref="BaseUri()"/>
        /// , and made
        /// absolute using that.
        /// 
        /// <para />
        /// As an alternate, you can use the
        /// <see cref="Attr(System.String)"/>
        /// method with the <c>abs:</c> prefix, e.g.:
        /// <c>String absUrl = linkEl.attr("abs:href");</c>
        /// 
        /// </remarks>
        /// <param name="attributeKey">The attribute key</param>
        /// <returns>
        /// An absolute URL if one could be made, or an empty string (not null) if the attribute was missing or
        /// could not be made successfully into a URL.
        /// </returns>
        /// <seealso cref="Attr(System.String)"/>
        /// <seealso cref="System.Uri.URL(System.Uri, System.String)"/>
        public virtual String AbsUrl(String attributeKey) {
            Validate.NotEmpty((String)attributeKey);
            if (!(HasAttributes() && Attributes().HasKeyIgnoreCase(attributeKey))) {
                // not using hasAttr, so that we don't recurse down hasAttr->absUrl
                return "";
            }
            return Org.Jsoup.Internal.StringUtil.Resolve(BaseUri(), Attributes().GetIgnoreCase(attributeKey));
        }

        protected internal abstract IList<Org.Jsoup.Nodes.Node> EnsureChildNodes();

        /// <summary>Get a child node by its 0-based index.</summary>
        /// <param name="index">index of child node</param>
        /// <returns>the child node at this index.</returns>
        public virtual Org.Jsoup.Nodes.Node ChildNode(int index) {
            return EnsureChildNodes()[index];
        }

        /// <summary>Get this node's children.</summary>
        /// <remarks>
        /// Get this node's children. Presented as an unmodifiable list: new children can not be added, but the child nodes
        /// themselves can be manipulated.
        /// </remarks>
        /// <returns>list of children. If no children, returns an empty list.</returns>
        public virtual IList<Org.Jsoup.Nodes.Node> ChildNodes() {
            if (ChildNodeSize() == 0) {
                return EmptyNodes;
            }
            IList<Org.Jsoup.Nodes.Node> children = EnsureChildNodes();
            IList<Org.Jsoup.Nodes.Node> rewrap = new List<Org.Jsoup.Nodes.Node>(children.Count);
            // wrapped so that looping and moving will not throw a CME as the source changes
            iText.Sharpen.Runtime.JavaList.AddAll(rewrap, children);
            return iText.Sharpen.Runtime.JavaCollections.UnmodifiableList(rewrap);
        }

        /// <summary>Returns a deep copy of this node's children.</summary>
        /// <remarks>
        /// Returns a deep copy of this node's children. Changes made to these nodes will not be reflected in the original
        /// nodes
        /// </remarks>
        /// <returns>a deep copy of this node's children</returns>
        public virtual IList<Org.Jsoup.Nodes.Node> ChildNodesCopy() {
            IList<Org.Jsoup.Nodes.Node> nodes = EnsureChildNodes();
            List<Org.Jsoup.Nodes.Node> children = new List<Org.Jsoup.Nodes.Node>(nodes.Count);
            foreach (Org.Jsoup.Nodes.Node node in nodes) {
                iText.Sharpen.Runtime.JavaList.Add(children, node.Clone());
            }
            return children;
        }

        /// <summary>Get the number of child nodes that this node holds.</summary>
        /// <returns>the number of child nodes that this node holds.</returns>
        public abstract int ChildNodeSize();

        protected internal virtual Org.Jsoup.Nodes.Node[] ChildNodesAsArray() {
            return iText.Sharpen.Runtime.JavaCollections.ToArray<Org.Jsoup.Nodes.Node>(EnsureChildNodes(), new Org.Jsoup.Nodes.Node
                [0]);
        }

        /// <summary>Delete all this node's children.</summary>
        /// <returns>this node, for chaining</returns>
        public abstract Org.Jsoup.Nodes.Node Empty();

        /// <summary>Gets this node's parent node.</summary>
        /// <remarks>Gets this node's parent node. This is always an Element.</remarks>
        /// <returns>parent node; or null if no parent.</returns>
        /// <seealso cref="HasParent()"/>
        /// <seealso>#parentElement();</seealso>
        public virtual Org.Jsoup.Nodes.Node Parent() {
            return parentNode;
        }

        /// <summary>Gets this node's parent Element.</summary>
        /// <returns>parent element; or null if this node has no parent.</returns>
        /// <seealso cref="HasParent()"/>
        /// <since>1.21.1</since>
        public virtual Element ParentElement() {
            return parentNode;
        }

        /// <summary>Gets this node's parent node.</summary>
        /// <remarks>Gets this node's parent node. Not overridable by extending classes, so useful if you really just need the Node type.
        ///     </remarks>
        /// <returns>parent node; or null if no parent.</returns>
        public Org.Jsoup.Nodes.Node ParentNode() {
            return parentNode;
        }

        /// <summary>Get this node's root node; that is, its topmost ancestor.</summary>
        /// <remarks>
        /// Get this node's root node; that is, its topmost ancestor. If this node is the top ancestor, returns
        /// <c>this</c>.
        /// </remarks>
        /// <returns>topmost ancestor.</returns>
        public virtual Org.Jsoup.Nodes.Node Root() {
            Org.Jsoup.Nodes.Node node = this;
            while (node.parentNode != null) {
                node = node.parentNode;
            }
            return node;
        }

        /// <summary>Gets the Document associated with this Node.</summary>
        /// <returns>the Document associated with this Node, or null if there is no such Document.</returns>
        public virtual Document OwnerDocument() {
            Org.Jsoup.Nodes.Node node = this;
            while (node != null) {
                if (node is Document) {
                    return (Document)node;
                }
                node = node.parentNode;
            }
            return null;
        }

        /// <summary>Remove (delete) this node from the DOM tree.</summary>
        /// <remarks>
        /// Remove (delete) this node from the DOM tree. If this node has children, they are also removed. If this node is
        /// an orphan, nothing happens.
        /// </remarks>
        public virtual void Remove() {
            if (parentNode != null) {
                parentNode.RemoveChild(this);
            }
        }

        /// <summary>Insert the specified HTML into the DOM before this node (as a preceding sibling).</summary>
        /// <param name="html">HTML to add before this node</param>
        /// <returns>this node, for chaining</returns>
        /// <seealso cref="After(System.String)"/>
        public virtual Org.Jsoup.Nodes.Node Before(String html) {
            AddSiblingHtml(SiblingIndex(), html);
            return this;
        }

        /// <summary>Insert the specified node into the DOM before this node (as a preceding sibling).</summary>
        /// <param name="node">to add before this node</param>
        /// <returns>this node, for chaining</returns>
        /// <seealso cref="After(Node)"/>
        public virtual Org.Jsoup.Nodes.Node Before(Org.Jsoup.Nodes.Node node) {
            Validate.NotNull(node);
            Validate.NotNull(parentNode);
            // if the incoming node is a sibling of this, remove it first so siblingIndex is correct on add
            if (node.parentNode == parentNode) {
                node.Remove();
            }
            parentNode.AddChildren(SiblingIndex(), node);
            return this;
        }

        /// <summary>Insert the specified HTML into the DOM after this node (as a following sibling).</summary>
        /// <param name="html">HTML to add after this node</param>
        /// <returns>this node, for chaining</returns>
        /// <seealso cref="Before(System.String)"/>
        public virtual Org.Jsoup.Nodes.Node After(String html) {
            AddSiblingHtml(SiblingIndex() + 1, html);
            return this;
        }

        /// <summary>Insert the specified node into the DOM after this node (as a following sibling).</summary>
        /// <param name="node">to add after this node</param>
        /// <returns>this node, for chaining</returns>
        /// <seealso cref="Before(Node)"/>
        public virtual Org.Jsoup.Nodes.Node After(Org.Jsoup.Nodes.Node node) {
            Validate.NotNull(node);
            Validate.NotNull(parentNode);
            // if the incoming node is a sibling of this, remove it first so siblingIndex is correct on add
            if (node.parentNode == parentNode) {
                node.Remove();
            }
            parentNode.AddChildren(SiblingIndex() + 1, node);
            return this;
        }

        private void AddSiblingHtml(int index, String html) {
            Validate.NotNull(html);
            Validate.NotNull(parentNode);
            Element context = parentNode is Element ? (Element)parentNode : null;
            IList<Org.Jsoup.Nodes.Node> nodes = NodeUtils.Parser(this).ParseFragmentInput(html, (Element)context, BaseUri
                ());
            parentNode.AddChildren(index, iText.Sharpen.Runtime.JavaCollections.ToArray<Org.Jsoup.Nodes.Node>(nodes, new 
                Org.Jsoup.Nodes.Node[0]));
        }

        /// <summary>Wrap the supplied HTML around this node.</summary>
        /// <param name="html">
        /// HTML to wrap around this node, e.g.
        /// <c>&lt;div class="head"&gt;&lt;/div&gt;</c>
        /// . Can be arbitrarily deep. If
        /// the input HTML does not parse to a result starting with an Element, this will be a no-op.
        /// </param>
        /// <returns>this node, for chaining.</returns>
        public virtual Org.Jsoup.Nodes.Node Wrap(String html) {
            Validate.NotEmpty((String)html);
            // Parse context - parent (because wrapping), this, or null
            Element context = parentNode != null && parentNode is Element ? (Element)parentNode : this is Element ? (Element
                )this : null;
            IList<Org.Jsoup.Nodes.Node> wrapChildren = NodeUtils.Parser(this).ParseFragmentInput(html, (Element)context
                , BaseUri());
            Org.Jsoup.Nodes.Node wrapNode = wrapChildren[0];
            if (!(wrapNode is Element)) {
                // nothing to wrap with; noop
                return this;
            }
            Element wrap = (Element)wrapNode;
            Element deepest = GetDeepChild(wrap);
            if (parentNode != null) {
                parentNode.ReplaceChild(this, wrap);
            }
            deepest.AddChildren(this);
            // side effect of tricking wrapChildren to lose first
            // remainder (unbalanced wrap, like <div></div><p></p> -- The <p> is remainder
            if (wrapChildren.Count > 0) {
                //noinspection ForLoopReplaceableByForEach (beacause it allocates an Iterator which is wasteful here)
                for (int i = 0; i < wrapChildren.Count; i++) {
                    Org.Jsoup.Nodes.Node remainder = wrapChildren[i];
                    // if no parent, this could be the wrap node, so skip
                    if (wrap == remainder) {
                        continue;
                    }
                    if (remainder.parentNode != null) {
                        remainder.parentNode.RemoveChild(remainder);
                    }
                    wrap.After(remainder);
                }
            }
            return this;
        }

        /// <summary>Removes this node from the DOM, and moves its children up into the node's parent.</summary>
        /// <remarks>
        /// Removes this node from the DOM, and moves its children up into the node's parent. This has the effect of dropping
        /// the node but keeping its children.
        /// <para />
        /// For example, with the input html:
        /// 
        /// <para />
        /// <c>&lt;div&gt;One &lt;span&gt;Two &lt;b&gt;Three&lt;/b&gt;&lt;/span&gt;&lt;/div&gt;</c>
        /// 
        /// Calling
        /// <c>element.unwrap()</c>
        /// on the
        /// <c>span</c>
        /// element will result in the html:
        /// <para />
        /// <c>&lt;div&gt;One Two &lt;b&gt;Three&lt;/b&gt;&lt;/div&gt;</c>
        /// 
        /// and the
        /// <c>"Two "</c>
        /// 
        /// <see cref="TextNode"/>
        /// being returned.
        /// </remarks>
        /// <returns>the first child of this node, after the node has been unwrapped. @{code Null} if the node had no children.
        ///     </returns>
        /// <seealso cref="Remove()"/>
        /// <seealso cref="Wrap(System.String)"/>
        public virtual Org.Jsoup.Nodes.Node Unwrap() {
            Validate.NotNull(parentNode);
            Org.Jsoup.Nodes.Node firstChild = FirstChild();
            parentNode.AddChildren(SiblingIndex(), this.ChildNodesAsArray());
            this.Remove();
            return firstChild;
        }

        private static Element GetDeepChild(Element el) {
            Element child = el.FirstElementChild();
            while (child != null) {
                el = child;
                child = (Element)child.FirstElementChild();
            }
            return el;
        }

        /// <summary>Replace this node in the DOM with the supplied node.</summary>
        /// <param name="in">the node that will replace the existing node.</param>
        public virtual void ReplaceWith(Org.Jsoup.Nodes.Node @in) {
            Validate.NotNull(@in);
            if (parentNode == null) {
                parentNode = @in.parentNode;
            }
            // allows old to have been temp removed before replacing
            Validate.NotNull(parentNode);
            parentNode.ReplaceChild(this, @in);
        }

        protected internal virtual void SetParentNode(Org.Jsoup.Nodes.Node parentNode) {
            Validate.NotNull(parentNode);
            System.Diagnostics.Debug.Assert(parentNode is Element);
            parentNode.ValidateChild(this);
            SetParentNodeUnchecked((Element)parentNode);
        }

        /// <summary>Reparents this node without cycle validation; callers must validate first.</summary>
        private void SetParentNodeUnchecked(Element parentNode) {
            if (this.parentNode != null) {
                this.parentNode.RemoveChild(this);
            }
            this.parentNode = (Element)parentNode;
        }

        private const String CycleError = "Cannot add a node here because it would create a cycle.";

        /// <summary>Checks that the child is neither this node nor an ancestor of this node.</summary>
        private void ValidateChild(Org.Jsoup.Nodes.Node child) {
            Validate.IsFalse(child == this, CycleError);
            if (child.ChildNodeSize() == 0) {
                return;
            }
            for (Org.Jsoup.Nodes.Node ancestor = parentNode; ancestor != null; ancestor = ancestor.parentNode) {
                Validate.IsFalse(ancestor == child, CycleError);
            }
        }

        /// <summary>Checks every child before reparenting any of them.</summary>
        private void ValidateChildren(Org.Jsoup.Nodes.Node[] children) {
            Validate.NotNull(children);
            foreach (Org.Jsoup.Nodes.Node child in children) {
                Validate.NotNull(child, "Array must not contain any null objects");
                ValidateChild(child);
            }
        }

        protected internal virtual void ReplaceChild(Org.Jsoup.Nodes.Node @out, Org.Jsoup.Nodes.Node @in) {
            Validate.IsTrue(@out.parentNode == this);
            Validate.NotNull(@in);
            if (@out == @in) {
                return;
            }
            // no-op self replacement
            Element parent = (Element)this;
            ValidateChild(@in);
            @in.SetParentNodeUnchecked(parent);
            int index = @out.SiblingIndex();
            EnsureChildNodes()[index] = @in;
            @in.SetSiblingIndex(index);
            @out.parentNode = null;
            parent.childNodes.IncrementMod();
        }

        // as mod count not changed in set(), requires explicit update, to invalidate the child element cache
        protected internal virtual void RemoveChild(Org.Jsoup.Nodes.Node @out) {
            Validate.IsTrue(@out.parentNode == this);
            Element el = (Element)this;
            if (el.HasValidChildren()) {
                // can remove by index
                iText.Sharpen.Runtime.JavaList.RemoveAt(EnsureChildNodes(), @out.siblingIndex);
            }
            else {
                iText.Sharpen.Runtime.JavaList.Remove(EnsureChildNodes(), @out);
            }
            // iterates, but potentially not every one
            el.InvalidateChildren();
            @out.parentNode = null;
        }

        protected internal virtual void AddChildren(params Org.Jsoup.Nodes.Node[] children) {
            //most used. short circuit addChildren(int), which hits reindex children and array copy
            ValidateChildren(children);
            IList<Org.Jsoup.Nodes.Node> nodes = EnsureChildNodes();
            System.Diagnostics.Debug.Assert(this is Element);
            Element parent = (Element)this;
            foreach (Org.Jsoup.Nodes.Node child in children) {
                child.SetParentNodeUnchecked(parent);
                iText.Sharpen.Runtime.JavaList.Add(nodes, child);
                child.SetSiblingIndex(nodes.Count - 1);
            }
        }

        protected internal virtual void AddChildren(int index, params Org.Jsoup.Nodes.Node[] children) {
            // todo clean up all these and use the list, not the var array. just need to be careful when iterating the incoming (as we are removing as we go)
            Validate.NotNull(children);
            if (children.Length == 0) {
                return;
            }
            ValidateChildren(children);
            IList<Org.Jsoup.Nodes.Node> nodes = EnsureChildNodes();
            System.Diagnostics.Debug.Assert(this is Element);
            Element parent = (Element)this;
            // fast path - if used as a wrap (index=0, children = child[0].parent.children - do inplace
            Org.Jsoup.Nodes.Node firstParent = children[0].Parent();
            if (firstParent != null && firstParent.ChildNodeSize() == children.Length) {
                bool sameList = true;
                IList<Org.Jsoup.Nodes.Node> firstParentNodes = firstParent.EnsureChildNodes();
                // identity check contents to see if same
                int i = children.Length;
                while (i-- > 0) {
                    if (children[i] != firstParentNodes[i]) {
                        sameList = false;
                        break;
                    }
                }
                if (sameList) {
                    // moving, so OK to empty firstParent and short-circuit
                    firstParent.Empty();
                    iText.Sharpen.Runtime.JavaList.AddAll(nodes, index, iText.Sharpen.Runtime.JavaList.AsList<Org.Jsoup.Nodes.Node
                        >(children));
                    i = children.Length;
                    while (i-- > 0) {
                        children[i].SetParentNodeUnchecked(parent);
                    }
                    parent.InvalidateChildren();
                    return;
                }
            }
            foreach (Org.Jsoup.Nodes.Node child in children) {
                child.SetParentNodeUnchecked(parent);
            }
            iText.Sharpen.Runtime.JavaList.AddAll(nodes, index, iText.Sharpen.Runtime.JavaList.AsList<Org.Jsoup.Nodes.Node
                >(children));
            parent.InvalidateChildren();
        }

        protected internal virtual void ReparentChild(Org.Jsoup.Nodes.Node child) {
            child.SetParentNode(this);
        }

        /// <summary>Retrieves this node's sibling nodes.</summary>
        /// <remarks>
        /// Retrieves this node's sibling nodes. Similar to
        /// <see cref="ChildNodes()">node.parent.childNodes()</see>
        /// , but does not
        /// include this node (a node is not a sibling of itself).
        /// </remarks>
        /// <returns>node siblings. If the node has no parent, returns an empty list.</returns>
        public virtual IList<Org.Jsoup.Nodes.Node> SiblingNodes() {
            if (parentNode == null) {
                return iText.Sharpen.Runtime.JavaCollections.EmptyList<Org.Jsoup.Nodes.Node>();
            }
            IList<Org.Jsoup.Nodes.Node> nodes = parentNode.EnsureChildNodes();
            IList<Org.Jsoup.Nodes.Node> siblings = new List<Org.Jsoup.Nodes.Node>(nodes.Count - 1);
            foreach (Org.Jsoup.Nodes.Node node in nodes) {
                if (node != this) {
                    iText.Sharpen.Runtime.JavaList.Add(siblings, node);
                }
            }
            return siblings;
        }

        /// <summary>Get this node's next sibling.</summary>
        /// <returns>
        /// next sibling, or
        /// <see langword="null"/>
        /// if this is the last sibling
        /// </returns>
        public virtual Org.Jsoup.Nodes.Node NextSibling() {
            if (parentNode == null) {
                return null;
            }
            // root
            IList<Org.Jsoup.Nodes.Node> siblings = parentNode.EnsureChildNodes();
            int index = SiblingIndex() + 1;
            if (siblings.Count > index) {
                Org.Jsoup.Nodes.Node node = siblings[index];
                System.Diagnostics.Debug.Assert((node.siblingIndex == index));
                // sanity test that invalidations haven't missed
                return node;
            }
            else {
                return null;
            }
        }

        /// <summary>Get this node's previous sibling.</summary>
        /// <returns>the previous sibling, or @{code null} if this is the first sibling</returns>
        public virtual Org.Jsoup.Nodes.Node PreviousSibling() {
            if (parentNode == null) {
                return null;
            }
            // root
            if (SiblingIndex() > 0) {
                return parentNode.EnsureChildNodes()[siblingIndex - 1];
            }
            else {
                return null;
            }
        }

        /// <summary>Get the list index of this node in its node sibling list.</summary>
        /// <remarks>
        /// Get the list index of this node in its node sibling list. E.g. if this is the first node
        /// sibling, returns 0.
        /// </remarks>
        /// <returns>position in node sibling list</returns>
        /// <seealso cref="Element.ElementSiblingIndex()"/>
        public virtual int SiblingIndex() {
            if (parentNode != null && !parentNode.childNodes.validChildren) {
                parentNode.ReindexChildren();
            }
            return siblingIndex;
        }

        protected internal virtual void SetSiblingIndex(int siblingIndex) {
            this.siblingIndex = siblingIndex;
        }

        /// <summary>
        /// Gets the first child node of this node, or
        /// <see langword="null"/>
        /// if there is none.
        /// </summary>
        /// <remarks>
        /// Gets the first child node of this node, or
        /// <see langword="null"/>
        /// if there is none. This could be any Node type, such as an
        /// Element, TextNode, Comment, etc. Use
        /// <see cref="Element.FirstElementChild()"/>
        /// to get the first Element child.
        /// </remarks>
        /// <returns>the first child node, or null if there are no children.</returns>
        /// <seealso cref="Element.FirstElementChild()"/>
        /// <seealso cref="LastChild()"/>
        /// <since>1.15.2</since>
        public virtual Org.Jsoup.Nodes.Node FirstChild() {
            if (ChildNodeSize() == 0) {
                return null;
            }
            return EnsureChildNodes()[0];
        }

        /// <summary>
        /// Gets the last child node of this node, or
        /// <see langword="null"/>
        /// if there is none.
        /// </summary>
        /// <returns>the last child node, or null if there are no children.</returns>
        /// <seealso cref="Element.LastElementChild()"/>
        /// <seealso cref="FirstChild()"/>
        /// <since>1.15.2</since>
        public virtual Org.Jsoup.Nodes.Node LastChild() {
            int size = ChildNodeSize();
            if (size == 0) {
                return null;
            }
            IList<Org.Jsoup.Nodes.Node> children = EnsureChildNodes();
            return children[size - 1];
        }

        /// <summary>Gets the first sibling of this node.</summary>
        /// <remarks>Gets the first sibling of this node. That may be this node.</remarks>
        /// <returns>the first sibling node</returns>
        /// <since>1.21.1</since>
        public virtual Org.Jsoup.Nodes.Node FirstSibling() {
            if (parentNode != null) {
                //noinspection DataFlowIssue
                return parentNode.FirstChild();
            }
            else {
                return this;
            }
        }

        // orphan is its own first sibling
        /// <summary>Gets the last sibling of this node.</summary>
        /// <remarks>Gets the last sibling of this node. That may be this node.</remarks>
        /// <returns>the last sibling (aka the parent's last child)</returns>
        /// <since>1.21.1</since>
        public virtual Org.Jsoup.Nodes.Node LastSibling() {
            if (parentNode != null) {
                //noinspection DataFlowIssue (not nullable, would be this if no other sibs)
                return parentNode.LastChild();
            }
            else {
                return this;
            }
        }

        /// <summary>Gets the next sibling Element of this node.</summary>
        /// <remarks>
        /// Gets the next sibling Element of this node. E.g., if a
        /// <c>div</c>
        /// contains two
        /// <c>p</c>
        /// s, the
        /// <c>nextElementSibling</c>
        /// of the first
        /// <c>p</c>
        /// is the second
        /// <c>p</c>.
        /// <para />This is similar to
        /// <see cref="NextSibling()"/>
        /// , but specifically finds only Elements.
        /// </remarks>
        /// <returns>the next element, or null if there is no next element</returns>
        /// <seealso cref="PreviousElementSibling()"/>
        public virtual Element NextElementSibling() {
            Org.Jsoup.Nodes.Node next = this;
            while ((next = (Org.Jsoup.Nodes.Node)next.NextSibling()) != null) {
                if (next is Element) {
                    return (Element)next;
                }
            }
            return null;
        }

        /// <summary>Gets the previous Element sibling of this node.</summary>
        /// <returns>the previous element, or null if there is no previous element</returns>
        /// <seealso cref="NextElementSibling()"/>
        public virtual Element PreviousElementSibling() {
            Org.Jsoup.Nodes.Node prev = this;
            while ((prev = (Org.Jsoup.Nodes.Node)prev.PreviousSibling()) != null) {
                if (prev is Element) {
                    return (Element)prev;
                }
            }
            return null;
        }

        /// <summary>Perform a depth-first traversal through this node and its descendants.</summary>
        /// <param name="nodeVisitor">the visitor callbacks to perform on each node</param>
        /// <returns>this node, for chaining</returns>
        public virtual Org.Jsoup.Nodes.Node Traverse(NodeVisitor nodeVisitor) {
            Validate.NotNull(nodeVisitor);
            nodeVisitor.Traverse(this);
            return this;
        }

        /// <summary>Perform the supplied action on this Node and each of its descendants, during a depth-first traversal.
        ///     </summary>
        /// <remarks>
        /// Perform the supplied action on this Node and each of its descendants, during a depth-first traversal. Nodes may be
        /// inspected, changed, added, replaced, or removed.
        /// </remarks>
        /// <param name="action">the function to perform on the node</param>
        /// <returns>this Node, for chaining</returns>
        /// <seealso cref="iText.Sharpen.Runtime.JavaCollections.ForEach(System.Action{T})"/>
        public virtual Org.Jsoup.Nodes.Node ForEachNode(Action<Org.Jsoup.Nodes.Node> action) {
            Validate.NotNull(action);
            iText.Sharpen.Runtime.JavaCollections.ForEach(NodeStream(), action);
            return this;
        }

        /// <summary>Perform a depth-first controllable traversal through this node and its descendants.</summary>
        /// <param name="nodeFilter">the filter callbacks to perform on each node</param>
        /// <returns>this node, for chaining</returns>
        public virtual Org.Jsoup.Nodes.Node Filter(NodeFilter nodeFilter) {
            Validate.NotNull(nodeFilter);
            nodeFilter.Traverse(this);
            return this;
        }

        /// <summary>Returns a Stream of this Node and all of its descendant Nodes.</summary>
        /// <remarks>Returns a Stream of this Node and all of its descendant Nodes. The stream has document order.</remarks>
        /// <returns>a stream of all nodes.</returns>
        /// <seealso cref="Element.Stream()"/>
        /// <since>1.17.1</since>
        public virtual IEnumerable<Org.Jsoup.Nodes.Node> NodeStream() {
            return NodeUtils.Stream<Org.Jsoup.Nodes.Node>(this);
        }

        /// <summary>Returns a Stream of this and descendant nodes, containing only nodes of the specified type.</summary>
        /// <remarks>
        /// Returns a Stream of this and descendant nodes, containing only nodes of the specified type. The stream has document
        /// order.
        /// </remarks>
        /// <returns>a stream of nodes filtered by type.</returns>
        /// <seealso cref="Element.Stream()"/>
        /// <since>1.17.1</since>
        public virtual IEnumerable<T> NodeStream<T>()
            where T : Org.Jsoup.Nodes.Node {
            System.Type type = typeof(T);
            return NodeUtils.Stream<T>(this);
        }

        /// <summary>Get the outer HTML of this node.</summary>
        /// <remarks>
        /// Get the outer HTML of this node. For example, on a
        /// <c>p</c>
        /// element, this may return
        /// <c>&lt;p&gt;Para&lt;/p&gt;</c>.
        /// </remarks>
        /// <returns>the outer HTML of this node</returns>
        /// <seealso cref="Element.Html()"/>
        /// <seealso cref="OuterHtml{T}(System.Text.StringBuilder)"/>
        /// <seealso cref="Element.Text()"/>
        public virtual String OuterHtml() {
            StringBuilder sb = StringUtil.BorrowBuilder();
            OuterHtml(QuietAppendable.Wrap(sb));
            return StringUtil.ReleaseBuilder(sb);
        }

        /// <summary>Write this node and its children to the given StringBuilder.</summary>
        /// <param name="appendable">the StringBuilder to write to</param>
        /// <returns>the supplied StringBuilder, for chaining</returns>
        public virtual StringBuilder OuterHtml(StringBuilder appendable) {
            OuterHtml(QuietAppendable.Wrap(appendable));
            return appendable;
        }


        /// <summary>Append the outer HTML of this node to the internal output.</summary>
        protected internal virtual void OuterHtml(QuietAppendable accum) {
            Printer printer = Printer.PrinterFor(this, accum);
            printer.Traverse(this);
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Append this node's opening or complete HTML to the internal output.</summary>
        /// <param name="accum">the internal output</param>
        /// <param name="out">the output settings</param>
        internal abstract void OuterHtmlHead(QuietAppendable accum, Document.OutputSettings @out);
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Append this node's closing HTML, if any, to the internal output.</summary>
        /// <param name="accum">the internal output</param>
        /// <param name="out">the output settings</param>
        internal abstract void OuterHtmlTail(QuietAppendable accum, Document.OutputSettings @out);
//\endcond

        /// <summary>Write this node's HTML to the given StringBuilder.</summary>
        /// <remarks>For an Element this is its inner HTML, for other node types its outer HTML.</remarks>
        /// <param name="appendable">the StringBuilder to write to</param>
        /// <returns>the supplied StringBuilder, for chaining</returns>
        public virtual StringBuilder Html(StringBuilder appendable) {
            OuterHtml(appendable);
            return appendable;
        }


        /// <summary>Get the source range (start and end positions) in the original input source from which this node was parsed.
        ///     </summary>
        /// <remarks>
        /// Get the source range (start and end positions) in the original input source from which this node was parsed.
        /// Position tracking must be enabled prior to parsing the content. For an Element, this will be the positions of the
        /// start tag.
        /// </remarks>
        /// <returns>
        /// the range for the start of the node, or
        /// <c>untracked</c>
        /// if its range was not tracked.
        /// </returns>
        /// <seealso cref="Org.Jsoup.Parser.Parser.SetTrackPosition(bool)"/>
        /// <seealso cref="Range.IsImplicit()"/>
        /// <seealso cref="Element.EndSourceRange()"/>
        /// <seealso cref="Attributes.SourceRange(System.String)"/>
        /// <since>1.15.2</since>
        public virtual Org.Jsoup.Nodes.Range SourceRange() {
            return Org.Jsoup.Nodes.Range.OfStart(this);
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Gets the range spans, if source tracking was used.</summary>
        internal virtual Range.Spans Spans() {
            if (!HasAttributes()) {
                return null;
            }
            return Attributes().Spans();
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Gets or creates range spans for this node.</summary>
        internal virtual Range.Spans EnsureSpans() {
            return Attributes().EnsureSpans();
        }
//\endcond

        /// <summary>Gets this node's outer HTML.</summary>
        /// <returns>outer HTML.</returns>
        /// <seealso cref="OuterHtml()"/>
        public override String ToString() {
            return OuterHtml();
        }

        [System.ObsoleteAttribute(@"internal method moved into Printer; will be removed in jsoup 1.24.1.")]
        protected internal virtual void Indent(StringBuilder accum, int depth, Document.OutputSettings @out) {
            accum.Append('\n').Append(StringUtil.Padding(depth * @out.IndentAmount(), @out.MaxPaddingWidth()));
        }

        /// <summary>Check if this node is the same instance of another (object identity test).</summary>
        /// <remarks>
        /// Check if this node is the same instance of another (object identity test).
        /// <para />For a node value equality check, see
        /// <see cref="HasSameValue(System.Object)"/>
        /// 
        /// </remarks>
        /// <param name="o">other object to compare to</param>
        /// <returns>true if the content of this node is the same as the other</returns>
        /// <seealso cref="HasSameValue(System.Object)"/>
        public override bool Equals(Object o) {
            // implemented just so that javadoc is clear this is an identity test
            return this == o;
        }

        /// <summary>Provides a hashCode for this Node, based on its object identity.</summary>
        /// <remarks>
        /// Provides a hashCode for this Node, based on its object identity. Changes to the Node's content will not impact the
        /// result.
        /// </remarks>
        /// <returns>an object identity based hashcode for this Node</returns>
        public override int GetHashCode() {
            // implemented so that javadoc and scanners are clear this is an identity test
            return base.GetHashCode();
        }

        /// <summary>Check if this node has the same content as another node.</summary>
        /// <remarks>
        /// Check if this node has the same content as another node. A node is considered the same if its name, attributes and content match the
        /// other node; particularly its position in the tree does not influence its similarity.
        /// </remarks>
        /// <param name="o">other object to compare to</param>
        /// <returns>true if the content of this node is the same as the other</returns>
        public virtual bool HasSameValue(Object o) {
            if (this == o) {
                return true;
            }
            if (o == null || GetType() != o.GetType()) {
                return false;
            }
            return this.OuterHtml().Equals(((Org.Jsoup.Nodes.Node)o).OuterHtml());
        }

        /// <summary>Create a stand-alone, deep copy of this node, and all of its children.</summary>
        /// <remarks>
        /// Create a stand-alone, deep copy of this node, and all of its children. The cloned node will have no siblings.
        /// <para /><list type="bullet">
        /// <item><description>If this node is a
        /// <see cref="LeafNode"/>
        /// , the clone will have no parent.
        /// </description></item>
        /// <item><description>If this node is an
        /// <see cref="Element"/>
        /// , the clone will have a simple owning
        /// <see cref="Document"/>
        /// to retain the
        /// configured output settings and parser.
        /// </description></item>
        /// </list>
        /// <para />The cloned node may be adopted into another Document or node structure using
        /// <see cref="Element.AppendChild(Node)"/>.
        /// </remarks>
        /// <returns>a stand-alone cloned node, including clones of any children</returns>
        /// <seealso cref="ShallowClone()"/>
        public virtual Org.Jsoup.Nodes.Node Clone() {
            // because it does call super.clone in doClone - analysis just isn't following
            Org.Jsoup.Nodes.Node thisClone = DoClone(null);
            // splits for orphan
            // Queue up nodes that need their children cloned (BFS).
            JavaLinkedList<Org.Jsoup.Nodes.Node> nodesToProcess = new JavaLinkedList<Org.Jsoup.Nodes.Node>();
            iText.Sharpen.Runtime.JavaList.Add(nodesToProcess, thisClone);
            while (!iText.Sharpen.Runtime.JavaList.IsEmpty(nodesToProcess)) {
                Org.Jsoup.Nodes.Node currParent = nodesToProcess.RemoveFirst();
                int size = currParent.ChildNodeSize();
                for (int i = 0; i < size; i++) {
                    IList<Org.Jsoup.Nodes.Node> childNodes = currParent.EnsureChildNodes();
                    Org.Jsoup.Nodes.Node childClone = childNodes[i].DoClone(currParent);
                    childNodes[i] = childClone;
                    iText.Sharpen.Runtime.JavaList.Add(nodesToProcess, childClone);
                }
            }
            return thisClone;
        }

        /// <summary>Create a stand-alone, shallow copy of this node.</summary>
        /// <remarks>
        /// Create a stand-alone, shallow copy of this node. None of its children (if any) will be cloned, and it will have
        /// no parent or sibling nodes.
        /// </remarks>
        /// <returns>a single independent copy of this node</returns>
        /// <seealso cref="Clone()"/>
        public virtual Org.Jsoup.Nodes.Node ShallowClone() {
            return DoClone(null);
        }

        /// <summary>Return a clone of the node using the given parent (which can be null).</summary>
        /// <remarks>Not a deep copy of children.</remarks>
        protected internal virtual Org.Jsoup.Nodes.Node DoClone(Org.Jsoup.Nodes.Node parent) {
            System.Diagnostics.Debug.Assert(parent == null || parent is Element);
            Org.Jsoup.Nodes.Node clone = (Org.Jsoup.Nodes.Node)MemberwiseClone();
            // can be null, to create an orphan split
            clone.parentNode = (Element)parent;
            clone.siblingIndex = parent == null ? 0 : SiblingIndex();
            // if not keeping the parent, shallowClone the ownerDocument to preserve its settings
            if (parent == null && !(this is Document)) {
                Document doc = OwnerDocument();
                if (doc != null) {
                    Document docClone = (Document)doc.ShallowClone();
                    clone.parentNode = docClone;
                    iText.Sharpen.Runtime.JavaList.Add(docClone.EnsureChildNodes(), clone);
                }
            }
            return clone;
        }


#if !NETSTANDARD2_0
        object System.ICloneable.Clone() {
            return Clone();
        }
#endif
        /*
        * Return a clone of the node using the given parent (which can be null).
        * Not a deep copy of children.
        */
    }
}
