/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using Org.Jsoup.Nodes;

namespace Org.Jsoup.Select {
    /// <summary>A controllable Node visitor interface.</summary>
    /// <remarks>
    /// A controllable Node visitor interface. Execute via
    /// <see cref="Traverse(Org.Jsoup.Nodes.Node)"/>.
    /// <para />
    /// This interface provides two methods,
    /// <c>head</c>
    /// and
    /// <c>tail</c>
    /// . The head method is called when a node is first seen,
    /// and the tail method when all that node's children have been visited.
    /// 
    /// <para />
    /// For each visited node, the resulting action may be:
    /// <list type="bullet">
    /// <item><description>continue (
    /// <see cref="FilterResult.CONTINUE"/>
    /// ),
    /// </description></item>
    /// <item><description>skip all children (
    /// <see cref="FilterResult.SKIP_CHILDREN"/>
    /// ),
    /// </description></item>
    /// <item><description>skip node entirely (
    /// <see cref="FilterResult.SKIP_ENTIRELY"/>
    /// ),
    /// </description></item>
    /// <item><description>remove the subtree (
    /// <see cref="FilterResult.REMOVE"/>
    /// ),
    /// </description></item>
    /// <item><description>interrupt the iteration and return (
    /// <see cref="FilterResult.STOP"/>
    /// ).
    /// </description></item>
    /// </list>
    /// The difference between
    /// <see cref="FilterResult.SKIP_CHILDREN"/>
    /// and
    /// <see cref="FilterResult.SKIP_ENTIRELY"/>
    /// is that the first
    /// will invoke
    /// <see cref="Tail(Org.Jsoup.Nodes.Node, int)"/>
    /// on the node, while the latter will not.
    /// Within
    /// <see cref="Tail(Org.Jsoup.Nodes.Node, int)"/>
    /// , both are equivalent to
    /// <see cref="FilterResult.CONTINUE"/>.
    /// 
    /// </remarks>
    public abstract class NodeFilter {
        /// <summary>Traversal action.</summary>
        public enum FilterResult {
            /// <summary>Continue processing the tree</summary>
            CONTINUE,
            /// <summary>
            /// Skip this node's children, and call
            /// <see cref="NodeFilter.Tail(Node, int)"/>
            /// on this node next.
            /// </summary>
            SKIP_CHILDREN,
            /// <summary>
            /// Skip this node's children, and do not call
            /// <see cref="NodeFilter.Tail(Node, int)"/>.
            /// </summary>
            SKIP_ENTIRELY,
            /// <summary>Remove the node and its children</summary>
            REMOVE,
            /// <summary>Stop processing</summary>
            STOP
        }

        /// <summary>Callback for when a node is first visited.</summary>
        /// <param name="node">the node being visited.</param>
        /// <param name="depth">the depth of the node, relative to the root node. E.g., the root node has depth 0, and a child node of that will have depth 1.
        ///     </param>
        /// <returns>Traversal action</returns>
        public abstract NodeFilter.FilterResult Head(Node node, int depth);

        /// <summary>Callback for when a node is last visited, after all of its descendants have been visited.</summary>
        /// <remarks>
        /// Callback for when a node is last visited, after all of its descendants have been visited.
        /// <para />This method has a default implementation to return
        /// <see cref="FilterResult.CONTINUE"/>.
        /// </remarks>
        /// <param name="node">the node being visited.</param>
        /// <param name="depth">the depth of the node, relative to the root node. E.g., the root node has depth 0, and a child node of that will have depth 1.
        ///     </param>
        /// <returns>Traversal action</returns>
        public virtual NodeFilter.FilterResult Tail(Node node, int depth) {
            return NodeFilter.FilterResult.CONTINUE;
        }

        /// <summary>Run a depth-first controlled traverse of the root and all of its descendants.</summary>
        /// <param name="root">the initial node point to traverse.</param>
        /// <since>1.21.1</since>
        public virtual void Traverse(Node root) {
            NodeTraversor.Filter(this, root);
        }
    }

    public static class NodeFilterConstants {
    }
}
