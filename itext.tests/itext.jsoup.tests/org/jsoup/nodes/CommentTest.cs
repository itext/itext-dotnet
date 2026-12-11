/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;

namespace Org.Jsoup.Nodes {
    [NUnit.Framework.Category("UnitTest")]
    public class CommentTest {
        private Comment comment = new Comment(" This is one heck of a comment! ");

        private Comment decl = new Comment("?xml encoding='ISO-8859-1'?");

        [NUnit.Framework.Test]
        public virtual void NodeName() {
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#comment", comment.NodeName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void GetData() {
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" This is one heck of a comment! ", comment.GetData
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestToString() {
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!-- This is one heck of a comment! -->", comment
                .ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Document doc = Org.Jsoup.Jsoup.Parse("<div><!-- comment--></div>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div>\n <!-- comment-->\n</div>", doc.Body().Html
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            doc = Org.Jsoup.Jsoup.Parse("<p>One<!-- comment -->Two</p>");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p>One<!-- comment -->Two</p>", doc.Body().Html
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("OneTwo", doc.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestHtmlNoPretty() {
            Document doc = Org.Jsoup.Jsoup.Parse("<!-- a simple comment -->");
            doc.GetOutputSettings().PrettyPrint(false);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!-- a simple comment --><html><head></head><body></body></html>"
                , doc.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Node node = doc.ChildNode(0);
            Comment c1 = (Comment)node;
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<!-- a simple comment -->", c1.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void StableIndentInBlock() {
            String html = "<div><!-- comment --> Text</div><p><!-- comment --> Text</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            String @out = doc.Body().Html();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<div>\n" + " <!-- comment -->\n Text\n" + "</div>\n"
                 + "<p><!-- comment --> Text</p>", @out, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Document doc2 = Org.Jsoup.Jsoup.Parse(@out);
            String out2 = doc2.Body().Html();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(@out, out2, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestClone() {
            Comment c1 = ((Comment)comment.Clone());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotSame(comment, c1, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(comment.GetData(), comment.GetData(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            c1.SetData("New");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("New", c1.GetData(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotEquals(c1.GetData(), comment.GetData(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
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
