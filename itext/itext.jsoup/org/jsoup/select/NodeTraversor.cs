/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using Org.Jsoup.Helper;
using Org.Jsoup.Nodes;

namespace Org.Jsoup.Select {
    /// <summary>A depth-first node traversor.</summary>
    /// <remarks>
    /// A depth-first node traversor. Use to walk through all nodes under and including the specified root node, in document
    /// order. The
    /// <see cref="NodeVisitor.Head(Org.Jsoup.Nodes.Node, int)"/>
    /// and
    /// <see cref="NodeVisitor.Tail(Org.Jsoup.Nodes.Node, int)"/>
    /// methods will be called for
    /// each node.
    /// <para />During the <c>head()</c> visit, DOM structural changes around the node currently being visited are
    /// supported, including
    /// <see cref="Org.Jsoup.Nodes.Node.ReplaceWith(Org.Jsoup.Nodes.Node)"/>
    /// and
    /// <see cref="Org.Jsoup.Nodes.Node.Remove()"/>
    /// . See
    /// <see cref="NodeVisitor.Head(Org.Jsoup.Nodes.Node, int)">head()</see>
    /// for the traversal contract after mutation. Other non-structural node
    /// changes are also supported.
    /// <para />DOM structural changes to the current node are not supported during the <c>tail()</c> visit.
    /// </remarks>
    public class NodeTraversor {
        // cursor state
        private const byte VisitHead = 0;

        private const byte AfterHead = 1;

        private const byte VisitTail = 2;

        /// <summary>Run a depth-first traverse of the root and all of its descendants.</summary>
        /// <param name="visitor">Node visitor.</param>
        /// <param name="root">the initial node point to traverse.</param>
        /// <seealso cref="NodeVisitor.Traverse(Org.Jsoup.Nodes.Node)"/>
        public static void Traverse(NodeVisitor visitor, Node root) {
            Validate.NotNull(visitor);
            Validate.NotNull(root);
            Node node = root;
            Node rootNext = root.NextSibling();
            // don't traverse siblings beyond the original root
            int depth = 0;
            byte state = VisitHead;
            while (true) {
                if (state == VisitHead) {
                    // snapshot the current cursor position so we can recover if head() structurally changes it:
                    Node parent = node.ParentNode();
                    Node next = node.NextSibling();
                    int sibIndex = parent != null ? node.SiblingIndex() : 0;
                    visitor.Head(node, depth);
                    // any structural changes?
                    if (parent != null && node.ParentNode() != parent) {
                        // removed / replaced / moved
                        Node occupant = sibIndex < parent.ChildNodeSize() ? parent.ChildNode(sibIndex) : null;
                        // ^^ the node now at this node's former position
                        Node boundary = depth == 0 ? rootNext : next;
                        // don't advance beyond this node when resuming
                        if (occupant != null && occupant != boundary) {
                            node = occupant;
                            state = AfterHead;
                        }
                        else {
                            // continue from that slot without re-heading it
                            if (depth == 0) {
                                // root detached or replaced
                                break;
                            }
                            else {
                                if (next != null && next.ParentNode() == parent) {
                                    node = next;
                                }
                                else {
                                    // old slot is empty or shifted to the original next, visit
                                    // removed last child; tail the parent next
                                    node = parent;
                                    depth--;
                                    state = VisitTail;
                                }
                            }
                        }
                    }
                    else {
                        state = AfterHead;
                    }
                    continue;
                }
                // next loop handles the updated node/state
                if (state == AfterHead && node.ChildNodeSize() > 0) {
                    // descend into current children
                    node = node.ChildNode(0);
                    depth++;
                    state = VisitHead;
                    continue;
                }
                visitor.Tail(node, depth);
                Node next_1 = node.NextSibling();
                if (depth == 0) {
                    if (next_1 == null || next_1 == rootNext) {
                        break;
                    }
                    // done with the original root range
                    node = next_1;
                    state = VisitHead;
                }
                else {
                    if (next_1 != null) {
                        // traverse siblings
                        node = next_1;
                        state = VisitHead;
                    }
                    else {
                        // no siblings left, ascend
                        node = (Node)node.ParentNode();
                        depth--;
                        state = VisitTail;
                    }
                }
            }
        }

        /// <summary>Run a depth-first traversal of each Element.</summary>
        /// <param name="visitor">Node visitor.</param>
        /// <param name="elements">Elements to traverse.</param>
        public static void Traverse(NodeVisitor visitor, Elements elements) {
            Validate.NotNull(visitor);
            Validate.NotNull(elements);
            foreach (Element el in elements) {
                Traverse(visitor, el);
            }
        }

        /// <summary>Run a depth-first controllable traversal of the root and all of its descendants.</summary>
        /// <param name="filter">NodeFilter visitor.</param>
        /// <param name="root">the root node point to traverse.</param>
        /// <returns>
        /// The filter result of the root node, or
        /// <see cref="FilterResult.STOP"/>.
        /// </returns>
        /// <seealso cref="NodeFilter"/>
        public static NodeFilter.FilterResult Filter(NodeFilter filter, Node root) {
            Node node = root;
            int depth = 0;
            while (node != null) {
                NodeFilter.FilterResult result = filter.Head(node, depth);
                if (result == NodeFilter.FilterResult.STOP) {
                    return result;
                }
                // Descend into child nodes:
                if (result == NodeFilter.FilterResult.CONTINUE && node.ChildNodeSize() > 0) {
                    node = node.ChildNode(0);
                    ++depth;
                    continue;
                }
                // No siblings, move upwards:
                while (true) {
                    System.Diagnostics.Debug.Assert(node != null);
                    // depth > 0, so has parent
                    if (!(node.NextSibling() == null && depth > 0)) {
                        break;
                    }
                    // 'tail' current node:
                    if (result == NodeFilter.FilterResult.CONTINUE || result == NodeFilter.FilterResult.SKIP_CHILDREN) {
                        result = filter.Tail(node, depth);
                        if (result == NodeFilter.FilterResult.STOP) {
                            return result;
                        }
                    }
                    Node prev = node;
                    // In case we need to remove it below.
                    node = (Node)node.ParentNode();
                    depth--;
                    if (result == NodeFilter.FilterResult.REMOVE) {
                        prev.Remove();
                    }
                    // Remove AFTER finding parent.
                    result = NodeFilter.FilterResult.CONTINUE;
                }
                // Parent was not pruned.
                // 'tail' current node, then proceed with siblings:
                if (result == NodeFilter.FilterResult.CONTINUE || result == NodeFilter.FilterResult.SKIP_CHILDREN) {
                    result = filter.Tail(node, depth);
                    if (result == NodeFilter.FilterResult.STOP) {
                        return result;
                    }
                }
                if (node == root) {
                    return result;
                }
                Node prev_1 = node;
                // In case we need to remove it below.
                node = (Node)node.NextSibling();
                if (result == NodeFilter.FilterResult.REMOVE) {
                    prev_1.Remove();
                }
            }
            // Remove AFTER finding sibling.
            // root == null?
            return NodeFilter.FilterResult.CONTINUE;
        }

        /// <summary>Run a depth-first controllable traversal of each Element.</summary>
        /// <param name="filter">NodeFilter visitor.</param>
        /// <seealso cref="NodeFilter"/>
        public static void Filter(NodeFilter filter, Elements elements) {
            Validate.NotNull(filter);
            Validate.NotNull(elements);
            foreach (Element el in elements) {
                if (Filter(filter, el) == NodeFilter.FilterResult.STOP) {
                    break;
                }
            }
        }
    }
}
