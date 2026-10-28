/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.IO;
using System.Text;
using Org.Jsoup.Integration;
using Org.Jsoup.Internal;
using Org.Jsoup.Nodes;
using SharpenRuntime;

namespace Org.Jsoup.Helper {
    public class DataUtilTest {
        [NUnit.Framework.Test]
        public virtual void TestCharset() {
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("utf-8", DataUtil.GetCharsetFromContentType((String)"text/html;charset=utf-8 "
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("UTF-8", DataUtil.GetCharsetFromContentType((String)"text/html; charset=UTF-8"
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("ISO-8859-1", DataUtil.GetCharsetFromContentType((String
                )"text/html; charset=ISO-8859-1"), failure => new NUnit.Framework.AssertionException(failure.Message, 
                failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertNull(DataUtil.GetCharsetFromContentType((String)"text/html"), 
                failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertNull(DataUtil.GetCharsetFromContentType(null), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertNull(DataUtil.GetCharsetFromContentType((String)"text/html;charset=Unknown"
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestQuotedCharset() {
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("utf-8", DataUtil.GetCharsetFromContentType((String)"text/html; charset=\"utf-8\""
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("UTF-8", DataUtil.GetCharsetFromContentType((String)"text/html;charset=\"UTF-8\""
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("ISO-8859-1", DataUtil.GetCharsetFromContentType((String
                )"text/html; charset=\"ISO-8859-1\""), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertNull(DataUtil.GetCharsetFromContentType((String)"text/html; charset=\"Unsupported\""
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("UTF-8", DataUtil.GetCharsetFromContentType((String)"text/html; charset='UTF-8'"
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        private ControllableInputStream Stream(String data) {
            return ControllableInputStream.Wrap(new MemoryStream(SharpenRuntime.JavaString.GetBytes(data, Encoding.UTF8
                )), 0);
        }

        private ControllableInputStream Stream(String data, String charset) {
            return ControllableInputStream.Wrap(new MemoryStream(SharpenRuntime.JavaString.GetBytes(data, SharpenRuntime.JavaCharsets.ForName
                (charset))), 0);
        }

        [NUnit.Framework.Test]
        public virtual void DiscardsSpuriousByteOrderMark() {
            String html = "\uFEFF<html><head><title>One</title></head><body>Two</body></html>";
            Document doc = DataUtil.ParseInputStream((ControllableInputStream)Stream(html), (String)"UTF-8", "http://foo.com/"
                , Org.Jsoup.Parser.Parser.HtmlParser());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One", doc.Head().Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void DiscardsSpuriousByteOrderMarkWhenNoCharsetSet() {
            String html = "\uFEFF<html><head><title>One</title></head><body>Two</body></html>";
            Document doc = DataUtil.ParseInputStream((ControllableInputStream)Stream(html), null, "http://foo.com/", Org.Jsoup.Parser.Parser
                .HtmlParser());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One", doc.Head().Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("UTF-8", SharpenRuntime.JavaCharsets.Name(doc.GetOutputSettings
                ().Charset()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void ShouldNotThrowExceptionOnEmptyCharset() {
            SharpenRuntime.Testing.JavaAssertions.AssertNull(DataUtil.GetCharsetFromContentType((String)"text/html; charset="
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertNull(DataUtil.GetCharsetFromContentType((String)"text/html; charset=;"
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ShouldSelectFirstCharsetOnWeirdMultileCharsetsInMetaTags() {
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("ISO-8859-1", DataUtil.GetCharsetFromContentType((String
                )"text/html; charset=ISO-8859-1, charset=1251"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ShouldCorrectCharsetForDuplicateCharsetString() {
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("iso-8859-1", DataUtil.GetCharsetFromContentType((String
                )"text/html; charset=charset=iso-8859-1"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ShouldReturnNullForIllegalCharsetNames() {
            SharpenRuntime.Testing.JavaAssertions.AssertNull(DataUtil.GetCharsetFromContentType((String)"text/html; charset=$HJKDF§$/("
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void GeneratesMimeBoundaries() {
            String m1 = DataUtil.MimeBoundary();
            String m2 = DataUtil.MimeBoundary();
            NUnit.Framework.Assert.AreEqual(DataUtil.boundaryLength, m1.Length);
            NUnit.Framework.Assert.AreEqual(DataUtil.boundaryLength, m2.Length);
            SharpenRuntime.Testing.JavaAssertions.AssertNotSame(m1, m2, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void WrongMetaCharsetFallback() {
            String html = "<html><head><meta charset=iso-8></head><body></body></html>";
            Document doc = DataUtil.ParseInputStream((ControllableInputStream)Stream(html), null, "http://example.com"
                , Org.Jsoup.Parser.Parser.HtmlParser());
            String expected = "<html>\n" + " <head>\n" + "  <meta charset=\"iso-8\">\n" + " </head>\n" + " <body></body>\n"
                 + "</html>";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(expected, doc.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SecondMetaElementWithContentTypeContainsCharsetParameter() {
            String html = "<html><head>" + "<meta http-equiv=\"Content-Type\" content=\"text/html\">" + "<meta http-equiv=\"Content-Type\" content=\"text/html; charset=euc-kr\">"
                 + "</head><body>한국어</body></html>";
            Document doc = DataUtil.ParseInputStream((ControllableInputStream)Stream(html, "euc-kr"), null, "http://example.com"
                , Org.Jsoup.Parser.Parser.HtmlParser());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("한국어", doc.Body().Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void FirstMetaElementWithCharsetShouldBeUsedForDecoding() {
            String html = "<html><head>" + "<meta http-equiv=\"Content-Type\" content=\"text/html; charset=iso-8859-1\">"
                 + "<meta http-equiv=\"Content-Type\" content=\"text/html; charset=koi8-u\">" + "</head><body>Übergrößenträger</body></html>";
            Document doc = DataUtil.ParseInputStream((ControllableInputStream)Stream(html, "iso-8859-1"), null, "http://example.com"
                , Org.Jsoup.Parser.Parser.HtmlParser());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Übergrößenträger", doc.Body().Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ParseSequenceInputStream() {
            // https://github.com/jhy/jsoup/pull/1671
            FileInfo @in = Org.Jsoup.Integration.ParseTest.GetFile("/htmltests/medium.html");
            String fileContent = SharpenRuntime.JavaString.FromBytes(File.ReadAllBytes(@in.FullName));
            int halfLength = fileContent.Length / 2;
            String firstPart = SharpenRuntime.JavaString.SubString(fileContent, 0, halfLength);
            String secondPart = SharpenRuntime.JavaString.SubString(fileContent, halfLength);
            JavaSequenceInputStream sequenceStream = new JavaSequenceInputStream(Stream(firstPart), Stream(secondPart)
                );
            ControllableInputStream stream = ControllableInputStream.Wrap(sequenceStream, 0);
            Document doc = DataUtil.ParseInputStream((ControllableInputStream)stream, null, "", Org.Jsoup.Parser.Parser
                .HtmlParser());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(fileContent, doc.OuterHtml(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SupportsBOMinFiles() {
            // test files from http://www.i18nl10n.com/korean/utftest/
            FileInfo @in = Org.Jsoup.Integration.ParseTest.GetFile("/bomtests/bom_utf16be.html");
            Document doc = Org.Jsoup.Jsoup.Parse(@in, null, "http://example.com");
            NUnit.Framework.Assert.IsTrue(doc.Title().Contains("UTF-16BE"));
            NUnit.Framework.Assert.IsTrue(doc.Text().Contains("가각갂갃간갅"));
            @in = Org.Jsoup.Integration.ParseTest.GetFile("/bomtests/bom_utf16le.html");
            doc = Org.Jsoup.Jsoup.Parse(@in, null, "http://example.com");
            NUnit.Framework.Assert.IsTrue(doc.Title().Contains("UTF-16LE"));
            NUnit.Framework.Assert.IsTrue(doc.Text().Contains("가각갂갃간갅"));
            @in = Org.Jsoup.Integration.ParseTest.GetFile("/bomtests/bom_utf32be.html");
            doc = Org.Jsoup.Jsoup.Parse(@in, null, "http://example.com");
            NUnit.Framework.Assert.IsTrue(doc.Title().Contains("UTF-32BE"));
            NUnit.Framework.Assert.IsTrue(doc.Text().Contains("가각갂갃간갅"));
            @in = Org.Jsoup.Integration.ParseTest.GetFile("/bomtests/bom_utf32le.html");
            doc = Org.Jsoup.Jsoup.Parse(@in, null, "http://example.com");
            NUnit.Framework.Assert.IsTrue(doc.Title().Contains("UTF-32LE"));
            NUnit.Framework.Assert.IsTrue(doc.Text().Contains("가각갂갃간갅"));
        }

        [NUnit.Framework.Test]
        public virtual void SupportsUTF8BOM() {
            FileInfo @in = Org.Jsoup.Integration.ParseTest.GetFile("/bomtests/bom_utf8.html");
            Document doc = Org.Jsoup.Jsoup.Parse(@in, null, "http://example.com");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("OK", doc.Head().Select("title").Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NoExtraNULLBytes() {
            byte[] b = SharpenRuntime.JavaString.GetBytes("<html><head><meta charset=\"UTF-8\"></head><body><div><u>ü</u>ü</div></body></html>"
                , Encoding.UTF8);
            Document doc = Org.Jsoup.Jsoup.Parse(new MemoryStream(b), null, "");
            NUnit.Framework.Assert.IsFalse(doc.OuterHtml().Contains("\u0000"));
        }

        [NUnit.Framework.Test]
        public virtual void SupportsZippedUTF8BOM() {
            FileInfo @in = Org.Jsoup.Integration.ParseTest.GetFile("/bomtests/bom_utf8.html.gz");
            Document doc = Org.Jsoup.Jsoup.Parse(@in, null, "http://example.com");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("OK", doc.Head().Select("title").Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("There is a UTF8 BOM at the top (before the XML decl). If not read correctly, will look like a non-joining space."
                , doc.Body().Text(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void SupportsXmlCharsetDeclaration() {
            String encoding = "iso-8859-1";
            System.IO.Stream soup = new MemoryStream(SharpenRuntime.JavaString.GetBytes(("<?xml version=\"1.0\" encoding=\"iso-8859-1\"?>"
                 + "<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Strict//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd\">"
                 + "<html xmlns=\"http://www.w3.org/1999/xhtml\" lang=\"en\" xml:lang=\"en\">Hellö Wörld!</html>"), SharpenRuntime.JavaCharsets.ForName
                (encoding)));
            Document doc = Org.Jsoup.Jsoup.Parse(soup, null, "");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hellö Wörld!", doc.Body().Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void LoadsGzipFile() {
            FileInfo @in = Org.Jsoup.Integration.ParseTest.GetFile("/htmltests/gzip.html.gz");
            Document doc = Org.Jsoup.Jsoup.Parse(@in, null);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Gzip test", doc.Title(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("This is a gzipped HTML file.", doc.SelectFirst("p").Text
                (), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void LoadsGzipPath() {
            String @in = Org.Jsoup.Integration.ParseTest.GetPath("/htmltests/gzip.html.gz");
            Document doc = Org.Jsoup.Jsoup.ParsePath(@in, null);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Gzip test", doc.Title(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("This is a gzipped HTML file.", doc.SelectFirst("p").Text
                (), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void LoadsZGzipFile() {
            // compressed on win, with z suffix
            FileInfo @in = Org.Jsoup.Integration.ParseTest.GetFile("/htmltests/gzip.html.z");
            Document doc = Org.Jsoup.Jsoup.Parse(@in, null);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Gzip test", doc.Title(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("This is a gzipped HTML file.", doc.SelectFirst("p").Text
                (), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void LoadsZGzipPath() {
            // compressed on win, with z suffix
            String @in = Org.Jsoup.Integration.ParseTest.GetPath("/htmltests/gzip.html.z");
            Document doc = Org.Jsoup.Jsoup.ParsePath(@in, null);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Gzip test", doc.Title(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("This is a gzipped HTML file.", doc.SelectFirst("p").Text
                (), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesFakeGzipFile() {
            FileInfo @in = Org.Jsoup.Integration.ParseTest.GetFile("/htmltests/fake-gzip.html.gz");
            Document doc = Org.Jsoup.Jsoup.Parse(@in, null);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("This is not gzipped", doc.Title(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("And should still be readable.", doc.SelectFirst("p").Text
                (), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesFakeGzipPath() {
            String @in = Org.Jsoup.Integration.ParseTest.GetPath("/htmltests/fake-gzip.html.gz");
            Document doc = Org.Jsoup.Jsoup.ParsePath(@in, null);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("This is not gzipped", doc.Title(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("And should still be readable.", doc.SelectFirst("p").Text
                (), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

//\cond DO_NOT_DOCUMENT
        // an input stream to give a range of output sizes, that changes on each read
        internal class VaryingReadInputStream : SharpenRuntime.JavaAbstractInputStream {
//\cond DO_NOT_DOCUMENT
            internal readonly Stream @in;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal int stride = 0;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal VaryingReadInputStream(Stream @in) {
                this.@in = @in;
            }
//\endcond

            public override int ReadByte() {
                return @in.ReadByte();
            }

            public override int Read(byte[] b) {
                return SharpenRuntime.JavaIO.Read(@in, b, 0, Math.Min(b.Length, ++stride));
            }

            public override int Read(byte[] b, int off, int len) {
                return SharpenRuntime.JavaIO.Read(@in, b, off, Math.Min(len, ++stride));
            }
        }
//\endcond

        [NUnit.Framework.Test]
        public virtual void HandlesChunkedInputStream() {
            FileInfo inputFile = Org.Jsoup.Integration.ParseTest.GetFile("/htmltests/large.html");
            String input = ParseTest.GetFileAsString(inputFile);
            DataUtilTest.VaryingReadInputStream stream = new DataUtilTest.VaryingReadInputStream(ParseTest.InputStreamFrom
                (input));
            Document expected = Org.Jsoup.Jsoup.Parse(input, "https://example.com");
            Document doc = Org.Jsoup.Jsoup.Parse(stream, null, "https://example.com");
            NUnit.Framework.Assert.IsTrue(doc.HasSameValue(expected));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesUnlimitedRead() {
            FileInfo inputFile = Org.Jsoup.Integration.ParseTest.GetFile("/htmltests/large.html");
            String input = ParseTest.GetFileAsString(inputFile);
            DataUtilTest.VaryingReadInputStream stream = new DataUtilTest.VaryingReadInputStream(ParseTest.InputStreamFrom
                (input));
            JavaByteBuffer byteBuffer = DataUtil.ReadToByteBuffer(stream, 0);
            String read = SharpenRuntime.JavaString.FromBytes(((byte[])byteBuffer.Array()), 0, byteBuffer.Limit(), Encoding
                .UTF8);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(input, read, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ControllableInputStreamAllowsNull() {
            ControllableInputStream @is = ControllableInputStream.Wrap(null, 0);
            NUnit.Framework.Assert.IsNotNull(@is);
            NUnit.Framework.Assert.IsTrue(@is.BaseReadFully());
            @is.Close();
        }

        [NUnit.Framework.Test]
        public virtual void ParseSurrogateAcrossBuffer() {
            Document doc = Org.Jsoup.Jsoup.ParsePath(Org.Jsoup.Integration.ParseTest.GetPath("/fuzztests/2353.html.gz"
                ));
            NUnit.Framework.Assert.IsTrue(doc.Html().Contains("Read-Fully!"));
        }

        [NUnit.Framework.Test]
        public virtual void CharsetSniffingCanReuseTruncatedPreParse() {
            // #2448: when available() reports buffered bytes after the first read, the sniffed pre-parse may be reused while capped, leading to truncation
            StringBuilder sb = new StringBuilder();
            sb.Append("<!doctype html><html><head><title>t</title></head><body><pre>");
            while (sb.Length < 6200) {
                sb.Append("0123456789 abcdefghijklmnopqrstuvwxyz\n");
            }
            sb.Append("</pre><main>list</main><hr></body></html>");
            String html = sb.ToString();
            byte[] bytes = SharpenRuntime.JavaString.GetBytes(html, Encoding.UTF8);
            ControllableInputStream @in = ControllableInputStream.Wrap(new DataUtilTest.BufferedOnceAvailableStream(bytes
                ), 0);
            DataUtil.CharsetDoc charsetDoc = DataUtil.DetectCharset(@in, null, "http://example.com/", Org.Jsoup.Parser.Parser
                .HtmlParser());
            Document doc = DataUtil.ParseInputStream(charsetDoc, "http://example.com/", Org.Jsoup.Parser.Parser.HtmlParser
                ());
            NUnit.Framework.Assert.IsNotNull(doc.SelectFirst("hr"), "hr should survive the sniff + full parse");
        }

//\cond DO_NOT_DOCUMENT
        // delivers all bytes in the first read, then signals available()>0 once to trigger a second read and baseReadFully=true
        internal sealed class BufferedOnceAvailableStream : SharpenRuntime.JavaAbstractInputStream {
            private readonly byte[] data;

            private int pos = 0;

            private bool extraSignal = true;

//\cond DO_NOT_DOCUMENT
            internal BufferedOnceAvailableStream(byte[] data) {
                this.data = data;
            }
//\endcond

            public override int Read(byte[] b, int off, int len) {
                if (pos >= data.Length) {
                    return -1;
                }
                int take = Math.Min(len, data.Length - pos);
                Array.Copy(data, pos, b, off, take);
                pos += take;
                return take;
            }

            public override int ReadByte() {
                return pos < data.Length ? (data[pos++] & 0xff) : -1;
            }

            public override int Available() {
                if (pos < data.Length) {
                    return data.Length - pos;
                }
                if (extraSignal) {
                    extraSignal = false;
                    return 1;
                }
                // nudge SimpleBufferedInput.fill() to try another read
                return 0;
            }
        }
//\endcond

        [NUnit.Framework.Test]
        public virtual void CharsetSniffingIgnoresAdvisoryAvailableIOException() {
            // https://github.com/jhy/jsoup/issues/2474
            // JDK 8's HttpURLConnection stream may throw from available() once the peer has closed the socket;
            // that advisory failure does not mean we can't still consume bytes already buffered or read to clean EOF.
            String html = "<!doctype html><html><head><title>One</title></head><body>Two</body></html>";
            byte[] bytes = SharpenRuntime.JavaString.GetBytes(html, Encoding.UTF8);
            Stream stream = new _JavaFilterInputStream_436(new MemoryStream(bytes));
            ControllableInputStream @in = ControllableInputStream.Wrap((Stream)stream, 0);
            Document doc = DataUtil.ParseInputStream((ControllableInputStream)@in, null, "http://example.com/", Org.Jsoup.Parser.Parser
                .HtmlParser());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("One", doc.Title(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Two", doc.Body().Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        private sealed class _JavaFilterInputStream_436 : JavaFilterInputStream {
            public _JavaFilterInputStream_436(Stream baseArg1)
                : base(baseArg1) {
            }

            public override int Available() {
                throw new IOException("Stream closed.");
            }
        }
    }
}
