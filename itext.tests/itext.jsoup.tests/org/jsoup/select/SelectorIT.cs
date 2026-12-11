/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Threading;

namespace Org.Jsoup.Select {
    [NUnit.Framework.Category("UnitTest")]
    public class SelectorIT {
        [NUnit.Framework.Test]
        public virtual void MultiThreadHas() {
            String html = "<div id=1></div><div id=2><p>One</p><p>Two</p>";
            Evaluator eval = QueryParser.Parse("div:has(p)");
            int numThreads = 20;
            int numThreadLoops = 5;
            SelectorIT.ThreadCatcher catcher = new SelectorIT.ThreadCatcher();
            Thread[] threads = new Thread[numThreads];
            for (int threadNum = 0; threadNum < numThreads; threadNum++) {
                Thread thread = new Thread(() => {
                    try {
                        Org.Jsoup.Nodes.Document doc = Org.Jsoup.Jsoup.Parse(html);
                        for (int loop = 0; loop < numThreadLoops; loop++) {
                            Elements els = doc.Select(eval);
                            NUnit.Framework.Assert.AreEqual(1, els.Count);
                            NUnit.Framework.Assert.AreEqual("2", els[0].Id());
                        }
                    }
                    catch (Exception e) {
                        catcher.UncaughtException(Thread.CurrentThread, e);
                    }
                });
                thread.Name = "Runner-" + threadNum;
                thread.Start();
                threads[threadNum] = thread;
            }
            // now join them all
            foreach (Thread thread in threads) {
                thread.Join();
            }
            NUnit.Framework.Assert.AreEqual(0, catcher.exceptionCount.Get());
        }


//\cond DO_NOT_DOCUMENT
        internal class ThreadCatcher {
//\cond DO_NOT_DOCUMENT
            internal iText.Sharpen.Runtime.JavaAtomicInteger exceptionCount = new iText.Sharpen.Runtime.JavaAtomicInteger
                ();
//\endcond

            public virtual void UncaughtException(Thread t, Exception e) {
                System.Console.Error.WriteLine(e);
                exceptionCount.IncrementAndGet();
            }
        }
//\endcond
    }
}
