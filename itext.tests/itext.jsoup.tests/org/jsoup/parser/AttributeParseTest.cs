/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using Org.Jsoup.Nodes;
using Org.Jsoup.Select;

namespace Org.Jsoup.Parser {
    /// <summary>Test suite for attribute parser.</summary>
    /// <author>Jonathan Hedley, jonathan@hedley.net</author>
    public class AttributeParseTest {
        [NUnit.Framework.Test]
        public virtual void ParsesRoughAttributeString() {
            String html = "<a id=\"123\" class=\"baz = 'bar'\" style = 'border: 2px'qux zim foo = 12 mux=18 />";
            // should be: <id=123>, <class=baz = 'bar'>, <qux=>, <zim=>, <foo=12>, <mux.=18>
            Element el = Org.Jsoup.Jsoup.Parse(html).GetElementsByTag("a")[0];
            Org.Jsoup.Nodes.Attributes attr = el.Attributes();
            NUnit.Framework.Assert.AreEqual(7, attr.Size());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("123", attr.Get("id"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("baz = 'bar'", attr.Get("class"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("border: 2px", attr.Get("style"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", attr.Get("qux"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", attr.Get("zim"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("12", attr.Get("foo"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("18", attr.Get("mux"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesNewLinesAndReturns() {
            String html = "<a\r\nfoo='bar\r\nqux'\r\nbar\r\n=\r\ntwo>One</a>";
            Element el = Org.Jsoup.Jsoup.Parse(html).Select("a").First();
            NUnit.Framework.Assert.AreEqual(2, el.Attributes().Size());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("bar\r\nqux", el.Attr("foo"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // currently preserves newlines in quoted attributes. todo confirm if should.
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("two", el.Attr("bar"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ParsesEmptyString() {
            String html = "<a />";
            Element el = Org.Jsoup.Jsoup.Parse(html).GetElementsByTag("a")[0];
            Org.Jsoup.Nodes.Attributes attr = el.Attributes();
            NUnit.Framework.Assert.AreEqual(0, attr.Size());
        }

        [NUnit.Framework.Test]
        public virtual void CanStartWithEq() {
            String html = "<a =empty />";
            // TODO this is the weirdest thing in the spec - why not consider this an attribute with an empty name, not where name is '='?
            // am I reading it wrong? https://html.spec.whatwg.org/multipage/parsing.html#before-attribute-name-state
            Element el = Org.Jsoup.Jsoup.Parse(html).GetElementsByTag("a")[0];
            Org.Jsoup.Nodes.Attributes attr = el.Attributes();
            NUnit.Framework.Assert.AreEqual(1, attr.Size());
            NUnit.Framework.Assert.IsTrue(attr.HasKey("=empty"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", attr.Get("=empty"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void StrictAttributeUnescapes() {
            String html = "<a id=1 href='?foo=bar&mid&lt=true'>One</a> <a id=2 href='?foo=bar&lt;qux&lg=1'>Two</a>";
            Elements els = Org.Jsoup.Jsoup.Parse(html).Select("a");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("?foo=bar&mid&lt=true", els.First().Attr("href"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("?foo=bar<qux&lg=1", els.Last().Attr("href"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void MoreAttributeUnescapes() {
            String html = "<a href='&wr_id=123&mid-size=true&ok=&wr'>Check</a>";
            Elements els = Org.Jsoup.Jsoup.Parse(html).Select("a");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("&wr_id=123&mid-size=true&ok=&wr", els.First().Attr("href"
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ParsesBooleanAttributes() {
            String html = "<a normal=\"123\" boolean empty=\"\"></a>";
            Element el = Org.Jsoup.Jsoup.Parse(html).Select("a").First();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("123", el.Attr("normal"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", el.Attr("boolean"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", el.Attr("empty"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            IList<Org.Jsoup.Nodes.Attribute> attributes = el.Attributes().AsList();
            NUnit.Framework.Assert.AreEqual(3, attributes.Count, "There should be 3 attribute present");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(html, el.OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        // vets boolean syntax
        [NUnit.Framework.Test]
        public virtual void DropsSlashFromAttributeName() {
            String html = "<img /onerror='doMyJob'/>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            NUnit.Framework.Assert.IsFalse(SharpenRuntime.JavaList.IsEmpty(doc.Select("img[onerror]")), "SelfClosingStartTag ignores last character"
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<img onerror=\"doMyJob\">", doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            doc = Org.Jsoup.Jsoup.Parse(html, "", Org.Jsoup.Parser.Parser.XmlParser());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<img onerror=\"doMyJob\" />", doc.Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }
    }
}
