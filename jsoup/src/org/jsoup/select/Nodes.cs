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
    /// <see cref="Org.Jsoup.Nodes.Node"/>
    /// objects, with methods that act on every node in the list.
    /// </summary>
    /// <remarks>
    /// A list of
    /// <see cref="Org.Jsoup.Nodes.Node"/>
    /// objects, with methods that act on every node in the list.
    /// <para />Methods that
    /// <see cref="Nodes{T}.Set(int, Org.Jsoup.Nodes.Node)">set</see>
    /// ,
    /// <see cref="iText.Sharpen.Runtime.JavaList.RemoveAt(int)">remove</see>
    /// , or
    /// <see cref="Nodes{T}.ReplaceAll(Java.Util.Function.UnaryOperator{T})">replace</see>
    /// nodes in the list will also act on the underlying
    /// <see cref="Org.Jsoup.Nodes.Document">DOM</see>.
    /// <para />If there are other bulk methods (perhaps from Elements) that would be useful here, please &lt;a
    /// href="https://jsoup.org/discussion"&gt;provide feedback</a>.
    /// </remarks>
    /// <seealso cref="Org.Jsoup.Nodes.Element.SelectNodes(System.String)"/>
    /// <seealso cref="Org.Jsoup.Nodes.Element.SelectNodes{T}(System.String, System.Type{T})"/>
    /// <since>1.21.1</since>
    public class Nodes<T> : iText.Sharpen.Runtime.JavaArrayList<T>
        where T : Node {
        public Nodes() {
        }

        public Nodes(int initialCapacity)
            : base(initialCapacity) {
        }

        public Nodes(ICollection<T> nodes)
            : base(nodes) {
        }

        public Nodes(IList<T> nodes)
            : base(nodes) {
        }

        public Nodes(params T[] nodes)
            : base(iText.Sharpen.Runtime.JavaList.AsList<T>(nodes)) {
        }

        /// <summary>Creates a deep copy of these nodes.</summary>
        /// <returns>a deep copy</returns>
        public override Object Clone() {
            Org.Jsoup.Select.Nodes<T> clone = new Org.Jsoup.Select.Nodes<T>(Count);
            foreach (T node in this) {
                iText.Sharpen.Runtime.JavaList.Add(clone, (T)(object)node.Clone());
            }
            return clone;
        }

        /// <summary>Convenience method to get the Nodes as a plain ArrayList.</summary>
        /// <remarks>
        /// Convenience method to get the Nodes as a plain ArrayList. This allows modification to the list of nodes
        /// without modifying the source Document. I.e. whereas calling
        /// <c>nodes.remove(0)</c>
        /// will remove the nodes from
        /// both the Nodes and the DOM,
        /// <c>nodes.asList().remove(0)</c>
        /// will remove the node from the list only.
        /// <para />Each Node is still the same DOM connected Node.
        /// </remarks>
        /// <returns>a new ArrayList containing the nodes in this list</returns>
        /// <seealso cref="Nodes{T}.Nodes(System.Collections.IList{E})"/>
        public virtual List<T> AsList() {
            return new List<T>(this);
        }

        /// <summary>Remove each matched node from the DOM.</summary>
        /// <remarks>
        /// Remove each matched node from the DOM.
        /// <para />The nodes will still be retained in this list, in case further processing of them is desired.
        /// <para />
        /// E.g. HTML:
        /// <c>&lt;div&gt;&lt;p&gt;Hello&lt;/p&gt; &lt;p&gt;there&lt;/p&gt; &lt;img&gt;&lt;/div&gt;</c>
        /// <br />
        /// <c>doc.select("p").remove();</c><br />
        /// HTML =
        /// <c>&lt;div&gt; &lt;img&gt;&lt;/div&gt;</c>
        /// <para />
        /// Note that this method should not be used to clean user-submitted HTML; rather, use
        /// <see cref="Org.Jsoup.Safety.Cleaner"/>
        /// to clean HTML.
        /// </remarks>
        /// <returns>this, for chaining</returns>
        /// <seealso cref="Org.Jsoup.Nodes.Element.Empty()"/>
        /// <seealso cref="Elements.Empty()"/>
        /// <seealso cref="Nodes{T}.Clear()"/>
        public virtual Org.Jsoup.Select.Nodes<T> Remove() {
            foreach (T node in this) {
                node.Remove();
            }
            return this;
        }

        /// <summary>Get the combined outer HTML of all matched nodes.</summary>
        /// <returns>string of all node's outer HTML.</returns>
        /// <seealso cref="Elements.Text()"/>
        /// <seealso cref="Elements.Html()"/>
        public virtual String OuterHtml() {
            return string.Join("\n", this.Select((arg0) => arg0.OuterHtml()));
        }

        /// <summary>Get the combined outer HTML of all matched nodes.</summary>
        /// <remarks>
        /// Get the combined outer HTML of all matched nodes. Alias of
        /// <see cref="Nodes{T}.OuterHtml()"/>.
        /// </remarks>
        /// <returns>string of all the node's outer HTML.</returns>
        /// <seealso cref="Elements.Text()"/>
        /// <seealso cref="Nodes{T}.OuterHtml()"/>
        public override String ToString() {
            return OuterHtml();
        }

        /// <summary>Insert the supplied HTML before each matched node's outer HTML.</summary>
        /// <param name="html">HTML to insert before each node</param>
        /// <returns>this, for chaining</returns>
        /// <seealso cref="Org.Jsoup.Nodes.Element.Before(System.String)"/>
        public virtual Org.Jsoup.Select.Nodes<T> Before(String html) {
            foreach (T node in this) {
                node.Before(html);
            }
            return this;
        }

        /// <summary>Insert the supplied HTML after each matched nodes's outer HTML.</summary>
        /// <param name="html">HTML to insert after each node</param>
        /// <returns>this, for chaining</returns>
        /// <seealso cref="Org.Jsoup.Nodes.Element.After(System.String)"/>
        public virtual Org.Jsoup.Select.Nodes<T> After(String html) {
            foreach (T node in this) {
                node.After(html);
            }
            return this;
        }

        /// <summary>Wrap the supplied HTML around each matched node.</summary>
        /// <remarks>
        /// Wrap the supplied HTML around each matched node. For example, with HTML
        /// <c>&lt;p&gt;&lt;b&gt;This&lt;/b&gt; is &lt;b&gt;Jsoup&lt;/b&gt;&lt;/p&gt;</c>
        /// ,
        /// <c>doc.select("b").wrap("&lt;i&gt;&lt;/i&gt;");</c>
        /// becomes
        /// <c>&lt;p&gt;&lt;i&gt;&lt;b&gt;This&lt;/b&gt;&lt;/i&gt; is &lt;i&gt;&lt;b&gt;jsoup&lt;/b&gt;&lt;/i&gt;&lt;/p&gt;
        ///     </c>
        /// </remarks>
        /// <param name="html">
        /// HTML to wrap around each node, e.g.
        /// <c>&lt;div class="head"&gt;&lt;/div&gt;</c>
        /// . Can be arbitrarily deep.
        /// </param>
        /// <returns>this (for chaining)</returns>
        /// <seealso cref="Org.Jsoup.Nodes.Element.Wrap(System.String)"/>
        public virtual Org.Jsoup.Select.Nodes<T> Wrap(String html) {
            Validate.NotEmpty((String)html);
            foreach (T node in this) {
                node.Wrap(html);
            }
            return this;
        }

        // list-like methods
        /// <summary>Get the first matched element.</summary>
        /// <returns>The first matched element, or <c>null</c> if contents is empty.</returns>
        public virtual T First() {
            return iText.Sharpen.Runtime.JavaList.IsEmpty(this) ? null : this[0];
        }

        /// <summary>Get the last matched element.</summary>
        /// <returns>The last matched element, or <c>null</c> if contents is empty.</returns>
        public virtual T Last() {
            return iText.Sharpen.Runtime.JavaList.IsEmpty(this) ? null : this[Count - 1];
        }

        // ArrayList<T> methods that update the DOM:
        /// <summary>Replace the node at the specified index in this list, and in the DOM.</summary>
        /// <param name="index">index of the node to replace</param>
        /// <param name="node">node to be stored at the specified position</param>
        /// <returns>the old Node at this index</returns>
        public override T Set(int index, T node) {
            Validate.NotNull(node);
            T old = base.Set(index, node);
            old.ReplaceWith(node);
            return old;
        }

        /// <summary>Remove the node at the specified index in this list, and from the DOM.</summary>
        /// <param name="index">the index of the node to be removed</param>
        /// <returns>the old node at this index</returns>
        /// <seealso cref="Nodes{T}.Deselect(int)"/>
        public override T Remove(int index) {
            T old = base.Remove(index);
            old.Remove();
            return old;
        }

        /// <summary>Remove the specified node from this list, and from the DOM.</summary>
        /// <param name="o">node to be removed from this list, if present</param>
        /// <returns>if this list contained the Node</returns>
        /// <seealso cref="Nodes{T}.Deselect(System.Object)"/>
        public override bool Remove(Object o) {
            int index = base.IndexOf(o);
            if (index == -1) {
                return false;
            }
            else {
                iText.Sharpen.Runtime.JavaList.RemoveAt(this, index);
                return true;
            }
        }

        /// <summary>Remove the node at the specified index in this list, but not from the DOM.</summary>
        /// <param name="index">the index of the node to be removed</param>
        /// <returns>the old node at this index</returns>
        /// <seealso cref="iText.Sharpen.Runtime.JavaList.RemoveAt(int)"/>
        public virtual T Deselect(int index) {
            return base.Remove(index);
        }

        /// <summary>Remove the specified node from this list, but not from the DOM.</summary>
        /// <param name="o">node to be removed from this list, if present</param>
        /// <returns>if this list contained the Node</returns>
        /// <seealso cref="Nodes{T}.Remove(System.Object)"/>
        public virtual bool Deselect(Object o) {
            return base.Remove(o);
        }

        /// <summary>Removes all the nodes from this list, and each of them from the DOM.</summary>
        /// <seealso cref="Nodes{T}.DeselectAll()"/>
        public override void Clear() {
            Remove();
            base.Clear();
        }

        /// <summary>
        /// Like
        /// <see cref="Nodes{T}.Clear()"/>
        /// , removes all the nodes from this list, but not from the DOM.
        /// </summary>
        /// <seealso cref="Nodes{T}.Clear()"/>
        public virtual void DeselectAll() {
            base.Clear();
        }

        /// <summary>
        /// Removes from this list, and from the DOM, each of the nodes that are contained in the specified collection and are
        /// in this list.
        /// </summary>
        /// <param name="c">collection containing nodes to be removed from this list</param>
        /// <returns>
        /// 
        /// <see langword="true"/>
        /// if nodes were removed from this list
        /// </returns>
        public override bool RemoveAll<_T0>(ICollection<_T0> c) {
            bool anyRemoved = false;
            foreach (Object o in c) {
                anyRemoved |= this.Remove(o);
            }
            return anyRemoved;
        }

        /// <summary>Retain in this list, and in the DOM, only the nodes that are in the specified collection and are in this list.
        ///     </summary>
        /// <param name="toRemove">collection containing nodes to be retained in this list</param>
        /// <returns><see langword="true"/> if nodes were removed from this list</returns>
        public override bool RetainAll<_T0>(ICollection<_T0> toRemove) {
            bool anyRemoved = false;
            for (JavaIterator<T> it = iText.Sharpen.Runtime.JavaCollections.Iterator(this); it.HasNext(); ) {
                T el = it.Next();
                if (!(el is _T0 element && toRemove.Contains(element))) {
                    it.Remove();
                    anyRemoved = true;
                }
            }
            return anyRemoved;
        }


        /// <summary>Remove from the list, and from the DOM, all nodes in this list that mach the given predicate.</summary>
        /// <param name="filter">
        /// a predicate which returns
        /// <see langword="true"/>
        /// for nodes to be removed
        /// </param>
        /// <returns>
        /// 
        /// <see langword="true"/>
        /// if nodes were removed from this list
        /// </returns>
        public override bool RemoveIf(Predicate<T> filter) {
            bool anyRemoved = false;
            for (JavaIterator<T> it = iText.Sharpen.Runtime.JavaCollections.Iterator(this); it.HasNext(); ) {
                T node = it.Next();
                if (filter(node)) {
                    it.Remove();
                    anyRemoved = true;
                }
            }
            return anyRemoved;
        }

        /// <summary>Replace each node in this list with the result of the operator, and update the DOM.</summary>
        /// <param name="operator">the operator to apply to each node</param>
        public override void ReplaceAll(JavaUnaryOperator<T> @operator) {
            for (int i = 0; i < this.Count; i++) {
                this.Set(i, @operator.Invoke(this[i]));
            }
        }
    }
}
