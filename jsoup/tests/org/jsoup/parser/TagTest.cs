/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using System.Globalization;
using Org.Jsoup;
using Org.Jsoup.Helper;
using Org.Jsoup.Nodes;

namespace Org.Jsoup.Parser {
    /// <summary>Tag tests.</summary>
    /// <author>Jonathan Hedley, jonathan@hedley.net</author>
    [NUnit.Framework.Category("UnitTest")]
    public class TagTest {
        [NUnit.Framework.Test]
        public virtual void IsCaseSensitive() {
            Org.Jsoup.Parser.Tag p1 = Org.Jsoup.Parser.Tag.ValueOf("P");
            Org.Jsoup.Parser.Tag p2 = Org.Jsoup.Parser.Tag.ValueOf("p");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotEquals(p1, p2, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [MultiLocaleExtension.MultiLocaleTest]
        public virtual void CanBeInsensitive(CultureInfo locale) {
            System.Threading.Thread.CurrentThread.CurrentUICulture = locale;
            Org.Jsoup.Parser.Tag script1 = Org.Jsoup.Parser.Tag.ValueOf("script", Org.Jsoup.Parser.Parser.NamespaceHtml
                , ParseSettings.htmlDefault);
            Org.Jsoup.Parser.Tag script2 = Org.Jsoup.Parser.Tag.ValueOf("SCRIPT", Org.Jsoup.Parser.Parser.NamespaceHtml
                , ParseSettings.htmlDefault);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(script1, script2, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            TagSet htmlTags = TagSet.Html();
            Org.Jsoup.Parser.Tag script3 = htmlTags.ValueOf("script", Org.Jsoup.Parser.Parser.NamespaceHtml, ParseSettings
                .htmlDefault);
            Org.Jsoup.Parser.Tag script4 = htmlTags.ValueOf("SCRIPT", Org.Jsoup.Parser.Parser.NamespaceHtml, ParseSettings
                .htmlDefault);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(script3, script4, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Trims() {
            Org.Jsoup.Parser.Tag p1 = Org.Jsoup.Parser.Tag.ValueOf("p");
            Org.Jsoup.Parser.Tag p2 = Org.Jsoup.Parser.Tag.ValueOf(" p ");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(p1, p2, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Equality() {
            Org.Jsoup.Parser.Tag p1 = Org.Jsoup.Parser.Tag.ValueOf("p");
            Org.Jsoup.Parser.Tag p2 = Org.Jsoup.Parser.Tag.ValueOf("p");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(p1, p2, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotSame(p1, p2, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // not same because Tag.valueOf creates new clone of the TagSet.Html, so changes don't clobber all
            TagSet html1 = TagSet.Html();
            TagSet html2 = TagSet.Html();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(html1, html2, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotSame(html1, html2, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Org.Jsoup.Parser.Tag p3 = html1.ValueOf("p", Org.Jsoup.Parser.Parser.NamespaceHtml);
            Org.Jsoup.Parser.Tag p4 = html1.ValueOf("p", Org.Jsoup.Parser.Parser.NamespaceHtml);
            Org.Jsoup.Parser.Tag p5 = html2.ValueOf("p", Org.Jsoup.Parser.Parser.NamespaceHtml);
            Org.Jsoup.Parser.Tag p6 = html2.ValueOf("p", Org.Jsoup.Parser.Parser.NamespaceHtml);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(p1, p3, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(p3, p4, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(p4, p5, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(p3, p4, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(p5, p6, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotSame(p3, p5, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void DivSemantics() {
            Org.Jsoup.Parser.Tag div = Org.Jsoup.Parser.Tag.ValueOf("div");
            NUnit.Framework.Assert.IsTrue(div.IsBlock());
            NUnit.Framework.Assert.IsFalse(div.IsInline());
            NUnit.Framework.Assert.IsTrue(div.IsKnownTag());
        }

        [NUnit.Framework.Test]
        public virtual void PSemantics() {
            Org.Jsoup.Parser.Tag p = Org.Jsoup.Parser.Tag.ValueOf("p");
            NUnit.Framework.Assert.IsTrue(p.IsKnownTag());
            NUnit.Framework.Assert.IsTrue(p.IsBlock());
            NUnit.Framework.Assert.IsFalse(p.IsInline());
        }

        [NUnit.Framework.Test]
        public virtual void BrSemantics() {
            Org.Jsoup.Parser.Tag br = Org.Jsoup.Parser.Tag.ValueOf("br");
            NUnit.Framework.Assert.IsTrue(br.IsInline());
            NUnit.Framework.Assert.IsFalse(br.IsBlock());
        }

        [NUnit.Framework.Test]
        public virtual void ImgSemantics() {
            Org.Jsoup.Parser.Tag img = Org.Jsoup.Parser.Tag.ValueOf("img");
            NUnit.Framework.Assert.IsTrue(img.IsInline());
            NUnit.Framework.Assert.IsTrue(img.IsSelfClosing());
            NUnit.Framework.Assert.IsFalse(img.IsBlock());
        }

        [NUnit.Framework.Test]
        public virtual void ButtonSemantics() {
            Org.Jsoup.Parser.Tag button = Org.Jsoup.Parser.Tag.ValueOf("button");
            NUnit.Framework.Assert.IsTrue(button.IsInline());
            NUnit.Framework.Assert.IsFalse(button.IsBlock());
            NUnit.Framework.Assert.IsTrue(button.Is(Org.Jsoup.Parser.Tag.TextBoundary));
            NUnit.Framework.Assert.IsTrue(button.IsKnownTag());
        }

        [NUnit.Framework.Test]
        public virtual void DefaultSemantics() {
            Org.Jsoup.Parser.Tag foo = Org.Jsoup.Parser.Tag.ValueOf("FOO");
            // not defined
            Org.Jsoup.Parser.Tag foo2 = Org.Jsoup.Parser.Tag.ValueOf("FOO");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(foo, foo2, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsFalse(foo.IsKnownTag());
            NUnit.Framework.Assert.IsTrue(foo.IsInline());
            NUnit.Framework.Assert.IsFalse(foo.IsBlock());
            NUnit.Framework.Assert.IsFalse(foo.Is(Org.Jsoup.Parser.Tag.InlineContainer));
            NUnit.Framework.Assert.IsFalse(foo.IsPreserveWhitespace());
        }

        [NUnit.Framework.Test]
        public virtual void ValueOfChecksNotNull() {
            NUnit.Framework.Assert.Catch<ArgumentException>(() => Org.Jsoup.Parser.Tag.ValueOf(null));
        }

        [NUnit.Framework.Test]
        public virtual void ValueOfChecksNotEmpty() {
            NUnit.Framework.Assert.Catch<ArgumentException>(() => Org.Jsoup.Parser.Tag.ValueOf(" "));
        }

        [NUnit.Framework.Test]
        public virtual void KnownTags() {
            NUnit.Framework.Assert.IsTrue(Org.Jsoup.Parser.Tag.IsKnownTag("div"));
            NUnit.Framework.Assert.IsFalse(Org.Jsoup.Parser.Tag.IsKnownTag("explain"));
        }

        [NUnit.Framework.Test]
        public virtual void KnownSvgNamespace() {
            Org.Jsoup.Parser.Tag svgHtml = Org.Jsoup.Parser.Tag.ValueOf("svg");
            // no namespace specified, defaults to html, so not the known tag
            Org.Jsoup.Parser.Tag svg = Org.Jsoup.Parser.Tag.ValueOf("svg", Org.Jsoup.Parser.Parser.NamespaceSvg, ParseSettings
                .htmlDefault);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceHtml, svgHtml.Namespace
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceSvg, svg.Namespace
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            NUnit.Framework.Assert.IsFalse(svgHtml.IsKnownTag());
            // generated
            NUnit.Framework.Assert.IsTrue(svg.IsKnownTag());
        }

        // known
        [NUnit.Framework.Test]
        public virtual void UnknownTagNamespace() {
            Org.Jsoup.Parser.Tag fooHtml = Org.Jsoup.Parser.Tag.ValueOf("foo");
            // no namespace specified, defaults to html
            Org.Jsoup.Parser.Tag foo = Org.Jsoup.Parser.Tag.ValueOf("foo", Org.Jsoup.Parser.Parser.NamespaceSvg, ParseSettings
                .htmlDefault);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceHtml, fooHtml.Namespace
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceSvg, foo.Namespace
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            NUnit.Framework.Assert.IsFalse(fooHtml.IsKnownTag());
            // generated
            NUnit.Framework.Assert.IsFalse(foo.IsKnownTag());
        }

        // generated
        [NUnit.Framework.Test]
        public virtual void CanSetOptions() {
            Org.Jsoup.Parser.Tag tag = new Org.Jsoup.Parser.Tag("foo", Org.Jsoup.Parser.Parser.NamespaceHtml);
            NUnit.Framework.Assert.IsFalse(tag.IsKnownTag());
            NUnit.Framework.Assert.IsFalse(tag.IsEmpty());
            tag.Set(Org.Jsoup.Parser.Tag.Void);
            NUnit.Framework.Assert.IsTrue(tag.IsEmpty());
            NUnit.Framework.Assert.IsTrue(tag.IsKnownTag());
        }

        [NUnit.Framework.Test]
        public virtual void TextBoundaryOption() {
            Org.Jsoup.Parser.Tag tag = new Org.Jsoup.Parser.Tag("foo", Org.Jsoup.Parser.Parser.NamespaceHtml);
            NUnit.Framework.Assert.IsFalse(tag.Is(Org.Jsoup.Parser.Tag.TextBoundary));
            tag.Set(Org.Jsoup.Parser.Tag.TextBoundary);
            NUnit.Framework.Assert.IsTrue(tag.Is(Org.Jsoup.Parser.Tag.TextBoundary));
            NUnit.Framework.Assert.IsTrue(tag.IsKnownTag());
        }

        [NUnit.Framework.Test]
        public virtual void UpdateNameAndNamespace() {
            Org.Jsoup.Parser.Tag tag = new Org.Jsoup.Parser.Tag("foo", Org.Jsoup.Parser.Parser.NamespaceHtml);
            tag.Name("bar").Namespace(Org.Jsoup.Parser.Parser.NamespaceSvg);
            tag.Set(Org.Jsoup.Parser.Tag.Block);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("bar", tag.Name(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceSvg, tag.Namespace
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            NUnit.Framework.Assert.IsTrue(tag.IsBlock());
            // properties are unchanged
            // test in a doc
            Document doc = Org.Jsoup.Jsoup.Parse("<foo>One</foo><foo>Two</foo>");
            Org.Jsoup.Parser.Tag foo = doc.ExpectFirst("foo").Tag();
            foo.Name("BAR");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<BAR>One</BAR><BAR>Two</BAR>", doc.Body().Html(
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        // is case-sensitive
        [NUnit.Framework.Test]
        public virtual void FormSubmittable() {
            // https://github.com/jhy/jsoup/issues/2323
            Org.Jsoup.Parser.Tag img = Org.Jsoup.Parser.Tag.ValueOf("img");
            Org.Jsoup.Parser.Tag input = Org.Jsoup.Parser.Tag.ValueOf("input");
            int imgOpts = img.options;
            int inputOpts = input.options;
            NUnit.Framework.Assert.IsFalse(img.IsFormSubmittable());
            NUnit.Framework.Assert.IsTrue(input.IsFormSubmittable());
            NUnit.Framework.Assert.AreEqual(imgOpts, img.options);
            NUnit.Framework.Assert.AreEqual(inputOpts, input.options);
        }

        [NUnit.Framework.Test]
        public virtual void ValidatesTextTagNames() {
            String[] validNames = new String[] { "x", "custom-data", "custom-ã", "widget_2", "prefix:name" };
            foreach (String name in validNames) {
                NUnit.Framework.Assert.IsTrue(new Org.Jsoup.Parser.Tag(name).Set(Org.Jsoup.Parser.Tag.Data).Is(Org.Jsoup.Parser.Tag
                    .Data));
                NUnit.Framework.Assert.IsTrue(new Org.Jsoup.Parser.Tag(name).Set(Org.Jsoup.Parser.Tag.RcData).Is(Org.Jsoup.Parser.Tag
                    .RcData));
            }
            String[] invalidNames = new String[] { "", "ã-custom", "x y", "x<y", "x>y", "x/y", "x\u0000y", "x\uFFFDy" };
            foreach (String name in invalidNames) {
                foreach (int textMode in new int[] { Org.Jsoup.Parser.Tag.Data, Org.Jsoup.Parser.Tag.RcData }) {
                    Org.Jsoup.Parser.Tag tag = new Org.Jsoup.Parser.Tag(name);
                    NUnit.Framework.Assert.Catch<ValidationException>(() => tag.Set(textMode), name);
                    NUnit.Framework.Assert.IsFalse(tag.Is(textMode));
                }
            }
            Org.Jsoup.Parser.Tag data = new Org.Jsoup.Parser.Tag("custom-data").Set(Org.Jsoup.Parser.Tag.Data);
            NUnit.Framework.Assert.Catch<ValidationException>(() => data.Name("x<y"));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("custom-data", data.Name(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void StableHashcode() {
            // tests that the hashcode is stable and suitable as a key
            HashSet<Org.Jsoup.Parser.Tag> tags = new HashSet<Org.Jsoup.Parser.Tag>();
            Org.Jsoup.Parser.Tag img = Org.Jsoup.Parser.Tag.ValueOf("img");
            Org.Jsoup.Parser.Tag IMG = Org.Jsoup.Parser.Tag.ValueOf("IMG");
            Org.Jsoup.Parser.Tag imgS = Org.Jsoup.Parser.Tag.ValueOf("img", Org.Jsoup.Parser.Parser.NamespaceSvg, ParseSettings
                .htmlDefault);
            NUnit.Framework.Assert.AreEqual(-2074969810, img.GetHashCode());
            NUnit.Framework.Assert.AreEqual(-2075954866, IMG.GetHashCode());
            NUnit.Framework.Assert.AreEqual(-292873947, imgS.GetHashCode());
            iText.Sharpen.Runtime.JavaSet.Add(tags, img);
            iText.Sharpen.Runtime.JavaSet.Add(tags, IMG);
            iText.Sharpen.Runtime.JavaSet.Add(tags, imgS);
            imgS.Set(Org.Jsoup.Parser.Tag.Block);
            NUnit.Framework.Assert.AreEqual(-292873947, imgS.GetHashCode());
            NUnit.Framework.Assert.IsTrue(tags.Contains(img));
            NUnit.Framework.Assert.IsTrue(tags.Contains(IMG));
            NUnit.Framework.Assert.IsTrue(tags.Contains(imgS));
        }

        [NUnit.Framework.Test]
        public virtual void Prefix() {
            Org.Jsoup.Parser.Tag img = Org.Jsoup.Parser.Tag.ValueOf("img");
            Org.Jsoup.Parser.Tag book = Org.Jsoup.Parser.Tag.ValueOf("bk:book");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", img.Prefix(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("bk", book.Prefix(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Localname() {
            Org.Jsoup.Parser.Tag img = Org.Jsoup.Parser.Tag.ValueOf("img");
            Org.Jsoup.Parser.Tag book = Org.Jsoup.Parser.Tag.ValueOf("bk:book");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("img", img.LocalName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("book", book.LocalName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ValueOfWithSettings() {
            Org.Jsoup.Parser.Tag img1 = Org.Jsoup.Parser.Tag.ValueOf("img", ParseSettings.htmlDefault);
            Org.Jsoup.Parser.Tag img2 = Org.Jsoup.Parser.Tag.ValueOf("IMG", ParseSettings.htmlDefault);
            Org.Jsoup.Parser.Tag img3 = Org.Jsoup.Parser.Tag.ValueOf("IMG", ParseSettings.preserveCase);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotSame(img1, img2, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // because we are creating new TagSets with html()
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotSame(img1, img3, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("IMG", img3.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("img", img1.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            TagSet tagSet = TagSet.Html();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(tagSet.ValueOf("img", Org.Jsoup.Parser.Parser.NamespaceHtml
                , ParseSettings.htmlDefault), tagSet.ValueOf("IMG", Org.Jsoup.Parser.Parser.NamespaceHtml, ParseSettings
                .htmlDefault), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotSame(tagSet.ValueOf("img", Org.Jsoup.Parser.Parser.NamespaceHtml
                ), tagSet.ValueOf("IMG", Org.Jsoup.Parser.Parser.NamespaceHtml), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Equals() {
            TagSet tags = TagSet.Html();
            Org.Jsoup.Parser.Tag p1 = tags.Get("p", Org.Jsoup.Parser.Parser.NamespaceHtml);
            Org.Jsoup.Parser.Tag p2 = p1.Clone();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(p1, p2, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotEquals(p1, tags, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            p2.@namespace = "Other";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotEquals(p1, p2, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            p2.@namespace = p1.@namespace;
            p2.tagName = "P";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotEquals(p1, p2, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            p2.tagName = p1.tagName;
            p2.normalName = "pp";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotEquals(p1, p2, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            p2.normalName = p1.normalName;
            p2.options = 0;
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotEquals(p1, p2, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            p2.options = p1.options;
        }
    }
}
