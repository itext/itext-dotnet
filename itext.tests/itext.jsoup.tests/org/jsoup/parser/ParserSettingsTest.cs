/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Globalization;
using Org.Jsoup;

namespace Org.Jsoup.Parser {
    public class ParserSettingsTest {
        [MultiLocaleExtension.MultiLocaleTest]
        public virtual void CaseSupport(CultureInfo locale) {
            System.Threading.Thread.CurrentThread.CurrentUICulture = locale;
            ParseSettings bothOn = new ParseSettings(true, true);
            ParseSettings bothOff = new ParseSettings(false, false);
            ParseSettings tagOn = new ParseSettings(true, false);
            ParseSettings attrOn = new ParseSettings(false, true);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("IMG", bothOn.NormalizeTag("IMG"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("ID", bothOn.NormalizeAttribute("ID"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("img", bothOff.NormalizeTag("IMG"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("id", bothOff.NormalizeAttribute("ID"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("IMG", tagOn.NormalizeTag("IMG"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("id", tagOn.NormalizeAttribute("ID"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("img", attrOn.NormalizeTag("IMG"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("ID", attrOn.NormalizeAttribute("ID"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [MultiLocaleExtension.MultiLocaleTest]
        public virtual void AttributeCaseNormalization(CultureInfo locale) {
            System.Threading.Thread.CurrentThread.CurrentUICulture = locale;
            ParseSettings parseSettings = new ParseSettings(false, false);
            String normalizedAttribute = parseSettings.NormalizeAttribute("HIDDEN");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("hidden", normalizedAttribute, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [MultiLocaleExtension.MultiLocaleTest]
        public virtual void AttributesCaseNormalization(CultureInfo locale) {
            System.Threading.Thread.CurrentThread.CurrentUICulture = locale;
            ParseSettings parseSettings = new ParseSettings(false, false);
            Org.Jsoup.Nodes.Attributes attributes = new Org.Jsoup.Nodes.Attributes();
            attributes.Put("ITEM", (String)"1");
            parseSettings.NormalizeAttributes(attributes);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("item", attributes.AsList()[0].Key, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }
    }
}
