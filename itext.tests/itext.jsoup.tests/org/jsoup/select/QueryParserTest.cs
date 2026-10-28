/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using Org.Jsoup.Nodes;

namespace Org.Jsoup.Select {
    /// <summary>Tests for the Selector Query Parser.</summary>
    /// <author>Jonathan Hedley</author>
    public class QueryParserTest {
        [NUnit.Framework.Test]
        public virtual void TestConsumeSubQuery() {
            Document doc = Org.Jsoup.Jsoup.Parse("<html><head>h</head><body>" + "<li><strong>l1</strong></li>" + "<a><li><strong>l2</strong></li></a>"
                 + "<p><strong>yes</strong></p>" + "</body></html>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("l1 yes", doc.Body().Select(">p>strong,>li>strong").Text
                (), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            // selecting immediate from body
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("l1 yes", doc.Body().Select(" > p > strong , > li > strong"
                ).Text(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            // space variants
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("l2 yes", doc.Select("body>p>strong,body>*>li>strong").
                Text(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("l2 yes", doc.Select("body>*>li>strong,body>p>strong").
                Text(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("l2 yes", doc.Select("body>p>strong,body>*>li>strong").
                Text(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestImmediateParentRun() {
            String query = "div > p > bold.brass";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("(ImmediateParentRun (Tag 'div')(Tag 'p')(And (Tag 'bold')(Class '.brass')))"
                , EvaluatorDebug.Sexpr(query), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        /*
        <ImmediateParentRun css="div > p > bold.brass" cost="11">
        <Tag css="div" cost="1"></Tag>
        <Tag css="p" cost="1"></Tag>
        <And css="bold.brass" cost="7">
        <Tag css="bold" cost="1"></Tag>
        <Class css=".brass" cost="6"></Class>
        </And>
        </ImmediateParentRun>
        */
        [NUnit.Framework.Test]
        public virtual void TestOrGetsCorrectPrecedence() {
            // tests that a selector "a b, c d, e f" evals to (a AND b) OR (c AND d) OR (e AND f)"
            // top level or, three child ands
            String query = "a b, c d, e f";
            String parsed = EvaluatorDebug.Sexpr(query);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("(Or (And (Tag 'b')(Ancestor (Tag 'a')))(And (Tag 'd')(Ancestor (Tag 'c')))(And (Tag 'f')(Ancestor (Tag 'e'))))"
                , parsed, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        /*
        <Or css="a b, c d, e f" cost="9">
        <And css="a b" cost="3">
        <Tag css="b" cost="1"></Tag>
        <Parent css="a " cost="2">
        <Tag css="a" cost="1"></Tag>
        </Parent>
        </And>
        <And css="c d" cost="3">
        <Tag css="d" cost="1"></Tag>
        <Parent css="c " cost="2">
        <Tag css="c" cost="1"></Tag>
        </Parent>
        </And>
        <And css="e f" cost="3">
        <Tag css="f" cost="1"></Tag>
        <Parent css="e " cost="2">
        <Tag css="e" cost="1"></Tag>
        </Parent>
        </And>
        </Or>
        */
        [NUnit.Framework.Test]
        public virtual void TestParsesMultiCorrectly() {
            String query = ".foo.qux[attr=bar] > ol.bar, ol > li + li";
            String parsed = EvaluatorDebug.Sexpr(query);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("(Or (And (Tag 'li')(ImmediatePreviousSibling (ImmediateParentRun (Tag 'ol')(Tag 'li'))))(ImmediateParentRun (And (AttributeWithValue '[attr=bar]')(Class '.foo')(Class '.qux'))(And (Tag 'ol')(Class '.bar'))))"
                , parsed, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        /*
        <Or css=".foo.qux[attr=bar] > ol.bar, ol > li + li" cost="31">
        <And css="ol > li + li" cost="7">
        <Tag css="li" cost="1"></Tag>
        <ImmediatePreviousSibling css="ol > li + " cost="6">
        <ImmediateParentRun css="ol > li" cost="4">
        <Tag css="ol" cost="1"></Tag>
        <Tag css="li" cost="1"></Tag>
        </ImmediateParentRun>
        </ImmediatePreviousSibling>
        </And>
        <ImmediateParentRun css=".foo.qux[attr=bar] > ol.bar" cost="24">
        <And css=".foo.qux[attr=bar]" cost="15">
        <AttributeWithValue css="[attr=bar]" cost="3"></AttributeWithValue>
        <Class css=".foo" cost="6"></Class>
        <Class css=".qux" cost="6"></Class>
        </And>
        <And css="ol.bar" cost="7">
        <Tag css="ol" cost="1"></Tag>
        <Class css=".bar" cost="6"></Class>
        </And>
        </ImmediateParentRun>
        </Or>
        */
        [NUnit.Framework.Test]
        public virtual void IdDescenderClassOrder() {
            // https://github.com/jhy/jsoup/issues/2254
            // '#id .class' cost
            String query = "#id .class";
            String parsed = EvaluatorDebug.Sexpr(query);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("(And (Class '.class')(Ancestor (Id '#id')))", parsed, 
                failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        /*
        <And css="#id .class" cost="22">
        <Class css=".class" cost="6"></Class>
        <Ancestor css="#id " cost="16">
        <Id css="#id" cost="2"></Id>
        </Ancestor>
        </And>
        */
        [NUnit.Framework.Test]
        public virtual void ExceptionOnUncloseAttribute() {
            Selector.SelectorParseException exception = NUnit.Framework.Assert.Catch<Selector.SelectorParseException>(
                () => QueryParser.Parse("section > a[href=\"]"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Did not find balanced marker at 'href=\"]'", exception
                .Message, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestParsesSingleQuoteInContains() {
            Selector.SelectorParseException exception = NUnit.Framework.Assert.Catch<Selector.SelectorParseException>(
                () => QueryParser.Parse("p:contains(One \" One)"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Did not find balanced marker at 'One \" One)'", exception
                .Message, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ExceptOnEmptySelector() {
            Selector.SelectorParseException exception = NUnit.Framework.Assert.Catch<Selector.SelectorParseException>(
                () => QueryParser.Parse(""));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("String must not be empty", exception.Message, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ExceptOnNullSelector() {
            Selector.SelectorParseException exception = NUnit.Framework.Assert.Catch<Selector.SelectorParseException>(
                () => QueryParser.Parse(null));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("String must not be empty", exception.Message, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ExceptOnUnhandledEvaluator() {
            Selector.SelectorParseException exception = NUnit.Framework.Assert.Catch<Selector.SelectorParseException>(
                () => QueryParser.Parse("div / foo"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Could not parse query 'div / foo': unexpected token at '/ foo'"
                , exception.Message, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void OkOnSpacesForeAndAft() {
            Evaluator parse = QueryParser.Parse(" span div  ");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("span div", parse.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void StructuralEvaluatorsToString() {
            String q = "a:not(:has(span.foo)) b d > e + f ~ g";
            Evaluator parse = QueryParser.Parse(q);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(q, parse.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            String parsed = EvaluatorDebug.Sexpr(q);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("(And (Tag 'g')(PreviousSibling (And (Tag 'f')(ImmediatePreviousSibling (ImmediateParentRun (And (Tag 'd')(Ancestor (And (Tag 'b')(Ancestor (And (Tag 'a')(Not (Has (And (Tag 'span')(Class '.foo')))))))))(Tag 'e'))))))"
                , parsed, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ParsesOrAfterAttribute() {
            // https://github.com/jhy/jsoup/issues/2073
            String q = "#parent [class*=child], .some-other-selector .nested";
            String parsed = EvaluatorDebug.Sexpr(q);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("(Or (And (AttributeWithValueContaining '[class*=child]')(Ancestor (Id '#parent')))(And (Class '.nested')(Ancestor (Class '.some-other-selector'))))"
                , parsed, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("(Or (Class '.some-other-selector')(And (AttributeWithValueContaining '[class*=child]')(Ancestor (Id '#parent'))))"
                , EvaluatorDebug.Sexpr("#parent [class*=child], .some-other-selector"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("(Or (And (Id '#el')(AttributeWithValueContaining '[class*=child]'))(Class '.some-other-selector'))"
                , EvaluatorDebug.Sexpr("#el[class*=child], .some-other-selector"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("(Or (And (AttributeWithValueContaining '[class*=child]')(Ancestor (Id '#parent')))(And (Class '.nested')(Ancestor (Class '.some-other-selector'))))"
                , EvaluatorDebug.Sexpr("#parent [class*=child], .some-other-selector .nested"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ParsesEscapedSubqueries() {
            String html = "<div class='-4a'>One</div> <div id='-4a'>Two</div>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            String classQ = "div.-\\34 a";
            Element div1 = doc.ExpectFirst(classQ);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One", div1.WholeText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            String idQ = "#-\\34 a";
            Element div2 = doc.ExpectFirst(idQ);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Two", div2.WholeText(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            String genClassQ = "html > body > div.-\\34 a";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(genClassQ, div1.CssSelector(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertSame(div1, doc.ExpectFirst(genClassQ), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            String deepIdQ = "html > body > #-\\34 a";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(idQ, div2.CssSelector(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertSame(div2, doc.ExpectFirst(deepIdQ), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("(ImmediateParentRun (Tag 'html')(Tag 'body')(And (Tag 'div')(Class '.-4a')))"
                , EvaluatorDebug.Sexpr(genClassQ), failure => new NUnit.Framework.AssertionException(failure.Message, 
                failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("(ImmediateParentRun (Tag 'html')(Tag 'body')(Id '#-4a'))"
                , EvaluatorDebug.Sexpr(deepIdQ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TrailingParens() {
            Selector.SelectorParseException exception = NUnit.Framework.Assert.Catch<Selector.SelectorParseException>(
                () => QueryParser.Parse("div:has(p))"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Could not parse query 'div:has(p))': unexpected token at ')'"
                , exception.Message, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void ConsecutiveCombinators() {
            Selector.SelectorParseException exception1 = NUnit.Framework.Assert.Catch<Selector.SelectorParseException>
                (() => QueryParser.Parse("div>>p"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Could not parse query 'div>>p': unexpected token at '>p'"
                , exception1.Message, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            Selector.SelectorParseException exception2 = NUnit.Framework.Assert.Catch<Selector.SelectorParseException>
                (() => QueryParser.Parse("+ + div"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Could not parse query '+ + div': unexpected token at '+ div'"
                , exception2.Message, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void HasNodeSelector() {
            String q = "p:has(::comment:contains(some text))";
            Evaluator e = QueryParser.Parse(q);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("(And (Tag 'p')(Has (And (InstanceType '::comment')(ContainsValue ':contains(some text)'))))"
                , EvaluatorDebug.Sexpr(e), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(q, e.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }
    }
}
