/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using Org.Jsoup.Nodes;

namespace Org.Jsoup.Parser {
    [NUnit.Framework.Category("UnitTest")]
    public class TagSetTest {
        [NUnit.Framework.Test]
        public virtual void CanRetrieveNewTagsSensitive() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One</p></div>", "", Org.Jsoup.Parser.Parser.HtmlParser().Settings
                (ParseSettings.preserveCase));
            TagSet tags = doc.Parser().TagSet();
            // should be the full html set
            Org.Jsoup.Parser.Tag meta = tags.Get("meta", Org.Jsoup.Parser.Parser.NamespaceHtml);
            NUnit.Framework.Assert.IsNotNull(meta);
            NUnit.Framework.Assert.IsTrue(meta.IsKnownTag());
            Element p = doc.ExpectFirst("p");
            NUnit.Framework.Assert.IsTrue(p.Tag().IsKnownTag());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(tags.Get("FOO", Org.Jsoup.Parser.Parser.NamespaceHtml
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            p.TagName("FOO");
            Org.Jsoup.Parser.Tag foo = p.Tag();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("FOO", foo.Name(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("foo", foo.NormalName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceHtml, foo.Namespace
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            NUnit.Framework.Assert.IsFalse(foo.IsKnownTag());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(foo, tags.Get("FOO", Org.Jsoup.Parser.Parser.NamespaceHtml
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(foo, tags.ValueOf("FOO", Org.Jsoup.Parser.Parser.NamespaceHtml
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(tags.Get("FOO", "SomeOtherNamespace"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CanRetrieveNewTagsInsensitive() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One</p></div>");
            TagSet tags = doc.Parser().TagSet();
            // should be the full html set
            Org.Jsoup.Parser.Tag meta = tags.Get("meta", Org.Jsoup.Parser.Parser.NamespaceHtml);
            NUnit.Framework.Assert.IsNotNull(meta);
            NUnit.Framework.Assert.IsTrue(meta.IsKnownTag());
            Element p = doc.ExpectFirst("p");
            NUnit.Framework.Assert.IsTrue(p.Tag().IsKnownTag());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(tags.Get("FOO", Org.Jsoup.Parser.Parser.NamespaceHtml
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            p.TagName("FOO");
            Org.Jsoup.Parser.Tag foo = p.Tag();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("foo", foo.Name(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("foo", foo.NormalName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceHtml, foo.Namespace
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            NUnit.Framework.Assert.IsFalse(foo.IsKnownTag());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(foo, tags.Get("foo", Org.Jsoup.Parser.Parser.NamespaceHtml
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(foo, tags.ValueOf("FOO", Org.Jsoup.Parser.Parser.NamespaceHtml
                , doc.Parser().Settings()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(tags.Get("foo", "SomeOtherNamespace"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SupplyCustomTagSet() {
            TagSet tags = TagSet.Html();
            tags.ValueOf("custom", Org.Jsoup.Parser.Parser.NamespaceHtml).Set(Org.Jsoup.Parser.Tag.PreserveWhitespace)
                .Set(Org.Jsoup.Parser.Tag.Block);
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser().TagSet(tags);
            Document doc = Org.Jsoup.Jsoup.Parse("<body><custom>\n\nFoo\n Bar</custom></body>", parser);
            Element custom = doc.ExpectFirst("custom");
            NUnit.Framework.Assert.IsTrue(custom.Tag().IsPreserveWhitespace());
            NUnit.Framework.Assert.IsTrue(custom.Tag().IsBlock());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<custom>\n" + "\n" + "Foo\n" + " Bar" + "</custom>"
                , custom.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void KnownTags() {
            // tests that tags explicitly inserted via .add are 'known'; those that come implicitly via valueOf are not
            TagSet tags = TagSet.Html();
            Org.Jsoup.Parser.Tag custom = new Org.Jsoup.Parser.Tag("custom");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("custom", custom.Name(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceHtml, custom.Namespace
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            NUnit.Framework.Assert.IsFalse(custom.IsKnownTag());
            // not yet
            Org.Jsoup.Parser.Tag br = tags.Get("br", Org.Jsoup.Parser.Parser.NamespaceHtml);
            NUnit.Framework.Assert.IsNotNull(br);
            NUnit.Framework.Assert.IsTrue(br.IsKnownTag());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(br, tags.ValueOf("br", Org.Jsoup.Parser.Parser.NamespaceHtml
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            Org.Jsoup.Parser.Tag foo = tags.ValueOf("foo", Org.Jsoup.Parser.Parser.NamespaceHtml);
            NUnit.Framework.Assert.IsFalse(foo.IsKnownTag());
            tags.Add(custom);
            NUnit.Framework.Assert.IsTrue(custom.IsKnownTag());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(custom, tags.Get("custom", Org.Jsoup.Parser.Parser
                .NamespaceHtml), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(custom, tags.ValueOf("custom", Org.Jsoup.Parser.Parser
                .NamespaceHtml), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Org.Jsoup.Parser.Tag capCustom = tags.ValueOf("Custom", Org.Jsoup.Parser.Parser.NamespaceHtml);
            NUnit.Framework.Assert.IsTrue(capCustom.IsKnownTag());
            // cloned from a known tag, so is still known
            // known if set or clear called
            Org.Jsoup.Parser.Tag c1 = new Org.Jsoup.Parser.Tag("bar");
            NUnit.Framework.Assert.IsFalse(c1.IsKnownTag());
            c1.Set(Org.Jsoup.Parser.Tag.Block);
            NUnit.Framework.Assert.IsTrue(c1.IsKnownTag());
            c1.Clear(Org.Jsoup.Parser.Tag.Block);
            NUnit.Framework.Assert.IsTrue(c1.IsKnownTag());
            c1.Clear(Org.Jsoup.Parser.Tag.Known);
            NUnit.Framework.Assert.IsFalse(c1.IsKnownTag());
        }

        [NUnit.Framework.Test]
        public virtual void CanCustomizeAll() {
            TagSet tags = TagSet.Html();
            tags.OnNewTag((tag) => tag.Set(Org.Jsoup.Parser.Tag.SelfClose));
            NUnit.Framework.Assert.IsTrue(tags.Get("script", Org.Jsoup.Parser.Parser.NamespaceHtml).Is(Org.Jsoup.Parser.Tag
                .SelfClose));
            NUnit.Framework.Assert.IsTrue(tags.ValueOf("SCRIPT", Org.Jsoup.Parser.Parser.NamespaceHtml).Is(Org.Jsoup.Parser.Tag
                .SelfClose));
            NUnit.Framework.Assert.IsTrue(tags.ValueOf("custom", Org.Jsoup.Parser.Parser.NamespaceHtml).Is(Org.Jsoup.Parser.Tag
                .SelfClose));
            Org.Jsoup.Parser.Tag foo = new Org.Jsoup.Parser.Tag("foo", Org.Jsoup.Parser.Parser.NamespaceHtml);
            NUnit.Framework.Assert.IsFalse(foo.Is(Org.Jsoup.Parser.Tag.SelfClose));
            tags.Add(foo);
            NUnit.Framework.Assert.IsTrue(foo.Is(Org.Jsoup.Parser.Tag.SelfClose));
        }

        [NUnit.Framework.Test]
        public virtual void CanCustomizeSome() {
            TagSet tags = TagSet.Html();
            tags.OnNewTag((tag) => {
                if (!tag.IsKnownTag()) {
                    tag.Set(Org.Jsoup.Parser.Tag.SelfClose);
                }
            }
            );
            NUnit.Framework.Assert.IsFalse(tags.ValueOf("script", Org.Jsoup.Parser.Parser.NamespaceHtml).Is(Org.Jsoup.Parser.Tag
                .SelfClose));
            NUnit.Framework.Assert.IsFalse(tags.ValueOf("SCRIPT", Org.Jsoup.Parser.Parser.NamespaceHtml).Is(Org.Jsoup.Parser.Tag
                .SelfClose));
            NUnit.Framework.Assert.IsTrue(tags.ValueOf("custom-tag", Org.Jsoup.Parser.Parser.NamespaceHtml).Is(Org.Jsoup.Parser.Tag
                .SelfClose));
        }

        [NUnit.Framework.Test]
        public virtual void CanParseWithCustomization() {
            // really would use tag.valueOf("script"); just a test example here
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.TagSet().OnNewTag((tag) => {
                if (tag.NormalName().Equals("script")) {
                    tag.Set(Org.Jsoup.Parser.Tag.SelfClose);
                }
            }
            );
            Document doc = Org.Jsoup.Jsoup.Parse("<script />Text", parser);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html>\n <head>\n  <script></script>\n </head>\n <body>Text</body>\n</html>"
                , doc.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        // self closing bit still produces valid HTML
        [NUnit.Framework.Test]
        public virtual void CanParseWithGeneralCustomization() {
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.TagSet().OnNewTag((tag) => {
                if (!tag.IsKnownTag()) {
                    tag.Set(Org.Jsoup.Parser.Tag.SelfClose);
                }
            }
            );
            Document doc = Org.Jsoup.Jsoup.Parse("<custom-data />Bar <script />Text", parser);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<custom-data></custom-data>Bar\n<script>Text</script>"
                , doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void CustomTextBoundaryTagsAffectTextExtraction() {
            TagSet tags = TagSet.Html();
            tags.ValueOf("custom-widget", Org.Jsoup.Parser.Parser.NamespaceHtml).Set(Org.Jsoup.Parser.Tag.TextBoundary
                );
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser().TagSet(tags);
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One<custom-widget>Two</custom-widget>Three</p>", parser);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One Two Three", doc.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("OneTwoThree", doc.WholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SupportsMultipleCustomizers() {
            TagSet tags = TagSet.Html();
            tags.OnNewTag((tag) => {
                if (tag.NormalName().Equals("script")) {
                    tag.Set(Org.Jsoup.Parser.Tag.SelfClose);
                }
            }
            );
            tags.OnNewTag((tag) => {
                if (!tag.IsKnownTag()) {
                    tag.Set(Org.Jsoup.Parser.Tag.RcData);
                }
            }
            );
            NUnit.Framework.Assert.IsTrue(tags.ValueOf("script", Org.Jsoup.Parser.Parser.NamespaceHtml).Is(Org.Jsoup.Parser.Tag
                .SelfClose));
            NUnit.Framework.Assert.IsFalse(tags.ValueOf("script", Org.Jsoup.Parser.Parser.NamespaceHtml).Is(Org.Jsoup.Parser.Tag
                .RcData));
            NUnit.Framework.Assert.IsTrue(tags.ValueOf("custom-tag", Org.Jsoup.Parser.Parser.NamespaceHtml).Is(Org.Jsoup.Parser.Tag
                .RcData));
        }

        [NUnit.Framework.Test]
        public virtual void CustomizersArePreservedInSource() {
            TagSet source = TagSet.Html();
            source.OnNewTag((tag) => tag.Set(Org.Jsoup.Parser.Tag.RcData));
            TagSet copy = new TagSet(source);
            NUnit.Framework.Assert.IsTrue(copy.ValueOf("script", Org.Jsoup.Parser.Parser.NamespaceHtml).Is(Org.Jsoup.Parser.Tag
                .RcData));
            NUnit.Framework.Assert.IsTrue(source.ValueOf("script", Org.Jsoup.Parser.Parser.NamespaceHtml).Is(Org.Jsoup.Parser.Tag
                .RcData));
            copy.OnNewTag((tag) => tag.Set(Org.Jsoup.Parser.Tag.Void));
            NUnit.Framework.Assert.IsTrue(copy.ValueOf("custom-tag", Org.Jsoup.Parser.Parser.NamespaceHtml).Is(Org.Jsoup.Parser.Tag
                .Void));
            NUnit.Framework.Assert.IsFalse(source.ValueOf("custom-tag", Org.Jsoup.Parser.Parser.NamespaceHtml).Is(Org.Jsoup.Parser.Tag
                .Void));
        }

        [NUnit.Framework.Test]
        public virtual void CopyPullThroughDoesNotMutateSource() {
            TagSet source = TagSet.Html();
            TagSet copy = new TagSet(source);
            int sourceNamespacesBefore = TagSetTest.TagSetNamespaceCount(source);
            NUnit.Framework.Assert.IsNotNull(copy.Get("div", Org.Jsoup.Parser.Parser.NamespaceHtml));
            int sourceNamespacesAfter = TagSetTest.TagSetNamespaceCount(source);
            NUnit.Framework.Assert.AreEqual(sourceNamespacesBefore, sourceNamespacesAfter);
        }

        [NUnit.Framework.Test]
        public virtual void CopyPullWithCustomizerThroughDoesNotMutateSource() {
            TagSet source = TagSet.Html();
            TagSet copy = new TagSet(source);
            iText.Sharpen.Runtime.JavaAtomicInteger sourceAdds = new iText.Sharpen.Runtime.JavaAtomicInteger();
            source.OnNewTag((tag) => sourceAdds.IncrementAndGet());
            NUnit.Framework.Assert.IsNotNull(copy.Get("div", Org.Jsoup.Parser.Parser.NamespaceHtml));
            NUnit.Framework.Assert.AreEqual(0, sourceAdds.Get());
        }

        private static int TagSetNamespaceCount(TagSet tagSet) {
            System.Reflection.FieldInfo tagsField = typeof(TagSet).GetField("tags",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            return ((System.Collections.ICollection)tagsField.GetValue(tagSet)).Count;
        }

    }
}
