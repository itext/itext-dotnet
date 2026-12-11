/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.IO;
using Org.Jsoup.Nodes;

namespace Org.Jsoup.Integration {
    /// <summary>Tests fixes for issues raised by the OSS Fuzz project @ https://oss-fuzz.com/testcases?project=jsoup.
    ///     </summary>
    /// <remarks>
    /// Tests fixes for issues raised by the OSS Fuzz project @ https://oss-fuzz.com/testcases?project=jsoup. Contains inline
    /// string cases causing exceptions. Timeout tests are in ParserSoakIT.
    /// </remarks>
    [NUnit.Framework.Category("IntegrationTest")]
    public class FuzzFixesTest {
        private static readonly FileInfo testDir = Org.Jsoup.Integration.ParseTest.GetFile("/fuzztests/");

        private static System.Collections.Generic.IEnumerable<FileInfo> TestFiles() {
            FileInfo[] files = iText.Sharpen.Runtime.JavaFile.ListFiles(testDir);
            if (files == null || files.Length <= 10) {
                throw new System.InvalidOperationException("No fuzz test files in " + testDir);
            }
            return iText.Sharpen.Runtime.JavaStreams.Of<FileInfo>(files);
        }


        [NUnit.Framework.Test]
        public virtual void BlankAbsAttr() {
            // https://github.com/jhy/jsoup/issues/1541
            String html = "b<bodY abs: abs:abs: abs:abs:abs>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            NUnit.Framework.Assert.IsNotNull(doc);
        }

        [NUnit.Framework.Test]
        public virtual void Bookmark() {
            // https://github.com/jhy/jsoup/issues/1576
            String html = "<?a<U<P<A ";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            NUnit.Framework.Assert.IsNotNull(doc);
            Document xmlDoc = Org.Jsoup.Parser.Parser.XmlParser().ParseInput(html, "");
            NUnit.Framework.Assert.IsNotNull(xmlDoc);
        }

        [NUnit.Framework.Test]
        public virtual void Fragment() {
            Org.Jsoup.Parser.Parser.HtmlParser().ParseFragmentInput("<frameset>>l\u0000<\u0000<ditl>\u0000< \\", (Element
                )new Element("colgroup"), "");
        }

        [NUnit.Framework.TestCaseSource("TestFiles")]
        public virtual void TestHtmlParse(FileInfo file) {
            Document doc = Org.Jsoup.Jsoup.Parse(file, (String)"UTF-8", "https://example.com/");
            NUnit.Framework.Assert.IsNotNull(doc);
            doc = Org.Jsoup.Jsoup.Parse(file, (String)"UTF-8", "");
            // no base href attr; so same as a parse(string), which can have subtly different semantics
            NUnit.Framework.Assert.IsNotNull(doc);
        }

        [NUnit.Framework.TestCaseSource("TestFiles")]
        public virtual void TestHtmlFragmentParse(FileInfo file) {
            String html = ParseTest.GetFileAsString(file);
            Document doc = Org.Jsoup.Jsoup.ParseBodyFragment(html);
            NUnit.Framework.Assert.IsNotNull(doc);
        }

        [NUnit.Framework.TestCaseSource("TestFiles")]
        public virtual void TestXmlParse(FileInfo file) {
            Document doc = Org.Jsoup.Jsoup.Parse(file, (String)"UTF-8", "https://example.com/", Org.Jsoup.Parser.Parser
                .XmlParser());
            NUnit.Framework.Assert.IsNotNull(doc);
            doc = Org.Jsoup.Jsoup.Parse(file, (String)"UTF-8", "", Org.Jsoup.Parser.Parser.XmlParser());
        }
        // no base href attr
    }
}
