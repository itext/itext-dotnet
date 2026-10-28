/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;

namespace Org.Jsoup.Nodes {
    public class CommentTest {
        private Comment comment = new Comment(" This is one heck of a comment! ");

        private Comment decl = new Comment("?xml encoding='ISO-8859-1'?");

        [NUnit.Framework.Test]
        public virtual void NodeName() {
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("#comment", comment.NodeName(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void GetData() {
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(" This is one heck of a comment! ", comment.GetData(), 
                failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestToString() {
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<!-- This is one heck of a comment! -->", comment.ToString
                (), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            Document doc = Org.Jsoup.Jsoup.Parse("<div><!-- comment--></div>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div>\n <!-- comment-->\n</div>", doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            doc = Org.Jsoup.Jsoup.Parse("<p>One<!-- comment -->Two</p>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>One<!-- comment -->Two</p>", doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("OneTwo", doc.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestHtmlNoPretty() {
            Document doc = Org.Jsoup.Jsoup.Parse("<!-- a simple comment -->");
            doc.GetOutputSettings().PrettyPrint(false);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<!-- a simple comment --><html><head></head><body></body></html>"
                , doc.Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            Node node = doc.ChildNode(0);
            Comment c1 = (Comment)node;
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<!-- a simple comment -->", c1.OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void StableIndentInBlock() {
            String html = "<div><!-- comment --> Text</div><p><!-- comment --> Text</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            String @out = doc.Body().Html();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div>\n" + " <!-- comment -->\n Text\n" + "</div>\n" +
                 "<p><!-- comment --> Text</p>", @out, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Document doc2 = Org.Jsoup.Jsoup.Parse(@out);
            String out2 = doc2.Body().Html();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(@out, out2, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestClone() {
            Comment c1 = ((Comment)comment.Clone());
            SharpenRuntime.Testing.JavaAssertions.AssertNotSame(comment, c1, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(comment.GetData(), comment.GetData(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            c1.SetData("New");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("New", c1.GetData(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertNotEquals(c1.GetData(), comment.GetData(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void IsXmlDeclaration() {
            NUnit.Framework.Assert.IsFalse(comment.IsXmlDeclaration());
            NUnit.Framework.Assert.IsTrue(decl.IsXmlDeclaration());
        }

        [NUnit.Framework.Test]
        public virtual void AsXmlDeclaration() {
            XmlDeclaration xmlDeclaration = decl.AsXmlDeclaration();
            NUnit.Framework.Assert.IsNotNull(xmlDeclaration);
        }
    }
}
