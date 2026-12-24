/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using System.IO;
using Org.Jsoup.Helper;
using Org.Jsoup.Nodes;
using Org.Jsoup.Select;

namespace Org.Jsoup.Parser {
    /// <author>Jonathan Hedley</author>
    public abstract class TreeBuilder {
        protected internal Org.Jsoup.Parser.Parser parser;

//\cond DO_NOT_DOCUMENT
        internal CharacterReader reader;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal Tokeniser tokeniser;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal Document doc;
//\endcond

//\cond DO_NOT_DOCUMENT
        // current doc we are building into
        internal readonly List<Element> stack = new List<Element>();
//\endcond

//\cond DO_NOT_DOCUMENT
        // open elements only; the document is never on this stack
        internal String baseUri;
//\endcond

//\cond DO_NOT_DOCUMENT
        // current base uri, for creating new elements
        internal Token currentToken;
//\endcond

//\cond DO_NOT_DOCUMENT
        // currentToken is used for error and source position tracking. Null at start of fragment parse
        internal ParseSettings settings;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal TagSet tagSet;
//\endcond

//\cond DO_NOT_DOCUMENT
        // the tags we're using in this parse
        internal NodeVisitor nodeListener;
//\endcond

        // optional listener for node add / removes
        private Token.StartTag start;

        // start tag to process
        private readonly Token.EndTag end;

//\cond DO_NOT_DOCUMENT
        internal abstract ParseSettings DefaultSettings();
//\endcond

//\cond DO_NOT_DOCUMENT
        internal bool trackSourceRange;
//\endcond

//\cond DO_NOT_DOCUMENT
        // optionally tracks source ranges of nodes and attributes
        internal Org.Jsoup.Internal.LineMap lineMap;
//\endcond

        // shared line map for retained source ranges
        private bool parseComplete;

//\cond DO_NOT_DOCUMENT
        // true only after EOF has closed the document
        internal virtual void InitialiseParse(TextReader input, String baseUri, Org.Jsoup.Parser.Parser parser) {
            Validate.NotNullParam(input, "input");
            Validate.NotNullParam(baseUri, "baseUri");
            Validate.NotNull(parser);
            doc = new Document(parser.DefaultNamespace(), baseUri);
            doc.Parser(parser);
            this.parser = parser;
            settings = parser.Settings();
            reader = new CharacterReader(input);
            trackSourceRange = parser.IsTrackPosition();
            reader.TrackNewlines(parser.IsTrackErrors() || trackSourceRange);
            lineMap = trackSourceRange ? reader.LineMap() : null;
            if (parser.IsTrackErrors()) {
                parser.GetErrors().Clear();
            }
            tokeniser = new Tokeniser(this);
            stack.Clear();
            parseComplete = false;
            tagSet = parser.TagSet();
            start = new Token.StartTag(this);
            currentToken = start;
            // init current token to the virtual start token.
            this.baseUri = baseUri;
            OnNodeInserted(doc);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Closes the current input and releases parse resources without changing whether EOF was reached.</summary>
        internal virtual void CloseParse() {
            // tidy up - as the Parser and Treebuilder are retained in document for settings / fragments
            if (reader == null) {
                return;
            }
            if (lineMap != null) {
                lineMap.Complete();
            }
            reader.Close();
            reader = null;
            lineMap = null;
            tokeniser = null;
            stack.Clear();
            stack.TrimExcess();
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual Document Parse(TextReader input, String baseUri, Org.Jsoup.Parser.Parser parser) {
            InitialiseParse(input, baseUri, parser);
            RunParser();
            return doc;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual IList<Node> ParseFragment(TextReader inputFragment, Element context, String baseUri, Org.Jsoup.Parser.Parser
             parser) {
            InitialiseParse(inputFragment, baseUri, parser);
            InitialiseParseFragment(context);
            RunParser();
            return CompleteParseFragment();
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void InitialiseParseFragment(Element context) {
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        // in Html, sets up context; no-op in XML
        internal abstract IList<Node> CompleteParseFragment();
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Set the node listener, which will then get callbacks for node insert and removals.</summary>
        internal virtual void NodeListener(NodeVisitor nodeListener) {
            this.nodeListener = (NodeVisitor)nodeListener;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Create a new copy of this TreeBuilder</summary>
        /// <returns>copy, ready for a new parse</returns>
        internal abstract TreeBuilder NewInstance();
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void RunParser() {
            do {
            }
            while (StepParser());
            // run until stepParser sees EOF
            CloseParse();
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual bool StepParser() {
            if (parseComplete) {
                return false;
            }
            // if we have reached the end already, step by popping off the stack, to hit nodeRemoved callbacks:
            if (currentToken.type == Token.TokenType.EOF) {
                if (iText.Sharpen.Runtime.JavaList.IsEmpty(stack)) {
                    OnNodeClosed(doc);
                    // the root doc is not on the stack, so let this final step close it
                    parseComplete = true;
                    return true;
                }
                Pop();
                return true;
            }
            Token token = tokeniser.Read();
            currentToken = token;
            Process(token);
            token.Reset();
            return true;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Return if we have reached EOF and completed the document tree.</summary>
        internal virtual bool IsComplete() {
            return parseComplete;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Check if the given Element is currently on the stack of open elements.</summary>
        internal virtual bool IsOpen(Element element) {
            return stack.Contains(element);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal abstract bool Process(Token token);
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual bool ProcessStartTag(String name) {
            // these are "virtual" start tags (auto-created by the treebuilder), so not tracking the start position
            Token.StartTag start = this.start;
            if (currentToken == start) {
                // don't recycle an in-use token
                return Process(new Token.StartTag(this).Name(name));
            }
            return Process(((Token.Tag)start.Reset()).Name(name));
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual bool ProcessStartTag(String name, Org.Jsoup.Nodes.Attributes attrs) {
            Token.StartTag start = this.start;
            if (currentToken == start) {
                // don't recycle an in-use token
                return Process(new Token.StartTag(this).NameAttr(name, attrs));
            }
            start.Reset();
            start.NameAttr(name, attrs);
            return Process(start);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual bool ProcessEndTag(String name) {
            if (currentToken == end) {
                // don't recycle an in-use token
                return Process(new Token.EndTag(this).Name(name));
            }
            return Process(((Token.Tag)end.Reset()).Name(name));
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Removes the last Element from the stack, hits onNodeClosed, and then returns it.</summary>
        /// <returns/>
        internal virtual Element Pop() {
            int size = stack.Count;
            Element removed = iText.Sharpen.Runtime.JavaList.RemoveAt(stack, size - 1);
            OnNodeClosed(removed);
            return removed;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Adds the specified Element to the end of the stack, and hits onNodeInserted.</summary>
        /// <param name="element"/>
        internal void Push(Element element) {
            iText.Sharpen.Runtime.JavaList.Add(stack, element);
            OnNodeInserted(element);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>
        /// Ensures the stack respects
        /// <see cref="Parser.GetMaxDepth()"/>
        /// by closing the deepest open elements until there is room for
        /// a new insertion.
        /// </summary>
        internal void EnforceStackDepthLimit() {
            int maxDepth = parser.GetMaxDepth();
            if (maxDepth == int.MaxValue) {
                return;
            }
            while (stack.Count >= maxDepth) {
                Element trimmed = Pop();
                OnStackPrunedForDepth(trimmed);
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Hook for the HTML Tree Builder that needs to clean up when an element is removed due to the depth limit
        ///     </summary>
        internal virtual void OnStackPrunedForDepth(Element element) {
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        // default no-op
        /// <summary>Default maximum depth for parsers using this tree builder.</summary>
        internal virtual int DefaultMaxDepth() {
            return 512;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Gets the current open element for tree-construction decisions.</summary>
        /// <remarks>
        /// Gets the current open element for tree-construction decisions.
        /// The stack must not be empty; use
        /// <see cref="HasCurrentElement()"/>
        /// when it may be.
        /// </remarks>
        internal virtual Element CurrentElement() {
            return stack[stack.Count - 1];
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Tests if there is a current open element.</summary>
        internal virtual bool HasCurrentElement() {
            return !iText.Sharpen.Runtime.JavaList.IsEmpty(stack);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Gets the current open element, or the document when there is none.</summary>
        /// <remarks>
        /// Gets the current open element, or the document when there is none.
        /// This fallback is for generic node attachment; state-specific placement and foster parenting use explicit targets.
        /// </remarks>
        internal virtual Element CurrentElOrDoc() {
            return HasCurrentElement() ? CurrentElement() : doc;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Checks if the Current Element's normal name equals the supplied name, in the HTML namespace.</summary>
        /// <param name="normalName">name to check</param>
        /// <returns>true if there is a current element on the stack, and its name equals the supplied</returns>
        internal virtual bool CurrentElementIs(String normalName) {
            return CurrentElementIs(normalName, Org.Jsoup.Parser.Parser.NamespaceHtml);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Checks if the Current Element's normal name equals the supplied name, in the specified namespace.
        ///     </summary>
        /// <param name="normalName">name to check</param>
        /// <param name="namespace">the namespace</param>
        /// <returns>true if there is a current element on the stack, and its name equals the supplied</returns>
        internal virtual bool CurrentElementIs(String normalName, String @namespace) {
            if (!HasCurrentElement()) {
                return false;
            }
            Element current = CurrentElement();
            return current.NormalName().Equals(normalName) && current.Tag().Namespace().Equals(@namespace);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>If the parser is tracking errors, add an error at the current position.</summary>
        /// <param name="msg">error message</param>
        internal virtual void Error(String msg) {
            Error(msg, (Object[])null);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>If the parser is tracking errors, add an error at the current position.</summary>
        /// <param name="msg">error message template</param>
        /// <param name="args">template arguments</param>
        internal virtual void Error(String msg, params Object[] args) {
            ParseErrorList errors = parser.GetErrors();
            if (errors.CanAddError()) {
                iText.Sharpen.Runtime.JavaList.Add(errors, new ParseError(reader, msg, args));
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual Org.Jsoup.Parser.Tag TagFor(String tagName, String normalName, String @namespace, ParseSettings
             settings) {
            return tagSet.ValueOf(tagName, (String)normalName, @namespace, settings.PreserveTagCase());
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual Org.Jsoup.Parser.Tag TagFor(Token.Tag token) {
            return tagSet.ValueOf(token.Name(), token.normalName, DefaultNamespace(), settings.PreserveTagCase());
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Gets the default namespace for this TreeBuilder</summary>
        /// <returns>the default namespace</returns>
        internal virtual String DefaultNamespace() {
            return Org.Jsoup.Parser.Parser.NamespaceHtml;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual TagSet DefaultTagSet() {
            return TagSet.Html();
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Called by implementing TreeBuilders when a node has been inserted.</summary>
        /// <remarks>
        /// Called by implementing TreeBuilders when a node has been inserted. This implementation includes optionally tracking
        /// the source range of the node.  @param node the node that was just inserted
        /// </remarks>
        internal virtual void OnNodeInserted(Node node) {
            TrackNodePosition(node, true);
            if (nodeListener != null) {
                nodeListener.Head(node, stack.Count);
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Called by implementing TreeBuilders when a node is explicitly closed.</summary>
        /// <remarks>
        /// Called by implementing TreeBuilders when a node is explicitly closed. This implementation includes optionally
        /// tracking the closing source range of the node.  @param node the node being closed
        /// </remarks>
        internal virtual void OnNodeClosed(Node node) {
            TrackNodePosition(node, false);
            if (nodeListener != null) {
                nodeListener.Tail(node, stack.Count);
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void TrackNodePosition(Node node, bool isStart) {
            if (!trackSourceRange) {
                return;
            }
            if (isStart && node.SourceRange().IsTracked()) {
                return;
            }
            // recreated nodes retain the position of their originating token
            if (!isStart && node is Element && ((Element)node).EndSourceRange().IsTracked()) {
                return;
            }
            // an element's first close is its source close
            Token token = currentToken;
            int startPos = token.StartPos();
            int endPos = token.EndPos();
            // handle implicit element open / closes.
            if (node is Element) {
                Element el = (Element)node;
                if (token.IsEOF()) {
                    startPos = endPos = reader.Pos();
                }
                else {
                    if (isStart) {
                        // opening tag
                        if (!token.IsStartTag() || !el.NormalName().Equals(token.AsStartTag().normalName)) {
                            endPos = startPos;
                        }
                    }
                    else {
                        // closing tag
                        if (!el.Tag().IsEmpty() && !el.Tag().IsSelfClosing()) {
                            if (!token.IsEndTag() || !el.NormalName().Equals(token.AsEndTag().normalName)) {
                                endPos = startPos;
                            }
                        }
                    }
                }
            }
            if (isStart) {
                NodeInternals.SourceRange(node, LineMap(), startPos, endPos);
            }
            else {
                if (node is Element) {
                    NodeInternals.EndSourceRange((Element)node, LineMap(), startPos, endPos);
                }
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Internal method, used by parser tokens to attach source ranges to Nodes and Attributes.</summary>
        internal virtual Org.Jsoup.Internal.LineMap LineMap() {
            System.Diagnostics.Debug.Assert(lineMap != null);
            return lineMap;
        }
//\endcond

        public TreeBuilder() {
            end = new Token.EndTag(this);
        }
    }
}
