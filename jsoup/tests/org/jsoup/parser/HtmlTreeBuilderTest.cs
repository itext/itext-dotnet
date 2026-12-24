/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using Org.Jsoup.Nodes;

namespace Org.Jsoup.Parser {
    [NUnit.Framework.Category("UnitTest")]
    public class HtmlTreeBuilderTest {
        [NUnit.Framework.Test]
        public virtual void EnsureSearchArraysAreSorted() {
            IList<Object[]> treeBuilderArrays = HtmlTreeBuilderStateTest.FindConstantArrays(typeof(HtmlTreeBuilder));
            HtmlTreeBuilderStateTest.EnsureSorted(treeBuilderArrays);
            NUnit.Framework.Assert.AreEqual(3, treeBuilderArrays.Count);
            IList<Object[]> tagOptionArrays = HtmlTreeBuilderStateTest.FindConstantArrays(typeof(HtmlTagOptions));
            HtmlTreeBuilderStateTest.EnsureSorted(tagOptionArrays);
            NUnit.Framework.Assert.AreEqual(10, tagOptionArrays.Count);
        }

        [NUnit.Framework.Test]
        public virtual void ScopeSearchesMatchSpecBoundaries() {
            ParseSettings settings = ParseSettings.htmlDefault;
            NUnit.Framework.Assert.IsTrue(Org.Jsoup.Parser.Tag.ValueOf("select", Org.Jsoup.Parser.Parser.NamespaceHtml
                , settings).HasParserOption(HtmlTagOptions.Scope));
            NUnit.Framework.Assert.IsTrue(Org.Jsoup.Parser.Tag.ValueOf("template", Org.Jsoup.Parser.Parser.NamespaceHtml
                , settings).HasParserOption(HtmlTagOptions.TableScope));
        }

        [NUnit.Framework.Test]
        public virtual void Nonnull() {
            NUnit.Framework.Assert.Catch<ArgumentException>(() => {
                HtmlTreeBuilder treeBuilder = new HtmlTreeBuilder();
                treeBuilder.Parse(null, null, null);
            }
            );
        }

        // not sure how to test that these visual warnings actually appear! - test below checks for method annotation
        // I'm not convinced that this lambda is easier to read than the old Junit 4 @Test(expected=IEA.class)...
        [NUnit.Framework.Test]
        public virtual void IsSpecial() {
            ParseSettings settings = ParseSettings.htmlDefault;
            Element htmlEl = new Element(Org.Jsoup.Parser.Tag.ValueOf("div", Org.Jsoup.Parser.Parser.NamespaceHtml, settings
                ), "");
            NUnit.Framework.Assert.IsTrue(HtmlTreeBuilder.IsSpecial(htmlEl));
            Element notHtml = new Element(Org.Jsoup.Parser.Tag.ValueOf("not-html", Org.Jsoup.Parser.Parser.NamespaceHtml
                , settings), "");
            NUnit.Framework.Assert.IsFalse(HtmlTreeBuilder.IsSpecial(notHtml));
            Element mathEl = new Element(Org.Jsoup.Parser.Tag.ValueOf("mi", Org.Jsoup.Parser.Parser.NamespaceMathml, settings
                ), "");
            NUnit.Framework.Assert.IsTrue(HtmlTreeBuilder.IsSpecial(mathEl));
            Element notMathEl = new Element(Org.Jsoup.Parser.Tag.ValueOf("not-math", Org.Jsoup.Parser.Parser.NamespaceMathml
                , settings), "");
            NUnit.Framework.Assert.IsFalse(HtmlTreeBuilder.IsSpecial(notMathEl));
            Element svgEl = new Element(Org.Jsoup.Parser.Tag.ValueOf("title", Org.Jsoup.Parser.Parser.NamespaceSvg, settings
                ), "");
            NUnit.Framework.Assert.IsTrue(HtmlTreeBuilder.IsSpecial(svgEl));
            Element svgForeignObject = Org.Jsoup.Jsoup.Parse("<svg><foreignObject></foreignObject></svg>").ExpectFirst
                ("foreignObject");
            NUnit.Framework.Assert.IsTrue(HtmlTreeBuilder.IsSpecial(svgForeignObject));
            Element notSvgEl = new Element(Org.Jsoup.Parser.Tag.ValueOf("not-svg", Org.Jsoup.Parser.Parser.NamespaceSvg
                , settings), "");
            NUnit.Framework.Assert.IsFalse(HtmlTreeBuilder.IsSpecial(notSvgEl));
        }

        [NUnit.Framework.Test]
        public virtual void ParserOptionsTrackTagMutation() {
            Org.Jsoup.Parser.Tag tag = new Org.Jsoup.Parser.Tag("not-html", Org.Jsoup.Parser.Parser.NamespaceHtml);
            Element el = new Element(tag, "");
            NUnit.Framework.Assert.IsFalse(HtmlTreeBuilder.IsSpecial(el));
            Org.Jsoup.Parser.Tag direct = new Org.Jsoup.Parser.Tag("div", Org.Jsoup.Parser.Parser.NamespaceHtml);
            NUnit.Framework.Assert.IsTrue(HtmlTreeBuilder.IsSpecial(new Element(direct, "")));
            tag.Name("div");
            NUnit.Framework.Assert.IsTrue(HtmlTreeBuilder.IsSpecial(el));
            tag.Namespace(Org.Jsoup.Parser.Parser.NamespaceMathml);
            NUnit.Framework.Assert.IsFalse(HtmlTreeBuilder.IsSpecial(el));
            tag.Name("mi");
            NUnit.Framework.Assert.IsTrue(HtmlTreeBuilder.IsSpecial(el));
        }

        [NUnit.Framework.Test]
        public virtual void ParserOptionsAreNamespaceAware() {
            Org.Jsoup.Parser.Tag htmlOption = Org.Jsoup.Parser.Tag.ValueOf("option", Org.Jsoup.Parser.Parser.NamespaceHtml
                , ParseSettings.htmlDefault);
            NUnit.Framework.Assert.IsTrue(htmlOption.HasParserOption(HtmlTagOptions.ImpliedEnd));
            NUnit.Framework.Assert.IsTrue(htmlOption.HasParserOption(HtmlTagOptions.SelectScopeMember));
            Org.Jsoup.Parser.Tag svgOption = Org.Jsoup.Parser.Tag.ValueOf("option", Org.Jsoup.Parser.Parser.NamespaceSvg
                , ParseSettings.htmlDefault);
            NUnit.Framework.Assert.IsFalse(svgOption.HasParserOption(HtmlTagOptions.ImpliedEnd));
            NUnit.Framework.Assert.IsFalse(svgOption.HasParserOption(HtmlTagOptions.SelectScopeMember));
        }

        [NUnit.Framework.Test]
        public virtual void ImpliedEndTagsOnlyPopHtmlElements() {
            // same-named foreign elements do not participate in HTML's implied end tag rules
            HtmlTreeBuilder treeBuilder = new HtmlTreeBuilder();
            foreach (String @namespace in new String[] { Org.Jsoup.Parser.Parser.NamespaceSvg, Org.Jsoup.Parser.Parser
                .NamespaceMathml }) {
                Element foreignOption = new Element(new Org.Jsoup.Parser.Tag("option", @namespace), "");
                Element htmlOption = new Element(new Org.Jsoup.Parser.Tag("option", Org.Jsoup.Parser.Parser.NamespaceHtml)
                    , "");
                iText.Sharpen.Runtime.JavaList.Add(treeBuilder.stack, foreignOption);
                iText.Sharpen.Runtime.JavaList.Add(treeBuilder.stack, htmlOption);
                treeBuilder.GenerateImpliedEndTags("p");
                NUnit.Framework.Assert.AreEqual(1, treeBuilder.stack.Count, @namespace);
                NUnit.Framework.Assert.AreSame(foreignOption, treeBuilder.CurrentElement(), @namespace);
                treeBuilder.stack.Clear();
            }
        }

        [NUnit.Framework.Test]
        public virtual void CustomRcdataTag() {
            String inner = "Blah\nblah\n<foo>Foo</foo>\n&quot;";
            String innerText = "Blah\nblah\n<foo>Foo</foo>\n\"";
            String html = "<div><x>" + inner + "</x></div><div><x id=2></x></div>";
            TagSet custom = TagSet.Html();
            Org.Jsoup.Parser.Tag x = custom.ValueOf("x", Org.Jsoup.Parser.Parser.NamespaceHtml);
            x.Set(Org.Jsoup.Parser.Tag.RcData);
            Document doc = Org.Jsoup.Jsoup.Parse(html, Org.Jsoup.Parser.Parser.HtmlParser().TagSet(custom));
            Element xEl = doc.ExpectFirst("x");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(x, xEl.Tag(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(innerText, xEl.WholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // <foo> is text no el
            // fragment parse context
            Element x2 = doc.ExpectFirst("#2");
            x2.Html(inner);
            // <foo> will be text not el, via custom fragment context element
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(innerText, x2.WholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CustomDataTag() {
            String inner = "Blah\nblah\n<foo>Foo</foo>\n&quot;";
            // no character refs, will be as-is
            String html = "<div><x>" + inner + "</x></div><div><x id=2></x></div>";
            TagSet custom = TagSet.Html();
            Org.Jsoup.Parser.Tag x = custom.ValueOf("x", Org.Jsoup.Parser.Parser.NamespaceHtml);
            x.Set(Org.Jsoup.Parser.Tag.Data);
            Document doc = Org.Jsoup.Jsoup.Parse(html, Org.Jsoup.Parser.Parser.HtmlParser().TagSet(custom));
            Element xEl = doc.ExpectFirst("x");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(x, xEl.Tag(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(inner, xEl.Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // fragment parse context
            Element x2 = doc.ExpectFirst("#2");
            x2.Html(inner);
            // <foo> will be text not el, via custom fragment context element
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(inner, xEl.Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }
    }
}
