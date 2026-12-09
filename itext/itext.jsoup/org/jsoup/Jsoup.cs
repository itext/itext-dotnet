/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.IO;
using Org.Jsoup.Helper;
using Org.Jsoup.Internal;
using Org.Jsoup.Nodes;
using Org.Jsoup.Safety;

namespace Org.Jsoup {
    /// <summary>The core public access point to the jsoup functionality.</summary>
    /// <author>Jonathan Hedley</author>
    public class Jsoup {
        private Jsoup() {
        }

        /// <summary>Parse HTML into a Document.</summary>
        /// <remarks>Parse HTML into a Document. The parser will make a sensible, balanced document tree out of any HTML.
        ///     </remarks>
        /// <param name="html">HTML to parse</param>
        /// <param name="baseUri">
        /// The URL where the HTML was retrieved from. Used to resolve relative URLs to absolute URLs, that occur
        /// before the HTML declares a
        /// <c>&lt;base href&gt;</c>
        /// tag.
        /// </param>
        /// <returns>sane HTML</returns>
        public static Document Parse(String html, String baseUri) {
            return Org.Jsoup.Parser.Parser.Parse(html, baseUri);
        }

        /// <summary>Parse HTML into a Document, using the provided Parser.</summary>
        /// <remarks>
        /// Parse HTML into a Document, using the provided Parser. You can provide an alternate parser, such as a simple XML
        /// (non-HTML) parser.
        /// </remarks>
        /// <param name="html">HTML to parse</param>
        /// <param name="baseUri">
        /// The URL where the HTML was retrieved from. Used to resolve relative URLs to absolute URLs, that occur
        /// before the HTML declares a
        /// <c>&lt;base href&gt;</c>
        /// tag.
        /// </param>
        /// <param name="parser">
        /// alternate
        /// <see cref="Org.Jsoup.Parser.Parser.XmlParser()">parser</see>
        /// to use.
        /// </param>
        /// <returns>sane HTML</returns>
        public static Document Parse(String html, String baseUri, Org.Jsoup.Parser.Parser parser) {
            return parser.ParseInput(html, baseUri);
        }

        /// <summary>Parse HTML into a Document, using the provided Parser.</summary>
        /// <remarks>
        /// Parse HTML into a Document, using the provided Parser. You can provide an alternate parser, such as a simple XML
        /// (non-HTML) parser.  As no base URI is specified, absolute URL resolution, if required, relies on the HTML including
        /// a
        /// <c>&lt;base href&gt;</c>
        /// tag.
        /// </remarks>
        /// <param name="html">
        /// HTML to parse
        /// before the HTML declares a
        /// <c>&lt;base href&gt;</c>
        /// tag.
        /// </param>
        /// <param name="parser">
        /// alternate
        /// <see cref="Org.Jsoup.Parser.Parser.XmlParser()">parser</see>
        /// to use.
        /// </param>
        /// <returns>sane HTML</returns>
        public static Document Parse(String html, Org.Jsoup.Parser.Parser parser) {
            return parser.ParseInput(html, "");
        }

        /// <summary>Parse HTML into a Document.</summary>
        /// <remarks>
        /// Parse HTML into a Document. As no base URI is specified, absolute URL resolution, if required, relies on the HTML
        /// including a
        /// <c>&lt;base href&gt;</c>
        /// tag.
        /// </remarks>
        /// <param name="html">HTML to parse</param>
        /// <returns>sane HTML</returns>
        /// <seealso cref="Parse(System.String, System.String)"/>
        public static Document Parse(String html) {
            return Org.Jsoup.Parser.Parser.Parse(html, "");
        }

        /// <summary>Parse the contents of a file as HTML.</summary>
        /// <param name="file">file to load HTML from. Supports gzipped files (ending in .z or .gz).</param>
        /// <param name="charsetName">
        /// (optional) character set of file contents. Set to
        /// <see langword="null"/>
        /// to determine from
        /// <c>http-equiv</c>
        /// meta tag, if
        /// present, or fall back to
        /// <c>UTF-8</c>
        /// (which is often safe to do).
        /// </param>
        /// <param name="baseUri">The URL where the HTML was retrieved from, to resolve relative links against.</param>
        /// <returns>sane HTML</returns>
        public static Document Parse(FileInfo file, String charsetName, String baseUri) {
            return DataUtil.Load(file, charsetName, baseUri);
        }

        /// <summary>Parse the contents of a file as HTML.</summary>
        /// <remarks>Parse the contents of a file as HTML. The location of the file is used as the base URI to qualify relative URLs.
        ///     </remarks>
        /// <param name="file">file to load HTML from. Supports gzipped files (ending in .z or .gz).</param>
        /// <param name="charsetName">
        /// (optional) character set of file contents. Set to
        /// <see langword="null"/>
        /// to determine from
        /// <c>http-equiv</c>
        /// meta tag, if
        /// present, or fall back to
        /// <c>UTF-8</c>
        /// (which is often safe to do).
        /// </param>
        /// <returns>sane HTML</returns>
        /// <seealso cref="Parse(System.IO.FileInfo, System.String, System.String)">parse(file, charset, baseUri)</seealso>
        public static Document Parse(FileInfo file, String charsetName) {
            return DataUtil.Load(file, charsetName, file.FullName);
        }

        /// <summary>Parse the contents of a file as HTML.</summary>
        /// <remarks>
        /// Parse the contents of a file as HTML. The location of the file is used as the base URI to qualify relative URLs.
        /// The charset used to read the file will be determined by the byte-order-mark (BOM), or a
        /// <c>&lt;meta charset&gt;</c>
        /// tag,
        /// or if neither is present, will be
        /// <c>UTF-8</c>.
        /// <para />This is the equivalent of calling
        /// <see cref="Parse(System.IO.FileInfo, System.String)">parse(file, null)</see>
        /// 
        /// </remarks>
        /// <param name="file">the file to load HTML from. Supports gzipped files (ending in .z or .gz).</param>
        /// <returns>sane HTML</returns>
        /// <seealso cref="Parse(System.IO.FileInfo, System.String, System.String)">parse(file, charset, baseUri)</seealso>
        /// <since>1.15.1</since>
        public static Document Parse(FileInfo file) {
            return DataUtil.Load(file, null, file.FullName);
        }

        /// <summary>Parse the contents of a file as HTML.</summary>
        /// <param name="file">file to load HTML from. Supports gzipped files (ending in .z or .gz).</param>
        /// <param name="charsetName">
        /// (optional) character set of file contents. Set to
        /// <see langword="null"/>
        /// to determine from
        /// <c>http-equiv</c>
        /// meta tag, if
        /// present, or fall back to
        /// <c>UTF-8</c>
        /// (which is often safe to do).
        /// </param>
        /// <param name="baseUri">The URL where the HTML was retrieved from, to resolve relative links against.</param>
        /// <param name="parser">
        /// alternate
        /// <see cref="Org.Jsoup.Parser.Parser.XmlParser()">parser</see>
        /// to use.
        /// </param>
        /// <returns>sane HTML</returns>
        /// <since>1.14.2</since>
        public static Document Parse(FileInfo file, String charsetName, String baseUri, Org.Jsoup.Parser.Parser parser
            ) {
            return DataUtil.Load(file, charsetName, baseUri, parser);
        }

        /// <summary>Parse the contents of a file as HTML.</summary>
        /// <param name="path">the file to load HTML from. Supports gzipped files (ending in .z or .gz).</param>
        /// <param name="charsetName">(optional) character set of file contents, null to detect it.</param>
        /// <param name="baseUri">The URL where the HTML was retrieved from, to resolve relative links against.</param>
        /// <returns>sane HTML</returns>
        public static Document ParsePath(String path, String charsetName, String baseUri) {
            return DataUtil.Load(path, charsetName, baseUri);
        }


        /// <summary>Parse the contents of a file as HTML.</summary>
        /// <param name="path">the file to load HTML from. Supports gzipped files (ending in .z or .gz).</param>
        /// <param name="charsetName">(optional) character set of file contents, null to detect it.</param>
        /// <returns>sane HTML</returns>
        public static Document ParsePath(String path, String charsetName) {
            return DataUtil.Load(path, charsetName, iText.Sharpen.Runtime.JavaPath.ToAbsolutePath(path).ToString());
        }


        /// <summary>Parse the contents of a file as HTML.</summary>
        /// <param name="path">the file to load HTML from. Supports gzipped files (ending in .z or .gz).</param>
        /// <returns>sane HTML</returns>
        public static Document ParsePath(String path) {
            return DataUtil.Load(path, null, iText.Sharpen.Runtime.JavaPath.ToAbsolutePath(path).ToString());
        }


        /// <summary>Parse the contents of a file as HTML.</summary>
        /// <param name="path">the file to load HTML from. Supports gzipped files (ending in .z or .gz).</param>
        /// <param name="charsetName">(optional) character set of file contents, null to detect it.</param>
        /// <param name="baseUri">The URL where the HTML was retrieved from, to resolve relative links against.</param>
        /// <param name="parser">alternate parser to use.</param>
        /// <returns>sane HTML</returns>
        public static Document ParsePath(String path, String charsetName, String baseUri, Org.Jsoup.Parser.Parser parser) {
            return DataUtil.Load(path, charsetName, baseUri, parser);
        }


        /// <summary>Read an input stream, and parse it to a Document.</summary>
        /// <param name="in">input stream to read. The stream will be closed after reading.</param>
        /// <param name="charsetName">
        /// (optional) character set of file contents. Set to
        /// <see langword="null"/>
        /// to determine from
        /// <c>http-equiv</c>
        /// meta tag, if
        /// present, or fall back to
        /// <c>UTF-8</c>
        /// (which is often safe to do).
        /// </param>
        /// <param name="baseUri">The URL where the HTML was retrieved from, to resolve relative links against.</param>
        /// <returns>sane HTML</returns>
        public static Document Parse(Stream @in, String charsetName, String baseUri) {
            return DataUtil.Load(@in, charsetName, baseUri);
        }

        /// <summary>Read an input stream, and parse it to a Document.</summary>
        /// <remarks>
        /// Read an input stream, and parse it to a Document. You can provide an alternate parser, such as a simple XML
        /// (non-HTML) parser.
        /// </remarks>
        /// <param name="in">input stream to read. Make sure to close it after parsing.</param>
        /// <param name="charsetName">
        /// (optional) character set of file contents. Set to
        /// <see langword="null"/>
        /// to determine from
        /// <c>http-equiv</c>
        /// meta tag, if
        /// present, or fall back to
        /// <c>UTF-8</c>
        /// (which is often safe to do).
        /// </param>
        /// <param name="baseUri">The URL where the HTML was retrieved from, to resolve relative links against.</param>
        /// <param name="parser">
        /// alternate
        /// <see cref="Org.Jsoup.Parser.Parser.XmlParser()">parser</see>
        /// to use.
        /// </param>
        /// <returns>sane HTML</returns>
        public static Document Parse(Stream @in, String charsetName, String baseUri, Org.Jsoup.Parser.Parser parser
            ) {
            return DataUtil.Load(@in, charsetName, baseUri, parser);
        }

        /// <summary>
        /// Parse a fragment of HTML, with the assumption that it forms the
        /// <c>body</c>
        /// of the HTML.
        /// </summary>
        /// <param name="bodyHtml">body HTML fragment</param>
        /// <param name="baseUri">URL to resolve relative URLs against.</param>
        /// <returns>sane HTML document</returns>
        /// <seealso cref="Org.Jsoup.Nodes.Document.Body()"/>
        public static Document ParseBodyFragment(String bodyHtml, String baseUri) {
            return Org.Jsoup.Parser.Parser.ParseBodyFragment(bodyHtml, baseUri);
        }

        /// <summary>
        /// Parse a fragment of HTML, with the assumption that it forms the
        /// <c>body</c>
        /// of the HTML.
        /// </summary>
        /// <param name="bodyHtml">body HTML fragment</param>
        /// <returns>sane HTML document</returns>
        /// <seealso cref="Org.Jsoup.Nodes.Document.Body()"/>
        public static Document ParseBodyFragment(String bodyHtml) {
            return Org.Jsoup.Parser.Parser.ParseBodyFragment(bodyHtml, "");
        }

        /// <summary>
        /// Get safe HTML from untrusted input HTML, by parsing input HTML and filtering it through an allow-list of safe
        /// tags and attributes.
        /// </summary>
        /// <param name="bodyHtml">input untrusted HTML (body fragment)</param>
        /// <param name="baseUri">URL to resolve relative URLs against</param>
        /// <param name="safelist">list of permitted HTML elements</param>
        /// <returns>safe HTML (body fragment)</returns>
        /// <seealso cref="Org.Jsoup.Safety.Cleaner.Clean(Org.Jsoup.Nodes.Document)"/>
        public static String Clean(String bodyHtml, String baseUri, Safelist safelist) {
            if (String.IsNullOrEmpty(baseUri) && safelist.PreserveRelativeLinks()) {
                baseUri = SharedConstants.DummyUri;
            }
            // set a placeholder URI to allow relative links to pass abs resolution for protocol tests; won't leak to output
            Document dirty = ParseBodyFragment(bodyHtml, baseUri);
            Cleaner cleaner = new Cleaner(safelist);
            Document clean = cleaner.Clean(dirty);
            return clean.Body().Html();
        }

        /// <summary>
        /// Get safe HTML from untrusted input HTML, by parsing input HTML and filtering it through a safe-list of permitted
        /// tags and attributes.
        /// </summary>
        /// <remarks>
        /// Get safe HTML from untrusted input HTML, by parsing input HTML and filtering it through a safe-list of permitted
        /// tags and attributes.
        /// <para />Note that as this method does not take a base href URL to resolve attributes with relative URLs against, those
        /// URLs will be removed, unless the input HTML contains a
        /// <c>&lt;base href&gt; tag</c>
        /// . If you wish to preserve those, use
        /// the
        /// <see>Jsoup#clean(String html, String baseHref, Safelist)</see>
        /// method instead, and enable
        /// <see cref="Org.Jsoup.Safety.Safelist.PreserveRelativeLinks(bool)"/>.
        /// <para />Note that the output of this method is still <b>HTML</b> even when using the TextNode only
        /// <see cref="Org.Jsoup.Safety.Safelist.None()"/>
        /// , and so any HTML entities in the output will be appropriately escaped.
        /// If you want plain text, not HTML, you should use a text method such as
        /// <see cref="Org.Jsoup.Nodes.Element.Text()"/>
        /// instead, after
        /// cleaning the document.
        /// <para />Example:
        /// <pre>
        /// <c>
        /// String sourceBodyHtml = "&lt;p&gt;5 is &amp;lt; 6.&lt;/p&gt;";
        /// String html = Jsoup.clean(sourceBodyHtml, Safelist.none());
        /// Cleaner cleaner = new Cleaner(Safelist.none());
        /// String text = cleaner.clean(Jsoup.parse(sourceBodyHtml)).text();
        /// // html is: 5 is &amp;lt; 6.
        /// // text is: 5 is &lt; 6.
        /// </c>
        /// </pre>
        /// </remarks>
        /// <param name="bodyHtml">input untrusted HTML (body fragment)</param>
        /// <param name="safelist">list of permitted HTML elements</param>
        /// <returns>safe HTML (body fragment)</returns>
        /// <seealso cref="Org.Jsoup.Safety.Cleaner.Clean(Org.Jsoup.Nodes.Document)"/>
        public static String Clean(String bodyHtml, Safelist safelist) {
            return Clean(bodyHtml, "", safelist);
        }

        /// <summary>
        /// Get safe HTML from untrusted input HTML, by parsing input HTML and filtering it through a safe-list of
        /// permitted tags and attributes.
        /// </summary>
        /// <remarks>
        /// Get safe HTML from untrusted input HTML, by parsing input HTML and filtering it through a safe-list of
        /// permitted tags and attributes.
        /// <para />The HTML is treated as a body fragment; it's expected the cleaned HTML will be used within the body of an
        /// existing document. If you want to clean full documents, use
        /// <see cref="Org.Jsoup.Safety.Cleaner.Clean(Org.Jsoup.Nodes.Document)"/>
        /// instead, and add
        /// structural tags (<c>html, head, body</c> etc) to the safelist.
        /// </remarks>
        /// <param name="bodyHtml">input untrusted HTML (body fragment)</param>
        /// <param name="baseUri">URL to resolve relative URLs against</param>
        /// <param name="safelist">list of permitted HTML elements</param>
        /// <param name="outputSettings">document output settings; use to control pretty-printing and entity escape modes
        ///     </param>
        /// <returns>safe HTML (body fragment)</returns>
        /// <seealso cref="Org.Jsoup.Safety.Cleaner.Clean(Org.Jsoup.Nodes.Document)"/>
        public static String Clean(String bodyHtml, String baseUri, Safelist safelist, Document.OutputSettings outputSettings
            ) {
            Document dirty = ParseBodyFragment(bodyHtml, baseUri);
            Cleaner cleaner = new Cleaner(safelist);
            Document clean = cleaner.Clean(dirty);
            clean.GetOutputSettings(outputSettings);
            return clean.Body().Html();
        }

        /// <summary>Test if the input body HTML has only tags and attributes allowed by the Safelist.</summary>
        /// <remarks>
        /// Test if the input body HTML has only tags and attributes allowed by the Safelist. Useful for form validation.
        /// <para />
        /// This method is intended to be used in a user interface as a validator for user input. Note that regardless of the
        /// output of this method, the input document <b>must always</b> be normalized using a method such as
        /// <see cref="Clean(System.String, System.String, Org.Jsoup.Safety.Safelist)"/>
        /// , and the result of that method used to store or serialize the document
        /// before later reuse such as presentation to end users. This ensures that enforced attributes are set correctly, and
        /// that any differences between how a given browser and how jsoup parses the input HTML are normalized.
        /// 
        /// <para />Example:
        /// <pre>
        /// <c>
        /// Safelist safelist = Safelist.relaxed();
        /// boolean isValid = Jsoup.isValid(sourceBodyHtml, safelist);
        /// String normalizedHtml = Jsoup.clean(sourceBodyHtml, "https://example.com/", safelist);
        /// </c>
        /// </pre>
        /// <para />Assumes the HTML is a body fragment (i.e. will be used in an existing HTML document body.)
        /// </remarks>
        /// <param name="bodyHtml">HTML to test</param>
        /// <param name="safelist">safelist to test against</param>
        /// <returns>true if no tags or attributes were removed; false otherwise</returns>
        /// <seealso cref="Clean(System.String, Org.Jsoup.Safety.Safelist)"/>
        public static bool IsValid(String bodyHtml, Safelist safelist) {
            return new Cleaner(safelist).IsValidBodyHtml(bodyHtml);
        }
    }
}
