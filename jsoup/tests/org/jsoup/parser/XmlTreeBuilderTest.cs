/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Org.Jsoup;
using Org.Jsoup.Nodes;
using Org.Jsoup.Select;

namespace Org.Jsoup.Parser {
    /// <summary>Tests XmlTreeBuilder.</summary>
    /// <author>Jonathan Hedley</author>
    [NUnit.Framework.Category("UnitTest")]
    public class XmlTreeBuilderTest {
        [NUnit.Framework.Test]
        public virtual void TestSimpleXmlParse() {
            String xml = "<doc id=2 href='/bar'>Foo <br /><link>One</link><link>Two</link></doc>";
            XmlTreeBuilder tb = new XmlTreeBuilder();
            Document doc = tb.Parse(xml, "http://foo.com/");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<doc id=\"2\" href=\"/bar\">Foo <br /><link>One</link><link>Two</link></doc>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(doc.GetElementById("2").AbsUrl("href"), "http://foo.com/bar"
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestPopToClose() {
            // test: </val> closes Two, </bar> ignored
            String xml = "<doc><val>One<val>Two</val></bar>Three</doc>";
            XmlTreeBuilder tb = new XmlTreeBuilder();
            Document doc = tb.Parse(xml, "http://foo.com/");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<doc><val>One<val>Two</val>Three</val></doc>", 
                TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestCommentAndDocType() {
            String xml = "<!DOCTYPE HTML><!-- a comment -->One <qux />Two";
            XmlTreeBuilder tb = new XmlTreeBuilder();
            Document doc = tb.Parse(xml, "http://foo.com/");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!DOCTYPE HTML><!-- a comment -->One <qux />Two"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestSupplyParserToJsoupClass() {
            String xml = "<doc><val>One<val>Two</val></bar>Three</doc>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, "http://foo.com/", Org.Jsoup.Parser.Parser.XmlParser());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<doc><val>One<val>Two</val>Three</val></doc>", 
                TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestSupplyParserToDataStream() {
            FileInfo xmlFile = new FileInfo(Org.Jsoup.Integration.ParseTest.GetResourcePath(typeof(XmlTreeBuilder), "/htmltests/xml-test.xml"
                ));
            Stream inStream = new FileStream(xmlFile.FullName, FileMode.Open, FileAccess.Read);
            Document doc = Org.Jsoup.Jsoup.Parse(inStream, null, "http://foo.com", Org.Jsoup.Parser.Parser.XmlParser()
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<doc><val>One<val>Two</val>Three</val></doc>", 
                TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestDoesNotForceSelfClosingKnownTags() {
            // html will force "<br>one</br>" to logically "<br />One<br />". XML should be stay "<br>one</br> -- don't recognise tag.
            Document htmlDoc = Org.Jsoup.Jsoup.Parse("<br>one</br>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<br>\none\n<br>", htmlDoc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Document xmlDoc = Org.Jsoup.Jsoup.Parse("<br>one</br>", "", Org.Jsoup.Parser.Parser.XmlParser());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<br>one</br>", xmlDoc.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesXmlDeclarationAsDeclaration() {
            String html = "<?xml encoding='UTF-8' ?><body>One</body><!-- comment -->";
            Document doc = Org.Jsoup.Jsoup.Parse(html, "", Org.Jsoup.Parser.Parser.XmlParser());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<?xml encoding=\"UTF-8\"?><body>One</body><!-- comment -->"
                , doc.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#declaration", doc.ChildNode(0).NodeName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#comment", doc.ChildNode(2).NodeName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void XmlFragment() {
            String xml = "<one src='/foo/' />Two<three><four /></three>";
            IList<Node> nodes = Org.Jsoup.Parser.Parser.ParseXmlFragment(xml, "http://example.com/");
            NUnit.Framework.Assert.AreEqual(3, nodes.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/foo/", nodes[0].AbsUrl("src"
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("one", nodes[0].NodeName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", ((TextNode)nodes[1]).Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void XmlParseDefaultsToHtmlOutputSyntax() {
            Document doc = Org.Jsoup.Jsoup.Parse("x", "", Org.Jsoup.Parser.Parser.XmlParser());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Document.OutputSettings.Syntax.xml, doc.GetOutputSettings
                ().GetSyntax(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestDoesHandleEOFInTag() {
            String html = "<img src=asdf onerror=\"alert(1)\" x=";
            Document xmlDoc = Org.Jsoup.Jsoup.Parse(html, "", Org.Jsoup.Parser.Parser.XmlParser());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<img src=\"asdf\" onerror=\"alert(1)\" x=\"\"></img>"
                , xmlDoc.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestDetectCharsetEncodingDeclaration() {
            FileInfo xmlFile = new FileInfo(Org.Jsoup.Integration.ParseTest.GetResourcePath(typeof(XmlTreeBuilder), "/htmltests/xml-charset.xml"
                ));
            Stream inStream = new FileStream(xmlFile.FullName, FileMode.Open, FileAccess.Read);
            Document doc = Org.Jsoup.Jsoup.Parse(inStream, null, "http://example.com/", Org.Jsoup.Parser.Parser.XmlParser
                ());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("ISO-8859-1", iText.Sharpen.Runtime.JavaCharsets.Name
                (doc.Charset()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<?xml version=\"1.0\" encoding=\"ISO-8859-1\"?><data>äöåéü</data>"
                , TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestParseDeclarationAttributes() {
            String xml = "<?xml version='1' encoding='UTF-8' something='else'?><val>One</val>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, "", Org.Jsoup.Parser.Parser.XmlParser());
            XmlDeclaration decl = (XmlDeclaration)doc.ChildNode(0);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1", decl.Attr("version"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("UTF-8", decl.Attr("encoding"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("else", decl.Attr("something"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("version=\"1\" encoding=\"UTF-8\" something=\"else\""
                , decl.GetWholeDeclaration(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<?xml version=\"1\" encoding=\"UTF-8\" something=\"else\"?>"
                , decl.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestParseDeclarationWithoutAttributes() {
            String xml = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n<?myProcessingInstruction My Processing instruction.?>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, "", Org.Jsoup.Parser.Parser.XmlParser());
            XmlDeclaration decl = (XmlDeclaration)doc.ChildNode(2);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("myProcessingInstruction", decl.Name(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsTrue(decl.HasAttr("My"));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<?myProcessingInstruction My Processing instruction.?>"
                , decl.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void CaseSensitiveDeclaration() {
            String xml = "<?XML version='1' encoding='UTF-8' something='else'?>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, "", Org.Jsoup.Parser.Parser.XmlParser());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<?XML version=\"1\" encoding=\"UTF-8\" something=\"else\"?>"
                , doc.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestCreatesValidProlog() {
            Document document = Document.CreateShell("");
            document.GetOutputSettings().GetSyntax(Document.OutputSettings.Syntax.xml);
            document.Charset(Encoding.UTF8);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" +
                 "<html>\n" + " <head></head>\n" + " <body></body>\n" + "</html>", document.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void PreservesCaseByDefault() {
            String xml = "<CHECK>One</CHECK><TEST ID=1>Check</TEST>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, "", Org.Jsoup.Parser.Parser.XmlParser());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<CHECK>One</CHECK><TEST ID=\"1\">Check</TEST>", 
                TextUtil.StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void AppendPreservesCaseByDefault() {
            String xml = "<One>One</One>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, "", Org.Jsoup.Parser.Parser.XmlParser());
            Elements one = doc.Select("One");
            one.Append("<Two ID=2>Two</Two>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<One>One<Two ID=\"2\">Two</Two></One>", TextUtil
                .StripNewlines(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void DisablesPrettyPrintingByDefault() {
            String xml = "\n\n<div><one>One</one><one>\n Two</one>\n</div>\n ";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, "", Org.Jsoup.Parser.Parser.XmlParser());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(xml, doc.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CanNormalizeCase() {
            String xml = "<TEST ID=1>Check</TEST>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, "", Org.Jsoup.Parser.Parser.XmlParser().Settings(ParseSettings.htmlDefault
                ));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<test id=\"1\">Check</test>", TextUtil.StripNewlines
                (doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void NormalizesDiscordantTags() {
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.XmlParser().Settings(ParseSettings.htmlDefault);
            Document document = Org.Jsoup.Jsoup.Parse("<div>test</DIV><p></p>", "", parser);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div>test</div><p></p>", document.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        // was failing -> toString() = "<div>\n test\n <p></p>\n</div>"
        [NUnit.Framework.Test]
        public virtual void RoundTripsCdata() {
            String xml = "<div id=1><![CDATA[\n<html>\n <foo><&amp;]]></div>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, "", Org.Jsoup.Parser.Parser.XmlParser());
            Element div = doc.GetElementById("1");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html>\n <foo><&amp;", div.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(0, div.Children().Count);
            NUnit.Framework.Assert.AreEqual(1, div.ChildNodeSize());
            // no elements, one text node
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div id=\"1\"><![CDATA[\n<html>\n <foo><&amp;]]></div>"
                , div.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            CDataNode cdata = (CDataNode)div.TextNodes()[0];
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("\n<html>\n <foo><&amp;", cdata.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CdataPreservesWhiteSpace() {
            String xml = "<script type=\"text/javascript\">//<![CDATA[\n\n  foo();\n//]]></script>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, "", Org.Jsoup.Parser.Parser.XmlParser());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(xml, doc.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("//\n\n  foo();\n//", doc.SelectFirst("script").
                Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void HandlesDodgyXmlDecl() {
            String xml = "<?xml version='1.0'><val>One</val>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, "", Org.Jsoup.Parser.Parser.XmlParser());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", doc.Select("val").Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesLTinScript() {
            // https://github.com/jhy/jsoup/issues/1139
            String html = "<script> var a=\"<?\"; var b=\"?>\"; </script>";
            Document doc = Org.Jsoup.Jsoup.Parse(html, "", Org.Jsoup.Parser.Parser.XmlParser());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<script> var a=\"<!--?\"; var b=\"?-->\"; </script>"
                , doc.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        // converted from pseudo xmldecl to comment
        [NUnit.Framework.Test]
        public virtual void DropsDuplicateAttributes() {
            // case sensitive, so should drop Four and Five
            String html = "<p One=One ONE=Two one=Three One=Four ONE=Five two=Six two=Seven Two=Eight>Text</p>";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.XmlParser().SetTrackErrors(10);
            Document doc = parser.ParseInput(html, "");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p One=\"One\" ONE=\"Two\" one=\"Three\" two=\"Six\" Two=\"Eight\">Text</p>"
                , doc.SelectFirst("p").OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ReaderClosedAfterParse() {
            Document doc = Org.Jsoup.Jsoup.Parse("Hello", "", Org.Jsoup.Parser.Parser.XmlParser());
            TreeBuilder treeBuilder = doc.Parser().GetTreeBuilder();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(treeBuilder.reader, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(treeBuilder.tokeniser, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void XmlParserEnablesXmlOutputAndEscapes() {
            // Test that when using the XML parser, the output mode and escape mode default to XHTML entities
            Document doc = Org.Jsoup.Jsoup.Parse("<root/>", "", Org.Jsoup.Parser.Parser.XmlParser());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(doc.GetOutputSettings().GetSyntax(), Document.OutputSettings.Syntax
                .xml, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(doc.GetOutputSettings().EscapeMode(), Entities.EscapeMode
                .xhtml, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void XmlSyntaxAlwaysEscapesLtAndGtInAttributeValues() {
            // https://github.com/jhy/jsoup/issues/2337
            Document doc = Org.Jsoup.Jsoup.Parse("<p one='&lt;two&gt;'>Three</p>", "", Org.Jsoup.Parser.Parser.XmlParser
                ());
            doc.GetOutputSettings().EscapeMode(Entities.EscapeMode.extended);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(doc.GetOutputSettings().GetSyntax(), Document.OutputSettings.Syntax
                .xml, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p one=\"&lt;two&gt;\">Three</p>", doc.Html(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void XmlOutputCorrectsInvalidAttributeNames() {
            String xml = "<body style=\"color: red\" \" name\"><div =\"\"></div></body>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, Org.Jsoup.Parser.Parser.XmlParser());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Document.OutputSettings.Syntax.xml, doc.GetOutputSettings
                ().GetSyntax(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            String @out = doc.Html();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<body style=\"color: red\" _=\"\" name_=\"\"><div _=\"\"></div></body>"
                , @out, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void XmlValidAttributes() {
            String xml = "<a bB1-_:.=foo _9!=bar xmlns:p1=qux>One</a>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, Org.Jsoup.Parser.Parser.XmlParser());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Document.OutputSettings.Syntax.xml, doc.GetOutputSettings
                ().GetSyntax(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            String @out = doc.Html();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<a bB1-_:.=\"foo\" _9_=\"bar\" xmlns:p1=\"qux\">One</a>"
                , @out, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        // first is same, second coerced
        [NUnit.Framework.Test]
        public virtual void NormalizesAttributeNamesWithInvalidXmlStarts() {
            // digits and hyphens are valid within XML names, but not at the start
            Document doc = Org.Jsoup.Jsoup.Parse("<root 1a='one' -a='two' />", Org.Jsoup.Parser.Parser.XmlParser());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<root _1a=\"one\" _-a=\"two\" />", doc.Html(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void MakesRepairedXmlAttributeNameUnique() {
            // valid names are preserved and repaired collisions receive underscore prefixes until unique
            Document doc = Org.Jsoup.Jsoup.Parse("<root 1a='one' _1a='two' __1a='three' />", Org.Jsoup.Parser.Parser.XmlParser
                ());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<root ___1a=\"one\" _1a=\"two\" __1a=\"three\" />"
                , doc.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void CustomTagsAreFlyweights() {
            String xml = "<foo>Foo</foo><foo>Foo</foo><FOO>FOO</FOO><FOO>FOO</FOO>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, Org.Jsoup.Parser.Parser.XmlParser());
            Elements els = doc.Children();
            Org.Jsoup.Parser.Tag t1 = els[0].Tag();
            Org.Jsoup.Parser.Tag t2 = els[1].Tag();
            Org.Jsoup.Parser.Tag t3 = els[2].Tag();
            Org.Jsoup.Parser.Tag t4 = els[3].Tag();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("foo", t1.GetName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("FOO", t3.GetName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(t1, t2, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(t3, t4, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void RootHasXmlSettings() {
            Document doc = Org.Jsoup.Jsoup.Parse("<foo>", Org.Jsoup.Parser.Parser.XmlParser());
            ParseSettings settings = doc.Parser().Settings();
            NUnit.Framework.Assert.IsTrue(settings.PreserveTagCase());
            NUnit.Framework.Assert.IsTrue(settings.PreserveAttributeCase());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceXml, doc.Parser
                ().DefaultNamespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void XmlNamespace() {
            String xml = "<foo><bar><div><svg><math>Qux</bar></foo>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, Org.Jsoup.Parser.Parser.XmlParser());
            AssertXmlNamespace(doc);
            Elements els = doc.Select("*");
            foreach (Element el in els) {
                AssertXmlNamespace(el);
            }
            Document clone = ((Document)doc.Clone());
            AssertXmlNamespace(clone);
            AssertXmlNamespace(clone.ExpectFirst("bar"));
            Document shallow = ((Document)doc.ShallowClone());
            AssertXmlNamespace(shallow);
        }

        private static void AssertXmlNamespace(Element el) {
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceXml, el.Tag().Namespace
                (), iText.Sharpen.Runtime.JavaString.Format("Element %s not in XML namespace", el.TagName()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Declarations() {
            String xml = "<?xml version=\"1.0\" encoding=\"utf-8\"?><!DOCTYPE html\n" + "  PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\"\n"
                 + "  \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">" + "<!ELEMENT footnote (#PCDATA|a)*>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, Org.Jsoup.Parser.Parser.XmlParser());
            XmlDeclaration proc = (XmlDeclaration)doc.ChildNode(0);
            DocumentType doctype = (DocumentType)doc.ChildNode(1);
            XmlDeclaration decl = (XmlDeclaration)doc.ChildNode(2);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("xml", proc.Name(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1.0", proc.Attr("version"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("utf-8", proc.Attr("encoding"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("version=\"1.0\" encoding=\"utf-8\"", proc.GetWholeDeclaration
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<?xml version=\"1.0\" encoding=\"utf-8\"?>", proc
                .OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("html", doctype.Name(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("-//W3C//DTD XHTML 1.0 Transitional//EN", doctype
                .Attr("publicId"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd"
                , doctype.Attr("systemId"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">"
                , doctype.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("ELEMENT", decl.Name(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("footnote (#PCDATA|a)*", decl.GetWholeDeclaration
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            NUnit.Framework.Assert.IsTrue(decl.HasAttr("footNote"));
            NUnit.Framework.Assert.IsFalse(decl.HasAttr("ELEMENT"));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!ELEMENT footnote (#PCDATA|a)*>", decl.OuterHtml
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<?xml version=\"1.0\" encoding=\"utf-8\"?>" + "<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">"
                 + "<!ELEMENT footnote (#PCDATA|a)*>", doc.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void DeclarationWithGt() {
            // https://github.com/jhy/jsoup/issues/1947
            String xml = "<x><?xmlDeclaration att1=\"value1\" att2=\"&lt;val2>\"?></x>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, Org.Jsoup.Parser.Parser.XmlParser());
            XmlDeclaration decl = (XmlDeclaration)doc.ExpectFirst("x").ChildNode(0);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<val2>", decl.Attr("att2"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void XmlHeaderIsValid() {
            // https://github.com/jhy/jsoup/issues/2298
            String xml = "<?xml version=\"1.0\"?>\n<root></root>";
            String expect = xml;
            Document doc = Org.Jsoup.Jsoup.Parse(xml, Org.Jsoup.Parser.Parser.XmlParser().SetTrackErrors(10));
            NUnit.Framework.Assert.AreEqual(0, doc.Parser().GetErrors().Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expect, doc.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            xml = "<?xml version=\"1.0\" ?>\n<root></root>";
            doc = Org.Jsoup.Jsoup.Parse(xml, Org.Jsoup.Parser.Parser.XmlParser().SetTrackErrors(10));
            NUnit.Framework.Assert.AreEqual(0, doc.Parser().GetErrors().Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expect, doc.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void RoundtripsDoctypeInternalSubset() {
            // https://github.com/jhy/jsoup/issues/2486
            String xml = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n" + "<!DOCTYPE svg PUBLIC \"-//W3C//DTD SVG 1.1//EN\" \"http://www.w3.org/Graphics/SVG/1.1/DTD/svg11.dtd\" [\n"
                 + "<!ENTITY ns_extend \"http://ns.adobe.com/Extensibility/1.0/\">\n" + "<!ENTITY ns_ai \"http://ns.adobe.com/AdobeIllustrator/10.0/\">\n"
                 + "]>\n" + "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 100 100\">\n" + "<circle cx=\"50\" cy=\"50\" r=\"40\" fill=\"red\"/>\n"
                 + "</svg>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, Org.Jsoup.Parser.Parser.XmlParser());
            DocumentType doctype = doc.DocumentType();
            NUnit.Framework.Assert.IsNotNull(doctype);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!DOCTYPE svg PUBLIC \"-//W3C//DTD SVG 1.1//EN\" \"http://www.w3.org/Graphics/SVG/1.1/DTD/svg11.dtd\" [\n"
                 + "<!ENTITY ns_extend \"http://ns.adobe.com/Extensibility/1.0/\">\n" + "<!ENTITY ns_ai \"http://ns.adobe.com/AdobeIllustrator/10.0/\">\n"
                 + "]>", doctype.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            NUnit.Framework.Assert.IsFalse(doc.OuterHtml().Contains("]&gt;"));
        }

        [NUnit.Framework.Test]
        public virtual void DoesNotCloseDoctypeSubsetOnQuotedGt() {
            String xml = "<!DOCTYPE root [<!ENTITY example \"keep ]> quoted\">]><root/>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, Org.Jsoup.Parser.Parser.XmlParser());
            NUnit.Framework.Assert.AreEqual(2, doc.ChildNodeSize());
            DocumentType doctype = (DocumentType)doc.ChildNode(0);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!DOCTYPE root [<!ENTITY example \"keep ]> quoted\">]>"
                , doctype.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!DOCTYPE root [<!ENTITY example \"keep ]> quoted\">]><root />"
                , doc.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void PreservesEmptyDoctypeInternalSubset() {
            String xml = "<!DOCTYPE root []><root/>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, Org.Jsoup.Parser.Parser.XmlParser());
            NUnit.Framework.Assert.AreEqual(2, doc.ChildNodeSize());
            DocumentType doctype = (DocumentType)doc.ChildNode(0);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!DOCTYPE root []>", doctype.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!DOCTYPE root []><root />", doc.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void UnterminatedDoctypeSubsetConsumesToEof() {
            String xml = "<!DOCTYPE root [<!ENTITY x \"unterminated]><root/>";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.XmlParser().SetTrackErrors(10);
            Document doc = Org.Jsoup.Jsoup.Parse(xml, "", parser);
            NUnit.Framework.Assert.AreEqual(1, doc.ChildNodeSize());
            DocumentType doctype = (DocumentType)doc.ChildNode(0);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!DOCTYPE root [<!ENTITY x \"unterminated]><root/>]>"
                , doctype.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            NUnit.Framework.Assert.AreEqual(1, parser.GetErrors().Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Unexpectedly reached end of file (EOF) in input state [DoctypeInternalSubset]"
                , parser.GetErrors()[0].GetErrorMessage(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CanSetCustomRcdataTag() {
            String inner = "Blah\nblah\n<foo></foo>&quot;";
            String innerText = "Blah\nblah\n<foo></foo>\"";
            String xml = "<x><y><z>" + inner + "</z></y></x><x><z id=2></z>";
            TagSet custom = new TagSet();
            Org.Jsoup.Parser.Tag z = custom.ValueOf("z", Org.Jsoup.Parser.Parser.NamespaceXml, ParseSettings.preserveCase
                );
            z.Set(Org.Jsoup.Parser.Tag.RcData);
            Document doc = Org.Jsoup.Jsoup.Parse(xml, Org.Jsoup.Parser.Parser.XmlParser().TagSet(custom));
            Element zEl = doc.ExpectFirst("z");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotSame(z, zEl.Tag(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // not same because we copy the tagset
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(z, zEl.Tag(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(1, zEl.ChildNodeSize());
            Node child = zEl.ChildNode(0);
            NUnit.Framework.Assert.IsTrue(child is TextNode);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(innerText, ((TextNode)child).GetWholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // test fragment context parse - should parse <foo> as text
            Element z2 = doc.ExpectFirst("#2");
            z2.Html(inner);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(innerText, z2.WholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CanSetCustomDataTag() {
            String inner = "Blah\nblah\n<foo></foo>&quot;";
            // no character refs, will be as-is
            String xml = "<x><y><z>" + inner + "</z></y></x><x><z id=2></z>";
            TagSet custom = new TagSet();
            Org.Jsoup.Parser.Tag z = custom.ValueOf("z", Org.Jsoup.Parser.Parser.NamespaceXml, ParseSettings.preserveCase
                );
            z.Set(Org.Jsoup.Parser.Tag.Data);
            Document doc = Org.Jsoup.Jsoup.Parse(xml, Org.Jsoup.Parser.Parser.XmlParser().TagSet(custom));
            Element zEl = doc.ExpectFirst("z");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotSame(z, zEl.Tag(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // not same because we copy the tagset
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(z, zEl.Tag(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(1, zEl.ChildNodeSize());
            Node child = zEl.ChildNode(0);
            NUnit.Framework.Assert.IsTrue(child is DataNode);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(inner, ((DataNode)child).GetWholeData(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(inner, zEl.Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // test fragment context parse - should parse <foo> as data
            Element z2 = doc.ExpectFirst("#2");
            z2.Html(inner);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(inner, ((DataNode)child).GetWholeData(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(inner, zEl.Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CanSetCustomVoid() {
            String ns = "custom";
            String xml = "<x xmlns=custom><foo><link><meta>";
            TagSet custom = new TagSet();
            custom.ValueOf("link", ns).Set(Org.Jsoup.Parser.Tag.Void);
            custom.ValueOf("meta", ns).Set(Org.Jsoup.Parser.Tag.Void);
            custom.ValueOf("foo", "other").Set(Org.Jsoup.Parser.Tag.Void);
            // ns doesn't match, won't impact
            Document doc = Org.Jsoup.Jsoup.Parse(xml, Org.Jsoup.Parser.Parser.XmlParser().TagSet(custom));
            String expect = "<x xmlns=\"custom\"><foo><link /><meta /></foo></x>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expect, doc.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CanSupplyWithHtmlTagSet() {
            // use the properties of html tag set but without HtmlTreeBuilder rules
            String xml = "<html xmlns=" + Org.Jsoup.Parser.Parser.NamespaceHtml + "><div><script>a<b</script><img><p>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, Org.Jsoup.Parser.Parser.XmlParser().TagSet(TagSet.Html()));
            doc.GetOutputSettings().PrettyPrint(true);
            String expect = "<html xmlns=\"http://www.w3.org/1999/xhtml\">\n" + " <div>\n" + "  <script>//<![CDATA[\n"
                 + "a<b\n" + "//]]></script>\n" + "  <img />\n" + "  <p></p>\n" + " </div>\n" + "</html>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expect, doc.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            doc.GetOutputSettings().GetSyntax(Document.OutputSettings.Syntax.html);
            expect = "<html xmlns=\"http://www.w3.org/1999/xhtml\">\n" + " <div>\n" + "  <script>a<b</script>\n" + "  <img>\n"
                 + "  <p></p>\n" + " </div>\n" + "</html>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expect, doc.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void PrettyFormatsTextInline() {
            // https://github.com/jhy/jsoup/issues/2141
            String xml = "<package><metadata xmlns:dc=\"http://purl.org/dc/elements/1.1/\">\n" + "<dc:identifier id=\"pub-id\">id</dc:identifier>\n"
                 + "<dc:title>title</dc:title>\n" + "<dc:language>ja</dc:language>\n" + "<dc:description>desc</dc:description>\n"
                 + "</metadata></package>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, Org.Jsoup.Parser.Parser.XmlParser());
            doc.GetOutputSettings().PrettyPrint(true);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<package>\n" + " <metadata xmlns:dc=\"http://purl.org/dc/elements/1.1/\">\n"
                 + "  <dc:identifier id=\"pub-id\">id</dc:identifier> <dc:title>title</dc:title> <dc:language>ja</dc:language> <dc:description>desc</dc:description>\n"
                 + " </metadata>\n" + "</package>", doc.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // can customize
            Element meta = doc.ExpectFirst("metadata");
            Org.Jsoup.Parser.Tag metaTag = meta.Tag();
            metaTag.Set(Org.Jsoup.Parser.Tag.Block);
            // set all the inner els of meta to be blocks
            foreach (Element inner in meta) {
                inner.Tag().Set(Org.Jsoup.Parser.Tag.Block);
            }
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<package>\n" + " <metadata xmlns:dc=\"http://purl.org/dc/elements/1.1/\">\n"
                 + "  <dc:identifier id=\"pub-id\">id</dc:identifier>\n" + "  <dc:title>title</dc:title>\n" + "  <dc:language>ja</dc:language>\n"
                 + "  <dc:description>desc</dc:description>\n" + " </metadata>\n" + "</package>", doc.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        // namespace tests
        [NUnit.Framework.Test]
        public virtual void Xmlns() {
            // example from the xml namespace spec https://www.w3.org/TR/xml-names/
            String xml = "<?xml version=\"1.0\"?>\n" + "<!-- both namespace prefixes are available throughout -->\n" +
                 "<bk:book xmlns:bk=\"urn:loc.gov:books\" xmlns:isbn=\"urn:ISBN:0-395-36341-6\">\n" + "    <bk:title>Cheaper by the Dozen</bk:title>\n"
                 + "    <isbn:number>1568491379</isbn:number>\n" + "</bk:book>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, Org.Jsoup.Parser.Parser.XmlParser());
            Element book = doc.ExpectFirst("bk|book");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("bk:book", book.Tag().Name(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("bk", book.Tag().Prefix(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("book", book.Tag().LocalName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("urn:loc.gov:books", book.Tag().Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element title = doc.ExpectFirst("bk|title");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("bk:title", title.Tag().Name(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("urn:loc.gov:books", title.Tag().Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element number = doc.ExpectFirst("isbn|number");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("isbn:number", number.Tag().Name(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("urn:ISBN:0-395-36341-6", number.Tag().Namespace
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            // and we didn't modify the dom
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(xml, doc.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void UnprefixedDefaults() {
            String xml = "<?xml version=\"1.0\"?>\n" + "<!-- elements are in the HTML namespace, in this case by default -->\n"
                 + "<html xmlns=\"http://www.w3.org/1999/xhtml\">\n" + "  <head><title>Frobnostication</title></head>\n"
                 + "  <body><p>Moved to \n" + "    <a href=\"http://frob.example.com\">here</a>.</p></body>\n" + "</html>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, Org.Jsoup.Parser.Parser.XmlParser());
            Element html = doc.ExpectFirst("html");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceHtml, html.Tag(
                ).Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Element a = doc.ExpectFirst("a");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceHtml, a.Tag().Namespace
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void EmptyDefault() {
            String xml = "<?xml version='1.0'?>\n" + "<Beers>\n" + "  <!-- the default namespace inside tables is that of HTML -->\n"
                 + "  <table xmlns='http://www.w3.org/1999/xhtml'>\n" + "   <th><td>Name</td><td>Origin</td><td>Description</td></th>\n"
                 + "   <tr> \n" + "     <!-- no default namespace inside table cells -->\n" + "     <td><brandName xmlns=\"\">Huntsman</brandName></td>\n"
                 + "     <td><origin xmlns=\"\">Bath, UK</origin></td>\n" + "     <td>\n" + "       <details xmlns=\"\"><class>Bitter</class><hop>Fuggles</hop>\n"
                 + "         <pro>Wonderful hop, light alcohol, good summer beer</pro>\n" + "         <con>Fragile; excessive variance pub to pub</con>\n"
                 + "         </details>\n" + "        </td>\n" + "      </tr>\n" + "    </table>\n" + "  </Beers>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, Org.Jsoup.Parser.Parser.XmlParser());
            Element beers = doc.ExpectFirst("Beers");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceXml, beers.Tag(
                ).Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Element td = doc.ExpectFirst("td");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceHtml, td.Tag().
                Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Element origin = doc.ExpectFirst("origin");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", origin.Tag().Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element pro = doc.ExpectFirst("pro");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", pro.Tag().Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NamespacedAttribute() {
            String xml = "<x xmlns:edi='http://ecommerce.example.org/schema'>\n" + "  <!-- the 'taxClass' attribute's namespace is http://ecommerce.example.org/schema -->\n"
                 + "  <lineItem edi:taxClass=\"exempt\" other=foo>Baby food</lineItem>\n" + "</x>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, Org.Jsoup.Parser.Parser.XmlParser());
            Element lineItem = doc.ExpectFirst("lineItem");
            Org.Jsoup.Nodes.Attribute taxClass = lineItem.Attribute("edi:taxClass");
            NUnit.Framework.Assert.IsNotNull(taxClass);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("edi", taxClass.Prefix(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("taxClass", taxClass.LocalName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://ecommerce.example.org/schema", taxClass.
                Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Org.Jsoup.Nodes.Attribute other = lineItem.Attribute("other");
            NUnit.Framework.Assert.IsNotNull(other);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("foo", other.Value, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", other.Prefix(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("other", other.LocalName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", other.Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void RestoresNamespaceBindingsAfterNestedOverride() {
            String xml = "<root xmlns:p='/one'><p:a/><inner xmlns:p='/two'><p:b/></inner><p:c/></root>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, Org.Jsoup.Parser.Parser.XmlParser());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("/one", doc.ExpectFirst("p|a").Tag().Namespace()
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("/two", doc.ExpectFirst("p|b").Tag().Namespace()
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("/one", doc.ExpectFirst("p|c").Tag().Namespace()
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ElementsViaAppendHtmlAreNamespaced() {
            // fragment parsing inherits the context namespace scope and may override it locally
            String xml = "<out xmlns='/out'><bk:book xmlns:bk='/books' xmlns:edi='/edi'><bk:title>Test</bk:title><li edi:foo='bar'></bk:book></out>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, Org.Jsoup.Parser.Parser.XmlParser());
            // inherit bk and edi, then override bk within a nested scope
            Element book = doc.ExpectFirst("bk|book");
            book.Append("<bk:content edi:foo=qux>Content</bk:content>");
            Element @out = doc.ExpectFirst("out");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("/out", @out.Tag().Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element content = book.ExpectFirst("bk|content");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("bk:content", content.Tag().Name(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("/books", content.Tag().Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("/edi", content.Attribute("edi:foo").Namespace()
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            content.Append("<data>Data</data><html xmlns='/html' xmlns:bk='/update'><p>Foo</p><bk:news>News</bk:news></html><bk:after edi:foo='after'/>"
                );
            // p uses the local default, news uses the local bk, and after returns to the inherited bk
            Element p = content.ExpectFirst("p");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("/html", p.Tag().Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element news = content.ExpectFirst("bk|news");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("/update", news.Tag().Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element data = content.ExpectFirst("data");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("/out", data.Tag().Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element after = content.ExpectFirst("bk|after");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("/books", after.Tag().Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("/edi", after.Attribute("edi:foo").Namespace(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SelfClosingOK() {
            // In XML, all tags can be self-closing regardless of tag type
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.XmlParser().SetTrackErrors(10);
            String xml = "<div id='1'/><p/><div>Foo</div><div></div><foo></foo>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, "", parser);
            ParseErrorList errors = parser.GetErrors();
            NUnit.Framework.Assert.AreEqual(0, errors.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div id=\"1\" /><p /><div>Foo</div><div /><foo></foo>"
                , TextUtil.StripNewlines(doc.OuterHtml()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        // we infer that empty els can be represented with self-closing if seen in parse
        [NUnit.Framework.Test]
        public virtual void XmlParserHasDefaultDepth() {
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.XmlParser();
            Document doc = Org.Jsoup.Jsoup.Parse(DeepXml(600), "", parser);
            Element target = doc.SelectFirst("target");
            NUnit.Framework.Assert.IsNotNull(target);
            NUnit.Framework.Assert.AreEqual(512, parser.GetMaxDepth());
            NUnit.Framework.Assert.AreEqual(parser.GetMaxDepth(), Depth(target));
        }

        [NUnit.Framework.Test]
        public virtual void XmlParserCanUseUnlimitedDepth() {
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.XmlParser().SetMaxDepth(int.MaxValue);
            Document doc = Org.Jsoup.Jsoup.Parse(DeepXml(600), "", parser);
            Element target = doc.SelectFirst("target");
            NUnit.Framework.Assert.IsNotNull(target);
            NUnit.Framework.Assert.IsTrue(Depth(target) > 512);
        }

        [NUnit.Framework.Test]
        public virtual void XmlParserRespectsConfiguredMaxDepth() {
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.XmlParser().SetMaxDepth(5);
            Document doc = Org.Jsoup.Jsoup.Parse(DeepXml(100), "", parser);
            Element target = doc.SelectFirst("target");
            NUnit.Framework.Assert.IsNotNull(target);
            NUnit.Framework.Assert.AreEqual(parser.GetMaxDepth(), Depth(target));
        }

        [NUnit.Framework.Test]
        public virtual void DeepEndTagClosesElement() {
            StringBuilder xml = new StringBuilder("<root><ancestor>");
            for (int i = 0; i < 300; i++) {
                xml.Append("<n>");
            }
            xml.Append("</ancestor><target />");
            Document doc = Org.Jsoup.Jsoup.Parse(xml.ToString(), "", Org.Jsoup.Parser.Parser.XmlParser());
            Element target = doc.ExpectFirst("target");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("root", ((Element)target.Parent()).NormalName(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NamespaceScopeTracksDepthPruning() {
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.XmlParser().SetMaxDepth(3);
            Document doc = Org.Jsoup.Jsoup.Parse("<a><b><x xmlns:p='/pruned'><p:y/></x></b></a>", "", parser);
            Element y = doc.ExpectFirst("p|y");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceXml, y.Tag().Namespace
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("b", ((Element)y.Parent()).NormalName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            doc = Org.Jsoup.Jsoup.Parse("<a><b><x><q:y xmlns:q='/incoming'/></x></b></a>", "", parser);
            y = doc.ExpectFirst("q|y");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("/incoming", y.Tag().Namespace(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        private static String DeepXml(int depth) {
            StringBuilder xml = new StringBuilder("<root>");
            for (int i = 0; i < depth; i++) {
                xml.Append("<n>");
            }
            xml.Append("<target />");
            for (int i = 0; i < depth; i++) {
                xml.Append("</n>");
            }
            xml.Append("</root>");
            return xml.ToString();
        }

        private static int Depth(Element el) {
            int d = 0;
            while ((el = (Element)((Element)el.Parent())) != null) {
                d++;
            }
            return d;
        }
    }
}
