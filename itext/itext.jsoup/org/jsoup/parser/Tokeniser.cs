/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Text;
using Org.Jsoup.Helper;
using Org.Jsoup.Internal;
using Org.Jsoup.Nodes;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Parser {
//\cond DO_NOT_DOCUMENT
    /// <summary>Readers the input stream into tokens.</summary>
    internal sealed class Tokeniser {
//\cond DO_NOT_DOCUMENT
        internal const char replacementChar = '\uFFFD';
//\endcond

        // replaces null character
        private static readonly char[] notCharRefCharsSorted = new char[] { '\t', '\n', '\r', '\f', ' ', '<', '&' };

//\cond DO_NOT_DOCUMENT
        // Some illegal character escapes are parsed by browsers as windows-1252 instead. See issue #1034
        // https://html.spec.whatwg.org/multipage/parsing.html#numeric-character-reference-end-state
        internal const int win1252ExtensionsStart = 0x80;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static readonly int[] win1252Extensions = new int[] { 
                // we could build this manually, but Windows-1252 is not a standard java charset so that could break on
                
                // some platforms - this table is verified with a test
                0x20AC, 0x0081, 0x201A, 0x0192, 0x201E, 0x2026, 0x2020, 0x2021, 0x02C6, 0x2030, 0x0160, 0x2039, 0x0152, 0x008D
            , 0x017D, 0x008F, 0x0090, 0x2018, 0x2019, 0x201C, 0x201D, 0x2022, 0x2013, 0x2014, 0x02DC, 0x2122, 0x0161
            , 0x203A, 0x0153, 0x009D, 0x017E, 0x0178 };
//\endcond

        static Tokeniser() {
            JavaArrays.Sort(notCharRefCharsSorted);
        }

        private readonly CharacterReader reader;

        // html input
        private readonly ParseErrorList errors;

        // errors found while tokenising
        private readonly TreeBuilder treeBuilder;

        // current tree state for contextual tokenisation
        private TokeniserState state = TokeniserState.Data;

        // current tokenisation state
        private Token emitPending = null;

        // the token we are about to emit on next read
        private bool isEmitPending = false;

//\cond DO_NOT_DOCUMENT
        internal readonly TokenData dataBuffer = new TokenData();
//\endcond

//\cond DO_NOT_DOCUMENT
        // buffers data looking for </script>
        internal readonly Document.OutputSettings.Syntax syntax;
//\endcond

//\cond DO_NOT_DOCUMENT
        // html or xml syntax; affects processing of xml declarations vs as bogus comments
        internal readonly Token.StartTag startPending;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal readonly Token.EndTag endPending;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal Token.Tag tagPending;
//\endcond

//\cond DO_NOT_DOCUMENT
        // tag we are building up: start or end pending
        internal readonly Token.Character charPending = new Token.Character();
//\endcond

//\cond DO_NOT_DOCUMENT
        internal readonly Token.Doctype doctypePending = new Token.Doctype();
//\endcond

//\cond DO_NOT_DOCUMENT
        // doctype building up
        internal readonly Token.Comment commentPending = new Token.Comment();
//\endcond

//\cond DO_NOT_DOCUMENT
        // comment building up
        internal readonly Token.XmlDecl xmlDeclPending;
//\endcond

        // xml decl building up
        private String lastStartTag;

        // the last start tag emitted, to test appropriate end tag
        private int markupStartPos;

        private int charStartPos = 0;

//\cond DO_NOT_DOCUMENT
        // reader pos at the start of markup / characters. markup updated on state transition, char on token emit.
        internal Tokeniser(TreeBuilder treeBuilder) {
            this.treeBuilder = treeBuilder;
            syntax = treeBuilder is XmlTreeBuilder ? Document.OutputSettings.Syntax.xml : Document.OutputSettings.Syntax
                .html;
            tagPending = startPending = new Token.StartTag(treeBuilder);
            endPending = new Token.EndTag(treeBuilder);
            xmlDeclPending = new Token.XmlDecl(treeBuilder);
            this.reader = treeBuilder.reader;
            this.errors = treeBuilder.parser.GetErrors();
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal Token Read() {
            while (!isEmitPending) {
                state.Read(this, reader);
            }
            // if emit is pending, a non-character token was found: return any chars in buffer, and leave token for next read:
            if (charPending.data.HasData()) {
                return charPending;
            }
            else {
                isEmitPending = false;
                System.Diagnostics.Debug.Assert(emitPending != null);
                return emitPending;
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal void Emit(Token token) {
            Validate.IsFalse(isEmitPending);
            emitPending = (Token)token;
            isEmitPending = true;
            token.StartPos(markupStartPos);
            token.EndPos(reader.Pos());
            charStartPos = reader.Pos();
            // update char start when we complete a token emit
            if (token.type == Token.TokenType.StartTag) {
                Token.StartTag startTag = (Token.StartTag)token;
                lastStartTag = (String)startTag.Name();
            }
            else {
                if (token.type == Token.TokenType.EndTag) {
                    Token.EndTag endTag = (Token.EndTag)token;
                    if (endTag.HasAttributes()) {
                        Error("Attributes incorrectly present on end tag [/%s]", endTag.NormalName());
                    }
                }
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal void Emit(String str) {
            // buffer strings up until last string token found, to emit only one token for a run of character refs etc.
            // does not set isEmitPending; read checks that
            // todo move "<" to '<'...
            charPending.Append(str);
            charPending.StartPos(charStartPos);
            charPending.EndPos(reader.Pos());
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal void Emit(char c) {
            charPending.data.Append(c);
            charPending.StartPos(charStartPos);
            charPending.EndPos(reader.Pos());
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal void Emit(int[] codepoints) {
            Emit(iText.Sharpen.Runtime.JavaString.FromCodePoints(codepoints, 0, codepoints.Length));
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal void Transition(TokeniserState newState) {
            // track markup position on state transitions
            if (newState == TokeniserState.TagOpen) {
                markupStartPos = reader.Pos();
            }
            this.state = newState;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal void AdvanceTransition(TokeniserState newState) {
            Transition(newState);
            reader.Advance();
        }
//\endcond

        private readonly int[] codepointHolder = new int[1];

        // holder to not have to keep creating arrays
        private readonly int[] multipointHolder = new int[2];

//\cond DO_NOT_DOCUMENT
        /// <summary>Tries to consume a character reference, and returns: null if nothing, int[1], or int[2].</summary>
        internal int[] ConsumeCharacterReference(char? additionalAllowedCharacter, bool inAttribute) {
            if (reader.IsEmpty()) {
                return null;
            }
            if (additionalAllowedCharacter != null && (char)additionalAllowedCharacter == reader.Current()) {
                return null;
            }
            if (reader.MatchesAnySorted(notCharRefCharsSorted)) {
                return null;
            }
            int[] codeRef = codepointHolder;
            reader.Mark();
            if (reader.MatchConsume("#")) {
                // numbered
                bool isHexMode = reader.MatchConsumeIgnoreCase("X");
                String numRef = isHexMode ? reader.ConsumeHexSequence() : reader.ConsumeDigitSequence();
                if (String.IsNullOrEmpty(numRef)) {
                    // didn't match anything
                    CharacterReferenceError("numeric reference with no numerals");
                    reader.RewindToMark();
                    return null;
                }
                reader.Unmark();
                if (!reader.MatchConsume(";")) {
                    CharacterReferenceError("missing semicolon on [&#%s]", numRef);
                }
                // missing semi
                int charval = -1;
                try {
                    int @base = isHexMode ? 16 : 10;
                    charval = iText.Sharpen.Runtime.JavaInteger.ParseInt(numRef, @base);
                }
                catch (FormatException) {
                }
                // skip
                // todo: check for extra illegal unicode points as parse errors - described https://html.spec.whatwg.org/multipage/syntax.html#character-references and in Infra
                // The numeric character reference forms described above are allowed to reference any code point excluding U+000D CR, noncharacters, and controls other than ASCII whitespace.
                if (charval == -1 || charval > 0x10FFFF) {
                    CharacterReferenceError("character [%s] outside of valid range", charval);
                    codeRef[0] = replacementChar;
                }
                else {
                    // fix illegal unicode characters to match browser behavior
                    if (charval >= win1252ExtensionsStart && charval < win1252ExtensionsStart + win1252Extensions.Length) {
                        CharacterReferenceError("character [%s] is not a valid unicode code point", charval);
                        charval = win1252Extensions[charval - win1252ExtensionsStart];
                    }
                    // todo: implement number replacement table
                    // todo: check for extra illegal unicode points as parse errors
                    codeRef[0] = charval;
                }
                return codeRef;
            }
            else {
                // named
                // get as many letters as possible, and look for matching entities.
                String nameRef = reader.ConsumeLetterThenDigitSequence();
                bool looksLegit = reader.Matches(';');
                // found if a base named entity without a ;, or an extended entity with the ;.
                bool found = (Entities.IsBaseNamedEntity(nameRef) || (Entities.IsNamedEntity(nameRef) && looksLegit));
                if (!found) {
                    reader.RewindToMark();
                    if (looksLegit) {
                        // named with semicolon
                        CharacterReferenceError("invalid named reference [%s]", nameRef);
                    }
                    if (inAttribute) {
                        return null;
                    }
                    // check if there's a base prefix match; consume and use that if so
                    String prefix = Entities.FindPrefix(nameRef);
                    if (String.IsNullOrEmpty(prefix)) {
                        return null;
                    }
                    reader.MatchConsume(prefix);
                    nameRef = prefix;
                }
                if (inAttribute && (reader.MatchesAsciiAlpha() || reader.MatchesDigit() || reader.MatchesAny('=', '-', '_'
                    ))) {
                    // don't want that to match
                    reader.RewindToMark();
                    return null;
                }
                reader.Unmark();
                if (!reader.MatchConsume(";")) {
                    CharacterReferenceError("missing semicolon on [&%s]", nameRef);
                }
                // missing semi
                int numChars = Entities.CodepointsForName(nameRef, multipointHolder);
                if (numChars == 1) {
                    codeRef[0] = multipointHolder[0];
                    return codeRef;
                }
                else {
                    if (numChars == 2) {
                        return multipointHolder;
                    }
                    else {
                        Validate.Fail("Unexpected characters returned for " + nameRef);
                        return multipointHolder;
                    }
                }
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal Token.Tag CreateTagPending(bool start) {
            tagPending = start ? ((Token.Tag)startPending.Reset()) : ((Token.Tag)endPending.Reset());
            return tagPending;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal Token.XmlDecl CreateXmlDeclPending(bool isDeclaration) {
            Token.XmlDecl decl = ((Token.XmlDecl)xmlDeclPending.Reset());
            decl.isDeclaration = isDeclaration;
            tagPending = decl;
            return decl;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal void EmitTagPending() {
            tagPending.FinaliseTag();
            Emit(tagPending);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal void CreateCommentPending() {
            commentPending.Reset();
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal void EmitCommentPending() {
            Emit(commentPending);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal void CreateBogusCommentPending() {
            commentPending.Reset();
            commentPending.bogus = true;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal void CreateDoctypePending() {
            doctypePending.Reset();
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal void EmitDoctypePending() {
            Emit(doctypePending);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal void CreateTempBuffer() {
            dataBuffer.Reset();
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Test if CDATA sections are allowed at the adjusted current node.</summary>
        internal bool IsCdataAllowed() {
            return syntax == Document.OutputSettings.Syntax.xml || (treeBuilder.HasCurrentElement() && !Org.Jsoup.Parser.Parser
                .NamespaceHtml.Equals(treeBuilder.CurrentElement().Tag().Namespace()));
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Test if the pending end tag matches the last emitted start tag.</summary>
        internal bool IsAppropriateEndTagToken() {
            return lastStartTag != null && iText.Sharpen.Runtime.JavaString.EqualsIgnoreCase(tagPending.Name(), lastStartTag
                );
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Test if appending the character would keep the pending end tag a prefix of the expected name.</summary>
        internal bool IsAppropriateEndTagPrefix(char next) {
            if (lastStartTag == null) {
                return false;
            }
            String candidate = tagPending.NormalName();
            int length = candidate.Length;
            return length < lastStartTag.Length && iText.Sharpen.Runtime.JavaString.RegionMatches(lastStartTag, true, 
                0, candidate, 0, length) && lastStartTag[length] == next;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal void Error(TokeniserState state) {
            if (errors.CanAddError()) {
                iText.Sharpen.Runtime.JavaList.Add(errors, new ParseError(reader, "Unexpected character '%s' in input state [%s]"
                    , reader.Current(), state));
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal void EofError(TokeniserState state) {
            if (errors.CanAddError()) {
                iText.Sharpen.Runtime.JavaList.Add(errors, new ParseError(reader, "Unexpectedly reached end of file (EOF) in input state [%s]"
                    , state));
            }
        }
//\endcond

        private void CharacterReferenceError(String message, params Object[] args) {
            if (errors.CanAddError()) {
                iText.Sharpen.Runtime.JavaList.Add(errors, new ParseError(reader, iText.Sharpen.Runtime.JavaString.Format(
                    "Invalid character reference: " + message, args)));
            }
        }

//\cond DO_NOT_DOCUMENT
        internal void Error(String errorMsg) {
            if (errors.CanAddError()) {
                iText.Sharpen.Runtime.JavaList.Add(errors, new ParseError(reader, errorMsg));
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal void Error(String errorMsg, params Object[] args) {
            if (errors.CanAddError()) {
                iText.Sharpen.Runtime.JavaList.Add(errors, new ParseError(reader, errorMsg, args));
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Utility method to consume reader and unescape entities found within.</summary>
        /// <param name="inAttribute">if the text to be unescaped is in an attribute</param>
        /// <returns>unescaped string from reader</returns>
        internal String UnescapeEntities(bool inAttribute) {
            StringBuilder builder = StringUtil.BorrowBuilder();
            while (!reader.IsEmpty()) {
                builder.Append(reader.ConsumeTo('&'));
                if (reader.Matches('&')) {
                    reader.Consume();
                    int[] c = ConsumeCharacterReference(null, inAttribute);
                    if (c == null || c.Length == 0) {
                        builder.Append('&');
                    }
                    else {
                        iText.Sharpen.Runtime.JavaStringBuilder.AppendCodePoint(builder, c[0]);
                        if (c.Length == 2) {
                            iText.Sharpen.Runtime.JavaStringBuilder.AppendCodePoint(builder, c[1]);
                        }
                    }
                }
            }
            return StringUtil.ReleaseBuilder(builder);
        }
//\endcond
    }
//\endcond
}
