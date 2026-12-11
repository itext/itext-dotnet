/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using Org.Jsoup.Nodes;

namespace Org.Jsoup.Parser {
    /// <summary>Longer running Parser tests.</summary>
    [NUnit.Framework.Category("UnitTest")]
    public class ParserIT {
        [NUnit.Framework.Test]
        public virtual void HandlesDeepStack() {
            // inspired by http://sv.stargate.wikia.com/wiki/M2J and https://github.com/jhy/jsoup/issues/955
            // I didn't put it in the integration tests, because explorer and intellij kept dieing trying to preview/index it
            // Arrange
            StringBuilder longBody = new StringBuilder(500000);
            for (int i = 0; i < 25000; i++) {
                longBody.Append(i).Append("<dl><dd>");
            }
            for (int i = 0; i < 25000; i++) {
                longBody.Append(i).Append("</dd></dl>");
            }
            // Act
            long start = iText.Sharpen.Runtime.JavaSystem.CurrentTimeMillis();
            Document doc = Org.Jsoup.Parser.Parser.ParseBodyFragment(longBody.ToString(), "");
            int depth = 1;
            Element el = doc.Body();
            while (el.ChildrenSize() > 0) {
                el = el.Child(0);
                depth++;
            }
            // Assert
            NUnit.Framework.Assert.AreEqual(1, doc.Body().ChildrenSize());
            NUnit.Framework.Assert.AreEqual(512, depth);
            NUnit.Framework.Assert.AreEqual(25000, doc.Select("dd").Count);
            NUnit.Framework.Assert.IsTrue(iText.Sharpen.Runtime.JavaSystem.CurrentTimeMillis() - start < 20000);
        }

        // I get ~ 1.5 seconds, but others have reported slower
        // was originally much longer, or stack overflow.
        [NUnit.Framework.Test]
        public virtual void ParserIsThreadSafe() {
            // tests that a single parser can be called by multiple threads and won't blow up
            // without the lock, will see many exceptions in parse, and non-equal docs
            String html = "<div id=1><div id=2><div id=3>Text.</div></div></div>";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            Document expectDoc = parser.ParseInput(html, "");
            int numThreads = 10;
            int numLoops = 20;
            IList<Thread> threads = new List<Thread>(numThreads);
            IList<Document> toCheck = new List<Document>(numThreads * numLoops);
            for (int i = 0; i < numThreads; i++) {
                Thread thread = new Thread(() => {
                    for (int j = 0; j < numLoops; j++) {
                        Document doc = parser.ParseInput(html, "");
                        iText.Sharpen.Runtime.JavaList.Add(toCheck, doc);
                    }
                }
                );
                iText.Sharpen.Runtime.JavaList.Add(threads, thread);
                thread.Start();
            }
            foreach (Thread thread in threads) {
                thread.Join();
            }
            foreach (Document doc in toCheck) {
                NUnit.Framework.Assert.IsTrue(doc.HasSameValue(expectDoc));
            }
        }

        [NUnit.Framework.Test]
        public virtual void ParserIsThreadSafeWithCloneAndAppend() {
            // tests that a single parser can be called by multiple threads via Element.clone().append()
            String html = "<div id=1><div id=2><div id=3></div></div></div>";
            String append = "<div id=4>Text.</div>";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            Document baseDoc = parser.ParseInput(html, "");
            Element baseElement = baseDoc.ExpectFirst("#3");
            int numThreads = 10;
            int numLoops = 20;
            IList<Thread> threads = new List<Thread>(numThreads);
            IList<Element> toCheck = new List<Element>(numThreads * numLoops);
            for (int i = 0; i < numThreads; i++) {
                Thread thread = new Thread(() => {
                    for (int j = 0; j < numLoops; j++) {
                        Element cloned = ((Element)baseElement.Clone());
                        cloned.Append(append);
                        // invokes the parser internally - parseFragment
                        iText.Sharpen.Runtime.JavaList.Add(toCheck, cloned);
                    }
                }
                );
                iText.Sharpen.Runtime.JavaList.Add(threads, thread);
                thread.Start();
            }
            foreach (Thread thread in threads) {
                thread.Join();
            }
            baseElement.Append(append);
            foreach (Element element in toCheck) {
                NUnit.Framework.Assert.IsTrue(element.HasSameValue(baseElement));
            }
        }
    }
}
