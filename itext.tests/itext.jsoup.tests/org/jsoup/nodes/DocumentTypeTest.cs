/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;

namespace Org.Jsoup.Nodes {
    /// <summary>Tests for the DocumentType node</summary>
    /// <author>Jonathan Hedley, http://jonathanhedley.com/</author>
    public class DocumentTypeTest {
        [NUnit.Framework.Test]
        public virtual void ConstructorValidationOkWithBlankName() {
            new DocumentType("", "", "");
        }

        [NUnit.Framework.Test]
        public virtual void ConstructorValidationThrowsExceptionOnNulls() {
            NUnit.Framework.Assert.Catch<ArgumentException>(() => new DocumentType("html", null, null));
        }

        [NUnit.Framework.Test]
        public virtual void ConstructorValidationOkWithBlankPublicAndSystemIds() {
            new DocumentType("html", "", "");
        }

        [NUnit.Framework.Test]
        public virtual void OuterHtmlGeneration() {
            DocumentType html5 = new DocumentType("html", "", "");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<!doctype html>", html5.OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            DocumentType publicDocType = new DocumentType("html", "-//IETF//DTD HTML//", "");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<!DOCTYPE html PUBLIC \"-//IETF//DTD HTML//\">", publicDocType
                .OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            DocumentType systemDocType = new DocumentType("html", "", "http://www.ibm.com/data/dtd/v11/ibmxhtml1-transitional.dtd"
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<!DOCTYPE html SYSTEM \"http://www.ibm.com/data/dtd/v11/ibmxhtml1-transitional.dtd\">"
                , systemDocType.OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            DocumentType combo = new DocumentType("notHtml", "--public", "--system");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<!DOCTYPE notHtml PUBLIC \"--public\" \"--system\">", 
                combo.OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("notHtml", combo.Name(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("--public", combo.GetPublicId(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("--system", combo.GetSystemId(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestRoundTrip() {
            String @base = "<!DOCTYPE html>";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<!doctype html>", HtmlOutput(@base), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(@base, XmlOutput(@base), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            String publicDoc = "<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(publicDoc, HtmlOutput(publicDoc), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(publicDoc, XmlOutput(publicDoc), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            String systemDoc = "<!DOCTYPE html SYSTEM \"exampledtdfile.dtd\">";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(systemDoc, HtmlOutput(systemDoc), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(systemDoc, XmlOutput(systemDoc), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            String legacyDoc = "<!DOCTYPE html SYSTEM \"about:legacy-compat\">";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(legacyDoc, HtmlOutput(legacyDoc), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(legacyDoc, XmlOutput(legacyDoc), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // round trips internal subset in xml; dropped in html
            String internalSubset = "<!DOCTYPE svg SYSTEM \"example.dtd\" [<!ENTITY ns_extend \"http://ns.adobe.com/Extensibility/1.0/\">]>";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<!DOCTYPE svg SYSTEM \"example.dtd\">", HtmlOutput(internalSubset
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(internalSubset, XmlOutput(internalSubset), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            String emptySubset = "<!DOCTYPE root []>";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<!doctype root>", HtmlOutput(emptySubset), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(emptySubset, XmlOutput(emptySubset), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SystemIdentifierUsesSafeQuote() {
            // use a delimiter that does not occur in the system identifier
            String doubleQuote = "<!DOCTYPE root SYSTEM 'a\"b.dtd'>";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(doubleQuote, XmlOutput(doubleQuote), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            String singleQuote = "<!DOCTYPE root SYSTEM \"a'b.dtd\">";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(singleQuote, XmlOutput(singleQuote), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        private String HtmlOutput(String @in) {
            DocumentType type = (DocumentType)Org.Jsoup.Jsoup.Parse(@in).ChildNode(0);
            return type.OuterHtml();
        }

        private String XmlOutput(String @in) {
            return Org.Jsoup.Jsoup.Parse(@in, "", Org.Jsoup.Parser.Parser.XmlParser()).ChildNode(0).OuterHtml();
        }

        [NUnit.Framework.Test]
        public virtual void Attributes() {
            Document doc = Org.Jsoup.Jsoup.Parse("<!DOCTYPE html>");
            DocumentType doctype = doc.DocumentType();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("#doctype", doctype.NodeName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("html", doctype.Name(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("html", doctype.Attr("name"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", doctype.GetPublicId(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", doctype.GetSystemId(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            doc = Org.Jsoup.Jsoup.Parse("<!DOCTYPE notHtml PUBLIC \"--public\" \"--system\">");
            doctype = (DocumentType)doc.DocumentType();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("#doctype", doctype.NodeName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("nothtml", doctype.Name(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("nothtml", doctype.Attr("name"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("--public", doctype.GetPublicId(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("--system", doctype.GetSystemId(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }
    }
}
