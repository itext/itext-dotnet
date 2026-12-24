/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using Org.Jsoup;
using Org.Jsoup.Integration;
using Org.Jsoup.Parser;
using Org.Jsoup.Select;

namespace Org.Jsoup.Nodes {
    /// <summary>Tests for Document.</summary>
    /// <author>Jonathan Hedley, jonathan@hedley.net</author>
    [NUnit.Framework.Category("UnitTest")]
    public class DocumentTest {
        private const String charsetUtf8 = "UTF-8";

        private const String charsetIso8859 = "ISO-8859-1";

        [NUnit.Framework.Test]
        public virtual void SetTextPreservesDocumentStructure() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>Hello</p>");
            doc.Text("Replaced");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Replaced", doc.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Replaced", doc.Body().Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(1, doc.Select("head").Count);
        }

        [NUnit.Framework.Test]
        public virtual void TestTitles() {
            Document noTitle = Org.Jsoup.Jsoup.Parse("<p>Hello</p>");
            Document withTitle = Org.Jsoup.Jsoup.Parse("<title>First</title><title>Ignore</title><p>Hello</p>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", noTitle.Title(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            noTitle.Title("Hello");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello", noTitle.Title(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello", noTitle.Select("title").First().Text(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("First", withTitle.Title(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            withTitle.Title("Hello");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello", withTitle.Title(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello", withTitle.Select("title").First().Text(
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            Document normaliseTitle = Org.Jsoup.Jsoup.Parse("<title>   Hello\nthere   \n   now   \n");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello there now", normaliseTitle.Title(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestOutputEncoding() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p title=π>π & < > </p>");
            // default is utf-8
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p title=\"π\">π &amp; &lt; &gt;</p>", doc.Body
                ().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("UTF-8", iText.Sharpen.Runtime.JavaCharsets.Name
                (doc.GetOutputSettings().Charset()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            doc.GetOutputSettings().Charset("ascii");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Entities.EscapeMode.@base, doc.GetOutputSettings
                ().EscapeMode(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p title=\"&#x3c0;\">&#x3c0; &amp; &lt; &gt;</p>"
                , doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            doc.GetOutputSettings().EscapeMode(Entities.EscapeMode.extended);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p title=\"&pi;\">&pi; &amp; &lt; &gt;</p>", doc
                .Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestXhtmlReferences() {
            Document doc = Org.Jsoup.Jsoup.Parse("&lt; &gt; &amp; &quot; &apos; &times;");
            doc.GetOutputSettings().EscapeMode(Entities.EscapeMode.xhtml);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("&lt; &gt; &amp; \" ' ×", doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestNormalisesStructure() {
            Document doc = Org.Jsoup.Jsoup.Parse("<html><head><script>one</script><noscript><p>two</p></noscript></head><body><p>three</p></body><p>four</p></html>"
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head><script>one</script><noscript><p>two</p></noscript></head><body><p>three</p><p>four</p></body></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        // ^ noscript content gets round-tripped correctly
        [NUnit.Framework.Test]
        public virtual void AccessorsWillNormalizeStructure() {
            Document doc = new Document("");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", doc.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element body = doc.Body();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("body", body.TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element head = doc.Head();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("head", head.TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head></head><body></body></html>", TextUtil
                .StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void AccessorsAreCaseInsensitive() {
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser().Settings(ParseSettings.preserveCase);
            Document doc = parser.ParseInput("<!DOCTYPE html><HTML><HEAD><TITLE>SHOUTY</TITLE></HEAD><BODY>HELLO</BODY></HTML>"
                , "");
            Element body = doc.Body();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("BODY", body.TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("body", body.NormalName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element head = doc.Head();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("HEAD", head.TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("body", body.NormalName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element root = doc.SelectFirst("html");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("HTML", root.TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("html", root.NormalName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("SHOUTY", doc.Title(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestClone() {
            Document doc = Org.Jsoup.Jsoup.Parse("<title>Hello</title> <p>One<p>Two");
            Document clone = ((Document)doc.Clone());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotSame(doc, clone, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsTrue(doc.HasSameValue(clone));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(doc.Parser(), clone.Parser(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotSame(doc.GetOutputSettings(), clone.GetOutputSettings
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head><title>Hello</title></head><body><p>One</p><p>Two</p></body></html>"
                , TextUtil.StripNewlines(clone.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            clone.Title("Hello there");
            NUnit.Framework.Assert.IsFalse(doc.HasSameValue(clone));
            clone.ExpectFirst("p").Text("One more").Attr("id", "1");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head><title>Hello there</title></head><body><p id=\"1\">One more</p><p>Two</p></body></html>"
                , TextUtil.StripNewlines(clone.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head><title>Hello</title></head><body><p>One</p><p>Two</p></body></html>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestBasicIndent() {
            Document doc = Org.Jsoup.Jsoup.Parse("<title>Hello</title> <p>One\n<p>Two\n");
            String expect = "<html>\n <head>\n  <title>Hello</title>\n </head>\n <body>\n  <p>One</p>\n  <p>Two</p>\n </body>\n</html>";
            String html = doc.Html();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expect, html, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestClonesDeclarations() {
            Document doc = Org.Jsoup.Jsoup.Parse("<!DOCTYPE html><html><head><title>Doctype test");
            Document clone = ((Document)doc.Clone());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(doc.Html(), clone.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!doctype html><html><head><title>Doctype test</title></head><body></body></html>"
                , TextUtil.StripNewlines(clone.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestLocation() {
            // tests location vs base href
            FileInfo @in = Org.Jsoup.Integration.ParseTest.GetFile("/htmltests/basehref.html");
            Document doc = Org.Jsoup.Jsoup.Parse(@in, (String)"UTF-8", "http://example.com/");
            String location = doc.Location();
            String baseUri = doc.BaseUri();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/", location, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("https://example.com/path/file.html?query", baseUri
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("./anotherfile.html", doc.ExpectFirst("a").Attr(
                "href"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("https://example.com/path/anotherfile.html", doc
                .ExpectFirst("a").Attr("abs:href"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestLocationFromString() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>Hello");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", doc.Location(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestHtmlAndXmlSyntax() {
            String h = "<!DOCTYPE html><body><img async checked='checked' src='&<>\"'>&lt;&gt;&amp;&quot;<foo />bar";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.TagSet().ValueOf("foo", Org.Jsoup.Parser.Parser.NamespaceHtml).Set(Org.Jsoup.Parser.Tag.SelfClose);
            // customize foo to allow self close
            Document doc = Org.Jsoup.Jsoup.Parse(h, parser);
            doc.GetOutputSettings().GetSyntax(Document.OutputSettings.Syntax.html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!doctype html>\n" + "<html>\n" + " <head></head>\n"
                 + " <body>\n" + "  <img async checked src=\"&amp;&lt;&gt;&quot;\">&lt;&gt;&amp;\"<foo></foo>bar\n" + 
                        // html won't include self-closing
                        " </body>\n" + "</html>", doc.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            doc.GetOutputSettings().GetSyntax(Document.OutputSettings.Syntax.xml);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!DOCTYPE html>\n" + "<html>\n" + " <head></head>\n"
                 + " <body>\n" + "  <img async=\"\" checked=\"checked\" src=\"&amp;&lt;&gt;&quot;\" />&lt;&gt;&amp;\"<foo />bar\n"
                 + 
                        // xml will
                        " </body>\n" + "</html>", doc.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HtmlParseDefaultsToHtmlOutputSyntax() {
            Document doc = Org.Jsoup.Jsoup.Parse("x");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Document.OutputSettings.Syntax.html, doc.GetOutputSettings
                ().GetSyntax(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestHtmlAppendable() {
            String htmlContent = "<html><head><title>Hello</title></head><body><p>One</p><p>Two</p></body></html>";
            Document document = Org.Jsoup.Jsoup.Parse(htmlContent);
            Document.OutputSettings outputSettings = new Document.OutputSettings();
            outputSettings.PrettyPrint(false);
            document.GetOutputSettings(outputSettings);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(htmlContent, document.Html(new StringBuilder()).
                ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void OuterHtmlAppendableMatchesString() {
            Document doc = Org.Jsoup.Jsoup.Parse("<title>One</title><p>Two</p>");
            String expected = "<html>\n" + " <head>\n" + "  <title>One</title>\n" + " </head>\n" + " <body>\n" + "  <p>Two</p>\n"
                 + " </body>\n" + "</html>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expected, doc.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            StringBuilder accum = new StringBuilder("Before ");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(accum, doc.OuterHtml(accum), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Before " + expected, accum.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestOverflowClone() {
            StringBuilder sb = new StringBuilder();
            sb.Append("<head><base href='https://jsoup.org/'>");
            for (int i = 0; i < 100000; i++) {
                sb.Append("<div>");
            }
            sb.Append("<p>Hello <a href='/example.html'>there</a>");
            Document doc = Org.Jsoup.Jsoup.Parse(sb.ToString());
            String expectedLink = "https://jsoup.org/example.html";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expectedLink, doc.SelectFirst("a").Attr("abs:href"
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            Document clone = ((Document)doc.Clone());
            doc.HasSameValue(clone);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expectedLink, clone.SelectFirst("a").Attr("abs:href"
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void DocumentsWithSameContentAreEqual() {
            Document docA = Org.Jsoup.Jsoup.Parse("<div/>One");
            Document docB = Org.Jsoup.Jsoup.Parse("<div/>One");
            Document docC = Org.Jsoup.Jsoup.Parse("<div/>Two");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotEquals(docA, docB, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(docA, docA, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(docA.GetHashCode(), docA.GetHashCode());
            NUnit.Framework.Assert.AreNotEqual(docA.GetHashCode(), docC.GetHashCode());
        }

        [NUnit.Framework.Test]
        public virtual void DocumentsWithSameContentAreVerifiable() {
            Document docA = Org.Jsoup.Jsoup.Parse("<div/>One");
            Document docB = Org.Jsoup.Jsoup.Parse("<div/>One");
            Document docC = Org.Jsoup.Jsoup.Parse("<div/>Two");
            NUnit.Framework.Assert.IsTrue(docA.HasSameValue(docB));
            NUnit.Framework.Assert.IsFalse(docA.HasSameValue(docC));
        }

        [NUnit.Framework.Test]
        public virtual void TestMetaCharsetUpdateUtf8() {
            Document doc = CreateHtmlDocument("changeThis");
            doc.Charset(iText.Sharpen.Runtime.JavaCharsets.ForName(charsetUtf8));
            String htmlCharsetUTF8 = "<html>\n" + " <head>\n" + "  <meta charset=\"" + charsetUtf8 + "\">\n" + " </head>\n"
                 + " <body></body>\n" + "</html>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(htmlCharsetUTF8, doc.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element selectedElement = doc.Select("meta[charset]").First();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(charsetUtf8, iText.Sharpen.Runtime.JavaCharsets.Name
                (doc.Charset()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(charsetUtf8, selectedElement.Attr("charset"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(doc.Charset(), doc.GetOutputSettings().Charset()
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestMetaCharsetUpdateIso8859() {
            Document doc = CreateHtmlDocument("changeThis");
            doc.Charset(iText.Sharpen.Runtime.JavaCharsets.ForName(charsetIso8859));
            String htmlCharsetISO = "<html>\n" + " <head>\n" + "  <meta charset=\"" + charsetIso8859 + "\">\n" + " </head>\n"
                 + " <body></body>\n" + "</html>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(htmlCharsetISO, doc.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element selectedElement = doc.Select("meta[charset]").First();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(charsetIso8859, iText.Sharpen.Runtime.JavaCharsets.Name
                (doc.Charset()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(charsetIso8859, selectedElement.Attr("charset"), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(doc.Charset(), doc.GetOutputSettings().Charset()
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestMetaCharsetUpdateNoCharset() {
            Document docNoCharset = Document.CreateShell("");
            docNoCharset.Charset(iText.Sharpen.Runtime.JavaCharsets.ForName(charsetUtf8));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(charsetUtf8, docNoCharset.Select("meta[charset]"
                ).First().Attr("charset"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            String htmlCharsetUTF8 = "<html>\n" + " <head>\n" + "  <meta charset=\"" + charsetUtf8 + "\">\n" + " </head>\n"
                 + " <body></body>\n" + "</html>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(htmlCharsetUTF8, docNoCharset.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestMetaCharsetUpdateDisabled() {
            Document docDisabled = Document.CreateShell("");
            String htmlNoCharset = "<html>\n" + " <head></head>\n" + " <body></body>\n" + "</html>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(htmlNoCharset, docDisabled.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(docDisabled.Select("meta[charset]").First(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestMetaCharsetUpdateDisabledNoChanges() {
            Document doc = CreateHtmlDocument("dontTouch");
            String htmlCharset = "<html>\n" + " <head>\n" + "  <meta charset=\"dontTouch\">\n" + "  <meta name=\"charset\" content=\"dontTouch\">\n"
                 + " </head>\n" + " <body></body>\n" + "</html>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(htmlCharset, doc.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element selectedElement = doc.Select("meta[charset]").First();
            NUnit.Framework.Assert.IsNotNull(selectedElement);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("dontTouch", selectedElement.Attr("charset"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            selectedElement = (Element)doc.Select("meta[name=charset]").First();
            NUnit.Framework.Assert.IsNotNull(selectedElement);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("dontTouch", selectedElement.Attr("content"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestMetaCharsetUpdateEnabledAfterCharsetChange() {
            Document doc = CreateHtmlDocument("dontTouch");
            doc.Charset(iText.Sharpen.Runtime.JavaCharsets.ForName(charsetUtf8));
            Element selectedElement = doc.Select("meta[charset]").First();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(charsetUtf8, selectedElement.Attr("charset"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsTrue(iText.Sharpen.Runtime.JavaList.IsEmpty(doc.Select("meta[name=charset]")));
        }

        [NUnit.Framework.Test]
        public virtual void TestMetaCharsetUpdateCleanup() {
            Document doc = CreateHtmlDocument("dontTouch");
            doc.Charset(iText.Sharpen.Runtime.JavaCharsets.ForName(charsetUtf8));
            String htmlCharsetUTF8 = "<html>\n" + " <head>\n" + "  <meta charset=\"" + charsetUtf8 + "\">\n" + " </head>\n"
                 + " <body></body>\n" + "</html>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(htmlCharsetUTF8, doc.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestMetaCharsetUpdateXmlUtf8() {
            Document doc = CreateXmlDocument("1.0", "changeThis", true);
            doc.Charset(iText.Sharpen.Runtime.JavaCharsets.ForName(charsetUtf8));
            String xmlCharsetUTF8 = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" + "<root>node</root>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(xmlCharsetUTF8, doc.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            XmlDeclaration selectedNode = (XmlDeclaration)doc.ChildNode(0);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(charsetUtf8, iText.Sharpen.Runtime.JavaCharsets.Name
                (doc.Charset()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(charsetUtf8, selectedNode.Attr("encoding"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(doc.Charset(), doc.GetOutputSettings().Charset()
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestMetaCharsetUpdateXmlIso8859() {
            Document doc = CreateXmlDocument("1.0", "changeThis", true);
            doc.Charset(iText.Sharpen.Runtime.JavaCharsets.ForName(charsetIso8859));
            String xmlCharsetISO = "<?xml version=\"1.0\" encoding=\"ISO-8859-1\"?>\n" + "<root>node</root>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(xmlCharsetISO, doc.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            XmlDeclaration selectedNode = (XmlDeclaration)doc.ChildNode(0);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(charsetIso8859, iText.Sharpen.Runtime.JavaCharsets.Name
                (doc.Charset()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(charsetIso8859, selectedNode.Attr("encoding"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(doc.Charset(), doc.GetOutputSettings().Charset()
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestMetaCharsetUpdateXmlNoCharset() {
            Document doc = CreateXmlDocument("1.0", "none", false);
            doc.Charset(iText.Sharpen.Runtime.JavaCharsets.ForName(charsetUtf8));
            String xmlCharsetUTF8 = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" + "<root>node</root>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(xmlCharsetUTF8, doc.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            XmlDeclaration selectedNode = (XmlDeclaration)doc.ChildNode(0);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(charsetUtf8, selectedNode.Attr("encoding"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestMetaCharsetUpdateXmlDisabled() {
            Document doc = CreateXmlDocument("none", "none", false);
            String xmlNoCharset = "<root>node</root>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(xmlNoCharset, doc.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestMetaCharsetUpdateXmlDisabledNoChanges() {
            Document doc = CreateXmlDocument("dontTouch", "dontTouch", true);
            String xmlCharset = "<?xml version=\"dontTouch\" encoding=\"dontTouch\"?>\n" + "<root>node</root>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(xmlCharset, doc.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            XmlDeclaration selectedNode = (XmlDeclaration)doc.ChildNode(0);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("dontTouch", selectedNode.Attr("encoding"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("dontTouch", selectedNode.Attr("version"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        private Document CreateHtmlDocument(String charset) {
            Document doc = Document.CreateShell("");
            doc.Head().AppendElement("meta").Attr("charset", charset);
            ((Element)doc.Head().AppendElement("meta").Attr("name", "charset")).Attr("content", charset);
            return doc;
        }

        private Document CreateXmlDocument(String version, String charset, bool addDecl) {
            Document doc = new Document("");
            doc.AppendElement("root").Text("node");
            doc.GetOutputSettings().GetSyntax(Document.OutputSettings.Syntax.xml);
            if (addDecl) {
                XmlDeclaration decl = new XmlDeclaration("xml", false);
                decl.Attr("version", version);
                decl.Attr("encoding", charset);
                doc.PrependChild(decl);
            }
            return doc;
        }

        [NUnit.Framework.Test]
        public virtual void CharsetOnEmptyDoc() {
            Document xml = new Document(Org.Jsoup.Parser.Parser.NamespaceXml, "https://example.com");
            // no nodes
            xml.GetOutputSettings().GetSyntax(Document.OutputSettings.Syntax.xml);
            xml.Charset(Encoding.UTF8);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<?xml version=\"1.0\" encoding=\"UTF-8\"?>", xml
                .Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Document html = new Document("https://example.com");
            html.Charset(Encoding.UTF8);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html><head><meta charset=\"UTF-8\"></head></html>"
                , TextUtil.StripNewlines(html.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestShiftJisRoundtrip() {
            String input = "<html>" + "<head>" + "<meta http-equiv=\"content-type\" content=\"text/html; charset=Shift_JIS\" />"
                 + "</head>" + "<body>" + "before&nbsp;after" + "</body>" + "</html>";
            Stream @is = new MemoryStream(iText.Sharpen.Runtime.JavaString.GetBytes(input, Encoding.ASCII));
            Document doc = Org.Jsoup.Jsoup.Parse(@is, null, "http://example.com");
            doc.GetOutputSettings().EscapeMode(Entities.EscapeMode.xhtml);
            String output = iText.Sharpen.Runtime.JavaString.FromBytes(iText.Sharpen.Runtime.JavaString.GetBytes(doc.Html
                (), doc.GetOutputSettings().Charset()), doc.GetOutputSettings().Charset());
            NUnit.Framework.Assert.IsFalse(output.Contains("?"), "Should not have contained a '?'.");
            NUnit.Framework.Assert.IsTrue(output.Contains("&#xa0;") || output.Contains("&nbsp;"), "Should have contained a '&#xa0;' or a '&nbsp;'."
                );
        }

        [NUnit.Framework.Test]
        public virtual void ParseAndHtmlOnDifferentThreads() {
            String html = "<p>Alrighty then it's not \uD83D\uDCA9. <span>Next</span></p>";
            // 💩
            String asci = "<p>Alrighty then it's not &#x1f4a9;. <span>Next</span></p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            String[] @out = new String[1];
            Elements p = doc.Select("p");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(html, p.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Thread thread = new Thread(() => {
                @out[0] = p.OuterHtml();
                doc.GetOutputSettings().Charset(Encoding.ASCII);
            }
            );
            thread.Start();
            thread.Join();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(html, @out[0], _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Encoding.ASCII, doc.GetOutputSettings().Charset(
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(asci, p.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestDocumentTypeGet() {
            String html = "\n\n<!-- comment -->  <!doctype html><p>One</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            DocumentType documentType = doc.DocumentType();
            NUnit.Framework.Assert.IsNotNull(documentType);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("html", documentType.Name(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void FramesetSupportsBodyMethod() {
            String html = "<html><head><title>Frame Test</title></head><frameset id=id><frame src=foo.html></frameset>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element head = doc.Head();
            NUnit.Framework.Assert.IsNotNull(head);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Frame Test", doc.Title(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // Frameset docs per html5 spec have no body element - but instead a frameset elelemt
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(doc.SelectFirst("body"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element frameset = doc.SelectFirst("frameset");
            NUnit.Framework.Assert.IsNotNull(frameset);
            // the body() method returns body or frameset and does not otherwise modify the document
            // doing it in body() vs parse keeps the html close to original for round-trip option
            Element body = doc.Body();
            NUnit.Framework.Assert.IsNotNull(body);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(frameset, body, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("frame", body.Child(0).TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(doc.SelectFirst("body"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // did not vivify a body element
            String expected = "<html>\n" + " <head>\n" + "  <title>Frame Test</title>\n" + " </head>\n" + " <frameset id=\"id\">\n"
                 + "  <frame src=\"foo.html\">\n" + " </frameset>\n" + "</html>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expected, doc.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Forms() {
            String html = "<body><form id=1><input name=foo></form><form id=2><input name=bar>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            IList<FormElement> forms = doc.Forms();
            NUnit.Framework.Assert.AreEqual(2, forms.Count);
            FormElement form = forms[1];
            NUnit.Framework.Assert.AreEqual(1, form.Elements().Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("bar", form.Elements().First().Attr("name"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            String emptyHtml = "<body>";
            Document emptyDoc = Org.Jsoup.Jsoup.Parse(emptyHtml);
            NUnit.Framework.Assert.AreEqual(0, emptyDoc.Forms().Count);
        }

        [NUnit.Framework.Test]
        public virtual void ExpectForm() {
            String html = "<body><div name=form></div><form id=1 name=form><input name=foo></form><form id=2><input name=bar>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            // test finds first <form>
            FormElement formEl1 = doc.ExpectForm("[name=form]");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1", formEl1.Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // and not the div
            FormElement formEl2 = doc.ExpectForm("form");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1", formEl2.Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            FormElement formEl3 = doc.ExpectForm("form:has([name=bar])");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2", formEl3.Id(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            bool threw = false;
            try {
                FormElement nix = doc.ExpectForm("div");
            }
            catch (ArgumentException) {
                threw = true;
            }
            NUnit.Framework.Assert.IsTrue(threw);
        }
    }
}
