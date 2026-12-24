/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.IO;
using System.Text;
using Org.Jsoup.Integration;
using Org.Jsoup.Internal;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Parser {
    /// <summary>Test suite for character reader.</summary>
    /// <author>Jonathan Hedley, jonathan@hedley.net</author>
    [NUnit.Framework.Category("UnitTest")]
    public class CharacterReaderTest {
        public const int maxBufferLen = CharacterReader.BufferSize;

        [NUnit.Framework.Test]
        public virtual void Consume() {
            CharacterReader r = new CharacterReader("one");
            NUnit.Framework.Assert.AreEqual(0, r.Pos());
            NUnit.Framework.Assert.AreEqual('o', r.Current());
            NUnit.Framework.Assert.AreEqual('o', r.Consume());
            NUnit.Framework.Assert.AreEqual(1, r.Pos());
            NUnit.Framework.Assert.AreEqual('n', r.Current());
            NUnit.Framework.Assert.AreEqual(1, r.Pos());
            NUnit.Framework.Assert.AreEqual('n', r.Consume());
            NUnit.Framework.Assert.AreEqual('e', r.Consume());
            NUnit.Framework.Assert.IsTrue(r.IsEmpty());
            NUnit.Framework.Assert.AreEqual(CharacterReader.EOF, r.Consume());
            NUnit.Framework.Assert.AreEqual(3, r.Pos());
            NUnit.Framework.Assert.IsTrue(r.IsEmpty());
            NUnit.Framework.Assert.AreEqual(CharacterReader.EOF, r.Consume());
            NUnit.Framework.Assert.AreEqual(3, r.Pos());
        }

        [NUnit.Framework.Test]
        public virtual void Unconsume() {
            CharacterReader r = new CharacterReader("one");
            NUnit.Framework.Assert.AreEqual('o', r.Consume());
            NUnit.Framework.Assert.AreEqual('n', r.Current());
            r.Unconsume();
            NUnit.Framework.Assert.AreEqual('o', r.Current());
            NUnit.Framework.Assert.AreEqual('o', r.Consume());
            NUnit.Framework.Assert.AreEqual('n', r.Consume());
            NUnit.Framework.Assert.AreEqual('e', r.Consume());
            NUnit.Framework.Assert.IsTrue(r.IsEmpty());
            r.Unconsume();
            NUnit.Framework.Assert.IsFalse(r.IsEmpty());
            NUnit.Framework.Assert.AreEqual('e', r.Current());
            NUnit.Framework.Assert.AreEqual('e', r.Consume());
            NUnit.Framework.Assert.IsTrue(r.IsEmpty());
            NUnit.Framework.Assert.AreEqual(CharacterReader.EOF, r.Consume());
            r.Unconsume();
            // read past, so have to eat again
            NUnit.Framework.Assert.IsTrue(r.IsEmpty());
            r.Unconsume();
            NUnit.Framework.Assert.IsFalse(r.IsEmpty());
            NUnit.Framework.Assert.AreEqual('e', r.Consume());
            NUnit.Framework.Assert.IsTrue(r.IsEmpty());
            NUnit.Framework.Assert.AreEqual(CharacterReader.EOF, r.Consume());
            NUnit.Framework.Assert.IsTrue(r.IsEmpty());
            // unconsume all remaining characters
            for (int i = 0; i < 4; i++) {
                r.Unconsume();
            }
            NUnit.Framework.Assert.Catch<iText.Sharpen.Runtime.JavaUncheckedIOException>(() => r.Unconsume());
        }

        [NUnit.Framework.Test]
        public virtual void Mark() {
            CharacterReader r = new CharacterReader("one");
            r.Consume();
            r.Mark();
            NUnit.Framework.Assert.AreEqual(1, r.Pos());
            NUnit.Framework.Assert.AreEqual('n', r.Consume());
            NUnit.Framework.Assert.AreEqual('e', r.Consume());
            NUnit.Framework.Assert.IsTrue(r.IsEmpty());
            r.RewindToMark();
            NUnit.Framework.Assert.AreEqual(1, r.Pos());
            NUnit.Framework.Assert.AreEqual('n', r.Consume());
            NUnit.Framework.Assert.IsFalse(r.IsEmpty());
            NUnit.Framework.Assert.AreEqual(2, r.Pos());
        }

        [NUnit.Framework.Test]
        public virtual void RewindToMark() {
            CharacterReader r = new CharacterReader("nothing");
            // marking should be invalid
            NUnit.Framework.Assert.Catch<iText.Sharpen.Runtime.JavaUncheckedIOException>(() => r.RewindToMark());
        }

        [NUnit.Framework.Test]
        public virtual void ConsumeToEnd() {
            String @in = "one two three";
            CharacterReader r = new CharacterReader(@in);
            String toEnd = r.ConsumeToEnd();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(@in, toEnd, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsTrue(r.IsEmpty());
        }

        [NUnit.Framework.Test]
        public virtual void NextIndexOfChar() {
            String @in = "blah blah";
            CharacterReader r = new CharacterReader(@in);
            NUnit.Framework.Assert.AreEqual(-1, r.NextIndexOf('x'));
            NUnit.Framework.Assert.AreEqual(3, r.NextIndexOf('h'));
            String pull = r.ConsumeTo('h');
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("bla", pull, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            r.Consume();
            NUnit.Framework.Assert.AreEqual(2, r.NextIndexOf('l'));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" blah", r.ConsumeToEnd(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(-1, r.NextIndexOf('x'));
        }

        [NUnit.Framework.Test]
        public virtual void NextIndexOfString() {
            String @in = "One Two something Two Three Four";
            CharacterReader r = new CharacterReader(@in);
            NUnit.Framework.Assert.AreEqual(-1, r.NextIndexOf("Foo"));
            NUnit.Framework.Assert.AreEqual(4, r.NextIndexOf("Two"));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One Two ", r.ConsumeTo("something"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(10, r.NextIndexOf("Two"));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("something Two Three Four", r.ConsumeToEnd(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(-1, r.NextIndexOf("Two"));
        }

        [NUnit.Framework.Test]
        public virtual void NextIndexOfUnmatched() {
            CharacterReader r = new CharacterReader("<[[one]]");
            NUnit.Framework.Assert.AreEqual(-1, r.NextIndexOf("]]>"));
        }

        [NUnit.Framework.Test]
        public virtual void ConsumeToChar() {
            CharacterReader r = new CharacterReader("One Two Three");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One ", r.ConsumeTo('T'), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", r.ConsumeTo('T'), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // on Two
            NUnit.Framework.Assert.AreEqual('T', r.Consume());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("wo ", r.ConsumeTo('T'), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual('T', r.Consume());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("hree", r.ConsumeTo('T'), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        // consume to end
        [NUnit.Framework.Test]
        public virtual void ConsumeToString() {
            CharacterReader r = new CharacterReader("One Two Two Four");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One ", r.ConsumeTo("Two"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual('T', r.Consume());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("wo ", r.ConsumeTo("Two"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual('T', r.Consume());
            // To handle strings straddling across buffers, consumeTo() may return the
            // data in multiple pieces near EOF.
            StringBuilder builder = new StringBuilder();
            String part;
            do {
                part = r.ConsumeTo("Qux");
                builder.Append(part);
            }
            while (!String.IsNullOrEmpty(part));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("wo Four", builder.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Advance() {
            CharacterReader r = new CharacterReader("One Two Three");
            NUnit.Framework.Assert.AreEqual('O', r.Consume());
            r.Advance();
            NUnit.Framework.Assert.AreEqual('e', r.Consume());
        }

        [NUnit.Framework.Test]
        public virtual void ConsumeToAny() {
            CharacterReader r = new CharacterReader("One &bar; qux");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One ", r.ConsumeToAny('&', ';'), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsTrue(r.Matches('&'));
            NUnit.Framework.Assert.IsTrue(r.Matches("&bar;"));
            NUnit.Framework.Assert.AreEqual('&', r.Consume());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("bar", r.ConsumeToAny('&', ';'), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(';', r.Consume());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" qux", r.ConsumeToAny('&', ';'), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ConsumeLetterSequenceInAscii() {
            CharacterReader r = new CharacterReader("Oneã &bar; qux");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", r.ConsumeLetterSequence(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual('ã', r.Consume());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" &", r.ConsumeTo("bar;"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("bar", r.ConsumeLetterSequence(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("; qux", r.ConsumeToEnd(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ConsumeLetterThenDigitSequence() {
            CharacterReader r = new CharacterReader("One12 Two &bar; qux");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One12", r.ConsumeLetterThenDigitSequence(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(' ', r.Consume());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", r.ConsumeLetterThenDigitSequence(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" &bar; qux", r.ConsumeToEnd(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void Matches() {
            CharacterReader r = new CharacterReader("One Two Three");
            NUnit.Framework.Assert.IsTrue(r.Matches('O'));
            NUnit.Framework.Assert.IsTrue(r.Matches("One Two Three"));
            NUnit.Framework.Assert.IsTrue(r.Matches("One"));
            NUnit.Framework.Assert.IsFalse(r.Matches("one"));
            NUnit.Framework.Assert.AreEqual('O', r.Consume());
            NUnit.Framework.Assert.IsFalse(r.Matches("One"));
            NUnit.Framework.Assert.IsTrue(r.Matches("ne Two Three"));
            NUnit.Framework.Assert.IsFalse(r.Matches("ne Two Three Four"));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("ne Two Three", r.ConsumeToEnd(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsFalse(r.Matches("ne"));
            NUnit.Framework.Assert.IsTrue(r.IsEmpty());
        }

        [NUnit.Framework.Test]
        public virtual void MatchesIgnoreCase() {
            CharacterReader r = new CharacterReader("One Two Three");
            NUnit.Framework.Assert.IsTrue(r.MatchesIgnoreCase("O"));
            NUnit.Framework.Assert.IsTrue(r.MatchesIgnoreCase("o"));
            NUnit.Framework.Assert.IsTrue(r.Matches('O'));
            NUnit.Framework.Assert.IsFalse(r.Matches('o'));
            NUnit.Framework.Assert.IsTrue(r.MatchesIgnoreCase("One Two Three"));
            NUnit.Framework.Assert.IsTrue(r.MatchesIgnoreCase("ONE two THREE"));
            NUnit.Framework.Assert.IsTrue(r.MatchesIgnoreCase("One"));
            NUnit.Framework.Assert.IsTrue(r.MatchesIgnoreCase("one"));
            NUnit.Framework.Assert.AreEqual('O', r.Consume());
            NUnit.Framework.Assert.IsFalse(r.MatchesIgnoreCase("One"));
            NUnit.Framework.Assert.IsTrue(r.MatchesIgnoreCase("NE Two Three"));
            NUnit.Framework.Assert.IsFalse(r.MatchesIgnoreCase("ne Two Three Four"));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("ne Two Three", r.ConsumeToEnd(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsFalse(r.MatchesIgnoreCase("ne"));
        }

        [NUnit.Framework.Test]
        public virtual void MatchesAny() {
            char[] scan = new char[] { ' ', '\n', '\t' };
            CharacterReader r = new CharacterReader("One\nTwo\tThree");
            NUnit.Framework.Assert.IsFalse(r.MatchesAny(scan));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", r.ConsumeToAny(scan), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsTrue(r.MatchesAny(scan));
            NUnit.Framework.Assert.AreEqual('\n', r.Consume());
            NUnit.Framework.Assert.IsFalse(r.MatchesAny(scan));
            // nothing to match
            r.ConsumeToEnd();
            NUnit.Framework.Assert.IsTrue(r.IsEmpty());
            NUnit.Framework.Assert.IsFalse(r.MatchesAny(scan));
        }

        [NUnit.Framework.Test]
        public virtual void MatchesDigit() {
            CharacterReader r = new CharacterReader("42");
            r.ConsumeToEnd();
            NUnit.Framework.Assert.IsTrue(r.IsEmpty());
            // nothing to match
            NUnit.Framework.Assert.IsFalse(r.MatchesDigit());
            r.Unconsume();
            NUnit.Framework.Assert.IsTrue(r.MatchesDigit());
        }

        [NUnit.Framework.Test]
        public virtual void CachesStrings() {
            CharacterReader r = new CharacterReader("Check\tCheck\tCheck\tCHOKE\tA string that is longer than 16 chars"
                );
            String one = r.ConsumeTo('\t');
            r.Consume();
            String two = r.ConsumeTo('\t');
            r.Consume();
            String three = r.ConsumeTo('\t');
            r.Consume();
            String four = r.ConsumeTo('\t');
            r.Consume();
            String five = r.ConsumeTo('\t');
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Check", one, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Check", two, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Check", three, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("CHOKE", four, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(one, two, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(two, three, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotSame(three, four, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotSame(four, five, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(five, "A string that is longer than 16 chars", _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void RangeEquals() {
            CharacterReader r = new CharacterReader("Check\tCheck\tCheck\tCHOKE");
            NUnit.Framework.Assert.IsTrue(r.RangeEquals(0, 5, "Check"));
            NUnit.Framework.Assert.IsFalse(r.RangeEquals(0, 5, "CHOKE"));
            NUnit.Framework.Assert.IsFalse(r.RangeEquals(0, 5, "Chec"));
            NUnit.Framework.Assert.IsTrue(r.RangeEquals(6, 5, "Check"));
            NUnit.Framework.Assert.IsFalse(r.RangeEquals(6, 5, "Chuck"));
            NUnit.Framework.Assert.IsTrue(r.RangeEquals(12, 5, "Check"));
            NUnit.Framework.Assert.IsFalse(r.RangeEquals(12, 5, "Cheeky"));
            NUnit.Framework.Assert.IsTrue(r.RangeEquals(18, 5, "CHOKE"));
            NUnit.Framework.Assert.IsFalse(r.RangeEquals(18, 5, "CHIKE"));
        }

        [NUnit.Framework.Test]
        public virtual void Empty() {
            CharacterReader r = new CharacterReader("One");
            NUnit.Framework.Assert.IsTrue(r.MatchConsume("One"));
            NUnit.Framework.Assert.IsTrue(r.IsEmpty());
            r = new CharacterReader("Two");
            String two = r.ConsumeToEnd();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", two, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ConsumeToNonexistentEndWhenAtAnd() {
            CharacterReader r = new CharacterReader("<!");
            NUnit.Framework.Assert.IsTrue(r.MatchConsume("<!"));
            NUnit.Framework.Assert.IsTrue(r.IsEmpty());
            String after = r.ConsumeTo('>');
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", after, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsTrue(r.IsEmpty());
        }

        [NUnit.Framework.Test]
        public virtual void NotEmptyAtBufferSplitPoint() {
            int len = CharacterReader.BufferSize * 12;
            StringBuilder builder = StringUtil.BorrowBuilder();
            while (builder.Length <= len) {
                builder.Append('!');
            }
            CharacterReader r = new CharacterReader(builder.ToString());
            StringUtil.ReleaseBuilder(builder);
            // consume through
            for (int pos = 0; pos < len; pos++) {
                NUnit.Framework.Assert.AreEqual(pos, r.Pos());
                NUnit.Framework.Assert.IsFalse(r.IsEmpty());
                NUnit.Framework.Assert.AreEqual('!', r.Consume());
                NUnit.Framework.Assert.AreEqual(pos + 1, r.Pos());
                NUnit.Framework.Assert.IsFalse(r.IsEmpty());
            }
            NUnit.Framework.Assert.AreEqual('!', r.Consume());
            NUnit.Framework.Assert.IsTrue(r.IsEmpty());
            NUnit.Framework.Assert.AreEqual(CharacterReader.EOF, r.Consume());
        }

        [NUnit.Framework.Test]
        public virtual void BufferUp() {
            String note = "HelloThere";
            // + ! = 11 chars
            int loopCount = 64;
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < loopCount; i++) {
                sb.Append(note);
                sb.Append("!");
            }
            String s = sb.ToString();
            JavaBufferedReader br = new JavaBufferedReader(new StringReader(s));
            CharacterReader r = new CharacterReader(br);
            for (int i = 0; i < loopCount; i++) {
                String pull = r.ConsumeTo('!');
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(note, pull, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
                NUnit.Framework.Assert.AreEqual('!', r.Current());
                r.Advance();
            }
            NUnit.Framework.Assert.IsTrue(r.IsEmpty());
        }

        [NUnit.Framework.Test]
        public virtual void CanEnableAndDisableLineNumberTracking() {
            CharacterReader reader = new CharacterReader("Hello!");
            NUnit.Framework.Assert.IsFalse(reader.IsTrackNewlines());
            reader.TrackNewlines(true);
            NUnit.Framework.Assert.IsTrue(reader.IsTrackNewlines());
            reader.TrackNewlines(false);
            NUnit.Framework.Assert.IsFalse(reader.IsTrackNewlines());
        }

        [NUnit.Framework.Test]
        public virtual void CanTrackNewlines() {
            StringBuilder builder = new StringBuilder();
            builder.Append("<foo>\n<bar>\n<qux>\n");
            while (builder.Length < maxBufferLen) {
                builder.Append("Lorem ipsum dolor sit amet, consectetur adipiscing elit.");
            }
            builder.Append("[foo]\n[bar]");
            String content = builder.ToString();
            CharacterReader noTrack = new CharacterReader(content);
            NUnit.Framework.Assert.IsFalse(noTrack.IsTrackNewlines());
            CharacterReader track = new CharacterReader(content);
            track.TrackNewlines(true);
            NUnit.Framework.Assert.IsTrue(track.IsTrackNewlines());
            // check that no tracking works as expected (pos is 0 indexed, line number stays at 1, col is pos+1)
            NUnit.Framework.Assert.AreEqual(0, noTrack.Pos());
            NUnit.Framework.Assert.AreEqual(1, noTrack.LineNumber());
            NUnit.Framework.Assert.AreEqual(1, noTrack.ColumnNumber());
            noTrack.ConsumeTo("<qux>");
            NUnit.Framework.Assert.AreEqual(12, noTrack.Pos());
            NUnit.Framework.Assert.AreEqual(1, noTrack.LineNumber());
            NUnit.Framework.Assert.AreEqual(13, noTrack.ColumnNumber());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1:13", noTrack.PosLineCol(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // get over the buffer
            while (!noTrack.Matches("[foo]")) {
                noTrack.ConsumeTo("[foo]");
            }
            NUnit.Framework.Assert.AreEqual(2090, noTrack.Pos());
            NUnit.Framework.Assert.AreEqual(1, noTrack.LineNumber());
            NUnit.Framework.Assert.AreEqual(noTrack.Pos() + 1, noTrack.ColumnNumber());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1:2091", noTrack.PosLineCol(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // and the line numbers: "<foo>\n<bar>\n<qux>\n"
            NUnit.Framework.Assert.AreEqual(0, track.Pos());
            NUnit.Framework.Assert.AreEqual(1, track.LineNumber());
            NUnit.Framework.Assert.AreEqual(1, track.ColumnNumber());
            track.ConsumeTo('\n');
            NUnit.Framework.Assert.AreEqual(1, track.LineNumber());
            NUnit.Framework.Assert.AreEqual(6, track.ColumnNumber());
            track.Consume();
            NUnit.Framework.Assert.AreEqual(2, track.LineNumber());
            NUnit.Framework.Assert.AreEqual(1, track.ColumnNumber());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<bar>", track.ConsumeTo('\n'), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(2, track.LineNumber());
            NUnit.Framework.Assert.AreEqual(6, track.ColumnNumber());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("\n", track.ConsumeTo("<qux>"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(12, track.Pos());
            NUnit.Framework.Assert.AreEqual(3, track.LineNumber());
            NUnit.Framework.Assert.AreEqual(1, track.ColumnNumber());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("3:1", track.PosLineCol(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("<qux>", track.ConsumeTo('\n'), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("3:6", track.PosLineCol(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // get over the buffer
            while (!track.Matches("[foo]")) {
                track.ConsumeTo("[foo]");
            }
            NUnit.Framework.Assert.AreEqual(2090, track.Pos());
            NUnit.Framework.Assert.AreEqual(4, track.LineNumber());
            NUnit.Framework.Assert.AreEqual(2073, track.ColumnNumber());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("4:2073", track.PosLineCol(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            track.ConsumeTo('\n');
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("4:2078", track.PosLineCol(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            track.ConsumeTo("[bar]");
            NUnit.Framework.Assert.AreEqual(5, track.LineNumber());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("5:1", track.PosLineCol(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            track.ConsumeToEnd();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("5:6", track.PosLineCol(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CountsColumnsOverBufferWhenNoNewlines() {
            StringBuilder builder = new StringBuilder();
            while (builder.Length < maxBufferLen * 4) {
                builder.Append("Lorem ipsum dolor sit amet, consectetur adipiscing elit.");
            }
            String content = builder.ToString();
            CharacterReader reader = new CharacterReader(content);
            reader.TrackNewlines(true);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("1:1", reader.PosLineCol(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            StringBuilder seen = new StringBuilder();
            while (!reader.IsEmpty()) {
                seen.Append(reader.Consume());
            }
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(content, seen.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual(content.Length, reader.Pos());
            NUnit.Framework.Assert.AreEqual(reader.Pos() + 1, reader.ColumnNumber());
            NUnit.Framework.Assert.AreEqual(1, reader.LineNumber());
        }

        [NUnit.Framework.Test]
        public virtual void LinenumbersAgreeWithEditor() {
            String content = ParseTest.GetFileAsString(Org.Jsoup.Integration.ParseTest.GetFile("/htmltests/large.html"
                ));
            CharacterReader reader = new CharacterReader(content);
            reader.TrackNewlines(true);
            String scan = "<p>VESTIBULUM";
            // near the end of the file
            while (!reader.Matches(scan)) {
                reader.ConsumeTo(scan);
            }
            NUnit.Framework.Assert.AreEqual(280218, reader.Pos());
            NUnit.Framework.Assert.AreEqual(1002, reader.LineNumber());
            NUnit.Framework.Assert.AreEqual(1, reader.ColumnNumber());
            reader.ConsumeTo(' ');
            NUnit.Framework.Assert.AreEqual(1002, reader.LineNumber());
            NUnit.Framework.Assert.AreEqual(14, reader.ColumnNumber());
        }

        [NUnit.Framework.Test]
        public virtual void ConsumeDoubleQuotedAttributeConsumesThruSingleQuote() {
            String html = "He'llo\" >";
            CharacterReader r = new CharacterReader(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("He'llo", r.ConsumeAttributeQuoted(false), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual('"', r.Consume());
        }

        [NUnit.Framework.Test]
        public virtual void ConsumeSingleQuotedAttributeConsumesThruDoubleQuote() {
            String html = "He\"llo' >";
            CharacterReader r = new CharacterReader(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("He\"llo", r.ConsumeAttributeQuoted(true), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual('\'', r.Consume());
        }

        [NUnit.Framework.Test]
        public virtual void ConsumeDoubleQuotedAttributeConsumesThruSingleQuoteToAmp() {
            String html = "He'llo &copy;\" >";
            CharacterReader r = new CharacterReader(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("He'llo ", r.ConsumeAttributeQuoted(false), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual('&', r.Consume());
        }

        [NUnit.Framework.Test]
        public virtual void ConsumeSingleQuotedAttributeConsumesThruDoubleQuoteToAmp() {
            String html = "He\"llo &copy;' >";
            CharacterReader r = new CharacterReader(html);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("He\"llo ", r.ConsumeAttributeQuoted(true), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.AreEqual('&', r.Consume());
        }
    }
}
