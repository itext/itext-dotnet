/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using Org.Jsoup.Helper;
using Org.Jsoup.Nodes;

namespace Org.Jsoup.Safety {
    [NUnit.Framework.Category("UnitTest")]
    public class SafelistTest {
        private const String TEST_TAG = "testTag";

        private const String TEST_ATTRIBUTE = "testAttribute";

        private const String TEST_SCHEME = "valid-scheme";

        private const String TEST_VALUE = TEST_SCHEME + "://testValue";

        [NUnit.Framework.Test]
        public virtual void TestCopyConstructor_noSideEffectOnTags() {
            Safelist safelist1 = Safelist.None().AddTags(TEST_TAG);
            Safelist safelist2 = new Safelist(safelist1);
            safelist1.AddTags("invalidTag");
            NUnit.Framework.Assert.IsFalse(safelist2.IsSafeTag("invalidTag"));
        }

        [NUnit.Framework.Test]
        public virtual void TestCopyConstructor_noSideEffectOnAttributes() {
            Safelist safelist1 = Safelist.None().AddAttributes(TEST_TAG, TEST_ATTRIBUTE);
            Safelist safelist2 = new Safelist(safelist1);
            safelist1.AddAttributes(TEST_TAG, "invalidAttribute");
            NUnit.Framework.Assert.IsFalse(safelist2.IsSafeAttribute(TEST_TAG, null, new Org.Jsoup.Nodes.Attribute("invalidAttribute"
                , TEST_VALUE)));
        }

        [NUnit.Framework.Test]
        public virtual void TestCopyConstructor_noSideEffectOnEnforcedAttributes() {
            Safelist safelist1 = Safelist.None().AddEnforcedAttribute(TEST_TAG, TEST_ATTRIBUTE, TEST_VALUE);
            Safelist safelist2 = new Safelist(safelist1);
            safelist1.AddEnforcedAttribute(TEST_TAG, TEST_ATTRIBUTE, "invalidValue");
            foreach (Org.Jsoup.Nodes.Attribute enforcedAttribute in safelist2.GetEnforcedAttributes(TEST_TAG)) {
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotEquals("invalidValue", enforcedAttribute.Value, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
            }
        }

        [NUnit.Framework.Test]
        public virtual void TestCopyConstructor_noSideEffectOnProtocols() {
            String invalidScheme = "invalid-scheme";
            Safelist safelist1 = Safelist.None().AddAttributes(TEST_TAG, TEST_ATTRIBUTE).AddProtocols(TEST_TAG, TEST_ATTRIBUTE
                , TEST_SCHEME);
            Safelist safelist2 = new Safelist(safelist1);
            safelist1.AddProtocols(TEST_TAG, TEST_ATTRIBUTE, invalidScheme);
            Org.Jsoup.Nodes.Attributes attributes = new Org.Jsoup.Nodes.Attributes();
            Org.Jsoup.Nodes.Attribute invalidAttribute = new Org.Jsoup.Nodes.Attribute(TEST_ATTRIBUTE, invalidScheme +
                 "://someValue");
            attributes.Put(invalidAttribute);
            Element invalidElement = new Element(Org.Jsoup.Parser.Tag.ValueOf(TEST_TAG), "", attributes);
            NUnit.Framework.Assert.IsFalse(safelist2.IsSafeAttribute(TEST_TAG, invalidElement, invalidAttribute));
        }

        [NUnit.Framework.Test]
        public virtual void IsSafeAttributeDoesNotModifyLiveAttribute() {
            Org.Jsoup.Nodes.Attributes attributes = new Org.Jsoup.Nodes.Attributes().Put("href", (String)"/foo");
            Element link = new Element(Org.Jsoup.Parser.Tag.ValueOf("a"), "https://example.com/", attributes);
            Org.Jsoup.Nodes.Attribute href = link.Attributes().Attribute("href");
            NUnit.Framework.Assert.IsNotNull(href);
            NUnit.Framework.Assert.IsTrue(Safelist.Basic().IsSafeAttribute("a", link, href));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("/foo", href.Value, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("/foo", link.Attr("href"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void EnforcedAttributeMatchesInputKeyCaseInsensitively() {
            Org.Jsoup.Nodes.Attribute rel = new Org.Jsoup.Nodes.Attribute("REL", "nofollow");
            Org.Jsoup.Nodes.Attributes attributes = new Org.Jsoup.Nodes.Attributes().Put(rel);
            Element link = new Element(Org.Jsoup.Parser.Tag.ValueOf("a"), "", attributes);
            NUnit.Framework.Assert.IsTrue(Safelist.Basic().IsSafeAttribute("a", link, rel));
        }

        [NUnit.Framework.Test]
        public virtual void NoscriptIsBlocked() {
            bool threw = false;
            Safelist safelist = null;
            try {
                safelist = Safelist.None().AddTags("NOSCRIPT");
            }
            catch (ValidationException validationException) {
                threw = true;
                NUnit.Framework.Assert.IsTrue(validationException.Message.Contains("unsupported"));
            }
            NUnit.Framework.Assert.IsTrue(threw);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(safelist, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }
    }
}
