/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.IO;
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
    [NUnit.Framework.Category("IntegrationTest")]
    [NUnit.Framework.Ignore("Long-running soak test, in java it only runs with the long-running profile")]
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

        private static System.Collections.Generic.IEnumerable<FileInfo> TestFiles() {
            FileInfo[] files = iText.Sharpen.Runtime.JavaFile.ListFiles(testDir);
            if (files == null || files.Length <= 10) {
                throw new System.InvalidOperationException("No fuzz test files in " + testDir);
            }
            return iText.Sharpen.Runtime.JavaStreams.Of<FileInfo>(files);
        }


        [NUnit.Framework.TestCaseSource("TestFiles")]
        public virtual void TestHtmlParse(FileInfo file) {
            long startTime = iText.Sharpen.Runtime.JavaSystem.CurrentTimeMillis();
            long completeBy = startTime + timeout * 1000L;
            for (int i = 0; i < numIters; i++) {
                Document doc = Org.Jsoup.Jsoup.Parse(file, (String)"UTF-8", "https://example.com/");
                NUnit.Framework.Assert.IsNotNull(doc);
                if (iText.Sharpen.Runtime.JavaSystem.CurrentTimeMillis() > completeBy) {
                    iText.Sharpen.Runtime.Testing.JavaAssertions.Fail<Object>(iText.Sharpen.Runtime.JavaString.Format("Timeout: only completed %d iters of [%s] in %d seconds"
                        , i, file.Name, timeout), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                        );
                }
            }
        }

        [NUnit.Framework.TestCaseSource("TestFiles")]
        public virtual void TestXmlParse(FileInfo file) {
            long startTime = iText.Sharpen.Runtime.JavaSystem.CurrentTimeMillis();
            long completeBy = startTime + timeout * 1000L;
            for (int i = 0; i < numIters; i++) {
                Document doc = Org.Jsoup.Jsoup.Parse(file, (String)"UTF-8", "https://example.com/", Org.Jsoup.Parser.Parser
                    .XmlParser());
                NUnit.Framework.Assert.IsNotNull(doc);
                if (iText.Sharpen.Runtime.JavaSystem.CurrentTimeMillis() > completeBy) {
                    iText.Sharpen.Runtime.Testing.JavaAssertions.Fail<Object>(iText.Sharpen.Runtime.JavaString.Format("Timeout: only completed %d iters of [%s] in %d seconds"
                        , i, file.Name, timeout), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                        );
                }
            }
        }
    }
}
