/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Globalization;
using Org.Jsoup;

namespace Org.Jsoup.Parser {
    [NUnit.Framework.Category("UnitTest")]
    public class ParserSettingsTest {
        [MultiLocaleExtension.MultiLocaleTest]
        public virtual void CaseSupport(CultureInfo locale) {
            System.Threading.Thread.CurrentThread.CurrentUICulture = locale;
            ParseSettings bothOn = new ParseSettings(true, true);
            ParseSettings bothOff = new ParseSettings(false, false);
            ParseSettings tagOn = new ParseSettings(true, false);
            ParseSettings attrOn = new ParseSettings(false, true);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("IMG", bothOn.NormalizeTag("IMG"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("ID", bothOn.NormalizeAttribute("ID"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("img", bothOff.NormalizeTag("IMG"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("id", bothOff.NormalizeAttribute("ID"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("IMG", tagOn.NormalizeTag("IMG"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("id", tagOn.NormalizeAttribute("ID"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("img", attrOn.NormalizeTag("IMG"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("ID", attrOn.NormalizeAttribute("ID"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [MultiLocaleExtension.MultiLocaleTest]
        public virtual void AttributeCaseNormalization(CultureInfo locale) {
            System.Threading.Thread.CurrentThread.CurrentUICulture = locale;
            ParseSettings parseSettings = new ParseSettings(false, false);
            String normalizedAttribute = parseSettings.NormalizeAttribute("HIDDEN");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("hidden", normalizedAttribute, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [MultiLocaleExtension.MultiLocaleTest]
        public virtual void AttributesCaseNormalization(CultureInfo locale) {
            System.Threading.Thread.CurrentThread.CurrentUICulture = locale;
            ParseSettings parseSettings = new ParseSettings(false, false);
            Org.Jsoup.Nodes.Attributes attributes = new Org.Jsoup.Nodes.Attributes();
            attributes.Put("ITEM", (String)"1");
            parseSettings.NormalizeAttributes(attributes);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("item", attributes.AsList()[0].Key, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }
    }
}
