/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.IO;
using System.Text;
using Org.Jsoup.Integration;
using Org.Jsoup.Internal;
using SharpenRuntime;

namespace Org.Jsoup.Parser {
    /// <summary>Test suite for character reader.</summary>
    /// <author>Jonathan Hedley, jonathan@hedley.net</author>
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
            NUnit.Framework.Assert.Catch<SharpenRuntime.JavaUncheckedIOException>(() => r.Unconsume());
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
            NUnit.Framework.Assert.Catch<SharpenRuntime.JavaUncheckedIOException>(() => r.RewindToMark());
        }

        [NUnit.Framework.Test]
        public virtual void ConsumeToEnd() {
            String @in = "one two three";
            CharacterReader r = new CharacterReader(@in);
            String toEnd = r.ConsumeToEnd();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(@in, toEnd, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.IsTrue(r.IsEmpty());
        }

        [NUnit.Framework.Test]
        public virtual void NextIndexOfChar() {
            String @in = "blah blah";
            CharacterReader r = new CharacterReader(@in);
            NUnit.Framework.Assert.AreEqual(-1, r.NextIndexOf('x'));
            NUnit.Framework.Assert.AreEqual(3, r.NextIndexOf('h'));
            String pull = r.ConsumeTo('h');
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("bla", pull, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            r.Consume();
            NUnit.Framework.Assert.AreEqual(2, r.NextIndexOf('l'));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(" blah", r.ConsumeToEnd(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual(-1, r.NextIndexOf('x'));
        }

        [NUnit.Framework.Test]
        public virtual void NextIndexOfString() {
            String @in = "One Two something Two Three Four";
            CharacterReader r = new CharacterReader(@in);
            NUnit.Framework.Assert.AreEqual(-1, r.NextIndexOf("Foo"));
            NUnit.Framework.Assert.AreEqual(4, r.NextIndexOf("Two"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One Two ", r.ConsumeTo("something"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual(10, r.NextIndexOf("Two"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("something Two Three Four", r.ConsumeToEnd(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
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
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One ", r.ConsumeTo('T'), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", r.ConsumeTo('T'), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // on Two
            NUnit.Framework.Assert.AreEqual('T', r.Consume());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("wo ", r.ConsumeTo('T'), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual('T', r.Consume());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("hree", r.ConsumeTo('T'), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        // consume to end
        [NUnit.Framework.Test]
        public virtual void ConsumeToString() {
            CharacterReader r = new CharacterReader("One Two Two Four");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One ", r.ConsumeTo("Two"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual('T', r.Consume());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("wo ", r.ConsumeTo("Two"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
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
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("wo Four", builder.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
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
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One ", r.ConsumeToAny('&', ';'), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.IsTrue(r.Matches('&'));
            NUnit.Framework.Assert.IsTrue(r.Matches("&bar;"));
            NUnit.Framework.Assert.AreEqual('&', r.Consume());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("bar", r.ConsumeToAny('&', ';'), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual(';', r.Consume());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(" qux", r.ConsumeToAny('&', ';'), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ConsumeLetterSequenceInAscii() {
            CharacterReader r = new CharacterReader("Oneã &bar; qux");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One", r.ConsumeLetterSequence(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual('ã', r.Consume());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(" &", r.ConsumeTo("bar;"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("bar", r.ConsumeLetterSequence(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("; qux", r.ConsumeToEnd(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ConsumeLetterThenDigitSequence() {
            CharacterReader r = new CharacterReader("One12 Two &bar; qux");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One12", r.ConsumeLetterThenDigitSequence(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual(' ', r.Consume());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Two", r.ConsumeLetterThenDigitSequence(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(" &bar; qux", r.ConsumeToEnd(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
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
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("ne Two Three", r.ConsumeToEnd(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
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
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("ne Two Three", r.ConsumeToEnd(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.IsFalse(r.MatchesIgnoreCase("ne"));
        }

        [NUnit.Framework.Test]
        public virtual void MatchesAny() {
            char[] scan = new char[] { ' ', '\n', '\t' };
            CharacterReader r = new CharacterReader("One\nTwo\tThree");
            NUnit.Framework.Assert.IsFalse(r.MatchesAny(scan));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One", r.ConsumeToAny(scan), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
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
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Check", one, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Check", two, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Check", three, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("CHOKE", four, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertSame(one, two, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertSame(two, three, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertNotSame(three, four, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertNotSame(four, five, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(five, "A string that is longer than 16 chars", failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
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
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Two", two, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ConsumeToNonexistentEndWhenAtAnd() {
            CharacterReader r = new CharacterReader("<!");
            NUnit.Framework.Assert.IsTrue(r.MatchConsume("<!"));
            NUnit.Framework.Assert.IsTrue(r.IsEmpty());
            String after = r.ConsumeTo('>');
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", after, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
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
                SharpenRuntime.Testing.JavaAssertions.AssertEquals(note, pull, failure => new NUnit.Framework.AssertionException(failure.Message
                    , failure.InnerException));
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
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("1:13", noTrack.PosLineCol(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // get over the buffer
            while (!noTrack.Matches("[foo]")) {
                noTrack.ConsumeTo("[foo]");
            }
            NUnit.Framework.Assert.AreEqual(2090, noTrack.Pos());
            NUnit.Framework.Assert.AreEqual(1, noTrack.LineNumber());
            NUnit.Framework.Assert.AreEqual(noTrack.Pos() + 1, noTrack.ColumnNumber());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("1:2091", noTrack.PosLineCol(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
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
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<bar>", track.ConsumeTo('\n'), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual(2, track.LineNumber());
            NUnit.Framework.Assert.AreEqual(6, track.ColumnNumber());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("\n", track.ConsumeTo("<qux>"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual(12, track.Pos());
            NUnit.Framework.Assert.AreEqual(3, track.LineNumber());
            NUnit.Framework.Assert.AreEqual(1, track.ColumnNumber());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("3:1", track.PosLineCol(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<qux>", track.ConsumeTo('\n'), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("3:6", track.PosLineCol(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // get over the buffer
            while (!track.Matches("[foo]")) {
                track.ConsumeTo("[foo]");
            }
            NUnit.Framework.Assert.AreEqual(2090, track.Pos());
            NUnit.Framework.Assert.AreEqual(4, track.LineNumber());
            NUnit.Framework.Assert.AreEqual(2073, track.ColumnNumber());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("4:2073", track.PosLineCol(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            track.ConsumeTo('\n');
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("4:2078", track.PosLineCol(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            track.ConsumeTo("[bar]");
            NUnit.Framework.Assert.AreEqual(5, track.LineNumber());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("5:1", track.PosLineCol(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            track.ConsumeToEnd();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("5:6", track.PosLineCol(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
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
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("1:1", reader.PosLineCol(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            StringBuilder seen = new StringBuilder();
            while (!reader.IsEmpty()) {
                seen.Append(reader.Consume());
            }
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(content, seen.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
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
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("He'llo", r.ConsumeAttributeQuoted(false), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual('"', r.Consume());
        }

        [NUnit.Framework.Test]
        public virtual void ConsumeSingleQuotedAttributeConsumesThruDoubleQuote() {
            String html = "He\"llo' >";
            CharacterReader r = new CharacterReader(html);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("He\"llo", r.ConsumeAttributeQuoted(true), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual('\'', r.Consume());
        }

        [NUnit.Framework.Test]
        public virtual void ConsumeDoubleQuotedAttributeConsumesThruSingleQuoteToAmp() {
            String html = "He'llo &copy;\" >";
            CharacterReader r = new CharacterReader(html);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("He'llo ", r.ConsumeAttributeQuoted(false), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual('&', r.Consume());
        }

        [NUnit.Framework.Test]
        public virtual void ConsumeSingleQuotedAttributeConsumesThruDoubleQuoteToAmp() {
            String html = "He\"llo &copy;' >";
            CharacterReader r = new CharacterReader(html);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("He\"llo ", r.ConsumeAttributeQuoted(true), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual('&', r.Consume());
        }
    }
}
