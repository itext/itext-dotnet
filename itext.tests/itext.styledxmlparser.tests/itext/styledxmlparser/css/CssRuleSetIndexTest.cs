/*
This file is part of the iText (R) project.
Copyright (c) 1998-2026 Apryse Group NV
Authors: Apryse Software.

This program is offered under a commercial and under the AGPL license.
For commercial licensing, contact us at https://itextpdf.com/sales.  For AGPL licensing, see below.

AGPL licensing:
This program is free software: you can redistribute it and/or modify
it under the terms of the GNU Affero General Public License as published by
the Free Software Foundation, either version 3 of the License, or
(at your option) any later version.

This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU Affero General Public License for more details.

You should have received a copy of the GNU Affero General Public License
along with this program.  If not, see <https://www.gnu.org/licenses/>.
*/
using System;
using System.Collections.Generic;
using iText.Commons.Internal.Runtime;
using iText.Commons.Utils;
using iText.StyledXmlParser;
using iText.StyledXmlParser.Css.Media;
using iText.StyledXmlParser.Css.Parse;
using iText.StyledXmlParser.Css.Pseudo;
using iText.StyledXmlParser.Css.Selector;
using iText.StyledXmlParser.Node;
using iText.StyledXmlParser.Node.Impl.Jsoup;
using iText.Test;

namespace iText.StyledXmlParser.Css {
    [NUnit.Framework.Category("UnitTest")]
    public class CssRuleSetIndexTest : ExtendedITextTest {
        private static readonly String[] PSEUDO_ELEMENTS = new String[] { "before", "after", "placeholder" };

        private const String HTML = "<html><head><title>t</title></head><body class='body'>" + "<div id='main' class='container  wide'>"
             + "<p class='a a b' title='x'>one<span class='c'>two</span></p>" + "<p id='second' class='b'><a href='#'>link</a><em>emph</em></p>"
             + "<ul><li class='item'>1</li><li class='item active'>2</li><li>3</li></ul>" + "<ol lang='en-US'><li data-state='open' data-n='12'>a</li><li data-state='closed open' data-n='21'>b</li>"
             + "<li data-state='' title=''>c</li><li DATA-STATE='Open'>d</li></ol>" + "</div>" + "<div class='CONTAINER'><P>upper</P><input type='text' disabled/><input/></div>"
             + "<section><article><h1 id='Main'>h</h1></article></section>" + "</body></html>";

        private const String CSS = "* { color: black }" + "p { margin: 1px }" + "P { margin: 2px }" + ".a { color: red }"
             + "[title] { color: green }" + ".b.a { color: blue }" + "#main { padding: 1px }" + "div#main.container { padding: 2px }"
             + "#Main { padding: 3px }" + ".container p > span.c { color: navy }" + "ul li + li { color: olive }" 
            + "li ~ li.active { color: teal }" + "#main .item:first-child { color: lime }" + ".item:not(.active) { color: aqua }"
             + "li:nth-child(2n+1) { color: gray }" + ":is(.a, em) { color: maroon }" + "div:has(> p.b) { color: silver }"
             + "input[type='text'] { width: 10px }" + "input:disabled { width: 20px }" + "p::before { content: 'b' }"
             + ".a::after { content: 'a' }" + "#main p.b::before { content: 'c' }" + "::placeholder { color: gray }"
             + "*::before { content: 'all' }" + ":root { color: white }" + "html > body.body { margin: 0 }" + "a { color: purple }"
             + "[data-state] { color: red }" + "[data-state='open'] { color: green }" + "[data-state=\"closed open\"] { color: blue }"
             + "[data-state=''] { color: navy }" + "[data-state='Open'] { color: olive }" + "[DATA-STATE] { color: teal }"
             + "[data-state~='open'] { color: lime }" + "[data-n^='1'] { color: aqua }" + "[data-n$='1'] { color: gray }"
             + "[data-n*='2'] { color: maroon }" + "[data-n^=''] { color: silver }" + "[lang|='en'] { color: white }"
             + "a[href] { color: yellow }" + "li[data-state='open'] { color: pink }" + "[title=''] { color: brown }"
             + "[type='text'][disabled] { width: 30px }" + "[data-state='open'].item { color: crimson }" + "ol > [data-n] + [data-n] { color: coral }"
             + "@media print { [data-state='closed open'] { color: gold } }" + "@media print { .a { color: yellow } @media (min-width: 100px) { p { color: pink } } }"
             + "@media screen { .a { color: orange } }" + "@font-face { font-family: f; src: url(f.ttf) }" + "@page { margin: 1cm }"
             + "@page :first { margin: 2cm }" + ".a { color: crimson }";

        [NUnit.Framework.Test]
        public virtual void SyntheticStyleSheetMatchesLinearScanTest() {
            CssStyleSheet styleSheet = CssStyleSheetParser.Parse(CSS);
            // The parser doesn't produce generic nested at-rules with rule sets inside, so add one manually
            CssNestedAtRule nestedAtRule = new CssNestedAtRule("custom", "");
            nestedAtRule.AddStatementsToBody(CssStyleSheetParser.Parse(".b { color: brown } li { color: red } @media print { #main { color: blue } }"
                ).GetStatements());
            styleSheet.AddStatement(nestedAtRule);
            styleSheet.AppendCssStyleSheet(CssStyleSheetParser.Parse(CSS));
            IDocumentNode document = new JsoupHtmlParser().Parse(HTML);
            AssertSameAsLinearScan(styleSheet, document);
        }

        [NUnit.Framework.Test]
        public virtual void SameSpecificityKeepsSourceOrderAcrossBucketsTest() {
            CssStyleSheet styleSheet = CssStyleSheetParser.Parse("[title] { color: green } .a { color: red } :first-child { color: blue } p { color: black }"
                );
            IElementNode p = FindElement(new JsoupHtmlParser().Parse("<p class='a' title='t'>x</p>"), "p");
            IList<CssRuleSet> ruleSets = styleSheet.GetCssRuleSets(p, new MediaDeviceDescription(MediaType.ALL));
            NUnit.Framework.Assert.AreEqual(4, ruleSets.Count);
            NUnit.Framework.Assert.AreEqual("p", ruleSets[0].GetSelector().ToString());
            NUnit.Framework.Assert.AreEqual("[title]", ruleSets[1].GetSelector().ToString());
            NUnit.Framework.Assert.AreEqual(".a", ruleSets[2].GetSelector().ToString());
            NUnit.Framework.Assert.AreEqual(":first-child", ruleSets[3].GetSelector().ToString());
        }

        [NUnit.Framework.Test]
        public virtual void AttributeSelectorsTest() {
            CssStyleSheet styleSheet = CssStyleSheetParser.Parse("[data-x] { color: red } [data-x='1'] { color: green } "
                 + "[data-x='2'] { color: blue } [data-x^='1'] { color: navy } [data-y] { color: gray }");
            IElementNode p = FindElement(new JsoupHtmlParser().Parse("<p data-x='1'>x</p>"), "p");
            IList<CssRuleSet> ruleSets = styleSheet.GetCssRuleSets(p, new MediaDeviceDescription(MediaType.ALL));
            NUnit.Framework.Assert.AreEqual(3, ruleSets.Count);
            NUnit.Framework.Assert.AreEqual("[data-x]", ruleSets[0].GetSelector().ToString());
            NUnit.Framework.Assert.AreEqual("[data-x=\"1\"]", ruleSets[1].GetSelector().ToString());
            NUnit.Framework.Assert.AreEqual("[data-x^=\"1\"]", ruleSets[2].GetSelector().ToString());
        }

        [NUnit.Framework.Test]
        public virtual void DuplicatedClassNamesDoNotDuplicateRuleSetsTest() {
            CssStyleSheet styleSheet = CssStyleSheetParser.Parse(".a { color: red }");
            IElementNode p = FindElement(new JsoupHtmlParser().Parse("<p class='a a  a'>x</p>"), "p");
            NUnit.Framework.Assert.AreEqual(1, styleSheet.GetCssRuleSets(p, new MediaDeviceDescription(MediaType.ALL))
                .Count);
        }

        [NUnit.Framework.Test]
        public virtual void MediaQueriesAreEvaluatedPerLookupTest() {
            CssStyleSheet styleSheet = CssStyleSheetParser.Parse("@media print { .a { color: red } @media (min-width: 500px) { .a { color: blue } } }"
                );
            IElementNode p = FindElement(new JsoupHtmlParser().Parse("<p class='a'>x</p>"), "p");
            NUnit.Framework.Assert.AreEqual(0, styleSheet.GetCssRuleSets(p, new MediaDeviceDescription(MediaType.SCREEN
                )).Count);
            NUnit.Framework.Assert.AreEqual(1, styleSheet.GetCssRuleSets(p, new MediaDeviceDescription(MediaType.PRINT
                , 100, 100)).Count);
            NUnit.Framework.Assert.AreEqual(2, styleSheet.GetCssRuleSets(p, new MediaDeviceDescription(MediaType.PRINT
                , 600, 100)).Count);
        }

        [NUnit.Framework.Test]
        public virtual void PseudoElementRuleSetsTest() {
            CssStyleSheet styleSheet = CssStyleSheetParser.Parse("p.a::before { content: 'a' } .b::before { content: 'b' } p::after { content: 'c' } p { color: red }"
                );
            IElementNode p = FindElement(new JsoupHtmlParser().Parse("<p class='a'>x</p>"), "p");
            MediaDeviceDescription device = new MediaDeviceDescription(MediaType.ALL);
            IList<CssRuleSet> before = styleSheet.GetCssRuleSets(new CssPseudoElementNode(p, "before"), device);
            NUnit.Framework.Assert.AreEqual(1, before.Count);
            NUnit.Framework.Assert.AreEqual("p.a::before", before[0].GetSelector().ToString());
            IList<CssRuleSet> after = styleSheet.GetCssRuleSets(new CssPseudoElementNode(p, "after"), device);
            NUnit.Framework.Assert.AreEqual(1, after.Count);
            NUnit.Framework.Assert.AreEqual("p::after", after[0].GetSelector().ToString());
            NUnit.Framework.Assert.AreEqual(1, styleSheet.GetCssRuleSets(p, device).Count);
        }

        [NUnit.Framework.Test]
        public virtual void IndexIsUpdatedOnStyleSheetModificationTest() {
            CssStyleSheet styleSheet = CssStyleSheetParser.Parse(".a { color: red }");
            IElementNode p = FindElement(new JsoupHtmlParser().Parse("<p class='a' id='x'>x</p>"), "p");
            MediaDeviceDescription device = new MediaDeviceDescription(MediaType.ALL);
            NUnit.Framework.Assert.AreEqual(1, styleSheet.GetCssRuleSets(p, device).Count);
            styleSheet.AddStatement(new CssRuleSet(new CssSelector("#x"), JavaCollectionsUtil.SingletonList(new CssDeclaration
                ("color", "blue"))));
            NUnit.Framework.Assert.AreEqual(2, styleSheet.GetCssRuleSets(p, device).Count);
            styleSheet.AppendCssStyleSheet(CssStyleSheetParser.Parse("p { color: green }"));
            NUnit.Framework.Assert.AreEqual(3, styleSheet.GetCssRuleSets(p, device).Count);
        }

        [NUnit.Framework.Test]
        public virtual void SyntheticStyleSheetModifiedAfterLookupMatchesLinearScanTest() {
            CssStyleSheet styleSheet = CssStyleSheetParser.Parse(CSS);
            IDocumentNode document = new JsoupHtmlParser().Parse(HTML);
            AssertSameAsLinearScan(styleSheet, document);
            CssNestedAtRule nestedAtRule = new CssNestedAtRule("custom", "");
            nestedAtRule.AddStatementsToBody(CssStyleSheetParser.Parse(".b { color: brown } li { color: red } @media print { #main { color: blue } }"
                ).GetStatements());
            styleSheet.AddStatement(nestedAtRule);
            AssertSameAsLinearScan(styleSheet, document);
            styleSheet.AppendCssStyleSheet(CssStyleSheetParser.Parse(CSS));
            AssertSameAsLinearScan(styleSheet, document);
        }

        [NUnit.Framework.Test]
        public virtual void AppendedStatementsKeepSourceOrderTest() {
            CssStyleSheet styleSheet = CssStyleSheetParser.Parse(".a { color: red }");
            IElementNode p = FindElement(new JsoupHtmlParser().Parse("<p class='a' title='t'>x</p>"), "p");
            MediaDeviceDescription device = new MediaDeviceDescription(MediaType.ALL);
            NUnit.Framework.Assert.AreEqual(1, styleSheet.GetCssRuleSets(p, device).Count);
            // Same specificity as .a, so the order is defined by the source order only
            styleSheet.AddStatement(CreateRuleSet("[title]"));
            styleSheet.AppendCssStyleSheet(CssStyleSheetParser.Parse(".a { color: green }"));
            IList<CssRuleSet> ruleSets = styleSheet.GetCssRuleSets(p, device);
            NUnit.Framework.Assert.AreEqual(3, ruleSets.Count);
            NUnit.Framework.Assert.AreEqual(".a", ruleSets[0].GetSelector().ToString());
            NUnit.Framework.Assert.AreEqual("[title]", ruleSets[1].GetSelector().ToString());
            NUnit.Framework.Assert.AreEqual(".a", ruleSets[2].GetSelector().ToString());
            NUnit.Framework.Assert.AreNotSame(ruleSets[0], ruleSets[2]);
        }

        [NUnit.Framework.Test]
        public virtual void StyleSheetWithSameStatementsAppendedAfterLookupTest() {
            CssStyleSheet styleSheet = CssStyleSheetParser.Parse(".a { color: red } @media print { p { color: blue } }"
                );
            IElementNode p = FindElement(new JsoupHtmlParser().Parse("<p class='a'>x</p>"), "p");
            MediaDeviceDescription device = new MediaDeviceDescription(MediaType.PRINT);
            NUnit.Framework.Assert.AreEqual(2, styleSheet.GetCssRuleSets(p, device).Count);
            // A different style sheet holding the very same statement objects
            CssStyleSheet sameStatements = new CssStyleSheet();
            sameStatements.AppendCssStyleSheet(styleSheet);
            styleSheet.AppendCssStyleSheet(sameStatements);
            NUnit.Framework.Assert.AreEqual(4, styleSheet.GetCssRuleSets(p, device).Count);
            AssertSameAsLinearScan(styleSheet, p);
        }

        [NUnit.Framework.Test]
        public virtual void CustomStatementIsEvaluatedForEveryNodeTest() {
            CssRuleSet ruleSet = new CssRuleSet(new CssSelector(".never"), JavaCollectionsUtil.SingletonList(new CssDeclaration
                ("color", "blue")));
            CssStyleSheet styleSheet = new CssStyleSheet();
            styleSheet.AddStatement(new CssRuleSetIndexTest.CustomStatement(ruleSet));
            IElementNode p = FindElement(new JsoupHtmlParser().Parse("<p>x</p>"), "p");
            IList<CssRuleSet> ruleSets = styleSheet.GetCssRuleSets(p, new MediaDeviceDescription(MediaType.ALL));
            NUnit.Framework.Assert.AreEqual(1, ruleSets.Count);
            NUnit.Framework.Assert.AreSame(ruleSet, ruleSets[0]);
        }

        private static void AssertSameAsLinearScan(CssStyleSheet styleSheet, INode node) {
            MediaDeviceDescription[] devices = new MediaDeviceDescription[] { MediaDeviceDescription.CreateDefault(), 
                new MediaDeviceDescription(MediaType.SCREEN, 300, 300), new MediaDeviceDescription(MediaType.PRINT, 1000
                , 1000) };
            IList<INode> nodes = new List<INode>();
            CollectNodes(node, nodes);
            foreach (INode currentNode in nodes) {
                foreach (MediaDeviceDescription device in devices) {
                    IList<CssRuleSet> expected = GetCssRuleSetsLinearly(styleSheet, currentNode, device);
                    IList<CssRuleSet> actual = styleSheet.GetCssRuleSets(currentNode, device);
                    NUnit.Framework.Assert.AreEqual(expected.Count, actual.Count);
                    for (int i = 0; i < expected.Count; ++i) {
                        NUnit.Framework.Assert.AreSame(expected[i], actual[i]);
                    }
                }
            }
        }

        private static void CollectNodes(INode node, IList<INode> nodes) {
            nodes.Add(node);
            if (node is IElementNode) {
                foreach (String pseudoElement in PSEUDO_ELEMENTS) {
                    nodes.Add(new CssPseudoElementNode(node, pseudoElement));
                }
            }
            foreach (INode child in node.ChildNodes()) {
                CollectNodes(child, nodes);
            }
        }

        /// <summary>
        /// The way
        /// <see cref="CssStyleSheet.GetCssRuleSets(iText.StyledXmlParser.Node.INode, iText.StyledXmlParser.Css.Media.MediaDeviceDescription)
        ///     "/>
        /// worked before the index.
        /// </summary>
        private static IList<CssRuleSet> GetCssRuleSetsLinearly(CssStyleSheet styleSheet, INode node, MediaDeviceDescription
             deviceDescription) {
            IList<CssRuleSet> ruleSets = new List<CssRuleSet>();
            foreach (CssStatement statement in styleSheet.GetStatements()) {
                ruleSets.AddAll(statement.GetCssRuleSets(node, deviceDescription));
            }
            JavaCollectionsUtil.Sort(ruleSets, new CssRuleSetComparator());
            return ruleSets;
        }

        private static CssRuleSet CreateRuleSet(String selector) {
            return new CssRuleSet(new CssSelector(selector), JavaCollectionsUtil.SingletonList(new CssDeclaration("color"
                , "blue")));
        }

        private static IElementNode FindElement(INode node, String name) {
            if (node is IElementNode && name.Equals(((IElementNode)node).Name())) {
                return (IElementNode)node;
            }
            foreach (INode child in node.ChildNodes()) {
                IElementNode found = FindElement(child, name);
                if (found != null) {
                    return found;
                }
            }
            return null;
        }

        private sealed class CustomStatement : CssStatement {
            private readonly CssRuleSet ruleSet;

//\cond DO_NOT_DOCUMENT
            internal CustomStatement(CssRuleSet ruleSet) {
                this.ruleSet = ruleSet;
            }
//\endcond

            public override IList<CssRuleSet> GetCssRuleSets(INode node, MediaDeviceDescription deviceDescription) {
                return JavaCollectionsUtil.SingletonList(ruleSet);
            }
        }
    }
}
