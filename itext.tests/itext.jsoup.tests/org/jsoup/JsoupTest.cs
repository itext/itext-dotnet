/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using Org.Jsoup.Integration;
using Org.Jsoup.Nodes;

namespace Org.Jsoup {
    [NUnit.Framework.Category("UnitTest")]
    public class JsoupTest {
        // Tests for the Jsoup class. Mostly for code coverage for methods that haven't been covered elsewhere already.
        [NUnit.Framework.Test]
        public virtual void ParseWithPath() {
            // parse(Path path, @Nullable String charsetName, String baseUri)
            String path = Org.Jsoup.Integration.ParseTest.GetPath("/htmltests/medium.html");
            Document doc = Org.Jsoup.Jsoup.ParsePath(path, "UTF-8", "https://example.com/");
            String title = "Medium HTML";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(title, doc.Title(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // parse(Path path)
            doc = Org.Jsoup.Jsoup.ParsePath(path);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(title, doc.Title(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // (Path path, @Nullable String charsetName, String baseUri, Parser parser)
            doc = Org.Jsoup.Jsoup.ParsePath(path, "UTF-8", "https://example.com/", Org.Jsoup.Parser.Parser.HtmlParser(
                ));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(title, doc.Title(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }
    }
}
