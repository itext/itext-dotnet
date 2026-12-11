/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Text;
using Org.Jsoup.Nodes;
using Org.Jsoup.Select;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Parser {
    [NUnit.Framework.Category("UnitTest")]
    public class TokeniserTest {
        [NUnit.Framework.Test]
        public virtual void BufferUpInAttributeVal() {
            // https://github.com/jhy/jsoup/issues/967
            // check each double, singlem, unquoted impls
            String[] quotes = new String[] { "\"", "'", "" };
            foreach (String quote in quotes) {
                String preamble = "<img src=" + quote;
                String tail = "bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb";
                StringBuilder sb = new StringBuilder(preamble);
                int charsToFillBuffer = CharacterReader.BufferSize - preamble.Length;
                for (int i = 0; i < charsToFillBuffer; i++) {
                    sb.Append('a');
                }
                sb.Append('X');
                // First character to cross character buffer boundary
                sb.Append(tail).Append(quote).Append(">\n");
                String html = sb.ToString();
                Document doc = Org.Jsoup.Jsoup.Parse(html);
                String src = doc.Select("img").Attr("src");
                NUnit.Framework.Assert.IsTrue(src.Contains("X"), "Handles for quote " + quote);
                NUnit.Framework.Assert.IsTrue(src.Contains(tail));
            }
        }

        [NUnit.Framework.Test]
        public virtual void HandleSuperLargeTagNames() {
            // unlikely, but valid. so who knows.
            StringBuilder sb = new StringBuilder(CharacterReader.BufferSize);
            do {
                sb.Append("LargeTagName");
            }
            while (sb.Length < CharacterReader.BufferSize);
            String tag = sb.ToString();
            String html = "<" + tag + ">One</" + tag + ">";
            Document doc = Org.Jsoup.Parser.Parser.HtmlParser().Settings(ParseSettings.preserveCase).ParseInput(html, 
                "");
            Elements els = doc.Select(tag);
            NUnit.Framework.Assert.AreEqual(1, els.Count);
            Element el = els.First();
            NUnit.Framework.Assert.IsNotNull(el);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", el.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(tag, el.TagName(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandleSuperLargeAttributeName() {
            StringBuilder sb = new StringBuilder(CharacterReader.BufferSize);
            do {
                sb.Append("LargAttributeName");
            }
            while (sb.Length < CharacterReader.BufferSize);
            String attrName = sb.ToString();
            String html = "<p " + attrName + "=foo>One</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Elements els = doc.GetElementsByAttribute(attrName);
            NUnit.Framework.Assert.AreEqual(1, els.Count);
            Element el = els.First();
            NUnit.Framework.Assert.IsNotNull(el);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", el.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            Org.Jsoup.Nodes.Attribute attribute = el.Attributes().AsList()[0];
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(attrName.ToLowerInvariant(), attribute.Key, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("foo", attribute.Value, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandleLargeText() {
            StringBuilder sb = new StringBuilder(CharacterReader.BufferSize);
            do {
                sb.Append("A Large Amount of Text");
            }
            while (sb.Length < CharacterReader.BufferSize);
            String text = sb.ToString();
            String html = "<p>" + text + "</p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Elements els = doc.Select("p");
            NUnit.Framework.Assert.AreEqual(1, els.Count);
            Element el = els.First();
            NUnit.Framework.Assert.IsNotNull(el);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(text, el.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandleLargeComment() {
            StringBuilder sb = new StringBuilder(CharacterReader.BufferSize);
            do {
                sb.Append("Quite a comment ");
            }
            while (sb.Length < CharacterReader.BufferSize);
            String comment = sb.ToString();
            String html = "<p><!-- " + comment + " --></p>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Elements els = doc.Select("p");
            NUnit.Framework.Assert.AreEqual(1, els.Count);
            Element el = els.First();
            NUnit.Framework.Assert.IsNotNull(el);
            Comment child = (Comment)el.ChildNode(0);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" " + comment + " ", child.GetData(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandleLargeCdata() {
            StringBuilder sb = new StringBuilder(CharacterReader.BufferSize);
            do {
                sb.Append("Quite a lot of CDATA <><><><>");
            }
            while (sb.Length < CharacterReader.BufferSize);
            String cdata = sb.ToString();
            String xml = "<p><![CDATA[" + cdata + "]]></p>";
            Document doc = Org.Jsoup.Jsoup.Parse(xml, "", Org.Jsoup.Parser.Parser.XmlParser());
            Element el = doc.ExpectFirst("p");
            CDataNode child = iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf<CDataNode>(el.ChildNode(0)
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(cdata, el.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(cdata, child.GetWholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandleLargeTitle() {
            StringBuilder sb = new StringBuilder(CharacterReader.BufferSize);
            do {
                sb.Append("Quite a long title");
            }
            while (sb.Length < CharacterReader.BufferSize);
            String title = sb.ToString();
            String html = "<title>" + title + "</title>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Elements els = doc.Select("title");
            NUnit.Framework.Assert.AreEqual(1, els.Count);
            Element el = els.First();
            NUnit.Framework.Assert.IsNotNull(el);
            TextNode child = (TextNode)el.ChildNode(0);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(title, el.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(title, child.GetWholeText(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(title, doc.Title(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Cp1252Entities() {
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("\u20ac", Org.Jsoup.Jsoup.Parse("&#0128;").Text(
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("\u201a", Org.Jsoup.Jsoup.Parse("&#0130;").Text(
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("\u20ac", Org.Jsoup.Jsoup.Parse("&#x80;").Text()
                , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Cp1252EntitiesProduceError() {
            Org.Jsoup.Parser.Parser parser = new Org.Jsoup.Parser.Parser(new HtmlTreeBuilder());
            parser.SetTrackErrors(10);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("\u20ac", parser.ParseInput("<html><body>&#0128;</body></html>"
                , "").Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            NUnit.Framework.Assert.AreEqual(1, parser.GetErrors().Count);
        }

        [NUnit.Framework.Test]
        public virtual void Cp1252SubstitutionTable() {
            for (int i = 0; i < Tokeniser.win1252Extensions.Length; i++) {
                String s = iText.Sharpen.Runtime.JavaString.FromBytes(new byte[] { (byte)(i + Tokeniser.win1252ExtensionsStart
                    ) }, iText.Sharpen.Runtime.JavaCharsets.ForName("Windows-1252"));
                NUnit.Framework.Assert.AreEqual(1, s.Length);
                // some of these characters are illegal
                if (s[0] == '\ufffd') {
                    continue;
                }
                NUnit.Framework.Assert.AreEqual(s[0], Tokeniser.win1252Extensions[i], "At: " + i);
            }
        }

        [NUnit.Framework.Test]
        public virtual void CanParseVeryLongBogusComment() {
            StringBuilder commentData = new StringBuilder(CharacterReader.BufferSize);
            do {
                commentData.Append("blah blah blah blah ");
            }
            while (commentData.Length < CharacterReader.BufferSize);
            String expectedCommentData = commentData.ToString();
            String testMarkup = "<html><body><!" + expectedCommentData + "></body></html>";
            Org.Jsoup.Parser.Parser parser = new Org.Jsoup.Parser.Parser(new HtmlTreeBuilder());
            Document doc = parser.ParseInput(testMarkup, "");
            Node commentNode = doc.Body().ChildNode(0);
            NUnit.Framework.Assert.IsTrue(commentNode is Comment, "Expected comment node");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(expectedCommentData, ((Comment)commentNode).GetData
                (), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CanParseCdataEndingAtEdgeOfBuffer() {
            String cdataStart = "<![CDATA[";
            String cdataEnd = "]]>";
            int bufLen = CharacterReader.BufferSize - cdataStart.Length - 1;
            // also breaks with -2, but not with -3 or 0
            char[] cdataContentsArray = new char[bufLen];
            JavaArrays.Fill(cdataContentsArray, 'x');
            String cdataContents = new String(cdataContentsArray);
            String testMarkup = cdataStart + cdataContents + cdataEnd;
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.XmlParser();
            Document doc = parser.ParseInput(testMarkup, "");
            CDataNode cdataNode = iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf<CDataNode>(doc.ChildNode
                (0), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(cdataContents, cdataNode.Text(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TokenDataToString() {
            TokenData data = new TokenData();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", data.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            data.Set("abc");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("abc", data.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            data.Append("def");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("abcdef", data.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TokenDataValueLifecycle() {
            TokenData data = new TokenData();
            data.Set("abc");
            data.Append("def");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("abcdef", data.Value(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("abcdef", data.Value(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            data.Append('g');
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("abcdefg", data.Value(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            data.Reset();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", data.Value(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }
    }
}
