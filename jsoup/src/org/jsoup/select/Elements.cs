/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using System.Linq;
using Org.Jsoup.Helper;
using Org.Jsoup.Nodes;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Select {
    /// <summary>
    /// A list of
    /// <see cref="Org.Jsoup.Nodes.Element"/>
    /// s, with methods that act on every element in the list.
    /// </summary>
    /// <remarks>
    /// A list of
    /// <see cref="Org.Jsoup.Nodes.Element"/>
    /// s, with methods that act on every element in the list.
    /// <para />To get an
    /// <c>Elements</c>
    /// object, use the
    /// <see cref="Org.Jsoup.Nodes.Element.Select(System.String)"/>
    /// method.
    /// <para />Methods that
    /// <see cref="Set(int, Org.Jsoup.Nodes.Element)">set</see>
    /// ,
    /// <see cref="iText.Sharpen.Runtime.JavaList.RemoveAt(int)">remove</see>
    /// , or
    /// <see cref="Nodes{T}.ReplaceAll(iText.Sharpen.Runtime.JavaUnaryOperator{T})">replace</see>
    /// Elements in the list will also act on the underlying
    /// <see cref="Org.Jsoup.Nodes.Document">DOM</see>.
    /// </remarks>
    /// <author>Jonathan Hedley, jonathan@hedley.net</author>
    public class Elements : Nodes<Element> {
        public Elements() {
        }

        public Elements(int initialCapacity)
            : base(initialCapacity) {
        }

        public Elements(ICollection<Element> elements)
            : base(elements) {
        }

        public Elements(IList<Element> elements)
            : base(elements) {
        }

        public Elements(params Element[] elements)
            : base(iText.Sharpen.Runtime.JavaList.AsList<Element>(elements)) {
        }

        /// <summary>Creates a deep copy of these elements.</summary>
        /// <returns>a deep copy</returns>
        public override Object Clone() {
            Org.Jsoup.Select.Elements clone = new Org.Jsoup.Select.Elements(Count);
            foreach (Element e in this) {
                iText.Sharpen.Runtime.JavaList.Add(clone, ((Element)e.Clone()));
            }
            return clone;
        }

        /// <summary>Convenience method to get the Elements as a plain ArrayList.</summary>
        /// <remarks>
        /// Convenience method to get the Elements as a plain ArrayList. This allows modification to the list of elements
        /// without modifying the source Document. I.e. whereas calling
        /// <c>elements.remove(0)</c>
        /// will remove the element from
        /// both the Elements and the DOM,
        /// <c>elements.asList().remove(0)</c>
        /// will remove the element from the list only.
        /// <para />Each Element is still the same DOM connected Element.
        /// </remarks>
        /// <returns>a new ArrayList containing the elements in this list</returns>
        /// <since>1.19.2</since>
        /// <seealso cref="Elements(System.Collections.Generic.IList{E})"/>
        public override List<Element> AsList() {
            return new List<Element>(this);
        }

        // attribute methods
        /// <summary>Get an attribute value from the first matched element that has the attribute.</summary>
        /// <param name="attributeKey">The attribute key.</param>
        /// <returns>
        /// The attribute value from the first matched element that has the attribute. If no elements were matched (isEmpty() == true),
        /// or if the no elements have the attribute, returns empty string.
        /// </returns>
        /// <seealso cref="HasAttr(System.String)"/>
        public virtual String Attr(String attributeKey) {
            foreach (Element element in this) {
                if (element.HasAttr(attributeKey)) {
                    return element.Attr(attributeKey);
                }
            }
            return "";
        }

        /// <summary>Checks if any of the matched elements have this attribute defined.</summary>
        /// <param name="attributeKey">attribute key</param>
        /// <returns>true if any of the elements have the attribute; false if none do.</returns>
        public virtual bool HasAttr(String attributeKey) {
            foreach (Element element in this) {
                if (element.HasAttr(attributeKey)) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>Get the attribute value for each of the matched elements.</summary>
        /// <remarks>
        /// Get the attribute value for each of the matched elements. If an element does not have this attribute, no value is
        /// included in the result set for that element.
        /// </remarks>
        /// <param name="attributeKey">
        /// the attribute name to return values for. You can add the
        /// <c>abs:</c>
        /// prefix to the key to
        /// get absolute URLs from relative URLs, e.g.:
        /// <c>doc.select("a").eachAttr("abs:href")</c>
        /// .
        /// </param>
        /// <returns>a list of each element's attribute value for the attribute</returns>
        public virtual IList<String> EachAttr(String attributeKey) {
            IList<String> attrs = new List<String>(Count);
            foreach (Element element in this) {
                if (element.HasAttr(attributeKey)) {
                    iText.Sharpen.Runtime.JavaList.Add(attrs, element.Attr(attributeKey));
                }
            }
            return attrs;
        }

        /// <summary>Set an attribute on all matched elements.</summary>
        /// <param name="attributeKey">attribute key</param>
        /// <param name="attributeValue">attribute value</param>
        /// <returns>this</returns>
        public virtual Org.Jsoup.Select.Elements Attr(String attributeKey, String attributeValue) {
            foreach (Element element in this) {
                element.Attr(attributeKey, attributeValue);
            }
            return this;
        }

        /// <summary>Remove an attribute from every matched element.</summary>
        /// <param name="attributeKey">The attribute to remove.</param>
        /// <returns>this (for chaining)</returns>
        public virtual Org.Jsoup.Select.Elements RemoveAttr(String attributeKey) {
            foreach (Element element in this) {
                element.RemoveAttr(attributeKey);
            }
            return this;
        }

        /// <summary>
        /// Add the class name to every matched element's
        /// <c>class</c>
        /// attribute.
        /// </summary>
        /// <param name="className">class name to add</param>
        /// <returns>this</returns>
        public virtual Org.Jsoup.Select.Elements AddClass(String className) {
            foreach (Element element in this) {
                element.AddClass(className);
            }
            return this;
        }

        /// <summary>
        /// Remove the class name from every matched element's
        /// <c>class</c>
        /// attribute, if present.
        /// </summary>
        /// <param name="className">class name to remove</param>
        /// <returns>this</returns>
        public virtual Org.Jsoup.Select.Elements RemoveClass(String className) {
            foreach (Element element in this) {
                element.RemoveClass(className);
            }
            return this;
        }

        /// <summary>
        /// Toggle the class name on every matched element's
        /// <c>class</c>
        /// attribute.
        /// </summary>
        /// <param name="className">class name to add if missing, or remove if present, from every element.</param>
        /// <returns>this</returns>
        public virtual Org.Jsoup.Select.Elements ToggleClass(String className) {
            foreach (Element element in this) {
                element.ToggleClass(className);
            }
            return this;
        }

        /// <summary>
        /// Determine if any of the matched elements have this class name set in their
        /// <c>class</c>
        /// attribute.
        /// </summary>
        /// <param name="className">class name to check for</param>
        /// <returns>true if any do, false if none do</returns>
        public virtual bool HasClass(String className) {
            foreach (Element element in this) {
                if (element.HasClass(className)) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>Get the form element's value of the first matched element.</summary>
        /// <returns>The form element's value, or empty if not set.</returns>
        /// <seealso cref="Org.Jsoup.Nodes.Element.Val()"/>
        public virtual String Val() {
            if (Count > 0) {
                //noinspection ConstantConditions
                return First().Val();
            }
            else {
                // first() != null as size() > 0
                return "";
            }
        }

        /// <summary>Set the form element's value in each of the matched elements.</summary>
        /// <param name="value">The value to set into each matched element</param>
        /// <returns>this (for chaining)</returns>
        public virtual Org.Jsoup.Select.Elements Val(String value) {
            foreach (Element element in this) {
                element.Val(value);
            }
            return this;
        }

        /// <summary>Get the combined text of all the matched elements.</summary>
        /// <remarks>
        /// Get the combined text of all the matched elements.
        /// <para />
        /// Note that it is possible to get repeats if the matched elements contain both parent elements and their own
        /// children, as the Element.text() method returns the combined text of a parent and all its children.
        /// </remarks>
        /// <returns>string of all text: unescaped and no HTML.</returns>
        /// <seealso cref="Org.Jsoup.Nodes.Element.Text()"/>
        /// <seealso cref="EachText()"/>
        public virtual String Text() {
            return string.Join(" ", this.Select((arg0) => arg0.Text()));
        }

        /// <summary>Test if any matched Element has any text content, that is not just whitespace.</summary>
        /// <returns>true if any element has non-blank text content.</returns>
        /// <seealso cref="Org.Jsoup.Nodes.Element.HasText()"/>
        public virtual bool HasText() {
            foreach (Element element in this) {
                if (element.HasText()) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>Get the text content of each of the matched elements.</summary>
        /// <remarks>
        /// Get the text content of each of the matched elements. If an element has no text, then it is not included in the
        /// result.
        /// </remarks>
        /// <returns>A list of each matched element's text content.</returns>
        /// <seealso cref="Org.Jsoup.Nodes.Element.Text()"/>
        /// <seealso cref="Org.Jsoup.Nodes.Element.HasText()"/>
        /// <seealso cref="Text()"/>
        public virtual IList<String> EachText() {
            List<String> texts = new List<String>(Count);
            foreach (Element el in this) {
                if (el.HasText()) {
                    iText.Sharpen.Runtime.JavaList.Add(texts, el.Text());
                }
            }
            return texts;
        }

        /// <summary>Get the combined inner HTML of all matched elements.</summary>
        /// <returns>string of all element's inner HTML.</returns>
        /// <seealso cref="Text()"/>
        /// <seealso cref="Nodes{T}.OuterHtml()"/>
        public virtual String Html() {
            return string.Join("\n", this.Select((arg0) => arg0.Html()));
        }

        /// <summary>Update (rename) the tag name of each matched element.</summary>
        /// <remarks>
        /// Update (rename) the tag name of each matched element. For example, to change each
        /// <c>&lt;i&gt;</c>
        /// to a
        /// <c>&lt;em&gt;</c>
        /// , do
        /// <c>doc.select("i").tagName("em");</c>
        /// </remarks>
        /// <param name="tagName">the new tag name</param>
        /// <returns>this, for chaining</returns>
        /// <seealso cref="Org.Jsoup.Nodes.Element.TagName(System.String)"/>
        public virtual Org.Jsoup.Select.Elements TagName(String tagName) {
            foreach (Element element in this) {
                element.TagName(tagName);
            }
            return this;
        }

        /// <summary>Set the inner HTML of each matched element.</summary>
        /// <param name="html">HTML to parse and set into each matched element.</param>
        /// <returns>this, for chaining</returns>
        /// <seealso cref="Org.Jsoup.Nodes.Element.Html(System.String)"/>
        public virtual Org.Jsoup.Select.Elements Html(String html) {
            foreach (Element element in this) {
                element.Html(html);
            }
            return this;
        }

        /// <summary>Add the supplied HTML to the start of each matched element's inner HTML.</summary>
        /// <param name="html">HTML to add inside each element, before the existing HTML</param>
        /// <returns>this, for chaining</returns>
        /// <seealso cref="Org.Jsoup.Nodes.Element.Prepend(System.String)"/>
        public virtual Org.Jsoup.Select.Elements Prepend(String html) {
            foreach (Element element in this) {
                element.Prepend(html);
            }
            return this;
        }

        /// <summary>Add the supplied node to the start of each matched element's inner HTML.</summary>
        /// <remarks>Add the supplied node to the start of each matched element's inner HTML. The node is cloned for each target.
        ///     </remarks>
        /// <param name="node">the node to add inside each element, before the existing HTML</param>
        /// <returns>this, for chaining</returns>
        /// <seealso cref="Org.Jsoup.Nodes.Element.PrependChild(Org.Jsoup.Nodes.Node)"/>
        public virtual Org.Jsoup.Select.Elements Prepend(Node node) {
            return Insert(node, (arg0, arg1) => arg0.PrependChild(arg1));
        }

        /// <summary>Add the supplied HTML to the end of each matched element's inner HTML.</summary>
        /// <param name="html">HTML to add inside each element, after the existing HTML</param>
        /// <returns>this, for chaining</returns>
        /// <seealso cref="Org.Jsoup.Nodes.Element.Append(System.String)"/>
        public virtual Org.Jsoup.Select.Elements Append(String html) {
            foreach (Element element in this) {
                element.Append(html);
            }
            return this;
        }

        /// <summary>Add the supplied node to the end of each matched element's inner HTML.</summary>
        /// <remarks>Add the supplied node to the end of each matched element's inner HTML. The node is cloned for each target.
        ///     </remarks>
        /// <param name="node">the node to add inside each element, after the existing HTML</param>
        /// <returns>this, for chaining</returns>
        /// <seealso cref="Org.Jsoup.Nodes.Element.AppendChild(Org.Jsoup.Nodes.Node)"/>
        public virtual Org.Jsoup.Select.Elements Append(Node node) {
            return Insert(node, (arg0, arg1) => arg0.AppendChild(arg1));
        }

        /// <summary>Insert the supplied HTML before each matched element's outer HTML.</summary>
        /// <param name="html">HTML to insert before each element</param>
        /// <returns>this, for chaining</returns>
        /// <seealso cref="Org.Jsoup.Nodes.Element.Before(System.String)"/>
        public override Org.Jsoup.Select.Nodes<Element> Before(String html) {
            base.Before(html);
            return this;
        }

        /// <summary>Insert the supplied node before each matched element's outer HTML.</summary>
        /// <remarks>Insert the supplied node before each matched element's outer HTML. The node is cloned for each target.
        ///     </remarks>
        /// <param name="node">the node to insert before each element</param>
        /// <returns>this, for chaining</returns>
        /// <seealso cref="Org.Jsoup.Nodes.Element.Before(Org.Jsoup.Nodes.Node)"/>
        public virtual Org.Jsoup.Select.Elements Before(Node node) {
            return Insert(node, (arg0, arg1) => arg0.Before(arg1));
        }

        /// <summary>Insert the supplied HTML after each matched element's outer HTML.</summary>
        /// <param name="html">HTML to insert after each element</param>
        /// <returns>this, for chaining</returns>
        /// <seealso cref="Org.Jsoup.Nodes.Element.After(System.String)"/>
        public override Org.Jsoup.Select.Nodes<Element> After(String html) {
            base.After(html);
            return this;
        }

        /// <summary>Insert the supplied node after each matched element's outer HTML.</summary>
        /// <remarks>Insert the supplied node after each matched element's outer HTML. The node is cloned for each target.
        ///     </remarks>
        /// <param name="node">the node to insert after each element</param>
        /// <returns>this, for chaining</returns>
        /// <seealso cref="Org.Jsoup.Nodes.Element.After(Org.Jsoup.Nodes.Node)"/>
        public virtual Org.Jsoup.Select.Elements After(Node node) {
            return Insert(node, (arg0, arg1) => arg0.After(arg1));
        }

        /// <summary>Applies a node insertion to each matched element, cloning the node for each target.</summary>
        /// <param name="node">the node to insert</param>
        /// <param name="inserter">the insertion operation</param>
        /// <returns>this, for chaining</returns>
        private Org.Jsoup.Select.Elements Insert(Node node, Action<Element, Node> inserter) {
            Validate.NotNull(node);
            foreach (Element element in this) {
                inserter(element, node.Clone());
            }
            return this;
        }

        /// <summary>Wrap the supplied HTML around each matched elements.</summary>
        /// <remarks>
        /// Wrap the supplied HTML around each matched elements. For example, with HTML
        /// <c>&lt;p&gt;&lt;b&gt;This&lt;/b&gt; is &lt;b&gt;Jsoup&lt;/b&gt;&lt;/p&gt;</c>
        /// ,
        /// <c>doc.select("b").wrap("&lt;i&gt;&lt;/i&gt;");</c>
        /// becomes
        /// <c>&lt;p&gt;&lt;i&gt;&lt;b&gt;This&lt;/b&gt;&lt;/i&gt; is &lt;i&gt;&lt;b&gt;jsoup&lt;/b&gt;&lt;/i&gt;&lt;/p&gt;
        ///     </c>
        /// </remarks>
        /// <param name="html">
        /// HTML to wrap around each element, e.g.
        /// <c>&lt;div class="head"&gt;&lt;/div&gt;</c>
        /// . Can be arbitrarily deep.
        /// </param>
        /// <returns>this (for chaining)</returns>
        /// <seealso cref="Org.Jsoup.Nodes.Element.Wrap(System.String)"/>
        public override Org.Jsoup.Select.Nodes<Element> Wrap(String html) {
            base.Wrap(html);
            return this;
        }

        /// <summary>Removes the matched elements from the DOM, and moves their children up into their parents.</summary>
        /// <remarks>
        /// Removes the matched elements from the DOM, and moves their children up into their parents. This has the effect of
        /// dropping the elements but keeping their children.
        /// <para />
        /// This is useful for e.g removing unwanted formatting elements but keeping their contents.
        /// 
        /// E.g. with HTML: <para />
        /// <c>&lt;div&gt;&lt;font&gt;One&lt;/font&gt; &lt;font&gt;&lt;a href="/"&gt;Two&lt;/a&gt;&lt;/font&gt;&lt;/div&gt;
        ///     </c>
        /// 
        /// <para />
        /// <c>doc.select("font").unwrap();</c>
        /// 
        /// <para />HTML =
        /// <c>&lt;div&gt;One &lt;a href="/"&gt;Two&lt;/a&gt;&lt;/div&gt;</c>
        /// 
        /// </remarks>
        /// <returns>this (for chaining)</returns>
        /// <seealso cref="Org.Jsoup.Nodes.Node.Unwrap()"/>
        public virtual Org.Jsoup.Select.Elements Unwrap() {
            foreach (Element element in this) {
                element.Unwrap();
            }
            return this;
        }

        /// <summary>Empty (remove all child nodes from) each matched element.</summary>
        /// <remarks>
        /// Empty (remove all child nodes from) each matched element. This is similar to setting the inner HTML of each
        /// element to nothing.
        /// <para />
        /// E.g. HTML:
        /// <c>&lt;div&gt;&lt;p&gt;Hello &lt;b&gt;there&lt;/b&gt;&lt;/p&gt; &lt;p&gt;now&lt;/p&gt;&lt;/div&gt;</c>
        /// <br />
        /// <c>doc.select("p").empty();</c><br />
        /// HTML =
        /// <c>&lt;div&gt;&lt;p&gt;&lt;/p&gt; &lt;p&gt;&lt;/p&gt;&lt;/div&gt;</c>
        /// </remarks>
        /// <returns>this, for chaining</returns>
        /// <seealso cref="Org.Jsoup.Nodes.Element.Empty()"/>
        /// <seealso cref="Remove()"/>
        public virtual Org.Jsoup.Select.Elements Empty() {
            foreach (Element element in this) {
                element.Empty();
            }
            return this;
        }

        /// <summary>Remove each matched element from the DOM.</summary>
        /// <remarks>
        /// Remove each matched element from the DOM. This is similar to setting the outer HTML of each element to nothing.
        /// <para />The elements will still be retained in this list, in case further processing of them is desired.
        /// <para />
        /// E.g. HTML:
        /// <c>&lt;div&gt;&lt;p&gt;Hello&lt;/p&gt; &lt;p&gt;there&lt;/p&gt; &lt;img /&gt;&lt;/div&gt;</c>
        /// <br />
        /// <c>doc.select("p").remove();</c><br />
        /// HTML =
        /// <c>&lt;div&gt; &lt;img /&gt;&lt;/div&gt;</c>
        /// <para />
        /// Note that this method should not be used to clean user-submitted HTML; rather, use
        /// <see cref="Org.Jsoup.Safety.Cleaner"/>
        /// to clean HTML.
        /// </remarks>
        /// <returns>this, for chaining</returns>
        /// <seealso cref="Org.Jsoup.Nodes.Element.Empty()"/>
        /// <seealso cref="Empty()"/>
        /// <seealso cref="Nodes{T}.Clear()"/>
        public override Org.Jsoup.Select.Nodes<Element> Remove() {
            base.Remove();
            return this;
        }

        // filters
        /// <summary>Find matching elements within this element list.</summary>
        /// <param name="query">
        /// A
        /// <see cref="Selector"/>
        /// query
        /// </param>
        /// <returns>the filtered list of elements, or an empty list if none match.</returns>
        public virtual Org.Jsoup.Select.Elements Select(String query) {
            return Selector.Select(query, this);
        }

        /// <summary>
        /// Find the first Element that matches the
        /// <see cref="Selector"/>
        /// CSS query within this element list.
        /// </summary>
        /// <remarks>
        /// Find the first Element that matches the
        /// <see cref="Selector"/>
        /// CSS query within this element list.
        /// <para />This is effectively the same as calling
        /// <c>elements.select(query).first()</c>
        /// , but is more efficient as query
        /// execution stops on the first hit.
        /// </remarks>
        /// <param name="cssQuery">
        /// a
        /// <see cref="Selector"/>
        /// query
        /// </param>
        /// <returns>
        /// the first matching element, or <b>
        /// <see langword="null"/>
        /// </b> if there is no match.
        /// </returns>
        /// <seealso cref="ExpectFirst(System.String)"/>
        /// <since>1.19.1</since>
        public virtual Element SelectFirst(String cssQuery) {
            return Selector.SelectFirst(cssQuery, this);
        }

        /// <summary>
        /// Just like
        /// <see cref="SelectFirst(System.String)"/>
        /// , but if there is no match, throws an
        /// <see cref="System.ArgumentException"/>.
        /// </summary>
        /// <param name="cssQuery">
        /// a
        /// <see cref="Selector"/>
        /// query
        /// </param>
        /// <returns>the first matching element</returns>
        /// <since>1.19.1</since>
        public virtual Element ExpectFirst(String cssQuery) {
            return Validate.ExpectNotNull((Element)Selector.SelectFirst(cssQuery, this), "No elements matched the query '%s' in the elements."
                , cssQuery);
        }

        /// <summary>
        /// Remove elements from this list that match the
        /// <see cref="Selector"/>
        /// query.
        /// </summary>
        /// <remarks>
        /// Remove elements from this list that match the
        /// <see cref="Selector"/>
        /// query.
        /// <para />
        /// E.g. HTML:
        /// <c>&lt;div class=logo&gt;One&lt;/div&gt; &lt;div&gt;Two&lt;/div&gt;</c>
        /// <br />
        /// <c>Elements divs = doc.select("div").not(".logo");</c><br />
        /// Result:
        /// <c>divs: [&lt;div&gt;Two&lt;/div&gt;]</c>
        /// <para />
        /// </remarks>
        /// <param name="query">the selector query whose results should be removed from these elements</param>
        /// <returns>a new elements list that contains only the filtered results</returns>
        public virtual Org.Jsoup.Select.Elements Not(String query) {
            Org.Jsoup.Select.Elements @out = Selector.Select(query, this);
            return Selector.FilterOut(this, @out);
        }

        /// <summary>Get the <i>nth</i> matched element as an Elements object.</summary>
        /// <remarks>
        /// Get the <i>nth</i> matched element as an Elements object.
        /// <para />
        /// See also
        /// <see cref="System.Collections.Generic.List{E}.Get(int)"/>
        /// to retrieve an Element.
        /// </remarks>
        /// <param name="index">the (zero-based) index of the element in the list to retain</param>
        /// <returns>Elements containing only the specified element, or, if that element did not exist, an empty list.
        ///     </returns>
        public virtual Org.Jsoup.Select.Elements Eq(int index) {
            return Count > index ? new Org.Jsoup.Select.Elements(this[index]) : new Org.Jsoup.Select.Elements();
        }

        /// <summary>Test if any of the matched elements match the supplied query.</summary>
        /// <param name="query">A selector</param>
        /// <returns>true if at least one element in the list matches the query.</returns>
        public virtual bool Is(String query) {
            Evaluator eval = Selector.EvaluatorOf(query);
            foreach (Element e in this) {
                if (e.Is(eval)) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>Get the immediate next element sibling of each element in this list.</summary>
        /// <returns>next element siblings.</returns>
        public virtual Org.Jsoup.Select.Elements Next() {
            return Siblings(null, true, false);
        }

        /// <summary>Get the immediate next element sibling of each element in this list, filtered by the query.</summary>
        /// <param name="query">CSS query to match siblings against</param>
        /// <returns>next element siblings.</returns>
        public virtual Org.Jsoup.Select.Elements Next(String query) {
            return Siblings((String)query, true, false);
        }

        /// <summary>Get each of the following element siblings of each element in this list.</summary>
        /// <returns>all following element siblings.</returns>
        public virtual Org.Jsoup.Select.Elements NextAll() {
            return Siblings(null, true, true);
        }

        /// <summary>Get each of the following element siblings of each element in this list, that match the query.</summary>
        /// <param name="query">CSS query to match siblings against</param>
        /// <returns>all following element siblings.</returns>
        public virtual Org.Jsoup.Select.Elements NextAll(String query) {
            return Siblings((String)query, true, true);
        }

        /// <summary>Get the immediate previous element sibling of each element in this list.</summary>
        /// <returns>previous element siblings.</returns>
        public virtual Org.Jsoup.Select.Elements Prev() {
            return Siblings(null, false, false);
        }

        /// <summary>Get the immediate previous element sibling of each element in this list, filtered by the query.</summary>
        /// <param name="query">CSS query to match siblings against</param>
        /// <returns>previous element siblings.</returns>
        public virtual Org.Jsoup.Select.Elements Prev(String query) {
            return Siblings((String)query, false, false);
        }

        /// <summary>Get each of the previous element siblings of each element in this list.</summary>
        /// <returns>all previous element siblings.</returns>
        public virtual Org.Jsoup.Select.Elements PrevAll() {
            return Siblings(null, false, true);
        }

        /// <summary>Get each of the previous element siblings of each element in this list, that match the query.</summary>
        /// <param name="query">CSS query to match siblings against</param>
        /// <returns>all previous element siblings.</returns>
        public virtual Org.Jsoup.Select.Elements PrevAll(String query) {
            return Siblings((String)query, false, true);
        }

        private Org.Jsoup.Select.Elements Siblings(String query, bool next, bool all) {
            Org.Jsoup.Select.Elements els = new Org.Jsoup.Select.Elements();
            Evaluator eval = query != null ? Selector.EvaluatorOf((String)query) : null;
            foreach (Element eItem in this) {
                Element e = eItem;
                do {
                    Element sib = next ? e.NextElementSibling() : e.PreviousElementSibling();
                    if (sib == null) {
                        break;
                    }
                    if (eval == null || sib.Is(eval)) {
                        iText.Sharpen.Runtime.JavaList.Add(els, sib);
                    }
                    e = sib;
                }
                while (all);
            }
            return els;
        }

        /// <summary>Get all of the parents and ancestor elements of the matched elements.</summary>
        /// <returns>all of the parents and ancestor elements of the matched elements</returns>
        public virtual Org.Jsoup.Select.Elements Parents() {
            iText.Sharpen.Runtime.LinkedSet<Org.Jsoup.Nodes.Element> combo = new LinkedSet<Element>();
            foreach (Element e in this) {
                iText.Sharpen.Runtime.JavaList.AddAll(combo, e.Parents());
            }
            return new Org.Jsoup.Select.Elements(combo);
        }

        // list-like methods
        /// <summary>Get the first matched element.</summary>
        /// <returns>The first matched element, or <c>null</c> if contents is empty.</returns>
        public override Element First() {
            return base.First();
        }

        /// <summary>Get the last matched element.</summary>
        /// <returns>The last matched element, or <c>null</c> if contents is empty.</returns>
        public override Element Last() {
            return base.Last();
        }

        /// <summary>Perform a depth-first traversal on each of the selected elements.</summary>
        /// <param name="nodeVisitor">the visitor callbacks to perform on each node</param>
        /// <returns>this, for chaining</returns>
        public virtual Org.Jsoup.Select.Elements Traverse(NodeVisitor nodeVisitor) {
            NodeTraversor.Traverse(nodeVisitor, this);
            return this;
        }

        /// <summary>Perform a depth-first filtering on each of the selected elements.</summary>
        /// <param name="nodeFilter">the filter callbacks to perform on each node</param>
        /// <returns>this, for chaining</returns>
        public virtual Org.Jsoup.Select.Elements Filter(NodeFilter nodeFilter) {
            NodeTraversor.Filter(nodeFilter, this);
            return this;
        }

        /// <summary>
        /// Get the
        /// <see cref="Org.Jsoup.Nodes.FormElement"/>
        /// forms from the selected elements, if any.
        /// </summary>
        /// <returns>
        /// a list of
        /// <see cref="Org.Jsoup.Nodes.FormElement"/>
        /// s pulled from the matched elements. The list will be empty if the elements contain
        /// no forms.
        /// </returns>
        public virtual IList<FormElement> Forms() {
            List<FormElement> forms = new List<FormElement>();
            foreach (Element el in this) {
                if (el is FormElement) {
                    iText.Sharpen.Runtime.JavaList.Add(forms, (FormElement)el);
                }
            }
            return forms;
        }

        /// <summary>
        /// Get
        /// <see cref="Org.Jsoup.Nodes.Comment"/>
        /// nodes that are direct child nodes of the selected elements.
        /// </summary>
        /// <returns>Comment nodes, or an empty list if none.</returns>
        public virtual IList<Comment> Comments() {
            return ChildNodesOfType<Comment>();
        }

        /// <summary>
        /// Get
        /// <see cref="Org.Jsoup.Nodes.TextNode"/>
        /// nodes that are direct child nodes of the selected elements.
        /// </summary>
        /// <returns>TextNode nodes, or an empty list if none.</returns>
        public virtual IList<TextNode> TextNodes() {
            return ChildNodesOfType<TextNode>();
        }

        /// <summary>
        /// Get
        /// <see cref="Org.Jsoup.Nodes.DataNode"/>
        /// nodes that are direct child nodes of the selected elements.
        /// </summary>
        /// <remarks>
        /// Get
        /// <see cref="Org.Jsoup.Nodes.DataNode"/>
        /// nodes that are direct child nodes of the selected elements. DataNode nodes contain the
        /// content of tags such as
        /// <c>script</c>
        /// ,
        /// <c>style</c>
        /// etc and are distinct from
        /// <see cref="Org.Jsoup.Nodes.TextNode"/>
        /// s.
        /// </remarks>
        /// <returns>Comment nodes, or an empty list if none.</returns>
        public virtual IList<DataNode> DataNodes() {
            return ChildNodesOfType<DataNode>();
        }

        private IList<T> ChildNodesOfType<T>()
            where T : Node {
            System.Type tClass = typeof(T);
            List<T> nodes = new List<T>();
            foreach (Element el in this) {
                for (int i = 0; i < el.ChildNodeSize(); i++) {
                    Node node = el.ChildNode(i);
                    if (tClass.IsInstanceOfType(node)) {
                        iText.Sharpen.Runtime.JavaList.Add(nodes, (T)node);
                    }
                }
            }
            return nodes;
        }

        // list methods that update the DOM:
        /// <summary>Replace the Element at the specified index in this list, and in the DOM.</summary>
        /// <param name="index">index of the element to replace</param>
        /// <param name="element">element to be stored at the specified position</param>
        /// <returns>the old Element at this index</returns>
        /// <since>1.17.1</since>
        public override Element Set(int index, Element element) {
            return base.Set(index, element);
        }

        /// <summary>Remove the Element at the specified index in this ist, and from the DOM.</summary>
        /// <param name="index">the index of the element to be removed</param>
        /// <returns>the old element at this index</returns>
        /// <seealso cref="Deselect(int)"/>
        /// <since>1.17.1</since>
        public override Element Remove(int index) {
            return base.Remove(index);
        }

        /// <summary>Remove the Element at the specified index in this list, but not from the DOM.</summary>
        /// <param name="index">the index of the element to be removed</param>
        /// <returns>the old element at this index</returns>
        /// <seealso cref="iText.Sharpen.Runtime.JavaList.RemoveAt(int)"/>
        /// <since>1.19.2</since>
        public override Element Deselect(int index) {
            return base.Deselect(index);
        }
    }
}
