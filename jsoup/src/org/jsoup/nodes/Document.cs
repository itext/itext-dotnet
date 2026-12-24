/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using System.Text;
using Org.Jsoup.Helper;
using Org.Jsoup.Internal;
using Org.Jsoup.Parser;
using Org.Jsoup.Select;

namespace Org.Jsoup.Nodes {
    /// <summary>A HTML Document.</summary>
    /// <author>Jonathan Hedley, jonathan@hedley.net</author>
    public class Document : Element {
        // the connection this doc was fetched from, if any
        private Document.OutputSettings outputSettings = new Document.OutputSettings();

        private Org.Jsoup.Parser.Parser parser;

        // the parser used to parse this document
        private Document.QuirksMode quirksMode = Document.QuirksMode.noQuirks;

        private readonly String location;

        /// <summary>Create a new, empty Document, in the specified namespace.</summary>
        /// <param name="namespace">the namespace of this Document's root node.</param>
        /// <param name="baseUri">base URI of document</param>
        /// <seealso cref="Org.Jsoup.Jsoup.Parse(System.String)"/>
        /// <seealso cref="CreateShell(System.String)"/>
        public Document(String @namespace, String baseUri)
            : this(@namespace, baseUri, Org.Jsoup.Parser.Parser.HtmlParser()) {
        }

        // default HTML parser, but overridable
        private Document(String @namespace, String baseUri, Org.Jsoup.Parser.Parser parser)
            : base(new Org.Jsoup.Parser.Tag("#root", @namespace), baseUri) {
            this.location = baseUri;
            this.parser = parser;
        }

        /// <summary>Create a new, empty Document, in the HTML namespace.</summary>
        /// <param name="baseUri">base URI of document</param>
        /// <seealso cref="Org.Jsoup.Jsoup.Parse(System.String)"/>
        /// <seealso cref="Document(System.String, System.String)"/>
        public Document(String baseUri)
            : this(Org.Jsoup.Parser.Parser.NamespaceHtml, baseUri) {
        }

        /// <summary>Create a valid, empty shell of an HTML document, suitable for adding more elements to.</summary>
        /// <param name="baseUri">baseUri of document</param>
        /// <returns>document with html, head, and body elements.</returns>
        public static Org.Jsoup.Nodes.Document CreateShell(String baseUri) {
            Validate.NotNull(baseUri);
            Org.Jsoup.Nodes.Document doc = new Org.Jsoup.Nodes.Document(baseUri);
            Element html = doc.AppendElement("html");
            html.AppendElement("head");
            html.AppendElement("body");
            return doc;
        }

        /// <summary>Get the URL this Document was parsed from.</summary>
        /// <remarks>
        /// Get the URL this Document was parsed from. If the starting URL is a redirect,
        /// this will return the final URL from which the document was served from.
        /// <para />Will return an empty string if the location is unknown (e.g. if parsed from a String).
        /// </remarks>
        /// <returns>location</returns>
        public virtual String Location() {
            return location;
        }

        /// <summary>Returns this Document's doctype.</summary>
        /// <returns>document type, or null if not set</returns>
        public virtual Org.Jsoup.Nodes.DocumentType DocumentType() {
            foreach (Node node in childNodes) {
                if (node is Org.Jsoup.Nodes.DocumentType) {
                    return (Org.Jsoup.Nodes.DocumentType)node;
                }
                else {
                    if (!(node is LeafNode)) {
                        // scans forward across comments, text, processing instructions etc
                        break;
                    }
                }
            }
            return null;
        }

        /// <summary>Find the root HTML element, or create it if it doesn't exist.</summary>
        /// <returns>the root HTML element.</returns>
        private Element HtmlEl() {
            Element el = FirstElementChild();
            while (el != null) {
                if (el.NameIs("html")) {
                    return el;
                }
                el = (Element)el.NextElementSibling();
            }
            return AppendElement("html");
        }

        /// <summary>
        /// Get this document's
        /// <c>head</c>
        /// element.
        /// </summary>
        /// <remarks>
        /// Get this document's
        /// <c>head</c>
        /// element.
        /// <para />
        /// As a side effect, if this Document does not already have an HTML structure, it will be created. If you do not want
        /// that, use
        /// <c>#selectFirst("head")</c>
        /// instead.
        /// </remarks>
        /// <returns>
        /// 
        /// <c>head</c>
        /// element.
        /// </returns>
        public virtual Element Head() {
            Element html = HtmlEl();
            Element el = html.FirstElementChild();
            while (el != null) {
                if (el.NameIs("head")) {
                    return el;
                }
                el = (Element)el.NextElementSibling();
            }
            return html.PrependElement("head");
        }

        /// <summary>
        /// Get this document's
        /// <c>&lt;body&gt;</c>
        /// or
        /// <c>&lt;frameset&gt;</c>
        /// element.
        /// </summary>
        /// <remarks>
        /// Get this document's
        /// <c>&lt;body&gt;</c>
        /// or
        /// <c>&lt;frameset&gt;</c>
        /// element.
        /// <para />
        /// As a <b>side-effect</b>, if this Document does not already have an HTML structure, it will be created with a
        /// <c>&lt;body&gt;</c>
        /// element. If you do not want that, use
        /// <c>#selectFirst("body")</c>
        /// instead.
        /// </remarks>
        /// <returns>
        /// 
        /// <c>body</c>
        /// element for documents with a
        /// <c>&lt;body&gt;</c>
        /// , a new
        /// <c>&lt;body&gt;</c>
        /// element if the document
        /// had no contents, or the outermost
        /// <c>&lt;frameset&gt; element</c>
        /// for frameset documents.
        /// </returns>
        public virtual Element Body() {
            Element html = HtmlEl();
            Element el = html.FirstElementChild();
            while (el != null) {
                if (el.NameIs("body") || el.NameIs("frameset")) {
                    return el;
                }
                el = (Element)el.NextElementSibling();
            }
            return html.AppendElement("body");
        }

        /// <summary>
        /// Get each of the
        /// <c>&lt;form&gt;</c>
        /// elements contained in this document.
        /// </summary>
        /// <returns>a List of FormElement objects, which will be empty if there are none.</returns>
        /// <seealso cref="Org.Jsoup.Select.Elements.Forms()"/>
        /// <seealso cref="FormElement.Elements()"/>
        /// <since>1.15.4</since>
        public virtual IList<FormElement> Forms() {
            return Select("form").Forms();
        }

        /// <summary>
        /// Selects the first
        /// <see cref="FormElement"/>
        /// in this document that matches the query.
        /// </summary>
        /// <remarks>
        /// Selects the first
        /// <see cref="FormElement"/>
        /// in this document that matches the query. If none match, throws an
        /// <see cref="System.ArgumentException"/>.
        /// </remarks>
        /// <param name="cssQuery">
        /// a
        /// <see cref="Org.Jsoup.Select.Selector"/>
        /// CSS query
        /// </param>
        /// <returns>
        /// the first matching
        /// <c>&lt;form&gt;</c>
        /// element
        /// </returns>
        /// <since>1.15.4</since>
        public virtual FormElement ExpectForm(String cssQuery) {
            Elements els = Select(cssQuery);
            foreach (Element el in els) {
                if (el is FormElement) {
                    return (FormElement)el;
                }
            }
            Validate.Fail("No form elements matched the query '%s' in the document.", cssQuery);
            return null;
        }

        // (not really)
        /// <summary>
        /// Get the string contents of the document's
        /// <c>title</c>
        /// element.
        /// </summary>
        /// <returns>Trimmed title, or empty string if none set.</returns>
        public virtual String Title() {
            // title is a preserve whitespace tag (for document output), but normalised here
            Element titleEl = Head().SelectFirst(titleEval);
            return titleEl != null ? iText.Sharpen.Runtime.JavaString.Trim(StringUtil.NormaliseWhitespace(titleEl.Text
                ())) : "";
        }

        private static readonly Evaluator titleEval = new Evaluator.Tag("title");

        /// <summary>
        /// Set the document's
        /// <paramref name="title"/>
        /// element.
        /// </summary>
        /// <remarks>
        /// Set the document's
        /// <paramref name="title"/>
        /// element. Updates the existing element, or adds
        /// <paramref name="title"/>
        /// to
        /// <c>head</c>
        /// if
        /// not present
        /// </remarks>
        /// <param name="title">string to set as title</param>
        public virtual void Title(String title) {
            Validate.NotNull(title);
            Element titleEl = Head().SelectFirst(titleEval);
            if (titleEl == null) {
                // add to head
                titleEl = Head().AppendElement("title");
            }
            titleEl.Text(title);
        }

        /// <summary>Create a new Element, with this document's base uri.</summary>
        /// <remarks>Create a new Element, with this document's base uri. Does not make the new element a child of this document.
        ///     </remarks>
        /// <param name="tagName">
        /// element tag name (e.g.
        /// <c>a</c>
        /// )
        /// </param>
        /// <returns>new element</returns>
        public virtual Element CreateElement(String tagName) {
            return new Element(parser.TagSet().ValueOf(tagName, parser.DefaultNamespace(), ParseSettings.preserveCase)
                , SearchUpForAttribute(this, BaseUriKey));
        }

        /// <summary>
        /// Append the HTML of this Document to the supplied
        /// <see cref="Org.Jsoup.Internal.QuietAppendable"/>.
        /// </summary>
        protected internal override void OuterHtml(QuietAppendable accum) {
            Html(accum);
        }

        /// <summary>
        /// Set the text of the
        /// <c>body</c>
        /// of this document.
        /// </summary>
        /// <remarks>
        /// Set the text of the
        /// <c>body</c>
        /// of this document. Any existing nodes within the body will be cleared.
        /// </remarks>
        /// <param name="text">un-encoded text</param>
        /// <returns>this document</returns>
        public override Element Text(String text) {
            Body().Text(text);
            // overridden to not nuke doc structure
            return this;
        }

        public override String NodeName() {
            return "#document";
        }

        /// <summary>Set the output character set of this Document.</summary>
        /// <remarks>
        /// Set the output character set of this Document. This method is equivalent to
        /// <see cref="OutputSettings.Charset(System.Text.Encoding)">OutputSettings.charset(Charset)</see>
        /// , but additionally adds or
        /// updates the charset / encoding element within the Document.
        /// <para />If there's no existing element with charset / encoding information yet, one will
        /// be created. Obsolete charset / encoding definitions are removed.
        /// <para /><b>Elements used:</b>
        /// <list type="bullet">
        /// <item><description><b>HTML:</b> <i>&lt;meta charset="CHARSET"&gt;</i>
        /// </description></item>
        /// <item><description><b>XML:</b> <i>&lt;?xml version="1.0" encoding="CHARSET"&gt;</i>
        /// </description></item>
        /// </list>
        /// </remarks>
        /// <param name="charset">Charset</param>
        /// <seealso cref="OutputSettings.Charset(System.Text.Encoding)"/>
        public virtual void Charset(Encoding charset) {
            outputSettings.Charset(charset);
            EnsureMetaCharsetElement();
        }

        /// <summary>Get the output character set of this Document.</summary>
        /// <remarks>
        /// Get the output character set of this Document. This method is equivalent to
        /// <see cref="OutputSettings.Charset()"/>.
        /// </remarks>
        /// <returns>the current Charset</returns>
        /// <seealso cref="OutputSettings.Charset()"/>
        public virtual Encoding Charset() {
            return outputSettings.Charset();
        }

        public override Node Clone() {
            Org.Jsoup.Nodes.Document clone = (Org.Jsoup.Nodes.Document)base.Clone();
            if (attributes != null) {
                clone.attributes = (Org.Jsoup.Nodes.Attributes)attributes.Clone();
            }
            clone.outputSettings = this.outputSettings.Clone();
            // parser is pointer copy
            return clone;
        }

        public override Node ShallowClone() {
            Org.Jsoup.Nodes.Document clone = new Org.Jsoup.Nodes.Document(this.Tag().Namespace(), BaseUri(), parser);
            // preserves parser pointer
            if (attributes != null) {
                clone.attributes = (Org.Jsoup.Nodes.Attributes)attributes.Clone();
            }
            clone.outputSettings = this.outputSettings.Clone();
            return clone;
        }

        private void EnsureMetaCharsetElement() {
            Document.OutputSettings.Syntax syntax = GetOutputSettings().GetSyntax();
            if (syntax == Document.OutputSettings.Syntax.html) {
                Element metaCharset = SelectFirst("meta[charset]");
                if (metaCharset != null) {
                    metaCharset.Attr("charset", iText.Sharpen.Runtime.JavaCharsets.Name(Charset()));
                }
                else {
                    Head().AppendElement("meta").Attr("charset", iText.Sharpen.Runtime.JavaCharsets.Name(Charset()));
                }
                Select("meta[name=charset]").Remove();
            }
            else {
                // Remove obsolete elements
                if (syntax == Document.OutputSettings.Syntax.xml) {
                    XmlDeclaration decl = EnsureXmlDecl();
                    decl.Attr("version", "1.0");
                    decl.Attr("encoding", iText.Sharpen.Runtime.JavaCharsets.Name(Charset()));
                }
            }
        }

        private XmlDeclaration EnsureXmlDecl() {
            Node node = FirstChild();
            if (node is XmlDeclaration) {
                XmlDeclaration decl = (XmlDeclaration)node;
                if (decl.Name().Equals("xml")) {
                    return decl;
                }
            }
            XmlDeclaration decl_1 = new XmlDeclaration("xml", false);
            PrependChild(decl_1);
            return decl_1;
        }

        /// <summary>A Document's output settings control the form of the text() and html() methods.</summary>
        public class OutputSettings
#if !NETSTANDARD2_0
 : ICloneable
#endif
 {
            /// <summary>The output serialization syntax.</summary>
            public enum Syntax {
                html,
                xml
            }

            private Entities.EscapeMode escapeMode = Entities.EscapeMode.@base;

            private Encoding charset = DataUtil.UTF_8;

            private bool prettyPrint = true;

            private bool outline = false;

            private int indentAmount = 1;

            private int maxPaddingWidth = 30;

            private Document.OutputSettings.Syntax syntax = Document.OutputSettings.Syntax.html;

            /// <summary>
            /// Create a new OutputSettings object, with the default settings (UTF-8, HTML, EscapeMode.base, pretty-printing,
            /// indent amount of 1).
            /// </summary>
            public OutputSettings() {
            }

            /// <summary>
            /// Get the document's current entity escape mode:
            /// <list type="bullet">
            /// <item><description><c>xhtml</c>, the minimal named entities in XHTML / XML
            /// </description></item>
            /// <item><description><c>base</c>, which provides a limited set of named HTML
            /// entities and escapes other characters as numbered entities for maximum compatibility
            /// </description></item>
            /// <item><description><c>extended</c>,
            /// which uses the complete set of HTML named entities.
            /// </summary>
            /// <remarks>
            /// Get the document's current entity escape mode:
            /// <list type="bullet">
            /// <item><description><c>xhtml</c>, the minimal named entities in XHTML / XML
            /// </description></item>
            /// <item><description><c>base</c>, which provides a limited set of named HTML
            /// entities and escapes other characters as numbered entities for maximum compatibility
            /// </description></item>
            /// <item><description><c>extended</c>,
            /// which uses the complete set of HTML named entities.
            /// </description></item>
            /// </list>
            /// <para />The default escape mode is <c>base</c>.
            /// </remarks>
            /// <returns>the document's current escape mode</returns>
            public virtual Entities.EscapeMode EscapeMode() {
                return escapeMode;
            }

            /// <summary>
            /// Set the document's escape mode, which determines how characters are escaped when the output character set
            /// does not support a given character:- using either a named or a numbered escape.
            /// </summary>
            /// <param name="escapeMode">the new escape mode to use</param>
            /// <returns>the document's output settings, for chaining</returns>
            public virtual Document.OutputSettings EscapeMode(Entities.EscapeMode escapeMode) {
                this.escapeMode = escapeMode;
                return this;
            }

            /// <summary>
            /// Get the document's current output charset, which is used to control which characters are escaped when
            /// generating HTML (via the <c>html()</c> methods), and which are kept intact.
            /// </summary>
            /// <remarks>
            /// Get the document's current output charset, which is used to control which characters are escaped when
            /// generating HTML (via the <c>html()</c> methods), and which are kept intact.
            /// <para />
            /// Where possible (when parsing from a URL or File), the document's output charset is automatically set to the
            /// input charset. Otherwise, it defaults to UTF-8.
            /// </remarks>
            /// <returns>the document's current charset.</returns>
            public virtual Encoding Charset() {
                return charset;
            }

            /// <summary>Update the document's output charset.</summary>
            /// <param name="charset">the new charset to use.</param>
            /// <returns>the document's output settings, for chaining</returns>
            public virtual Document.OutputSettings Charset(Encoding charset) {
                this.charset = charset;
                return this;
            }

            /// <summary>Update the document's output charset.</summary>
            /// <param name="charset">the new charset (by name) to use.</param>
            /// <returns>the document's output settings, for chaining</returns>
            public virtual Document.OutputSettings Charset(String charset) {
                Charset(iText.Sharpen.Runtime.JavaCharsets.ForName(charset));
                return this;
            }

            /// <summary>Get the document's current output syntax.</summary>
            /// <returns>current syntax</returns>
            public virtual Document.OutputSettings.Syntax GetSyntax() {
                return syntax;
            }

            /// <summary>Set the document's output syntax.</summary>
            /// <remarks>
            /// Set the document's output syntax. Either
            /// <c>html</c>
            /// , with empty tags and boolean attributes (etc), or
            /// <c>xml</c>
            /// , with self-closing tags.
            /// <para />When set to
            /// <see cref="Syntax.xml">xml</see>
            /// , the
            /// <see cref="EscapeMode()">escapeMode</see>
            /// is
            /// automatically set to
            /// <see cref="EscapeMode.xhtml"/>
            /// , but may be subsequently changed if desired.
            /// </remarks>
            /// <param name="syntax">serialization syntax</param>
            /// <returns>the document's output settings, for chaining</returns>
            public virtual Document.OutputSettings GetSyntax(Document.OutputSettings.Syntax syntax) {
                this.syntax = syntax;
                if (syntax == Document.OutputSettings.Syntax.xml) {
                    this.EscapeMode(Entities.EscapeMode.xhtml);
                }
                return this;
            }

            /// <summary>Get if pretty printing is enabled.</summary>
            /// <remarks>
            /// Get if pretty printing is enabled. Default is true. If disabled, the HTML output methods will not re-format
            /// the output, and the output will generally look like the input.
            /// </remarks>
            /// <returns>if pretty printing is enabled.</returns>
            public virtual bool PrettyPrint() {
                return prettyPrint;
            }

            /// <summary>Enable or disable pretty printing.</summary>
            /// <param name="pretty">new pretty print setting</param>
            /// <returns>this, for chaining</returns>
            public virtual Document.OutputSettings PrettyPrint(bool pretty) {
                prettyPrint = pretty;
                return this;
            }

            /// <summary>Get if outline mode is enabled.</summary>
            /// <remarks>
            /// Get if outline mode is enabled. Default is false. If enabled, the HTML output methods will consider
            /// all tags as block.
            /// </remarks>
            /// <returns>if outline mode is enabled.</returns>
            public virtual bool Outline() {
                return outline;
            }

            /// <summary>Enable or disable HTML outline mode.</summary>
            /// <param name="outlineMode">new outline setting</param>
            /// <returns>this, for chaining</returns>
            public virtual Document.OutputSettings Outline(bool outlineMode) {
                outline = outlineMode;
                return this;
            }

            /// <summary>Get the current tag indent amount, used when pretty printing.</summary>
            /// <returns>the current indent amount</returns>
            public virtual int IndentAmount() {
                return indentAmount;
            }

            /// <summary>Set the indent amount for pretty printing</summary>
            /// <param name="indentAmount">
            /// number of spaces to use for indenting each level. Must be
            /// <c>&gt;=</c>
            /// 0.
            /// </param>
            /// <returns>this, for chaining</returns>
            public virtual Document.OutputSettings IndentAmount(int indentAmount) {
                Validate.IsTrue(indentAmount >= 0);
                this.indentAmount = indentAmount;
                return this;
            }

            /// <summary>
            /// Get the current max padding amount, used when pretty printing
            /// so very deeply nested nodes don't get insane padding amounts.
            /// </summary>
            /// <returns>the current indent amount</returns>
            public virtual int MaxPaddingWidth() {
                return maxPaddingWidth;
            }

            /// <summary>Set the max padding amount for pretty printing so very deeply nested nodes don't get insane padding amounts.
            ///     </summary>
            /// <param name="maxPaddingWidth">
            /// number of spaces to use for indenting each level of nested nodes. Must be
            /// <c>&gt;=</c>
            /// -1.
            /// Default is 30 and -1 means unlimited.
            /// </param>
            /// <returns>this, for chaining</returns>
            public virtual Document.OutputSettings MaxPaddingWidth(int maxPaddingWidth) {
                Validate.IsTrue(maxPaddingWidth >= -1);
                this.maxPaddingWidth = maxPaddingWidth;
                return this;
            }

            public virtual Document.OutputSettings Clone() {
                Document.OutputSettings clone = (Document.OutputSettings)MemberwiseClone();
                // new charset, coreCharset, and charset encoder
                clone.Charset(iText.Sharpen.Runtime.JavaCharsets.Name(charset));
                // indentAmount, maxPaddingWidth, and prettyPrint are primitives so MemberwiseClone() will handle
                return clone;
            }


#if !NETSTANDARD2_0
            object System.ICloneable.Clone() {
                return Clone();
            }
#endif
        }

        /// <summary>Get the document's current output settings.</summary>
        /// <returns>the document's current output settings.</returns>
        public virtual Document.OutputSettings GetOutputSettings() {
            return outputSettings;
        }

        /// <summary>Set the document's output settings.</summary>
        /// <param name="outputSettings">new output settings.</param>
        /// <returns>this document, for chaining.</returns>
        public virtual Document GetOutputSettings(Document.OutputSettings outputSettings) {
            Validate.NotNull(outputSettings);
            this.outputSettings = outputSettings;
            return this;
        }

        public enum QuirksMode {
            noQuirks,
            quirks,
            limitedQuirks
        }

        public virtual Document.QuirksMode GetQuirksMode() {
            return quirksMode;
        }

        public virtual Document GetQuirksMode(Document.QuirksMode quirksMode) {
            this.quirksMode = quirksMode;
            return this;
        }

        /// <summary>Get the parser that was used to parse this document.</summary>
        /// <returns>the parser</returns>
        public virtual Org.Jsoup.Parser.Parser Parser() {
            return parser;
        }

        /// <summary>Set the parser used to create this document.</summary>
        /// <remarks>
        /// Set the parser used to create this document. This parser is then used when further parsing within this document
        /// is required.
        /// </remarks>
        /// <param name="parser">the configured parser to use when further parsing is required for this document.</param>
        /// <returns>this document, for chaining.</returns>
        public virtual Document Parser(Org.Jsoup.Parser.Parser parser) {
            this.parser = parser;
            return this;
        }
    }
}
