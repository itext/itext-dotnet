/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using System.Text;
using Org.Jsoup;
using Org.Jsoup.Nodes;

namespace Org.Jsoup.Select {
    public class TraversorTest {
        // Note: NodeTraversor.traverse(new NodeVisitor) is tested in
        // ElementsTest#traverse()
        [NUnit.Framework.Test]
        public virtual void FilterVisit() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>Hello</p></div><div>There</div>");
            StringBuilder accum = new StringBuilder();
            NodeTraversor.Filter(new _NodeFilter_29(accum), doc.Select("div"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div><p><#text></#text></p></div><div><#text></#text></div>"
                , accum.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        private sealed class _NodeFilter_29 : NodeFilter {
            public _NodeFilter_29(StringBuilder accum) {
                this.accum = accum;
            }

            public override NodeFilter.FilterResult Head(Node node, int depth) {
                accum.Append("<").Append(node.NodeName()).Append(">");
                return NodeFilter.FilterResult.CONTINUE;
            }

            public override NodeFilter.FilterResult Tail(Node node, int depth) {
                accum.Append("</").Append(node.NodeName()).Append(">");
                return NodeFilter.FilterResult.CONTINUE;
            }

            private readonly StringBuilder accum;
        }

        [NUnit.Framework.Test]
        public virtual void FilterSkipChildren() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>Hello</p></div><div>There</div>");
            StringBuilder accum = new StringBuilder();
            NodeTraversor.Filter(new _NodeFilter_49(accum), 
                        // OMIT contents of p:
                        doc.Select("div"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div><p></p></div><div><#text></#text></div>", accum.ToString
                (), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        private sealed class _NodeFilter_49 : NodeFilter {
            public _NodeFilter_49(StringBuilder accum) {
                this.accum = accum;
            }

            public override NodeFilter.FilterResult Head(Node node, int depth) {
                accum.Append("<").Append(node.NodeName()).Append(">");
                return ("p".Equals(node.NodeName())) ? NodeFilter.FilterResult.SKIP_CHILDREN : NodeFilter.FilterResult.CONTINUE;
            }

            public override NodeFilter.FilterResult Tail(Node node, int depth) {
                accum.Append("</").Append(node.NodeName()).Append(">");
                return NodeFilter.FilterResult.CONTINUE;
            }

            private readonly StringBuilder accum;
        }

        [NUnit.Framework.Test]
        public virtual void FilterSkipEntirely() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>Hello</p></div><div>There</div>");
            StringBuilder accum = new StringBuilder();
            NodeTraversor.Filter(new _NodeFilter_70(accum), 
                        // OMIT p:
                        doc.Select("div"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div></div><div><#text></#text></div>", accum.ToString
                (), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        private sealed class _NodeFilter_70 : NodeFilter {
            public _NodeFilter_70(StringBuilder accum) {
                this.accum = accum;
            }

            public override NodeFilter.FilterResult Head(Node node, int depth) {
                if ("p".Equals(node.NodeName())) {
                    return NodeFilter.FilterResult.SKIP_ENTIRELY;
                }
                accum.Append("<").Append(node.NodeName()).Append(">");
                return NodeFilter.FilterResult.CONTINUE;
            }

            public override NodeFilter.FilterResult Tail(Node node, int depth) {
                accum.Append("</").Append(node.NodeName()).Append(">");
                return NodeFilter.FilterResult.CONTINUE;
            }

            private readonly StringBuilder accum;
        }

        [NUnit.Framework.Test]
        public virtual void FilterRemove() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>Hello</p></div><div>There be <b>bold</b></div>");
            NodeTraversor.Filter(new _NodeFilter_92(), 
                        // Delete "p" in head:
                        
                        // Delete "b" in tail:
                        doc.Select("div"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div></div>\n<div>There be</div>", doc.Select("body").
                Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        private sealed class _NodeFilter_92 : NodeFilter {
            public _NodeFilter_92() {
            }

            public override NodeFilter.FilterResult Head(Node node, int depth) {
                return ("p".Equals(node.NodeName())) ? NodeFilter.FilterResult.REMOVE : NodeFilter.FilterResult.CONTINUE;
            }

            public override NodeFilter.FilterResult Tail(Node node, int depth) {
                return ("b".Equals(node.NodeName())) ? NodeFilter.FilterResult.REMOVE : NodeFilter.FilterResult.CONTINUE;
            }
        }

        [NUnit.Framework.Test]
        public virtual void FilterStop() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>Hello</p></div><div>There</div>");
            StringBuilder accum = new StringBuilder();
            NodeTraversor.Filter(new _NodeFilter_112(accum), 
                        // Stop after p.
                        doc.Select("div"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div><p><#text></#text></p>", accum.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        private sealed class _NodeFilter_112 : NodeFilter {
            public _NodeFilter_112(StringBuilder accum) {
                this.accum = accum;
            }

            public override NodeFilter.FilterResult Head(Node node, int depth) {
                accum.Append("<").Append(node.NodeName()).Append(">");
                return NodeFilter.FilterResult.CONTINUE;
            }

            public override NodeFilter.FilterResult Tail(Node node, int depth) {
                accum.Append("</").Append(node.NodeName()).Append(">");
                return ("p".Equals(node.NodeName())) ? NodeFilter.FilterResult.STOP : NodeFilter.FilterResult.CONTINUE;
            }

            private readonly StringBuilder accum;
        }

        [NUnit.Framework.Test]
        public virtual void ReplaceElement() {
            // https://github.com/jhy/jsoup/issues/1289
            // test we can replace an element during traversal
            String html = "<div><p>One <i>two</i> <i>three</i> four.</p></div>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            NodeTraversor.Traverse(new _NodeVisitor_135(), doc);
            Element p = doc.SelectFirst("p");
            NUnit.Framework.Assert.IsNotNull(p);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>One <u>two</u> <u>three</u> four.</p>", p.OuterHtml
                (), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        private sealed class _NodeVisitor_135 : NodeVisitor {
            public _NodeVisitor_135() {
            }

            public override void Head(Node node, int depth) {
                if (node is Element) {
                    Element el = (Element)node;
                    if (el.NameIs("i")) {
                        Element u = new Element("u").InsertChildren(0, el.ChildNodes());
                        el.ReplaceWith(u);
                    }
                }
            }

            public override void Tail(Node node, int depth) {
            }
        }

        [NUnit.Framework.Test]
        public virtual void CanAddChildren() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p></p><p></p></div>");
            NodeTraversor.Traverse(new _NodeVisitor_159(), doc);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div>\n" + " <p><span>0</span><span>1</span></p>\n" + 
                " <p><span>2</span><span>3</span></p>\n" + "</div>", doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        private sealed class _NodeVisitor_159 : NodeVisitor {
            public _NodeVisitor_159() {
                this.i = 0;
            }

//\cond DO_NOT_DOCUMENT
            internal int i;
//\endcond

            public override void Head(Node node, int depth) {
                if (node.NodeName().Equals("p")) {
                    Element p = (Element)node;
                    p.Append("<span>" + this.i++ + "</span>");
                }
            }

            public override void Tail(Node node, int depth) {
                if (node.NodeName().Equals("p")) {
                    Element p = (Element)node;
                    p.Append("<span>" + this.i++ + "</span>");
                }
            }
        }

        [NUnit.Framework.Test]
        public virtual void CanSpecifyOnlyHead() {
            // really, a compilation test - works as a lambda if just head
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One</p></div>");
            int[] count = new int[] { 0 };
            NodeTraversor.Traverse(new _LambdaAdapter7125((node, depth) => count[0]++), doc);
            NUnit.Framework.Assert.AreEqual(7, count[0]);
        }

        private sealed class _LambdaAdapter7125 : NodeVisitor {
            private System.Action<Node, int> callback;

            public _LambdaAdapter7125(System.Action<Node, int> callback) {
                this.callback = callback;
            }

            public override void Head(Node arg0, int arg1) {
                callback(arg0, arg1);
            }
        }

        [NUnit.Framework.Test]
        public virtual void CanRemoveDuringHead() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p id=1>Zero<p id=1>One<p id=2>Two<p>Three</div>");
            NodeTraversor.Traverse(new _LambdaAdapter7372((node, depth) => {
                if (node.Attr("id").Equals("1")) {
                    node.Remove();
                }
                else {
                    if (node is TextNode && ((TextNode)node).Text().Equals("Three")) {
                        node.Remove();
                    }
                }
            }
            ), doc);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div><p id=\"2\">Two</p><p></p></div>", TextUtil.StripNewlines
                (doc.Body().Html()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        private sealed class _LambdaAdapter7372 : NodeVisitor {
            private System.Action<Node, int> callback;

            public _LambdaAdapter7372(System.Action<Node, int> callback) {
                this.callback = callback;
            }

            public override void Head(Node arg0, int arg1) {
                callback(arg0, arg1);
            }
        }

        [NUnit.Framework.Test]
        public virtual void ReplacementInHeadCanTailReplacementAndVisitChildren() {
            // if head() replaces the current node, the replacement should be tailed and its children still traversed
            Document doc = Org.Jsoup.Jsoup.ParseBodyFragment("<div><i>two</i></div>");
            Element div = doc.ExpectFirst("div");
            StringBuilder headOrder = new StringBuilder();
            StringBuilder tailOrder = new StringBuilder();
            NodeTraversor.Traverse(new _NodeVisitor_212(headOrder, tailOrder), div);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("div;i;two;", headOrder.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("two;u;div;", tailOrder.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div><u>two</u></div>", TextUtil.StripNewlines(doc.Body
                ().Html()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        private sealed class _NodeVisitor_212 : NodeVisitor {
            public _NodeVisitor_212(StringBuilder headOrder, StringBuilder tailOrder) {
                this.headOrder = headOrder;
                this.tailOrder = tailOrder;
            }

            public override void Head(Node node, int depth) {
                NodeIteratorTest.TrackSeen(node, headOrder);
                if ("i".Equals(node.NodeName())) {
                    Element replacement = new Element("u").InsertChildren(0, node.ChildNodes());
                    node.ReplaceWith(replacement);
                }
            }

            public override void Tail(Node node, int depth) {
                NodeIteratorTest.TrackSeen(node, tailOrder);
            }

            private readonly StringBuilder headOrder;

            private readonly StringBuilder tailOrder;
        }

        [NUnit.Framework.TestCaseSource(nameof(SupportsCurrentNodeMutationDuringHeadArguments))]
        public virtual void SupportsCurrentNodeMutationDuringHead(TraversorTest.CurrentPositionMutation mutation) {
            // supported head() mutations at the current cursor should terminate cleanly and continue traversal in order
            // https://github.com/jhy/jsoup/issues/2472
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One</p>a<em>Two</em></div>");
            SharpenRuntime.JavaAtomicInteger visits = new SharpenRuntime.JavaAtomicInteger();
            StringBuilder headOrder = new StringBuilder();
            StringBuilder tailOrder = new StringBuilder();
            NodeTraversor.Traverse(new _NodeVisitor_243(visits, mutation, headOrder, tailOrder), doc);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("#root;html;head;body;div;p;One;a;em;Two;", headOrder.ToString
                (), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(mutation.expectedTailOrder, tailOrder.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(mutation.expectedHtml, TextUtil.StripNewlines(doc.Body(
                ).Html()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        private static readonly object[] SupportsCurrentNodeMutationDuringHeadArguments = new object[] { TraversorTest.CurrentPositionMutation
            .AfterRemove, TraversorTest.CurrentPositionMutation.BeforeRemove, TraversorTest.CurrentPositionMutation
            .Remove, TraversorTest.CurrentPositionMutation.Replace };

        private sealed class _NodeVisitor_243 : NodeVisitor {
            public _NodeVisitor_243(SharpenRuntime.JavaAtomicInteger visits, TraversorTest.CurrentPositionMutation mutation
                , StringBuilder headOrder, StringBuilder tailOrder) {
                this.visits = visits;
                this.mutation = mutation;
                this.headOrder = headOrder;
                this.tailOrder = tailOrder;
            }

            public override void Head(Node node, int depth) {
                if (visits.IncrementAndGet() > TraversorTest.MaxHeadVisits) {
                    SharpenRuntime.Testing.JavaAssertions.Fail<Object>(SharpenRuntime.JavaString.Format("Likely loop when applying %s in head()"
                        , mutation), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                        );
                }
                NodeIteratorTest.TrackSeen(node, headOrder);
                if (node is TextNode && ((TextNode)node).Text().Equals("a")) {
                    mutation.Apply(node);
                }
            }

            public override void Tail(Node node, int depth) {
                NodeIteratorTest.TrackSeen(node, tailOrder);
            }

            private readonly SharpenRuntime.JavaAtomicInteger visits;

            private readonly TraversorTest.CurrentPositionMutation mutation;

            private readonly StringBuilder headOrder;

            private readonly StringBuilder tailOrder;
        }

        private const int MaxHeadVisits = 20;

        public abstract class CurrentPositionMutation {
            private sealed class _Remove : TraversorTest.CurrentPositionMutation {
                public _Remove(String baseArg1, String baseArg2)
                    : base(baseArg1, baseArg2) {
                }

//\cond DO_NOT_DOCUMENT
                internal override void Apply(Node node) {
                    node.Remove();
                }
//\endcond
            }

            public static readonly TraversorTest.CurrentPositionMutation Remove = new _Remove("head;One;p;Two;em;div;body;html;#root;"
                , "<div><p>One</p><em>Two</em></div>");

            private sealed class _Replace : TraversorTest.CurrentPositionMutation {
                public _Replace(String baseArg1, String baseArg2)
                    : base(baseArg1, baseArg2) {
                }

//\cond DO_NOT_DOCUMENT
                internal override void Apply(Node node) {
                    node.ReplaceWith(new TextNode("b"));
                }
//\endcond
            }

            public static readonly TraversorTest.CurrentPositionMutation Replace = new _Replace("head;One;p;b;Two;em;div;body;html;#root;"
                , "<div><p>One</p>b<em>Two</em></div>");

            private sealed class _BeforeRemove : TraversorTest.CurrentPositionMutation {
                public _BeforeRemove(String baseArg1, String baseArg2)
                    : base(baseArg1, baseArg2) {
                }

//\cond DO_NOT_DOCUMENT
                internal override void Apply(Node node) {
                    node.Before(new TextNode("b"));
                    node.Remove();
                }
//\endcond
            }

            public static readonly TraversorTest.CurrentPositionMutation BeforeRemove = new _BeforeRemove("head;One;p;b;Two;em;div;body;html;#root;"
                , "<div><p>One</p>b<em>Two</em></div>");

            private sealed class _AfterRemove : TraversorTest.CurrentPositionMutation {
                public _AfterRemove(String baseArg1, String baseArg2)
                    : base(baseArg1, baseArg2) {
                }

//\cond DO_NOT_DOCUMENT
                internal override void Apply(Node node) {
                    node.After(new TextNode("b"));
                    node.Remove();
                }
//\endcond
            }

            public static readonly TraversorTest.CurrentPositionMutation AfterRemove = new _AfterRemove("head;One;p;b;Two;em;div;body;html;#root;"
                , "<div><p>One</p>b<em>Two</em></div>");

//\cond DO_NOT_DOCUMENT
            internal readonly String expectedTailOrder;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal readonly String expectedHtml;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal CurrentPositionMutation(String expectedTailOrder, String expectedHtml) {
                this.expectedTailOrder = expectedTailOrder;
                this.expectedHtml = expectedHtml;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal abstract void Apply(Node node);
//\endcond

            public override string ToString() {
                return SharpenRuntime.JavaEnum.Name(this);
            }
        }

        [NUnit.Framework.TestCaseSource(nameof(SiblingInsertionsOnlyVisitFutureNodesDuringHeadArguments))]
        public virtual void SiblingInsertionsOnlyVisitFutureNodesDuringHead(TraversorTest.SiblingInsertion insertion
            ) {
            // nodes inserted before the current cursor are not visited; nodes inserted after it are still ahead and are
            Document doc = Org.Jsoup.Jsoup.ParseBodyFragment("<div>a</div>");
            StringBuilder headTexts = new StringBuilder();
            StringBuilder tailTexts = new StringBuilder();
            NodeTraversor.Traverse(new _NodeVisitor_307(headTexts, insertion, tailTexts), doc);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(insertion.expectedTexts, headTexts.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(insertion.expectedTexts, tailTexts.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(insertion.expectedHtml, TextUtil.StripNewlines(doc.Body
                ().Html()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        private static readonly object[] SiblingInsertionsOnlyVisitFutureNodesDuringHeadArguments = new object[] { 
            TraversorTest.SiblingInsertion.After, TraversorTest.SiblingInsertion.Before };

        private sealed class _NodeVisitor_307 : NodeVisitor {
            public _NodeVisitor_307(StringBuilder headTexts, TraversorTest.SiblingInsertion insertion, StringBuilder tailTexts
                ) {
                this.headTexts = headTexts;
                this.insertion = insertion;
                this.tailTexts = tailTexts;
            }

            public override void Head(Node node, int depth) {
                if (node is TextNode) {
                    NodeIteratorTest.TrackSeen(node, headTexts);
                    insertion.Apply((TextNode)node);
                }
            }

            public override void Tail(Node node, int depth) {
                if (node is TextNode) {
                    NodeIteratorTest.TrackSeen(node, tailTexts);
                }
            }

            private readonly StringBuilder headTexts;

            private readonly TraversorTest.SiblingInsertion insertion;

            private readonly StringBuilder tailTexts;
        }

        public abstract class SiblingInsertion {
            private sealed class _Before : TraversorTest.SiblingInsertion {
                public _Before(String baseArg1, String baseArg2)
                    : base(baseArg1, baseArg2) {
                }

//\cond DO_NOT_DOCUMENT
                internal override void Apply(TextNode node) {
                    if (node.Text().Equals("a")) {
                        node.Before(new TextNode("b"));
                    }
                }
//\endcond
            }

            public static readonly TraversorTest.SiblingInsertion Before = new _Before("a;", "<div>ba</div>");

            private sealed class _After : TraversorTest.SiblingInsertion {
                public _After(String baseArg1, String baseArg2)
                    : base(baseArg1, baseArg2) {
                }

//\cond DO_NOT_DOCUMENT
                internal override void Apply(TextNode node) {
                    if (node.Text().Equals("a")) {
                        node.After(new TextNode("b"));
                    }
                }
//\endcond
            }

            public static readonly TraversorTest.SiblingInsertion After = new _After("a;b;", "<div>ab</div>");

//\cond DO_NOT_DOCUMENT
            internal readonly String expectedTexts;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal readonly String expectedHtml;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal SiblingInsertion(String expectedTexts, String expectedHtml) {
                this.expectedTexts = expectedTexts;
                this.expectedHtml = expectedHtml;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal abstract void Apply(TextNode node);
//\endcond

            public override string ToString() {
                return SharpenRuntime.JavaEnum.Name(this);
            }
        }

        [NUnit.Framework.Test]
        public virtual void VisitsChildrenInsertedInHead() {
            // when the current node remains attached, children inserted in head() are visited in the same traversal
            Document doc = Org.Jsoup.Jsoup.ParseBodyFragment("<div><p></p></div>");
            StringBuilder headOrder = new StringBuilder();
            StringBuilder tailOrder = new StringBuilder();
            NodeTraversor.Traverse(new _NodeVisitor_358(headOrder, tailOrder), doc.Body());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("body;div;p;span;child;", headOrder.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("child;span;p;div;body;", tailOrder.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div><p><span>child</span></p></div>", TextUtil.StripNewlines
                (doc.Body().Html()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        private sealed class _NodeVisitor_358 : NodeVisitor {
            public _NodeVisitor_358(StringBuilder headOrder, StringBuilder tailOrder) {
                this.headOrder = headOrder;
                this.tailOrder = tailOrder;
            }

            public override void Head(Node node, int depth) {
                NodeIteratorTest.TrackSeen(node, headOrder);
                if (node is Element && node.NameIs("p")) {
                    ((Element)node).Append("<span>child</span>");
                }
            }

            public override void Tail(Node node, int depth) {
                NodeIteratorTest.TrackSeen(node, tailOrder);
            }

            private readonly StringBuilder headOrder;

            private readonly StringBuilder tailOrder;
        }

        [NUnit.Framework.Test]
        public virtual void RemovingTraversalRootInHeadDoesNotEscapeOriginalSubtree() {
            Document doc = Org.Jsoup.Jsoup.ParseBodyFragment("<div>a</div><p>b</p>");
            Element root = doc.ExpectFirst("div");
            StringBuilder headOrder = new StringBuilder();
            StringBuilder tailOrder = new StringBuilder();
            NodeTraversor.Traverse(new _NodeVisitor_382(headOrder, root, tailOrder), root);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("div;", headOrder.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", tailOrder.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>b</p>", TextUtil.StripNewlines(doc.Body().Html()), 
                failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        private sealed class _NodeVisitor_382 : NodeVisitor {
            public _NodeVisitor_382(StringBuilder headOrder, Element root, StringBuilder tailOrder) {
                this.headOrder = headOrder;
                this.root = root;
                this.tailOrder = tailOrder;
            }

            public override void Head(Node node, int depth) {
                NodeIteratorTest.TrackSeen(node, headOrder);
                if (node == root) {
                    node.Remove();
                }
            }

            public override void Tail(Node node, int depth) {
                NodeIteratorTest.TrackSeen(node, tailOrder);
            }

            private readonly StringBuilder headOrder;

            private readonly Element root;

            private readonly StringBuilder tailOrder;
        }

        [NUnit.Framework.Test]
        public virtual void RemovingOnlyTraversalRootInHeadStopsWhenOriginalSlotIsEmpty() {
            Document doc = Org.Jsoup.Jsoup.ParseBodyFragment("<div>a</div>");
            Element root = doc.ExpectFirst("div");
            StringBuilder headOrder = new StringBuilder();
            StringBuilder tailOrder = new StringBuilder();
            NodeTraversor.Traverse(new _NodeVisitor_406(headOrder, root, tailOrder), root);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("div;", headOrder.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", tailOrder.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", TextUtil.StripNewlines(doc.Body().Html()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        private sealed class _NodeVisitor_406 : NodeVisitor {
            public _NodeVisitor_406(StringBuilder headOrder, Element root, StringBuilder tailOrder) {
                this.headOrder = headOrder;
                this.root = root;
                this.tailOrder = tailOrder;
            }

            public override void Head(Node node, int depth) {
                NodeIteratorTest.TrackSeen(node, headOrder);
                if (node == root) {
                    node.Remove();
                }
            }

            public override void Tail(Node node, int depth) {
                NodeIteratorTest.TrackSeen(node, tailOrder);
            }

            private readonly StringBuilder headOrder;

            private readonly Element root;

            private readonly StringBuilder tailOrder;
        }

        [NUnit.Framework.Test]
        public virtual void ReplacingTraversalRootInHeadStaysWithinReplacementSubtree() {
            Document doc = Org.Jsoup.Jsoup.ParseBodyFragment("<div><span>x</span></div><p>y</p>");
            Element root = doc.ExpectFirst("div");
            StringBuilder headOrder = new StringBuilder();
            StringBuilder tailOrder = new StringBuilder();
            NodeTraversor.Traverse(new _NodeVisitor_430(headOrder, root, tailOrder), root);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("div;span;x;", headOrder.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("x;span;section;", tailOrder.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<section><span>x</span></section><p>y</p>", TextUtil.StripNewlines
                (doc.Body().Html()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        private sealed class _NodeVisitor_430 : NodeVisitor {
            public _NodeVisitor_430(StringBuilder headOrder, Element root, StringBuilder tailOrder) {
                this.headOrder = headOrder;
                this.root = root;
                this.tailOrder = tailOrder;
            }

            public override void Head(Node node, int depth) {
                NodeIteratorTest.TrackSeen(node, headOrder);
                if (node == root) {
                    Element replacement = new Element("section").InsertChildren(0, node.ChildNodes());
                    node.ReplaceWith(replacement);
                }
            }

            public override void Tail(Node node, int depth) {
                NodeIteratorTest.TrackSeen(node, tailOrder);
            }

            private readonly StringBuilder headOrder;

            private readonly Element root;

            private readonly StringBuilder tailOrder;
        }

        [NUnit.Framework.Test]
        public virtual void UnwrappingTraversalRootInHeadVisitsExposedTopLevelNodesUntilOriginalBoundary() {
            Document doc = Org.Jsoup.Jsoup.ParseBodyFragment("<div><b>x</b><i>y</i></div><p>z</p>");
            Element root = doc.ExpectFirst("div");
            StringBuilder headOrder = new StringBuilder();
            StringBuilder tailOrder = new StringBuilder();
            NodeTraversor.Traverse(new _NodeVisitor_456(headOrder, root, tailOrder), root);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("div;x;i;y;", headOrder.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("x;b;y;i;", tailOrder.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<b>x</b><i>y</i><p>z</p>", TextUtil.StripNewlines(doc.
                Body().Html()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        private sealed class _NodeVisitor_456 : NodeVisitor {
            public _NodeVisitor_456(StringBuilder headOrder, Element root, StringBuilder tailOrder) {
                this.headOrder = headOrder;
                this.root = root;
                this.tailOrder = tailOrder;
            }

            public override void Head(Node node, int depth) {
                NodeIteratorTest.TrackSeen(node, headOrder);
                if (node == root) {
                    node.Unwrap();
                }
            }

            public override void Tail(Node node, int depth) {
                NodeIteratorTest.TrackSeen(node, tailOrder);
            }

            private readonly StringBuilder headOrder;

            private readonly Element root;

            private readonly StringBuilder tailOrder;
        }

        [NUnit.Framework.Test]
        public virtual void UnwrapInHeadContinuesFromExposedChildren() {
            Document doc = Org.Jsoup.Jsoup.ParseBodyFragment("<div><span><b>x</b><i>y</i></span><u>z</u></div>");
            Element root = doc.ExpectFirst("div");
            StringBuilder headOrder = new StringBuilder();
            StringBuilder tailOrder = new StringBuilder();
            NodeTraversor.Traverse(new _NodeVisitor_480(headOrder, tailOrder), root);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("div;span;x;i;y;u;z;", headOrder.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("x;b;y;i;z;u;div;", tailOrder.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div><b>x</b><i>y</i><u>z</u></div>", TextUtil.StripNewlines
                (doc.Body().Html()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        private sealed class _NodeVisitor_480 : NodeVisitor {
            public _NodeVisitor_480(StringBuilder headOrder, StringBuilder tailOrder) {
                this.headOrder = headOrder;
                this.tailOrder = tailOrder;
            }

            public override void Head(Node node, int depth) {
                NodeIteratorTest.TrackSeen(node, headOrder);
                if (node is Element && node.NameIs("span")) {
                    node.Unwrap();
                }
            }

            public override void Tail(Node node, int depth) {
                NodeIteratorTest.TrackSeen(node, tailOrder);
            }

            private readonly StringBuilder headOrder;

            private readonly StringBuilder tailOrder;
        }

        [NUnit.Framework.Test]
        public virtual void RemovingCurrentAndOriginalNextInHeadTailsParent() {
            Document doc = Org.Jsoup.Jsoup.ParseBodyFragment("<div>a<em>Two</em></div>");
            Element root = doc.ExpectFirst("div");
            StringBuilder headOrder = new StringBuilder();
            StringBuilder tailOrder = new StringBuilder();
            NodeTraversor.Traverse(new _NodeVisitor_504(headOrder, tailOrder), root);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("div;a;", headOrder.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("div;", tailOrder.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div></div>", TextUtil.StripNewlines(doc.Body().Html()
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        private sealed class _NodeVisitor_504 : NodeVisitor {
            public _NodeVisitor_504(StringBuilder headOrder, StringBuilder tailOrder) {
                this.headOrder = headOrder;
                this.tailOrder = tailOrder;
            }

            public override void Head(Node node, int depth) {
                NodeIteratorTest.TrackSeen(node, headOrder);
                if (node is TextNode && ((TextNode)node).Text().Equals("a")) {
                    node.NextSibling().Remove();
                    node.Remove();
                }
            }

            public override void Tail(Node node, int depth) {
                NodeIteratorTest.TrackSeen(node, tailOrder);
            }

            private readonly StringBuilder headOrder;

            private readonly StringBuilder tailOrder;
        }

        [NUnit.Framework.Test]
        public virtual void BeforeAfterRemoveInHeadTailsCurrentSlotAndHeadsFutureSiblings() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One</p>a<em>Two</em></div>");
            StringBuilder headOrder = new StringBuilder();
            StringBuilder tailOrder = new StringBuilder();
            NodeTraversor.Traverse(new _NodeVisitor_529(headOrder, tailOrder), doc);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("#root;html;head;body;div;p;One;a;c;em;Two;", headOrder
                .ToString(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("head;One;p;b;c;Two;em;div;body;html;#root;", tailOrder
                .ToString(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div><p>One</p>bc<em>Two</em></div>", TextUtil.StripNewlines
                (doc.Body().Html()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        private sealed class _NodeVisitor_529 : NodeVisitor {
            public _NodeVisitor_529(StringBuilder headOrder, StringBuilder tailOrder) {
                this.headOrder = headOrder;
                this.tailOrder = tailOrder;
            }

            public override void Head(Node node, int depth) {
                NodeIteratorTest.TrackSeen(node, headOrder);
                if (node is TextNode && ((TextNode)node).Text().Equals("a")) {
                    node.Before(new TextNode("b"));
                    node.After(new TextNode("c"));
                    node.Remove();
                }
            }

            public override void Tail(Node node, int depth) {
                NodeIteratorTest.TrackSeen(node, tailOrder);
            }

            private readonly StringBuilder headOrder;

            private readonly StringBuilder tailOrder;
        }

        [NUnit.Framework.Test]
        public virtual void ElementFunctionalTraverse() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>1<p>2<p>3");
            Element body = doc.Body();
            SharpenRuntime.JavaAtomicInteger seenCount = new SharpenRuntime.JavaAtomicInteger();
            SharpenRuntime.JavaAtomicInteger deepest = new SharpenRuntime.JavaAtomicInteger();
            body.Traverse(new _LambdaAdapter21754((node, depth) => {
                seenCount.IncrementAndGet();
                if (depth > deepest.Get()) {
                    deepest.Set(depth);
                }
            }
            ));
            NUnit.Framework.Assert.AreEqual(8, seenCount.Get());
            // body and contents
            NUnit.Framework.Assert.AreEqual(3, deepest.Get());
        }

        private sealed class _LambdaAdapter21754 : NodeVisitor {
            private System.Action<Node, int> callback;

            public _LambdaAdapter21754(System.Action<Node, int> callback) {
                this.callback = callback;
            }

            public override void Head(Node arg0, int arg1) {
                callback(arg0, arg1);
            }
        }

        [NUnit.Framework.Test]
        public virtual void SeesDocRoot() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One");
            SharpenRuntime.JavaAtomicBoolean seen = new SharpenRuntime.JavaAtomicBoolean(false);
            doc.Traverse(new _LambdaAdapter22149((node, depth) => {
                if (node.Equals(doc)) {
                    seen.Set(true);
                }
            }
            ));
            NUnit.Framework.Assert.IsTrue(seen.Get());
        }

        private sealed class _LambdaAdapter22149 : NodeVisitor {
            private System.Action<Node, int> callback;

            public _LambdaAdapter22149(System.Action<Node, int> callback) {
                this.callback = callback;
            }

            public override void Head(Node arg0, int arg1) {
                callback(arg0, arg1);
            }
        }

        [NUnit.Framework.TestCaseSource(nameof(DoesntVisitAgainAfterRemovingArguments))]
        public virtual void DoesntVisitAgainAfterRemoving(String removeTag) {
            // https://github.com/jhy/jsoup/issues/2355
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1><div><em>first</em><b>last</b></div></div>");
            HashSet<Node> visited = new HashSet<Node>();
            NodeTraversor.Traverse(new _LambdaAdapter22631((node, depth) => {
                if (!SharpenRuntime.JavaSet.Add(visited, node)) {
                    SharpenRuntime.Testing.JavaAssertions.Fail<Object>(SharpenRuntime.JavaString.Format("node '%s' is being visited for the second time"
                        , node), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
                }
                if (removeTag.Equals(node.NodeName())) {
                    node.Remove();
                }
            }
            ), doc);
        }

        private static readonly object[] DoesntVisitAgainAfterRemovingArguments = new object[] { "em", "b" };

        private sealed class _LambdaAdapter22631 : NodeVisitor {
            private System.Action<Node, int> callback;

            public _LambdaAdapter22631(System.Action<Node, int> callback) {
                this.callback = callback;
            }

            public override void Head(Node arg0, int arg1) {
                callback(arg0, arg1);
            }
        }

        [NUnit.Framework.Test]
        public virtual void TraversesOnceInOrderAfterRemove() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>Text <em>emphasized</em> and <b>bold</b></p></div>");
            StringBuilder headOrder = new StringBuilder();
            StringBuilder tailOrder = new StringBuilder();
            NodeTraversor.Traverse(new _NodeVisitor_595(headOrder, tailOrder), 
                        // remove the b, causes a cascade of last childs, don't miss any
                        doc);
            // check
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("#root;html;head;body;div;p;Text ;em;emphasized; and ;b;"
                , headOrder.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("head;Text ;emphasized;em; and ;p;div;body;html;#root;"
                , tailOrder.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        private sealed class _NodeVisitor_595 : NodeVisitor {
            public _NodeVisitor_595(StringBuilder headOrder, StringBuilder tailOrder) {
                this.headOrder = headOrder;
                this.tailOrder = tailOrder;
            }

            public override void Head(Node node, int depth) {
                NodeIteratorTest.TrackSeen(node, headOrder);
                if ("b".Equals(node.NodeName())) {
                    node.Remove();
                }
            }

            public override void Tail(Node node, int depth) {
                NodeIteratorTest.TrackSeen(node, tailOrder);
            }

            private readonly StringBuilder headOrder;

            private readonly StringBuilder tailOrder;
        }
    }
}
