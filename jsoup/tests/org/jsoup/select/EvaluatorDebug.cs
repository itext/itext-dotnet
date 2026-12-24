/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Text;
using Org.Jsoup.Internal;
using Org.Jsoup.Nodes;

namespace Org.Jsoup.Select {
    public class EvaluatorDebug {
        /// <summary>Cast an Evaluator into a pseudo Document, to help visualize the query.</summary>
        /// <remarks>Cast an Evaluator into a pseudo Document, to help visualize the query. Quite coupled to the current impl.
        ///     </remarks>
        public static Document AsDocument(Evaluator eval) {
            Document doc = new Document(null);
            doc.GetOutputSettings().Outline(true).IndentAmount(2);
            Element el = AsElement(eval);
            doc.AppendChild(el);
            return doc;
        }

        public static Document AsDocument(String query) {
            Evaluator eval = QueryParser.Parse(query);
            return AsDocument(eval);
        }

        public static Element AsElement(Evaluator eval) {
            Type evalClass = eval.GetType();
            Element el = new Element(evalClass.Name);
            el.Attr("css", eval.ToString());
            el.Attr("cost", iText.Sharpen.Runtime.JavaInteger.ToString(eval.Cost()));
            if (eval is CombiningEvaluator) {
                foreach (Evaluator inner in ((CombiningEvaluator)eval).sortedEvaluators) {
                    el.AppendChild(AsElement(inner));
                }
            }
            else {
                if (eval is StructuralEvaluator.ImmediateParentRun) {
                    foreach (Evaluator inner in ((StructuralEvaluator.ImmediateParentRun)eval).evaluators) {
                        el.AppendChild(AsElement(inner));
                    }
                }
                else {
                    if (eval is StructuralEvaluator) {
                        Evaluator inner = ((StructuralEvaluator)eval).evaluator;
                        el.AppendChild(AsElement(inner));
                    }
                }
            }
            return el;
        }

        public static String Sexpr(String query) {
            return Sexpr(QueryParser.Parse(query));
        }

        public static String Sexpr(Evaluator eval) {
            Document doc = AsDocument(eval);
            EvaluatorDebug.SexprVisitor sv = new EvaluatorDebug.SexprVisitor();
            doc.ChildNode(0).Traverse(sv);
            // skip outer #document
            return sv.Result();
        }

//\cond DO_NOT_DOCUMENT
        internal class SexprVisitor : NodeVisitor {
//\cond DO_NOT_DOCUMENT
            internal StringBuilder sb = StringUtil.BorrowBuilder();
//\endcond

            public override void Head(Node node, int depth) {
                sb.Append('(').Append(node.NodeName());
                if (node.ChildNodeSize() == 0) {
                    sb.Append(" '").Append(node.Attr("css")).Append("'");
                }
                else {
                    sb.Append(" ");
                }
            }

            public override void Tail(Node node, int depth) {
                sb.Append(')');
            }

//\cond DO_NOT_DOCUMENT
            internal virtual String Result() {
                return StringUtil.ReleaseBuilder(sb);
            }
//\endcond
        }
//\endcond
    }
}
