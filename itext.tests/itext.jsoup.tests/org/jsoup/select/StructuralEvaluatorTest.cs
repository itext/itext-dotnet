/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using System.Linq;
using Org.Jsoup.Nodes;

namespace Org.Jsoup.Select {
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
            NUnit.Framework.Assert.IsFalse(SharpenRuntime.JavaList.IsEmpty(structuralEvals));
            bool hadMemos = false;
            foreach (StructuralEvaluator se in structuralEvals) {
                if (!SharpenRuntime.JavaMap.IsEmpty(se.threadMemo.Value)) {
                    hadMemos = true;
                    break;
                }
            }
            evaluator.Reset();
            // verify all structural evaluator thread-local maps are cleared
            foreach (StructuralEvaluator se in structuralEvals) {
                NUnit.Framework.Assert.IsTrue(SharpenRuntime.JavaMap.IsEmpty(se.threadMemo.Value));
            }
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(expectMemos, hadMemos, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        private static IEnumerable<object[]> SelectorMemoData() {
            return SharpenRuntime.JavaStreams.Of(SharpenRuntime.Testing.JavaArguments.Of("div:not(.b)", true), SharpenRuntime.Testing.JavaArguments.Of
                (
                        // Not (uses memoMatches)
                        "div p", true), SharpenRuntime.Testing.JavaArguments.Of(
                        // Ancestor (ancestor chain checks)
                        "span ~ a", true), SharpenRuntime.Testing.JavaArguments.Of(
                        // PreviousSibling
                        "span + a", true), SharpenRuntime.Testing.JavaArguments.Of(
                        // ImmediatePreviousSibling
                        "div > span > a", false), SharpenRuntime.Testing.JavaArguments.Of(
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
                SharpenRuntime.JavaList.Add(@out, run);
                foreach (Evaluator inner in run.evaluators) {
                    CollectEvals(inner, @out);
                }
                return;
            }
            if (evaluator is StructuralEvaluator) {
                StructuralEvaluator se = (StructuralEvaluator)evaluator;
                SharpenRuntime.JavaList.Add(@out, se);
                CollectEvals(se.evaluator, @out);
            }
        }
    }
}
