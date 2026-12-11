/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Org.Jsoup;
using Org.Jsoup.Nodes;
using Org.Jsoup.Select;

namespace Org.Jsoup.Parser {
    /// <summary>Functional tests for the Position tracking behavior (across nodes, treebuilder, etc.)</summary>
    [NUnit.Framework.Category("UnitTest")]
    public class PositionTest {
//\cond DO_NOT_DOCUMENT
        internal static Org.Jsoup.Parser.Parser TrackingHtmlParser = Org.Jsoup.Parser.Parser.HtmlParser().SetTrackPosition
            (true);
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static Org.Jsoup.Parser.Parser TrackingXmlParser = Org.Jsoup.Parser.Parser.XmlParser().SetTrackPosition
            (true);
//\endcond

        [NUnit.Framework.Test]
        public virtual void ParserTrackDefaults() {
            Org.Jsoup.Parser.Parser htmlParser = Org.Jsoup.Parser.Parser.HtmlParser();
            NUnit.Framework.Assert.IsFalse(htmlParser.IsTrackPosition());
            htmlParser.SetTrackPosition(true);
            NUnit.Framework.Assert.IsTrue(htmlParser.IsTrackPosition());
            Org.Jsoup.Parser.Parser xmlParser = Org.Jsoup.Parser.Parser.XmlParser();
            NUnit.Framework.Assert.IsFalse(xmlParser.IsTrackPosition());
            xmlParser.SetTrackPosition(true);
            NUnit.Framework.Assert.IsTrue(xmlParser.IsTrackPosition());
        }

        [NUnit.Framework.Test]
        public virtual void ParserTrackPositionCopies() {
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser();
            parser.SetTrackPosition(true);
            Org.Jsoup.Parser.Parser clone = parser.Clone();
            NUnit.Framework.Assert.IsTrue(clone.IsTrackPosition());
            Org.Jsoup.Parser.Parser instance = parser.NewInstance();
            NUnit.Framework.Assert.IsTrue(instance.IsTrackPosition());
            parser.SetTrackPosition(false);
            NUnit.Framework.Assert.IsFalse(parser.IsTrackPosition());
        }

        [NUnit.Framework.Test]
        public virtual void ManualRangeConstructionUsesOffsetsAsIdentity() {
            Org.Jsoup.Nodes.Range range = new Org.Jsoup.Nodes.Range(new Org.Jsoup.Nodes.Range.Position(10, 3, 4), new 
                Org.Jsoup.Nodes.Range.Position(20, 3, 14));
            Org.Jsoup.Nodes.Range sameOffsets = new Org.Jsoup.Nodes.Range(new Org.Jsoup.Nodes.Range.Position(10, 99, 100
                ), new Org.Jsoup.Nodes.Range.Position(20, 99, 110));
            NUnit.Framework.Assert.AreEqual(10, range.StartPos());
            NUnit.Framework.Assert.AreEqual(20, range.EndPos());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(range, sameOffsets, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(range.GetHashCode(), sameOffsets.GetHashCode());
            // Manual ranges do not have a parse LineMap, so line and column are derived from offsets on one line.
            NUnit.Framework.Assert.AreEqual(1, range.Start().LineNumber());
            NUnit.Framework.Assert.AreEqual(11, range.Start().ColumnNumber());
            NUnit.Framework.Assert.AreEqual(1, range.End().LineNumber());
            NUnit.Framework.Assert.AreEqual(21, range.End().ColumnNumber());
        }

        [NUnit.Framework.Test]
        public virtual void ManualUntrackedRangeConstructionStaysUntracked() {
            Org.Jsoup.Nodes.Range range = new Org.Jsoup.Nodes.Range(new Org.Jsoup.Nodes.Range.Position(-1, -1, -1), new 
                Org.Jsoup.Nodes.Range.Position(-1, -1, -1));
            NUnit.Framework.Assert.IsFalse(range.IsTracked());
            NUnit.Framework.Assert.AreEqual(-1, range.StartPos());
            NUnit.Framework.Assert.AreEqual(-1, range.EndPos());
            NUnit.Framework.Assert.IsFalse(range.Start().IsTracked());
            NUnit.Framework.Assert.IsFalse(range.End().IsTracked());
            Org.Jsoup.Nodes.Range.AttributeRange attrRange = new Org.Jsoup.Nodes.Range.AttributeRange(range, range);
            NUnit.Framework.Assert.IsFalse(attrRange.IsTracked());
            NUnit.Framework.Assert.IsFalse(attrRange.NameRange().IsTracked());
            NUnit.Framework.Assert.IsFalse(attrRange.ValueRange().IsTracked());
        }

        [NUnit.Framework.Test]
        public virtual void TrackedLeafPositionsSurviveAttributeExpansion() {
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.HtmlParser().SetTrackPosition(true);
            Document doc = Org.Jsoup.Jsoup.Parse("<p>One</p><!--x-->", parser);
            Element p = doc.ExpectFirst("p");
            TextNode text = (TextNode)p.FirstChild();
            NUnit.Framework.Assert.IsNotNull(text);
            Comment comment = (Comment)p.NextSibling();
            NUnit.Framework.Assert.IsNotNull(comment);
            NUnit.Framework.Assert.IsTrue(p.SourceRange().IsTracked());
            NUnit.Framework.Assert.IsTrue(p.EndSourceRange().IsTracked());
            Org.Jsoup.Nodes.Range textRange = text.SourceRange();
            NUnit.Framework.Assert.IsTrue(textRange.IsTracked());
            NUnit.Framework.Assert.AreEqual(0, text.AttributesSize());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", text.GetWholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            text.Attributes();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", text.GetWholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(textRange, text.SourceRange(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsTrue(comment.SourceRange().IsTracked());
            NUnit.Framework.Assert.AreEqual(0, comment.AttributesSize());
        }

        [NUnit.Framework.Test]
        public virtual void AttributeRangeSetterAcceptsRangesFromSameParse() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p one=1 two=2>", Org.Jsoup.Parser.Parser.HtmlParser().SetTrackPosition
                (true));
            Element p = doc.ExpectFirst("p");
            Org.Jsoup.Nodes.Range.AttributeRange oneRange = p.Attributes().SourceRange("one");
            Org.Jsoup.Nodes.Range.AttributeRange twoRange = p.Attributes().SourceRange("two");
            Org.Jsoup.Nodes.Attributes attrs = new Org.Jsoup.Nodes.Attributes();
            attrs.Put("one", (String)"1");
            attrs.Put("two", (String)"2");
            attrs.SourceRange("one", oneRange);
            attrs.SourceRange("two", twoRange);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(oneRange, attrs.SourceRange("one"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(twoRange, attrs.SourceRange("two"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void AttributeRangeSetterRejectsRangesFromDifferentSources() {
            Document doc = Org.Jsoup.Jsoup.Parse("<div>\n <p one=1>Text</p>\n</div>", Org.Jsoup.Parser.Parser.HtmlParser
                ().SetTrackPosition(true));
            Element p = doc.ExpectFirst("p");
            String originalNodeRange = p.SourceRange().ToString();
            String originalAttrRange = p.Attributes().SourceRange("one").ToString();
            Document other = Org.Jsoup.Jsoup.Parse("<a href=x>", Org.Jsoup.Parser.Parser.HtmlParser().SetTrackPosition
                (true));
            Org.Jsoup.Nodes.Range.AttributeRange otherRange = other.ExpectFirst("a").Attributes().SourceRange("href");
            ArgumentException copied = NUnit.Framework.Assert.Catch<ArgumentException>(() => p.Attributes().SourceRange
                ("one", otherRange));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Source ranges must come from the same parse", copied
                .Message, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(originalNodeRange, p.SourceRange().ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(originalAttrRange, p.Attributes().SourceRange("one"
                ).ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Org.Jsoup.Nodes.Range manualName = new Org.Jsoup.Nodes.Range(new Org.Jsoup.Nodes.Range.Position(0, 1, 1), 
                new Org.Jsoup.Nodes.Range.Position(1, 1, 2));
            Org.Jsoup.Nodes.Range manualValue = new Org.Jsoup.Nodes.Range(new Org.Jsoup.Nodes.Range.Position(2, 1, 3), 
                new Org.Jsoup.Nodes.Range.Position(3, 1, 4));
            Org.Jsoup.Nodes.Range.AttributeRange manualRange = new Org.Jsoup.Nodes.Range.AttributeRange(manualName, manualValue
                );
            ArgumentException manual = NUnit.Framework.Assert.Catch<ArgumentException>(() => p.Attributes().SourceRange
                ("one", manualRange));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Source ranges must come from the same parse", manual
                .Message, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(originalNodeRange, p.SourceRange().ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(originalAttrRange, p.Attributes().SourceRange("one"
                ).ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TracksPosition() {
            String content = "<p id=1\n class=foo>\n<span>Hello\n &reg;\n there &copy.</span> now.\n <!-- comment --> ";
            Document doc = Org.Jsoup.Jsoup.Parse(content, TrackingHtmlParser);
            Element html = doc.ExpectFirst("html");
            Element body = doc.ExpectFirst("body");
            Element p = doc.ExpectFirst("p");
            Element span = doc.ExpectFirst("span");
            TextNode text = (TextNode)span.FirstChild();
            NUnit.Framework.Assert.IsNotNull(text);
            TextNode now = (TextNode)span.NextSibling();
            NUnit.Framework.Assert.IsNotNull(now);
            Comment comment = (Comment)now.NextSibling();
            NUnit.Framework.Assert.IsNotNull(comment);
            // implicit
            NUnit.Framework.Assert.IsTrue(body.SourceRange().IsTracked());
            NUnit.Framework.Assert.IsTrue(body.EndSourceRange().IsTracked());
            NUnit.Framework.Assert.IsTrue(body.SourceRange().IsImplicit());
            NUnit.Framework.Assert.IsTrue(body.EndSourceRange().IsImplicit());
            Org.Jsoup.Nodes.Range htmlRange = html.SourceRange();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1,1:0-1,1:0", htmlRange.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(htmlRange, body.SourceRange(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(html.EndSourceRange(), body.EndSourceRange(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Org.Jsoup.Nodes.Range pRange = p.SourceRange();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1,1:0-2,12:19", pRange.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsFalse(pRange.IsImplicit());
            NUnit.Framework.Assert.IsTrue(p.EndSourceRange().IsImplicit());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("6,19:83-6,19:83", p.EndSourceRange().ToString()
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(p.EndSourceRange(), html.EndSourceRange(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // no explicit P closer
            Org.Jsoup.Nodes.Range pEndRange = p.EndSourceRange();
            NUnit.Framework.Assert.IsTrue(pEndRange.IsTracked());
            NUnit.Framework.Assert.IsTrue(pEndRange.IsImplicit());
            Org.Jsoup.Nodes.Range.Position pStart = pRange.Start();
            NUnit.Framework.Assert.IsTrue(pStart.IsTracked());
            NUnit.Framework.Assert.AreEqual(0, pStart.Pos());
            NUnit.Framework.Assert.AreEqual(1, pStart.ColumnNumber());
            NUnit.Framework.Assert.AreEqual(1, pStart.LineNumber());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1,1:0", pStart.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Org.Jsoup.Nodes.Range.Position pEnd = pRange.End();
            NUnit.Framework.Assert.IsTrue(pStart.IsTracked());
            NUnit.Framework.Assert.AreEqual(19, pEnd.Pos());
            NUnit.Framework.Assert.AreEqual(12, pEnd.ColumnNumber());
            NUnit.Framework.Assert.AreEqual(2, pEnd.LineNumber());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2,12:19", pEnd.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("3,1:20", span.SourceRange().Start().ToString(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("3,7:26", span.SourceRange().End().ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // span end tag
            Org.Jsoup.Nodes.Range spanEnd = span.EndSourceRange();
            NUnit.Framework.Assert.IsTrue(spanEnd.IsTracked());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("5,14:52-5,21:59", spanEnd.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            String wholeText = text.GetWholeText();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello\n ®\n there ©.", wholeText, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            String textOrig = "Hello\n &reg;\n there &copy.";
            Org.Jsoup.Nodes.Range textRange = text.SourceRange();
            NUnit.Framework.Assert.AreEqual(textRange.End().Pos() - textRange.Start().Pos(), textOrig.Length);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("3,7:26", textRange.Start().ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("5,14:52", textRange.End().ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("6,2:66", comment.SourceRange().Start().ToString
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("6,18:82", comment.SourceRange().End().ToString(
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TracksExpectedPoppedElements() {
            // When TreeBuilder hits a direct .pop(), vs popToClose(..)
            String html = "<html><head><meta></head><body><img><p>One</p><p>Two</p></body></html>";
            Document doc = Org.Jsoup.Jsoup.Parse(html, TrackingHtmlParser);
            StringBuilder track = new StringBuilder();
            iText.Sharpen.Runtime.JavaCollections.ForEach(doc.ExpectFirst("html").Stream(), (el) => {
                AccumulatePositions(el, track);
                NUnit.Framework.Assert.IsTrue(el.SourceRange().IsTracked(), el.TagName());
                NUnit.Framework.Assert.IsTrue(el.EndSourceRange().IsTracked(), el.TagName());
                NUnit.Framework.Assert.IsFalse(el.SourceRange().IsImplicit(), el.TagName());
                NUnit.Framework.Assert.IsFalse(el.EndSourceRange().IsImplicit(), el.TagName());
            }
            );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("html:0-6~63-70; head:6-12~18-25; meta:12-18~12-18; body:25-31~56-63; img:31-36~31-36; p:36-39~42-46; p:46-49~52-56; "
                , track.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            StringBuilder textTrack = new StringBuilder();
            iText.Sharpen.Runtime.JavaCollections.ForEach(doc.NodeStream<TextNode>(), (text) => AccumulatePositions(text
                , textTrack));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#text:39-42; #text:49-52; ", textTrack.ToString
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

//\cond DO_NOT_DOCUMENT
        internal static void AccumulatePositions(Node node, StringBuilder sb) {
            sb.Append(node.NodeName()).Append(':').Append(node.SourceRange().StartPos()).Append('-').Append(node.SourceRange
                ().EndPos());
            if (node is Element) {
                Element el = (Element)node;
                sb.Append("~").Append(el.EndSourceRange().StartPos()).Append('-').Append(el.EndSourceRange().EndPos());
            }
            sb.Append("; ");
        }
//\endcond

        [NUnit.Framework.Test]
        public virtual void TracksImplicitPoppedElements() {
            // When TreeBuilder hits a direct .pop(), vs popToClose(..)
            String html = "<meta><img><p>One<p>Two<p>Three";
            Document doc = Org.Jsoup.Jsoup.Parse(html, TrackingHtmlParser);
            StringBuilder track = new StringBuilder();
            iText.Sharpen.Runtime.JavaCollections.ForEach(doc.ExpectFirst("html").Stream(), (el) => {
                NUnit.Framework.Assert.IsTrue(el.SourceRange().IsTracked());
                NUnit.Framework.Assert.IsTrue(el.EndSourceRange().IsTracked());
                AccumulatePositions(el, track);
            }
            );
            NUnit.Framework.Assert.IsTrue(doc.ExpectFirst("p").EndSourceRange().IsImplicit());
            NUnit.Framework.Assert.IsFalse(doc.ExpectFirst("meta").EndSourceRange().IsImplicit());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("html:0-0~31-31; head:0-0~6-6; meta:0-6~0-6; body:6-6~31-31; img:6-11~6-11; p:11-14~17-17; p:17-20~23-23; p:23-26~31-31; "
                , track.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TracksAdoptedFormattingElementsFromTheirStartTokens() {
            Document anchors = Org.Jsoup.Jsoup.Parse("<a><address><a>", TrackingHtmlParser);
            StringBuilder anchorTrack = new StringBuilder();
            iText.Sharpen.Runtime.JavaCollections.ForEach(anchors.Select("a"), (anchor) => AccumulatePositions(anchor, 
                anchorTrack));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("a:0-3~12-12; a:0-3~12-12; a:12-15~15-15; ", anchorTrack
                .ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Document nobrs = Org.Jsoup.Jsoup.Parse("<nobr><address><nobr>", TrackingHtmlParser);
            StringBuilder nobrTrack = new StringBuilder();
            iText.Sharpen.Runtime.JavaCollections.ForEach(nobrs.Select("nobr"), (nobr) => AccumulatePositions(nobr, nobrTrack
                ));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("nobr:0-6~15-15; nobr:0-6~15-15; nobr:15-21~21-21; "
                , nobrTrack.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TracksAdoptedFormattingAttributes() {
            Document host = Document.CreateShell("");
            IList<Node> nodes = TrackingHtmlParser.ParseFragmentInput("<b id=one><p></b>", (Element)host.Body(), "");
            IList<Element> bold = nodes.SelectMany((node) => node.NodeStream<Element>()).Where((element) => element.NormalName
                ().Equals("b")).ToList();
            NUnit.Framework.Assert.AreEqual(2, bold.Count);
            foreach (Element element in bold) {
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1,1:0-1,11:10", element.SourceRange().ToString(
                    ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1,4:3-1,6:5=1,7:6-1,10:9", element.Attributes()
                    .SourceRange("id").ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, 
                    _failure_.InnerException));
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1,14:13-1,18:17", element.EndSourceRange().ToString
                    (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            }
        }

        [NUnit.Framework.Test]
        public virtual void TracksAdoptedFormattingElementsInsideTemplates() {
            String html = "<template><b><p></b></template><p>tail</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html, TrackingHtmlParser);
            Elements bold = doc.Select("b");
            NUnit.Framework.Assert.AreEqual(2, bold.Count);
            foreach (Element element in bold) {
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1,11:10-1,14:13", element.SourceRange().ToString
                    (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
                NUnit.Framework.Assert.IsTrue(element.EndSourceRange().IsTracked());
            }
        }

        [NUnit.Framework.Test]
        public virtual void ReconstructedFormattingElementsTrackTheirOwnClose() {
            Document doc = Org.Jsoup.Jsoup.Parse("<p><b>one</p>two", TrackingHtmlParser);
            Elements bold = doc.Select("b");
            NUnit.Framework.Assert.AreEqual(2, bold.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1,4:3-1,7:6", bold[0].SourceRange().ToString(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1,10:9-1,10:9", bold[0].EndSourceRange().ToString
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1,4:3-1,7:6", bold[1].SourceRange().ToString(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1,17:16-1,17:16", bold[1].EndSourceRange().ToString
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void MalformedEofRangesStayWithinSource() {
            foreach (String html in new String[] { "<?xml", "<!", "<!--", "<a", "</a", "<!DOCTYPE", "<a x=" }) {
                Document doc = Org.Jsoup.Jsoup.Parse(html, TrackingHtmlParser);
                doc.ForEachNode((node) => {
                    AssertRangeWithinSource(node.SourceRange(), html);
                    if (node is Element) {
                        AssertRangeWithinSource(((Element)node).EndSourceRange(), html);
                    }
                }
                );
                NUnit.Framework.Assert.AreEqual(html.Length, doc.EndSourceRange().EndPos(), html);
            }
            Document multiline = Org.Jsoup.Jsoup.Parse("One\n<?xml", TrackingHtmlParser);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2,6:9-2,6:9", multiline.EndSourceRange().ToString
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            Comment comment = multiline.NodeStream<Comment>().FirstOrDefault();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2,1:4-2,6:9", comment.SourceRange().ToString(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        private static void AssertRangeWithinSource(Org.Jsoup.Nodes.Range range, String source) {
            if (!range.IsTracked()) {
                return;
            }
            NUnit.Framework.Assert.That(range.StartPos() >= 0, () => range.ToString());
            NUnit.Framework.Assert.That(range.StartPos() <= range.EndPos(), () => range.ToString());
            NUnit.Framework.Assert.That(range.EndPos() <= source.Length, () => range.ToString());
        }

        private void PrintRange(Node node) {
            if (node is Element) {
                Element el = (Element)node;
                System.Console.Out.WriteLine(el.TagName() + "\t" + el.SourceRange().Start().Pos() + "-" + el.SourceRange()
                    .End().Pos() + "\t... " + el.EndSourceRange().Start().Pos() + "-" + el.EndSourceRange().End().Pos());
            }
            else {
                System.Console.Out.WriteLine(node.NodeName() + "\t" + node.SourceRange().Start().Pos() + "-" + node.SourceRange
                    ().End().Pos());
            }
        }

        [NUnit.Framework.Test]
        public virtual void TracksMarkup() {
            String html = "<!doctype\nhtml>\n<title>jsoup &copy;\n2022</title><body>\n<![CDATA[\n<jsoup>\n]]>";
            Document doc = Org.Jsoup.Jsoup.Parse(html, TrackingHtmlParser);
            DocumentType doctype = doc.DocumentType();
            NUnit.Framework.Assert.IsNotNull(doctype);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("html", doctype.Name(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1,1:0-2,6:15", doctype.SourceRange().ToString()
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            Element title = doc.ExpectFirst("title");
            TextNode titleText = (TextNode)title.FirstChild();
            NUnit.Framework.Assert.IsNotNull(titleText);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("jsoup ©\n2022", title.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(titleText.GetWholeText(), title.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("3,1:16-3,8:23", title.SourceRange().ToString(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("3,8:23-4,5:40", titleText.SourceRange().ToString
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            Comment comment = (Comment)doc.Body().ChildNode(1);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("[CDATA[\n<jsoup", comment.GetData(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("5,1:55-6,8:72", comment.SourceRange().ToString(
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            TextNode commentTail = (TextNode)doc.Body().ChildNode(2);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("\n]]>", commentTail.GetWholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("6,8:72-7,4:76", commentTail.SourceRange().ToString
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TracksDataNodes() {
            String html = "<head>\n<script>foo;\nbar()\n5 <= 4;</script>";
            Document doc = Org.Jsoup.Jsoup.Parse(html, TrackingHtmlParser);
            Element script = doc.ExpectFirst("script");
            NUnit.Framework.Assert.IsNotNull(script);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2,1:7-2,9:15", script.SourceRange().ToString(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            DataNode data = (DataNode)script.FirstChild();
            NUnit.Framework.Assert.IsNotNull(data);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2,9:15-4,8:33", data.SourceRange().ToString(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TracksNoscriptFallbackContent() {
            String html = "<head>\n<noscript><p a=1>One\nTwo</p></noscript>\n</head>";
            Document doc = Org.Jsoup.Jsoup.Parse(html, TrackingHtmlParser);
            Element noscript = doc.ExpectFirst("noscript");
            Element p = noscript.ExpectFirst("p");
            TextNode text = (TextNode)p.FirstChild();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2,1:7-2,11:17", noscript.SourceRange().ToString
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            NUnit.Framework.Assert.IsTrue(noscript.EndSourceRange().IsTracked());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2,11:17-2,18:24", p.SourceRange().ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("3,4:31-3,8:35", p.EndSourceRange().ToString(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2,14:20-2,15:21=2,16:22-2,17:23", p.Attributes(
                ).SourceRange("a").ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, 
                _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2,18:24-3,4:31", text.SourceRange().ToString(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TracksExplicitAndImplicitBodyHtml() {
            // Tests that </body></html> tokens are tracked when present
            String htmlSans = "<body><a>Link</a>";
            String htmlWith = "<html><head></head><body><a>Link</a></body></html>";
            Document docSans = Org.Jsoup.Jsoup.Parse(htmlSans, TrackingHtmlParser);
            Document docWith = Org.Jsoup.Jsoup.Parse(htmlWith, TrackingHtmlParser);
            StringBuilder trackSans = new StringBuilder();
            StringBuilder trackWith = new StringBuilder();
            docSans.ForEachNode((node) => AccumulatePositions(node, trackSans));
            docWith.ForEachNode((node) => AccumulatePositions(node, trackWith));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#document:0-0~17-17; html:0-0~17-17; head:0-0~0-0; body:0-6~17-17; a:6-9~13-17; #text:9-13; "
                , trackSans.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#document:0-0~50-50; html:0-6~43-50; head:6-12~12-19; body:19-25~36-43; a:25-28~32-36; #text:28-32; "
                , trackWith.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TracksXml() {
            String xml = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n<!doctype html>\n<rss url=foo>\nXML\n</rss>\n<!-- comment -->";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, TrackingXmlParser);
            XmlDeclaration decl = (XmlDeclaration)doc.ChildNode(0);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1,1:0-1,39:38", decl.SourceRange().ToString(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            DocumentType doctype = (DocumentType)doc.ChildNode(2);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("2,1:39-2,16:54", doctype.SourceRange().ToString
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            Element rss = doc.FirstElementChild();
            NUnit.Framework.Assert.IsNotNull(rss);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("3,1:55-3,14:68", rss.SourceRange().ToString(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("5,1:73-5,7:79", rss.EndSourceRange().ToString()
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            TextNode text = (TextNode)rss.FirstChild();
            NUnit.Framework.Assert.IsNotNull(text);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("3,14:68-5,1:73", text.SourceRange().ToString(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            Comment comment = (Comment)rss.NextSibling().NextSibling();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("6,1:80-6,17:96", comment.SourceRange().ToString
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TracksTableMovedText() {
            String html = "<table>foo<tr>bar<td>baz</td>qux</tr>coo</table>";
            Document doc = Org.Jsoup.Jsoup.Parse(html, TrackingHtmlParser);
            StringBuilder track = new StringBuilder();
            IList<TextNode> textNodes = iText.Sharpen.Runtime.JavaStreams.Peek(doc.NodeStream<TextNode>(), (node) => AccumulatePositions
                (node, track)).ToList();
            NUnit.Framework.Assert.AreEqual(5, textNodes.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("foo", textNodes[0].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("bar", textNodes[1].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("baz", textNodes[2].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("qux", textNodes[3].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("coo", textNodes[4].Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#text:7-10; #text:14-17; #text:21-24; #text:29-32; #text:37-40; "
                , track.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TracksClosingHtmlTagsInXml() {
            // verifies https://github.com/jhy/jsoup/issues/1935
            String xml = "<p>One</p><title>Two</title><data>Three</data>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, TrackingXmlParser);
            Elements els = doc.Children();
            foreach (Element el in els) {
                NUnit.Framework.Assert.IsTrue(el.SourceRange().IsTracked());
                NUnit.Framework.Assert.IsTrue(el.EndSourceRange().IsTracked());
            }
        }

        [NUnit.Framework.Test]
        public virtual void TracksClosingHeadingTags() {
            // https://github.com/jhy/jsoup/issues/1987
            String html = "<h1>One</h1><h2>Two</h2><h10>Ten</h10>";
            Document doc = Org.Jsoup.Jsoup.Parse(html, TrackingHtmlParser);
            Elements els = doc.Body().Children();
            foreach (Element el in els) {
                NUnit.Framework.Assert.IsTrue(el.SourceRange().IsTracked());
                NUnit.Framework.Assert.IsTrue(el.EndSourceRange().IsTracked());
            }
            Element h2 = doc.ExpectFirst("h2");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1,13:12-1,17:16", h2.SourceRange().ToString(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1,20:19-1,25:24", h2.EndSourceRange().ToString(
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TracksAttributes() {
            String html = "<div one=\"Hello there\" id=1 class=foo attr1 = \"bar &amp; qux\" attr2='val &gt x' attr3=\"\" attr4 attr5>Text";
            Document doc = Org.Jsoup.Jsoup.Parse(html, TrackingHtmlParser);
            Element div = doc.ExpectFirst("div");
            StringBuilder track = new StringBuilder();
            foreach (Org.Jsoup.Nodes.Attribute attr in div.Attributes()) {
                Org.Jsoup.Nodes.Range.AttributeRange attrRange = attr.SourceRange();
                NUnit.Framework.Assert.IsTrue(attrRange.NameRange().IsTracked());
                NUnit.Framework.Assert.IsTrue(attrRange.ValueRange().IsTracked());
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(attrRange, div.Attributes().SourceRange(attr.Key
                    ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
                NUnit.Framework.Assert.IsFalse(attrRange.NameRange().IsImplicit());
                if (String.IsNullOrEmpty(attr.Value)) {
                    NUnit.Framework.Assert.IsTrue(attrRange.ValueRange().IsImplicit());
                }
                else {
                    NUnit.Framework.Assert.IsFalse(attrRange.ValueRange().IsImplicit());
                }
                AccumulatePositions(attr, track);
            }
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("one:5-8=10-21; id:23-25=26-27; class:28-33=34-37; attr1:38-43=47-60; attr2:62-67=69-78; attr3:80-85=85-85; attr4:89-94=94-94; attr5:95-100=100-100; "
                , track.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TracksAttributesAcrossLines() {
            String html = "<div one=\"Hello\nthere\" \nid=1 \nclass=\nfoo\nattr5>Text";
            Document doc = Org.Jsoup.Jsoup.Parse(html, TrackingHtmlParser);
            Element div = doc.ExpectFirst("div");
            StringBuilder track = new StringBuilder();
            foreach (Org.Jsoup.Nodes.Attribute attr in div.Attributes()) {
                Org.Jsoup.Nodes.Range.AttributeRange attrRange = attr.SourceRange();
                NUnit.Framework.Assert.IsTrue(attrRange.NameRange().IsTracked());
                NUnit.Framework.Assert.IsTrue(attrRange.ValueRange().IsTracked());
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(attrRange, div.Attributes().SourceRange(attr.Key
                    ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
                NUnit.Framework.Assert.IsFalse(attrRange.NameRange().IsImplicit());
                if (String.IsNullOrEmpty(attr.Value)) {
                    NUnit.Framework.Assert.IsTrue(attrRange.ValueRange().IsImplicit());
                }
                else {
                    NUnit.Framework.Assert.IsFalse(attrRange.ValueRange().IsImplicit());
                }
                AccumulatePositions(attr, track);
            }
            String value = div.Attributes().Get("class");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("foo", value, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Org.Jsoup.Nodes.Range.AttributeRange foo = div.Attributes().SourceRange("class");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("4,1:30-4,6:35=5,1:37-5,4:40", foo.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("one:5-8=10-21; id:24-26=27-28; class:30-35=37-40; attr5:41-46=46-46; "
                , track.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TracksForeignAttributesWithPreservedCase() {
            String html = "<svg viewBox=2><foreignObject Foo=bar></foreignObject></svg>";
            Document doc = Org.Jsoup.Jsoup.Parse(html, TrackingHtmlParser);
            Element svg = doc.ExpectFirst("svg");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1,6:5-1,13:12=1,14:13-1,15:14", svg.Attributes(
                ).SourceRange("viewBox").ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsFalse(svg.Attributes().SourceRange("viewbox").NameRange().IsTracked());
            Element foreignObject = doc.ExpectFirst("foreignObject");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1,31:30-1,34:33=1,35:34-1,38:37", foreignObject
                .Attributes().SourceRange("Foo").ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsFalse(foreignObject.Attributes().SourceRange("foo").NameRange().IsTracked());
        }

        [NUnit.Framework.Test]
        public virtual void TrackAttributePositionInFirstElement() {
            String html = "<html lang=en class=dark><p hidden></p></html>";
            Document htmlDoc = Org.Jsoup.Jsoup.Parse(html, TrackingHtmlParser);
            StringBuilder htmlPos = new StringBuilder();
            iText.Sharpen.Runtime.JavaCollections.ForEach(htmlDoc.ExpectFirst("html").NodeStream(), (node) => {
                AccumulatePositions(node, htmlPos);
                AccumulateAttributePositions(node, htmlPos);
            }
            );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("html:0-25~39-46; lang:6-10=11-13; class:14-19=20-24; head:25-25~25-25; body:25-25~46-46; p:25-35~35-39; hidden:28-34=34-34; "
                , htmlPos.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Document xmlDoc = Org.Jsoup.Jsoup.Parse(html, TrackingXmlParser);
            StringBuilder xmlPos = new StringBuilder();
            iText.Sharpen.Runtime.JavaCollections.ForEach(xmlDoc.ExpectFirst("html").NodeStream(), (node) => {
                AccumulatePositions(node, xmlPos);
                AccumulateAttributePositions(node, xmlPos);
            }
            );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("html:0-25~39-46; lang:6-10=11-13; class:14-19=20-24; p:25-35~35-39; hidden:28-34=34-34; "
                , xmlPos.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TrackAttributePositionWithCase() {
            String pomXml = "<project xmlns=\"http://maven.apache.org/POM/4.0.0\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://maven.apache.org/POM/4.0.0 http://maven.apache.org/xsd/maven-4.0.0.xsd\">\n"
                 + "    <modelVersion>4.0.0</modelVersion>";
            Document htmlDoc = Org.Jsoup.Jsoup.Parse(pomXml, TrackingHtmlParser);
            StringBuilder htmlPos = new StringBuilder();
            iText.Sharpen.Runtime.JavaCollections.ForEach(htmlDoc.ExpectFirst("html").NodeStream(), (node) => {
                AccumulatePositions(node, htmlPos);
                AccumulateAttributePositions(node, htmlPos);
            }
            );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("html:0-0~243-243; head:0-0~0-0; body:0-0~243-243; project:0-204~243-243; xmlns:9-14=16-49; xmlns:xsi:51-60=62-103; xsi:schemalocation:105-123=125-202; #text:204-209; modelversion:209-223~228-243; #text:223-228; "
                , htmlPos.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Document xmlDoc = Org.Jsoup.Jsoup.Parse(pomXml, TrackingXmlParser);
            StringBuilder xmlPos = new StringBuilder();
            iText.Sharpen.Runtime.JavaCollections.ForEach(xmlDoc.ExpectFirst("project").NodeStream(), (node) => {
                AccumulatePositions(node, xmlPos);
                AccumulateAttributePositions(node, xmlPos);
            }
            );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("project:0-204~243-243; xmlns:9-14=16-49; xmlns:xsi:51-60=62-103; xsi:schemaLocation:105-123=125-202; #text:204-209; modelVersion:209-223~228-243; #text:223-228; "
                , xmlPos.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            Document xmlDocLc = Org.Jsoup.Jsoup.Parse(pomXml, Org.Jsoup.Parser.Parser.XmlParser().SetTrackPosition(true
                ).Settings(new ParseSettings(false, false)));
            StringBuilder xmlPosLc = new StringBuilder();
            iText.Sharpen.Runtime.JavaCollections.ForEach(xmlDocLc.ExpectFirst("project").NodeStream(), (node) => {
                AccumulatePositions(node, xmlPosLc);
                AccumulateAttributePositions(node, xmlPosLc);
            }
            );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("project:0-204~243-243; xmlns:9-14=16-49; xmlns:xsi:51-60=62-103; xsi:schemalocation:105-123=125-202; #text:204-209; modelversion:209-223~228-243; #text:223-228; "
                , xmlPosLc.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TrackAttributesPositionsDedupes() {
            String html = "<p id=1 id=2 Id=3 Id=4 id=5 Id=6>";
            Document htmlDoc = Org.Jsoup.Jsoup.Parse(html, TrackingHtmlParser);
            Document htmlDocUc = Org.Jsoup.Jsoup.Parse(html, Org.Jsoup.Parser.Parser.HtmlParser().SetTrackPosition(true
                ).Settings(new ParseSettings(true, true)));
            Document xmlDoc = Org.Jsoup.Jsoup.Parse(html, TrackingXmlParser);
            Document xmlDocLc = Org.Jsoup.Jsoup.Parse(html, Org.Jsoup.Parser.Parser.XmlParser().SetTrackPosition(true)
                .Settings(new ParseSettings(false, false)));
            StringBuilder htmlPos = new StringBuilder();
            StringBuilder htmlUcPos = new StringBuilder();
            StringBuilder xmlPos = new StringBuilder();
            StringBuilder xmlLcPos = new StringBuilder();
            AccumulateAttributePositions(htmlDoc.ExpectFirst("p"), htmlPos);
            AccumulateAttributePositions(htmlDocUc.ExpectFirst("p"), htmlUcPos);
            AccumulateAttributePositions(xmlDoc.ExpectFirst("p"), xmlPos);
            AccumulateAttributePositions(xmlDocLc.ExpectFirst("p"), xmlLcPos);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("id:3-5=6-7; ", htmlPos.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("id:3-5=6-7; Id:13-15=16-17; ", htmlUcPos.ToString
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("id:3-5=6-7; Id:13-15=16-17; ", xmlPos.ToString(
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("id:3-5=6-7; ", xmlLcPos.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TrackAttributesPositionsDirectionalDedupes() {
            String html = "<p Id=1 id=2 Id=3 Id=4 id=5 Id=6>";
            Document htmlDoc = Org.Jsoup.Jsoup.Parse(html, TrackingHtmlParser);
            Document htmlDocUc = Org.Jsoup.Jsoup.Parse(html, Org.Jsoup.Parser.Parser.HtmlParser().SetTrackPosition(true
                ).Settings(new ParseSettings(true, true)));
            Document xmlDoc = Org.Jsoup.Jsoup.Parse(html, TrackingXmlParser);
            Document xmlDocLc = Org.Jsoup.Jsoup.Parse(html, Org.Jsoup.Parser.Parser.XmlParser().SetTrackPosition(true)
                .Settings(new ParseSettings(false, false)));
            StringBuilder htmlPos = new StringBuilder();
            StringBuilder htmlUcPos = new StringBuilder();
            StringBuilder xmlPos = new StringBuilder();
            StringBuilder xmlLcPos = new StringBuilder();
            AccumulateAttributePositions(htmlDoc.ExpectFirst("p"), htmlPos);
            AccumulateAttributePositions(htmlDocUc.ExpectFirst("p"), htmlUcPos);
            AccumulateAttributePositions(xmlDoc.ExpectFirst("p"), xmlPos);
            AccumulateAttributePositions(xmlDocLc.ExpectFirst("p"), xmlLcPos);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("id:3-5=6-7; ", htmlPos.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Id:3-5=6-7; id:8-10=11-12; ", htmlUcPos.ToString
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Id:3-5=6-7; id:8-10=11-12; ", xmlPos.ToString()
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("id:3-5=6-7; ", xmlLcPos.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TracksFrag() {
            // https://github.com/jhy/jsoup/issues/2068
            String html = "<h1 id=1>One</h1>\n<h2 id=2>Two</h2><h10>Ten</h10>";
            Document shellDoc = Document.CreateShell("");
            IList<Node> nodes = TrackingHtmlParser.ParseFragmentInput(html, (Element)shellDoc.Body(), shellDoc.BaseUri
                ());
            StringBuilder track = new StringBuilder();
            // nodes is the top level nodes - want to descend to check all tracked OK
            iText.Sharpen.Runtime.JavaCollections.ForEach(nodes, (node) => iText.Sharpen.Runtime.JavaCollections.ForEach
                (node.NodeStream(), (descend) => {
                AccumulatePositions(descend, track);
                AccumulateAttributePositions(descend, track);
            }
            ));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("h1:0-9~12-17; id:4-6=7-8; #text:9-12; #text:17-18; h2:18-27~30-35; id:22-24=25-26; #text:27-30; h10:35-40~43-49; #text:40-43; "
                , track.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TracksAfterPSelfClose() {
            // https://github.com/jhy/jsoup/issues/2175
            String html = "foo<p/>bar &amp; 2";
            // force allow self-closing p
            Org.Jsoup.Parser.Parser parser = TrackingHtmlParser.Clone();
            parser.TagSet().ValueOf("p", Org.Jsoup.Parser.Parser.NamespaceHtml).Set(Org.Jsoup.Parser.Tag.SelfClose);
            Document doc = Org.Jsoup.Jsoup.Parse(html, parser);
            StringBuilder track = new StringBuilder();
            doc.Body().ForEachNode((node) => AccumulatePositions(node, track));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("body:0-0~18-18; #text:0-3; p:3-7~3-7; #text:7-18; "
                , track.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TracksFirstTextnode() {
            // https://github.com/jhy/jsoup/issues/2106
            String html = "foo<p></p>bar<p></p><div><b>baz</b></div>";
            Document doc = Org.Jsoup.Jsoup.Parse(html, TrackingHtmlParser);
            StringBuilder track = new StringBuilder();
            doc.Body().ForEachNode((node) => AccumulatePositions(node, track));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("body:0-0~41-41; #text:0-3; p:3-6~6-10; #text:10-13; p:13-16~16-20; div:20-25~35-41; b:25-28~31-35; #text:28-31; "
                , track.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void UpdateKeyMaintainsRangeLc() {
            String html = "<p xsi:CLASS=On>One</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html, TrackingHtmlParser);
            Element p = doc.ExpectFirst("p");
            Org.Jsoup.Nodes.Attribute attr = p.Attribute("xsi:class");
            NUnit.Framework.Assert.IsNotNull(attr);
            String expectedRange = "1,4:3-1,13:12=1,14:13-1,16:15";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expectedRange, attr.SourceRange().ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            attr.SetKey("class");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expectedRange, attr.SourceRange().ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("class=\"On\"", attr.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TracksDocument() {
            String html = "<!doctype html><title>Foo</title><p>Bar.";
            Document doc = Org.Jsoup.Jsoup.Parse(html, TrackingHtmlParser);
            StringBuilder track = new StringBuilder();
            doc.ForEachNode((node) => AccumulatePositions(node, track));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#document:0-0~40-40; #doctype:0-15; html:15-15~40-40; head:15-15~33-33; title:15-22~15-33; #text:22-25; body:33-33~40-40; p:33-36~40-40; #text:36-40; "
                , track.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TracksDocumentXml() {
            String html = "<!doctype html><title>Foo</title><p>Bar.";
            Document doc = Org.Jsoup.Jsoup.Parse(html, TrackingXmlParser);
            StringBuilder track = new StringBuilder();
            doc.ForEachNode((node) => AccumulatePositions(node, track));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#document:0-0~40-40; #doctype:0-15; title:15-22~25-33; #text:22-25; p:33-36~40-40; #text:36-40; "
                , track.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void UpdateKeyMaintainsRangeUc() {
            String html = "<p xsi:CLASS=On>One</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html, TrackingXmlParser);
            Element p = doc.ExpectFirst("p");
            Org.Jsoup.Nodes.Attribute attr = p.Attribute("xsi:CLASS");
            NUnit.Framework.Assert.IsNotNull(attr);
            String expectedRange = "1,4:3-1,13:12=1,14:13-1,16:15";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expectedRange, attr.SourceRange().ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            attr.SetKey("class");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expectedRange, attr.SourceRange().ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("class=\"On\"", attr.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            attr.SetKey("CLASSY");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expectedRange, attr.SourceRange().ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("CLASSY=\"On\"", attr.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            attr.SetValue((String)"To");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expectedRange, attr.SourceRange().ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("CLASSY=\"To\"", attr.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<p CLASSY=\"To\">One</p>", p.OuterHtml(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            p.Attr("CLASSY", "Tree");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expectedRange, attr.SourceRange().ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("CLASSY=\"To\"", attr.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // changes in this direction do not get to the attribute as it's not connected that way
            Org.Jsoup.Nodes.Attribute attr2 = p.Attribute("CLASSY");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("CLASSY=\"Tree\"", attr2.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expectedRange, attr2.SourceRange().ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void RemoveAttributeMaintainsFollowingRanges() {
            String html = "<p one=1 two=2 three=3>One</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html, TrackingHtmlParser);
            Element p = doc.ExpectFirst("p");
            String twoRange = "1,10:9-1,13:12=1,14:13-1,15:14";
            String threeRange = "1,16:15-1,21:20=1,22:21-1,23:22";
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(twoRange, p.Attributes().SourceRange("two").ToString
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(threeRange, p.Attributes().SourceRange("three").
                ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            p.RemoveAttr("one");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(twoRange, p.Attributes().SourceRange("two").ToString
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(threeRange, p.Attributes().SourceRange("three").
                ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            p.RemoveAttr("two");
            NUnit.Framework.Assert.IsFalse(p.Attributes().SourceRange("two").IsTracked());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(threeRange, p.Attributes().SourceRange("three").
                ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void MovedAttributesHaveRange() {
            // https://github.com/jhy/jsoup/issues/2204
            String html = "<span id=1>One</span><html attr=foo><body class=2>Two</body><head title=3><body class=ok data=bar>";
            // note that the attributes of the head el are not copied into the implicit head created by the span, per spec. html and body els are.
            Document doc = Org.Jsoup.Jsoup.Parse(html, TrackingHtmlParser);
            StringBuilder elTrack = new StringBuilder();
            doc.ForEachNode((node) => AccumulatePositions(node, elTrack));
            StringBuilder atTrack = new StringBuilder();
            doc.ForEachNode((node) => AccumulateAttributePositions(node, atTrack));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("#document:0-0~98-98; html:0-0~98-98; head:0-0~0-0; body:0-0~53-60; span:0-11~14-21; #text:11-14; #text:50-53; "
                , elTrack.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("attr:27-31=32-35; class:42-47=48-49; data:89-93=94-97; id:6-8=9-10; "
                , atTrack.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<html attr=\"foo\"><head></head><body class=\"2\" data=\"bar\"><span id=\"1\">One</span>Two </body></html>"
                , TextUtil.NormalizeSpaces(doc.Html()), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

//\cond DO_NOT_DOCUMENT
        internal static void AccumulateAttributePositions(Node node, StringBuilder sb) {
            if (node is LeafNode) {
                return;
            }
            // leafnode pseudo attributes are not tracked
            foreach (Org.Jsoup.Nodes.Attribute attribute in node.Attributes()) {
                AccumulatePositions(attribute, sb);
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static void AccumulatePositions(Org.Jsoup.Nodes.Attribute attr, StringBuilder sb) {
            Org.Jsoup.Nodes.Range.AttributeRange range = attr.SourceRange();
            sb.Append(attr.Key).Append(':').Append(range.NameRange().StartPos()).Append('-').Append(range.NameRange().
                EndPos()).Append('=').Append(range.ValueRange().StartPos()).Append('-').Append(range.ValueRange().EndPos
                ());
            sb.Append("; ");
        }
//\endcond
    }
}
