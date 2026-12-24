/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using System.IO;
using Org.Jsoup.Helper;
using Org.Jsoup.Nodes;

namespace Org.Jsoup.Parser {
    /// <summary>
    /// Parses HTML or XML into a
    /// <see cref="Org.Jsoup.Nodes.Document"/>.
    /// </summary>
    /// <remarks>
    /// Parses HTML or XML into a
    /// <see cref="Org.Jsoup.Nodes.Document"/>
    /// . Generally, it is simpler to use one of the parse methods in
    /// <see cref="Org.Jsoup.Jsoup"/>.
    /// <para />Note that a given Parser instance object is threadsafe, but not concurrent. (Concurrent parse calls will
    /// synchronize.) To reuse a Parser configuration in a multithreaded environment, use
    /// <see cref="NewInstance()"/>
    /// to make
    /// copies.
    /// </remarks>
    public class Parser
#if !NETSTANDARD2_0
 : ICloneable
#endif
 {
        public const String NamespaceHtml = "http://www.w3.org/1999/xhtml";

        public const String NamespaceXml = "http://www.w3.org/XML/1998/namespace";

        public const String NamespaceMathml = "http://www.w3.org/1998/Math/MathML";

        public const String NamespaceSvg = "http://www.w3.org/2000/svg";

        private readonly TreeBuilder treeBuilder;

        private ParseErrorList errors;

        private ParseSettings settings;

        private bool trackPosition = false;

        private Org.Jsoup.Parser.TagSet tagSet;

        private readonly iText.Sharpen.Runtime.JavaReentrantLock Lock = new iText.Sharpen.Runtime.JavaReentrantLock
            ();

        private int maxDepth;

        /// <summary>Create a new Parser, using the specified TreeBuilder</summary>
        /// <param name="treeBuilder">TreeBuilder to use to parse input into Documents.</param>
        public Parser(TreeBuilder treeBuilder) {
            this.treeBuilder = treeBuilder;
            settings = treeBuilder.DefaultSettings();
            errors = ParseErrorList.NoTracking();
            maxDepth = treeBuilder.DefaultMaxDepth();
        }

        /// <summary>Creates a new Parser as a deep copy of this; including initializing a new TreeBuilder.</summary>
        /// <remarks>Creates a new Parser as a deep copy of this; including initializing a new TreeBuilder. Allows independent (multi-threaded) use.
        ///     </remarks>
        /// <returns>a copied parser</returns>
        public virtual Org.Jsoup.Parser.Parser NewInstance() {
            return new Org.Jsoup.Parser.Parser(this);
        }

        public virtual Org.Jsoup.Parser.Parser Clone() {
            // because we use the copy constructor instead
            return new Org.Jsoup.Parser.Parser(this);
        }

        private Parser(Org.Jsoup.Parser.Parser copy) {
            treeBuilder = copy.treeBuilder.NewInstance();
            // because extended
            errors = new ParseErrorList(copy.errors);
            // only copies size, not contents
            settings = new ParseSettings(copy.settings);
            trackPosition = copy.trackPosition;
            maxDepth = copy.maxDepth;
            tagSet = (Org.Jsoup.Parser.TagSet)new Org.Jsoup.Parser.TagSet(copy.TagSet());
        }

        /// <summary>Parse the contents of a String.</summary>
        /// <param name="html">HTML to parse</param>
        /// <param name="baseUri">base URI of document (i.e. original fetch location), for resolving relative URLs.</param>
        /// <returns>parsed Document</returns>
        public virtual Document ParseInput(String html, String baseUri) {
            return ParseInput(new StringReader(html), baseUri);
        }

        /// <summary>Parse the contents of Reader.</summary>
        /// <param name="inputHtml">HTML to parse</param>
        /// <param name="baseUri">base URI of document (i.e. original fetch location), for resolving relative URLs.</param>
        /// <returns>parsed Document</returns>
        public virtual Document ParseInput(TextReader inputHtml, String baseUri) {
            try {
                Lock.Lock();
                // using a lock vs synchronized to support loom threads
                return treeBuilder.Parse(inputHtml, baseUri, this);
            }
            finally {
                Lock.Unlock();
            }
        }

        /// <summary>Parse a fragment of HTML into a list of nodes.</summary>
        /// <remarks>Parse a fragment of HTML into a list of nodes. The context element, if supplied, supplies parsing context.
        ///     </remarks>
        /// <param name="fragment">the fragment of HTML to parse</param>
        /// <param name="context">(optional) the element that this HTML fragment is being parsed for (i.e. for inner HTML).
        ///     </param>
        /// <param name="baseUri">base URI of document (i.e. original fetch location), for resolving relative URLs.</param>
        /// <returns>list of nodes parsed from the input HTML.</returns>
        public virtual IList<Node> ParseFragmentInput(String fragment, Element context, String baseUri) {
            return ParseFragmentInput(new StringReader(fragment), context, baseUri);
        }

        /// <summary>Parse a fragment of HTML into a list of nodes.</summary>
        /// <remarks>Parse a fragment of HTML into a list of nodes. The context element, if supplied, supplies parsing context.
        ///     </remarks>
        /// <param name="fragment">the fragment of HTML to parse</param>
        /// <param name="context">(optional) the element that this HTML fragment is being parsed for (i.e. for inner HTML).
        ///     </param>
        /// <param name="baseUri">base URI of document (i.e. original fetch location), for resolving relative URLs.</param>
        /// <returns>list of nodes parsed from the input HTML.</returns>
        public virtual IList<Node> ParseFragmentInput(TextReader fragment, Element context, String baseUri) {
            try {
                Lock.Lock();
                return treeBuilder.ParseFragment(fragment, context, baseUri, this);
            }
            finally {
                Lock.Unlock();
            }
        }

        // gets & sets
        /// <summary>Get the TreeBuilder currently in use.</summary>
        /// <returns>current TreeBuilder.</returns>
        public virtual TreeBuilder GetTreeBuilder() {
            return treeBuilder;
        }

        /// <summary>Check if parse error tracking is enabled.</summary>
        /// <returns>current track error state.</returns>
        public virtual bool IsTrackErrors() {
            return errors.GetMaxSize() > 0;
        }

        /// <summary>Enable or disable parse error tracking for the next parse.</summary>
        /// <param name="maxErrors">the maximum number of errors to track. Set to 0 to disable.</param>
        /// <returns>this, for chaining</returns>
        public virtual Org.Jsoup.Parser.Parser SetTrackErrors(int maxErrors) {
            errors = maxErrors > 0 ? ParseErrorList.Tracking(maxErrors) : ParseErrorList.NoTracking();
            return this;
        }

        /// <summary>Retrieve the parse errors, if any, from the last parse.</summary>
        /// <returns>list of parse errors, up to the size of the maximum errors tracked.</returns>
        /// <seealso cref="SetTrackErrors(int)"/>
        public virtual ParseErrorList GetErrors() {
            return errors;
        }

        /// <summary>Test if position tracking is enabled.</summary>
        /// <remarks>
        /// Test if position tracking is enabled. If it is, Nodes will have a Position to track where in the original input
        /// source they were created from. By default, tracking is not enabled.
        /// </remarks>
        /// <returns>current track position setting</returns>
        public virtual bool IsTrackPosition() {
            return trackPosition;
        }

        /// <summary>Enable or disable source position tracking.</summary>
        /// <remarks>
        /// Enable or disable source position tracking. If enabled, Nodes will have a Position to track where in the original
        /// input source they were created from.
        /// </remarks>
        /// <param name="trackPosition">
        /// position tracking setting;
        /// <see langword="true"/>
        /// to enable
        /// </param>
        /// <returns>this Parser, for chaining</returns>
        public virtual Org.Jsoup.Parser.Parser SetTrackPosition(bool trackPosition) {
            this.trackPosition = trackPosition;
            return this;
        }

        /// <summary>Update the ParseSettings of this Parser, to control the case sensitivity of tags and attributes.</summary>
        /// <param name="settings">the new settings</param>
        /// <returns>this Parser</returns>
        public virtual Org.Jsoup.Parser.Parser Settings(ParseSettings settings) {
            this.settings = settings;
            return this;
        }

        /// <summary>Gets the current ParseSettings for this Parser</summary>
        /// <returns>current ParseSettings</returns>
        public virtual ParseSettings Settings() {
            return settings;
        }

        /// <summary>Set the parser's maximum stack depth (maximum number of open elements).</summary>
        /// <remarks>
        /// Set the parser's maximum stack depth (maximum number of open elements). When reached, new open elements will be
        /// removed to prevent excessive nesting. Defaults to 512.
        /// </remarks>
        /// <param name="maxDepth">maximum parser depth; must be &gt;= 1</param>
        /// <returns>this Parser, for chaining</returns>
        public virtual Org.Jsoup.Parser.Parser SetMaxDepth(int maxDepth) {
            Validate.IsTrue(maxDepth >= 1, "maxDepth must be >= 1");
            this.maxDepth = maxDepth;
            return this;
        }

        /// <summary>Get the maximum parser depth (maximum number of open elements).</summary>
        /// <returns>the current max parser depth</returns>
        public virtual int GetMaxDepth() {
            return maxDepth;
        }

        /// <summary>Set a custom TagSet to use for this Parser.</summary>
        /// <remarks>
        /// Set a custom TagSet to use for this Parser. This allows you to define your own tags, and control how they are
        /// parsed. For example, you can set a tag to preserve whitespace, or to be treated as a block tag.
        /// <para />You can start with the
        /// <see cref="TagSet.Html()"/>
        /// defaults and customize, or a new empty TagSet.
        /// </remarks>
        /// <param name="tagSet">the TagSet to use. This gets copied, so that changes that the parse makes (tags found in the document will be added) do not clobber the original TagSet.
        ///     </param>
        /// <returns>this Parser</returns>
        /// <since>1.20.1</since>
        public virtual Org.Jsoup.Parser.Parser TagSet(Org.Jsoup.Parser.TagSet tagSet) {
            Validate.NotNull(tagSet);
            this.tagSet = (Org.Jsoup.Parser.TagSet)new Org.Jsoup.Parser.TagSet(tagSet);
            // copy it as we are going to mutate it
            return this;
        }

        /// <summary>Get the current TagSet for this Parser, which will be either this parser's default, or one that you have set.
        ///     </summary>
        /// <returns>the current TagSet. After the parse, this will contain any new tags that were found in the document.
        ///     </returns>
        /// <since>1.20.1</since>
        public virtual Org.Jsoup.Parser.TagSet TagSet() {
            if (tagSet == null) {
                tagSet = (Org.Jsoup.Parser.TagSet)treeBuilder.DefaultTagSet();
            }
            return tagSet;
        }

        public virtual String DefaultNamespace() {
            return GetTreeBuilder().DefaultNamespace();
        }

        // static parse functions below
        /// <summary>Parse HTML into a Document.</summary>
        /// <param name="html">HTML to parse</param>
        /// <param name="baseUri">base URI of document (i.e. original fetch location), for resolving relative URLs.</param>
        /// <returns>parsed Document</returns>
        public static Document Parse(String html, String baseUri) {
            TreeBuilder treeBuilder = new HtmlTreeBuilder();
            return treeBuilder.Parse(new StringReader(html), baseUri, new Org.Jsoup.Parser.Parser(treeBuilder));
        }

        /// <summary>Parse a fragment of HTML into a list of nodes.</summary>
        /// <remarks>Parse a fragment of HTML into a list of nodes. The context element, if supplied, supplies parsing context.
        ///     </remarks>
        /// <param name="fragmentHtml">the fragment of HTML to parse</param>
        /// <param name="context">
        /// (optional) the element that this HTML fragment is being parsed for (i.e. for inner HTML). This
        /// provides stack context (for implicit element creation).
        /// </param>
        /// <param name="baseUri">base URI of document (i.e. original fetch location), for resolving relative URLs.</param>
        /// <returns>list of nodes parsed from the input HTML. Note that the context element, if supplied, is not modified.
        ///     </returns>
        public static IList<Node> ParseFragment(String fragmentHtml, Element context, String baseUri) {
            HtmlTreeBuilder treeBuilder = new HtmlTreeBuilder();
            return treeBuilder.ParseFragment(new StringReader(fragmentHtml), (Element)context, baseUri, new Org.Jsoup.Parser.Parser
                (treeBuilder));
        }

        /// <summary>Parse a fragment of HTML into a list of nodes.</summary>
        /// <remarks>Parse a fragment of HTML into a list of nodes. The context element, if supplied, supplies parsing context.
        ///     </remarks>
        /// <param name="fragmentHtml">the fragment of HTML to parse</param>
        /// <param name="context">
        /// (optional) the element that this HTML fragment is being parsed for (i.e. for inner HTML). This
        /// provides stack context (for implicit element creation).
        /// </param>
        /// <param name="baseUri">base URI of document (i.e. original fetch location), for resolving relative URLs.</param>
        /// <param name="errorList">list to add errors to</param>
        /// <returns>list of nodes parsed from the input HTML. Note that the context element, if supplied, is not modified.
        ///     </returns>
        public static IList<Node> ParseFragment(String fragmentHtml, Element context, String baseUri, ParseErrorList
             errorList) {
            HtmlTreeBuilder treeBuilder = new HtmlTreeBuilder();
            Org.Jsoup.Parser.Parser parser = new Org.Jsoup.Parser.Parser(treeBuilder);
            parser.errors = errorList;
            return treeBuilder.ParseFragment(new StringReader(fragmentHtml), (Element)context, baseUri, parser);
        }

        /// <summary>Parse a fragment of XML into a list of nodes.</summary>
        /// <param name="fragmentXml">the fragment of XML to parse</param>
        /// <param name="baseUri">base URI of document (i.e. original fetch location), for resolving relative URLs.</param>
        /// <returns>list of nodes parsed from the input XML.</returns>
        public static IList<Node> ParseXmlFragment(String fragmentXml, String baseUri) {
            XmlTreeBuilder treeBuilder = new XmlTreeBuilder();
            return treeBuilder.ParseFragment(new StringReader(fragmentXml), null, baseUri, new Org.Jsoup.Parser.Parser
                (treeBuilder));
        }

        /// <summary>
        /// Parse a fragment of HTML into the
        /// <c>body</c>
        /// of a Document.
        /// </summary>
        /// <param name="bodyHtml">fragment of HTML</param>
        /// <param name="baseUri">base URI of document (i.e. original fetch location), for resolving relative URLs.</param>
        /// <returns>Document, with empty head, and HTML parsed into body</returns>
        public static Document ParseBodyFragment(String bodyHtml, String baseUri) {
            Document doc = Document.CreateShell(baseUri);
            Element body = doc.Body();
            IList<Node> nodeList = ParseFragment(bodyHtml, body, baseUri);
            body.AppendChildren(nodeList);
            return doc;
        }

        /// <summary>Utility method to unescape HTML entities from a string.</summary>
        /// <remarks>
        /// Utility method to unescape HTML entities from a string.
        /// <para />To track errors while unescaping, use
        /// <see cref="Unescape(System.String, bool)"/>
        /// with a Parser instance that has error tracking enabled.
        /// </remarks>
        /// <param name="string">HTML escaped string</param>
        /// <param name="inAttribute">if the string is to be escaped in strict mode (as attributes are)</param>
        /// <returns>an unescaped string</returns>
        /// <seealso cref="Unescape(System.String, bool)"/>
        public static String UnescapeEntities(String @string, bool inAttribute) {
            Validate.NotNull(@string);
            if (@string.IndexOf('&') < 0) {
                return @string;
            }
            // nothing to unescape
            return Org.Jsoup.Parser.Parser.HtmlParser().Unescape(@string, inAttribute);
        }

        /// <summary>
        /// Utility method to unescape HTML entities from a string, using this
        /// <c>Parser</c>
        /// 's configuration (for example, to
        /// collect errors while unescaping).
        /// </summary>
        /// <param name="string">HTML escaped string</param>
        /// <param name="inAttribute">if the string is to be escaped in strict mode (as attributes are)</param>
        /// <returns>an unescaped string</returns>
        /// <seealso cref="SetTrackErrors(int)"/>
        /// <seealso cref="UnescapeEntities(System.String, bool)"/>
        public virtual String Unescape(String @string, bool inAttribute) {
            Validate.NotNull(@string);
            if (@string.IndexOf('&') < 0) {
                return @string;
            }
            // nothing to unescape
            this.treeBuilder.InitialiseParse(new StringReader(@string), "", this);
            Tokeniser tokeniser = new Tokeniser(this.treeBuilder);
            return tokeniser.UnescapeEntities(inAttribute);
        }

        // builders
        /// <summary>Create a new HTML parser.</summary>
        /// <remarks>
        /// Create a new HTML parser. This parser treats input as HTML5, and enforces the creation of a normalised document,
        /// based on a knowledge of the semantics of the incoming tags.
        /// </remarks>
        /// <returns>a new HTML parser.</returns>
        public static Org.Jsoup.Parser.Parser HtmlParser() {
            return new Org.Jsoup.Parser.Parser(new HtmlTreeBuilder());
        }

        /// <summary>Create a new XML parser.</summary>
        /// <remarks>
        /// Create a new XML parser. This parser assumes no knowledge of the incoming tags and does not treat it as HTML,
        /// rather creates a simple tree directly from the input.
        /// </remarks>
        /// <returns>a new simple XML parser.</returns>
        public static Org.Jsoup.Parser.Parser XmlParser() {
            return new Org.Jsoup.Parser.Parser(new XmlTreeBuilder());
        }

#if !NETSTANDARD2_0
        object System.ICloneable.Clone() {
            return Clone();
        }
#endif
    }
}
