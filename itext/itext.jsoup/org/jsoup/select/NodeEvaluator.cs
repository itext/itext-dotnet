/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using Org.Jsoup.Internal;
using Org.Jsoup.Nodes;

namespace Org.Jsoup.Select {
//\cond DO_NOT_DOCUMENT
    internal abstract class NodeEvaluator : Evaluator {
        public override bool GetMatches(Element root, Element element) {
            return EvaluateMatch(element);
        }

//\cond DO_NOT_DOCUMENT
        internal override bool GetMatches(Element root, LeafNode leaf) {
            return EvaluateMatch(leaf);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal abstract bool EvaluateMatch(Node node);
//\endcond

//\cond DO_NOT_DOCUMENT
        internal override bool WantsNodes() {
            return true;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal class InstanceType : NodeEvaluator {
//\cond DO_NOT_DOCUMENT
            internal readonly Type type;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal readonly String selector;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal InstanceType(Type type, String selector)
                : base() {
                this.type = type;
                this.selector = "::" + selector;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal override bool EvaluateMatch(Node node) {
                return type.IsInstanceOfType(node);
            }
//\endcond

            protected internal override int Cost() {
                return 1;
            }

            public override String ToString() {
                return selector;
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal class ContainsValue : NodeEvaluator {
            private readonly String searchText;

            public ContainsValue(String searchText) {
                this.searchText = Normalizer.LowerCase(StringUtil.NormaliseWhitespace(searchText));
            }

//\cond DO_NOT_DOCUMENT
            internal override bool EvaluateMatch(Node node) {
                return Normalizer.LowerCase(node.NodeValue()).Contains(searchText);
            }
//\endcond

            protected internal override int Cost() {
                return 6;
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format(":contains(%s)", searchText);
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Matches nodes with no value or only whitespace.</summary>
        internal class BlankValue : NodeEvaluator {
//\cond DO_NOT_DOCUMENT
            internal override bool EvaluateMatch(Node node) {
                return StringUtil.IsBlank((String)node.NodeValue());
            }
//\endcond

            protected internal override int Cost() {
                return 4;
            }

            public override String ToString() {
                return ":blank";
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal class MatchesValue : NodeEvaluator {
            private readonly Org.Jsoup.Helper.Regex pattern;

            protected internal MatchesValue(Org.Jsoup.Helper.Regex pattern) {
                this.pattern = pattern;
            }

//\cond DO_NOT_DOCUMENT
            internal override bool EvaluateMatch(Node node) {
                return pattern.GetMatcher(node.NodeValue()).Find();
            }
//\endcond

            protected internal override int Cost() {
                return 8;
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format(":matches(%s)", pattern);
            }
        }
//\endcond
    }
//\endcond
}
