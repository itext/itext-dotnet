/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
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
    public class DocumentTest {
        private const String charsetUtf8 = "UTF-8";

        private const String charsetIso8859 = "ISO-8859-1";

        [NUnit.Framework.Test]
        public virtual void SetTextPreservesDocumentStructure() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>Hello</p>");
            doc.Text("Replaced");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Replaced", doc.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Replaced", doc.Body().Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual(1, doc.Select("head").Count);
        }

        [NUnit.Framework.Test]
        public virtual void TestTitles() {
            Document noTitle = Org.Jsoup.Jsoup.Parse("<p>Hello</p>");
            Document withTitle = Org.Jsoup.Jsoup.Parse("<title>First</title><title>Ignore</title><p>Hello</p>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", noTitle.Title(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            noTitle.Title("Hello");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello", noTitle.Title(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello", noTitle.Select("title").First().Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("First", withTitle.Title(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            withTitle.Title("Hello");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello", withTitle.Title(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello", withTitle.Select("title").First().Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Document normaliseTitle = Org.Jsoup.Jsoup.Parse("<title>   Hello\nthere   \n   now   \n");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello there now", normaliseTitle.Title(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestOutputEncoding() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p title=π>π & < > </p>");
            // default is utf-8
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p title=\"π\">π &amp; &lt; &gt;</p>", doc.Body().Html
                (), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("UTF-8", SharpenRuntime.JavaCharsets.Name(doc.GetOutputSettings
                ().Charset()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            doc.GetOutputSettings().Charset("ascii");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(Entities.EscapeMode.@base, doc.GetOutputSettings().EscapeMode
                (), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p title=\"&#x3c0;\">&#x3c0; &amp; &lt; &gt;</p>", doc
                .Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            doc.GetOutputSettings().EscapeMode(Entities.EscapeMode.extended);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p title=\"&pi;\">&pi; &amp; &lt; &gt;</p>", doc.Body(
                ).Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestXhtmlReferences() {
            Document doc = Org.Jsoup.Jsoup.Parse("&lt; &gt; &amp; &quot; &apos; &times;");
            doc.GetOutputSettings().EscapeMode(Entities.EscapeMode.xhtml);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("&lt; &gt; &amp; \" ' ×", doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestNormalisesStructure() {
            Document doc = Org.Jsoup.Jsoup.Parse("<html><head><script>one</script><noscript><p>two</p></noscript></head><body><p>three</p></body><p>four</p></html>"
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<html><head><script>one</script><noscript><p>two</p></noscript></head><body><p>three</p><p>four</p></body></html>"
                , TextUtil.StripNewlines(doc.Html()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        // ^ noscript content gets round-tripped correctly
        [NUnit.Framework.Test]
        public virtual void AccessorsWillNormalizeStructure() {
            Document doc = new Document("");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", doc.Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element body = doc.Body();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("body", body.TagName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element head = doc.Head();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("head", head.TagName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<html><head></head><body></body></html>", TextUtil.StripNewlines
                (doc.Html()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void AccessorsAreCaseInsensitive() {
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser().Settings(ParseSettings.preserveCase);
            Document doc = parser.ParseInput("<!DOCTYPE html><HTML><HEAD><TITLE>SHOUTY</TITLE></HEAD><BODY>HELLO</BODY></HTML>"
                , "");
            Element body = doc.Body();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("BODY", body.TagName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("body", body.NormalName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element head = doc.Head();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("HEAD", head.TagName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("body", body.NormalName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element root = doc.SelectFirst("html");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("HTML", root.TagName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("html", root.NormalName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("SHOUTY", doc.Title(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestClone() {
            Document doc = Org.Jsoup.Jsoup.Parse("<title>Hello</title> <p>One<p>Two");
            Document clone = ((Document)doc.Clone());
            SharpenRuntime.Testing.JavaAssertions.AssertNotSame(doc, clone, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.IsTrue(doc.HasSameValue(clone));
            SharpenRuntime.Testing.JavaAssertions.AssertSame(doc.Parser(), clone.Parser(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertNotSame(doc.GetOutputSettings(), clone.GetOutputSettings(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<html><head><title>Hello</title></head><body><p>One</p><p>Two</p></body></html>"
                , TextUtil.StripNewlines(clone.Html()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            clone.Title("Hello there");
            NUnit.Framework.Assert.IsFalse(doc.HasSameValue(clone));
            clone.ExpectFirst("p").Text("One more").Attr("id", "1");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<html><head><title>Hello there</title></head><body><p id=\"1\">One more</p><p>Two</p></body></html>"
                , TextUtil.StripNewlines(clone.Html()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<html><head><title>Hello</title></head><body><p>One</p><p>Two</p></body></html>"
                , TextUtil.StripNewlines(doc.Html()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestBasicIndent() {
            Document doc = Org.Jsoup.Jsoup.Parse("<title>Hello</title> <p>One\n<p>Two\n");
            String expect = "<html>\n <head>\n  <title>Hello</title>\n </head>\n <body>\n  <p>One</p>\n  <p>Two</p>\n </body>\n</html>";
            String html = doc.Html();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(expect, html, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestClonesDeclarations() {
            Document doc = Org.Jsoup.Jsoup.Parse("<!DOCTYPE html><html><head><title>Doctype test");
            Document clone = ((Document)doc.Clone());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(doc.Html(), clone.Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<!doctype html><html><head><title>Doctype test</title></head><body></body></html>"
                , TextUtil.StripNewlines(clone.Html()), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestLocation() {
            // tests location vs base href
            FileInfo @in = Org.Jsoup.Integration.ParseTest.GetFile("/htmltests/basehref.html");
            Document doc = Org.Jsoup.Jsoup.Parse(@in, (String)"UTF-8", "http://example.com/");
            String location = doc.Location();
            String baseUri = doc.BaseUri();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("http://example.com/", location, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("https://example.com/path/file.html?query", baseUri, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("./anotherfile.html", doc.ExpectFirst("a").Attr("href")
                , failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("https://example.com/path/anotherfile.html", doc.ExpectFirst
                ("a").Attr("abs:href"), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestLocationFromString() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>Hello");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", doc.Location(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestHtmlAndXmlSyntax() {
            String h = "<!DOCTYPE html><body><img async checked='checked' src='&<>\"'>&lt;&gt;&amp;&quot;<foo />bar";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.TagSet().ValueOf("foo", Org.Jsoup.Parser.Parser.NamespaceHtml).Set(Org.Jsoup.Parser.Tag.SelfClose);
            // customize foo to allow self close
            Document doc = Org.Jsoup.Jsoup.Parse(h, parser);
            doc.GetOutputSettings().GetSyntax(Document.OutputSettings.Syntax.html);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<!doctype html>\n" + "<html>\n" + " <head></head>\n" +
                 " <body>\n" + "  <img async checked src=\"&amp;&lt;&gt;&quot;\">&lt;&gt;&amp;\"<foo></foo>bar\n" + 
                        // html won't include self-closing
                        " </body>\n" + "</html>", doc.Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            doc.GetOutputSettings().GetSyntax(Document.OutputSettings.Syntax.xml);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<!DOCTYPE html>\n" + "<html>\n" + " <head></head>\n" +
                 " <body>\n" + "  <img async=\"\" checked=\"checked\" src=\"&amp;&lt;&gt;&quot;\" />&lt;&gt;&amp;\"<foo />bar\n"
                 + 
                        // xml will
                        " </body>\n" + "</html>", doc.Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void HtmlParseDefaultsToHtmlOutputSyntax() {
            Document doc = Org.Jsoup.Jsoup.Parse("x");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(Document.OutputSettings.Syntax.html, doc.GetOutputSettings
                ().GetSyntax(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestHtmlAppendable() {
            String htmlContent = "<html><head><title>Hello</title></head><body><p>One</p><p>Two</p></body></html>";
            Document document = Org.Jsoup.Jsoup.Parse(htmlContent);
            Document.OutputSettings outputSettings = new Document.OutputSettings();
            outputSettings.PrettyPrint(false);
            document.GetOutputSettings(outputSettings);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(htmlContent, document.Html(new StringBuilder()).ToString
                (), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void OuterHtmlAppendableMatchesString() {
            Document doc = Org.Jsoup.Jsoup.Parse("<title>One</title><p>Two</p>");
            String expected = "<html>\n" + " <head>\n" + "  <title>One</title>\n" + " </head>\n" + " <body>\n" + "  <p>Two</p>\n"
                 + " </body>\n" + "</html>";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(expected, doc.OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            StringBuilder accum = new StringBuilder("Before ");
            SharpenRuntime.Testing.JavaAssertions.AssertSame(accum, doc.OuterHtml(accum), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Before " + expected, accum.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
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
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(expectedLink, doc.SelectFirst("a").Attr("abs:href"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Document clone = ((Document)doc.Clone());
            doc.HasSameValue(clone);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(expectedLink, clone.SelectFirst("a").Attr("abs:href"), 
                failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void DocumentsWithSameContentAreEqual() {
            Document docA = Org.Jsoup.Jsoup.Parse("<div/>One");
            Document docB = Org.Jsoup.Jsoup.Parse("<div/>One");
            Document docC = Org.Jsoup.Jsoup.Parse("<div/>Two");
            SharpenRuntime.Testing.JavaAssertions.AssertNotEquals(docA, docB, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(docA, docA, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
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
            doc.Charset(SharpenRuntime.JavaCharsets.ForName(charsetUtf8));
            String htmlCharsetUTF8 = "<html>\n" + " <head>\n" + "  <meta charset=\"" + charsetUtf8 + "\">\n" + " </head>\n"
                 + " <body></body>\n" + "</html>";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(htmlCharsetUTF8, doc.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element selectedElement = doc.Select("meta[charset]").First();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(charsetUtf8, SharpenRuntime.JavaCharsets.Name(doc.Charset
                ()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(charsetUtf8, selectedElement.Attr("charset"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(doc.Charset(), doc.GetOutputSettings().Charset(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestMetaCharsetUpdateIso8859() {
            Document doc = CreateHtmlDocument("changeThis");
            doc.Charset(SharpenRuntime.JavaCharsets.ForName(charsetIso8859));
            String htmlCharsetISO = "<html>\n" + " <head>\n" + "  <meta charset=\"" + charsetIso8859 + "\">\n" + " </head>\n"
                 + " <body></body>\n" + "</html>";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(htmlCharsetISO, doc.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element selectedElement = doc.Select("meta[charset]").First();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(charsetIso8859, SharpenRuntime.JavaCharsets.Name(doc.Charset
                ()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(charsetIso8859, selectedElement.Attr("charset"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(doc.Charset(), doc.GetOutputSettings().Charset(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestMetaCharsetUpdateNoCharset() {
            Document docNoCharset = Document.CreateShell("");
            docNoCharset.Charset(SharpenRuntime.JavaCharsets.ForName(charsetUtf8));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(charsetUtf8, docNoCharset.Select("meta[charset]").First
                ().Attr("charset"), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            String htmlCharsetUTF8 = "<html>\n" + " <head>\n" + "  <meta charset=\"" + charsetUtf8 + "\">\n" + " </head>\n"
                 + " <body></body>\n" + "</html>";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(htmlCharsetUTF8, docNoCharset.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestMetaCharsetUpdateDisabled() {
            Document docDisabled = Document.CreateShell("");
            String htmlNoCharset = "<html>\n" + " <head></head>\n" + " <body></body>\n" + "</html>";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(htmlNoCharset, docDisabled.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertNull(docDisabled.Select("meta[charset]").First(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestMetaCharsetUpdateDisabledNoChanges() {
            Document doc = CreateHtmlDocument("dontTouch");
            String htmlCharset = "<html>\n" + " <head>\n" + "  <meta charset=\"dontTouch\">\n" + "  <meta name=\"charset\" content=\"dontTouch\">\n"
                 + " </head>\n" + " <body></body>\n" + "</html>";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(htmlCharset, doc.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element selectedElement = doc.Select("meta[charset]").First();
            NUnit.Framework.Assert.IsNotNull(selectedElement);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("dontTouch", selectedElement.Attr("charset"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            selectedElement = (Element)doc.Select("meta[name=charset]").First();
            NUnit.Framework.Assert.IsNotNull(selectedElement);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("dontTouch", selectedElement.Attr("content"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestMetaCharsetUpdateEnabledAfterCharsetChange() {
            Document doc = CreateHtmlDocument("dontTouch");
            doc.Charset(SharpenRuntime.JavaCharsets.ForName(charsetUtf8));
            Element selectedElement = doc.Select("meta[charset]").First();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(charsetUtf8, selectedElement.Attr("charset"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.IsTrue(SharpenRuntime.JavaList.IsEmpty(doc.Select("meta[name=charset]")));
        }

        [NUnit.Framework.Test]
        public virtual void TestMetaCharsetUpdateCleanup() {
            Document doc = CreateHtmlDocument("dontTouch");
            doc.Charset(SharpenRuntime.JavaCharsets.ForName(charsetUtf8));
            String htmlCharsetUTF8 = "<html>\n" + " <head>\n" + "  <meta charset=\"" + charsetUtf8 + "\">\n" + " </head>\n"
                 + " <body></body>\n" + "</html>";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(htmlCharsetUTF8, doc.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestMetaCharsetUpdateXmlUtf8() {
            Document doc = CreateXmlDocument("1.0", "changeThis", true);
            doc.Charset(SharpenRuntime.JavaCharsets.ForName(charsetUtf8));
            String xmlCharsetUTF8 = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" + "<root>node</root>";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(xmlCharsetUTF8, doc.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            XmlDeclaration selectedNode = (XmlDeclaration)doc.ChildNode(0);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(charsetUtf8, SharpenRuntime.JavaCharsets.Name(doc.Charset
                ()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(charsetUtf8, selectedNode.Attr("encoding"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(doc.Charset(), doc.GetOutputSettings().Charset(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestMetaCharsetUpdateXmlIso8859() {
            Document doc = CreateXmlDocument("1.0", "changeThis", true);
            doc.Charset(SharpenRuntime.JavaCharsets.ForName(charsetIso8859));
            String xmlCharsetISO = "<?xml version=\"1.0\" encoding=\"ISO-8859-1\"?>\n" + "<root>node</root>";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(xmlCharsetISO, doc.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            XmlDeclaration selectedNode = (XmlDeclaration)doc.ChildNode(0);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(charsetIso8859, SharpenRuntime.JavaCharsets.Name(doc.Charset
                ()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(charsetIso8859, selectedNode.Attr("encoding"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(doc.Charset(), doc.GetOutputSettings().Charset(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestMetaCharsetUpdateXmlNoCharset() {
            Document doc = CreateXmlDocument("1.0", "none", false);
            doc.Charset(SharpenRuntime.JavaCharsets.ForName(charsetUtf8));
            String xmlCharsetUTF8 = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" + "<root>node</root>";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(xmlCharsetUTF8, doc.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            XmlDeclaration selectedNode = (XmlDeclaration)doc.ChildNode(0);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(charsetUtf8, selectedNode.Attr("encoding"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestMetaCharsetUpdateXmlDisabled() {
            Document doc = CreateXmlDocument("none", "none", false);
            String xmlNoCharset = "<root>node</root>";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(xmlNoCharset, doc.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestMetaCharsetUpdateXmlDisabledNoChanges() {
            Document doc = CreateXmlDocument("dontTouch", "dontTouch", true);
            String xmlCharset = "<?xml version=\"dontTouch\" encoding=\"dontTouch\"?>\n" + "<root>node</root>";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(xmlCharset, doc.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            XmlDeclaration selectedNode = (XmlDeclaration)doc.ChildNode(0);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("dontTouch", selectedNode.Attr("encoding"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("dontTouch", selectedNode.Attr("version"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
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
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<?xml version=\"1.0\" encoding=\"UTF-8\"?>", xml.Html(
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            Document html = new Document("https://example.com");
            html.Charset(Encoding.UTF8);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<html><head><meta charset=\"UTF-8\"></head></html>", TextUtil
                .StripNewlines(html.Html()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestShiftJisRoundtrip() {
            String input = "<html>" + "<head>" + "<meta http-equiv=\"content-type\" content=\"text/html; charset=Shift_JIS\" />"
                 + "</head>" + "<body>" + "before&nbsp;after" + "</body>" + "</html>";
            Stream @is = new MemoryStream(SharpenRuntime.JavaString.GetBytes(input, Encoding.ASCII));
            Document doc = Org.Jsoup.Jsoup.Parse(@is, null, "http://example.com");
            doc.GetOutputSettings().EscapeMode(Entities.EscapeMode.xhtml);
            String output = SharpenRuntime.JavaString.FromBytes(SharpenRuntime.JavaString.GetBytes(doc.Html(), doc.GetOutputSettings
                ().Charset()), doc.GetOutputSettings().Charset());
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
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(html, p.OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Thread thread = new Thread(() => {
                @out[0] = p.OuterHtml();
                doc.GetOutputSettings().Charset(Encoding.ASCII);
            }
            );
            thread.Start();
            thread.Join();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(html, @out[0], failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(Encoding.ASCII, doc.GetOutputSettings().Charset(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(asci, p.OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestDocumentTypeGet() {
            String html = "\n\n<!-- comment -->  <!doctype html><p>One</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            DocumentType documentType = doc.DocumentType();
            NUnit.Framework.Assert.IsNotNull(documentType);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("html", documentType.Name(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void FramesetSupportsBodyMethod() {
            String html = "<html><head><title>Frame Test</title></head><frameset id=id><frame src=foo.html></frameset>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element head = doc.Head();
            NUnit.Framework.Assert.IsNotNull(head);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Frame Test", doc.Title(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // Frameset docs per html5 spec have no body element - but instead a frameset elelemt
            SharpenRuntime.Testing.JavaAssertions.AssertNull(doc.SelectFirst("body"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Element frameset = doc.SelectFirst("frameset");
            NUnit.Framework.Assert.IsNotNull(frameset);
            // the body() method returns body or frameset and does not otherwise modify the document
            // doing it in body() vs parse keeps the html close to original for round-trip option
            Element body = doc.Body();
            NUnit.Framework.Assert.IsNotNull(body);
            SharpenRuntime.Testing.JavaAssertions.AssertSame(frameset, body, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("frame", body.Child(0).TagName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertNull(doc.SelectFirst("body"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // did not vivify a body element
            String expected = "<html>\n" + " <head>\n" + "  <title>Frame Test</title>\n" + " </head>\n" + " <frameset id=\"id\">\n"
                 + "  <frame src=\"foo.html\">\n" + " </frameset>\n" + "</html>";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(expected, doc.Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Forms() {
            String html = "<body><form id=1><input name=foo></form><form id=2><input name=bar>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            IList<FormElement> forms = doc.Forms();
            NUnit.Framework.Assert.AreEqual(2, forms.Count);
            FormElement form = forms[1];
            NUnit.Framework.Assert.AreEqual(1, form.Elements().Count);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("bar", form.Elements().First().Attr("name"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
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
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("1", formEl1.Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // and not the div
            FormElement formEl2 = doc.ExpectForm("form");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("1", formEl2.Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            FormElement formEl3 = doc.ExpectForm("form:has([name=bar])");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("2", formEl3.Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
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
