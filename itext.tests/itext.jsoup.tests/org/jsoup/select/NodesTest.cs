/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using Org.Jsoup.Nodes;

namespace Org.Jsoup.Select {
    public class NodesTest {
        [NUnit.Framework.Test]
        public virtual void Before() {
            Document doc = Org.Jsoup.Jsoup.Parse("<span>One</span> <span>Two</span> <span>Three</span>");
            Org.Jsoup.Select.Nodes<TextNode> nodes = doc.SelectNodes<TextNode>("::text:contains(o)");
            nodes.Before("<wbr>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<span><wbr>One</span> <span><wbr>Two</span> <span>Three</span>"
                , doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void After() {
            Document doc = Org.Jsoup.Jsoup.Parse("<span>One</span> <span>Two</span> <span>Three</span>");
            Org.Jsoup.Select.Nodes<TextNode> nodes = doc.SelectNodes<TextNode>("::text:contains(o)");
            nodes.After("<wbr>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<span>One<wbr></span> <span>Two<wbr></span> <span>Three</span>"
                , doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void Wrap() {
            Document doc = Org.Jsoup.Jsoup.Parse("<span>One</span> <span>Two</span> <span>Three</span>");
            Org.Jsoup.Select.Nodes<TextNode> nodes = doc.SelectNodes<TextNode>("::text:contains(o)");
            nodes.Wrap("<b></b>");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<span><b>One</b></span> <span><b>Two</b></span> <span>Three</span>"
                , doc.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }
    }
}
