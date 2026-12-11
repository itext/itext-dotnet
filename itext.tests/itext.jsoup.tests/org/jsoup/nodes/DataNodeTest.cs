/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System.Text;
using Org.Jsoup.Internal;

namespace Org.Jsoup.Nodes {
    [NUnit.Framework.Category("UnitTest")]
    public class DataNodeTest {
//\cond DO_NOT_DOCUMENT
        internal static QuietAppendable Appendable() {
            return QuietAppendable.Wrap(new StringBuilder());
        }
//\endcond

        [NUnit.Framework.Test]
        public virtual void XmlOutputScriptWithCData() {
            DataNode node = new DataNode("//<![CDATA[\nscript && <> data]]>");
            node.parentNode = (Element)new Element("script");
            QuietAppendable accum = Appendable();
            node.OuterHtmlHead(accum, new Document.OutputSettings().GetSyntax(Document.OutputSettings.Syntax.xml));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("//<![CDATA[\nscript && <> data]]>", accum.ToString
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void XmlOutputScriptWithoutCData() {
            DataNode node = new DataNode("script && <> data");
            node.parentNode = (Element)new Element("script");
            QuietAppendable accum = Appendable();
            node.OuterHtmlHead(accum, new Document.OutputSettings().GetSyntax(Document.OutputSettings.Syntax.xml));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("//<![CDATA[\nscript && <> data\n//]]>", accum.ToString
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void XmlOutputStyleWithCData() {
            DataNode node = new DataNode("/*<![CDATA[*/\nstyle && <> data]]>");
            node.parentNode = (Element)new Element("style");
            QuietAppendable accum = Appendable();
            node.OuterHtmlHead(accum, new Document.OutputSettings().GetSyntax(Document.OutputSettings.Syntax.xml));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("/*<![CDATA[*/\nstyle && <> data]]>", accum.ToString
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void XmlOutputStyleWithoutCData() {
            DataNode node = new DataNode("style && <> data");
            node.parentNode = (Element)new Element("style");
            QuietAppendable accum = Appendable();
            node.OuterHtmlHead(accum, new Document.OutputSettings().GetSyntax(Document.OutputSettings.Syntax.xml));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("/*<![CDATA[*/\nstyle && <> data\n/*]]>*/", accum
                .ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void XmlOutputOtherWithCData() {
            DataNode node = new DataNode("<![CDATA[other && <> data]]>");
            node.parentNode = (Element)new Element("other");
            QuietAppendable accum = Appendable();
            node.OuterHtmlHead(accum, new Document.OutputSettings().GetSyntax(Document.OutputSettings.Syntax.xml));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<![CDATA[other && <> data]]>", accum.ToString()
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void XmlOutputOtherWithoutCData() {
            DataNode node = new DataNode("other && <> data");
            node.parentNode = (Element)new Element("other");
            QuietAppendable accum = Appendable();
            node.OuterHtmlHead(accum, new Document.OutputSettings().GetSyntax(Document.OutputSettings.Syntax.xml));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<![CDATA[other && <> data]]>", accum.ToString()
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void XmlOutputOrphanWithoutCData() {
            DataNode node = new DataNode("other && <> data");
            QuietAppendable accum = Appendable();
            node.OuterHtmlHead(accum, new Document.OutputSettings().GetSyntax(Document.OutputSettings.Syntax.xml));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<![CDATA[other && <> data]]>", accum.ToString()
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }
    }
}
