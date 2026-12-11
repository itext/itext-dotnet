/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.IO;
using Org.Jsoup.Integration;

namespace Org.Jsoup.Nodes {
    /// <summary>Test for the HTML / XML serialization of elements, including the Pretty Printer, Outline mode, and the base.
    ///     </summary>
    [NUnit.Framework.Category("UnitTest")]
    public class PrinterTest {
        [NUnit.Framework.Test]
        public virtual void Pretty() {
            // parse /printertests/input-1.html, check formatted same as pretty-1.html
            FileInfo @in = Org.Jsoup.Integration.ParseTest.GetFile("/printertests/input-1.html");
            Document doc = Org.Jsoup.Jsoup.Parse(@in);
            String expected = ParseTest.GetFileAsString(Org.Jsoup.Integration.ParseTest.GetFile("/printertests/pretty-1.html"
                ));
            String html = doc.Html();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expected, html, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(html, doc.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Passthru() {
            // disable pretty, should be almost 1:1 of input (other than a couple parse normalizations; doctype, pre)
            FileInfo @in = Org.Jsoup.Integration.ParseTest.GetFile("/printertests/input-1.html");
            Document doc = Org.Jsoup.Jsoup.Parse(@in);
            doc.GetOutputSettings().PrettyPrint(false);
            String expected = ParseTest.GetFileAsString(Org.Jsoup.Integration.ParseTest.GetFile("/printertests/passthru-1.html"
                ));
            String html = doc.Html();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expected, html, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(html, doc.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Outline() {
            // outline mode, most everything gets indented
            FileInfo @in = Org.Jsoup.Integration.ParseTest.GetFile("/printertests/input-1.html");
            Document doc = Org.Jsoup.Jsoup.Parse(@in);
            doc.GetOutputSettings().Outline(true);
            String expected = ParseTest.GetFileAsString(Org.Jsoup.Integration.ParseTest.GetFile("/printertests/outline-1.html"
                ));
            String html = doc.Html();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expected, html, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(html, doc.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SequentialTextNodesDontCollapse() {
            // tests that the pretty printer does not collapse (trim leading | trailing whitespace) when there are
            // sequential textnodes. That doesn't happen in a parse, but can when manipulated.
            Document doc = Org.Jsoup.Jsoup.Parse("<div><div></div>Hello</div>");
            // needs to be text that would indent
            Element div = doc.ExpectFirst("div");
            TextNode hello = (TextNode)div.ChildNode(1);
            hello.After(" there.");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello", hello.GetWholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" there.", ((TextNode)hello.NextSibling()).GetWholeText
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello there.", div.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div></div>\nHello there.", div.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div>\n <div></div>\n Hello there.\n</div>", div
                .OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void SequentialTextNodesCollapseAdjacentWhitespace() {
            // https://github.com/jhy/jsoup/pull/2349
            // Tests that the pretty printer collapses whitespace between sequential text nodes into a single space.
            // This must also work with intermediate empty and blank text nodes.
            Document doc = Org.Jsoup.Jsoup.ParseBodyFragment("Before <span> </span> After");
            ((Element)((Element)((Element)((Element)doc.ExpectFirst("span").After(new TextNode(""))).After(new TextNode
                (""))).After(new TextNode(" "))).After(new TextNode(""))).Remove();
            NUnit.Framework.Assert.AreEqual(6, doc.Body().TextNodes().Count);
            // no collapse before printing
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Before After", doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void DontCollapseTextAfterNonElements() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><div></div>Hello <!-- -_- --> there</div>");
            Element body = doc.Body();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello there", body.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div>\n <div></div>\n Hello <!-- -_- -->\n  there\n</div>"
                , body.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void SpaceAfterSpanInBlock() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div> <span>Span</span> \n Text  <span>Follow</span></div> <p> <span>Span</span>  Text <span>Follow</span> </p>"
                );
            Element body = doc.Body();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Span Text Follow Span Text Follow", body.Text()
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div>\n <span>Span</span> Text <span>Follow</span>\n</div>\n<p><span>Span</span> Text <span>Follow</span></p>"
                , body.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }
    }
}
