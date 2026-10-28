/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using Org.Jsoup.Nodes;

namespace Org.Jsoup.Select {
    /// <summary>Node visitor interface, used to walk the DOM and visit each node.</summary>
    /// <remarks>
    /// Node visitor interface, used to walk the DOM and visit each node. Execute via
    /// <see cref="Traverse(Org.Jsoup.Nodes.Node)"/>
    /// or
    /// <see cref="Org.Jsoup.Nodes.Node.Traverse(NodeVisitor)"/>
    /// . The traversal is depth-first.
    /// <para />
    /// This interface provides two methods,
    /// <see cref="Head(Org.Jsoup.Nodes.Node, int)"/>
    /// and
    /// <see cref="Tail(Org.Jsoup.Nodes.Node, int)"/>
    /// . The head method is called when a node is first
    /// seen, and the tail method when all that node's children have been visited. As an example,
    /// <c>head</c>
    /// can be used to
    /// emit a start tag for a node, and
    /// <c>tail</c>
    /// to emit the end tag. The
    /// <c>tail</c>
    /// method defaults to a no-op, so
    /// this interface can be used as a
    /// <see cref="Java.Lang.FunctionalInterface"/>
    /// , with
    /// <c>head</c>
    /// as its single abstract method.
    /// 
    /// <para /><b>Example:</b>
    /// <pre><c>
    /// doc.body().traverse((node, depth) -&gt; {
    /// switch (node) {
    /// case Element el     -&gt; print(el.tag() + ": " + el.ownText());
    /// case DataNode data  -&gt; print("Data: " + data.getWholeData());
    /// default             -&gt; print(node.nodeName() + " at depth " + depth);
    /// }
    /// });
    /// </c></pre>
    /// </remarks>
    public abstract class NodeVisitor {
        /// <summary>Callback for when a node is first visited.</summary>
        /// <remarks>
        /// Callback for when a node is first visited.
        /// <para />The node may be modified (for example via
        /// <see cref="Org.Jsoup.Nodes.Node.Attr(System.String)"/>
        /// ), removed with
        /// <see cref="Org.Jsoup.Nodes.Node.Remove()"/>
        /// , or replaced with
        /// <see cref="Org.Jsoup.Nodes.Node.ReplaceWith(Org.Jsoup.Nodes.Node)"/>
        /// . If the node is an
        /// <see cref="Org.Jsoup.Nodes.Element"/>
        /// , you may cast it and access those methods.
        /// <para />Traversal uses a forward cursor. After
        /// <c>head()</c>
        /// completes:
        /// <list type="bullet">
        /// <item><description>If the current node is still attached, traversal continues into its current children and then its following
        /// siblings. Nodes inserted before the current node are not visited.
        /// </description></item>
        /// <item><description>If the current node was detached and another node now occupies its former sibling position, the node now at
        /// that position is not passed to
        /// <c>head()</c>
        /// again. Traversal continues from there: its children are visited,
        /// then the node is passed to
        /// <see cref="Tail(Org.Jsoup.Nodes.Node, int)"/>
        /// , then later siblings are visited.
        /// </description></item>
        /// <item><description>If the current node was detached and no node occupies its former sibling position, the current node is not
        /// passed to
        /// <c>tail()</c>
        /// , and traversal resumes at the node that originally followed it.
        /// </description></item>
        /// </list>
        /// <para />Traversal never advances outside the original root subtree. If the traversal root is detached during
        /// <c>head()</c>
        /// , traversal stops at the original root boundary.
        /// </remarks>
        /// <param name="node">the node being visited.</param>
        /// <param name="depth">
        /// the depth of the node, relative to the root node. E.g., the root node has depth 0, and a child node
        /// of that will have depth 1.
        /// </param>
        public abstract void Head(Node node, int depth);

        /// <summary>Callback for when a node is last visited, after all of its descendants have been visited.</summary>
        /// <remarks>
        /// Callback for when a node is last visited, after all of its descendants have been visited.
        /// <para />This method defaults to a no-op.
        /// <para />The node passed to
        /// <c>tail()</c>
        /// is the node at the current traversal position when the subtree completes.
        /// If
        /// <c>head()</c>
        /// replaced the original node, this may be the replacement node instead.
        /// <para />Structural changes to the current node are not supported during
        /// <c>tail()</c>.
        /// </remarks>
        /// <param name="node">the node being visited.</param>
        /// <param name="depth">
        /// the depth of the node, relative to the root node. E.g., the root node has depth 0, and a child node
        /// of that will have depth 1.
        /// </param>
        public virtual void Tail(Node node, int depth) {
        }

        // no-op by default, to allow just specifying the head() method
        /// <summary>Run a depth-first traverse of the root and all of its descendants.</summary>
        /// <param name="root">the initial node point to traverse.</param>
        /// <since>1.21.1</since>
        public virtual void Traverse(Node root) {
            NodeTraversor.Traverse(this, root);
        }
    }

    public static class NodeVisitorConstants {
    }
}
