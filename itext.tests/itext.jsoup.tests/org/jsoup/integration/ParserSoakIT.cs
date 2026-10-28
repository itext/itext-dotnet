/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Org.Jsoup.Nodes;

namespace Org.Jsoup.Integration {
    /// <summary>Long-running parser soak tests over known fuzz and regression fixtures.</summary>
    /// <remarks>
    /// Long-running parser soak tests over known fuzz and regression fixtures. These repeat each fixture enough to catch
    /// timeout regressions when parser internals change; the long-running profile opts them in because timing varies by
    /// machine.
    /// <para />Run with
    /// <c>mvn -Plong-running -Dit.test=ParserSoakIT verify</c>
    /// 
    /// </remarks>
    [NUnit.Framework.Category("long-running")]
    public class ParserSoakIT {
//\cond DO_NOT_DOCUMENT
        internal static int numIters = 50;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static int timeout = 30;
//\endcond

//\cond DO_NOT_DOCUMENT
        // external fuzzer is set to 60 for 100 runs
        internal static FileInfo testDir = Org.Jsoup.Integration.ParseTest.GetFile("/fuzztests/");
//\endcond

        private static IEnumerable<FileInfo> TestFiles() {
            FileInfo[] files = SharpenRuntime.JavaFile.ListFiles(testDir);
            NUnit.Framework.Assert.IsNotNull(files);
            NUnit.Framework.Assert.IsTrue(files.Length > 10);
            return SharpenRuntime.JavaStreams.Of<FileInfo>(files);
        }

        [NUnit.Framework.TestCaseSource("TestFiles")]
        public virtual void TestHtmlParse(FileInfo file) {
            long startTime = SharpenRuntime.JavaSystem.CurrentTimeMillis();
            long completeBy = startTime + timeout * 1000L;
            for (int i = 0; i < numIters; i++) {
                Document doc = Org.Jsoup.Jsoup.Parse(file, (String)"UTF-8", "https://example.com/");
                NUnit.Framework.Assert.IsNotNull(doc);
                if (SharpenRuntime.JavaSystem.CurrentTimeMillis() > completeBy) {
                    SharpenRuntime.Testing.JavaAssertions.Fail<Object>(SharpenRuntime.JavaString.Format("Timeout: only completed %d iters of [%s] in %d seconds"
                        , i, file.Name, timeout), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                        );
                }
            }
        }

        [NUnit.Framework.TestCaseSource("TestFiles")]
        public virtual void TestXmlParse(FileInfo file) {
            long startTime = SharpenRuntime.JavaSystem.CurrentTimeMillis();
            long completeBy = startTime + timeout * 1000L;
            for (int i = 0; i < numIters; i++) {
                Document doc = Org.Jsoup.Jsoup.Parse(file, (String)"UTF-8", "https://example.com/", Org.Jsoup.Parser.Parser
                    .XmlParser());
                NUnit.Framework.Assert.IsNotNull(doc);
                if (SharpenRuntime.JavaSystem.CurrentTimeMillis() > completeBy) {
                    SharpenRuntime.Testing.JavaAssertions.Fail<Object>(SharpenRuntime.JavaString.Format("Timeout: only completed %d iters of [%s] in %d seconds"
                        , i, file.Name, timeout), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                        );
                }
            }
        }
    }
}
