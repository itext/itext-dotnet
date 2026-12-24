/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;

namespace Org.Jsoup.Nodes {
    /// <summary>Tests for the DocumentType node</summary>
    /// <author>Jonathan Hedley, http://jonathanhedley.com/</author>
    [NUnit.Framework.Category("UnitTest")]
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
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!doctype html>", html5.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            DocumentType publicDocType = new DocumentType("html", "-//IETF//DTD HTML//", "");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!DOCTYPE html PUBLIC \"-//IETF//DTD HTML//\">"
                , publicDocType.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            DocumentType systemDocType = new DocumentType("html", "", "http://www.ibm.com/data/dtd/v11/ibmxhtml1-transitional.dtd"
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!DOCTYPE html SYSTEM \"http://www.ibm.com/data/dtd/v11/ibmxhtml1-transitional.dtd\">"
                , systemDocType.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            DocumentType combo = new DocumentType("notHtml", "--public", "--system");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!DOCTYPE notHtml PUBLIC \"--public\" \"--system\">"
                , combo.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("notHtml", combo.Name(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("--public", combo.GetPublicId(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("--system", combo.GetSystemId(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestRoundTrip() {
            String @base = "<!DOCTYPE html>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!doctype html>", HtmlOutput(@base), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(@base, XmlOutput(@base), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            String publicDoc = "<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(publicDoc, HtmlOutput(publicDoc), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(publicDoc, XmlOutput(publicDoc), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            String systemDoc = "<!DOCTYPE html SYSTEM \"exampledtdfile.dtd\">";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(systemDoc, HtmlOutput(systemDoc), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(systemDoc, XmlOutput(systemDoc), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            String legacyDoc = "<!DOCTYPE html SYSTEM \"about:legacy-compat\">";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(legacyDoc, HtmlOutput(legacyDoc), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(legacyDoc, XmlOutput(legacyDoc), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // round trips internal subset in xml; dropped in html
            String internalSubset = "<!DOCTYPE svg SYSTEM \"example.dtd\" [<!ENTITY ns_extend \"http://ns.adobe.com/Extensibility/1.0/\">]>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!DOCTYPE svg SYSTEM \"example.dtd\">", HtmlOutput
                (internalSubset), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(internalSubset, XmlOutput(internalSubset), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            String emptySubset = "<!DOCTYPE root []>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!doctype root>", HtmlOutput(emptySubset), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(emptySubset, XmlOutput(emptySubset), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SystemIdentifierUsesSafeQuote() {
            // use a delimiter that does not occur in the system identifier
            String doubleQuote = "<!DOCTYPE root SYSTEM 'a\"b.dtd'>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(doubleQuote, XmlOutput(doubleQuote), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            String singleQuote = "<!DOCTYPE root SYSTEM \"a'b.dtd\">";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(singleQuote, XmlOutput(singleQuote), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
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
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#doctype", doctype.NodeName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("html", doctype.Name(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("html", doctype.Attr("name"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", doctype.GetPublicId(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", doctype.GetSystemId(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            doc = Org.Jsoup.Jsoup.Parse("<!DOCTYPE notHtml PUBLIC \"--public\" \"--system\">");
            doctype = (DocumentType)doc.DocumentType();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#doctype", doctype.NodeName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("nothtml", doctype.Name(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("nothtml", doctype.Attr("name"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("--public", doctype.GetPublicId(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("--system", doctype.GetSystemId(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }
    }
}
