/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using System.IO;
using Org.Jsoup.Helper;
using Org.Jsoup.Internal;
using Org.Jsoup.Nodes;
using static Org.Jsoup.Parser.Parser;

namespace Org.Jsoup.Parser {
    /// <summary>HTML Tree Builder; creates a DOM from Tokens.</summary>
    public class HtmlTreeBuilder : TreeBuilder {
//\cond DO_NOT_DOCUMENT
        internal static readonly String[] TagMathMlTextIntegration = new String[] { "mi", "mn", "mo", "ms", "mtext"
             };
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static readonly String[] TagSvgHtmlIntegration = new String[] { "desc", "foreignObject", "title" };
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static readonly String[] TagFormListed = new String[] { "button", "fieldset", "input", "keygen", 
            "object", "output", "select", "textarea" };
//\endcond

        [System.ObsoleteAttribute(@"Not used anymore; configure parser depth via Parser.SetMaxDepth(int) . Will be removed in jsoup 1.24.1."
            )]
        public const int MaxScopeSearchDepth = 100;

        private HtmlTreeBuilderState state;

        // the current state
        private HtmlTreeBuilderState originalState;

        // original / marked state
        private bool baseUriSetFromDoc;

        private Element headElement;

        // the current head element
        private FormElement formElement;

        // the current form element
        private Element contextElement;

//\cond DO_NOT_DOCUMENT
        // fragment parse root; shallow copy of context, may be null during fragment parsing
        internal List<Element> formattingElements;
//\endcond

        // active (open) formatting elements
        private List<HtmlTreeBuilderState> tmplInsertMode;

        // stack of Template Insertion modes
        private HtmlTreeBuilder.NoscriptState noscriptState;

        // active noscript island state
        private IList<Token.Character> pendingTableCharacters;

        // chars in table to be shifted out
        private Token.EndTag emptyEnd;

        // reused empty end tag
        private bool framesetOk;

        // if ok to go into frameset
        private bool fosterInserts;

        // if next inserts should be fostered
        private bool fragmentParsing;

//\cond DO_NOT_DOCUMENT
        // if parsing a fragment of html
        internal override ParseSettings DefaultSettings() {
            return ParseSettings.htmlDefault;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal override TreeBuilder NewInstance() {
            return new HtmlTreeBuilder();
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal override void InitialiseParse(TextReader input, String baseUri, Org.Jsoup.Parser.Parser parser) {
            base.InitialiseParse(input, baseUri, parser);
            // this is a bit mucky. todo - probably just create new parser objects to ensure all reset.
            state = HtmlTreeBuilderState.Initial;
            originalState = null;
            baseUriSetFromDoc = false;
            headElement = null;
            formElement = null;
            contextElement = null;
            formattingElements = new List<Element>();
            tmplInsertMode = new List<HtmlTreeBuilderState>();
            noscriptState = null;
            pendingTableCharacters = new List<Token.Character>();
            emptyEnd = new Token.EndTag(this);
            framesetOk = true;
            fosterInserts = false;
            fragmentParsing = false;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal override void InitialiseParseFragment(Element context) {
            // context may be null
            state = HtmlTreeBuilderState.Initial;
            fragmentParsing = true;
            if (context != null) {
                String contextName = context.NormalName();
                contextElement = (Element)new Element(context.Tag(), baseUri);
                contextElement.Attributes().AddAll(context.Attributes());
                if (context.OwnerDocument() != null) {
                    // quirks setup:
                    doc.GetQuirksMode(context.OwnerDocument().GetQuirksMode());
                }
                // initialise the tokeniser state
                Org.Jsoup.Parser.Tag contextTag = contextElement.Tag();
                bool htmlContext = NamespaceHtml.Equals(contextTag.Namespace());
                TokeniserState contextState = contextTag.TextState();
                // style, xmp, title, textarea, etc; or custom
                if (contextState == null) {
                    contextState = TokeniserState.Data;
                }
                switch (contextName) {
                    case "script": {
                        if (htmlContext) {
                            contextState = TokeniserState.ScriptData;
                        }
                        else {
                            if (NamespaceSvg.Equals(contextTag.Namespace())) {
                                // svg script enters script data during document parsing, but fragments start in data so markup creates svg children
                                contextState = TokeniserState.Data;
                            }
                        }
                        break;
                    }

                    case "plaintext": {
                        if (htmlContext) {
                            contextState = TokeniserState.PLAINTEXT;
                        }
                        break;
                    }

                    case "template": {
                        if (htmlContext) {
                            contextState = TokeniserState.Data;
                            PushTemplateMode(HtmlTreeBuilderState.InTemplate);
                        }
                        break;
                    }
                }
                tokeniser.Transition(contextState);
                doc.AppendChild(contextElement);
                Push((Element)contextElement);
                ResetInsertionMode();
                // setup form element to nearest form on context (up ancestor chain). ensures form controls are associated
                // with form correctly
                Element formSearch = context;
                while (formSearch != null) {
                    if (formSearch is FormElement) {
                        formElement = (FormElement)(FormElement)formSearch;
                        break;
                    }
                    formSearch = (Element)((Element)formSearch.Parent());
                }
                if (htmlContext && contextName.Equals("noscript")) {
                    EnterNoscript((Element)contextElement);
                }
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal override IList<Node> CompleteParseFragment() {
            if (contextElement != null) {
                // depending on context and the input html, content may have been added outside of the root el
                // e.g. context=p, input=div, the div will have been pushed out.
                IList<Node> nodes = contextElement.SiblingNodes();
                if (!iText.Sharpen.Runtime.JavaList.IsEmpty(nodes)) {
                    contextElement.InsertChildren(-1, nodes);
                }
                return contextElement.ChildNodes();
            }
            else {
                return doc.ChildNodes();
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal override bool Process(Token token) {
            if (noscriptState != null && state != HtmlTreeBuilderState.Text) {
                return ProcessNoscriptToken(token);
            }
            HtmlTreeBuilderState dispatch = UseCurrentOrForeignInsert(token) ? this.state : HtmlTreeBuilderState.ForeignContent;
            return dispatch.Process(token, this);
        }
//\endcond

        /// <summary>Handles tokens in a noscript island as plain contained markup.</summary>
        /// <remarks>
        /// Handles tokens in a noscript island as plain contained markup. This diverges from the spec intentionally so that
        /// content is available in the DOM and round-trip serializable, but errant content won't change the parser's context
        /// (e.g. an `a` won't kick out of InHead).
        /// </remarks>
        private bool ProcessNoscriptToken(Token token) {
            switch (token.type) {
                case Token.TokenType.StartTag: {
                    return InsertNoscriptStartTag(token.AsStartTag());
                }

                case Token.TokenType.EndTag: {
                    return CloseNoscriptEndTag(token.AsEndTag());
                }

                case Token.TokenType.Comment: {
                    InsertCommentNode(token.AsComment());
                    return true;
                }

                case Token.TokenType.Character: {
                    Token.Character character = token.AsCharacter();
                    InsertCharacterNode(character);
                    if (!StringUtil.IsBlank((String)character.GetData())) {
                        FramesetOk(false);
                    }
                    return true;
                }

                case Token.TokenType.Doctype: {
                    Error(state);
                    return false;
                }

                case Token.TokenType.EOF: {
                    Error(state);
                    EndNoscript();
                    return Process(token);
                }

                default: {
                    Validate.Wtf("Unexpected state: " + token.type);
                    // XmlDecl only in XmlTreeBuilder
                    return false;
                }
            }
        }

        /// <summary>Inserts a start tag inside a noscript island as plain markup.</summary>
        private bool InsertNoscriptStartTag(Token.StartTag start) {
            TokeniserState textState = TagFor(start).TextState();
            Element el = InsertElementFor(start);
            if (textState != null) {
                // plaintext is intentionally not TagSet-driven and remains plain fallback markup.
                if (start.IsSelfClosing()) {
                    if (CurrentElement() == el) {
                        Pop();
                    }
                }
                else {
                    tokeniser.Transition(textState);
                    MarkInsertionMode();
                    Transition(HtmlTreeBuilderState.Text);
                }
            }
            FramesetOk(false);
            return true;
        }

        /// <summary>Closes an island element if it matches above the current noscript boundary.</summary>
        private bool CloseNoscriptEndTag(Token.EndTag end) {
            String name = end.NormalName();
            HtmlTreeBuilder.NoscriptState island = Validate.ExpectNotNull((HtmlTreeBuilder.NoscriptState)noscriptState
                , "Bug: noscript end tag processed with no island state");
            if (name.Equals("noscript") && island.boundary != contextElement) {
                EndNoscript();
                return true;
            }
            if (!InNoscriptScope(name)) {
                Error(state);
                return false;
            }
            if (!CurrentElementIs(name)) {
                Error(state);
            }
            PopStackToClose(name);
            return true;
        }

//\cond DO_NOT_DOCUMENT
        internal virtual bool UseCurrentOrForeignInsert(Token token) {
            // https://html.spec.whatwg.org/multipage/parsing.html#tree-construction
            // If the stack of open elements is empty
            if (iText.Sharpen.Runtime.JavaList.IsEmpty(stack)) {
                return true;
            }
            Element el = CurrentElement();
            String ns = el.Tag().Namespace();
            // If the adjusted current node is an element in the HTML namespace
            if (NamespaceHtml.Equals(ns)) {
                return true;
            }
            // If the adjusted current node is a MathML text integration point and the token is a start tag whose tag name is neither "mglyph" nor "malignmark"
            // If the adjusted current node is a MathML text integration point and the token is a character token
            if (IsMathmlTextIntegration(el)) {
                if (token.IsStartTag() && !"mglyph".Equals(token.AsStartTag().normalName) && !"malignmark".Equals(token.AsStartTag
                    ().normalName)) {
                    return true;
                }
                if (token.IsCharacter()) {
                    return true;
                }
            }
            // If the adjusted current node is a MathML annotation-xml element and the token is a start tag whose tag name is "svg"
            if (Org.Jsoup.Parser.Parser.NamespaceMathml.Equals(ns) && el.NameIs("annotation-xml") && token.IsStartTag(
                ) && "svg".Equals(token.AsStartTag().normalName)) {
                return true;
            }
            // If the adjusted current node is an HTML integration point and the token is a start tag
            // If the adjusted current node is an HTML integration point and the token is a character token
            if (IsHtmlIntegration(el) && (token.IsStartTag() || token.IsCharacter())) {
                return true;
            }
            // If the token is an end-of-file token
            return token.IsEOF();
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static bool IsMathmlTextIntegration(Element el) {
            /*
            A node is a MathML text integration point if it is one of the following elements:
            A MathML mi element
            A MathML mo element
            A MathML mn element
            A MathML ms element
            A MathML mtext element
            */
            return (Org.Jsoup.Parser.Parser.NamespaceMathml.Equals(el.Tag().Namespace()) && StringUtil.InSorted(el.NormalName
                (), TagMathMlTextIntegration));
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static bool IsHtmlIntegration(Element el) {
            /*
            A node is an HTML integration point if it is one of the following elements:
            A MathML annotation-xml element whose start tag token had an attribute with the name "encoding" whose value was an ASCII case-insensitive match for the string "text/html"
            A MathML annotation-xml element whose start tag token had an attribute with the name "encoding" whose value was an ASCII case-insensitive match for the string "application/xhtml+xml"
            An SVG foreignObject element
            An SVG desc element
            An SVG title element
            */
            if (Org.Jsoup.Parser.Parser.NamespaceMathml.Equals(el.Tag().Namespace()) && el.NameIs("annotation-xml")) {
                String encoding = Normalizer.Normalize(el.Attr("encoding"));
                if (encoding.Equals("text/html") || encoding.Equals("application/xhtml+xml")) {
                    return true;
                }
            }
            // note using .tagName for case-sensitive hit here of foreignObject
            return Org.Jsoup.Parser.Parser.NamespaceSvg.Equals(el.Tag().Namespace()) && StringUtil.In(el.TagName(), TagSvgHtmlIntegration
                );
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual bool Process(Token token, HtmlTreeBuilderState state) {
            return state.Process(token, this);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void Transition(HtmlTreeBuilderState state) {
            this.state = state;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual HtmlTreeBuilderState State() {
            return state;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void MarkInsertionMode() {
            originalState = state;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual HtmlTreeBuilderState OriginalState() {
            return originalState;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void FramesetOk(bool framesetOk) {
            this.framesetOk = framesetOk;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual bool FramesetOk() {
            return framesetOk;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual Document GetDocument() {
            return doc;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual String GetBaseUri() {
            return baseUri;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void MaybeSetBaseUri(Element @base) {
            if (baseUriSetFromDoc) {
                // only listen to the first <base href> in parse
                return;
            }
            String href = @base.AbsUrl("href");
            if (href.Length != 0) {
                // ignore <base target> etc
                baseUri = href;
                baseUriSetFromDoc = true;
                doc.SetBaseUri(href);
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        // set on the doc so doc.createElement(Tag) will get updated base, and to update all descendants
        internal virtual bool IsFragmentParsing() {
            return fragmentParsing;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void Error(HtmlTreeBuilderState state) {
            if (parser.GetErrors().CanAddError()) {
                iText.Sharpen.Runtime.JavaList.Add(parser.GetErrors(), new ParseError(reader, "Unexpected %s token [%s] when in state [%s]"
                    , currentToken.GetTokenType(), currentToken, state));
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual Element CreateElementFor(Token.StartTag startTag, String @namespace, bool forcePreserveCase
            ) {
            // dedupe and normalize the attributes:
            Org.Jsoup.Nodes.Attributes attributes = startTag.attributes;
            if (attributes != null && !attributes.IsEmpty()) {
                if (!forcePreserveCase) {
                    settings.NormalizeAttributes(attributes);
                }
                int dupes = attributes.Deduplicate(settings);
                if (dupes > 0) {
                    Error("Dropped duplicate attribute(s) in tag [%s]", startTag.normalName);
                }
                startTag.FinaliseAttributeRanges(forcePreserveCase ? ParseSettings.preserveCase : settings);
            }
            Org.Jsoup.Parser.Tag tag = TagFor(startTag.Name(), (String)startTag.normalName, @namespace, forcePreserveCase
                 ? ParseSettings.preserveCase : settings);
            return (tag.NormalName().Equals("form")) ? new FormElement(tag, null, attributes) : new Element(tag, null, 
                attributes);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Inserts an HTML element for the given tag</summary>
        internal virtual Element InsertElementFor(Token.StartTag startTag) {
            Element el = CreateElementFor(startTag, NamespaceHtml, false);
            DoInsertElement(el);
            // handle self-closing tags. when the spec expects an empty (void) tag, will directly hit insertEmpty, so won't generate this fake end tag.
            if (startTag.IsSelfClosing()) {
                Org.Jsoup.Parser.Tag tag = el.Tag();
                tag.SetSeenSelfClose();
                // can infer output if in xml syntax
                if (tag.IsEmpty()) {
                }
                else {
                    // treated as empty below; nothing further
                    if (tag.IsKnownTag() && tag.IsSelfClosing()) {
                        // ok, allow it. effectively a pop, but fiddles with the state. handles empty style, title etc which would otherwise leave us in data state
                        tokeniser.Transition(TokeniserState.Data);
                        // handles <script />, otherwise needs breakout steps from script data
                        tokeniser.Emit(((Token.Tag)emptyEnd.Reset()).Name(el.TagName()));
                    }
                    else {
                        // ensure we get out of whatever state we are in. emitted for yielded processing
                        // error it, and leave the inserted element on
                        tokeniser.Error("Tag [%s] cannot be self-closing; not a void tag", tag.NormalName());
                    }
                }
            }
            if (el.Tag().IsEmpty()) {
                Pop();
            }
            // custom void tags behave like built-in voids (no children, not left on the stack); known empty go via insertEmpty
            return el;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Inserts a foreign element.</summary>
        /// <remarks>Inserts a foreign element. Preserves the case of the tag name and of the attributes.</remarks>
        internal virtual Element InsertForeignElementFor(Token.StartTag startTag, String @namespace) {
            Element el = CreateElementFor(startTag, @namespace, true);
            DoInsertElement(el);
            if (startTag.IsSelfClosing()) {
                // foreign els are OK to self-close
                el.Tag().SetSeenSelfClose();
                // remember this is self-closing for output
                Pop();
            }
            return el;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual Element InsertEmptyElementFor(Token.StartTag startTag) {
            Element el = CreateElementFor(startTag, NamespaceHtml, false);
            DoInsertElement(el);
            Pop();
            return el;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual FormElement InsertFormElement(Token.StartTag startTag, bool onStack, bool checkTemplateStack
            ) {
            FormElement el = (FormElement)CreateElementFor(startTag, NamespaceHtml, false);
            if (checkTemplateStack) {
                if (!OnStack("template")) {
                    SetFormElement((FormElement)el);
                }
            }
            else {
                SetFormElement((FormElement)el);
            }
            DoInsertElement(el);
            if (!onStack) {
                Pop();
            }
            return el;
        }
//\endcond

        /// <summary>Inserts the Element onto the stack.</summary>
        /// <remarks>
        /// Inserts the Element onto the stack. All element inserts must run through this method. Performs any general
        /// tests on the Element before insertion.
        /// </remarks>
        /// <param name="el">the Element to insert and make the current element</param>
        private void DoInsertElement(Element el) {
            EnforceStackDepthLimit();
            if (formElement != null && el.Tag().@namespace.Equals(NamespaceHtml) && StringUtil.InSorted(el.NormalName(
                ), TagFormListed)) {
                formElement.AddElement(el);
            }
            // connect form controls to their form element
            // in HTML, the xmlns attribute if set must match what the parser set the tag's namespace to
            if (parser.GetErrors().CanAddError() && el.HasAttr("xmlns") && !el.Attr("xmlns").Equals(el.Tag().Namespace
                ())) {
                Error("Invalid xmlns attribute [%s] on tag [%s]", el.Attr("xmlns"), el.TagName());
            }
            Element target = CurrentElOrDoc();
            if (IsFosterInserts() && StringUtil.InSorted(target.NormalName(), HtmlTreeBuilderState.Constants.InTableFoster
                )) {
                InsertInFosterParent(el);
            }
            else {
                target.AppendChild(el);
            }
            Push(el);
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Inserts a comment into the current element, or the document when there is none.</summary>
        internal virtual void InsertCommentNode(Token.Comment token) {
            InsertCommentNode(token, CurrentElOrDoc());
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Inserts a comment into the supplied target.</summary>
        internal virtual void InsertCommentNode(Token.Comment token, Element target) {
            Comment node = new Comment(token.GetData());
            target.AppendChild(node);
            OnNodeInserted(node);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Inserts the provided character token into the current element, or the document when there is none.
        ///     </summary>
        internal virtual void InsertCharacterNode(Token.Character characterToken) {
            InsertCharacterNode(characterToken, false);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Inserts the provided character token into the current element, or the document when there is none.
        ///     </summary>
        /// <remarks>
        /// Inserts the provided character token into the current element, or the document when there is none.
        /// The tokenizer will have already raised precise character errors.
        /// </remarks>
        /// <param name="characterToken">the character token to insert</param>
        /// <param name="replace">
        /// if true, replaces any null chars in the data with the replacement char (U+FFFD). If false, removes
        /// null chars.
        /// </param>
        internal virtual void InsertCharacterNode(Token.Character characterToken, bool replace) {
            characterToken.NormalizeNulls(replace);
            Element el = CurrentElOrDoc();
            InsertCharacterToElement(characterToken, el);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Inserts the provided character token into the provided element.</summary>
        internal virtual void InsertCharacterToElement(Token.Character characterToken, Element el) {
            Node node;
            String data = characterToken.GetData();
            if (characterToken.IsCData()) {
                node = new CDataNode(data);
            }
            else {
                if (el.Tag().Is(Org.Jsoup.Parser.Tag.Data)) {
                    node = new DataNode(data);
                }
                else {
                    node = new TextNode(data);
                }
            }
            el.AppendChild(node);
            // doesn't use insertNode, because we don't foster these
            OnNodeInserted(node);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual List<Element> GetStack() {
            return stack;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual bool OnStack(Element el) {
            return stack.Contains(el);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Checks if there is an HTML element with the given name on the stack.</summary>
        internal virtual bool OnStack(String elName) {
            return GetFromStack(elName) != null;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Checks if there is an HTML element with the given name above the synthetic fragment context.</summary>
        internal virtual bool OnStackAboveContext(String elName) {
            Element el = GetFromStack(elName);
            return el != null && el != contextElement;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Gets the nearest (lowest) HTML element with the given name from the stack.</summary>
        internal virtual Element GetFromStack(String elName) {
            for (int pos = stack.Count - 1; pos >= 0; pos--) {
                Element next = stack[pos];
                if (next.ElementIs(elName, NamespaceHtml)) {
                    return next;
                }
            }
            return null;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual bool RemoveFromStack(Element el) {
            for (int pos = stack.Count - 1; pos >= 0; pos--) {
                Element next = stack[pos];
                if (next == el) {
                    iText.Sharpen.Runtime.JavaList.RemoveAt(stack, pos);
                    OnNodeClosed(el);
                    return true;
                }
            }
            return false;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal override void OnStackPrunedForDepth(Element element) {
            // handle other effects of popping to keep state correct
            if (element == headElement) {
                headElement = null;
            }
            if (element == formElement) {
                SetFormElement(null);
            }
            RemoveFromActiveFormattingElements(element);
            if (element.NameIs("template")) {
                ClearFormattingElementsToLastMarker();
                if (TemplateModeSize() > 0) {
                    PopTemplateMode();
                }
                ResetInsertionMode();
            }
            else {
                if (noscriptState != null && element == noscriptState.boundary) {
                    RestoreNoscriptState();
                }
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Pops the stack until the given HTML element is removed.</summary>
        internal virtual Element PopStackToClose(String elName) {
            for (int pos = stack.Count - 1; pos >= 0; pos--) {
                Element el = Pop();
                if (el.ElementIs(elName, NamespaceHtml)) {
                    return el;
                }
            }
            return null;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Pops the stack until an element with the supplied name is removed, irrespective of namespace.</summary>
        internal virtual Element PopStackToCloseAnyNamespace(String elName) {
            for (int pos = stack.Count - 1; pos >= 0; pos--) {
                Element el = Pop();
                if (el.NameIs(elName)) {
                    return el;
                }
            }
            return null;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Pops the stack until one of the given HTML elements is removed.</summary>
        internal virtual void PopStackToClose(params String[] elNames) {
            // elnames is sorted, comes from Constants
            for (int pos = stack.Count - 1; pos >= 0; pos--) {
                Element el = Pop();
                if (StringUtil.InSorted(el.NormalName(), elNames) && NamespaceHtml.Equals(el.Tag().Namespace())) {
                    break;
                }
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void ClearStackToTableContext() {
            ClearStackToContext("table", "template");
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void ClearStackToTableBodyContext() {
            ClearStackToContext("tbody", "tfoot", "thead", "template");
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void ClearStackToTableRowContext() {
            ClearStackToContext("tr", "template");
        }
//\endcond

        /// <summary>Removes elements from the stack until one of the supplied HTML elements is removed.</summary>
        private void ClearStackToContext(params String[] nodeNames) {
            for (int pos = stack.Count - 1; pos >= 0; pos--) {
                Element next = stack[pos];
                if (NamespaceHtml.Equals(next.Tag().Namespace()) && (StringUtil.In(next.NormalName(), nodeNames) || next.NameIs
                    ("html"))) {
                    break;
                }
                else {
                    Pop();
                }
            }
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Gets the Element immediately above the supplied element on the stack.</summary>
        /// <remarks>
        /// Gets the Element immediately above the supplied element on the stack. Which due to adoption, may not necessarily be
        /// its parent.
        /// </remarks>
        /// <param name="el"/>
        /// <returns>the Element immediately above the supplied element, or null if there is no such element.</returns>
        internal virtual Element AboveOnStack(Element el) {
            if (!OnStack(el)) {
                return null;
            }
            for (int pos = stack.Count - 1; pos > 0; pos--) {
                Element next = stack[pos];
                if (next == el) {
                    return stack[pos - 1];
                }
            }
            return null;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void InsertOnStackAfter(Element after, Element @in) {
            int i = stack.LastIndexOf(after);
            if (i == -1) {
                Error("Did not find element on stack to insert after");
                iText.Sharpen.Runtime.JavaList.Add(stack, @in);
            }
            else {
                // may happen on particularly malformed inputs during adoption
                iText.Sharpen.Runtime.JavaList.Add(stack, i + 1, @in);
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void ReplaceOnStack(Element @out, Element @in) {
            ReplaceInQueue(stack, @out, @in);
        }
//\endcond

        private static void ReplaceInQueue(List<Element> queue, Element @out, Element @in) {
            int i = queue.LastIndexOf(@out);
            Validate.IsTrue(i != -1);
            queue[i] = @in;
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Reset the insertion mode by searching up the stack for an appropriate insertion mode.</summary>
        internal virtual bool ResetInsertionMode() {
            // https://html.spec.whatwg.org/multipage/parsing.html#the-insertion-mode
            HtmlTreeBuilderState origState = this.state;
            if (stack.Count == 0) {
                // nothing left of stack, just get to body
                Transition(HtmlTreeBuilderState.InBody);
            }
            for (int pos = stack.Count - 1; pos >= 0; pos--) {
                bool last = pos == 0;
                Element node = last && fragmentParsing ? contextElement : stack[pos];
                String name = node != null && NamespaceHtml.Equals(node.Tag().Namespace()) ? node.NormalName() : "";
                switch (name) {
                    case "select": {
                        Transition(HtmlTreeBuilderState.InSelect);
                        // todo - should loop up (with some limit) and check for table or template hits
                        goto LOOP_break;
                    }

                    case "td":
                    case "th": {
                        if (!last) {
                            Transition(HtmlTreeBuilderState.InCell);
                            goto LOOP_break;
                        }
                        break;
                    }

                    case "tr": {
                        Transition(HtmlTreeBuilderState.InRow);
                        goto LOOP_break;
                    }

                    case "tbody":
                    case "thead":
                    case "tfoot": {
                        Transition(HtmlTreeBuilderState.InTableBody);
                        goto LOOP_break;
                    }

                    case "caption": {
                        Transition(HtmlTreeBuilderState.InCaption);
                        goto LOOP_break;
                    }

                    case "colgroup": {
                        Transition(HtmlTreeBuilderState.InColumnGroup);
                        goto LOOP_break;
                    }

                    case "table": {
                        Transition(HtmlTreeBuilderState.InTable);
                        goto LOOP_break;
                    }

                    case "template": {
                        HtmlTreeBuilderState tmplState = CurrentTemplateMode();
                        Validate.NotNull(tmplState, "Bug: no template insertion mode on stack!");
                        Transition(tmplState);
                        goto LOOP_break;
                    }

                    case "head": {
                        if (!last) {
                            Transition(HtmlTreeBuilderState.InHead);
                            goto LOOP_break;
                        }
                        break;
                    }

                    case "body": {
                        Transition(HtmlTreeBuilderState.InBody);
                        goto LOOP_break;
                    }

                    case "frameset": {
                        Transition(HtmlTreeBuilderState.InFrameset);
                        goto LOOP_break;
                    }

                    case "html": {
                        Transition(headElement == null ? HtmlTreeBuilderState.BeforeHead : HtmlTreeBuilderState.AfterHead);
                        goto LOOP_break;
                    }
                }
                if (last) {
                    Transition(HtmlTreeBuilderState.InBody);
                    break;
                }
LOOP_continue: ;
            }
LOOP_break: ;
            return state != origState;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Places the body back onto the stack and moves to InBody, for cases in AfterBody / AfterAfterBody when more content comes
        ///     </summary>
        internal virtual void ResetBody() {
            if (!OnStack("body")) {
                iText.Sharpen.Runtime.JavaList.Add(stack, doc.Body());
            }
            // not onNodeInserted, as already seen
            Transition(HtmlTreeBuilderState.InBody);
        }
//\endcond

        /// <summary>Test if the target element is in the requested scope.</summary>
        private bool InSpecificScope(String targetName, int boundaryOptions) {
            // https://html.spec.whatwg.org/multipage/parsing.html#has-an-element-in-the-specific-scope
            for (int pos = stack.Count - 1; pos >= 0; pos--) {
                Element el = stack[pos];
                Org.Jsoup.Parser.Tag tag = el.Tag();
                if (NamespaceHtml.Equals(tag.Namespace()) && el.NormalName().Equals(targetName)) {
                    return true;
                }
                if (tag.HasParserOption(boundaryOptions)) {
                    return false;
                }
            }
            return false;
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Test if any heading element is in scope.</summary>
        internal virtual bool HasHeadingInScope() {
            for (int pos = stack.Count - 1; pos >= 0; pos--) {
                Element el = stack[pos];
                Org.Jsoup.Parser.Tag tag = el.Tag();
                if (NamespaceHtml.Equals(tag.Namespace()) && StringUtil.InSorted(el.NormalName(), HtmlTreeBuilderState.Constants
                    .Headings)) {
                    return true;
                }
                if (tag.HasParserOption(HtmlTagOptions.Scope)) {
                    return false;
                }
            }
            return false;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual bool InScope(String targetName) {
            return InSpecificScope(targetName, HtmlTagOptions.Scope);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual bool InListItemScope(String targetName) {
            return InSpecificScope(targetName, HtmlTagOptions.Scope | HtmlTagOptions.ListScope);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual bool InButtonScope(String targetName) {
            return InSpecificScope(targetName, HtmlTagOptions.Scope | HtmlTagOptions.ButtonScope);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual bool InTableScope(String targetName) {
            return InSpecificScope(targetName, HtmlTagOptions.TableScope);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual bool InSelectScope(String targetName) {
            for (int pos = stack.Count - 1; pos >= 0; pos--) {
                Element el = stack[pos];
                String elName = el.NormalName();
                if (elName.Equals(targetName)) {
                    return true;
                }
                // Select scope stops at the first element that is not option / optgroup.
                if (!el.Tag().HasParserOption(HtmlTagOptions.SelectScopeMember)) {
                    return false;
                }
            }
            return false;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        // nothing left on stack
        /// <summary>Tests if there is some element on the stack that is not in the provided set.</summary>
        internal virtual bool OnStackNot(String[] allowedTags) {
            for (int pos = stack.Count - 1; pos >= 0; pos--) {
                String elName = stack[pos].NormalName();
                if (!StringUtil.InSorted(elName, allowedTags)) {
                    return true;
                }
            }
            return false;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void SetHeadElement(Element headElement) {
            this.headElement = (Element)headElement;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual Element GetHeadElement() {
            return headElement;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual bool IsFosterInserts() {
            return fosterInserts;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void SetFosterInserts(bool fosterInserts) {
            this.fosterInserts = fosterInserts;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual FormElement GetFormElement() {
            return formElement;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void SetFormElement(FormElement formElement) {
            this.formElement = formElement;
        }
//\endcond

        private sealed class NoscriptState {
//\cond DO_NOT_DOCUMENT
            internal readonly Element boundary;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal readonly FormElement savedFormElement;
//\endcond

//\cond DO_NOT_DOCUMENT
            /// <summary>Captures parser state isolated by the active noscript island.</summary>
            internal NoscriptState(Element boundary, FormElement formElement) {
                this.boundary = boundary;
                this.savedFormElement = formElement;
            }
//\endcond
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Starts a noscript island, preserving parser-global state for restoration on close.</summary>
        internal virtual void StartNoscript(Token.StartTag startTag) {
            Element boundary = InsertElementFor(startTag);
            EnterNoscript(boundary);
        }
//\endcond

        /// <summary>Enters a noscript island around the provided boundary element.</summary>
        private void EnterNoscript(Element boundary) {
            noscriptState = (HtmlTreeBuilder.NoscriptState)new HtmlTreeBuilder.NoscriptState(boundary, formElement);
            // Fallback form elements should not leak through the parser form pointer.
            SetFormElement(null);
        }

        /// <summary>Tests if the named element is above the current noscript boundary.</summary>
        private bool InNoscriptScope(String name) {
            HtmlTreeBuilder.NoscriptState state = noscriptState;
            if (state == null) {
                return false;
            }
            for (int pos = stack.Count - 1; pos >= 0; pos--) {
                Element el = stack[pos];
                if (el == state.boundary) {
                    return false;
                }
                if (el.NameIs(name)) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>Closes the active noscript subtree and restores isolated parser state.</summary>
        private void EndNoscript() {
            HtmlTreeBuilder.NoscriptState state = Validate.ExpectNotNull((HtmlTreeBuilder.NoscriptState)noscriptState, 
                "Bug: noscript fallback closed with no island state");
            int boundary = NoscriptBoundaryIndex(state);
            if (boundary == -1) {
                Error(this.state);
                RestoreNoscriptState();
                return;
            }
            if (stack[stack.Count - 1] != state.boundary) {
                Error(this.state);
            }
            while (stack.Count > boundary) {
                Pop();
            }
            RestoreNoscriptState();
        }

        /// <summary>Finds the active noscript boundary on the stack by identity.</summary>
        private int NoscriptBoundaryIndex(HtmlTreeBuilder.NoscriptState state) {
            for (int pos = stack.Count - 1; pos >= 0; pos--) {
                if (stack[pos] == state.boundary) {
                    return pos;
                }
            }
            return -1;
        }

        /// <summary>Restores parser-global state from the active noscript island.</summary>
        private void RestoreNoscriptState() {
            HtmlTreeBuilder.NoscriptState state = Validate.ExpectNotNull((HtmlTreeBuilder.NoscriptState)noscriptState, 
                "Bug: no noscript island state to restore");
            noscriptState = null;
            SetFormElement(state.savedFormElement);
        }

//\cond DO_NOT_DOCUMENT
        internal virtual void ResetPendingTableCharacters() {
            pendingTableCharacters.Clear();
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual IList<Token.Character> GetPendingTableCharacters() {
            return pendingTableCharacters;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void AddPendingTableCharacters(Token.Character c) {
            // make a copy of the token to maintain its state (as Tokens are otherwise reset)
            Token.Character copy = new Token.Character(c);
            iText.Sharpen.Runtime.JavaList.Add(pendingTableCharacters, copy);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>
        /// 13.2.6.3 Closing elements that have implied end tags
        /// When the steps below require the UA to generate implied end tags, then, while the current node is a dd element, a dt element, an li element, an optgroup element, an option element, a p element, an rb element, an rp element, an rt element, or an rtc element, the UA must pop the current node off the stack of open elements.
        /// </summary>
        /// <remarks>
        /// 13.2.6.3 Closing elements that have implied end tags
        /// When the steps below require the UA to generate implied end tags, then, while the current node is a dd element, a dt element, an li element, an optgroup element, an option element, a p element, an rb element, an rp element, an rt element, or an rtc element, the UA must pop the current node off the stack of open elements.
        /// If a step requires the UA to generate implied end tags but lists an element to exclude from the process, then the UA must perform the above steps as if that element was not in the above list.
        /// When the steps below require the UA to generate all implied end tags thoroughly, then, while the current node is a caption element, a colgroup element, a dd element, a dt element, an li element, an optgroup element, an option element, a p element, an rb element, an rp element, an rt element, an rtc element, a tbody element, a td element, a tfoot element, a th element, a thead element, or a tr element, the UA must pop the current node off the stack of open elements.
        /// </remarks>
        /// <param name="excludeTag">
        /// If a step requires the UA to generate implied end tags but lists an element to exclude from the
        /// process, then the UA must perform the above steps as if that element was not in the above list.
        /// </param>
        internal virtual void GenerateImpliedEndTags(String excludeTag) {
            while (HasCurrentElement() && CurrentElement().Tag().HasParserOption(HtmlTagOptions.ImpliedEnd)) {
                if (excludeTag != null && CurrentElementIs(excludeTag)) {
                    break;
                }
                Pop();
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void GenerateImpliedEndTags() {
            GenerateImpliedEndTags(false);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Pops HTML elements off the stack according to the implied end tag rules</summary>
        /// <param name="thorough">if we are thorough (includes table elements etc) or not</param>
        internal virtual void GenerateImpliedEndTags(bool thorough) {
            int option = thorough ? HtmlTagOptions.ThoroughImpliedEnd : HtmlTagOptions.ImpliedEnd;
            while (true) {
                if (!HasCurrentElement()) {
                    break;
                }
                Org.Jsoup.Parser.Tag tag = CurrentElement().Tag();
                if (!tag.HasParserOption(option)) {
                    break;
                }
                Pop();
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void CloseElement(String name) {
            GenerateImpliedEndTags(name);
            if (!CurrentElementIs(name)) {
                Error(State());
            }
            PopStackToClose(name);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static bool IsSpecial(Element el) {
            return el.Tag().HasParserOption(HtmlTagOptions.Special);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual Element LastFormattingElement() {
            return formattingElements.Count > 0 ? formattingElements[formattingElements.Count - 1] : null;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual int PositionOfElement(Element el) {
            for (int i = 0; i < formattingElements.Count; i++) {
                if (el == formattingElements[i]) {
                    return i;
                }
            }
            return -1;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual Element RemoveLastFormattingElement() {
            int size = formattingElements.Count;
            if (size > 0) {
                return iText.Sharpen.Runtime.JavaList.RemoveAt(formattingElements, size - 1);
            }
            else {
                return null;
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        // active formatting elements
        internal virtual void PushActiveFormattingElements(Element @in) {
            CheckActiveFormattingElements(@in);
            iText.Sharpen.Runtime.JavaList.Add(formattingElements, @in);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void PushWithBookmark(Element @in, int bookmark) {
            CheckActiveFormattingElements(@in);
            // catch any range errors and assume bookmark is incorrect - saves a redundant range check.
            try {
                iText.Sharpen.Runtime.JavaList.Add(formattingElements, bookmark, @in);
            }
            catch (ArgumentOutOfRangeException) {
                iText.Sharpen.Runtime.JavaList.Add(formattingElements, @in);
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void CheckActiveFormattingElements(Element @in) {
            int numSeen = 0;
            int size = formattingElements.Count - 1;
            int ceil = size - maxUsedFormattingElements;
            if (ceil < 0) {
                ceil = 0;
            }
            for (int pos = size; pos >= ceil; pos--) {
                Element el = formattingElements[pos];
                if (el == null) {
                    // marker
                    break;
                }
                if (IsSameFormattingElement(@in, el)) {
                    numSeen++;
                }
                if (numSeen == 3) {
                    iText.Sharpen.Runtime.JavaList.RemoveAt(formattingElements, pos);
                    break;
                }
            }
        }
//\endcond

        private static bool IsSameFormattingElement(Element a, Element b) {
            // same if: same namespace, tag, and attributes. Element.equals only checks tag, might in future check children
            return a.NormalName().Equals(b.NormalName()) && 
                        // a.namespace().equals(b.namespace()) &&
                        a.Attributes().Equals(b.Attributes());
        }

//\cond DO_NOT_DOCUMENT
        // todo: namespaces
        internal virtual void ReconstructFormattingElements() {
            Element last = LastFormattingElement();
            if (last == null || OnStack(last)) {
                return;
            }
            Element entry = last;
            int size = formattingElements.Count;
            int ceil = size - maxUsedFormattingElements;
            if (ceil < 0) {
                ceil = 0;
            }
            int pos = size - 1;
            bool skip = false;
            while (true) {
                if (pos == ceil) {
                    // step 4. if none before, skip to 8
                    skip = true;
                    break;
                }
                entry = formattingElements[--pos];
                // step 5. one earlier than entry
                if (entry == null || OnStack(entry)) {
                    // step 6 - neither marker nor on stack
                    break;
                }
            }
            // jump to 8, else continue back to 4
            while (true) {
                if (!skip) {
                    // step 7: on later than entry
                    entry = formattingElements[++pos];
                }
                Validate.NotNull(entry);
                // should not occur, as we break at last element
                // 8. create new element from element, 9 insert into current node, onto stack
                skip = false;
                // can only skip increment from 4.
                Element newEl = RecreateElement(entry);
                DoInsertElement(newEl);
                // 10. replace entry with new entry
                formattingElements[pos] = newEl;
                // 11
                if (pos == size - 1) {
                    // if not last entry in list, jump to 7
                    break;
                }
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Copies an element's originating source ranges, ready to track a new close.</summary>
        internal virtual Element RecreateElement(Element source) {
            Element element = new Element(source.Tag(), null, source.Attributes().Clone());
            NodeInternals.ClearEndSourceRange(element);
            return element;
        }
//\endcond

        private const int maxUsedFormattingElements = 12;

//\cond DO_NOT_DOCUMENT
        // limit how many elements get recreated
        internal virtual void ClearFormattingElementsToLastMarker() {
            while (!iText.Sharpen.Runtime.JavaList.IsEmpty(formattingElements)) {
                Element el = RemoveLastFormattingElement();
                if (el == null) {
                    break;
                }
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void RemoveFromActiveFormattingElements(Element el) {
            for (int pos = formattingElements.Count - 1; pos >= 0; pos--) {
                Element next = formattingElements[pos];
                if (next == el) {
                    iText.Sharpen.Runtime.JavaList.RemoveAt(formattingElements, pos);
                    break;
                }
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual bool IsInActiveFormattingElements(Element el) {
            return formattingElements.Contains(el);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual Element GetActiveFormattingElement(String nodeName) {
            for (int pos = formattingElements.Count - 1; pos >= 0; pos--) {
                Element next = formattingElements[pos];
                if (next == null) {
                    // scope marker
                    break;
                }
                else {
                    if (next.NameIs(nodeName)) {
                        return next;
                    }
                }
            }
            return null;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void ReplaceActiveFormattingElement(Element @out, Element @in) {
            ReplaceInQueue(formattingElements, @out, @in);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void InsertMarkerToFormattingElements() {
            iText.Sharpen.Runtime.JavaList.Add(formattingElements, null);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void InsertInFosterParent(Node @in) {
            Element fosterParent;
            Element lastTable = GetFromStack("table");
            bool isLastTableParent = false;
            if (lastTable != null) {
                if (((Element)lastTable.Parent()) != null) {
                    fosterParent = (Element)((Element)lastTable.Parent());
                    isLastTableParent = true;
                }
                else {
                    fosterParent = (Element)AboveOnStack(lastTable);
                }
            }
            else {
                // no table == frag
                fosterParent = stack[0];
            }
            if (isLastTableParent) {
                Validate.NotNull(lastTable);
                // last table cannot be null by this point.
                lastTable.Before(@in);
            }
            else {
                fosterParent.AppendChild(@in);
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        // Template Insertion Mode stack
        internal virtual void PushTemplateMode(HtmlTreeBuilderState state) {
            iText.Sharpen.Runtime.JavaList.Add(tmplInsertMode, state);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual HtmlTreeBuilderState PopTemplateMode() {
            if (tmplInsertMode.Count > 0) {
                return iText.Sharpen.Runtime.JavaList.RemoveAt(tmplInsertMode, tmplInsertMode.Count - 1);
            }
            else {
                return null;
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual int TemplateModeSize() {
            return tmplInsertMode.Count;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual HtmlTreeBuilderState CurrentTemplateMode() {
            return (tmplInsertMode.Count > 0) ? tmplInsertMode[tmplInsertMode.Count - 1] : null;
        }
//\endcond

        public override String ToString() {
            return "TreeBuilder{" + "currentToken=" + currentToken + ", state=" + state + ", currentElement=" + (HasCurrentElement
                () ? (Object)CurrentElement() : "none") + '}';
        }
    }
}
