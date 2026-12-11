/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Org.Jsoup.Nodes {
    [NUnit.Framework.Category("UnitTest")]
    public class NodeStreamTest {
//\cond DO_NOT_DOCUMENT
        internal String html = "<div id=1><p>One<p>Two</div><div id=2><p>Three<p>Four</div>";
//\endcond

        [NUnit.Framework.Test]
        public virtual void CanStream() {
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            StringBuilder seen = new StringBuilder();
            IEnumerable<Node> stream = doc.NodeStream();
            iText.Sharpen.Runtime.JavaCollections.ForEach(stream, (node) => NodeIteratorTest.TrackSeen(node, seen));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#root;html;head;body;div#1;p;One;p;Two;div#2;p;Three;p;Four;"
                , seen.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void CanStreamParallel() {
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            long count = doc.NodeStream().Count();
            NUnit.Framework.Assert.AreEqual(14, count);
        }

        [NUnit.Framework.Test]
        public virtual void CanFindFirst() {
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Node first = doc.NodeStream().FirstOrDefault();
            NUnit.Framework.Assert.IsNotNull(first);
            NUnit.Framework.Assert.AreSame(doc, first);
        }


        [NUnit.Framework.Test]
        public virtual void CanFilter() {
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            StringBuilder seen = new StringBuilder();
            iText.Sharpen.Runtime.JavaCollections.ForEach(doc.NodeStream().Where((node) => node is TextNode), (node) =>
                 NodeIteratorTest.TrackSeen(node, seen));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One;Two;Three;Four;", seen.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CanRemove() {
            String html = "<div id=1><p>One<p>Two</div><div id=2><p>Three<p>Four</div><div id=3><p>Five";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            iText.Sharpen.Runtime.JavaCollections.ForEach(doc.NodeStream().Where((node) => node is Element).Where((node
                ) => node.Attr("id").Equals("1") || node.Attr("id").Equals("2")), (arg0) => arg0.Remove());
            NodeIteratorTest.AssertContents(doc, "#root;html;head;body;div#3;p;Five;");
        }

        [NUnit.Framework.Test]
        public virtual void ElementStream() {
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            StringBuilder seen = new StringBuilder();
            IEnumerable<Element> stream = doc.Stream();
            iText.Sharpen.Runtime.JavaCollections.ForEach(stream, (node) => NodeIteratorTest.TrackSeen(node, seen));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#root;html;head;body;div#1;p;p;div#2;p;p;", seen
                .ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }
    }
}
