/*
This file is part of the iText (R) project.
Copyright (c) 1998-2026 Apryse Group NV
Authors: Apryse Software.

This program is offered under a commercial and under the AGPL license.
For commercial licensing, contact us at https://itextpdf.com/sales.  For AGPL licensing, see below.

AGPL licensing:
This program is free software: you can redistribute it and/or modify
it under the terms of the GNU Affero General Public License as published by
the Free Software Foundation, either version 3 of the License, or
(at your option) any later version.

This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU Affero General Public License for more details.

You should have received a copy of the GNU Affero General Public License
along with this program.  If not, see <https://www.gnu.org/licenses/>.
*/
using System;
using iText.Commons.Actions;
using iText.StyledXmlParser.Exceptions;
using iText.Test;

namespace iText.StyledXmlParser.Resolver.Resource {
    [NUnit.Framework.Category("UnitTest")]
    public class UriEncodeUtilTest : ExtendedITextTest {
        // U+1F310 GLOBE WITH MERIDIANS, encoded in UTF-16 as the surrogate pair D83C DF10
        private const String GLOBE_EMOJI = "\uD83C\uDF10";

        [NUnit.Framework.Test]
        public virtual void UnreservedAndReservedCharactersAreNotEncodedTest() {
            String uri = "https://user@example.com:8080/a-b_c.d~e/f;g=h,i+j*k(l)m!n$o&p'q[r]?s=t#u";
            String encoded = UriEncodeUtil.Encode(uri);
            NUnit.Framework.Assert.AreEqual(uri, encoded);
            // Nothing to change, so the original instance is returned
            NUnit.Framework.Assert.AreSame(uri, encoded);
        }

        [NUnit.Framework.Test]
        public virtual void EmptyStringTest() {
            NUnit.Framework.Assert.AreEqual("", UriEncodeUtil.Encode(""));
        }

        [NUnit.Framework.Test]
        public virtual void BackslashIsReplacedWithSlashTest() {
            NUnit.Framework.Assert.AreEqual("C:/folder/file.png", UriEncodeUtil.Encode("C:\\folder\\file.png"));
        }

        [NUnit.Framework.Test]
        public virtual void SpaceIsEncodedTest() {
            NUnit.Framework.Assert.AreEqual("my%20file.png", UriEncodeUtil.Encode("my file.png"));
        }

        [NUnit.Framework.Test]
        public virtual void AlreadyEncodedSequenceIsPreservedTest() {
            NUnit.Framework.Assert.AreEqual("my%20file%2Fname.png", UriEncodeUtil.Encode("my%20file%2Fname.png"));
        }

        [NUnit.Framework.Test]
        public virtual void PercentNotFollowedByHexIsEncodedTest() {
            NUnit.Framework.Assert.AreEqual("100%25zz", UriEncodeUtil.Encode("100%zz"));
        }

        [NUnit.Framework.Test]
        public virtual void TrailingPercentIsEncodedTest() {
            NUnit.Framework.Assert.AreEqual("100%25", UriEncodeUtil.Encode("100%"));
            NUnit.Framework.Assert.AreEqual("a%254", UriEncodeUtil.Encode("a%4"));
        }

        [NUnit.Framework.Test]
        public virtual void OnlyFirstHashIsKeptTest() {
            NUnit.Framework.Assert.AreEqual("page.html#a%23b%23c", UriEncodeUtil.Encode("page.html#a#b#c"));
        }

        [NUnit.Framework.Test]
        public virtual void LatinSupplementCharacterIsEncodedAsUtf8Test() {
            NUnit.Framework.Assert.AreEqual("caf%C3%A9.png", UriEncodeUtil.Encode("caf\u00e9.png"));
        }

        [NUnit.Framework.Test]
        public virtual void CjkCharactersAreEncodedAsUtf8Test() {
            // 在线阅读
            NUnit.Framework.Assert.AreEqual("%E5%9C%A8%E7%BA%BF%E9%98%85%E8%AF%BB", UriEncodeUtil.Encode("\u5728\u7EBF\u9605\u8BFB"
                ));
        }

        [NUnit.Framework.Test]
        public virtual void SurrogatePairIsEncodedAsSingleCodePointTest() {
            NUnit.Framework.Assert.AreEqual("%F0%9F%8C%90", UriEncodeUtil.Encode(GLOBE_EMOJI));
        }

        [NUnit.Framework.Test]
        public virtual void SeveralSurrogatePairsInRowTest() {
            NUnit.Framework.Assert.AreEqual("%F0%9F%8C%90%F0%9F%8C%90", UriEncodeUtil.Encode(GLOBE_EMOJI + GLOBE_EMOJI
                ));
        }

        [NUnit.Framework.Test]
        public virtual void UrlWithEmojiAndCjkTest() {
            String url = "https://example.com/images/" + GLOBE_EMOJI + "_\u5728\u7EBF-image.svg?style=flat";
            NUnit.Framework.Assert.AreEqual("https://example.com/images/%F0%9F%8C%90_%E5%9C%A8%E7%BA%BF-image.svg?style=flat"
                , UriEncodeUtil.Encode(url));
        }

        [NUnit.Framework.Test]
        public virtual void EncodedRunsDoNotLeakIntoEachOtherTest() {
            // A long run of characters to encode followed by a shorter one: the shorter run
            // must not contain leftovers of the previous one
            String s = "a" + GLOBE_EMOJI + "\u5728\u7EBF b\u00e9c";
            NUnit.Framework.Assert.AreEqual("a%F0%9F%8C%90%E5%9C%A8%E7%BA%BF%20b%C3%A9c", UriEncodeUtil.Encode(s));
        }

        [NUnit.Framework.Test]
        public virtual void LoneHighSurrogateDoesNotThrowTest() {
            // Malformed UTF-16 is replaced with '?' (%3F) in Java and with U+FFFD (%EF%BF%BD) in .NET
            bool isJava = "com.itextpdf".Equals(NamespaceConstant.ITEXT);
            String expected = isJava ? "%3Fa" : "%EF%BF%BDa";
            NUnit.Framework.Assert.AreEqual(expected, UriEncodeUtil.Encode("\uD83Ca"));
        }

        [NUnit.Framework.Test]
        public virtual void LoneHighSurrogateAtEndDoesNotThrowTest() {
            // Malformed UTF-16 is replaced with '?' (%3F) in Java and with U+FFFD (%EF%BF%BD) in .NET
            bool isJava = "com.itextpdf".Equals(NamespaceConstant.ITEXT);
            String expected = isJava ? "a%3F" : "a%EF%BF%BD";
            NUnit.Framework.Assert.AreEqual(expected, UriEncodeUtil.Encode("a\uD83C"));
        }

        [NUnit.Framework.Test]
        public virtual void LoneLowSurrogateDoesNotThrowTest() {
            // Malformed UTF-16 is replaced with '?' (%3F) in Java and with U+FFFD (%EF%BF%BD) in .NET
            bool isJava = "com.itextpdf".Equals(NamespaceConstant.ITEXT);
            String expected = isJava ? "a%3F" : "a%EF%BF%BD";
            NUnit.Framework.Assert.AreEqual(expected, UriEncodeUtil.Encode("a\uDF10"));
        }

        [NUnit.Framework.Test]
        public virtual void CustomEncodingTest() {
            NUnit.Framework.Assert.AreEqual("caf%E9.png", UriEncodeUtil.Encode("caf\u00e9.png", "ISO-8859-1"));
        }

        [NUnit.Framework.Test]
        public virtual void NullEncodingThrowsTest() {
            NUnit.Framework.Assert.Catch<StyledXMLParserException>(() => UriEncodeUtil.Encode("a b", null));
        }
    }
}
