/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.IO;
using System.Text;
using Org.Jsoup.Internal;
using Org.Jsoup.Nodes;
using Org.Jsoup.Select;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Helper {
    /// <summary>Internal static utilities for handling data.</summary>
    public sealed class DataUtil {
        private static readonly System.Text.RegularExpressions.Regex charsetPattern = iText.Sharpen.Runtime.Regex.StringUtil.RegexCompile
            ("(?i)\\bcharset=\\s*(?:[\"'])?([^\\s,;\"']*)");

        public static readonly Encoding UTF_8 = iText.Sharpen.Runtime.JavaCharsets.ForName("UTF-8");

//\cond DO_NOT_DOCUMENT
        // Don't use StandardCharsets, as those only appear in Android API 19, and we target 10.
        internal static readonly String defaultCharsetName = iText.Sharpen.Runtime.JavaCharsets.Name(UTF_8);
//\endcond

        // used if not found in header or meta charset
        private const int firstReadBufferSize = 1024 * 5;

        private static readonly char[] mimeBoundaryChars = "-_1234567890abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"
            .ToCharArray();

//\cond DO_NOT_DOCUMENT
        internal const int boundaryLength = 32;
//\endcond

        private DataUtil() {
        }

        /// <summary>Loads and parses a file to a Document, with the HtmlParser.</summary>
        /// <remarks>
        /// Loads and parses a file to a Document, with the HtmlParser. Files that are compressed with gzip (and end in
        /// <c>.gz</c>
        /// or
        /// <c>.z</c>
        /// )
        /// are supported in addition to uncompressed files.
        /// </remarks>
        /// <param name="file">file to load</param>
        /// <param name="charsetName">
        /// (optional) character set of input; specify
        /// <see langword="null"/>
        /// to attempt to autodetect. A BOM in
        /// the file will always override this setting.
        /// </param>
        /// <param name="baseUri">base URI of document, to resolve relative links against</param>
        /// <returns>Document</returns>
        public static Document Load(FileInfo file, String charsetName, String baseUri) {
            return Load(file.FullName, charsetName, baseUri);
        }

        /// <summary>Loads and parses a file to a Document.</summary>
        /// <remarks>
        /// Loads and parses a file to a Document. Files that are compressed with gzip (and end in
        /// <c>.gz</c>
        /// or
        /// <c>.z</c>
        /// )
        /// are supported in addition to uncompressed files.
        /// </remarks>
        /// <param name="file">file to load</param>
        /// <param name="charsetName">
        /// (optional) character set of input; specify
        /// <see langword="null"/>
        /// to attempt to autodetect. A BOM in
        /// the file will always override this setting.
        /// </param>
        /// <param name="baseUri">base URI of document, to resolve relative links against</param>
        /// <param name="parser">
        /// alternate
        /// <see cref="Org.Jsoup.Parser.Parser.XmlParser()">parser</see>
        /// to use.
        /// </param>
        /// <returns>Document</returns>
        /// <since>1.14.2</since>
        public static Document Load(FileInfo file, String charsetName, String baseUri, Org.Jsoup.Parser.Parser parser
            ) {
            return Load(file.FullName, charsetName, baseUri, parser);
        }

        /// <summary>Loads and parses a file to a Document, with the HtmlParser.</summary>
        /// <remarks>
        /// Loads and parses a file to a Document, with the HtmlParser. Files that are compressed with gzip (and end in
        /// <c>.gz</c>
        /// or
        /// <c>.z</c>
        /// )
        /// are supported in addition to uncompressed files.
        /// </remarks>
        /// <param name="path">file to load</param>
        /// <param name="charsetName">
        /// (optional) character set of input; specify
        /// <see langword="null"/>
        /// to attempt to autodetect. A BOM in
        /// the file will always override this setting.
        /// </param>
        /// <param name="baseUri">base URI of document, to resolve relative links against</param>
        /// <returns>Document</returns>
        public static Document Load(String path, String charsetName, String baseUri) {
            return Load(path, charsetName, baseUri, Org.Jsoup.Parser.Parser.HtmlParser());
        }

        /// <summary>Loads and parses a file to a Document.</summary>
        /// <remarks>
        /// Loads and parses a file to a Document. Files that are compressed with gzip (and end in
        /// <c>.gz</c>
        /// or
        /// <c>.z</c>
        /// )
        /// are supported in addition to uncompressed files.
        /// </remarks>
        /// <param name="path">file to load</param>
        /// <param name="charsetName">
        /// (optional) character set of input; specify
        /// <see langword="null"/>
        /// to attempt to autodetect. A BOM in
        /// the file will always override this setting.
        /// </param>
        /// <param name="baseUri">base URI of document, to resolve relative links against</param>
        /// <param name="parser">
        /// alternate
        /// <see cref="Org.Jsoup.Parser.Parser.XmlParser()">parser</see>
        /// to use.
        /// </param>
        /// <returns>Document</returns>
        /// <since>1.17.2</since>
        public static Document Load(String path, String charsetName, String baseUri, Org.Jsoup.Parser.Parser parser
            ) {
            return ParseInputStream((ControllableInputStream)OpenStream(path), charsetName, baseUri, parser);
        }

        /// <summary>Open an input stream from a file; if it's a gzip file, returns a GZIPInputStream to unzip it.</summary>
        private static ControllableInputStream OpenStream(String path) {
            Stream byteChannel = iText.Sharpen.Runtime.JavaFiles.NewByteChannel(path);
            Stream stream = byteChannel;
            String name = Normalizer.LowerCase(iText.Sharpen.Runtime.JavaPath.GetFileName(path).ToString());
            if (name.EndsWith(".gz", System.StringComparison.Ordinal) || name.EndsWith(".z", System.StringComparison.Ordinal
                )) {
                try {
                    bool zipped = (stream.ReadByte() == 0x1f && stream.ReadByte() == 0x8b);
                    // gzip magic bytes
                    iText.Sharpen.Runtime.JavaIO.Position(byteChannel, 0);
                    // reset to start of file
                    if (zipped) {
                        stream = new JavaGZipInputStream(stream);
                    }
                }
                catch (IOException e) {
                    stream.Dispose();
                    // error during our first read; close the stream and cascade close byteChannel
                    throw;
                }
            }
            return ControllableInputStream.Wrap((Stream)stream, 0);
        }

        /// <summary>Parses a Document from an input steam.</summary>
        /// <param name="in">input stream to parse. The stream will be closed after reading.</param>
        /// <param name="charsetName">character set of input (optional)</param>
        /// <param name="baseUri">base URI of document, to resolve relative links against</param>
        /// <returns>Document</returns>
        public static Document Load(Stream @in, String charsetName, String baseUri) {
            return ParseInputStream((ControllableInputStream)ControllableInputStream.Wrap((Stream)@in, 0), charsetName
                , baseUri, Org.Jsoup.Parser.Parser.HtmlParser());
        }

        /// <summary>Parses a Document from an input steam, using the provided Parser.</summary>
        /// <param name="in">input stream to parse. The stream will be closed after reading.</param>
        /// <param name="charsetName">character set of input (optional)</param>
        /// <param name="baseUri">base URI of document, to resolve relative links against</param>
        /// <param name="parser">
        /// alternate
        /// <see cref="Org.Jsoup.Parser.Parser.XmlParser()">parser</see>
        /// to use.
        /// </param>
        /// <returns>Document</returns>
        public static Document Load(Stream @in, String charsetName, String baseUri, Org.Jsoup.Parser.Parser parser
            ) {
            return ParseInputStream((ControllableInputStream)ControllableInputStream.Wrap((Stream)@in, 0), charsetName
                , baseUri, parser);
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Writes the input stream to the output stream.</summary>
        /// <remarks>Writes the input stream to the output stream. Doesn't close them.</remarks>
        /// <param name="in">input stream to read from</param>
        /// <param name="out">output stream to write to</param>
        internal static void CrossStreams(Stream @in, Stream @out) {
            byte[] buffer = new byte[SharedConstants.DefaultBufferSize];
            int len;
            while ((len = iText.Sharpen.Runtime.JavaIO.Read(@in, buffer)) != -1) {
                @out.Write(buffer, 0, len);
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>A struct to return a detected charset, and a document (if fully read).</summary>
        internal class CharsetDoc {
//\cond DO_NOT_DOCUMENT
            internal Encoding charset;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal Stream input;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal Document doc;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal CharsetDoc(Encoding charset, Document doc, Stream input) {
                this.charset = charset;
                this.input = input;
                this.doc = doc;
            }
//\endcond
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static Document ParseInputStream(ControllableInputStream input, String charsetName, String baseUri
            , Org.Jsoup.Parser.Parser parser) {
            if (input == null) {
                return new Document(baseUri);
            }
            // empty body
            Document doc;
            DataUtil.CharsetDoc charsetDoc = null;
            try {
                charsetDoc = DetectCharset((ControllableInputStream)input, charsetName, baseUri, parser);
                doc = ParseInputStream(charsetDoc, baseUri, parser);
            }
            finally {
                if (charsetDoc != null) {
                    charsetDoc.input.Dispose();
                }
            }
            return doc;
        }
//\endcond

        private static readonly Evaluator metaCharset = Selector.EvaluatorOf("meta[http-equiv=content-type], meta[charset]"
            );

//\cond DO_NOT_DOCUMENT
        /// <summary>Detects charset for a regular parse, and may reuse a fully sniffed document.</summary>
        internal static DataUtil.CharsetDoc DetectCharset(ControllableInputStream input, String charsetName, String
             baseUri, Org.Jsoup.Parser.Parser parser) {
            return DetectCharset(input, charsetName, baseUri, parser, true);
        }
//\endcond

        /// <summary>Shared charset detection worker; regular parse can reuse a fully sniffed doc, stream parse cannot.
        ///     </summary>
        private static DataUtil.CharsetDoc DetectCharset(ControllableInputStream input, String charsetName, String
             baseUri, Org.Jsoup.Parser.Parser parser, bool reuseDocIfFullyRead) {
            Document doc = null;
            // read the start of the stream and look for a BOM or meta charset:
            // look for BOM - overrides any other header or input
            String bomCharset = DetectCharsetFromBom(input);
            // resets / consumes appropriately
            if (bomCharset != null) {
                charsetName = (String)bomCharset;
            }
            if (charsetName == null) {
                // read ahead and determine from meta. safe first parse as UTF-8
                int origMax = input.Max();
                input.Max(firstReadBufferSize);
                input.ResetFullyRead();
                // clear any pre-read (e.g., BOM) state before capped sniff
                input.Mark(firstReadBufferSize);
                input.AllowClose(false);
                // ignores closes during parse, in case we need to rewind
                try {
                    using (TextReader reader = new StreamReader(input, UTF_8)) {
                        // input is currently capped to firstReadBufferSize
                        doc = parser.ParseInput(reader, baseUri);
                        input.Reset();
                        input.Max(origMax);
                    }
                }
                catch (iText.Sharpen.Runtime.JavaUncheckedIOException e) {
                    // reset for a full read if required
                    throw e.InnerException;
                }
                finally {
                    input.AllowClose(true);
                }
                // look for <meta http-equiv="Content-Type" content="text/html;charset=gb2312"> or HTML5 <meta charset="gb2312">
                Elements metaElements = doc.Select(metaCharset);
                String foundCharset = null;
                // if not found, will keep utf-8 as best attempt
                foreach (Element meta in metaElements) {
                    if (meta.HasAttr("http-equiv")) {
                        foundCharset = (String)GetCharsetFromContentType((String)meta.Attr("content"));
                    }
                    if (foundCharset == null && meta.HasAttr("charset")) {
                        foundCharset = meta.Attr("charset");
                    }
                    if (foundCharset != null) {
                        break;
                    }
                }
                // look for <?xml encoding='ISO-8859-1'?>
                if (foundCharset == null && doc.ChildNodeSize() > 0) {
                    Node first = doc.ChildNode(0);
                    XmlDeclaration decl = null;
                    if (first is XmlDeclaration) {
                        decl = (XmlDeclaration)first;
                    }
                    else {
                        if (first is Comment) {
                            Comment comment = (Comment)first;
                            if (comment.IsXmlDeclaration()) {
                                decl = (XmlDeclaration)comment.AsXmlDeclaration();
                            }
                        }
                    }
                    if (decl != null && iText.Sharpen.Runtime.JavaString.EqualsIgnoreCase(decl.Name(), "xml")) {
                        foundCharset = decl.Attr("encoding");
                    }
                }
                foundCharset = (String)ValidateCharset((String)foundCharset);
                if (foundCharset != null && !iText.Sharpen.Runtime.JavaString.EqualsIgnoreCase(foundCharset, defaultCharsetName
                    )) {
                    // need to re-decode. (case-insensitive check here to match how validate works)
                    foundCharset = iText.Sharpen.Runtime.JavaString.ReplaceAll(iText.Sharpen.Runtime.JavaString.Trim(foundCharset
                        ), "[\"']", "");
                    charsetName = (String)foundCharset;
                    doc = null;
                }
                else {
                    if (reuseDocIfFullyRead && input.BaseReadFully()) {
                        // keep the current parse if the caller can use a fully read doc
                        input.Close();
                    }
                    else {
                        // the parser tried to close it
                        doc = null;
                    }
                }
            }
            else {
                // specified by content type header (or by user on file load)
                Validate.NotEmpty(charsetName, "Must set charset arg to character set of file to parse. Set to null to attempt to detect from HTML"
                    );
            }
            // finally: prepare the return struct
            if (charsetName == null) {
                charsetName = (String)defaultCharsetName;
            }
            Encoding charset = charsetName.Equals(defaultCharsetName) ? UTF_8 : iText.Sharpen.Runtime.JavaCharsets.ForName
                (charsetName);
            return new DataUtil.CharsetDoc(charset, doc, input);
        }

//\cond DO_NOT_DOCUMENT
        internal static Document ParseInputStream(DataUtil.CharsetDoc charsetDoc, String baseUri, Org.Jsoup.Parser.Parser
             parser) {
            // if doc != null it was fully parsed during charset detection; so just return that
            if (charsetDoc.doc != null) {
                return charsetDoc.doc;
            }
            Stream input = charsetDoc.input;
            Validate.NotNull(input);
            Document doc;
            Encoding charset = charsetDoc.charset;
            using (TextReader reader = new StreamReader(input, charset)) {
                try {
                    doc = parser.ParseInput(reader, baseUri);
                }
                catch (iText.Sharpen.Runtime.JavaUncheckedIOException e) {
                    // io exception when parsing (not seen before because reading the stream as we go)
                    throw e.InnerException;
                }
                doc.GetOutputSettings().Charset(charset);
                if (!iText.Sharpen.Runtime.JavaCharsets.CanEncode(charset)) {
                    // some charsets can read but not encode; switch to an encodable charset and update the meta el
                    doc.Charset(UTF_8);
                }
            }
            return doc;
        }
//\endcond

        /// <summary>Read the input stream into a byte buffer.</summary>
        /// <remarks>
        /// Read the input stream into a byte buffer. To deal with slow input streams, you may interrupt the thread this
        /// method is executing on. The data read until being interrupted will be available.
        /// </remarks>
        /// <param name="inStream">the input stream to read from</param>
        /// <param name="maxSize">the maximum size in bytes to read from the stream. Set to 0 to be unlimited.</param>
        /// <returns>the filled byte buffer</returns>
        public static JavaByteBuffer ReadToByteBuffer(Stream inStream, int maxSize) {
            return ControllableInputStream.ReadToByteBuffer(inStream, maxSize);
        }

//\cond DO_NOT_DOCUMENT
        internal static JavaByteBuffer EmptyByteBuffer() {
            return JavaByteBuffer.Allocate(0);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Parse out a charset from a content type header.</summary>
        /// <remarks>
        /// Parse out a charset from a content type header. If the charset is not supported, returns null (so the default
        /// will kick in.)
        /// </remarks>
        /// <param name="contentType">e.g. "text/html; charset=EUC-JP"</param>
        /// <returns>"EUC-JP", or null if not found. Charset is trimmed and uppercased.</returns>
        internal static String GetCharsetFromContentType(String contentType) {
            if (contentType == null) {
                return null;
            }
            iText.Sharpen.Runtime.Regex.Matcher m = iText.Sharpen.Runtime.Regex.Matcher.Match(charsetPattern, contentType
                );
            if (m.Find()) {
                String charset = iText.Sharpen.Runtime.JavaString.Trim(m.Group(1));
                charset = charset.Replace("charset=", "");
                return ValidateCharset((String)charset);
            }
            return null;
        }
//\endcond

        private static String ValidateCharset(String cs) {
            if (cs == null || cs.Length == 0) {
                return null;
            }
            cs = (String)iText.Sharpen.Runtime.JavaString.ReplaceAll(iText.Sharpen.Runtime.JavaString.Trim(cs), "[\"']"
                , "");
            try {
                if (iText.Sharpen.Runtime.JavaCharsets.IsSupported(cs)) {
                    return cs;
                }
                cs = (String)iText.Sharpen.Runtime.JavaString.ToUpperCase(cs, System.Globalization.CultureInfo.InvariantCulture
                    );
                if (iText.Sharpen.Runtime.JavaCharsets.IsSupported(cs)) {
                    return cs;
                }
            }
            catch (ArgumentException) {
            }
            // if all this charset matching fails.... we just take the default
            return null;
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Creates a random string, suitable for use as a mime boundary</summary>
        internal static String MimeBoundary() {
            StringBuilder mime = StringUtil.BorrowBuilder();
            Random rand = new Random();
            for (int i = 0; i < boundaryLength; i++) {
                mime.Append(mimeBoundaryChars[rand.Next(mimeBoundaryChars.Length)]);
            }
            return StringUtil.ReleaseBuilder(mime);
        }
//\endcond

        private static String DetectCharsetFromBom(ControllableInputStream input) {
            byte[] bom = new byte[4];
            input.Mark(bom.Length);
            //noinspection ResultOfMethodCallIgnored
            iText.Sharpen.Runtime.JavaIO.Read(input, bom, 0, 4);
            input.Reset();
            // 16 and 32 decoders consume the BOM to determine be/le; utf-8 should be consumed here
            if (bom[0] == 0x00 && bom[1] == 0x00 && bom[2] == (byte)0xFE && bom[3] == (byte)0xFF || 
                        // BE
                        bom[0] == (byte)0xFF && bom[1] == (byte)0xFE && bom[2] == 0x00 && bom[3] == 0x00) {
                // LE
                return "UTF-32";
            }
            else {
                // and I hope it's on your system
                if (bom[0] == (byte)0xFE && bom[1] == (byte)0xFF || 
                                // BE
                                bom[0] == (byte)0xFF && bom[1] == (byte)0xFE) {
                    return "UTF-16";
                }
                else {
                    // in all Javas
                    if (bom[0] == (byte)0xEF && bom[1] == (byte)0xBB && bom[2] == (byte)0xBF) {
                        iText.Sharpen.Runtime.JavaIO.Read(input, bom, 0, 3);
                        // consume the UTF-8 BOM
                        return "UTF-8";
                    }
                }
            }
            // in all Javas
            return null;
        }
    }
}
