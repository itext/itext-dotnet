/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Org.Jsoup;
using Org.Jsoup.Nodes;

namespace Org.Jsoup.Select {
    /// <summary>Tests that the selector selects correctly.</summary>
    /// <author>Jonathan Hedley, jonathan@hedley.net</author>
    [NUnit.Framework.Category("UnitTest")]
    public class SelectorTest {
        /// <summary>Test that the selected elements match exactly the specified IDs.</summary>
        public static void AssertSelectedIds(Elements els, params String[] ids) {
            NUnit.Framework.Assert.IsNotNull(els);
            NUnit.Framework.Assert.AreEqual(ids.Length, els.Count, "Incorrect number of selected elements");
            for (int i = 0; i < ids.Length; i++) {
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(ids[i], els[i].Id(), "Incorrect content at index"
                    , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            }
        }

        public static void AssertSelectedOwnText(Elements els, params String[] ownTexts) {
            NUnit.Framework.Assert.IsNotNull(els);
            NUnit.Framework.Assert.AreEqual(ownTexts.Length, els.Count, "Incorrect number of selected elements");
            for (int i = 0; i < ownTexts.Length; i++) {
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(ownTexts[i], els[i].OwnText(), "Incorrect content at index"
                    , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            }
        }

        [NUnit.Framework.Test]
        public virtual void TestByTag() {
            // should be case-insensitive
            Elements els = Org.Jsoup.Jsoup.Parse("<div id=1><div id=2><p>Hello</p></div></div><DIV id=3>").Select("DIV"
                );
            AssertSelectedIds(els, "1", "2", "3");
            Elements none = Org.Jsoup.Jsoup.Parse("<div id=1><div id=2><p>Hello</p></div></div><div id=3>").Select("span"
                );
            NUnit.Framework.Assert.IsTrue(iText.Sharpen.Runtime.JavaList.IsEmpty(none));
        }

        [NUnit.Framework.Test]
        public virtual void ByEscapedTag() {
            // tested same result as js document.querySelector
            Document doc = Org.Jsoup.Jsoup.Parse("<p.p>One</p.p> <p\\p>Two</p\\p>");
            Element one = doc.ExpectFirst("p\\.p");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", one.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element two = doc.ExpectFirst("p\\\\p");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", two.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestById() {
            Elements els = Org.Jsoup.Jsoup.Parse("<div><p id=foo>Hello</p><p id=foo>Foo two!</p></div>").Select("#foo"
                );
            AssertSelectedOwnText(els, "Hello", "Foo two!");
            Elements none = Org.Jsoup.Jsoup.Parse("<div id=1></div>").Select("#foo");
            NUnit.Framework.Assert.IsTrue(iText.Sharpen.Runtime.JavaList.IsEmpty(none));
        }

        [NUnit.Framework.Test]
        public virtual void ByEscapedId() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p id='i.d'>One</p> <p id='i\\d'>Two</p> <p id='one-two/three'>Three</p>"
                );
            Element one = doc.ExpectFirst("#i\\.d");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", one.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element two = doc.ExpectFirst("#i\\\\d");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", two.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element thr = doc.ExpectFirst("p#one-two\\/three");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Three", thr.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestByClass() {
            Elements els = Org.Jsoup.Jsoup.Parse("<p id=0 class='ONE two'><p id=1 class='one'><p id=2 class='two'>").Select
                ("P.One");
            AssertSelectedIds(els, "0", "1");
            Elements none = Org.Jsoup.Jsoup.Parse("<div class='one'></div>").Select(".foo");
            NUnit.Framework.Assert.IsTrue(iText.Sharpen.Runtime.JavaList.IsEmpty(none));
            Elements els2 = Org.Jsoup.Jsoup.Parse("<div class='One-Two' id=1></div>").Select(".one-two");
            AssertSelectedIds(els2, "1");
        }

        [NUnit.Framework.Test]
        public virtual void ByEscapedClass() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p class='one.two#three'>One</p>");
            AssertSelectedOwnText(doc.Select("p.one\\.two\\#three"), "One");
        }

        [NUnit.Framework.Test]
        public virtual void TestByClassCaseInsensitive() {
            String html = "<p Class=foo>One <p Class=Foo>Two <p class=FOO>Three <p class=farp>Four";
            Elements elsFromClass = Org.Jsoup.Jsoup.Parse(html).Select("P.Foo");
            Elements elsFromAttr = Org.Jsoup.Jsoup.Parse(html).Select("p[class=foo]");
            NUnit.Framework.Assert.AreEqual(elsFromAttr.Count, elsFromClass.Count);
            AssertSelectedOwnText(elsFromClass, "One", "Two", "Three");
        }

        [MultiLocaleExtension.MultiLocaleTest]
        public virtual void TestByAttribute(CultureInfo locale) {
            System.Threading.Thread.CurrentThread.CurrentUICulture = locale;
            String h = "<div Title=Foo /><div Title=Bar /><div Style=Qux /><div title=Balim /><div title=SLIM />" + "<div data-name='with spaces'/>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Elements withTitle = doc.Select("[title]");
            NUnit.Framework.Assert.AreEqual(4, withTitle.Count);
            Elements foo = doc.Select("[TITLE=foo]");
            NUnit.Framework.Assert.AreEqual(1, foo.Count);
            Elements foo2 = doc.Select("[title=\"foo\"]");
            NUnit.Framework.Assert.AreEqual(1, foo2.Count);
            Elements foo3 = doc.Select("[title=\"Foo\"]");
            NUnit.Framework.Assert.AreEqual(1, foo3.Count);
            Elements dataName = doc.Select("[data-name=\"with spaces\"]");
            NUnit.Framework.Assert.AreEqual(1, dataName.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("with spaces", dataName.First().Attr("data-name"
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            Elements not = doc.Select("div[title!=bar]");
            NUnit.Framework.Assert.AreEqual(5, not.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Foo", not.First().Attr("title"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements starts = doc.Select("[title^=ba]");
            NUnit.Framework.Assert.AreEqual(2, starts.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Bar", starts.First().Attr("title"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Balim", starts.Last().Attr("title"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements ends = doc.Select("[title$=im]");
            NUnit.Framework.Assert.AreEqual(2, ends.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Balim", ends.First().Attr("title"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("SLIM", ends.Last().Attr("title"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements contains = doc.Select("[title*=i]");
            NUnit.Framework.Assert.AreEqual(2, contains.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Balim", contains.First().Attr("title"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("SLIM", contains.Last().Attr("title"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void AttributeSelectorHandlesInternalData() {
            Document doc = Org.Jsoup.Jsoup.Parse("<a>");
            doc.ExpectFirst("a").Attributes().UserData("key", "value");
            NUnit.Framework.Assert.IsTrue(iText.Sharpen.Runtime.JavaList.IsEmpty(doc.Select("[/jsoup.userdata=foo]")));
        }

        [NUnit.Framework.Test]
        public virtual void TestNamespacedTag() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><abc:def id=1>Hello</abc:def></div> <abc:def class=bold id=2>There</abc:def>"
                );
            Elements byTag = doc.Select("abc|def");
            AssertSelectedIds(byTag, "1", "2");
            Elements byAttr = doc.Select(".bold");
            AssertSelectedIds(byAttr, "2");
            Elements byTagAttr = doc.Select("abc|def.bold");
            AssertSelectedIds(byTagAttr, "2");
            Elements byContains = doc.Select("abc|def:contains(e)");
            AssertSelectedIds(byContains, "1", "2");
        }

        [NUnit.Framework.Test]
        public virtual void TestWildcardNamespacedTag() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><abc:def id=1>Hello</abc:def></div> <abc:def class=bold id=2>There</abc:def>"
                );
            Elements byTag = doc.Select("*|def");
            AssertSelectedIds(byTag, "1", "2");
            Elements byAttr = doc.Select(".bold");
            AssertSelectedIds(byAttr, "2");
            Elements byTagAttr = doc.Select("*|def.bold");
            AssertSelectedIds(byTagAttr, "2");
            Elements byContains = doc.Select("*|def:contains(e)");
            AssertSelectedIds(byContains, "1", "2");
        }

        [NUnit.Framework.Test]
        public virtual void TestNamespacedWildcardTag() {
            // https://github.com/jhy/jsoup/issues/1811
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One</p> <ac:p id=2>Two</ac:p> <ac:img id=3>Three</ac:img>");
            Elements byNs = doc.Select("ac|*");
            AssertSelectedIds(byNs, "2", "3");
        }

        [NUnit.Framework.Test]
        public virtual void TestWildcardNamespacedXmlTag() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><Abc:Def id=1>Hello</Abc:Def></div> <Abc:Def class=bold id=2>There</abc:def>"
                , "", Org.Jsoup.Parser.Parser.XmlParser());
            Elements byTag = doc.Select("*|Def");
            AssertSelectedIds(byTag, "1", "2");
            Elements byAttr = doc.Select(".bold");
            AssertSelectedIds(byAttr, "2");
            Elements byTagAttr = doc.Select("*|Def.bold");
            AssertSelectedIds(byTagAttr, "2");
            Elements byContains = doc.Select("*|Def:contains(e)");
            AssertSelectedIds(byContains, "1", "2");
        }

        [NUnit.Framework.Test]
        public virtual void TestWildCardNamespacedCaseVariations() {
            Document doc = Org.Jsoup.Jsoup.Parse("<One:Two>One</One:Two><three:four>Two</three:four>", "", Org.Jsoup.Parser.Parser
                .XmlParser());
            Elements els1 = doc.Select("One|Two");
            Elements els2 = doc.Select("one|two");
            Elements els3 = doc.Select("Three|Four");
            Elements els4 = doc.Select("three|Four");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(els1, els2, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(els3, els4, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", els1.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(1, els1.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", els3.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(1, els2.Count);
        }

        [MultiLocaleExtension.MultiLocaleTest]
        public virtual void TestByAttributeStarting(CultureInfo locale) {
            System.Threading.Thread.CurrentThread.CurrentUICulture = locale;
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1 ATTRIBUTE data-name=jsoup>Hello</div><p data-val=5 id=2>There</p><p id=3>No</p>"
                );
            Elements withData = doc.Select("[^data-]");
            NUnit.Framework.Assert.AreEqual(2, withData.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1", withData.First().Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2", withData.Last().Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            withData = doc.Select("p[^data-]");
            NUnit.Framework.Assert.AreEqual(1, withData.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2", withData.First().Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(1, doc.Select("[^attrib]").Count);
        }

        [NUnit.Framework.Test]
        public virtual void TestByAttributeRegex() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p><img src=foo.png id=1><img src=bar.jpg id=2><img src=qux.JPEG id=3><img src=old.gif><img></p>"
                );
            Elements imgs = doc.Select("img[src~=(?i)\\.(png|jpe?g)]");
            AssertSelectedIds(imgs, "1", "2", "3");
        }

        [NUnit.Framework.Test]
        public virtual void TestByAttributeRegexCharacterClass() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p><img src=foo.png id=1><img src=bar.jpg id=2><img src=qux.JPEG id=3><img src=old.gif id=4></p>"
                );
            Elements imgs = doc.Select("img[src~=[o]]");
            AssertSelectedIds(imgs, "1", "4");
        }

        [NUnit.Framework.Test]
        public virtual void TestByAttributeRegexCombined() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><table class=x><td>Hello</td></table></div>");
            Elements els = doc.Select("div table[class~=x|y]");
            NUnit.Framework.Assert.AreEqual(1, els.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello", els.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestCombinedWithContains() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p id=1>One</p><p>Two +</p><p>Three +</p>");
            Elements els = doc.Select("p#1 + :contains(+)");
            NUnit.Framework.Assert.AreEqual(1, els.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two +", els.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("p", els.First().TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestAllElements() {
            String h = "<div><p>Hello</p><p><b>there</b></p></div>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Elements allDoc = doc.Select("*");
            Elements allUnderDiv = doc.Select("div *");
            NUnit.Framework.Assert.AreEqual(8, allDoc.Count);
            NUnit.Framework.Assert.AreEqual(3, allUnderDiv.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("p", allUnderDiv.First().TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestAllWithClass() {
            String h = "<p class=first>One<p class=first>Two<p>Three";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Elements ps = doc.Select("*.first");
            NUnit.Framework.Assert.AreEqual(2, ps.Count);
        }

        [NUnit.Framework.Test]
        public virtual void TestGroupOr() {
            String h = "<div title=foo /><div title=bar /><div /><p></p><img /><span title=qux>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Elements els = doc.Select("p,div,[title]");
            NUnit.Framework.Assert.AreEqual(5, els.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("div", els[0].TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("foo", els[0].Attr("title"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("div", els[1].TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("bar", els[1].Attr("title"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("div", els[2].TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(0, els[2].Attr("title").Length);
            // missing attributes come back as empty string
            NUnit.Framework.Assert.IsFalse(els[2].HasAttr("title"));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("p", els[3].TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("span", els[4].TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestGroupOrAttribute() {
            String h = "<div id=1 /><div id=2 /><div title=foo /><div title=bar />";
            Elements els = Org.Jsoup.Jsoup.Parse(h).Select("[id],[title=foo]");
            NUnit.Framework.Assert.AreEqual(3, els.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1", els[0].Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2", els[1].Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("foo", els[2].Attr("title"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Descendant() {
            String h = "<div class=head><p class=first>Hello</p><p>There</p></div><p>None</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Element root = doc.GetElementsByClass("HEAD").First();
            Elements els = root.Select(".head p");
            NUnit.Framework.Assert.AreEqual(2, els.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello", els[0].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("There", els[1].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements p = root.Select("p.first");
            NUnit.Framework.Assert.AreEqual(1, p.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello", p[0].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements empty = root.Select("p .first");
            // self, not descend, should not match
            NUnit.Framework.Assert.AreEqual(0, empty.Count);
            Elements aboveRoot = root.Select("body div.head");
            NUnit.Framework.Assert.AreEqual(0, aboveRoot.Count);
        }

        [NUnit.Framework.Test]
        public virtual void And() {
            String h = "<div id=1 class='foo bar' title=bar name=qux><p class=foo title=bar>Hello</p></div";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Elements div = doc.Select("div.foo");
            NUnit.Framework.Assert.AreEqual(1, div.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("div", div.First().TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements p = doc.Select("div .foo");
            // space indicates like "div *.foo"
            NUnit.Framework.Assert.AreEqual(1, p.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("p", p.First().TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements div2 = doc.Select("div#1.foo.bar[title=bar][name=qux]");
            // very specific!
            NUnit.Framework.Assert.AreEqual(1, div2.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("div", div2.First().TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements p2 = doc.Select("div *.foo");
            // space indicates like "div *.foo"
            NUnit.Framework.Assert.AreEqual(1, p2.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("p", p2.First().TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void DeeperDescendant() {
            String h = "<div class=head><p><span class=first>Hello</div><div class=head><p class=first><span>Another</span><p>Again</div>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Element root = doc.GetElementsByClass("head").First();
            Elements els = root.Select("div p .first");
            NUnit.Framework.Assert.AreEqual(1, els.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello", els.First().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("span", els.First().TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements aboveRoot = root.Select("body p .first");
            NUnit.Framework.Assert.AreEqual(0, aboveRoot.Count);
        }

        [NUnit.Framework.Test]
        public virtual void ParentChildElement() {
            String h = "<div id=1><div id=2><div id = 3></div></div></div><div id=4></div>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Elements divs = doc.Select("div > div");
            NUnit.Framework.Assert.AreEqual(2, divs.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2", divs[0].Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // 2 is child of 1
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("3", divs[1].Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // 3 is child of 2
            Elements div2 = doc.Select("div#1 > div");
            NUnit.Framework.Assert.AreEqual(1, div2.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2", div2[0].Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ParentWithClassChild() {
            String h = "<h1 class=foo><a href=1 /></h1><h1 class=foo><a href=2 class=bar /></h1><h1><a href=3 /></h1>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Elements allAs = doc.Select("h1 > a");
            NUnit.Framework.Assert.AreEqual(3, allAs.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("a", allAs.First().TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements fooAs = doc.Select("h1.foo > a");
            NUnit.Framework.Assert.AreEqual(2, fooAs.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("a", fooAs.First().TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements barAs = doc.Select("h1.foo > a.bar");
            NUnit.Framework.Assert.AreEqual(1, barAs.Count);
        }

        [NUnit.Framework.Test]
        public virtual void ParentChildStar() {
            String h = "<div id=1><p>Hello<p><b>there</b></p></div><div id=2><span>Hi</span></div>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Elements divChilds = doc.Select("div > *");
            NUnit.Framework.Assert.AreEqual(3, divChilds.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("p", divChilds[0].TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("p", divChilds[1].TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("span", divChilds[2].TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void StreamParentChildStar() {
            String h = "<div id=1><p>Hello<p><b>there</b></p></div><div id=2><span>Hi</span></div>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            IList<Element> divChilds = doc.SelectStream("div > *").ToList();
            NUnit.Framework.Assert.AreEqual(3, divChilds.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("p", divChilds[0].TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("p", divChilds[1].TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("span", divChilds[2].TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void MultiChildDescent() {
            String h = "<div id=foo><h1 class=bar><a href=http://example.com/>One</a></h1></div>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Elements els = doc.Select("div#foo > h1.bar > a[href*=example]");
            NUnit.Framework.Assert.AreEqual(1, els.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("a", els.First().TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CaseInsensitive() {
            String h = "<dIv tItle=bAr><div>";
            // mixed case so a simple toLowerCase() on value doesn't catch
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            NUnit.Framework.Assert.AreEqual(2, doc.Select("DiV").Count);
            NUnit.Framework.Assert.AreEqual(1, doc.Select("DiV[TiTLE]").Count);
            NUnit.Framework.Assert.AreEqual(1, doc.Select("DiV[TiTLE=BAR]").Count);
            NUnit.Framework.Assert.AreEqual(0, doc.Select("DiV[TiTLE=BARBARELLA]").Count);
        }

        [NUnit.Framework.Test]
        public virtual void AdjacentSiblings() {
            String h = "<ol><li>One<li>Two<li>Three</ol>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Elements sibs = doc.Select("li + li");
            NUnit.Framework.Assert.AreEqual(2, sibs.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", sibs[0].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Three", sibs[1].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void AdjacentSiblingsWithId() {
            String h = "<ol><li id=1>One<li id=2>Two<li id=3>Three</ol>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Elements sibs = doc.Select("li#1 + li#2");
            NUnit.Framework.Assert.AreEqual(1, sibs.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", sibs[0].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NotAdjacent() {
            String h = "<ol><li id=1>One<li id=2>Two<li id=3>Three</ol>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Elements sibs = doc.Select("li#1 + li#3");
            NUnit.Framework.Assert.AreEqual(0, sibs.Count);
        }

        [NUnit.Framework.Test]
        public virtual void MixCombinator() {
            String h = "<div class=foo><ol><li>One<li>Two<li>Three</ol></div>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Elements sibs = doc.Select("body > div.foo li + li");
            NUnit.Framework.Assert.AreEqual(2, sibs.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", sibs[0].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Three", sibs[1].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void MixCombinatorGroup() {
            String h = "<div class=foo><ol><li>One<li>Two<li>Three</ol></div>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Elements els = doc.Select(".foo > ol, ol > li + li");
            NUnit.Framework.Assert.AreEqual(3, els.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("ol", els[0].TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", els[1].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Three", els[2].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void GeneralSiblings() {
            String h = "<ol><li id=1>One<li id=2>Two<li id=3>Three</ol>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Elements els = doc.Select("#1 ~ #3");
            NUnit.Framework.Assert.AreEqual(1, els.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Three", els.First().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ElelemtDescendantSkipsNodes() {
            String h = "<div class=foo> <!-- foo --> <ol> <li>One<li><!-- bar --> Two<li>Three</ol></div>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Elements els = doc.Select(".foo > ol, ol > li + li");
            NUnit.Framework.Assert.AreEqual(3, els.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("ol", els[0].TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", els[1].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Three", els[2].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SiblingsSkipNodes() {
            String h = "<ol><li id=1><!-- foo -->One<li id=2><!-- foo -->Two<li id=3><!-- foo -->Three</ol>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Elements els = doc.Select("#1 ~ #3");
            NUnit.Framework.Assert.AreEqual(1, els.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Three", els.First().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        // for http://github.com/jhy/jsoup/issues#issue/10
        [NUnit.Framework.Test]
        public virtual void TestCharactersInIdAndClass() {
            // using CSS spec for identifiers (id and class): a-z0-9, -, _. NOT . (which is OK in html spec, but not css)
            String h = "<div><p id='a1-foo_bar'>One</p><p class='b2-qux_bif'>Two</p></div>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Element el1 = doc.GetElementById("a1-foo_bar");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", el1.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element el2 = doc.GetElementsByClass("b2-qux_bif").First();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", el2.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element el3 = doc.Select("#a1-foo_bar").First();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", el3.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element el4 = doc.Select(".b2-qux_bif").First();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", el4.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        // for http://github.com/jhy/jsoup/issues#issue/13
        [NUnit.Framework.Test]
        public virtual void TestSupportsLeadingCombinator() {
            String h = "<div><p><span>One</span><span>Two</span></p></div>";
            Document doc = Org.Jsoup.Jsoup.Parse(h);
            Element p = doc.Select("div > p").First();
            Elements spans = p.Select("> span");
            NUnit.Framework.Assert.AreEqual(2, spans.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", spans.First().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // make sure doesn't get nested
            h = "<div id=1><div id=2><div id=3></div></div></div>";
            doc = Org.Jsoup.Jsoup.Parse(h);
            Element div = doc.Select("div").Select(" > div").First();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2", div.Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestPseudoLessThan() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One</p><p>Two</p><p>Three</>p></div><div><p>Four</p>");
            Elements ps = doc.Select("div p:lt(2)");
            NUnit.Framework.Assert.AreEqual(3, ps.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", ps[0].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", ps[1].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Four", ps[2].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestPseudoGreaterThan() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One</p><p>Two</p><p>Three</p></div><div><p>Four</p>");
            Elements ps = doc.Select("div p:gt(0)");
            NUnit.Framework.Assert.AreEqual(2, ps.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", ps[0].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Three", ps[1].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestPseudoEquals() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One</p><p>Two</p><p>Three</>p></div><div><p>Four</p>");
            Elements ps = doc.Select("div p:eq(0)");
            NUnit.Framework.Assert.AreEqual(2, ps.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", ps[0].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Four", ps[1].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements ps2 = doc.Select("div:eq(0) p:eq(0)");
            NUnit.Framework.Assert.AreEqual(1, ps2.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", ps2[0].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("p", ps2[0].TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestPseudoBetween() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One</p><p>Two</p><p>Three</>p></div><div><p>Four</p>");
            Elements ps = doc.Select("div p:gt(0):lt(2)");
            NUnit.Framework.Assert.AreEqual(1, ps.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", ps[0].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestPseudoCombined() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div class='foo'><p>One</p><p>Two</p></div><div><p>Three</p><p>Four</p></div>"
                );
            Elements ps = doc.Select("div.foo p:gt(0)");
            NUnit.Framework.Assert.AreEqual(1, ps.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", ps[0].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestPseudoHas() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=0><p><span>Hello</span></p></div> <div id=1><span class=foo>There</span></div> <div id=2><p>Not</p></div>"
                );
            Elements divs1 = doc.Select("div:has(span)");
            NUnit.Framework.Assert.AreEqual(2, divs1.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("0", divs1[0].Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1", divs1[1].Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements divs2 = doc.Select("div:has([class])");
            NUnit.Framework.Assert.AreEqual(1, divs2.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1", divs2[0].Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements divs3 = doc.Select("div:has(span, p)");
            NUnit.Framework.Assert.AreEqual(3, divs3.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("0", divs3[0].Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1", divs3[1].Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2", divs3[2].Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements els1 = doc.Body().Select(":has(p)");
            NUnit.Framework.Assert.AreEqual(3, els1.Count);
            // body, div, div
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("body", els1.First().TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("0", els1[1].Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2", els1[2].Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements els2 = doc.Body().Select(":has(> span)");
            NUnit.Framework.Assert.AreEqual(2, els2.Count);
            // p, div
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("p", els2.First().TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1", els2[1].Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestNestedHas() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p><span>One</span></p></div> <div><p>Two</p></div>");
            Elements divs = doc.Select("div:has(p:has(span))");
            NUnit.Framework.Assert.AreEqual(1, divs.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", divs.First().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // test matches in has
            divs = doc.Select("div:has(p:matches((?i)two))");
            NUnit.Framework.Assert.AreEqual(1, divs.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("div", divs.First().TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", divs.First().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // test contains in has
            divs = doc.Select("div:has(p:contains(two))");
            NUnit.Framework.Assert.AreEqual(1, divs.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("div", divs.First().TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", divs.First().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestHasSibling() {
            // https://github.com/jhy/jsoup/issues/2137
            Document doc = Org.Jsoup.Jsoup.Parse("<h1 id=1>One</h1> <h2>Two</h2> <h1>Three</h1>");
            Elements els = doc.Select("h1:has(+h2)");
            AssertSelectedIds(els, "1");
            els = doc.Select("h1:has(~h1)");
            AssertSelectedIds(els, "1");
            // nested with sibling
            doc = Org.Jsoup.Jsoup.Parse("<div id=1><p><i>One</i><i>Two</p><p><i>Three</p></div> <div><p><i>Four</div>"
                );
            els = doc.Select("div:has(p:has(i:has(~i)))");
            AssertSelectedIds(els, "1");
        }

        [MultiLocaleExtension.MultiLocaleTest]
        public virtual void TestPseudoContains(CultureInfo locale) {
            System.Threading.Thread.CurrentThread.CurrentUICulture = locale;
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>The Rain.</p> <p class=light>The <i>RAIN</i>.</p> <p>Rain, the.</p></div>"
                );
            Elements ps1 = doc.Select("p:contains(Rain)");
            NUnit.Framework.Assert.AreEqual(3, ps1.Count);
            Elements ps2 = doc.Select("p:contains(the rain)");
            NUnit.Framework.Assert.AreEqual(2, ps2.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("The Rain.", ps2.First().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("The <i>RAIN</i>.", ps2.Last().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements ps3 = doc.Select("p:contains(the Rain):has(i)");
            NUnit.Framework.Assert.AreEqual(1, ps3.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("light", ps3.First().ClassName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements ps4 = doc.Select(".light:contains(rain)");
            NUnit.Framework.Assert.AreEqual(1, ps4.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("light", ps3.First().ClassName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements ps5 = doc.Select(":contains(rain)");
            NUnit.Framework.Assert.AreEqual(8, ps5.Count);
            // html, body, div,...
            Elements ps6 = doc.Select(":contains(RAIN)");
            NUnit.Framework.Assert.AreEqual(8, ps6.Count);
        }

        [NUnit.Framework.Test]
        public virtual void TestPsuedoContainsWithParentheses() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p id=1>This (is good)</p><p id=2>This is bad)</p>");
            Elements ps1 = doc.Select("p:contains(this (is good))");
            NUnit.Framework.Assert.AreEqual(1, ps1.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1", ps1.First().Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements ps2 = doc.Select("p:contains(this is bad\\))");
            NUnit.Framework.Assert.AreEqual(1, ps2.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2", ps2.First().Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ContainsWholeText() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p> jsoup\n The <i>HTML</i> Parser</p><p>jsoup The HTML Parser</div>"
                );
            Elements ps = doc.Select("p");
            Elements es1 = doc.Select("p:containsWholeText( jsoup\n The HTML Parser)");
            Elements es2 = doc.Select("p:containsWholeText(jsoup The HTML Parser)");
            NUnit.Framework.Assert.AreEqual(1, es1.Count);
            NUnit.Framework.Assert.AreEqual(1, es2.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(ps[0], es1.First(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(ps[1], es2.First(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(0, doc.Select("div:containsWholeText(jsoup the html parser)").Count);
            NUnit.Framework.Assert.AreEqual(0, doc.Select("div:containsWholeText(jsoup\n the html parser)").Count);
            doc = Org.Jsoup.Jsoup.Parse("<div><p></p><p> </p><p>.  </p>");
            Elements blanks = doc.Select("p:containsWholeText(  )");
            NUnit.Framework.Assert.AreEqual(1, blanks.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(".  ", blanks.First().WholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ContainsWholeOwnText() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p> jsoup\n The <i>HTML</i> Parser</p><p>jsoup The HTML Parser<br></div>"
                );
            Elements ps = doc.Select("p");
            Elements es1 = doc.Select("p:containsWholeOwnText( jsoup\n The  Parser)");
            Elements es2 = doc.Select("p:containsWholeOwnText(jsoup The HTML Parser\n)");
            NUnit.Framework.Assert.AreEqual(1, es1.Count);
            NUnit.Framework.Assert.AreEqual(1, es2.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(ps[0], es1.First(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(ps[1], es2.First(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(0, doc.Select("div:containsWholeOwnText(jsoup the html parser)").Count);
            NUnit.Framework.Assert.AreEqual(0, doc.Select("div:containsWholeOwnText(jsoup\n the  parser)").Count);
            doc = Org.Jsoup.Jsoup.Parse("<div><p></p><p> </p><p>.  </p>");
            Elements blanks = doc.Select("p:containsWholeOwnText(  )");
            NUnit.Framework.Assert.AreEqual(1, blanks.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(".  ", blanks.First().WholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [MultiLocaleExtension.MultiLocaleTest]
        public virtual void ContainsOwn(CultureInfo locale) {
            System.Threading.Thread.CurrentThread.CurrentUICulture = locale;
            Document doc = Org.Jsoup.Jsoup.Parse("<p id=1>Hello <b>there</b> igor</p>");
            Elements ps = doc.Select("p:containsOwn(Hello IGOR)");
            NUnit.Framework.Assert.AreEqual(1, ps.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1", ps.First().Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(0, doc.Select("p:containsOwn(there)").Count);
            Document doc2 = Org.Jsoup.Jsoup.Parse("<p>Hello <b>there</b> IGOR</p>");
            NUnit.Framework.Assert.AreEqual(1, doc2.Select("p:containsOwn(igor)").Count);
        }

        [NUnit.Framework.Test]
        public virtual void TestMatches() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p id=1>The <i>Rain</i></p> <p id=2>There are 99 bottles.</p> <p id=3>Harder (this)</p> <p id=4>Rain</p>"
                );
            Elements p1 = doc.Select("p:matches(The rain)");
            // no match, case sensitive
            NUnit.Framework.Assert.AreEqual(0, p1.Count);
            Elements p2 = doc.Select("p:matches((?i)the rain)");
            // case insense. should include root, html, body
            NUnit.Framework.Assert.AreEqual(1, p2.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1", p2.First().Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements p4 = doc.Select("p:matches((?i)^rain$)");
            // bounding
            NUnit.Framework.Assert.AreEqual(1, p4.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("4", p4.First().Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements p5 = doc.Select("p:matches(\\d+)");
            NUnit.Framework.Assert.AreEqual(1, p5.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2", p5.First().Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements p6 = doc.Select("p:matches(\\w+\\s+\\(\\w+\\))");
            // test bracket matching
            NUnit.Framework.Assert.AreEqual(1, p6.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("3", p6.First().Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements p7 = doc.Select("p:matches((?i)the):has(i)");
            // multi
            NUnit.Framework.Assert.AreEqual(1, p7.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1", p7.First().Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void MatchesOwn() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p id=1>Hello <b>there</b> now</p>");
            Elements p1 = doc.Select("p:matchesOwn((?i)hello now)");
            NUnit.Framework.Assert.AreEqual(1, p1.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1", p1.First().Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(0, doc.Select("p:matchesOwn(there)").Count);
        }

        [NUnit.Framework.Test]
        public virtual void MatchesWholeText() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p id=1>Hello <b>there</b>\n now</p><p id=2> </p><p id=3></p>");
            Elements p1 = doc.Select("p:matchesWholeText((?i)hello there\n now)");
            NUnit.Framework.Assert.AreEqual(1, p1.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1", p1.First().Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(1, doc.Select("p:matchesWholeText(there\n now)").Count);
            NUnit.Framework.Assert.AreEqual(0, doc.Select("p:matchesWholeText(There\n now)").Count);
            Elements p2 = doc.Select("p:matchesWholeText(^\\s+$)");
            NUnit.Framework.Assert.AreEqual(1, p2.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2", p2.First().Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements p3 = doc.Select("p:matchesWholeText(^$)");
            NUnit.Framework.Assert.AreEqual(1, p3.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("3", p3.First().Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void MatchesWholeOwnText() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p id=1>Hello <b>there</b>\n now</p><p id=2> </p><p id=3><i>Text</i></p>"
                );
            Elements p1 = doc.Select("p:matchesWholeOwnText((?i)hello \n now)");
            NUnit.Framework.Assert.AreEqual(1, p1.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1", p1.First().Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(0, doc.Select("p:matchesWholeOwnText(there\n now)").Count);
            Elements p2 = doc.Select("p:matchesWholeOwnText(^\\s+$)");
            NUnit.Framework.Assert.AreEqual(1, p2.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2", p2.First().Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements p3 = doc.Select("p:matchesWholeOwnText(^$)");
            NUnit.Framework.Assert.AreEqual(1, p3.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("3", p3.First().Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestRelaxedTags() {
            Document doc = Org.Jsoup.Jsoup.Parse("<abc_def id=1>Hello</abc_def> <abc-def id=2>There</abc-def>");
            Elements el1 = doc.Select("abc_def");
            NUnit.Framework.Assert.AreEqual(1, el1.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1", el1.First().Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements el2 = doc.Select("abc-def");
            NUnit.Framework.Assert.AreEqual(1, el2.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2", el2.First().Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NotParas() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p id=1>One</p> <p>Two</p> <p><span>Three</span></p>");
            Elements el1 = doc.Select("p:not([id=1])");
            NUnit.Framework.Assert.AreEqual(2, el1.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", el1.First().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Three", el1.Last().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements el2 = doc.Select("p:not(:has(span))");
            NUnit.Framework.Assert.AreEqual(2, el2.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", el2.First().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", el2.Last().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NotAll() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>Two</p> <p><span>Three</span></p>");
            Elements el1 = doc.Body().Select(":not(p)");
            // should just be the span
            NUnit.Framework.Assert.AreEqual(2, el1.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("body", el1.First().TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("span", el1.Last().TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NotClass() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div class=left>One</div><div class=right id=1><p>Two</p></div>");
            Elements el1 = doc.Select("div:not(.left)");
            NUnit.Framework.Assert.AreEqual(1, el1.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1", el1.First().Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesCommasInSelector() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p name='1,2'>One</p><div>Two</div><ol><li>123</li><li>Text</li></ol>"
                );
            Elements ps = doc.Select("[name=1,2]");
            NUnit.Framework.Assert.AreEqual(1, ps.Count);
            Elements containers = doc.Select("div, li:matches([0-9,]+)");
            NUnit.Framework.Assert.AreEqual(2, containers.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("div", containers[0].TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("li", containers[1].TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("123", containers[1].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SelectSupplementaryCharacter() {
            String s = new String(iText.Sharpen.Runtime.JavaCharacter.ToChars(135361));
            Document doc = Org.Jsoup.Jsoup.Parse("<div k" + s + "='" + s + "'>^" + s + "$/div>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("div", doc.Select("div[k" + s + "]").First().TagName
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("div", doc.Select("div:containsOwn(" + s + ")").
                First().TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void SelectClassWithSpace() {
            String html = "<div class=\"value\">class without space</div>\n" + "<div class=\"value \">class with space</div>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Elements found = doc.Select("div[class=value ]");
            NUnit.Framework.Assert.AreEqual(1, found.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("class with space", found[0].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            found = doc.Select("div[class=\"value \"]");
            NUnit.Framework.Assert.AreEqual(1, found.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("class with space", found[0].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            found = doc.Select("div[class=\"value\\ \"]");
            NUnit.Framework.Assert.AreEqual(0, found.Count);
        }

        [NUnit.Framework.Test]
        public virtual void SelectSameElements() {
            String html = "<div>one</div><div>one</div>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Elements els = doc.Select("div");
            NUnit.Framework.Assert.AreEqual(2, els.Count);
            Elements subSelect = els.Select(":contains(one)");
            NUnit.Framework.Assert.AreEqual(2, subSelect.Count);
        }

        [NUnit.Framework.Test]
        public virtual void AttributeWithBrackets() {
            String html = "<div data='End]'>One</div> <div data='[Another)]]'>Two</div>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", doc.Select("div[data='End]']").First().Text
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", doc.Select("div[data='[Another)]]']").First
                ().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", doc.Select("div[data=\"End]\"]").First().
                Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", doc.Select("div[data=\"[Another)]]\"]").First
                ().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [MultiLocaleExtension.MultiLocaleTest]
        public virtual void ContainsData(CultureInfo locale) {
            System.Threading.Thread.CurrentThread.CurrentUICulture = locale;
            String html = "<p>function</p><script>FUNCTION</script><style>item</style><span><!-- comments --></span>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element body = doc.Body();
            Elements dataEls1 = body.Select(":containsData(function)");
            Elements dataEls2 = body.Select("script:containsData(function)");
            Elements dataEls3 = body.Select("span:containsData(comments)");
            Elements dataEls4 = body.Select(":containsData(o)");
            Elements dataEls5 = body.Select("style:containsData(ITEM)");
            NUnit.Framework.Assert.AreEqual(2, dataEls1.Count);
            // body and script
            NUnit.Framework.Assert.AreEqual(1, dataEls2.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(dataEls1.Last(), dataEls2.First(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<script>FUNCTION</script>", dataEls2.OuterHtml(
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(1, dataEls3.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("span", dataEls3.First().TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(3, dataEls4.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("body", dataEls4.First().TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("script", dataEls4[1].TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("span", dataEls4[2].TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(1, dataEls5.Count);
        }

        [NUnit.Framework.Test]
        public virtual void ContainsWithQuote() {
            String html = "<p>One'One</p><p>One'Two</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Elements els = doc.Select("p:contains(One\\'One)");
            NUnit.Framework.Assert.AreEqual(1, els.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One'One", els.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SelectFirst() {
            String html = "<p>One<p>Two<p>Three";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", doc.SelectFirst("p").Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SelectFirstWithAnd() {
            String html = "<p>One<p class=foo>Two<p>Three";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", doc.SelectFirst("p.foo").Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SelectFirstWithOr() {
            String html = "<p>One<p>Two<p>Three<div>Four";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", doc.SelectFirst("p, div").Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void MatchText() {
            String html = "<p>One<br>Two</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            doc.GetOutputSettings().PrettyPrint(false);
            String origHtml = doc.Html();
            Elements one = doc.Select("p:matchText:first-child");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", one.First().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements two = doc.Select("p:matchText:last-child");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", two.First().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(origHtml, doc.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", doc.Select("p:matchText + br + *").Text()
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NthLastChildWithNoParent() {
            Element el = new Element("p").Text("Orphan");
            Elements els = el.Select("p:nth-last-child(1)");
            NUnit.Framework.Assert.AreEqual(0, els.Count);
        }

        [NUnit.Framework.Test]
        public virtual void SplitOnBr() {
            String html = "<div><p>One<br>Two<br>Three</p></div>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Elements els = doc.Select("p:matchText");
            NUnit.Framework.Assert.AreEqual(3, els.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", els[0].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", els[1].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Three", els[2].ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void MatchTextAttributes() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p class=one>One<br>Two<p class=two>Three<br>Four");
            Elements els = doc.Select("p.two:matchText:last-child");
            NUnit.Framework.Assert.AreEqual(1, els.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Four", els.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void FindBetweenSpan() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p><span>One</span> Two <span>Three</span>");
            Elements els = doc.Select("span ~ p:matchText");
            // the Two becomes its own p, sibling of the span
            // todo - think this should really be 'p:matchText span ~ p'. The :matchText should behave as a modifier to expand the nodes.
            NUnit.Framework.Assert.AreEqual(1, els.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", els.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void StartsWithBeginsWithSpace() {
            Document doc = Org.Jsoup.Jsoup.Parse("<small><a href=\" mailto:abc@def.net\">(abc@def.net)</a></small>");
            Elements els = doc.Select("a[href^=' mailto']");
            NUnit.Framework.Assert.AreEqual(1, els.Count);
        }

        [NUnit.Framework.Test]
        public virtual void EndsWithEndsWithSpaces() {
            Document doc = Org.Jsoup.Jsoup.Parse("<small><a href=\" mailto:abc@def.net \">(abc@def.net)</a></small>");
            Elements els = doc.Select("a[href$='.net ']");
            NUnit.Framework.Assert.AreEqual(1, els.Count);
        }

        // https://github.com/jhy/jsoup/issues/1257
        private readonly String mixedCase = "<html xmlns:n=\"urn:ns\"><n:mixedCase>text</n:mixedCase></html>";

        private readonly String lowercase = "<html xmlns:n=\"urn:ns\"><n:lowercase>text</n:lowercase></html>";

        [NUnit.Framework.Test]
        public virtual void Html_mixed_case_simple_name() {
            Document doc = Org.Jsoup.Jsoup.Parse(mixedCase, "", Org.Jsoup.Parser.Parser.HtmlParser());
            NUnit.Framework.Assert.AreEqual(0, doc.Select("mixedCase").Count);
        }

        [NUnit.Framework.Test]
        public virtual void Html_mixed_case_wildcard_name() {
            Document doc = Org.Jsoup.Jsoup.Parse(mixedCase, "", Org.Jsoup.Parser.Parser.HtmlParser());
            NUnit.Framework.Assert.AreEqual(1, doc.Select("*|mixedCase").Count);
        }

        [NUnit.Framework.Test]
        public virtual void Html_lowercase_simple_name() {
            Document doc = Org.Jsoup.Jsoup.Parse(lowercase, "", Org.Jsoup.Parser.Parser.HtmlParser());
            NUnit.Framework.Assert.AreEqual(0, doc.Select("lowercase").Count);
        }

        [NUnit.Framework.Test]
        public virtual void Html_lowercase_wildcard_name() {
            Document doc = Org.Jsoup.Jsoup.Parse(lowercase, "", Org.Jsoup.Parser.Parser.HtmlParser());
            NUnit.Framework.Assert.AreEqual(1, doc.Select("*|lowercase").Count);
        }

        [NUnit.Framework.Test]
        public virtual void Xml_mixed_case_simple_name() {
            Document doc = Org.Jsoup.Jsoup.Parse(mixedCase, "", Org.Jsoup.Parser.Parser.XmlParser());
            NUnit.Framework.Assert.AreEqual(0, doc.Select("mixedCase").Count);
        }

        [NUnit.Framework.Test]
        public virtual void Xml_mixed_case_wildcard_name() {
            Document doc = Org.Jsoup.Jsoup.Parse(mixedCase, "", Org.Jsoup.Parser.Parser.XmlParser());
            NUnit.Framework.Assert.AreEqual(1, doc.Select("*|mixedCase").Count);
        }

        [NUnit.Framework.Test]
        public virtual void Xml_lowercase_simple_name() {
            Document doc = Org.Jsoup.Jsoup.Parse(lowercase, "", Org.Jsoup.Parser.Parser.XmlParser());
            NUnit.Framework.Assert.AreEqual(0, doc.Select("lowercase").Count);
        }

        [NUnit.Framework.Test]
        public virtual void Xml_lowercase_wildcard_name() {
            Document doc = Org.Jsoup.Jsoup.Parse(lowercase, "", Org.Jsoup.Parser.Parser.XmlParser());
            NUnit.Framework.Assert.AreEqual(1, doc.Select("*|lowercase").Count);
        }

        [NUnit.Framework.Test]
        public virtual void TrimSelector() {
            // https://github.com/jhy/jsoup/issues/1274
            Document doc = Org.Jsoup.Jsoup.Parse("<p><span>Hello");
            Elements els = doc.Select(" p span ");
            NUnit.Framework.Assert.AreEqual(1, els.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello", els.First().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void XmlWildcardNamespaceTest() {
            // https://github.com/jhy/jsoup/issues/1208
            Document doc = Org.Jsoup.Jsoup.Parse("<ns1:MyXmlTag>1111</ns1:MyXmlTag><ns2:MyXmlTag>2222</ns2:MyXmlTag>", 
                "", Org.Jsoup.Parser.Parser.XmlParser());
            Elements select = doc.Select("*|MyXmlTag");
            NUnit.Framework.Assert.AreEqual(2, select.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1111", select[0].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2222", select[1].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ChildElements() {
            // https://github.com/jhy/jsoup/issues/1292
            String html = "<body><span id=1>One <span id=2>Two</span></span></body>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element outer = doc.SelectFirst("span");
            Element span = outer.SelectFirst("span");
            Element inner = outer.SelectFirst("* span");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1", outer.Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1", span.Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2", inner.Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(outer, span, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotEquals(outer, inner, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SelectFirstLevelChildrenOnly() {
            // testcase for https://github.com/jhy/jsoup/issues/984
            String html = "<div><span>One <span>Two</span></span> <span>Three <span>Four</span></span>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element div = doc.SelectFirst("div");
            NUnit.Framework.Assert.IsNotNull(div);
            // want to select One and Three only - the first level children
            Elements spans = div.Select(":root > span");
            NUnit.Framework.Assert.AreEqual(2, spans.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One Two", spans[0].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Three Four", spans[1].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void WildcardNamespaceMatchesNoNamespace() {
            // https://github.com/jhy/jsoup/issues/1565
            String xml = "<package><meta>One</meta><opf:meta>Two</opf:meta></package>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, "", Org.Jsoup.Parser.Parser.XmlParser());
            Elements metaEls = doc.Select("meta");
            NUnit.Framework.Assert.AreEqual(1, metaEls.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", metaEls[0].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements nsEls = doc.Select("*|meta");
            NUnit.Framework.Assert.AreEqual(2, nsEls.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", nsEls[0].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", nsEls[1].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ContainsTextQueryIsNormalized() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p><p id=1>Hello  there now<em>!</em>");
            Elements a = doc.Select("p:contains(Hello   there  now!)");
            Elements b = doc.Select(":containsOwn(hello   there  now)");
            Elements c = doc.Select("p:contains(Hello there now)");
            Elements d = doc.Select(":containsOwn(hello There now)");
            Elements e = doc.Select("p:contains(HelloThereNow)");
            NUnit.Framework.Assert.AreEqual(1, a.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(a, b, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(a, c, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(a, d, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(0, e.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotEquals(a, e, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SelectorExceptionNotStringFormatException() {
            Selector.SelectorParseException ex = new Selector.SelectorParseException("%&");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("%&", ex.Message, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void EvaluatorMemosAreReset() {
            Evaluator eval = QueryParser.Parse("p ~ p");
            CombiningEvaluator.And andEval = (CombiningEvaluator.And)eval;
            StructuralEvaluator.PreviousSibling prevEval = (StructuralEvaluator.PreviousSibling)andEval.evaluators[0];
            IDictionary<Node, IDictionary<Node, bool?>> map = prevEval.threadMemo.Value;
            NUnit.Framework.Assert.AreEqual(0, map.Count);
            // no memo yet
            Document doc1 = Org.Jsoup.Jsoup.Parse("<p>One<p>Two<p>Three");
            Document doc2 = Org.Jsoup.Jsoup.Parse("<p>One2<p>Two2<p>Three2");
            Elements s1 = doc1.Select(eval);
            NUnit.Framework.Assert.AreEqual(2, s1.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", s1.First().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Elements s2 = doc2.Select(eval);
            NUnit.Framework.Assert.AreEqual(2, s2.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two2", s2.First().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(0, map.Count);
        }

        // reset after collect
        [NUnit.Framework.Test]
        public virtual void BlankTextNodesAreConsideredEmpty() {
            // https://github.com/jhy/jsoup/issues/1976
            String html = "<li id=1>\n </li><li id=2></li><li id=3> </li><li id=4>One</li><li id=5><span></li>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Elements empty = doc.Select("li:empty");
            Elements notEmpty = doc.Select("li:not(:empty)");
            AssertSelectedIds(empty, "1", "2", "3");
            AssertSelectedIds(notEmpty, "4", "5");
        }

        [NUnit.Framework.Test]
        public virtual void EmptyPseudo() {
            // https://github.com/jhy/jsoup/issues/2130
            String html = "<ul>" + "  <li id='1'>\n </li>" + 
                        // Blank text node only
                        "  <li id='2'></li>" + 
                        // No nodes
                        "  <li id='3'><!-- foo --></li>" + 
                        // Comment node only
                        "  <li id='4'>One</li>" + 
                        // Text node with content
                        "  <li id='5'><span></span></li>" + 
                        // Element node
                        "  <li id='6'>\n <span></span></li>" + 
                        // Blank text node followed by an element
                        "  <li id='7'><!-- foo --><i></i></li>" + 
                        // Comment node with element
                        "</ul>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Elements empty = doc.Select("li:empty");
            AssertSelectedIds(empty, "1", "2", "3");
            Elements notEmpty = doc.Select("li:not(:empty)");
            AssertSelectedIds(notEmpty, "4", "5", "6", "7");
        }

        [NUnit.Framework.Test]
        public virtual void ParentFromSpecifiedDescender() {
            // https://github.com/jhy/jsoup/issues/2018
            String html = "<ul id=outer><li>Foo</li><li>Bar <ul id=inner><li>Baz</li><li>Qux</li></ul> </li></ul>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element ul = doc.ExpectFirst("#outer");
            NUnit.Framework.Assert.AreEqual(2, ul.ChildrenSize());
            Element li1 = ul.ExpectFirst("> li:nth-child(1)");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Foo", li1.OwnText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsTrue(iText.Sharpen.Runtime.JavaList.IsEmpty(li1.Select("ul")));
            Element li2 = ul.ExpectFirst("> li:nth-child(2)");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Bar", li2.OwnText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // And now for the bug - li2 select was not restricted to the li2 context
            Elements innerLis = li2.Select("ul > li");
            AssertSelectedOwnText(innerLis, "Baz", "Qux");
            // Confirm that parent selector (" ") works same as immediate parent (">");
            Elements innerLisFromParent = li2.Select("ul li");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(innerLis, innerLisFromParent, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void RootImmediateParentSubquery() {
            // a combinator at the start of the query is applied to the Root selector. i.e. "> p" matches a P immediately parented
            // by the Root (which is <html> for a top level query, or the context element in :has)
            // in the sub query, the combinator was dropped incorrectly
            String html = "<p id=0><span>A</p> <p id=1><b><i><span>B</p> <p id=2><i>C</p>\n";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Elements els = doc.Select("p:has(> span, > i)");
            // should match a p with an immediate span or i
            AssertSelectedIds(els, "0", "2");
        }

        [NUnit.Framework.Test]
        public virtual void Is() {
            String html = "<h1 id=1><p></p></h1> <section><h1 id=2></h1></section> <article><h2 id=3></h2></article> <h2 id=4><p></p></h2>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            AssertSelectedIds(doc.Select(":is(section, article) :is(h1, h2, h3)"), "2", "3");
            AssertSelectedIds(doc.Select(":is(section, article) ~ :is(h1, h2, h3):has(p)"), "4");
            AssertSelectedIds(doc.Select(":is(h1:has(p), h2:has(section), h3)"), "1");
            AssertSelectedIds(doc.Select(":is(h1, h2, h3):has(p)"), "1", "4");
            String query = "div :is(h1, h2)";
            Evaluator parse = QueryParser.Parse(query);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(query, parse.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void OrAfterClass() {
            // see also QueryParserTest#parsesOrAfterAttribute
            // https://github.com/jhy/jsoup/issues/2073
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=parent><span class=child></span><span class=child></span><span class=child></span></div>"
                );
            String q = "#parent [class*=child], .some-other-selector .nested";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("(Or (And (AttributeWithValueContaining '[class*=child]')(Ancestor (Id '#parent')))(And (Class '.nested')(Ancestor (Class '.some-other-selector'))))"
                , EvaluatorDebug.Sexpr(q), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Elements els = doc.Select(q);
            NUnit.Framework.Assert.AreEqual(3, els.Count);
        }

        [NUnit.Framework.Test]
        public virtual void EmptyAttributePrefix() {
            // https://github.com/jhy/jsoup/issues/2079
            // Discovered feature: [^] should find elements with any attribute (any prefix)
            String html = "<p one>One<p one two>Two<p>Three";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Elements els = doc.Select("[^]");
            AssertSelectedOwnText(els, "One", "Two");
            Elements emptyAttr = doc.Select("p:not([^])");
            AssertSelectedOwnText(emptyAttr, "Three");
        }

        [NUnit.Framework.Test]
        public virtual void AnyAttribute() {
            // https://github.com/jhy/jsoup/issues/2079
            String html = "<div id=1><p one>One<p one two>Two<p>Three";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Elements els = doc.Select("p[*]");
            AssertSelectedOwnText(els, "One", "Two");
            Elements emptyAttr = doc.Select("p:not([*])");
            AssertSelectedOwnText(emptyAttr, "Three");
        }

        [NUnit.Framework.Test]
        public virtual void DivHasSpanPreceding() {
            // https://github.com/jhy/jsoup/issues/2187
            String html = "<div><span>abc</span><a>def</a></div>";
            String q = "div:has(span + a)";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Elements els = doc.Select(q);
            NUnit.Framework.Assert.AreEqual(1, els.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("div", els.First().NormalName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void DivHasDivPreceding() {
            // https://github.com/jhy/jsoup/issues/2131
            String html = "<div id=1>\n" + "<div 1><span>hello</span></div>\n" + "<div 2><span>there</span></div>\n" +
                 "\n" + "</div>";
            String q = "div:has(>div + div)";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Elements els = doc.Select(q);
            NUnit.Framework.Assert.AreEqual(1, els.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("div", els.First().NormalName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1", els.First().Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NestedMultiHas() {
            // https://github.com/jhy/jsoup/issues/2131
            String html = "<html>" + "<head></head>" + "<body>" + "<div id=o>" + "<div id=i1><span id=s1>hello</span></div>"
                 + "<div id=i2><span id=s2>world</span></div>" + "</div>" + "</body></html>";
            Document document = Org.Jsoup.Jsoup.Parse(html);
            String q = "div:has(> div:has(> span) + div:has(> span))";
            Elements els = document.Select(q);
            NUnit.Framework.Assert.AreEqual(1, els.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("o", els[0].Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NegativeNthChild() {
            // https://github.com/jhy/jsoup/issues/1147
            String html = "<p>1</p> <p>2</p> <p>3</p> <p>4</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            // Digitless
            Elements pos = doc.Select("p:nth-child(n+2)");
            AssertSelectedOwnText(pos, "2", "3", "4");
            Elements neg = doc.Select("p:nth-child(-n+2)");
            AssertSelectedOwnText(neg, "1", "2");
            Elements combo = doc.Select("p:nth-child(n+2):nth-child(-n+2)");
            AssertSelectedOwnText(combo, "2");
            // Digitful, 2n+2 or -1n+2
            Elements pos2 = doc.Select("p:nth-child(2n+2)");
            AssertSelectedOwnText(pos2, "2", "4");
            Elements neg2 = doc.Select("p:nth-child(-1n+2)");
            AssertSelectedOwnText(neg2, "1", "2");
        }

        // Tests that nested structural and combining evaluators get reset
        private class ResetTracker : Evaluator {
//\cond DO_NOT_DOCUMENT
            internal bool resetCalled = false;
//\endcond

            public override bool GetMatches(Element root, Element element) {
                return true;
            }

            protected internal override void Reset() {
                resetCalled = true;
                base.Reset();
            }
        }

        [NUnit.Framework.Test]
        public virtual void NotResetCascades() {
            SelectorTest.ResetTracker track = new SelectorTest.ResetTracker();
            StructuralEvaluator.Not structEval = new StructuralEvaluator.Not(track);
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>Test</p></div>");
            Element p = doc.ExpectFirst("p");
            structEval.GetMatches(doc, p);
            NUnit.Framework.Assert.IsFalse(iText.Sharpen.Runtime.JavaMap.IsEmpty(structEval.threadMemo.Value));
            NUnit.Framework.Assert.IsFalse(track.resetCalled);
            structEval.Reset();
            NUnit.Framework.Assert.IsTrue(iText.Sharpen.Runtime.JavaMap.IsEmpty(structEval.threadMemo.Value));
            NUnit.Framework.Assert.IsTrue(track.resetCalled);
        }

        [NUnit.Framework.Test]
        public virtual void TestImmediateParentRunCascades() {
            SelectorTest.ResetTracker child = new SelectorTest.ResetTracker();
            SelectorTest.ResetTracker parent = new SelectorTest.ResetTracker();
            StructuralEvaluator.ImmediateParentRun run = new StructuralEvaluator.ImmediateParentRun(child);
            run.Add(parent);
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p><span>Test</span></p></div>");
            Element span = doc.ExpectFirst("span");
            NUnit.Framework.Assert.IsTrue(run.GetMatches(doc, span));
            run.Reset();
            NUnit.Framework.Assert.IsTrue(child.resetCalled);
            NUnit.Framework.Assert.IsTrue(parent.resetCalled);
        }

        [NUnit.Framework.Test]
        public virtual void TestAncestorChain() {
            SelectorTest.ResetTracker grandParent = new SelectorTest.ResetTracker();
            SelectorTest.ResetTracker parent = new SelectorTest.ResetTracker();
            SelectorTest.ResetTracker child = new SelectorTest.ResetTracker();
            StructuralEvaluator.Ancestor b_needs_a = new StructuralEvaluator.Ancestor(grandParent);
            StructuralEvaluator.Ancestor c_needs_b = new StructuralEvaluator.Ancestor(parent);
            CombiningEvaluator.And chain = new CombiningEvaluator.And(child, c_needs_b, b_needs_a);
            Document doc = Org.Jsoup.Jsoup.Parse("<div class='A'><p class='B'><span class='C'>Test</span></p></div>");
            Element span = doc.ExpectFirst("span");
            NUnit.Framework.Assert.IsTrue(chain.GetMatches(doc, span), "Should match span in correct ancestor chain");
            chain.Reset();
            NUnit.Framework.Assert.IsTrue(grandParent.resetCalled);
            NUnit.Framework.Assert.IsTrue(parent.resetCalled);
            NUnit.Framework.Assert.IsTrue(child.resetCalled);
            NUnit.Framework.Assert.IsTrue(iText.Sharpen.Runtime.JavaMap.IsEmpty(b_needs_a.threadMemo.Value));
            NUnit.Framework.Assert.IsTrue(iText.Sharpen.Runtime.JavaMap.IsEmpty(c_needs_b.threadMemo.Value));
        }

        [NUnit.Framework.Test]
        public virtual void HexDigitUnescape() {
            // tests the select component of https://github.com/jhy/jsoup/pull/2297, with per-spec escapes
            // literal is: #\30 \%\ Platform\ Image
            String html = "<img id='0% Platform Image'>";
            String q = "#\\30 \\%\\ Platform\\ Image";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element img = doc.ExpectFirst(q);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("img", img.TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void EscapeCssIdentifier() {
            // thorough tests are in TokenQueue
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("-\\30 a", Selector.EscapeCssIdentifier("-0a"), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("a0b", Selector.EscapeCssIdentifier("a0b"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void UnescapeCssIdentifier() {
            // thorough tests are in TokenQueue
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("-0a", Selector.UnescapeCssIdentifier("-\\30 a")
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("a0b", Selector.UnescapeCssIdentifier("a0b"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void EvaluatorOf() {
            Evaluator eval = Selector.EvaluatorOf("div > p");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("div > p", eval.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HasComment() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1>One</div><div id=2>Two <!-- foo --></div>");
            Elements els = doc.Select("div:has(::comment)");
            AssertSelectedIds(els, "2");
        }

        [NUnit.Framework.Test]
        public virtual void HasCommentWithText() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1>One <!-- qux bar --></div><div id=2>Two <!-- foo qux --></div>"
                );
            Elements els = doc.Select("div:has(::comment:contains(foo):contains(qux))");
            AssertSelectedIds(els, "2");
        }

        [NUnit.Framework.Test]
        public virtual void DescendantComment() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1><div id=2><!-- comment2 --><div id=3><!-- comment3 --></div></div></div><div id=4><div id=5><div id=6>Not</div></div></div>"
                );
            String q = "div > div:has(::comment)";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("(ImmediateParentRun (Tag 'div')(And (Tag 'div')(Has (InstanceType '::comment'))))"
                , EvaluatorDebug.Sexpr(q), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Elements els1 = doc.Select(q);
            AssertSelectedIds(els1, "2", "3");
            String q2 = "div div:has(>::comment:contains(comment3))";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("(And (Ancestor (Tag 'div'))(And (Tag 'div')(Has (ImmediateParentRun (Root '>')(And (InstanceType '::comment')(ContainsValue ':contains(comment3)'))))))"
                , EvaluatorDebug.Sexpr(q2), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Elements els2 = doc.Select(q2);
            AssertSelectedIds(els2, "3");
            String q3 = "div:has(>::comment) div";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("(And (Tag 'div')(Ancestor (And (Tag 'div')(Has (ImmediateParentRun (Root '>')(InstanceType '::comment'))))))"
                , EvaluatorDebug.Sexpr(q3), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Elements els3 = doc.Select(q3);
            AssertSelectedIds(els3, "3");
        }

        [NUnit.Framework.Test]
        public virtual void NodeWithElementAncestor() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1><div id=2><p> <!-- comment --></p></div></div>");
            String q = "div:has(p ::comment)";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("(And (Tag 'div')(Has (And (InstanceType '::comment')(Ancestor (Tag 'p')))))"
                , EvaluatorDebug.Sexpr(q), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Elements els = doc.Select(q);
            AssertSelectedIds(els, "1", "2");
        }

        [NUnit.Framework.Test]
        public virtual void PrecedingComment() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><!-- comment --><p id=1><p id=2></div><div><p id=3><p id=4>");
            String q = "::comment ~ p";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("(And (Tag 'p')(PreviousSibling (InstanceType '::comment')))"
                , EvaluatorDebug.Sexpr(q), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Elements els1 = doc.Select(q);
            AssertSelectedIds(els1, "1", "2");
            String q2 = "::comment + p";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("(And (Tag 'p')(ImmediatePreviousSibling (InstanceType '::comment')))"
                , EvaluatorDebug.Sexpr(q2), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Elements els2 = doc.Select(q2);
            AssertSelectedIds(els2, "1");
        }

        [NUnit.Framework.Test]
        public virtual void Datanode() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1> <!-- foo --> </div> <div id=2> <script>foo</script> </div> <div><script>bar></script>"
                );
            String q = "div:has(::data:contains(foo))";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("(And (Tag 'div')(Has (And (InstanceType '::data')(ContainsValue ':contains(foo)'))))"
                , EvaluatorDebug.Sexpr(q), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Elements els = doc.Select(q);
            AssertSelectedIds(els, "2");
        }

        [NUnit.Framework.Test]
        public virtual void LeafNode() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1></div><div id=2> </div>");
            String q = "div:has(::leafnode)";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("(And (Tag 'div')(Has (InstanceType '::leafnode')))"
                , EvaluatorDebug.Sexpr(q), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Elements els = doc.Select(q);
            AssertSelectedIds(els, "2");
        }

        [NUnit.Framework.Test]
        public virtual void LeafNodeContains() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1>foo</div><div id=2><!-- bar --></div><div id=3>Bar</div><div id=4><script id=5> Bar </script></div>"
                );
            String q = "div:has(::leafnode:contains(Bar))";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("(And (Tag 'div')(Has (And (InstanceType '::leafnode')(ContainsValue ':contains(bar)'))))"
                , EvaluatorDebug.Sexpr(q), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Elements els = doc.Select(q);
            AssertSelectedIds(els, "2", "3", "4");
        }

        [NUnit.Framework.Test]
        public virtual void NodeContains() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One</p></div><div>Two</div>");
            String q = "div ::node:contains(One)";
            Org.Jsoup.Select.Nodes<Node> nodes = doc.SelectNodes(Selector.EvaluatorOf(q));
            // should have the P and the Text (because nodeValue is ownText)
            NUnit.Framework.Assert.AreEqual(2, nodes.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", nodes[0].NodeValue(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("p", nodes[0].NodeName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", nodes[1].NodeValue(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#text", nodes[1].NodeName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SelectComment() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><!-- find this --></div><!-- and this --><p><!-- not that --></p>"
                );
            String q = "::comment:contains(this)";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("(And (InstanceType '::comment')(ContainsValue ':contains(this)'))"
                , EvaluatorDebug.Sexpr(q), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Org.Jsoup.Select.Nodes<Comment> comments = doc.SelectNodes<Comment>(q);
            NUnit.Framework.Assert.AreEqual(2, comments.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" find this ", comments[0].GetData(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" find this ", comments[0].NodeValue(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" and this ", comments[1].GetData(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Org.Jsoup.Select.Nodes<Node> nodes = doc.SelectNodes("::comment");
            NUnit.Framework.Assert.AreEqual(3, nodes.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" find this ", nodes[0].NodeValue(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" and this ", nodes[1].NodeValue(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" not that ", nodes[2].NodeValue(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SelectTextNodes() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One</p> <p>Two</p>");
            Org.Jsoup.Select.Nodes<TextNode> text = doc.SelectNodes<TextNode>("p ::text");
            NUnit.Framework.Assert.AreEqual(2, text.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", text[0].GetWholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", text[1].GetWholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ElementsViaNodeInterface() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One</p> <p>Two</p>");
            Org.Jsoup.Select.Nodes<Element> ps = doc.SelectNodes<Element>("p");
            NUnit.Framework.Assert.AreEqual(2, ps.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", ps[0].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", ps[1].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void BlankNodes() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p> </p><p><!--  --><!----></p><p>\n</p><p>One</p><p><!-- two --></p>"
                );
            Org.Jsoup.Select.Nodes<Node> nodes = doc.SelectNodes<Node>("::node:blank");
            NUnit.Framework.Assert.AreEqual(12, nodes.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#document", nodes[0].NodeName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("html", nodes[1].NodeName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("head", nodes[2].NodeName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("body", nodes[3].NodeName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("p", nodes[4].NodeName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#text", nodes[5].NodeName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("p", nodes[6].NodeName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#comment", nodes[7].NodeName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#comment", nodes[8].NodeName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("p", nodes[9].NodeName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#text", nodes[10].NodeName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("p", nodes[11].NodeName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Org.Jsoup.Select.Nodes<Comment> comments = doc.SelectNodes<Comment>("::comment:blank");
            NUnit.Framework.Assert.AreEqual(2, comments.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("  ", comments[0].GetData(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", comments[1].GetData(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            String notBlank = "::comment:not(:blank)";
            Evaluator notBlankEval = QueryParser.Parse(notBlank);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("(And (InstanceType '::comment')(Not (BlankValue ':blank')))"
                , EvaluatorDebug.Sexpr(notBlankEval), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Org.Jsoup.Select.Nodes<Comment> commentsWithData = doc.SelectNodes<Comment>(notBlankEval);
            NUnit.Framework.Assert.AreEqual(1, commentsWithData.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" two ", commentsWithData[0].GetData(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void BlankElements() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p id=1>  </p><p id=2>One</p><p id=3><span>One</span></p>");
            Elements els = doc.Select("p:blank");
            AssertSelectedIds(els, "1", "3");
        }

        [NUnit.Framework.Test]
        public virtual void NonBlankText() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p id=1>  </p><p id=2>One</p><p id=3><span id=4>Two</span></p>");
            Elements els = doc.Select(":not(:blank)");
            AssertSelectedIds(els, "2", "4");
            Org.Jsoup.Select.Nodes<TextNode> text = doc.SelectNodes<TextNode>("::text:not(:blank)");
            NUnit.Framework.Assert.AreEqual(2, text.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", text[0].GetWholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", text[1].GetWholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NodeMatches() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>1234</p> <p>123</p> <p>12</p> <p>1</p> <!--4321--> <!--432--> <!-- 43 -->"
                );
            String regex = "::leafnode:matches(\\d{3,4})";
            Evaluator eval = Selector.EvaluatorOf(regex);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("(And (InstanceType '::leafnode')(MatchesValue ':matches(\\d{3,4})'))"
                , EvaluatorDebug.Sexpr(eval), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Org.Jsoup.Select.Nodes<Node> nodes = doc.SelectNodes(eval);
            NUnit.Framework.Assert.AreEqual(4, nodes.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1234", nodes[0].NodeValue(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("123", nodes[1].NodeValue(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("4321", nodes[2].NodeValue(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("432", nodes[3].NodeValue(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CdataNodes() {
            String xml = "<body><![CDATA[One]]><p>Two</p><![CDATA[Three]]><x><![CDATA[ ]]></body>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, Org.Jsoup.Parser.Parser.XmlParser());
            // via leafnode:
            Org.Jsoup.Select.Nodes<CDataNode> leafnodes = doc.SelectNodes<CDataNode>("::leafnode");
            NUnit.Framework.Assert.AreEqual(3, leafnodes.Count);
            // cdata via unfiltered
            Org.Jsoup.Select.Nodes<Node> nodes = doc.SelectNodes("::cdata");
            NUnit.Framework.Assert.AreEqual(3, nodes.Count);
            // (not) blank:
            Org.Jsoup.Select.Nodes<CDataNode> notBlanks = doc.SelectNodes<CDataNode>("::cdata:not(:blank)");
            NUnit.Framework.Assert.AreEqual(2, notBlanks.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", notBlanks[0].NodeValue(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Three", notBlanks[1].NodeValue(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // contains:
            Org.Jsoup.Select.Nodes<CDataNode> contains = doc.SelectNodes<CDataNode>("::cdata:contains(One)");
            NUnit.Framework.Assert.AreEqual(1, contains.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", contains[0].NodeValue(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // matches:
            Org.Jsoup.Select.Nodes<CDataNode> matches = doc.SelectNodes<CDataNode>("::cdata:matches(re)");
            NUnit.Framework.Assert.AreEqual(1, matches.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Three", matches[0].NodeValue(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void UnknownPseudoNodeSelectError() {
            Exception ex = NUnit.Framework.Assert.Catch<Selector.SelectorParseException>(() => Selector.EvaluatorOf("::unknown:contains(foo)"
                ));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Could not parse query '::unknown:contains(foo)': unknown node type '::unknown'"
                , ex.Message, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void AttributeSelectorQuotedWhitespace() {
            // https://github.com/jhy/jsoup/issues/2380
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1 data=foobar></div>" + "<div id=2 data=' foobar '></div>" +
                 "<div id=3 data='xfoobarx'></div>");
            // match: literal compare (no trimming)
            AssertSelectedIds(doc.Select("div[data=\"foobar\"]"), "1");
            AssertSelectedIds(doc.Select("div[data=\" foobar \"]"), "2");
            // prefix
            AssertSelectedIds(doc.Select("div[data^=\"foo\"]"), "1");
            AssertSelectedIds(doc.Select("div[data^=\" foo\"]"), "2");
            // suffix
            AssertSelectedIds(doc.Select("div[data$=\"bar\"]"), "1");
            AssertSelectedIds(doc.Select("div[data$=\"bar \"]"), "2");
            // contains
            AssertSelectedIds(doc.Select("div[data*=\"foobar\"]"), "1", "2", "3");
            AssertSelectedIds(doc.Select("div[data*=\" foobar \"]"), "2");
        }

        [NUnit.Framework.Test]
        public virtual void CanSelectBlankAttribute() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1 data=''></div>" + "<div id=2 data></div>" + "<div id=3 data=one></div>"
                );
            AssertSelectedIds(doc.Select("div[data]"), "1", "2", "3");
            AssertSelectedIds(doc.Select("div[data='']"), "1", "2");
            AssertSelectedIds(doc.Select("div[data=]"), "1", "2");
            AssertSelectedIds(doc.Select("div[data^='']"), "1", "2", "3");
            AssertSelectedIds(doc.Select("div[data$='']"), "1", "2", "3");
            AssertSelectedIds(doc.Select("div[data*='']"), "1", "2", "3");
        }

        [NUnit.Framework.TestCaseSource(nameof(ParseExceptionOnEmptyAbsKeyArguments))]
        public virtual void ParseExceptionOnEmptyAbsKey(String query) {
            Selector.SelectorParseException ex = NUnit.Framework.Assert.Catch<Selector.SelectorParseException>(() => Selector
                .EvaluatorOf(query));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Absolute attribute key must have a name", ex.Message
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        private static readonly object[] ParseExceptionOnEmptyAbsKeyArguments = new object[] { "[abs:!=]", "[ abs:^=]"
             };

        [NUnit.Framework.Test]
        public virtual void ParseExceptionOnEmptyKeyVal() {
            // was previously firing at match time, not eval time
            String q = "[\"=\"]";
            bool threw = false;
            try {
                Evaluator e = Selector.EvaluatorOf(q);
            }
            catch (Selector.SelectorParseException ex) {
                threw = true;
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Quoted value must have content", ex.Message, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
            }
            NUnit.Framework.Assert.IsTrue(threw);
        }
    }
}
