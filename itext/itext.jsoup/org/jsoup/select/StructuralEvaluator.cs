/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using System.Threading;
using Org.Jsoup.Internal;
using Org.Jsoup.Nodes;

namespace Org.Jsoup.Select {
//\cond DO_NOT_DOCUMENT
    /// <summary>Base structural evaluator.</summary>
    internal abstract class StructuralEvaluator : Evaluator {
//\cond DO_NOT_DOCUMENT
        internal readonly Evaluator evaluator;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal bool wantsNodes;
//\endcond

        // if the evaluator requested nodes, not just elements
        public StructuralEvaluator(Evaluator evaluator) {
            this.evaluator = evaluator;
            wantsNodes = evaluator.WantsNodes();
        }

//\cond DO_NOT_DOCUMENT
        internal override bool WantsNodes() {
            return wantsNodes;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        // Memoize inner matches, to save repeated re-evaluations of parent, sibling etc.
        // root + element: Boolean matches. ThreadLocal in case the Evaluator is compiled then reused across multi threads
        internal readonly ThreadLocal<IDictionary<Node, IDictionary<Node, bool?>>> threadMemo = iText.Sharpen.Runtime.JavaThreadLocal.WithInitial
            <IDictionary<Node, IDictionary<Node, bool?>>>(() => new Dictionary<Node, IDictionary<Node, bool?>>());
//\endcond

        internal virtual bool MemoMatches(Element root, Node node) {
            IDictionary<Node, IDictionary<Node, bool?>> rootMemo = threadMemo.Value;
            IDictionary<Node, bool?> memo = iText.Sharpen.Runtime.JavaMap.ComputeIfAbsent(rootMemo, root,
                (r) => new Dictionary<Node, bool?>());
            return (bool)iText.Sharpen.Runtime.JavaMap.ComputeIfAbsent(memo, node, (test) => evaluator.GetMatches(root, test));
        }


        protected internal override void Reset() {
            iText.Sharpen.Runtime.JavaThreadLocal.Remove(threadMemo);
            evaluator.Reset();
            base.Reset();
        }

        public override bool GetMatches(Element root, Element element) {
            return EvaluateMatch(root, element);
        }

//\cond DO_NOT_DOCUMENT
        internal override bool GetMatches(Element root, LeafNode leafNode) {
            return EvaluateMatch(root, leafNode);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal abstract bool EvaluateMatch(Element root, Node node);
//\endcond

//\cond DO_NOT_DOCUMENT
        internal class Root : Evaluator {
            public override bool GetMatches(Element root, Element element) {
                return root == element;
            }

            protected internal override int Cost() {
                return 1;
            }

            public override String ToString() {
                return ">";
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal class Has : StructuralEvaluator {
//\cond DO_NOT_DOCUMENT
            internal static readonly SoftPool<NodeIterator<Node>> NodeIterPool = new SoftPool<NodeIterator<Node>>(() =>
                 new NodeIterator<Node>(new TextNode(""), typeof(Node)));
//\endcond

            // the element here is just a placeholder so this can be final - gets set in restart()
            private readonly bool checkSiblings;

            // evaluating against siblings (or children)
            public Has(Evaluator evaluator)
                : base(evaluator) {
                checkSiblings = EvalWantsSiblings(evaluator);
            }

            public override bool GetMatches(Element root, Element element) {
                if (checkSiblings) {
                    // evaluating against siblings
                    for (Element sib = element.FirstElementSibling(); sib != null; sib = (Element)sib.NextElementSibling()) {
                        if (sib != element && evaluator.GetMatches(element, sib)) {
                            // don't match against self
                            return true;
                        }
                    }
                }
                // otherwise we only want to match children (or below), and not the input element. And we want to minimize GCs so reusing the Iterator obj
                NodeIterator<Node> it = NodeIterPool.Borrow();
                it.Restart(element);
                try {
                    while (it.HasNext()) {
                        Node node = it.Next();
                        if (node == element) {
                            continue;
                        }
                        // don't match self, only descendants
                        if (evaluator.GetMatches(element, node)) {
                            return true;
                        }
                    }
                }
                finally {
                    NodeIterPool.Release(it);
                }
                return false;
            }

//\cond DO_NOT_DOCUMENT
            internal override bool EvaluateMatch(Element root, Node node) {
                return false;
            }
//\endcond

            // unused; :has(::comment)) goes via implicit root combinator
            /* Test if the :has sub-clause wants sibling elements (vs nested elements) - will be a Combining eval */
            private static bool EvalWantsSiblings(Evaluator eval) {
                if (eval is CombiningEvaluator) {
                    CombiningEvaluator ce = (CombiningEvaluator)eval;
                    foreach (Evaluator innerEval in ce.evaluators) {
                        if (innerEval is StructuralEvaluator.PreviousSibling || innerEval is StructuralEvaluator.ImmediatePreviousSibling
                            ) {
                            return true;
                        }
                    }
                }
                return false;
            }

            protected internal override int Cost() {
                return 10 * evaluator.Cost();
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format(":has(%s)", evaluator);
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Implements the :is(sub-query) pseudo-selector</summary>
        internal class IS : StructuralEvaluator {
            public IS(Evaluator evaluator)
                : base(evaluator) {
            }

//\cond DO_NOT_DOCUMENT
            internal override bool EvaluateMatch(Element root, Node node) {
                return evaluator.GetMatches(root, node);
            }
//\endcond

            protected internal override int Cost() {
                return 2 + evaluator.Cost();
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format(":is(%s)", evaluator);
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal class Not : StructuralEvaluator {
            public Not(Evaluator evaluator)
                : base(evaluator) {
            }

//\cond DO_NOT_DOCUMENT
            internal override bool EvaluateMatch(Element root, Node node) {
                return !MemoMatches(root, node);
            }
//\endcond

            protected internal override int Cost() {
                return 2 + evaluator.Cost();
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format(":not(%s)", evaluator);
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Any Ancestor (i.e., ascending parent chain.).</summary>
        internal class Ancestor : StructuralEvaluator {
            public Ancestor(Evaluator evaluator)
                : base(evaluator) {
            }

//\cond DO_NOT_DOCUMENT
            internal override bool EvaluateMatch(Element root, Node node) {
                if (root == node) {
                    return false;
                }
                for (Node parent = node.Parent(); parent != null; parent = (Node)parent.Parent()) {
                    if (MemoMatches(root, parent)) {
                        return true;
                    }
                    if (parent == root) {
                        break;
                    }
                }
                return false;
            }
//\endcond

            protected internal override int Cost() {
                return 8 * evaluator.Cost();
            }

            // probably lower than has(), but still significant, depending on doc and el depth.
            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format("%s ", evaluator);
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>
        /// Holds a list of evaluators for one &gt; two &gt; three immediate parent matches, and the final direct evaluator under
        /// test.
        /// </summary>
        /// <remarks>
        /// Holds a list of evaluators for one &gt; two &gt; three immediate parent matches, and the final direct evaluator under
        /// test. To match, these are effectively ANDed together, starting from the last, matching up to the first.
        /// </remarks>
        internal class ImmediateParentRun : StructuralEvaluator {
//\cond DO_NOT_DOCUMENT
            internal readonly List<Evaluator> evaluators = new List<Evaluator>();
//\endcond

//\cond DO_NOT_DOCUMENT
            internal int cost = 2;
//\endcond

            public ImmediateParentRun(Evaluator evaluator)
                : base(evaluator) {
                iText.Sharpen.Runtime.JavaList.Add(evaluators, evaluator);
                cost += evaluator.Cost();
            }

//\cond DO_NOT_DOCUMENT
            internal virtual void Add(Evaluator evaluator) {
                iText.Sharpen.Runtime.JavaList.Add(evaluators, evaluator);
                cost += evaluator.Cost();
                wantsNodes |= evaluator.WantsNodes();
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal override bool EvaluateMatch(Element root, Node node) {
                if (node == root) {
                    return false;
                }
                // cannot match as the second eval (first parent test) would be above the root
                for (int i = evaluators.Count - 1; i >= 0; --i) {
                    if (node == null) {
                        return false;
                    }
                    Evaluator eval = evaluators[i];
                    if (!eval.GetMatches(root, node)) {
                        return false;
                    }
                    node = (Node)node.Parent();
                }
                return true;
            }
//\endcond

            protected internal override int Cost() {
                return cost;
            }

            protected internal override void Reset() {
                foreach (Evaluator evaluator in evaluators) {
                    evaluator.Reset();
                }
                base.Reset();
            }

            public override String ToString() {
                return StringUtil.Join(evaluators, " > ");
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal class PreviousSibling : StructuralEvaluator {
            public PreviousSibling(Evaluator evaluator)
                : base(evaluator) {
            }

//\cond DO_NOT_DOCUMENT
            // matches any previous sibling, so can be same in Element only or wantsNodes context
            internal override bool EvaluateMatch(Element root, Node node) {
                if (root == node) {
                    return false;
                }
                for (Node sib = node.FirstSibling(); sib != null; sib = (Node)sib.NextSibling()) {
                    if (sib == node) {
                        break;
                    }
                    if (MemoMatches(root, sib)) {
                        return true;
                    }
                }
                return false;
            }
//\endcond

            protected internal override int Cost() {
                return 3 * evaluator.Cost();
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format("%s ~ ", evaluator);
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal class ImmediatePreviousSibling : StructuralEvaluator {
            public ImmediatePreviousSibling(Evaluator evaluator)
                : base(evaluator) {
            }

//\cond DO_NOT_DOCUMENT
            internal override bool EvaluateMatch(Element root, Node node) {
                if (root == node) {
                    return false;
                }
                Node prev = wantsNodes ? node.PreviousSibling() : node.PreviousElementSibling();
                return prev != null && MemoMatches(root, prev);
            }
//\endcond

            protected internal override int Cost() {
                return 2 + evaluator.Cost();
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format("%s + ", evaluator);
            }
        }
//\endcond
    }
//\endcond
}
