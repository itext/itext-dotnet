/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using Org.Jsoup.Nodes;

namespace Org.Jsoup.Select {
    [NUnit.Framework.Category("UnitTest")]
    public class EvaluatorTest {
        [NUnit.Framework.Test]
        public virtual void TestTagToString() {
            Evaluator.Tag evaluator = new Evaluator.Tag("div");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("div", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestTagStartsWithToString() {
            Evaluator.TagStartsWith evaluator = new Evaluator.TagStartsWith("ns");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("ns|*", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestTagEndsWithToString() {
            Evaluator.TagEndsWith evaluator = new Evaluator.TagEndsWith("div");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("*|div", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestAttributeToString() {
            Evaluator.Attribute evaluator = new Evaluator.Attribute("example");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("[example]", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestAttributeStartingToString() {
            Evaluator.AttributeStarting evaluator = new Evaluator.AttributeStarting("example");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("[^example]", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestAttributeWithValueToString() {
            Evaluator.AttributeWithValue evaluator = new Evaluator.AttributeWithValue("example", "value");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("[example=value]", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestAttributeWithValueNotToString() {
            Evaluator.AttributeWithValueNot evaluator = new Evaluator.AttributeWithValueNot("example", "value");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("[example!=value]", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestAttributeWithValueStartingToString() {
            Evaluator.AttributeWithValueStarting evaluator = new Evaluator.AttributeWithValueStarting("example", "value"
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("[example^=value]", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestAttributeWithValueEndingToString() {
            Evaluator.AttributeWithValueEnding evaluator = new Evaluator.AttributeWithValueEnding("example", "value");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("[example$=value]", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestAttributeWithValueContainingToString() {
            Evaluator.AttributeWithValueContaining evaluator = new Evaluator.AttributeWithValueContaining("example", "value"
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("[example*=value]", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestAttributeWithValueMatchingToString() {
            System.Text.RegularExpressions.Regex pattern = iText.Sharpen.Runtime.Regex.StringUtil.RegexCompile("value"
                );
            Evaluator.AttributeWithValueMatching evaluator = new Evaluator.AttributeWithValueMatching("example", pattern
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("[example~=value]", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestIdToString() {
            Evaluator.Id evaluator = new Evaluator.Id("exampleId");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#exampleId", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestClassToString() {
            Evaluator.Class evaluator = new Evaluator.Class("exampleClass");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(".exampleClass", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestAllElementsToString() {
            Evaluator.AllElements evaluator = new Evaluator.AllElements();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("*", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestIndexLessThanToString() {
            Evaluator.IndexLessThan evaluator = new Evaluator.IndexLessThan(5);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":lt(5)", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestIndexGreaterThanToString() {
            Evaluator.IndexGreaterThan evaluator = new Evaluator.IndexGreaterThan(5);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":gt(5)", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestIndexEqualsToString() {
            Evaluator.IndexEquals evaluator = new Evaluator.IndexEquals(5);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":eq(5)", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestIsLastChildToString() {
            Evaluator.IsLastChild evaluator = new Evaluator.IsLastChild();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":last-child", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestIsFirstOfTypeToString() {
            Evaluator.IsFirstOfType evaluator = new Evaluator.IsFirstOfType();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":first-of-type", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestIsLastOfTypeToString() {
            Evaluator.IsLastOfType evaluator = new Evaluator.IsLastOfType();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":last-of-type", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestIsNthChildToStringVariants() {
            Evaluator.IsNthChild evaluator1 = new Evaluator.IsNthChild(0, 3);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":nth-child(3)", evaluator1.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Evaluator.IsNthChild evaluator2 = new Evaluator.IsNthChild(2, 0);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":nth-child(2n)", evaluator2.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Evaluator.IsNthChild evaluator3 = new Evaluator.IsNthChild(2, 3);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":nth-child(2n+3)", evaluator3.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestIsNthChildToString() {
            Evaluator.IsNthChild evaluator = new Evaluator.IsNthChild(2, 3);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":nth-child(2n+3)", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestIsNthLastChildToString() {
            Evaluator.IsNthLastChild evaluator = new Evaluator.IsNthLastChild(2, 3);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":nth-last-child(2n+3)", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestIsNthOfTypeToString() {
            Evaluator.IsNthOfType evaluator = new Evaluator.IsNthOfType(2, 3);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":nth-of-type(2n+3)", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestIsNthLastOfTypeToString() {
            Evaluator.IsNthLastOfType evaluator = new Evaluator.IsNthLastOfType(2, 3);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":nth-last-of-type(2n+3)", evaluator.ToString(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestIsFirstChildToString() {
            Evaluator.IsFirstChild evaluator = new Evaluator.IsFirstChild();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":first-child", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestIsRootToString() {
            Evaluator.IsRoot evaluator = new Evaluator.IsRoot();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":root", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestIsOnlyChildToString() {
            Evaluator.IsOnlyChild evaluator = new Evaluator.IsOnlyChild();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":only-child", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestIsOnlyOfTypeToString() {
            Evaluator.IsOnlyOfType evaluator = new Evaluator.IsOnlyOfType();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":only-of-type", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestIsEmptyToString() {
            Evaluator.IsEmpty evaluator = new Evaluator.IsEmpty();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":empty", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestContainsTextToString() {
            Evaluator.ContainsText evaluator = new Evaluator.ContainsText("example");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":contains(example)", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestContainsWholeTextToString() {
            Evaluator.ContainsWholeText evaluator = new Evaluator.ContainsWholeText("example");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":containsWholeText(example)", evaluator.ToString
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestContainsWholeOwnTextToString() {
            Evaluator.ContainsWholeOwnText evaluator = new Evaluator.ContainsWholeOwnText("example");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":containsWholeOwnText(example)", evaluator.ToString
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestContainsDataToString() {
            Evaluator.ContainsData evaluator = new Evaluator.ContainsData("example");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":containsData(example)", evaluator.ToString(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestContainsOwnTextToString() {
            Evaluator.ContainsOwnText evaluator = new Evaluator.ContainsOwnText("example");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":containsOwn(example)", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestMatchesToString() {
            System.Text.RegularExpressions.Regex pattern = iText.Sharpen.Runtime.Regex.StringUtil.RegexCompile("example"
                );
            Evaluator.Matches evaluator = new Evaluator.Matches(pattern);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":matches(example)", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestMatchesOwnToString() {
            System.Text.RegularExpressions.Regex pattern = iText.Sharpen.Runtime.Regex.StringUtil.RegexCompile("example"
                );
            Evaluator.MatchesOwn evaluator = new Evaluator.MatchesOwn(pattern);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":matchesOwn(example)", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestMatchesWholeTextToString() {
            System.Text.RegularExpressions.Regex pattern = iText.Sharpen.Runtime.Regex.StringUtil.RegexCompile("example"
                );
            Evaluator.MatchesWholeText evaluator = new Evaluator.MatchesWholeText(pattern);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":matchesWholeText(example)", evaluator.ToString
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestMatchesWholeOwnTextToString() {
            System.Text.RegularExpressions.Regex pattern = iText.Sharpen.Runtime.Regex.StringUtil.RegexCompile("example"
                );
            Evaluator.MatchesWholeOwnText evaluator = new Evaluator.MatchesWholeOwnText(pattern);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":matchesWholeOwnText(example)", evaluator.ToString
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestMatchesToStringRegex() {
            Org.Jsoup.Helper.Regex pattern = Org.Jsoup.Helper.Regex.Compile("example");
            Evaluator.Matches evaluator = new Evaluator.Matches(pattern);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":matches(example)", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestMatchesOwnToStringRegex() {
            Org.Jsoup.Helper.Regex pattern = Org.Jsoup.Helper.Regex.Compile("example");
            Evaluator.MatchesOwn evaluator = new Evaluator.MatchesOwn(pattern);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":matchesOwn(example)", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestMatchesWholeTextToStringRegex() {
            Org.Jsoup.Helper.Regex pattern = Org.Jsoup.Helper.Regex.Compile("example");
            Evaluator.MatchesWholeText evaluator = new Evaluator.MatchesWholeText(pattern);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":matchesWholeText(example)", evaluator.ToString
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestMatchesWholeOwnTextToStringRegex() {
            Org.Jsoup.Helper.Regex pattern = Org.Jsoup.Helper.Regex.Compile("example");
            Evaluator.MatchesWholeOwnText evaluator = new Evaluator.MatchesWholeOwnText(pattern);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":matchesWholeOwnText(example)", evaluator.ToString
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestMatchTextToString() {
            // Exercises deprecated :matchText compatibility until removal.
            Evaluator.MatchText evaluator = new Evaluator.MatchText();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(":matchText", evaluator.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NthPosition() {
            Element orphan = new Element("div");
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One<p>Two<p>Three<p>Four</p><h1>Five</h1></div>");
            Element div = doc.ExpectFirst("div");
            Elements ps = doc.Select("p");
            Element h1 = doc.ExpectFirst("h1");
            Evaluator.CssNthEvaluator lastchild = new Evaluator.IsNthLastChild(1, 0);
            NUnit.Framework.Assert.AreEqual(0, lastchild.CalculatePosition(orphan, orphan));
            NUnit.Framework.Assert.AreEqual(2, lastchild.CalculatePosition(div, ps[3]));
            Evaluator.IsNthOfType nthType = new Evaluator.IsNthOfType(1, 0);
            NUnit.Framework.Assert.AreEqual(0, nthType.CalculatePosition(orphan, orphan));
            NUnit.Framework.Assert.AreEqual(1, nthType.CalculatePosition(div, ps[0]));
            NUnit.Framework.Assert.AreEqual(2, nthType.CalculatePosition(div, ps[1]));
            NUnit.Framework.Assert.AreEqual(1, nthType.CalculatePosition(div, h1));
            Evaluator.IsNthLastOfType nthLastType = new Evaluator.IsNthLastOfType(1, 0);
            NUnit.Framework.Assert.AreEqual(0, nthLastType.CalculatePosition(orphan, orphan));
            NUnit.Framework.Assert.AreEqual(4, nthLastType.CalculatePosition(div, ps[0]));
            NUnit.Framework.Assert.AreEqual(3, nthLastType.CalculatePosition(div, ps[1]));
            NUnit.Framework.Assert.AreEqual(1, nthLastType.CalculatePosition(div, h1));
        }
    }
}
