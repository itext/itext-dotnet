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
using Org.Jsoup.Select;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Parser {
    /// <summary>
    /// Use the
    /// <c>XmlTreeBuilder</c>
    /// when you want to parse XML without any of the HTML DOM rules being applied to the
    /// document.
    /// </summary>
    /// <remarks>
    /// Use the
    /// <c>XmlTreeBuilder</c>
    /// when you want to parse XML without any of the HTML DOM rules being applied to the
    /// document.
    /// <para />Usage example:
    /// <c>Document xmlDoc = Jsoup.parse(html, baseUrl, Parser.xmlParser());</c>
    /// 
    /// </remarks>
    /// <author>Jonathan Hedley</author>
    public class XmlTreeBuilder : TreeBuilder {
//\cond DO_NOT_DOCUMENT
        internal readonly NamespaceBindings namespaceBindings = new NamespaceBindings();
//\endcond

//\cond DO_NOT_DOCUMENT
        internal override ParseSettings DefaultSettings() {
            return ParseSettings.preserveCase;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal override void InitialiseParse(TextReader input, String baseUri, Org.Jsoup.Parser.Parser parser) {
            base.InitialiseParse(input, baseUri, parser);
            doc.GetOutputSettings().GetSyntax(Document.OutputSettings.Syntax.xml).EscapeMode(Entities.EscapeMode.xhtml
                ).PrettyPrint(false);
            // as XML, we don't understand what whitespace is significant or not
            namespaceBindings.Clear();
            namespaceBindings.Put("xml", Org.Jsoup.Parser.Parser.NamespaceXml);
            namespaceBindings.Put("", Org.Jsoup.Parser.Parser.NamespaceXml);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal override void InitialiseParseFragment(Element context) {
            base.InitialiseParseFragment(context);
            if (context == null) {
                return;
            }
            // transition to the tag's text state if available
            TokeniserState textState = context.Tag().TextState();
            if (textState != null) {
                tokeniser.Transition(textState);
            }
            // establish the fragment's base namespace scope from the context and its ancestors, top down
            Elements chain = context.Parents();
            iText.Sharpen.Runtime.JavaList.Add(chain, 0, context);
            for (int i = chain.Count - 1; i >= 0; i--) {
                Element el = chain[i];
                if (el.AttributesSize() > 0) {
                    namespaceBindings.ApplyDeclarations(el.Attributes());
                }
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual Document Parse(TextReader input, String baseUri) {
            return Parse(input, baseUri, new Org.Jsoup.Parser.Parser(this));
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual Document Parse(String input, String baseUri) {
            return Parse(new StringReader(input), baseUri, new Org.Jsoup.Parser.Parser(this));
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal override IList<Node> CompleteParseFragment() {
            return doc.ChildNodes();
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal override TreeBuilder NewInstance() {
            return new XmlTreeBuilder();
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal override String DefaultNamespace() {
            return Org.Jsoup.Parser.Parser.NamespaceXml;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal override TagSet DefaultTagSet() {
            return new TagSet();
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        // an empty tagset
        internal override bool Process(Token token) {
            currentToken = token;
            // start tag, end tag, doctype, xmldecl, comment, character, eof
            switch (token.type) {
                case Token.TokenType.StartTag: {
                    InsertElementFor(token.AsStartTag());
                    break;
                }

                case Token.TokenType.EndTag: {
                    PopStackToClose(token.AsEndTag());
                    break;
                }

                case Token.TokenType.Comment: {
                    InsertCommentFor(token.AsComment());
                    break;
                }

                case Token.TokenType.Character: {
                    InsertCharacterFor(token.AsCharacter());
                    break;
                }

                case Token.TokenType.Doctype: {
                    InsertDoctypeFor(token.AsDoctype());
                    break;
                }

                case Token.TokenType.XmlDecl: {
                    InsertXmlDeclarationFor(token.AsXmlDecl());
                    break;
                }

                case Token.TokenType.EOF: {
                    // could put some normalisation here if desired
                    break;
                }

                default: {
                    Validate.Fail("Unexpected token type: " + token.type);
                    break;
                }
            }
            return true;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void InsertElementFor(Token.StartTag startTag) {
            Org.Jsoup.Nodes.Attributes attributes = startTag.attributes;
            if (attributes != null) {
                settings.NormalizeAttributes(attributes);
                attributes.Deduplicate(settings);
            }
            // close pruned namespace scopes before opening the incoming element's scope
            EnforceStackDepthLimit();
            namespaceBindings.PushScope();
            if (attributes != null) {
                namespaceBindings.ApplyDeclarations(attributes);
                ApplyNamespacesToAttributes(attributes);
                startTag.FinaliseAttributeRanges(settings);
            }
            String tagName = startTag.tagName.Value();
            String ns = ResolveNamespace(tagName);
            Org.Jsoup.Parser.Tag tag = TagFor(tagName, (String)startTag.normalName, ns, settings);
            Element el = new Element(tag, null, attributes);
            CurrentElOrDoc().AppendChild(el);
            Push(el);
            if (startTag.IsSelfClosing()) {
                tag.SetSeenSelfClose();
                Pop();
            }
            else {
                // push & pop ensures onNodeInserted & onNodeClosed
                if (tag.IsEmpty()) {
                    Pop();
                }
                else {
                    // custom defined void tag
                    TokeniserState textState = tag.TextState();
                    if (textState != null) {
                        tokeniser.Transition(textState);
                    }
                }
            }
        }
//\endcond

        /// <summary>Applies resolved namespace URIs to prefixed attributes.</summary>
        private void ApplyNamespacesToAttributes(Org.Jsoup.Nodes.Attributes attributes) {
            // collect first, then add, as userData is stored as an attribute
            IDictionary<String, String> attrPrefix = new JavaDictionary<String, String>();
            foreach (Org.Jsoup.Nodes.Attribute attr in attributes) {
                if (NamespaceBindings.IsDeclaration(attr.Key)) {
                    continue;
                }
                String prefix = attr.Prefix();
                if (!String.IsNullOrEmpty(prefix)) {
                    String ns = namespaceBindings.Get(prefix);
                    if (ns != null) {
                        iText.Sharpen.Runtime.JavaMap.Put(attrPrefix, SharedConstants.XmlnsAttr + prefix, ns);
                    }
                }
            }
            foreach (KeyValuePair<String, String> entry in attrPrefix) {
                attributes.UserData(entry.Key, entry.Value);
            }
        }

        /// <summary>Resolves the namespace URI for a qualified tag name.</summary>
        private String ResolveNamespace(String tagName) {
            String ns = namespaceBindings.Get("");
            int pos = tagName.IndexOf(':');
            if (pos > 0) {
                String prefix = iText.Sharpen.Runtime.JavaString.SubString(tagName, 0, pos);
                String boundNamespace = namespaceBindings.Get(prefix);
                if (boundNamespace != null) {
                    ns = boundNamespace;
                }
            }
            return ns;
        }

//\cond DO_NOT_DOCUMENT
        internal override Element Pop() {
            namespaceBindings.PopScope();
            return base.Pop();
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void InsertLeafNode(LeafNode node) {
            CurrentElOrDoc().AppendChild(node);
            OnNodeInserted(node);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void InsertCommentFor(Token.Comment commentToken) {
            Comment comment = new Comment(commentToken.GetData());
            InsertLeafNode(comment);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void InsertCharacterFor(Token.Character token) {
            String data = token.GetData();
            LeafNode node;
            if (token.IsCData()) {
                node = new CDataNode(data);
            }
            else {
                if (CurrentElOrDoc().Tag().Is(Org.Jsoup.Parser.Tag.Data)) {
                    node = new DataNode(data);
                }
                else {
                    node = new TextNode(data);
                }
            }
            InsertLeafNode(node);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void InsertDoctypeFor(Token.Doctype token) {
            DocumentType doctypeNode = new DocumentType(settings.NormalizeTag(token.GetName()), token.GetPublicIdentifier
                (), token.GetSystemIdentifier());
            doctypeNode.SetPubSysKey(token.GetPubSysKey());
            if (token.HasInternalSubset()) {
                doctypeNode.SetInternalSubset(token.GetInternalSubset());
            }
            InsertLeafNode(doctypeNode);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void InsertXmlDeclarationFor(Token.XmlDecl token) {
            XmlDeclaration decl = new XmlDeclaration(token.Name(), token.isDeclaration);
            if (token.attributes != null) {
                decl.Attributes().AddAll((Org.Jsoup.Nodes.Attributes)token.attributes);
            }
            InsertLeafNode(decl);
        }
//\endcond

        /// <summary>If the stack contains an element with this tag's name, pop up the stack to remove the first occurrence.
        ///     </summary>
        /// <remarks>
        /// If the stack contains an element with this tag's name, pop up the stack to remove the first occurrence. If not
        /// found, skips.
        /// </remarks>
        /// <param name="endTag">tag to close</param>
        protected internal virtual void PopStackToClose(Token.EndTag endTag) {
            String elName = settings.NormalizeTag(endTag.Name());
            Element firstFound = null;
            for (int pos = stack.Count - 1; pos >= 0; pos--) {
                Element next = stack[pos];
                if (next.NodeName().Equals(elName)) {
                    firstFound = next;
                    break;
                }
            }
            if (firstFound == null) {
                return;
            }
            // not found, skip
            for (int pos = stack.Count - 1; pos >= 0; pos--) {
                Element next = Pop();
                if (next == firstFound) {
                    break;
                }
            }
        }
    }
}
