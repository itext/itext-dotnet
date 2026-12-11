/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.IO;
using System.Text;
using Org.Jsoup.Helper;
using Org.Jsoup.Nodes;
using Org.Jsoup.Parser;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Integration {
    /// <summary>Integration test: parses from real-world example HTML.</summary>
    /// <author>Jonathan Hedley, jonathan@hedley.net</author>
    [NUnit.Framework.Category("IntegrationTest")]
    public class ParseTest {
        [NUnit.Framework.Test]
        public virtual void TestHtml5Charset() {
            // test that <meta charset="gb2312"> works
            FileInfo @in = Org.Jsoup.Integration.ParseTest.GetFile("/htmltests/meta-charset-1.html");
            Document doc = Org.Jsoup.Jsoup.Parse(@in, null, "http://example.com/");
            //gb2312, has html5 <meta charset>
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("新", doc.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("GB2312", iText.Sharpen.Runtime.JavaCharsets.Name
                (doc.GetOutputSettings().Charset()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // double check, no charset, falls back to utf8 which is incorrect
            @in = Org.Jsoup.Integration.ParseTest.GetFile("/htmltests/meta-charset-2.html");
            //
            doc = Org.Jsoup.Jsoup.Parse(@in, null, "http://example.com");
            // gb2312, no charset
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("UTF-8", iText.Sharpen.Runtime.JavaCharsets.Name
                (doc.GetOutputSettings().Charset()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotEquals("新", doc.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // confirm fallback to utf8
            @in = Org.Jsoup.Integration.ParseTest.GetFile("/htmltests/meta-charset-3.html");
            doc = Org.Jsoup.Jsoup.Parse(@in, null, "http://example.com/");
            // utf8, no charset
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("UTF-8", iText.Sharpen.Runtime.JavaCharsets.Name
                (doc.GetOutputSettings().Charset()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("新", doc.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestBrokenHtml5CharsetWithASingleDoubleQuote() {
            Stream @in = InputStreamFrom("<html>\n" + "<head><meta charset=UTF-8\"></head>\n" + "<body></body>\n" + "</html>"
                );
            Document doc = Org.Jsoup.Jsoup.Parse(@in, null, "http://example.com/");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("UTF-8", iText.Sharpen.Runtime.JavaCharsets.Name
                (doc.GetOutputSettings().Charset()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestLowercaseUtf8Charset() {
            FileInfo @in = Org.Jsoup.Integration.ParseTest.GetFile("/htmltests/lowercase-charset-test.html");
            Document doc = Org.Jsoup.Jsoup.Parse(@in, null);
            Element form = doc.Select("#form").First();
            NUnit.Framework.Assert.AreEqual(2, form.Children().Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("UTF-8", iText.Sharpen.Runtime.JavaCharsets.Name
                (doc.GetOutputSettings().Charset()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestXwiki() {
            // https://github.com/jhy/jsoup/issues/1324
            // this tests that when in CharacterReader we hit a buffer while marked, we preserve the mark when buffered up and can rewind
            FileInfo @in = Org.Jsoup.Integration.ParseTest.GetFile("/htmltests/xwiki-1324.html.gz");
            Document doc = Org.Jsoup.Jsoup.Parse(@in, null, "https://localhost/");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("XWiki Jetty HSQLDB 12.1-SNAPSHOT", doc.Select("#xwikiplatformversion"
                ).Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            // was getting busted at =userdirectory, because it hit the bufferup point but the mark was then lost. so
            // updated to preserve the mark.
            String wantHtml = "<a class=\"list-group-item\" data-id=\"userdirectory\" href=\"/xwiki/bin/admin/XWiki/XWikiPreferences?editor=globaladmin&amp;section=userdirectory\" title=\"Customize the user directory live table.\">User Directory</a>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(wantHtml, doc.Select("[data-id=userdirectory]").
                OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestXwikiExpanded() {
            // https://github.com/jhy/jsoup/issues/1324
            // this tests that if there is a huge illegal character reference, we can get through a buffer and rewind, and still catch that it's an invalid refence,
            // and the parse tree is correct.
            FileInfo @in = Org.Jsoup.Integration.ParseTest.GetFile("/htmltests/xwiki-edit.html.gz");
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            Document doc = Org.Jsoup.Jsoup.Parse(new JavaGZipInputStream(new FileStream(@in.FullName, FileMode.Open, FileAccess.Read
                )), (String)"UTF-8", "https://localhost/", parser.SetTrackErrors(100));
            ParseErrorList errors = parser.GetErrors();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("XWiki Jetty HSQLDB 12.1-SNAPSHOT", doc.Select("#xwikiplatformversion"
                ).Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            NUnit.Framework.Assert.AreEqual(0, errors.Count);
            // not an invalid reference because did not look legit
            // was getting busted at =userdirectory, because it hit the bufferup point but the mark was then lost. so
            // updated to preserve the mark.
            String wantHtml = "<a class=\"list-group-item\" data-id=\"userdirectory\" href=\"/xwiki/bin/admin/XWiki/XWikiPreferences?editor=globaladmin&amp;RIGHTHERERIGHTHERERIGHTHERERIGHTHERE";
            NUnit.Framework.Assert.IsTrue(doc.Select("[data-id=userdirectory]").OuterHtml().StartsWith(wantHtml, System.StringComparison.Ordinal
                ));
        }

        [NUnit.Framework.Test]
        public virtual void TestWikiExpandedFromString() {
            FileInfo @in = Org.Jsoup.Integration.ParseTest.GetFile("/htmltests/xwiki-edit.html.gz");
            String html = GetFileAsString(@in);
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("XWiki Jetty HSQLDB 12.1-SNAPSHOT", doc.Select("#xwikiplatformversion"
                ).Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            String wantHtml = "<a class=\"list-group-item\" data-id=\"userdirectory\" href=\"/xwiki/bin/admin/XWiki/XWikiPreferences?editor=globaladmin&amp;RIGHTHERERIGHTHERERIGHTHERERIGHTHERE";
            NUnit.Framework.Assert.IsTrue(doc.Select("[data-id=userdirectory]").OuterHtml().StartsWith(wantHtml, System.StringComparison.Ordinal
                ));
        }

        [NUnit.Framework.Test]
        public virtual void TestWikiFromString() {
            FileInfo @in = Org.Jsoup.Integration.ParseTest.GetFile("/htmltests/xwiki-1324.html.gz");
            String html = GetFileAsString(@in);
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("XWiki Jetty HSQLDB 12.1-SNAPSHOT", doc.Select("#xwikiplatformversion"
                ).Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            String wantHtml = "<a class=\"list-group-item\" data-id=\"userdirectory\" href=\"/xwiki/bin/admin/XWiki/XWikiPreferences?editor=globaladmin&amp;section=userdirectory\" title=\"Customize the user directory live table.\">User Directory</a>";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(wantHtml, doc.Select("[data-id=userdirectory]").
                OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestFileParseNoCharsetMethod() {
            FileInfo @in = Org.Jsoup.Integration.ParseTest.GetFile("/htmltests/xwiki-1324.html.gz");
            Document doc = Org.Jsoup.Jsoup.Parse(@in);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("XWiki Jetty HSQLDB 12.1-SNAPSHOT", doc.Select("#xwikiplatformversion"
                ).Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        public static FileInfo GetFile(String resourceName) {
            String path = System.IO.Path.Combine(iText.Test.TestUtil.GetParentProjectDirectory(System.IO.Path.GetDirectoryName(
                typeof(Org.Jsoup.Integration.ParseTest).Assembly.Location)), "resources",
                resourceName.TrimStart('/'));
            return File.Exists(path) || Directory.Exists(path) ? new FileInfo(path) : new FileInfo("/404");
        }


        public static String GetPath(String resourceName) {
            String path = System.IO.Path.Combine(iText.Test.TestUtil.GetParentProjectDirectory(System.IO.Path.GetDirectoryName(
                typeof(Org.Jsoup.Integration.ParseTest).Assembly.Location)), "resources",
                resourceName.TrimStart('/'));
            return File.Exists(path) || Directory.Exists(path) ? path : "/404";
        }


        public static Stream InputStreamFrom(String s) {
            return new MemoryStream(iText.Sharpen.Runtime.JavaString.GetBytes(s, Encoding.UTF8));
        }

        public static String GetFileAsString(FileInfo file) {
            byte[] bytes;
            if (file.Name.EndsWith(".gz", System.StringComparison.Ordinal)) {
                Stream stream = new JavaGZipInputStream(new FileStream(file.FullName, FileMode.Open, FileAccess.Read));
                JavaByteBuffer byteBuffer = DataUtil.ReadToByteBuffer(stream, 0);
                bytes = new byte[byteBuffer.Limit()];
                Array.Copy(((byte[])byteBuffer.Array()), 0, bytes, 0, byteBuffer.Limit());
            }
            else {
                bytes = File.ReadAllBytes(file.FullName);
            }
            return iText.Sharpen.Runtime.JavaString.FromBytes(bytes);
        }

        /// <summary>Class.getResource for the test resources, as the path of the file.</summary>
        public static String GetResourcePath(Type type, String resourceName) {
            return GetPath(resourceName);
        }

    }
}
