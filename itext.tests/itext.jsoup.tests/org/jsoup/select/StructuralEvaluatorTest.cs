/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using System.Linq;
using Org.Jsoup.Nodes;

namespace Org.Jsoup.Select {
    [NUnit.Framework.Category("UnitTest")]
    public class StructuralEvaluatorTest {
        private const String Html = "<div id=outer>" + "  <div class=a>" + "    <p class=p1>One</p>" + "    <p class=p2>Two</p>"
             + "  </div>" + "  <div class=b>" + "    <span>Span1</span>" + "    <a href=# class=link>Link</a>" + "  </div>"
             + "  <div class=c>" + "    <div class=inner>" + "      <p class=target>Target</p>" + "    </div>" + "  </div>"
             + "</div>";

        [NUnit.Framework.TestCaseSource("SelectorMemoData")]
        public virtual void SelectorMemoIsClearedOnReset(String selector, bool expectMemos) {
            // test that the structural evaluator memos are used, and are reset
            Document doc = Org.Jsoup.Jsoup.Parse(Html);
            Evaluator evaluator = Selector.EvaluatorOf(selector);
            // collect all StructuralEvaluator instances from the parsed evaluator tree
            IList<StructuralEvaluator> structuralEvals = new List<StructuralEvaluator>();
            CollectEvals(evaluator, structuralEvals);
            // use Collector.stream vs Selector.select(), as the later is able to reset after executing
            Collector.Stream(evaluator, doc).Count();
            // consume stream to populate memos
            NUnit.Framework.Assert.IsFalse(iText.Sharpen.Runtime.JavaList.IsEmpty(structuralEvals));
            bool hadMemos = false;
            foreach (StructuralEvaluator se in structuralEvals) {
                if (!iText.Sharpen.Runtime.JavaMap.IsEmpty(se.threadMemo.Value)) {
                    hadMemos = true;
                    break;
                }
            }
            evaluator.Reset();
            // verify all structural evaluator thread-local maps are cleared
            foreach (StructuralEvaluator se in structuralEvals) {
                NUnit.Framework.Assert.IsTrue(iText.Sharpen.Runtime.JavaMap.IsEmpty(se.threadMemo.Value));
            }
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expectMemos, hadMemos, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        private static IEnumerable<object[]> SelectorMemoData() {
            return iText.Sharpen.Runtime.JavaStreams.Of(iText.Sharpen.Runtime.Testing.JavaArguments.Of("div:not(.b)", 
                true), iText.Sharpen.Runtime.Testing.JavaArguments.Of(
                        // Not (uses memoMatches)
                        "div p", true), iText.Sharpen.Runtime.Testing.JavaArguments.Of(
                        // Ancestor (ancestor chain checks)
                        "span ~ a", true), iText.Sharpen.Runtime.Testing.JavaArguments.Of(
                        // PreviousSibling
                        "span + a", true), iText.Sharpen.Runtime.Testing.JavaArguments.Of(
                        // ImmediatePreviousSibling
                        "div > span > a", false), iText.Sharpen.Runtime.Testing.JavaArguments.Of(
                        // ImmediateParentRun does not use memoMatches
                        "div:has(p)", false));
        }

        // Has (coverage; does not use memo for these inputs)
        private static void CollectEvals(Evaluator evaluator, IList<StructuralEvaluator> @out) {
            // recursive traversal of evaluator trees to find StructuralEvaluator instances
            if (evaluator is CombiningEvaluator) {
                CombiningEvaluator ce = (CombiningEvaluator)evaluator;
                foreach (Evaluator inner in ce.evaluators) {
                    CollectEvals(inner, @out);
                }
                return;
            }
            if (evaluator is StructuralEvaluator.ImmediateParentRun) {
                StructuralEvaluator.ImmediateParentRun run = (StructuralEvaluator.ImmediateParentRun)evaluator;
                iText.Sharpen.Runtime.JavaList.Add(@out, run);
                foreach (Evaluator inner in run.evaluators) {
                    CollectEvals(inner, @out);
                }
                return;
            }
            if (evaluator is StructuralEvaluator) {
                StructuralEvaluator se = (StructuralEvaluator)evaluator;
                iText.Sharpen.Runtime.JavaList.Add(@out, se);
                CollectEvals(se.evaluator, @out);
            }
        }
    }
}
