/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using Org.Jsoup.Nodes;
using Org.Jsoup.Select;

namespace Org.Jsoup.Parser {
    /// <summary>Test suite for attribute parser.</summary>
    /// <author>Jonathan Hedley, jonathan@hedley.net</author>
    [NUnit.Framework.Category("UnitTest")]
    public class AttributeParseTest {
        [NUnit.Framework.Test]
        public virtual void ParsesRoughAttributeString() {
            String html = "<a id=\"123\" class=\"baz = 'bar'\" style = 'border: 2px'qux zim foo = 12 mux=18 />";
            // should be: <id=123>, <class=baz = 'bar'>, <qux=>, <zim=>, <foo=12>, <mux.=18>
            Element el = Org.Jsoup.Jsoup.Parse(html).GetElementsByTag("a")[0];
            Org.Jsoup.Nodes.Attributes attr = el.Attributes();
            NUnit.Framework.Assert.AreEqual(7, attr.Size());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("123", attr.Get("id"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("baz = 'bar'", attr.Get("class"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("border: 2px", attr.Get("style"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", attr.Get("qux"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", attr.Get("zim"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("12", attr.Get("foo"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("18", attr.Get("mux"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesNewLinesAndReturns() {
            String html = "<a\r\nfoo='bar\r\nqux'\r\nbar\r\n=\r\ntwo>One</a>";
            Element el = Org.Jsoup.Jsoup.Parse(html).Select("a").First();
            NUnit.Framework.Assert.AreEqual(2, el.Attributes().Size());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("bar\r\nqux", el.Attr("foo"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // currently preserves newlines in quoted attributes. todo confirm if should.
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("two", el.Attr("bar"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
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
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", attr.Get("=empty"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void StrictAttributeUnescapes() {
            String html = "<a id=1 href='?foo=bar&mid&lt=true'>One</a> <a id=2 href='?foo=bar&lt;qux&lg=1'>Two</a>";
            Elements els = Org.Jsoup.Jsoup.Parse(html).Select("a");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("?foo=bar&mid&lt=true", els.First().Attr("href")
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("?foo=bar<qux&lg=1", els.Last().Attr("href"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void MoreAttributeUnescapes() {
            String html = "<a href='&wr_id=123&mid-size=true&ok=&wr'>Check</a>";
            Elements els = Org.Jsoup.Jsoup.Parse(html).Select("a");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("&wr_id=123&mid-size=true&ok=&wr", els.First().Attr
                ("href"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void ParsesBooleanAttributes() {
            String html = "<a normal=\"123\" boolean empty=\"\"></a>";
            Element el = Org.Jsoup.Jsoup.Parse(html).Select("a").First();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("123", el.Attr("normal"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", el.Attr("boolean"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", el.Attr("empty"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            IList<Org.Jsoup.Nodes.Attribute> attributes = el.Attributes().AsList();
            NUnit.Framework.Assert.AreEqual(3, attributes.Count, "There should be 3 attribute present");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(html, el.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        // vets boolean syntax
        [NUnit.Framework.Test]
        public virtual void DropsSlashFromAttributeName() {
            String html = "<img /onerror='doMyJob'/>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            NUnit.Framework.Assert.IsFalse(iText.Sharpen.Runtime.JavaList.IsEmpty(doc.Select("img[onerror]")), "SelfClosingStartTag ignores last character"
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<img onerror=\"doMyJob\">", doc.Body().Html(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            doc = Org.Jsoup.Jsoup.Parse(html, "", Org.Jsoup.Parser.Parser.XmlParser());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<img onerror=\"doMyJob\" />", doc.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }
    }
}
