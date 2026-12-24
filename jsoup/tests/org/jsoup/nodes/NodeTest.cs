/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using System.Text;
using Org.Jsoup;
using Org.Jsoup.Helper;
using Org.Jsoup.Select;
using static Org.Jsoup.Parser.Parser;

namespace Org.Jsoup.Nodes {
    /// <summary>Tests Nodes</summary>
    /// <author>Jonathan Hedley, jonathan@hedley.net</author>
    [NUnit.Framework.Category("UnitTest")]
    public class NodeTest {
        [NUnit.Framework.Test]
        public virtual void HandlesBaseUri() {
            Org.Jsoup.Parser.Tag tag = Org.Jsoup.Parser.Tag.ValueOf("a");
            Org.Jsoup.Nodes.Attributes attribs = new Org.Jsoup.Nodes.Attributes();
            attribs.Put("relHref", (String)"/foo");
            attribs.Put("absHref", (String)"http://bar/qux");
            Element noBase = new Element(tag, "", attribs);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", noBase.AbsUrl("relHref"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // with no base, should NOT fallback to href attrib, whatever it is
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://bar/qux", noBase.AbsUrl("absHref"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // no base but valid attrib, return attrib
            Element withBase = new Element(tag, "http://foo/", attribs);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://foo/foo", withBase.AbsUrl("relHref"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // construct abs from base + rel
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://bar/qux", withBase.AbsUrl("absHref"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // href is abs, so returns that
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", withBase.AbsUrl("noval"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element dodgyBase = new Element(tag, "wtf://no-such-protocol/", attribs);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://bar/qux", dodgyBase.AbsUrl("absHref"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // base fails, but href good, so get that
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", dodgyBase.AbsUrl("relHref"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        // base fails, only rel href, so return nothing
        [NUnit.Framework.Test]
        public virtual void SetBaseUriIsRecursive() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p></p></div>");
            String baseUri = "https://jsoup.org";
            doc.SetBaseUri(baseUri);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(baseUri, doc.BaseUri(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(baseUri, doc.Select("div").First().BaseUri(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(baseUri, doc.Select("p").First().BaseUri(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesAbsPrefix() {
            Document doc = Org.Jsoup.Jsoup.Parse("<a href=/foo>Hello</a>", "https://jsoup.org/");
            Element a = doc.Select("a").First();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("/foo", a.Attr("href"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("https://jsoup.org/foo", a.Attr("abs:href"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsTrue(a.HasAttr("abs:href"));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesAbsOnImage() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p><img src=\"/rez/osi_logo.png\" /></p>", "https://jsoup.org/");
            Element img = doc.Select("img").First();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("https://jsoup.org/rez/osi_logo.png", img.Attr("abs:src"
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(img.AbsUrl("src"), img.Attr("abs:src"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesAbsPrefixOnHasAttr() {
            // 1: no abs url; 2: has abs url
            Document doc = Org.Jsoup.Jsoup.Parse("<a id=1 href='/foo'>One</a> <a id=2 href='https://jsoup.org/'>Two</a>"
                );
            Element one = doc.Select("#1").First();
            Element two = doc.Select("#2").First();
            NUnit.Framework.Assert.IsFalse(one.HasAttr("abs:href"));
            NUnit.Framework.Assert.IsTrue(one.HasAttr("href"));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", one.AbsUrl("href"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsTrue(two.HasAttr("abs:href"));
            NUnit.Framework.Assert.IsTrue(two.HasAttr("href"));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("https://jsoup.org/", two.AbsUrl("href"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void LiteralAbsPrefix() {
            // if there is a literal attribute "abs:xxx", don't try and make absolute.
            Document doc = Org.Jsoup.Jsoup.Parse("<a abs:href='odd'>One</a>");
            Element el = doc.Select("a").First();
            NUnit.Framework.Assert.IsTrue(el.HasAttr("abs:href"));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("odd", el.Attr("abs:href"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandleAbsOnFileUris() {
            Document doc = Org.Jsoup.Jsoup.Parse("<a href='password'>One/a><a href='/var/log/messages'>Two</a>", "file:/etc/"
                );
            Element one = doc.Select("a").First();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("file:/etc/password", one.AbsUrl("href"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element two = doc.Select("a")[1];
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("file:/var/log/messages", two.AbsUrl("href"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandleAbsOnLocalhostFileUris() {
            Document doc = Org.Jsoup.Jsoup.Parse("<a href='password'>One/a><a href='/var/log/messages'>Two</a>", "file://localhost/etc/"
                );
            Element one = doc.Select("a").First();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("file://localhost/etc/password", one.AbsUrl("href"
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesAbsOnProtocolessAbsoluteUris() {
            Document doc1 = Org.Jsoup.Jsoup.Parse("<a href='//example.net/foo'>One</a>", "http://example.com/");
            Document doc2 = Org.Jsoup.Jsoup.Parse("<a href='//example.net/foo'>One</a>", "https://example.com/");
            Element one = doc1.Select("a").First();
            Element two = doc2.Select("a").First();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.net/foo", one.AbsUrl("href"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("https://example.net/foo", two.AbsUrl("href"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Document doc3 = Org.Jsoup.Jsoup.Parse("<img src=//www.google.com/images/errors/logo_sm.gif alt=Google>", "https://google.com"
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("https://www.google.com/images/errors/logo_sm.gif"
                , doc3.Select("img").Attr("abs:src"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        /*
        Test for an issue with Java's abs URL handler.
        */
        [NUnit.Framework.Test]
        public virtual void AbsHandlesRelativeQuery() {
            Document doc = Org.Jsoup.Jsoup.Parse("<a href='?foo'>One</a> <a href='bar.html?foo'>Two</a>", "https://jsoup.org/path/file?bar"
                );
            Element a1 = doc.Select("a").First();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("https://jsoup.org/path/file?foo", a1.AbsUrl("href"
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            Element a2 = doc.Select("a")[1];
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("https://jsoup.org/path/bar.html?foo", a2.AbsUrl
                ("href"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void AbsHandlesDotFromIndex() {
            Document doc = Org.Jsoup.Jsoup.Parse("<a href='./one/two.html'>One</a>", "http://example.com");
            Element a1 = doc.Select("a").First();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("http://example.com/one/two.html", a1.AbsUrl("href"
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesAbsOnUnknownProtocols() {
            // https://github.com/jhy/jsoup/issues/1610
            // URL would throw on unknown protocol tel: as no stream handler is registered
            String[] urls = new String[] { "mailto:example@example.com", "tel:867-5309" };
            // mail has a handler, tel doesn't
            foreach (String url in urls) {
                Org.Jsoup.Nodes.Attributes attr = new Org.Jsoup.Nodes.Attributes().Put("href", (String)url);
                Element noBase = new Element(Org.Jsoup.Parser.Tag.ValueOf("a"), null, attr);
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(url, noBase.AbsUrl("href"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
                Element withBase = new Element(Org.Jsoup.Parser.Tag.ValueOf("a"), "http://example.com/", attr);
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(url, withBase.AbsUrl("href"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
            }
        }

        [NUnit.Framework.Test]
        public virtual void TestRemove() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One <span>two</span> three</p>");
            Element p = doc.Select("p").First();
            p.ChildNode(0).Remove();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("two three", p.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<span>two</span> three", TextUtil.StripNewlines
                (p.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void RemoveOnOrphanIsNoop() {
            // https://github.com/jhy/jsoup/issues/1898
            Element node = new Element("div");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(node.ParentNode(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            node.Remove();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(node.ParentNode(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestReplace() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One <span>two</span> three</p>");
            Element p = doc.Select("p").First();
            Element insert = doc.CreateElement("em").Text("foo");
            p.ChildNode(1).ReplaceWith(insert);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One <em>foo</em> three", p.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestReplaceTwice() {
            // https://github.com/jhy/jsoup/issues/2212
            Document doc = Org.Jsoup.Jsoup.Parse("<p><span>Child One</span><span>Child Two</span><span>Child Three</span><span>Child Four</span></p>"
                );
            Elements children = doc.Select("p").First().Children();
            // first swap 0 and 1
            children.Set(0, children.Set(1, children[0]));
            // then swap 1 and 2
            children.Set(2, children.Set(1, children[2]));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Child TwoChild ThreeChild OneChild Four", TextUtil
                .StripNewlines(children.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void RejectsSelfParenting() {
            Element element = new Element("div");
            ValidationException exception = NUnit.Framework.Assert.Catch<ValidationException>(() => element.AppendChild
                (element));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Cannot add a node here because it would create a cycle."
                , exception.Message, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(((Element)element.Parent()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(0, element.ChildNodeSize());
        }

        [NUnit.Framework.Test]
        public virtual void RejectsAncestorAsChild() {
            Element root = new Element("root");
            Element child = root.AppendElement("child");
            Element descendant = child.AppendElement("descendant");
            String originalHtml = root.OuterHtml();
            NUnit.Framework.Assert.Catch<ValidationException>(() => descendant.AppendChild(root));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(originalHtml, root.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(((Element)root.Parent()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(root, ((Element)child.Parent()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(child, ((Element)descendant.Parent()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void RejectsAncestorReplacement() {
            Element root = new Element("root");
            Element child = root.AppendElement("child");
            child.AppendElement("descendant");
            String originalHtml = root.OuterHtml();
            NUnit.Framework.Assert.Catch<ValidationException>(() => child.ReplaceWith(root));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(originalHtml, root.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(((Element)root.Parent()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(root, ((Element)child.Parent()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void RejectsCyclicBatchAtomically() {
            Element source = new Element("source");
            Element movable = source.AppendElement("movable");
            Element ancestor = new Element("ancestor");
            Element target = ancestor.AppendElement("target");
            String sourceHtml = source.OuterHtml();
            String ancestorHtml = ancestor.OuterHtml();
            NUnit.Framework.Assert.Catch<ValidationException>(() => target.InsertChildren(0, movable, ancestor));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(sourceHtml, source.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(ancestorHtml, ancestor.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(source, ((Element)movable.Parent()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(((Element)ancestor.Parent()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(ancestor, ((Element)target.Parent()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void RejectsCyclicWholeSourceMove() {
            Element source = new Element("source");
            Element ancestor = source.AppendElement("ancestor");
            Element target = ancestor.AppendElement("target");
            String originalHtml = source.OuterHtml();
            NUnit.Framework.Assert.Catch<ValidationException>(() => target.InsertChildren(0, source.ChildNodes()));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(originalHtml, source.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(((Element)source.Parent()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(source, ((Element)ancestor.Parent()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(ancestor, ((Element)target.Parent()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void AllowsPopulatedSubtreeMove() {
            Element source = new Element("source");
            Element subtree = source.AppendElement("subtree");
            subtree.AppendElement("child").Text("One");
            Element target = new Element("target");
            target.AppendChild(subtree);
            NUnit.Framework.Assert.AreEqual(0, source.ChildNodeSize());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(target, ((Element)subtree.Parent()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(subtree, target.ChildNode(0), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", target.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void OwnerDocument() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>Hello");
            Element p = doc.Select("p").First();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(p.OwnerDocument(), doc, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(doc.OwnerDocument(), doc, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(((Element)doc.Parent()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Root() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>Hello");
            Element p = doc.Select("p").First();
            Node root = ((Element)p.Root());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(doc, root, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(root.Parent(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(((Element)doc.Root()), doc, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(((Element)doc.Root()), doc.OwnerDocument(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element standAlone = new Element(Org.Jsoup.Parser.Tag.ValueOf("p"), "");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(((Element)standAlone.Parent()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(((Element)standAlone.Root()), standAlone, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(standAlone.OwnerDocument(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Before() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One <b>two</b> three</p>");
            Element newNode = new Element(Org.Jsoup.Parser.Tag.ValueOf("em"), "");
            newNode.AppendText("four");
            doc.Select("b").First().Before(newNode);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>One <em>four</em><b>two</b> three</p>", doc.
                Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            doc.Select("b").First().Before("<i>five</i>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>One <em>four</em><i>five</i><b>two</b> three</p>"
                , doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void BeforeShuffle() {
            // https://github.com/jhy/jsoup/issues/1898
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One<p>Two<p>Three</div>");
            Element div = doc.Select("div")[0];
            Elements ps = doc.Select("p");
            Element p1 = ps[0];
            Element p2 = ps[1];
            Element p3 = ps[2];
            p2.Before(p1);
            p3.Before(p2);
            // ^ should be no-ops, they are already before
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One Two Three", div.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            p2.Before(p1);
            p1.Before(p3);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Three One Two", div.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void After() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One <b>two</b> three</p>");
            Element newNode = new Element(Org.Jsoup.Parser.Tag.ValueOf("em"), "");
            newNode.AppendText("four");
            doc.Select("b").First().After(newNode);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>One <b>two</b><em>four</em> three</p>", doc.
                Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            doc.Select("b").First().After("<i>five</i>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>One <b>two</b><i>five</i><em>four</em> three</p>"
                , doc.Body().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void AfterShuffle() {
            // https://github.com/jhy/jsoup/issues/1898
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One<p>Two<p>Three</div>");
            Element div = doc.Select("div")[0];
            Elements ps = doc.Select("p");
            Element p1 = ps[0];
            Element p2 = ps[1];
            Element p3 = ps[2];
            p1.After(p2);
            p2.After(p3);
            // ^ should be no-ops, they are already before
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One Two Three", div.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            p3.After(p1);
            p1.After(p2);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Three One Two", div.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Unwrap() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div>One <span>Two <b>Three</b></span> Four</div>");
            Element span = doc.Select("span").First();
            Node twoText = span.ChildNode(0);
            Node node = span.Unwrap();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div>One Two <b>Three</b> Four</div>", TextUtil
                .StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsTrue(node is TextNode);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two ", ((TextNode)node).Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(node, twoText, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(node.Parent(), doc.Select("div").First(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void UnwrapNoChildren() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div>One <span></span> Two</div>");
            Element span = doc.Select("span").First();
            Node node = span.Unwrap();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div>One Two</div>", TextUtil.StripNewlines(doc
                .Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(node, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Traverse() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>Hello</p></div><div>There</div>");
            StringBuilder accum = new StringBuilder();
            doc.Select("div").First().Traverse(new _NodeVisitor_381(accum));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div><p><#text></#text></p></div>", accum.ToString
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        private sealed class _NodeVisitor_381 : NodeVisitor {
            public _NodeVisitor_381(StringBuilder accum) {
                this.accum = accum;
            }

            public override void Head(Node node, int depth) {
                accum.Append("<").Append(node.NodeName()).Append(">");
            }

            public override void Tail(Node node, int depth) {
                accum.Append("</").Append(node.NodeName()).Append(">");
            }

            private readonly StringBuilder accum;
        }

        [NUnit.Framework.Test]
        public virtual void ForEachNode() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>Hello</p></div><div>There</div><div id=1>Gone<p></div>");
            doc.ForEachNode((node) => {
                if (node is TextNode) {
                    TextNode textNode = (TextNode)node;
                    if (textNode.Text().Equals("There")) {
                        textNode.Text("There Now");
                        textNode.After("<p>Another");
                    }
                }
                else {
                    if (node.Attr("id").Equals("1")) {
                        node.Remove();
                    }
                }
            }
            );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div><p>Hello</p></div><div>There Now<p>Another</p></div>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void OrphanNodeReturnsNullForSiblingElements() {
            Node node = new Element(Org.Jsoup.Parser.Tag.ValueOf("p"), "");
            Element el = new Element(Org.Jsoup.Parser.Tag.ValueOf("p"), "");
            NUnit.Framework.Assert.AreEqual(0, node.SiblingIndex());
            NUnit.Framework.Assert.AreEqual(0, node.SiblingNodes().Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(node.PreviousSibling(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(node.NextSibling(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(0, el.SiblingElements().Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(el.PreviousElementSibling(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(el.NextElementSibling(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NodeIsNotASiblingOfItself() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><p>One<p>Two<p>Three</div>");
            Element p2 = doc.Select("p")[1];
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", p2.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            IList<Node> nodes = p2.SiblingNodes();
            NUnit.Framework.Assert.AreEqual(2, nodes.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>One</p>", nodes[0].OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>Three</p>", nodes[1].OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ChildNodesCopy() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div id=1>Text 1 <p>One</p> Text 2 <p>Two<p>Three</div><div id=2>");
            Element div1 = doc.Select("#1").First();
            Element div2 = doc.Select("#2").First();
            IList<Node> divChildren = div1.ChildNodesCopy();
            NUnit.Framework.Assert.AreEqual(5, divChildren.Count);
            TextNode tn1 = (TextNode)div1.ChildNode(0);
            TextNode tn2 = (TextNode)divChildren[0];
            tn2.Text("Text 1 updated");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Text 1 ", tn1.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            div2.InsertChildren(-1, divChildren);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div id=\"1\">Text 1<p>One</p>Text 2<p>Two</p><p>Three</p></div><div id=\"2\">Text 1 updated<p>One</p>Text 2<p>Two</p><p>Three</p></div>"
                , TextUtil.StripNewlines(doc.Body().Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SupportsClone() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div class=foo>Text</div>");
            Element el = doc.Select("div").First();
            NUnit.Framework.Assert.IsTrue(el.HasClass("foo"));
            Element elClone = ((Document)doc.Clone()).Select("div").First();
            NUnit.Framework.Assert.IsTrue(elClone.HasClass("foo"));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Text", elClone.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            el.RemoveClass("foo");
            el.Text("None");
            NUnit.Framework.Assert.IsFalse(el.HasClass("foo"));
            NUnit.Framework.Assert.IsTrue(elClone.HasClass("foo"));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("None", el.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Text", elClone.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ChangingAttributeValueShouldReplaceExistingAttributeCaseInsensitive() {
            Document document = Org.Jsoup.Jsoup.Parse("<INPUT id=\"foo\" NAME=\"foo\" VALUE=\"\">");
            Element inputElement = document.Select("#foo").First();
            inputElement.Attr("value", "bar");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(SingletonAttributes(), GetAttributesCaseInsensitive
                (inputElement), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        private Org.Jsoup.Nodes.Attributes GetAttributesCaseInsensitive(Element element) {
            Org.Jsoup.Nodes.Attributes matches = new Org.Jsoup.Nodes.Attributes();
            foreach (Org.Jsoup.Nodes.Attribute attribute in element.Attributes()) {
                if (iText.Sharpen.Runtime.JavaString.EqualsIgnoreCase(attribute.Key, "value")) {
                    matches.Put(attribute);
                }
            }
            return matches;
        }

        private Org.Jsoup.Nodes.Attributes SingletonAttributes() {
            Org.Jsoup.Nodes.Attributes attributes = new Org.Jsoup.Nodes.Attributes();
            attributes.Put("value", (String)"bar");
            return attributes;
        }

        [NUnit.Framework.Test]
        public virtual void ClonedNodesHaveOwnerDocsAndIndependentSettings() {
            // https://github.com/jhy/jsoup/issues/763
            Document doc = Org.Jsoup.Jsoup.Parse("<div>Text</div><div>Two</div>");
            doc.GetOutputSettings().PrettyPrint(false);
            Element div = doc.SelectFirst("div");
            NUnit.Framework.Assert.IsNotNull(div);
            TextNode text = (TextNode)div.ChildNode(0);
            NUnit.Framework.Assert.IsNotNull(text);
            TextNode textClone = ((TextNode)text.Clone());
            Document docClone = textClone.OwnerDocument();
            NUnit.Framework.Assert.IsNotNull(docClone);
            NUnit.Framework.Assert.IsFalse(docClone.GetOutputSettings().PrettyPrint());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotSame(doc, docClone, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            doc.GetOutputSettings().PrettyPrint(true);
            NUnit.Framework.Assert.IsTrue(doc.GetOutputSettings().PrettyPrint());
            NUnit.Framework.Assert.IsFalse(docClone.GetOutputSettings().PrettyPrint());
            NUnit.Framework.Assert.AreEqual(1, docClone.ChildNodes().Count);
            // check did not get the second div as the owner's children
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(textClone, docClone.ChildNode(0), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        // note not the head or the body -- not normalized
        [NUnit.Framework.Test]
        public virtual void FirstAndLastChild() {
            String html = "<div>One <span>Two</span> <a href></a> Three</div>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element div = doc.SelectFirst("div");
            Element a = doc.SelectFirst("a");
            NUnit.Framework.Assert.IsNotNull(div);
            NUnit.Framework.Assert.IsNotNull(a);
            // nodes
            TextNode first = (TextNode)div.FirstChild();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One ", first.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            TextNode last = (TextNode)div.LastChild();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" Three", last.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(a.FirstChild(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(a.LastChild(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // elements
            Element firstEl = div.FirstElementChild();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("span", firstEl.TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Element lastEl = div.LastElementChild();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("a", lastEl.TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(a.FirstElementChild(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(a.LastElementChild(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(firstEl.FirstElementChild(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNull(firstEl.LastElementChild(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void FirstLastSibling() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div><span>One</span> Two <span>Three</span>");
            Elements spans = doc.Select("span");
            TextNode text = (TextNode)spans.First().NextSibling();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(spans[0], text.FirstSibling(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(spans[1], text.LastSibling(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NodeName() {
            Element div = new Element("DIV");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("DIV", div.TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("DIV", div.NodeName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("div", div.NormalName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsTrue(div.NameIs("div"));
            TextNode text = new TextNode("Some Text");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#text", text.NodeName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#text", text.NormalName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ElementIs() {
            String html = "<div><p>One</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element p = doc.ExpectFirst("p");
            TextNode text = (TextNode)p.ChildNode(0);
            NUnit.Framework.Assert.IsTrue(text.ParentElementIs("p", NamespaceHtml));
            NUnit.Framework.Assert.IsFalse(text.ParentElementIs("div", NamespaceHtml));
            NUnit.Framework.Assert.IsFalse(text.ParentElementIs("p", NamespaceXml));
            NUnit.Framework.Assert.IsTrue(p.ParentElementIs("div", NamespaceHtml));
            NUnit.Framework.Assert.IsTrue(p.ElementIs("p", NamespaceHtml));
            NUnit.Framework.Assert.IsTrue(p.NameIs("p"));
            NUnit.Framework.Assert.IsFalse(p.NameIs("P"));
        }

        [NUnit.Framework.Test]
        public virtual void SvgElementIs() {
            String html = "<div><svg><path>1,2,3</path></svg></div>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element svg = doc.ExpectFirst("svg");
            NUnit.Framework.Assert.IsTrue(svg.NameIs("svg"));
            NUnit.Framework.Assert.IsFalse(svg.ElementIs("svg", NamespaceHtml));
            NUnit.Framework.Assert.IsTrue(svg.ElementIs("svg", NamespaceSvg));
            TextNode data = (TextNode)svg.ChildNode(0).ChildNode(0);
            NUnit.Framework.Assert.IsTrue(data.ParentElementIs("path", NamespaceSvg));
            NUnit.Framework.Assert.IsTrue(data.ParentNameIs("path"));
        }
    }
}
