/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections;
using System.Collections.Generic;
using Org.Jsoup.Internal;
using Org.Jsoup.Nodes;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Select {
    /// <summary>Base combining (and, or) evaluator.</summary>
    public abstract class CombiningEvaluator : Evaluator {
//\cond DO_NOT_DOCUMENT
        internal readonly List<Evaluator> evaluators;
//\endcond

//\cond DO_NOT_DOCUMENT
        // maintain original order so that #toString() is sensible
        internal readonly IList<Evaluator> sortedEvaluators;
//\endcond

//\cond DO_NOT_DOCUMENT
        // cost ascending order
        internal int num = 0;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal int cost = 0;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal bool wantsNodes;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal CombiningEvaluator()
            : base() {
            evaluators = new List<Evaluator>();
            sortedEvaluators = new List<Evaluator>();
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal CombiningEvaluator(ICollection<Evaluator> evaluators)
            : this() {
            iText.Sharpen.Runtime.JavaList.AddAll(this.evaluators, evaluators);
            UpdateEvaluators();
        }
//\endcond

        public virtual void Add(Evaluator e) {
            iText.Sharpen.Runtime.JavaList.Add(evaluators, e);
            UpdateEvaluators();
        }

        protected internal override void Reset() {
            foreach (Evaluator evaluator in evaluators) {
                evaluator.Reset();
            }
            base.Reset();
        }

        protected internal override int Cost() {
            return cost;
        }

//\cond DO_NOT_DOCUMENT
        internal override bool WantsNodes() {
            return wantsNodes;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void UpdateEvaluators() {
            // used so we don't need to bash on size() for every match test
            num = evaluators.Count;
            // sort the evaluators by lowest cost first, to optimize the evaluation order
            cost = 0;
            foreach (Evaluator evaluator in evaluators) {
                cost += evaluator.Cost();
            }
            sortedEvaluators.Clear();
            iText.Sharpen.Runtime.JavaList.AddAll(sortedEvaluators, evaluators);
            iText.Sharpen.Runtime.JavaCollections.Sort(sortedEvaluators, iText.Sharpen.Runtime.JavaComparator.ComparingInt
                <Evaluator>((arg0) => arg0.Cost()));
            // any want nodes?
            foreach (Evaluator evaluator in evaluators) {
                if (evaluator.WantsNodes()) {
                    wantsNodes = true;
                    break;
                }
            }
        }
//\endcond

        public sealed class And : CombiningEvaluator {
            public And(ICollection<Evaluator> evaluators)
                : base(evaluators) {
            }

//\cond DO_NOT_DOCUMENT
            internal And(params Evaluator[] evaluators)
                : this(iText.Sharpen.Runtime.JavaList.AsList<Evaluator>(evaluators)) {
            }
//\endcond

            public override bool GetMatches(Element root, Element el) {
                for (int i = 0; i < num; i++) {
                    Evaluator eval = sortedEvaluators[i];
                    if (!eval.GetMatches(root, el)) {
                        return false;
                    }
                }
                return true;
            }

//\cond DO_NOT_DOCUMENT
            internal override bool GetMatches(Element root, LeafNode leaf) {
                for (int i = 0; i < num; i++) {
                    Evaluator eval = sortedEvaluators[i];
                    if (!eval.GetMatches(root, leaf)) {
                        return false;
                    }
                }
                return true;
            }
//\endcond

            public override String ToString() {
                return StringUtil.Join(evaluators, "");
            }
        }

        public sealed class Or : CombiningEvaluator {
            /// <summary>Create a new Or evaluator.</summary>
            /// <remarks>Create a new Or evaluator. The initial evaluators are ANDed together and used as the first clause of the OR.
            ///     </remarks>
            /// <param name="evaluators">initial OR clause (these are wrapped into an AND evaluator).</param>
            public Or(ICollection<Evaluator> evaluators)
                : base() {
                if (num > 1) {
                    iText.Sharpen.Runtime.JavaList.Add(this.evaluators, new CombiningEvaluator.And(evaluators));
                }
                else {
                    // 0 or 1
                    iText.Sharpen.Runtime.JavaList.AddAll(this.evaluators, evaluators);
                }
                UpdateEvaluators();
            }

//\cond DO_NOT_DOCUMENT
            internal Or(params Evaluator[] evaluators)
                : this(iText.Sharpen.Runtime.JavaList.AsList<Evaluator>(evaluators)) {
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal Or()
                : base() {
            }
//\endcond

            public override bool GetMatches(Element root, Element element) {
                for (int i = 0; i < num; i++) {
                    Evaluator eval = sortedEvaluators[i];
                    if (eval.GetMatches(root, element)) {
                        return true;
                    }
                }
                return false;
            }

//\cond DO_NOT_DOCUMENT
            internal override bool GetMatches(Element root, LeafNode leaf) {
                for (int i = 0; i < num; i++) {
                    Evaluator eval = sortedEvaluators[i];
                    if (eval.GetMatches(root, leaf)) {
                        return true;
                    }
                }
                return false;
            }
//\endcond

            public override String ToString() {
                return StringUtil.Join(evaluators, ", ");
            }
        }
    }
}
