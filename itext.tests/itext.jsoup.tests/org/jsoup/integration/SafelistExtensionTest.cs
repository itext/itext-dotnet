/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using Org.Jsoup;
using Org.Jsoup.Nodes;
using Org.Jsoup.Safety;

namespace Org.Jsoup.Integration {
    /// <summary>Check that we can extend Safelist methods</summary>
    [NUnit.Framework.Category("IntegrationTest")]
    public class SafelistExtensionTest {
        [NUnit.Framework.Test]
        public virtual void CanCustomizeSafeTests() {
            SafelistExtensionTest.OpenSafelist openSafelist = new SafelistExtensionTest.OpenSafelist(Safelist.Relaxed(
                ));
            Safelist safelist = Safelist.Relaxed();
            String html = "<p><opentag openattr>Hello</opentag></p>";
            String openClean = Org.Jsoup.Jsoup.Clean(html, openSafelist);
            String clean = Org.Jsoup.Jsoup.Clean(html, safelist);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p><opentag openattr=\"\">Hello</opentag></p>", 
                TextUtil.StripNewlines(openClean), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>Hello</p>", clean, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        // passes tags and attributes starting with "open"
        private class OpenSafelist : Safelist {
            public OpenSafelist(Safelist safelist)
                : base(safelist) {
            }

            public override bool IsSafeAttribute(String tagName, Element el, Org.Jsoup.Nodes.Attribute attr) {
                if (attr.Key.StartsWith("open", System.StringComparison.Ordinal)) {
                    return true;
                }
                return base.IsSafeAttribute(tagName, el, attr);
            }

            public override bool IsSafeTag(String tag) {
                if (tag.StartsWith("open", System.StringComparison.Ordinal)) {
                    return true;
                }
                return base.IsSafeTag(tag);
            }
        }
    }
}
