/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using Org.Jsoup.Select;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Nodes {
    [NUnit.Framework.Category("UnitTest")]
    public class ElementIT {
        [NUnit.Framework.Test]
        public virtual void TestFastReparent() {
            StringBuilder htmlBuf = new StringBuilder();
            int rows = 300000;
            for (int i = 1; i <= rows; i++) {
                htmlBuf.Append("<p>El-").Append(i).Append("</p>");
            }
            String html = htmlBuf.ToString();
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            long start = iText.Sharpen.Runtime.JavaSystem.CurrentTimeMillis();
            Element wrapper = new Element("div");
            IList<Node> childNodes = doc.Body().ChildNodes();
            wrapper.InsertChildren(0, childNodes);
            long runtime = iText.Sharpen.Runtime.JavaSystem.CurrentTimeMillis() - start;
            NUnit.Framework.Assert.AreEqual(rows, wrapper.childNodes.Count);
            NUnit.Framework.Assert.AreEqual(rows, childNodes.Count);
            // child nodes is a wrapper, so still there
            NUnit.Framework.Assert.AreEqual(0, doc.Body().ChildNodes().Count);
            // but on a fresh look, all gone
            ((Element)doc.Body().Empty()).AppendChild(wrapper);
            Element wrapperAcutal = doc.Body().Children()[0];
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(wrapper, wrapperAcutal, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("El-1", wrapperAcutal.Children()[0].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("El-" + rows, wrapperAcutal.Children()[rows - 1]
                .Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            NUnit.Framework.Assert.IsTrue(runtime <= 10000);
        }

        [NUnit.Framework.Test]
        public virtual void TestFastReparentExistingContent() {
            StringBuilder htmlBuf = new StringBuilder();
            int rows = 300000;
            for (int i = 1; i <= rows; i++) {
                htmlBuf.Append("<p>El-").Append(i).Append("</p>");
            }
            String html = htmlBuf.ToString();
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            long start = iText.Sharpen.Runtime.JavaSystem.CurrentTimeMillis();
            Element wrapper = new Element("div");
            wrapper.Append("<p>Prior Content</p>");
            wrapper.Append("<p>End Content</p>");
            NUnit.Framework.Assert.AreEqual(2, wrapper.childNodes.Count);
            IList<Node> childNodes = doc.Body().ChildNodes();
            wrapper.InsertChildren(1, childNodes);
            long runtime = iText.Sharpen.Runtime.JavaSystem.CurrentTimeMillis() - start;
            NUnit.Framework.Assert.AreEqual(rows + 2, wrapper.childNodes.Count);
            NUnit.Framework.Assert.AreEqual(rows, childNodes.Count);
            // child nodes is a wrapper, so still there
            NUnit.Framework.Assert.AreEqual(0, doc.Body().ChildNodes().Count);
            // but on a fresh look, all gone
            ((Element)doc.Body().Empty()).AppendChild(wrapper);
            Element wrapperAcutal = doc.Body().Children()[0];
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(wrapper, wrapperAcutal, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Prior Content", wrapperAcutal.Children()[0].Text
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("El-1", wrapperAcutal.Children()[1].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("El-" + rows, wrapperAcutal.Children()[rows].Text
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("End Content", wrapperAcutal.Children()[rows + 1
                ].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            NUnit.Framework.Assert.IsTrue(runtime <= 10000);
        }

        // These overflow tests take a couple seconds to run, so are in the slow tests
        [NUnit.Framework.Test]
        public virtual void HasTextNoOverflow() {
            // hasText() was recursive, so could overflow
            Document doc = new Document("https://example.com/");
            Element el = doc.Body();
            for (int i = 0; i <= 50000; i++) {
                el = (Element)el.AppendChild(doc.CreateElement("p")).FirstElementChild();
            }
            NUnit.Framework.Assert.IsFalse(doc.HasText());
            el.Text("Hello");
            NUnit.Framework.Assert.IsTrue(doc.HasText());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(el.Text(), doc.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void DataNoOverflow() {
            // data() was recursive, so could overflow
            Document doc = new Document("https://example.com/");
            Element el = doc.Body();
            for (int i = 0; i <= 50000; i++) {
                el = (Element)el.AppendChild(doc.CreateElement("p")).FirstElementChild();
            }
            Element script = el.AppendElement("script");
            script.Text("script");
            // holds data nodes, so inserts as data, not text
            NUnit.Framework.Assert.IsFalse(script.HasText());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("script", script.Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(el.Data(), doc.Data(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ParentsNoOverflow() {
            // parents() was recursive, so could overflow
            Document doc = new Document("https://example.com/");
            Element el = doc.Body();
            int num = 50000;
            for (int i = 0; i <= num; i++) {
                el = (Element)el.AppendChild(doc.CreateElement("p")).FirstElementChild();
            }
            Elements parents = el.Parents();
            NUnit.Framework.Assert.AreEqual(num + 2, parents.Count);
            // +2 for html and body
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(doc, el.OwnerDocument(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void WrapNoOverflow() {
            // deepChild was recursive, so could overflow if presented with a fairly insane wrap
            Document doc = new Document("https://example.com/");
            doc.Parser().SetMaxDepth(int.MaxValue);
            // don't limit to 512
            Element el = doc.Body().AppendElement("p");
            int num = 50000;
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i <= num; i++) {
                sb.Append("<div>");
            }
            el.Wrap(sb.ToString());
            String html = doc.Body().Html();
            NUnit.Framework.Assert.IsTrue(html.StartsWith("<div>", System.StringComparison.Ordinal));
            NUnit.Framework.Assert.AreEqual(num + 3, el.Parents().Count);
        }

        // + 3 is for body, html, document
        [NUnit.Framework.Test]
        public virtual void TestConcurrentMerge() {
            // https://github.com/jhy/jsoup/discussions/2280 / https://github.com/jhy/jsoup/issues/2281
            // This was failing because the template.clone().append(html) was reusing the same underlying parser object.
            // Document#clone now correctly clones its parser.
            String templateHtml = "<html><body><div id='content'></div></body></html>";
            Document templateDoc = Org.Jsoup.Jsoup.Parse(templateHtml);
            _T193863671 merger = new _T193863671(this, templateDoc);
            ThreadStart mergeTask = () => {
                try {
                    for (int i = 0; i < 1000; i++) {
                        String inputHtml = "<html><body><p>Some content</p></body></html>";
                        Document inputDoc = Org.Jsoup.Jsoup.Parse(inputHtml);
                        Document merged = merger.MergeWith(inputDoc);
                        NUnit.Framework.Assert.IsNotNull(merged);
                    }
                }
                catch (Exception e) {
                    iText.Sharpen.Runtime.Testing.JavaAssertions.Fail<Object>(e, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                        , _failure_.InnerException));
                }
            }
            ;
            int threadCount = 10;
            Thread[] threads = new Thread[threadCount];
            for (int i = 0; i < threadCount; i++) {
                threads[i] = new Thread(mergeTask);
                threads[i].Start();
            }
            foreach (Thread t in threads) {
                t.Join();
            }
        }

//\cond DO_NOT_DOCUMENT
        internal class _T193863671 {
            private readonly Document templateDoc;

            public _T193863671(ElementIT _enclosing, Document template) {
                this._enclosing = _enclosing;
                this.templateDoc = template;
            }

            public virtual Document MergeWith(Document inputDoc) {
                Document merged = ((Document)this.templateDoc.Clone());
                Element content = merged.GetElementById("content");
                content.Append(inputDoc.Html());
                return merged;
            }

            private readonly ElementIT _enclosing;
        }
//\endcond

        [NUnit.Framework.Test]
        public virtual void ConcurrentChildren() {
            int childCount = 200;
            Document doc = Org.Jsoup.Jsoup.Parse("<div></div>");
            Element div = doc.ExpectFirst("div");
            for (int i = 0; i < childCount; i++) {
                div.AppendElement("p").After("Some text");
            }
            int threadCount = 100;
            int iterCount = 10000;
            JavaCountDownLatch startLatch = new JavaCountDownLatch(1);
            JavaCountDownLatch endLatch = new JavaCountDownLatch(threadCount);
            JavaAtomicReference<Exception> failure = new JavaAtomicReference<Exception>();
            for (int i = 0; i < threadCount; i++) {
                Thread t = new Thread(() => {
                    try {
                        startLatch.Await();
                        for (int j = 0; j < iterCount; j++) {
                            Elements children = div.Children();
                            NUnit.Framework.Assert.AreEqual(childCount, children.Count);
                        }
                    }
                    catch (Exception e) {
                        System.Console.Error.WriteLine(e);
                        failure.Set(e);
                    }
                    finally {
                        endLatch.CountDown();
                    }
                }
                );
                t.Start();
            }
            startLatch.CountDown();
            endLatch.Await();
            if (failure.Get() != null) {
                throw iText.Sharpen.Runtime.JavaExceptionFactory.New(failure.Get());
            }
        }
    }
}
