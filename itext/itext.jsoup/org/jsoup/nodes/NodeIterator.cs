/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using Org.Jsoup.Helper;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Nodes {
    /// <summary>Iterate through a Node and its tree of descendants, in document order, and returns nodes of the specified type.
    ///     </summary>
    /// <remarks>
    /// Iterate through a Node and its tree of descendants, in document order, and returns nodes of the specified type. This
    /// iterator supports structural changes to the tree during the traversal, such as
    /// <see cref="Node.Remove()"/>
    /// ,
    /// <see cref="Node.ReplaceWith(Node)"/>
    /// ,
    /// <see cref="Node.Wrap(System.String)"/>
    /// , etc.
    /// <para />See also the
    /// <see cref="Org.Jsoup.Select.NodeTraversor">NodeTraversor</see>
    /// if
    /// <c>head</c>
    /// and
    /// <c>tail</c>
    /// callbacks are
    /// desired for each node.
    /// </remarks>
    /// <since>1.17.1</since>
    public class NodeIterator<T> : JavaIterator<T>
        where T : Node {
        private Node root;

        // root / starting node
        private T next;

        // the next node to return
        private Node current;

        // the current (last emitted) node
        private Node previous;

        // the previously emitted node; used to recover from structural changes
        private Node currentParent;

        // the current node's parent; used to detect structural changes
        private readonly Type type;

        // the desired node class type
        /// <summary>Create a NoteIterator that will iterate the supplied node, and all of its descendants.</summary>
        /// <remarks>
        /// Create a NoteIterator that will iterate the supplied node, and all of its descendants. The returned
        /// <see cref="NodeIterator{T}.next"/>
        /// type will be filtered to the input type.
        /// </remarks>
        /// <param name="start">initial node</param>
        /// <param name="type">node type to filter for</param>
        public NodeIterator(Node start, Type type) {
            Validate.NotNull(start);
            Validate.NotNull(type);
            this.type = type;
            Restart(start);
        }

        /// <summary>Create a NoteIterator that will iterate the supplied node, and all of its descendants.</summary>
        /// <remarks>
        /// Create a NoteIterator that will iterate the supplied node, and all of its descendants. All node types will be
        /// returned.
        /// </remarks>
        /// <param name="start">initial node</param>
        public static Org.Jsoup.Nodes.NodeIterator<Node> From(Node start) {
            return new Org.Jsoup.Nodes.NodeIterator<Node>(start, typeof(Node));
        }

        /// <summary>Restart this Iterator from the specified start node.</summary>
        /// <remarks>
        /// Restart this Iterator from the specified start node. Will act as if it were newly constructed. Useful for e.g. to
        /// save some GC if the iterator is used in a tight loop.
        /// </remarks>
        /// <param name="start">the new start node.</param>
        public virtual void Restart(Node start) {
            if (type.IsInstanceOfType(start)) {
                next = (T)(T)start;
            }
            // first next() will be the start node
            root = previous = current = start;
            currentParent = current.Parent();
        }

        public virtual bool HasNext() {
            MaybeFindNext();
            return next != null;
        }

        public virtual T Next() {
            MaybeFindNext();
            if (next == null) {
                throw new NullReferenceException();
            }
            T result = next;
            previous = current;
            current = next;
            currentParent = current.Parent();
            next = null;
            return result;
        }

        /// <summary>If next is not null, looks for and sets next.</summary>
        /// <remarks>If next is not null, looks for and sets next. If next is null after this, we have reached the end.
        ///     </remarks>
        private void MaybeFindNext() {
            if (next != null) {
                return;
            }
            //  change detected (removed or replaced), redo from previous
            if (currentParent != null && !current.HasParent()) {
                current = previous;
            }
            next = FindNextNode();
        }

        private T FindNextNode() {
            Node node = current;
            while (true) {
                if (node.ChildNodeSize() > 0) {
                    node = node.ChildNode(0);
                }
                else {
                    // descend children
                    if (root.Equals(node)) {
                        node = null;
                    }
                    else {
                        // complete when all children of root are fully visited
                        if (node.NextSibling() != null) {
                            node = (Node)node.NextSibling();
                        }
                        else {
                            // in a descendant with no more children; traverse
                            while (true) {
                                node = (Node)node.Parent();
                                // pop out of descendants
                                if (node == null || root.Equals(node)) {
                                    return default(T);
                                }
                                // got back to root; complete
                                if (node.NextSibling() != null) {
                                    node = (Node)node.NextSibling();
                                    // traverse
                                    break;
                                }
                            }
                        }
                    }
                }
                if (node == null) {
                    return default(T);
                }
                // reached the end
                if (type.IsInstanceOfType(node)) {
                    return (T)node;
                }
            }
        }

        public virtual void Remove() {
            current.Remove();
        }

        public void Dispose() {
            
        }
        
        public bool MoveNext() {
            if (!HasNext()) {
                return false;
            }
            
            Current = Next();
            return true;
        }
        
        public void Reset() {
            throw new System.NotSupportedException();
        }
        
        public T Current { get; private set; }
        
        object System.Collections.IEnumerator.Current {
            get { return Current; }
        }
    }
}
