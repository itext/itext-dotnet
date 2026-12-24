/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using Org.Jsoup.Parser;

namespace Org.Jsoup.Nodes {
    [NUnit.Framework.Category("UnitTest")]
    public class AttributeTest {
        [NUnit.Framework.Test]
        public virtual void Html() {
            Org.Jsoup.Nodes.Attribute attr = new Org.Jsoup.Nodes.Attribute("key", "value &");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("key=\"value &amp;\"", attr.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(attr.Html(), attr.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HtmlWithLtAndGtInValue() {
            Org.Jsoup.Nodes.Attribute attr = new Org.Jsoup.Nodes.Attribute("key", "<value>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("key=\"&lt;value&gt;\"", attr.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestWithSupplementaryCharacterInAttributeKeyAndValue() {
            String s = new String(iText.Sharpen.Runtime.JavaCharacter.ToChars(135361));
            Org.Jsoup.Nodes.Attribute attr = new Org.Jsoup.Nodes.Attribute(s, "A" + s + "B");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(s + "=\"A" + s + "B\"", attr.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(attr.Html(), attr.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ValidatesKeysNotEmpty() {
            NUnit.Framework.Assert.Catch<ArgumentException>(() => new Org.Jsoup.Nodes.Attribute(" ", "Check"));
        }

        [NUnit.Framework.Test]
        public virtual void ValidatesKeysNotEmptyViaSet() {
            NUnit.Framework.Assert.Catch<ArgumentException>(() => {
                Org.Jsoup.Nodes.Attribute attr = new Org.Jsoup.Nodes.Attribute("One", "Check");
                attr.SetKey(" ");
            }
            );
        }

        [NUnit.Framework.Test]
        public virtual void BooleanAttributesAreEmptyStringValues() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div hidden>");
            Org.Jsoup.Nodes.Attributes attributes = doc.Body().Child(0).Attributes();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", attributes.Get("hidden"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Org.Jsoup.Nodes.Attribute first = iText.Sharpen.Runtime.JavaCollections.Iterator(attributes).Next();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("hidden", first.Key, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", first.Value, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsFalse(first.HasDeclaredValue());
            NUnit.Framework.Assert.IsTrue(Org.Jsoup.Nodes.Attribute.IsBooleanAttribute(first.Key));
        }

        [NUnit.Framework.Test]
        public virtual void SettersOnOrphanAttribute() {
            Org.Jsoup.Nodes.Attribute attr = new Org.Jsoup.Nodes.Attribute("one", "two");
            attr.SetKey("three");
            String oldVal = attr.SetValue((String)"four");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("two", oldVal, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("three", attr.Key, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("four", attr.Value, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(attr.parent, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SettersAfterParentRemoval() {
            // tests key and value set on a retained attribute after disconnected from parent
            Org.Jsoup.Nodes.Attributes attrs = new Org.Jsoup.Nodes.Attributes();
            attrs.Put("foo", (String)"bar");
            Org.Jsoup.Nodes.Attribute attr = attrs.Attribute("foo");
            NUnit.Framework.Assert.IsNotNull(attr);
            attrs.Remove("foo");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("foo", attr.Key, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("bar", attr.Value, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            attr.SetKey("new");
            attr.SetValue((String)"newer");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("new", attr.Key, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("newer", attr.Value, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HasValue() {
            Org.Jsoup.Nodes.Attribute a1 = new Org.Jsoup.Nodes.Attribute("one", "");
            Org.Jsoup.Nodes.Attribute a2 = new Org.Jsoup.Nodes.Attribute("two", null);
            Org.Jsoup.Nodes.Attribute a3 = new Org.Jsoup.Nodes.Attribute("thr", "thr");
            NUnit.Framework.Assert.IsTrue(a1.HasDeclaredValue());
            NUnit.Framework.Assert.IsFalse(a2.HasDeclaredValue());
            NUnit.Framework.Assert.IsTrue(a3.HasDeclaredValue());
        }

        [NUnit.Framework.Test]
        public virtual void CanSetValueToNull() {
            Org.Jsoup.Nodes.Attribute attr = new Org.Jsoup.Nodes.Attribute("one", "val");
            String oldVal = attr.SetValue(null);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("one", attr.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("val", oldVal, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            oldVal = attr.SetValue((String)"foo");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", oldVal, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        // string, not null
        [NUnit.Framework.Test]
        public virtual void BooleanAttributesAreNotCaseSensitive() {
            // https://github.com/jhy/jsoup/issues/1656
            NUnit.Framework.Assert.IsTrue(Org.Jsoup.Nodes.Attribute.IsBooleanAttribute("required"));
            NUnit.Framework.Assert.IsTrue(Org.Jsoup.Nodes.Attribute.IsBooleanAttribute("REQUIRED"));
            NUnit.Framework.Assert.IsTrue(Org.Jsoup.Nodes.Attribute.IsBooleanAttribute("rEQUIREd"));
            NUnit.Framework.Assert.IsFalse(Org.Jsoup.Nodes.Attribute.IsBooleanAttribute("random string"));
            String html = "<a href=autofocus REQUIRED>One</a>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<a href=\"autofocus\" required>One</a>", doc.SelectFirst
                ("a").OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Document doc2 = Org.Jsoup.Jsoup.Parse(html, Org.Jsoup.Parser.Parser.HtmlParser().Settings(ParseSettings.preserveCase
                ));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<a href=\"autofocus\" REQUIRED>One</a>", doc2.SelectFirst
                ("a").OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void OrphanNamespace() {
            Org.Jsoup.Nodes.Attribute attr = new Org.Jsoup.Nodes.Attribute("one", "two");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", attr.Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }
    }
}
