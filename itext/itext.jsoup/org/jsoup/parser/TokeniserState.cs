/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using Org.Jsoup.Internal;
using Org.Jsoup.Nodes;

namespace Org.Jsoup.Parser {
//\cond DO_NOT_DOCUMENT
    /// <summary>States and transition activations for the Tokeniser.</summary>
    internal abstract class TokeniserState {
        private sealed class _Data : TokeniserState {
            public _Data() {
            }

//\cond DO_NOT_DOCUMENT
            // in data state, gather characters until a character reference or tag is found
            internal override void Read(Tokeniser t, CharacterReader r) {
                switch (r.Current()) {
                    case '&': {
                        t.AdvanceTransition(TokeniserState.CharacterReferenceInData);
                        break;
                    }

                    case '<': {
                        t.AdvanceTransition(TokeniserState.TagOpen);
                        break;
                    }

                    case TokeniserState.nullChar: {
                        t.Error(this);
                        // NOT replacement character (oddly?)
                        t.Emit(r.Consume());
                        break;
                    }

                    case TokeniserState.eof: {
                        t.Emit(new Token.EOF());
                        break;
                    }

                    default: {
                        String data = r.ConsumeData();
                        t.Emit(data);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState Data = new _Data();

        private sealed class _CharacterReferenceInData : TokeniserState {
            public _CharacterReferenceInData() {
            }

//\cond DO_NOT_DOCUMENT
            // from & in data
            internal override void Read(Tokeniser t, CharacterReader r) {
                TokeniserState.ReadCharRef(t, TokeniserState.Data);
            }
//\endcond
        }

        public static readonly TokeniserState CharacterReferenceInData = new _CharacterReferenceInData();

        private sealed class _Rcdata : TokeniserState {
            public _Rcdata() {
            }

//\cond DO_NOT_DOCUMENT
            // Rcdata has text with character references
            /// handles data in title, textarea etc
            internal override void Read(Tokeniser t, CharacterReader r) {
                switch (r.Current()) {
                    case '&': {
                        t.AdvanceTransition(TokeniserState.CharacterReferenceInRcdata);
                        break;
                    }

                    case '<': {
                        t.AdvanceTransition(TokeniserState.RcdataLessthanSign);
                        break;
                    }

                    case TokeniserState.nullChar: {
                        t.Error(this);
                        r.Advance();
                        t.Emit(TokeniserState.replacementChar);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.Emit(new Token.EOF());
                        break;
                    }

                    default: {
                        String data = r.ConsumeData();
                        t.Emit(data);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState Rcdata = new _Rcdata();

        private sealed class _CharacterReferenceInRcdata : TokeniserState {
            public _CharacterReferenceInRcdata() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                TokeniserState.ReadCharRef(t, TokeniserState.Rcdata);
            }
//\endcond
        }

        public static readonly TokeniserState CharacterReferenceInRcdata = new _CharacterReferenceInRcdata();

        private sealed class _Rawtext : TokeniserState {
            public _Rawtext() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                TokeniserState.ReadRawData(t, r, this, TokeniserState.RawtextLessthanSign);
            }
//\endcond
        }

        public static readonly TokeniserState Rawtext = new _Rawtext();

        private sealed class _ScriptData : TokeniserState {
            public _ScriptData() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                TokeniserState.ReadRawData(t, r, this, TokeniserState.ScriptDataLessthanSign);
            }
//\endcond
        }

        public static readonly TokeniserState ScriptData = new _ScriptData();

        private sealed class _PLAINTEXT : TokeniserState {
            public _PLAINTEXT() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                switch (r.Current()) {
                    case TokeniserState.nullChar: {
                        t.Error(this);
                        r.Advance();
                        t.Emit(TokeniserState.replacementChar);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.Emit(new Token.EOF());
                        break;
                    }

                    default: {
                        String data = r.ConsumeTo(TokeniserState.nullChar);
                        t.Emit(data);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState PLAINTEXT = new _PLAINTEXT();

        private sealed class _TagOpen : TokeniserState {
            public _TagOpen() {
            }

//\cond DO_NOT_DOCUMENT
            // from < in data
            internal override void Read(Tokeniser t, CharacterReader r) {
                switch (r.Current()) {
                    case '!': {
                        t.AdvanceTransition(TokeniserState.MarkupDeclarationOpen);
                        break;
                    }

                    case '/': {
                        t.AdvanceTransition(TokeniserState.EndTagOpen);
                        break;
                    }

                    case '?': {
                        if (t.syntax == Document.OutputSettings.Syntax.xml) {
                            t.AdvanceTransition(TokeniserState.MarkupProcessingOpen);
                        }
                        else {
                            t.CreateBogusCommentPending();
                            t.Transition(TokeniserState.BogusComment);
                        }
                        break;
                    }

                    default: {
                        if (r.MatchesAsciiAlpha()) {
                            t.CreateTagPending(true);
                            t.Transition(TokeniserState.TagName);
                        }
                        else {
                            t.Error(this);
                            t.Emit('<');
                            // char that got us here
                            t.Transition(TokeniserState.Data);
                        }
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState TagOpen = new _TagOpen();

        private sealed class _EndTagOpen : TokeniserState {
            public _EndTagOpen() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                if (r.IsEmpty()) {
                    t.EofError(this);
                    t.Emit("</");
                    t.Transition(TokeniserState.Data);
                }
                else {
                    if (r.MatchesAsciiAlpha()) {
                        t.CreateTagPending(false);
                        t.Transition(TokeniserState.TagName);
                    }
                    else {
                        if (r.Matches('>')) {
                            t.Error(this);
                            t.AdvanceTransition(TokeniserState.Data);
                        }
                        else {
                            t.Error(this);
                            t.CreateBogusCommentPending();
                            t.commentPending.Append('/');
                            // push the / back on that got us here
                            t.Transition(TokeniserState.BogusComment);
                        }
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState EndTagOpen = new _EndTagOpen();

        private sealed class _TagName : TokeniserState {
            public _TagName() {
            }

//\cond DO_NOT_DOCUMENT
            // from < or </ in data, will have start or end tag pending
            internal override void Read(Tokeniser t, CharacterReader r) {
                // previous TagOpen state did NOT consume, will have a letter char in current
                String tagName = r.ConsumeTagName();
                t.tagPending.AppendTagName(tagName);
                char c = r.Consume();
                switch (c) {
                    case '\t':
                    case '\n':
                    case '\r':
                    case '\f':
                    case ' ': {
                        t.Transition(TokeniserState.BeforeAttributeName);
                        break;
                    }

                    case '/': {
                        t.Transition(TokeniserState.SelfClosingStartTag);
                        break;
                    }

                    case '>': {
                        t.EmitTagPending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case TokeniserState.nullChar: {
                        // replacement
                        t.tagPending.AppendTagName(TokeniserState.replacementStr);
                        break;
                    }

                    case TokeniserState.eof: {
                        // should emit pending tag?
                        t.EofError(this);
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    default: {
                        // buffer underrun
                        t.tagPending.AppendTagName(c);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState TagName = new _TagName();

        private sealed class _RcdataLessthanSign : TokeniserState {
            public _RcdataLessthanSign() {
            }

//\cond DO_NOT_DOCUMENT
            // from < in rcdata
            internal override void Read(Tokeniser t, CharacterReader r) {
                if (r.Matches('/')) {
                    t.AdvanceTransition(TokeniserState.RCDATAEndTagOpen);
                }
                else {
                    t.Emit('<');
                    t.Transition(TokeniserState.Rcdata);
                }
            }
//\endcond
        }

        public static readonly TokeniserState RcdataLessthanSign = new _RcdataLessthanSign();

        private sealed class _RCDATAEndTagOpen : TokeniserState {
            public _RCDATAEndTagOpen() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                TokeniserState.ReadEndTag(t, r, TokeniserState.RCDATAEndTagName, TokeniserState.Rcdata);
            }
//\endcond
        }

        public static readonly TokeniserState RCDATAEndTagOpen = new _RCDATAEndTagOpen();

        private sealed class _RCDATAEndTagName : TokeniserState {
            public _RCDATAEndTagName() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                TokeniserState.HandleDataEndTag(t, r, TokeniserState.Rcdata);
            }
//\endcond
        }

        public static readonly TokeniserState RCDATAEndTagName = new _RCDATAEndTagName();

        private sealed class _RawtextLessthanSign : TokeniserState {
            public _RawtextLessthanSign() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                if (r.Matches('/')) {
                    t.AdvanceTransition(TokeniserState.RawtextEndTagOpen);
                }
                else {
                    t.Emit('<');
                    t.Transition(TokeniserState.Rawtext);
                }
            }
//\endcond
        }

        public static readonly TokeniserState RawtextLessthanSign = new _RawtextLessthanSign();

        private sealed class _RawtextEndTagOpen : TokeniserState {
            public _RawtextEndTagOpen() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                TokeniserState.ReadEndTag(t, r, TokeniserState.RawtextEndTagName, TokeniserState.Rawtext);
            }
//\endcond
        }

        public static readonly TokeniserState RawtextEndTagOpen = new _RawtextEndTagOpen();

        private sealed class _RawtextEndTagName : TokeniserState {
            public _RawtextEndTagName() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                TokeniserState.HandleDataEndTag(t, r, TokeniserState.Rawtext);
            }
//\endcond
        }

        public static readonly TokeniserState RawtextEndTagName = new _RawtextEndTagName();

        private sealed class _ScriptDataLessthanSign : TokeniserState {
            public _ScriptDataLessthanSign() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                switch (r.Consume()) {
                    case '/': {
                        t.Transition(TokeniserState.ScriptDataEndTagOpen);
                        break;
                    }

                    case '!': {
                        t.Emit("<!");
                        t.Transition(TokeniserState.ScriptDataEscapeStart);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.Emit('<');
                        t.EofError(this);
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    default: {
                        t.Emit('<');
                        r.Unconsume();
                        t.Transition(TokeniserState.ScriptData);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState ScriptDataLessthanSign = new _ScriptDataLessthanSign();

        private sealed class _ScriptDataEndTagOpen : TokeniserState {
            public _ScriptDataEndTagOpen() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                TokeniserState.ReadEndTag(t, r, TokeniserState.ScriptDataEndTagName, TokeniserState.ScriptData);
            }
//\endcond
        }

        public static readonly TokeniserState ScriptDataEndTagOpen = new _ScriptDataEndTagOpen();

        private sealed class _ScriptDataEndTagName : TokeniserState {
            public _ScriptDataEndTagName() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                TokeniserState.HandleDataEndTag(t, r, TokeniserState.ScriptData);
            }
//\endcond
        }

        public static readonly TokeniserState ScriptDataEndTagName = new _ScriptDataEndTagName();

        private sealed class _ScriptDataEscapeStart : TokeniserState {
            public _ScriptDataEscapeStart() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                if (r.Matches('-')) {
                    t.Emit('-');
                    t.AdvanceTransition(TokeniserState.ScriptDataEscapeStartDash);
                }
                else {
                    t.Transition(TokeniserState.ScriptData);
                }
            }
//\endcond
        }

        public static readonly TokeniserState ScriptDataEscapeStart = new _ScriptDataEscapeStart();

        private sealed class _ScriptDataEscapeStartDash : TokeniserState {
            public _ScriptDataEscapeStartDash() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                if (r.Matches('-')) {
                    t.Emit('-');
                    t.AdvanceTransition(TokeniserState.ScriptDataEscapedDashDash);
                }
                else {
                    t.Transition(TokeniserState.ScriptData);
                }
            }
//\endcond
        }

        public static readonly TokeniserState ScriptDataEscapeStartDash = new _ScriptDataEscapeStartDash();

        private sealed class _ScriptDataEscaped : TokeniserState {
            public _ScriptDataEscaped() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                if (r.IsEmpty()) {
                    t.EofError(this);
                    t.Transition(TokeniserState.Data);
                    return;
                }
                switch (r.Current()) {
                    case '-': {
                        t.Emit('-');
                        t.AdvanceTransition(TokeniserState.ScriptDataEscapedDash);
                        break;
                    }

                    case '<': {
                        t.AdvanceTransition(TokeniserState.ScriptDataEscapedLessthanSign);
                        break;
                    }

                    case TokeniserState.nullChar: {
                        t.Error(this);
                        r.Advance();
                        t.Emit(TokeniserState.replacementChar);
                        break;
                    }

                    default: {
                        String data = r.ConsumeToAny('-', '<', TokeniserState.nullChar);
                        t.Emit(data);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState ScriptDataEscaped = new _ScriptDataEscaped();

        private sealed class _ScriptDataEscapedDash : TokeniserState {
            public _ScriptDataEscapedDash() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                if (r.IsEmpty()) {
                    t.EofError(this);
                    t.Transition(TokeniserState.Data);
                    return;
                }
                char c = r.Consume();
                switch (c) {
                    case '-': {
                        t.Emit(c);
                        t.Transition(TokeniserState.ScriptDataEscapedDashDash);
                        break;
                    }

                    case '<': {
                        t.Transition(TokeniserState.ScriptDataEscapedLessthanSign);
                        break;
                    }

                    case TokeniserState.nullChar: {
                        t.Error(this);
                        t.Emit(TokeniserState.replacementChar);
                        t.Transition(TokeniserState.ScriptDataEscaped);
                        break;
                    }

                    default: {
                        t.Emit(c);
                        t.Transition(TokeniserState.ScriptDataEscaped);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState ScriptDataEscapedDash = new _ScriptDataEscapedDash();

        private sealed class _ScriptDataEscapedDashDash : TokeniserState {
            public _ScriptDataEscapedDashDash() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                if (r.IsEmpty()) {
                    t.EofError(this);
                    t.Transition(TokeniserState.Data);
                    return;
                }
                char c = r.Consume();
                switch (c) {
                    case '-': {
                        t.Emit(c);
                        break;
                    }

                    case '<': {
                        t.Transition(TokeniserState.ScriptDataEscapedLessthanSign);
                        break;
                    }

                    case '>': {
                        t.Emit(c);
                        t.Transition(TokeniserState.ScriptData);
                        break;
                    }

                    case TokeniserState.nullChar: {
                        t.Error(this);
                        t.Emit(TokeniserState.replacementChar);
                        t.Transition(TokeniserState.ScriptDataEscaped);
                        break;
                    }

                    default: {
                        t.Emit(c);
                        t.Transition(TokeniserState.ScriptDataEscaped);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState ScriptDataEscapedDashDash = new _ScriptDataEscapedDashDash();

        private sealed class _ScriptDataEscapedLessthanSign : TokeniserState {
            public _ScriptDataEscapedLessthanSign() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                if (r.MatchesAsciiAlpha()) {
                    t.CreateTempBuffer();
                    t.dataBuffer.Append(r.Current());
                    t.Emit('<');
                    t.Emit(r.Current());
                    t.AdvanceTransition(TokeniserState.ScriptDataDoubleEscapeStart);
                }
                else {
                    if (r.Matches('/')) {
                        t.AdvanceTransition(TokeniserState.ScriptDataEscapedEndTagOpen);
                    }
                    else {
                        t.Emit('<');
                        t.Transition(TokeniserState.ScriptDataEscaped);
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState ScriptDataEscapedLessthanSign = new _ScriptDataEscapedLessthanSign();

        private sealed class _ScriptDataEscapedEndTagOpen : TokeniserState {
            public _ScriptDataEscapedEndTagOpen() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                TokeniserState.ReadEndTag(t, r, TokeniserState.ScriptDataEscapedEndTagName, TokeniserState.ScriptDataEscaped
                    );
            }
//\endcond
        }

        public static readonly TokeniserState ScriptDataEscapedEndTagOpen = new _ScriptDataEscapedEndTagOpen();

        private sealed class _ScriptDataEscapedEndTagName : TokeniserState {
            public _ScriptDataEscapedEndTagName() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                TokeniserState.HandleDataEndTag(t, r, TokeniserState.ScriptDataEscaped);
            }
//\endcond
        }

        public static readonly TokeniserState ScriptDataEscapedEndTagName = new _ScriptDataEscapedEndTagName();

        private sealed class _ScriptDataDoubleEscapeStart : TokeniserState {
            public _ScriptDataDoubleEscapeStart() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                TokeniserState.HandleDataDoubleEscapeTag(t, r, TokeniserState.ScriptDataDoubleEscaped, TokeniserState.ScriptDataEscaped
                    );
            }
//\endcond
        }

        public static readonly TokeniserState ScriptDataDoubleEscapeStart = new _ScriptDataDoubleEscapeStart();

        private sealed class _ScriptDataDoubleEscaped : TokeniserState {
            public _ScriptDataDoubleEscaped() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                char c = r.Current();
                switch (c) {
                    case '-': {
                        t.Emit(c);
                        t.AdvanceTransition(TokeniserState.ScriptDataDoubleEscapedDash);
                        break;
                    }

                    case '<': {
                        t.Emit(c);
                        t.AdvanceTransition(TokeniserState.ScriptDataDoubleEscapedLessthanSign);
                        break;
                    }

                    case TokeniserState.nullChar: {
                        t.Error(this);
                        r.Advance();
                        t.Emit(TokeniserState.replacementChar);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    default: {
                        String data = r.ConsumeToAny('-', '<', TokeniserState.nullChar);
                        t.Emit(data);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState ScriptDataDoubleEscaped = new _ScriptDataDoubleEscaped();

        private sealed class _ScriptDataDoubleEscapedDash : TokeniserState {
            public _ScriptDataDoubleEscapedDash() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                char c = r.Consume();
                switch (c) {
                    case '-': {
                        t.Emit(c);
                        t.Transition(TokeniserState.ScriptDataDoubleEscapedDashDash);
                        break;
                    }

                    case '<': {
                        t.Emit(c);
                        t.Transition(TokeniserState.ScriptDataDoubleEscapedLessthanSign);
                        break;
                    }

                    case TokeniserState.nullChar: {
                        t.Error(this);
                        t.Emit(TokeniserState.replacementChar);
                        t.Transition(TokeniserState.ScriptDataDoubleEscaped);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    default: {
                        t.Emit(c);
                        t.Transition(TokeniserState.ScriptDataDoubleEscaped);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState ScriptDataDoubleEscapedDash = new _ScriptDataDoubleEscapedDash();

        private sealed class _ScriptDataDoubleEscapedDashDash : TokeniserState {
            public _ScriptDataDoubleEscapedDashDash() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                char c = r.Consume();
                switch (c) {
                    case '-': {
                        t.Emit(c);
                        break;
                    }

                    case '<': {
                        t.Emit(c);
                        t.Transition(TokeniserState.ScriptDataDoubleEscapedLessthanSign);
                        break;
                    }

                    case '>': {
                        t.Emit(c);
                        t.Transition(TokeniserState.ScriptData);
                        break;
                    }

                    case TokeniserState.nullChar: {
                        t.Error(this);
                        t.Emit(TokeniserState.replacementChar);
                        t.Transition(TokeniserState.ScriptDataDoubleEscaped);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    default: {
                        t.Emit(c);
                        t.Transition(TokeniserState.ScriptDataDoubleEscaped);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState ScriptDataDoubleEscapedDashDash = new _ScriptDataDoubleEscapedDashDash
            ();

        private sealed class _ScriptDataDoubleEscapedLessthanSign : TokeniserState {
            public _ScriptDataDoubleEscapedLessthanSign() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                if (r.Matches('/')) {
                    t.Emit('/');
                    t.CreateTempBuffer();
                    t.AdvanceTransition(TokeniserState.ScriptDataDoubleEscapeEnd);
                }
                else {
                    t.Transition(TokeniserState.ScriptDataDoubleEscaped);
                }
            }
//\endcond
        }

        public static readonly TokeniserState ScriptDataDoubleEscapedLessthanSign = new _ScriptDataDoubleEscapedLessthanSign
            ();

        private sealed class _ScriptDataDoubleEscapeEnd : TokeniserState {
            public _ScriptDataDoubleEscapeEnd() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                TokeniserState.HandleDataDoubleEscapeTag(t, r, TokeniserState.ScriptDataEscaped, TokeniserState.ScriptDataDoubleEscaped
                    );
            }
//\endcond
        }

        public static readonly TokeniserState ScriptDataDoubleEscapeEnd = new _ScriptDataDoubleEscapeEnd();

        private sealed class _BeforeAttributeName : TokeniserState {
            public _BeforeAttributeName() {
            }

//\cond DO_NOT_DOCUMENT
            // from tagname <xxx
            internal override void Read(Tokeniser t, CharacterReader r) {
                char c = r.Consume();
                switch (c) {
                    case '\t':
                    case '\n':
                    case '\r':
                    case '\f':
                    case ' ': {
                        break;
                    }

                    // ignore whitespace
                    case '/': {
                        t.Transition(TokeniserState.SelfClosingStartTag);
                        break;
                    }

                    case '>': {
                        t.EmitTagPending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case TokeniserState.nullChar: {
                        r.Unconsume();
                        t.Error(this);
                        t.tagPending.NewAttribute();
                        t.Transition(TokeniserState.AttributeName);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case '"':
                    case '\'':
                    case '=': {
                        t.Error(this);
                        t.tagPending.NewAttribute();
                        t.tagPending.AppendAttributeName(c, r.Pos() - 1, r.Pos());
                        t.Transition(TokeniserState.AttributeName);
                        break;
                    }

                    case '?': {
                        // Handle trailing ? in <?xml...?>
                        if (t.tagPending is Token.XmlDecl) {
                            break;
                        }
                        goto default;
                    }

                    default: {
                        // otherwise fall through to default
                        // A-Z, anything else
                        t.tagPending.NewAttribute();
                        r.Unconsume();
                        t.Transition(TokeniserState.AttributeName);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState BeforeAttributeName = new _BeforeAttributeName();

        private sealed class _AttributeName : TokeniserState {
            public _AttributeName() {
            }

//\cond DO_NOT_DOCUMENT
            // from before attribute name
            internal override void Read(Tokeniser t, CharacterReader r) {
                int pos = r.Pos();
                String name = r.ConsumeToAnySorted(TokeniserState.attributeNameCharsSorted);
                // spec deviate - consume and emit nulls in one hit vs stepping
                t.tagPending.AppendAttributeName(name, pos, r.Pos());
                pos = r.Pos();
                char c = r.Consume();
                switch (c) {
                    case '\t':
                    case '\n':
                    case '\r':
                    case '\f':
                    case ' ': {
                        t.Transition(TokeniserState.AfterAttributeName);
                        break;
                    }

                    case '/': {
                        t.Transition(TokeniserState.SelfClosingStartTag);
                        break;
                    }

                    case '=': {
                        t.Transition(TokeniserState.BeforeAttributeValue);
                        break;
                    }

                    case '>': {
                        t.EmitTagPending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case '"':
                    case '\'':
                    case '<': {
                        t.Error(this);
                        t.tagPending.AppendAttributeName(c, pos, r.Pos());
                        break;
                    }

                    case '?': {
                        if (t.syntax == Document.OutputSettings.Syntax.xml && t.tagPending is Token.XmlDecl) {
                            t.Transition(TokeniserState.AfterAttributeName);
                            break;
                        }
                        goto default;
                    }

                    default: {
                        // otherwise default - take it
                        // buffer underrun
                        t.tagPending.AppendAttributeName(c, pos, r.Pos());
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState AttributeName = new _AttributeName();

        private sealed class _AfterAttributeName : TokeniserState {
            public _AfterAttributeName() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                char c = r.Consume();
                switch (c) {
                    case '\t':
                    case '\n':
                    case '\r':
                    case '\f':
                    case ' ': {
                        // ignore
                        break;
                    }

                    case '/': {
                        t.Transition(TokeniserState.SelfClosingStartTag);
                        break;
                    }

                    case '=': {
                        t.Transition(TokeniserState.BeforeAttributeValue);
                        break;
                    }

                    case '>': {
                        t.EmitTagPending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case TokeniserState.nullChar: {
                        t.Error(this);
                        t.tagPending.AppendAttributeName(TokeniserState.replacementChar, r.Pos() - 1, r.Pos());
                        t.Transition(TokeniserState.AttributeName);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case '"':
                    case '\'':
                    case '<': {
                        t.Error(this);
                        t.tagPending.NewAttribute();
                        t.tagPending.AppendAttributeName(c, r.Pos() - 1, r.Pos());
                        t.Transition(TokeniserState.AttributeName);
                        break;
                    }

                    default: {
                        // A-Z, anything else
                        t.tagPending.NewAttribute();
                        r.Unconsume();
                        t.Transition(TokeniserState.AttributeName);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState AfterAttributeName = new _AfterAttributeName();

        private sealed class _BeforeAttributeValue : TokeniserState {
            public _BeforeAttributeValue() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                char c = r.Consume();
                switch (c) {
                    case '\t':
                    case '\n':
                    case '\r':
                    case '\f':
                    case ' ': {
                        // ignore
                        break;
                    }

                    case '"': {
                        t.Transition(TokeniserState.AttributeValue_doubleQuoted);
                        break;
                    }

                    case '&': {
                        r.Unconsume();
                        t.Transition(TokeniserState.AttributeValue_unquoted);
                        break;
                    }

                    case '\'': {
                        t.Transition(TokeniserState.AttributeValue_singleQuoted);
                        break;
                    }

                    case TokeniserState.nullChar: {
                        t.Error(this);
                        t.tagPending.AppendAttributeValue(TokeniserState.replacementChar, r.Pos() - 1, r.Pos());
                        t.Transition(TokeniserState.AttributeValue_unquoted);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.EmitTagPending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case '>': {
                        t.Error(this);
                        t.EmitTagPending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case '<':
                    case '=':
                    case '`': {
                        t.Error(this);
                        t.tagPending.AppendAttributeValue(c, r.Pos() - 1, r.Pos());
                        t.Transition(TokeniserState.AttributeValue_unquoted);
                        break;
                    }

                    default: {
                        r.Unconsume();
                        t.Transition(TokeniserState.AttributeValue_unquoted);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState BeforeAttributeValue = new _BeforeAttributeValue();

        private sealed class _AttributeValue_doubleQuoted : TokeniserState {
            public _AttributeValue_doubleQuoted() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                int pos = r.Pos();
                String value = r.ConsumeAttributeQuoted(false);
                if (value.Length > 0) {
                    t.tagPending.AppendAttributeValue(value, pos, r.Pos());
                }
                else {
                    t.tagPending.SetEmptyAttributeValue();
                }
                pos = r.Pos();
                char c = r.Consume();
                switch (c) {
                    case '"': {
                        t.Transition(TokeniserState.AfterAttributeValue_quoted);
                        break;
                    }

                    case '&': {
                        int[] @ref = t.ConsumeCharacterReference('"', true);
                        if (@ref != null) {
                            t.tagPending.AppendAttributeValue(@ref, pos, r.Pos());
                        }
                        else {
                            t.tagPending.AppendAttributeValue('&', pos, r.Pos());
                        }
                        break;
                    }

                    case TokeniserState.nullChar: {
                        t.Error(this);
                        t.tagPending.AppendAttributeValue(TokeniserState.replacementChar, pos, r.Pos());
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    default: {
                        // hit end of buffer in first read, still in attribute
                        t.tagPending.AppendAttributeValue(c, pos, r.Pos());
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState AttributeValue_doubleQuoted = new _AttributeValue_doubleQuoted();

        private sealed class _AttributeValue_singleQuoted : TokeniserState {
            public _AttributeValue_singleQuoted() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                int pos = r.Pos();
                String value = r.ConsumeAttributeQuoted(true);
                if (value.Length > 0) {
                    t.tagPending.AppendAttributeValue(value, pos, r.Pos());
                }
                else {
                    t.tagPending.SetEmptyAttributeValue();
                }
                pos = r.Pos();
                char c = r.Consume();
                switch (c) {
                    case '\'': {
                        t.Transition(TokeniserState.AfterAttributeValue_quoted);
                        break;
                    }

                    case '&': {
                        int[] @ref = t.ConsumeCharacterReference('\'', true);
                        if (@ref != null) {
                            t.tagPending.AppendAttributeValue(@ref, pos, r.Pos());
                        }
                        else {
                            t.tagPending.AppendAttributeValue('&', pos, r.Pos());
                        }
                        break;
                    }

                    case TokeniserState.nullChar: {
                        t.Error(this);
                        t.tagPending.AppendAttributeValue(TokeniserState.replacementChar, pos, r.Pos());
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    default: {
                        // hit end of buffer in first read, still in attribute
                        t.tagPending.AppendAttributeValue(c, pos, r.Pos());
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState AttributeValue_singleQuoted = new _AttributeValue_singleQuoted();

        private sealed class _AttributeValue_unquoted : TokeniserState {
            public _AttributeValue_unquoted() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                int pos = r.Pos();
                String value = r.ConsumeToAnySorted(TokeniserState.attributeValueUnquoted);
                if (value.Length > 0) {
                    t.tagPending.AppendAttributeValue(value, pos, r.Pos());
                }
                pos = r.Pos();
                char c = r.Consume();
                switch (c) {
                    case '\t':
                    case '\n':
                    case '\r':
                    case '\f':
                    case ' ': {
                        t.Transition(TokeniserState.BeforeAttributeName);
                        break;
                    }

                    case '&': {
                        int[] @ref = t.ConsumeCharacterReference('>', true);
                        if (@ref != null) {
                            t.tagPending.AppendAttributeValue(@ref, pos, r.Pos());
                        }
                        else {
                            t.tagPending.AppendAttributeValue('&', pos, r.Pos());
                        }
                        break;
                    }

                    case '>': {
                        t.EmitTagPending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case TokeniserState.nullChar: {
                        t.Error(this);
                        t.tagPending.AppendAttributeValue(TokeniserState.replacementChar, pos, r.Pos());
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case '"':
                    case '\'':
                    case '<':
                    case '=':
                    case '`': {
                        t.Error(this);
                        t.tagPending.AppendAttributeValue(c, pos, r.Pos());
                        break;
                    }

                    default: {
                        // hit end of buffer in first read, still in attribute
                        t.tagPending.AppendAttributeValue(c, pos, r.Pos());
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState AttributeValue_unquoted = new _AttributeValue_unquoted();

        private sealed class _AfterAttributeValue_quoted : TokeniserState {
            public _AfterAttributeValue_quoted() {
            }

//\cond DO_NOT_DOCUMENT
            // CharacterReferenceInAttributeValue state handled inline
            internal override void Read(Tokeniser t, CharacterReader r) {
                char c = r.Consume();
                switch (c) {
                    case '\t':
                    case '\n':
                    case '\r':
                    case '\f':
                    case ' ': {
                        t.Transition(TokeniserState.BeforeAttributeName);
                        break;
                    }

                    case '/': {
                        t.Transition(TokeniserState.SelfClosingStartTag);
                        break;
                    }

                    case '>': {
                        t.EmitTagPending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case '?': {
                        // Handle trailing ? in <?xml...?>
                        if (t.tagPending is Token.XmlDecl) {
                            break;
                        }
                        goto default;
                    }

                    default: {
                        // otherwise fall through to default
                        r.Unconsume();
                        t.Error(this);
                        t.Transition(TokeniserState.BeforeAttributeName);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState AfterAttributeValue_quoted = new _AfterAttributeValue_quoted();

        private sealed class _SelfClosingStartTag : TokeniserState {
            public _SelfClosingStartTag() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                char c = r.Consume();
                switch (c) {
                    case '>': {
                        t.tagPending.selfClosing = true;
                        t.EmitTagPending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    default: {
                        r.Unconsume();
                        t.Error(this);
                        t.Transition(TokeniserState.BeforeAttributeName);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState SelfClosingStartTag = new _SelfClosingStartTag();

        private sealed class _BogusComment : TokeniserState {
            public _BogusComment() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                // todo: handle bogus comment starting from eof. when does that trigger?
                t.commentPending.Append(r.ConsumeTo('>'));
                // todo: replace nullChar with replaceChar
                char next = r.Current();
                if (next == '>' || next == TokeniserState.eof) {
                    r.Consume();
                    t.EmitCommentPending();
                    t.Transition(TokeniserState.Data);
                }
            }
//\endcond
        }

        public static readonly TokeniserState BogusComment = new _BogusComment();

        private sealed class _MarkupDeclarationOpen : TokeniserState {
            public _MarkupDeclarationOpen() {
            }

//\cond DO_NOT_DOCUMENT
            // from <!
            internal override void Read(Tokeniser t, CharacterReader r) {
                if (r.MatchConsume("--")) {
                    t.CreateCommentPending();
                    t.Transition(TokeniserState.CommentStart);
                }
                else {
                    if (r.MatchConsumeIgnoreCase("DOCTYPE")) {
                        t.Transition(TokeniserState.Doctype);
                    }
                    else {
                        if (r.MatchConsume("[CDATA[")) {
                            if (t.IsCdataAllowed()) {
                                t.CreateTempBuffer();
                                t.Transition(TokeniserState.CdataSection);
                            }
                            else {
                                t.Error(this);
                                t.CreateBogusCommentPending();
                                t.commentPending.Append("[CDATA[");
                                t.Transition(TokeniserState.BogusComment);
                            }
                        }
                        else {
                            if (t.syntax == Document.OutputSettings.Syntax.xml && r.MatchesAsciiAlpha()) {
                                t.CreateXmlDeclPending(true);
                                t.Transition(TokeniserState.TagName);
                            }
                            else {
                                // treat <!ENTITY as XML Declaration, with tag-like handling
                                t.Error(this);
                                t.CreateBogusCommentPending();
                                t.Transition(TokeniserState.BogusComment);
                            }
                        }
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState MarkupDeclarationOpen = new _MarkupDeclarationOpen();

        private sealed class _MarkupProcessingOpen : TokeniserState {
            public _MarkupProcessingOpen() {
            }

//\cond DO_NOT_DOCUMENT
            // From <? in syntax XML
            internal override void Read(Tokeniser t, CharacterReader r) {
                if (r.MatchesAsciiAlpha()) {
                    t.CreateXmlDeclPending(false);
                    t.Transition(TokeniserState.TagName);
                }
                else {
                    // treat <?xml... as XML Declaration (processing instruction), with tag-like handling
                    t.Error(this);
                    t.CreateBogusCommentPending();
                    t.commentPending.Append('?');
                    // push the ? to the start of the comment
                    t.Transition(TokeniserState.BogusComment);
                }
            }
//\endcond
        }

        public static readonly TokeniserState MarkupProcessingOpen = new _MarkupProcessingOpen();

        private sealed class _CommentStart : TokeniserState {
            public _CommentStart() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                char c = r.Consume();
                switch (c) {
                    case '-': {
                        t.Transition(TokeniserState.CommentStartDash);
                        break;
                    }

                    case TokeniserState.nullChar: {
                        t.Error(this);
                        t.commentPending.Append(TokeniserState.replacementChar);
                        t.Transition(TokeniserState.Comment);
                        break;
                    }

                    case '>': {
                        t.Error(this);
                        t.EmitCommentPending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.EmitCommentPending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    default: {
                        r.Unconsume();
                        t.Transition(TokeniserState.Comment);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState CommentStart = new _CommentStart();

        private sealed class _CommentStartDash : TokeniserState {
            public _CommentStartDash() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                char c = r.Consume();
                switch (c) {
                    case '-': {
                        t.Transition(TokeniserState.CommentEnd);
                        break;
                    }

                    case TokeniserState.nullChar: {
                        t.Error(this);
                        t.commentPending.Append(TokeniserState.replacementChar);
                        t.Transition(TokeniserState.Comment);
                        break;
                    }

                    case '>': {
                        t.Error(this);
                        t.EmitCommentPending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.EmitCommentPending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    default: {
                        t.commentPending.Append(c);
                        t.Transition(TokeniserState.Comment);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState CommentStartDash = new _CommentStartDash();

        private sealed class _Comment : TokeniserState {
            public _Comment() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                char c = r.Current();
                switch (c) {
                    case '-': {
                        t.AdvanceTransition(TokeniserState.CommentEndDash);
                        break;
                    }

                    case TokeniserState.nullChar: {
                        t.Error(this);
                        r.Advance();
                        t.commentPending.Append(TokeniserState.replacementChar);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.EmitCommentPending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    default: {
                        t.commentPending.Append(r.ConsumeToAny('-', TokeniserState.nullChar));
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState Comment = new _Comment();

        private sealed class _CommentEndDash : TokeniserState {
            public _CommentEndDash() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                char c = r.Consume();
                switch (c) {
                    case '-': {
                        t.Transition(TokeniserState.CommentEnd);
                        break;
                    }

                    case TokeniserState.nullChar: {
                        t.Error(this);
                        t.commentPending.Append('-').Append(TokeniserState.replacementChar);
                        t.Transition(TokeniserState.Comment);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.EmitCommentPending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    default: {
                        t.commentPending.Append('-').Append(c);
                        t.Transition(TokeniserState.Comment);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState CommentEndDash = new _CommentEndDash();

        private sealed class _CommentEnd : TokeniserState {
            public _CommentEnd() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                char c = r.Consume();
                switch (c) {
                    case '>': {
                        t.EmitCommentPending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case TokeniserState.nullChar: {
                        t.Error(this);
                        t.commentPending.Append("--").Append(TokeniserState.replacementChar);
                        t.Transition(TokeniserState.Comment);
                        break;
                    }

                    case '!': {
                        t.Transition(TokeniserState.CommentEndBang);
                        break;
                    }

                    case '-': {
                        t.commentPending.Append('-');
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.EmitCommentPending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    default: {
                        t.commentPending.Append("--").Append(c);
                        t.Transition(TokeniserState.Comment);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState CommentEnd = new _CommentEnd();

        private sealed class _CommentEndBang : TokeniserState {
            public _CommentEndBang() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                char c = r.Consume();
                switch (c) {
                    case '-': {
                        t.commentPending.Append("--!");
                        t.Transition(TokeniserState.CommentEndDash);
                        break;
                    }

                    case '>': {
                        t.EmitCommentPending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case TokeniserState.nullChar: {
                        t.Error(this);
                        t.commentPending.Append("--!").Append(TokeniserState.replacementChar);
                        t.Transition(TokeniserState.Comment);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.EmitCommentPending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    default: {
                        t.commentPending.Append("--!").Append(c);
                        t.Transition(TokeniserState.Comment);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState CommentEndBang = new _CommentEndBang();

        private sealed class _Doctype : TokeniserState {
            public _Doctype() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                char c = r.Consume();
                switch (c) {
                    case '\t':
                    case '\n':
                    case '\r':
                    case '\f':
                    case ' ': {
                        t.Transition(TokeniserState.BeforeDoctypeName);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        goto case 
                                                // note: fall through to > case
                                                '>';
                    }

                    case '>': {
                        // catch invalid <!DOCTYPE>
                        t.Error(this);
                        t.CreateDoctypePending();
                        t.doctypePending.forceQuirks = true;
                        t.EmitDoctypePending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    default: {
                        t.Error(this);
                        t.Transition(TokeniserState.BeforeDoctypeName);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState Doctype = new _Doctype();

        private sealed class _BeforeDoctypeName : TokeniserState {
            public _BeforeDoctypeName() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                if (r.MatchesAsciiAlpha()) {
                    t.CreateDoctypePending();
                    t.Transition(TokeniserState.DoctypeName);
                    return;
                }
                char c = r.Consume();
                switch (c) {
                    case '\t':
                    case '\n':
                    case '\r':
                    case '\f':
                    case ' ': {
                        break;
                    }

                    case TokeniserState.nullChar: {
                        // ignore whitespace
                        t.Error(this);
                        t.CreateDoctypePending();
                        t.doctypePending.name.Append(TokeniserState.replacementChar);
                        t.Transition(TokeniserState.DoctypeName);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.CreateDoctypePending();
                        t.doctypePending.forceQuirks = true;
                        t.EmitDoctypePending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    default: {
                        t.CreateDoctypePending();
                        t.doctypePending.name.Append(c);
                        t.Transition(TokeniserState.DoctypeName);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState BeforeDoctypeName = new _BeforeDoctypeName();

        private sealed class _DoctypeName : TokeniserState {
            public _DoctypeName() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                if (r.MatchesAsciiAlpha()) {
                    String name = r.ConsumeLetterSequence();
                    t.doctypePending.name.Append(name);
                    return;
                }
                char c = r.Consume();
                switch (c) {
                    case '>': {
                        t.EmitDoctypePending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case '\t':
                    case '\n':
                    case '\r':
                    case '\f':
                    case ' ': {
                        t.Transition(TokeniserState.AfterDoctypeName);
                        break;
                    }

                    case TokeniserState.nullChar: {
                        t.Error(this);
                        t.doctypePending.name.Append(TokeniserState.replacementChar);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.doctypePending.forceQuirks = true;
                        t.EmitDoctypePending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    default: {
                        t.doctypePending.name.Append(c);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState DoctypeName = new _DoctypeName();

        private sealed class _AfterDoctypeName : TokeniserState {
            public _AfterDoctypeName() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                if (r.IsEmpty()) {
                    t.EofError(this);
                    t.doctypePending.forceQuirks = true;
                    t.EmitDoctypePending();
                    t.Transition(TokeniserState.Data);
                    return;
                }
                if (r.MatchesAny('\t', '\n', '\r', '\f', ' ')) {
                    r.Advance();
                }
                else {
                    // ignore whitespace
                    if (r.Matches('>')) {
                        t.EmitDoctypePending();
                        t.AdvanceTransition(TokeniserState.Data);
                    }
                    else {
                        if (t.syntax == Document.OutputSettings.Syntax.xml && r.Matches('[')) {
                            // special case when in XML parse mode so we can support entity round trop
                            t.doctypePending.sawInternalSubset = true;
                            t.AdvanceTransition(TokeniserState.DoctypeInternalSubset);
                        }
                        else {
                            if (r.MatchConsumeIgnoreCase(DocumentType.PUBLIC_KEY)) {
                                t.doctypePending.pubSysKey = (String)DocumentType.PUBLIC_KEY;
                                t.Transition(TokeniserState.AfterDoctypePublicKeyword);
                            }
                            else {
                                if (r.MatchConsumeIgnoreCase(DocumentType.SYSTEM_KEY)) {
                                    t.doctypePending.pubSysKey = (String)DocumentType.SYSTEM_KEY;
                                    t.Transition(TokeniserState.AfterDoctypeSystemKeyword);
                                }
                                else {
                                    t.Error(this);
                                    t.doctypePending.forceQuirks = true;
                                    t.AdvanceTransition(TokeniserState.BogusDoctype);
                                }
                            }
                        }
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState AfterDoctypeName = new _AfterDoctypeName();

        private sealed class _AfterDoctypePublicKeyword : TokeniserState {
            public _AfterDoctypePublicKeyword() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                char c = r.Consume();
                switch (c) {
                    case '\t':
                    case '\n':
                    case '\r':
                    case '\f':
                    case ' ': {
                        t.Transition(TokeniserState.BeforeDoctypePublicIdentifier);
                        break;
                    }

                    case '"': {
                        t.Error(this);
                        // set public id to empty string
                        t.Transition(TokeniserState.DoctypePublicIdentifier_doubleQuoted);
                        break;
                    }

                    case '\'': {
                        t.Error(this);
                        // set public id to empty string
                        t.Transition(TokeniserState.DoctypePublicIdentifier_singleQuoted);
                        break;
                    }

                    case '>': {
                        t.Error(this);
                        t.doctypePending.forceQuirks = true;
                        t.EmitDoctypePending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.doctypePending.forceQuirks = true;
                        t.EmitDoctypePending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    default: {
                        t.Error(this);
                        t.doctypePending.forceQuirks = true;
                        t.Transition(TokeniserState.BogusDoctype);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState AfterDoctypePublicKeyword = new _AfterDoctypePublicKeyword();

        private sealed class _BeforeDoctypePublicIdentifier : TokeniserState {
            public _BeforeDoctypePublicIdentifier() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                char c = r.Consume();
                switch (c) {
                    case '\t':
                    case '\n':
                    case '\r':
                    case '\f':
                    case ' ': {
                        break;
                    }

                    case '"': {
                        // set public id to empty string
                        t.Transition(TokeniserState.DoctypePublicIdentifier_doubleQuoted);
                        break;
                    }

                    case '\'': {
                        // set public id to empty string
                        t.Transition(TokeniserState.DoctypePublicIdentifier_singleQuoted);
                        break;
                    }

                    case '>': {
                        t.Error(this);
                        t.doctypePending.forceQuirks = true;
                        t.EmitDoctypePending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.doctypePending.forceQuirks = true;
                        t.EmitDoctypePending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    default: {
                        t.Error(this);
                        t.doctypePending.forceQuirks = true;
                        t.Transition(TokeniserState.BogusDoctype);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState BeforeDoctypePublicIdentifier = new _BeforeDoctypePublicIdentifier();

        private sealed class _DoctypePublicIdentifier_doubleQuoted : TokeniserState {
            public _DoctypePublicIdentifier_doubleQuoted() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                char c = r.Consume();
                switch (c) {
                    case '"': {
                        t.Transition(TokeniserState.AfterDoctypePublicIdentifier);
                        break;
                    }

                    case TokeniserState.nullChar: {
                        t.Error(this);
                        t.doctypePending.publicIdentifier.Append(TokeniserState.replacementChar);
                        break;
                    }

                    case '>': {
                        t.Error(this);
                        t.doctypePending.forceQuirks = true;
                        t.EmitDoctypePending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.doctypePending.forceQuirks = true;
                        t.EmitDoctypePending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    default: {
                        t.doctypePending.publicIdentifier.Append(c);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState DoctypePublicIdentifier_doubleQuoted = new _DoctypePublicIdentifier_doubleQuoted
            ();

        private sealed class _DoctypePublicIdentifier_singleQuoted : TokeniserState {
            public _DoctypePublicIdentifier_singleQuoted() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                char c = r.Consume();
                switch (c) {
                    case '\'': {
                        t.Transition(TokeniserState.AfterDoctypePublicIdentifier);
                        break;
                    }

                    case TokeniserState.nullChar: {
                        t.Error(this);
                        t.doctypePending.publicIdentifier.Append(TokeniserState.replacementChar);
                        break;
                    }

                    case '>': {
                        t.Error(this);
                        t.doctypePending.forceQuirks = true;
                        t.EmitDoctypePending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.doctypePending.forceQuirks = true;
                        t.EmitDoctypePending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    default: {
                        t.doctypePending.publicIdentifier.Append(c);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState DoctypePublicIdentifier_singleQuoted = new _DoctypePublicIdentifier_singleQuoted
            ();

        private sealed class _AfterDoctypePublicIdentifier : TokeniserState {
            public _AfterDoctypePublicIdentifier() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                char c = r.Consume();
                switch (c) {
                    case '\t':
                    case '\n':
                    case '\r':
                    case '\f':
                    case ' ': {
                        t.Transition(TokeniserState.BetweenDoctypePublicAndSystemIdentifiers);
                        break;
                    }

                    case '>': {
                        t.EmitDoctypePending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case '"': {
                        t.Error(this);
                        // system id empty
                        t.Transition(TokeniserState.DoctypeSystemIdentifier_doubleQuoted);
                        break;
                    }

                    case '\'': {
                        t.Error(this);
                        // system id empty
                        t.Transition(TokeniserState.DoctypeSystemIdentifier_singleQuoted);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.doctypePending.forceQuirks = true;
                        t.EmitDoctypePending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    default: {
                        t.Error(this);
                        t.doctypePending.forceQuirks = true;
                        t.Transition(TokeniserState.BogusDoctype);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState AfterDoctypePublicIdentifier = new _AfterDoctypePublicIdentifier();

        private sealed class _BetweenDoctypePublicAndSystemIdentifiers : TokeniserState {
            public _BetweenDoctypePublicAndSystemIdentifiers() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                char c = r.Consume();
                switch (c) {
                    case '\t':
                    case '\n':
                    case '\r':
                    case '\f':
                    case ' ': {
                        break;
                    }

                    case '>': {
                        t.EmitDoctypePending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case '[': {
                        if (t.syntax == Document.OutputSettings.Syntax.xml) {
                            t.doctypePending.sawInternalSubset = true;
                            t.Transition(TokeniserState.DoctypeInternalSubset);
                            break;
                        }
                        t.Error(this);
                        t.doctypePending.forceQuirks = true;
                        t.Transition(TokeniserState.BogusDoctype);
                        break;
                    }

                    case '"': {
                        t.Error(this);
                        // system id empty
                        t.Transition(TokeniserState.DoctypeSystemIdentifier_doubleQuoted);
                        break;
                    }

                    case '\'': {
                        t.Error(this);
                        // system id empty
                        t.Transition(TokeniserState.DoctypeSystemIdentifier_singleQuoted);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.doctypePending.forceQuirks = true;
                        t.EmitDoctypePending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    default: {
                        t.Error(this);
                        t.doctypePending.forceQuirks = true;
                        t.Transition(TokeniserState.BogusDoctype);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState BetweenDoctypePublicAndSystemIdentifiers = new _BetweenDoctypePublicAndSystemIdentifiers
            ();

        private sealed class _AfterDoctypeSystemKeyword : TokeniserState {
            public _AfterDoctypeSystemKeyword() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                char c = r.Consume();
                switch (c) {
                    case '\t':
                    case '\n':
                    case '\r':
                    case '\f':
                    case ' ': {
                        t.Transition(TokeniserState.BeforeDoctypeSystemIdentifier);
                        break;
                    }

                    case '>': {
                        t.Error(this);
                        t.doctypePending.forceQuirks = true;
                        t.EmitDoctypePending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case '"': {
                        t.Error(this);
                        // system id empty
                        t.Transition(TokeniserState.DoctypeSystemIdentifier_doubleQuoted);
                        break;
                    }

                    case '\'': {
                        t.Error(this);
                        // system id empty
                        t.Transition(TokeniserState.DoctypeSystemIdentifier_singleQuoted);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.doctypePending.forceQuirks = true;
                        t.EmitDoctypePending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    default: {
                        t.Error(this);
                        t.doctypePending.forceQuirks = true;
                        t.EmitDoctypePending();
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState AfterDoctypeSystemKeyword = new _AfterDoctypeSystemKeyword();

        private sealed class _BeforeDoctypeSystemIdentifier : TokeniserState {
            public _BeforeDoctypeSystemIdentifier() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                char c = r.Consume();
                switch (c) {
                    case '\t':
                    case '\n':
                    case '\r':
                    case '\f':
                    case ' ': {
                        break;
                    }

                    case '"': {
                        // set system id to empty string
                        t.Transition(TokeniserState.DoctypeSystemIdentifier_doubleQuoted);
                        break;
                    }

                    case '\'': {
                        // set public id to empty string
                        t.Transition(TokeniserState.DoctypeSystemIdentifier_singleQuoted);
                        break;
                    }

                    case '>': {
                        t.Error(this);
                        t.doctypePending.forceQuirks = true;
                        t.EmitDoctypePending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.doctypePending.forceQuirks = true;
                        t.EmitDoctypePending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    default: {
                        t.Error(this);
                        t.doctypePending.forceQuirks = true;
                        t.Transition(TokeniserState.BogusDoctype);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState BeforeDoctypeSystemIdentifier = new _BeforeDoctypeSystemIdentifier();

        private sealed class _DoctypeSystemIdentifier_doubleQuoted : TokeniserState {
            public _DoctypeSystemIdentifier_doubleQuoted() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                char c = r.Consume();
                switch (c) {
                    case '"': {
                        t.Transition(TokeniserState.AfterDoctypeSystemIdentifier);
                        break;
                    }

                    case TokeniserState.nullChar: {
                        t.Error(this);
                        t.doctypePending.systemIdentifier.Append(TokeniserState.replacementChar);
                        break;
                    }

                    case '>': {
                        t.Error(this);
                        t.doctypePending.forceQuirks = true;
                        t.EmitDoctypePending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.doctypePending.forceQuirks = true;
                        t.EmitDoctypePending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    default: {
                        t.doctypePending.systemIdentifier.Append(c);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState DoctypeSystemIdentifier_doubleQuoted = new _DoctypeSystemIdentifier_doubleQuoted
            ();

        private sealed class _DoctypeSystemIdentifier_singleQuoted : TokeniserState {
            public _DoctypeSystemIdentifier_singleQuoted() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                char c = r.Consume();
                switch (c) {
                    case '\'': {
                        t.Transition(TokeniserState.AfterDoctypeSystemIdentifier);
                        break;
                    }

                    case TokeniserState.nullChar: {
                        t.Error(this);
                        t.doctypePending.systemIdentifier.Append(TokeniserState.replacementChar);
                        break;
                    }

                    case '>': {
                        t.Error(this);
                        t.doctypePending.forceQuirks = true;
                        t.EmitDoctypePending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.doctypePending.forceQuirks = true;
                        t.EmitDoctypePending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    default: {
                        t.doctypePending.systemIdentifier.Append(c);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState DoctypeSystemIdentifier_singleQuoted = new _DoctypeSystemIdentifier_singleQuoted
            ();

        private sealed class _AfterDoctypeSystemIdentifier : TokeniserState {
            public _AfterDoctypeSystemIdentifier() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                char c = r.Consume();
                switch (c) {
                    case '\t':
                    case '\n':
                    case '\r':
                    case '\f':
                    case ' ': {
                        break;
                    }

                    case '>': {
                        t.EmitDoctypePending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case '[': {
                        if (t.syntax == Document.OutputSettings.Syntax.xml) {
                            t.doctypePending.sawInternalSubset = true;
                            t.Transition(TokeniserState.DoctypeInternalSubset);
                            break;
                        }
                        t.Error(this);
                        t.Transition(TokeniserState.BogusDoctype);
                        // NOT force quirks
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(this);
                        t.doctypePending.forceQuirks = true;
                        t.EmitDoctypePending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    default: {
                        t.Error(this);
                        t.Transition(TokeniserState.BogusDoctype);
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState AfterDoctypeSystemIdentifier = new _AfterDoctypeSystemIdentifier();

        private sealed class _BogusDoctype : TokeniserState {
            public _BogusDoctype() {
            }

//\cond DO_NOT_DOCUMENT
            // NOT force quirks
            internal override void Read(Tokeniser t, CharacterReader r) {
                char c = r.Consume();
                switch (c) {
                    case '>': {
                        t.EmitDoctypePending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EmitDoctypePending();
                        t.Transition(TokeniserState.Data);
                        break;
                    }

                    default: {
                        // ignore char
                        break;
                    }
                }
            }
//\endcond
        }

        public static readonly TokeniserState BogusDoctype = new _BogusDoctype();

        private sealed class _DoctypeInternalSubset : TokeniserState {
            public _DoctypeInternalSubset() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                TokeniserState.ReadDoctypeInternalSubset(t, r, this);
            }
//\endcond
        }

        public static readonly TokeniserState DoctypeInternalSubset = new _DoctypeInternalSubset();

        private sealed class _CdataSection : TokeniserState {
            public _CdataSection() {
            }

//\cond DO_NOT_DOCUMENT
            internal override void Read(Tokeniser t, CharacterReader r) {
                String data = r.ConsumeTo("]]>");
                t.dataBuffer.Append(data);
                if (r.MatchConsume("]]>") || r.IsEmpty()) {
                    t.Emit(new Token.CData(t.dataBuffer.Value()));
                    t.Transition(TokeniserState.Data);
                }
            }
//\endcond
        }

        public static readonly TokeniserState CdataSection = new _CdataSection();

//\cond DO_NOT_DOCUMENT
        // otherwise, buffer underrun, stay in data section
        internal abstract void Read(Tokeniser t, CharacterReader r);
//\endcond

//\cond DO_NOT_DOCUMENT
        internal const char nullChar = '\u0000';
//\endcond

//\cond DO_NOT_DOCUMENT
        // char searches. must be sorted, used in inSorted. MUST update TokeniserStateTest if more arrays are added.
        internal static readonly char[] attributeNameCharsSorted = new char[] { '\t', '\n', '\f', '\r', ' ', '"', 
            '\'', '/', '<', '=', '>', '?' };
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static readonly char[] attributeValueUnquoted = new char[] { TokeniserState.nullChar, '\t', '\n', 
            '\f', '\r', ' ', '"', '&', '\'', '<', '=', '>', '`' };
//\endcond

        private const char replacementChar = Tokeniser.replacementChar;

        private static readonly String replacementStr = Tokeniser.replacementChar.ToString();

        private const char eof = CharacterReader.EOF;

        /// <summary>Handles the common RCDATA, RAWTEXT, and script-data end tag name states.</summary>
        private static void HandleDataEndTag(Tokeniser t, CharacterReader r, TokeniserState elseTransition) {
            if (r.MatchesAsciiAlpha()) {
                String name = r.ConsumeLetterSequence();
                t.tagPending.AppendTagName(name);
                return;
            }
            if (!r.IsEmpty()) {
                char c = r.Current();
                if (IsCustomEndTagNameChar(c) && t.IsAppropriateEndTagPrefix(c)) {
                    r.Advance();
                    t.tagPending.AppendTagName(c);
                    return;
                }
            }
            if (t.IsAppropriateEndTagToken() && !r.IsEmpty()) {
                switch (r.Current()) {
                    case '\t':
                    case '\n':
                    case '\r':
                    case '\f':
                    case ' ': {
                        r.Advance();
                        t.Transition(TokeniserState.BeforeAttributeName);
                        return;
                    }

                    case '/': {
                        r.Advance();
                        t.Transition(TokeniserState.SelfClosingStartTag);
                        return;
                    }

                    case '>': {
                        r.Advance();
                        t.EmitTagPending();
                        t.Transition(TokeniserState.Data);
                        return;
                    }
                }
            }
            t.Emit("</");
            t.Emit(t.tagPending.Name());
            t.Transition(elseTransition);
        }

        // reconsume the current character in the text state
        /// <summary>Test if the character may extend a configured custom text tag name.</summary>
        private static bool IsCustomEndTagNameChar(char c) {
            return c != '<' && c != '/' && c != '>' && !StringUtil.IsWhitespace(c);
        }

        private static void ReadRawData(Tokeniser t, CharacterReader r, TokeniserState current, TokeniserState advance
            ) {
            switch (r.Current()) {
                case '<': {
                    t.AdvanceTransition(advance);
                    break;
                }

                case TokeniserState.nullChar: {
                    t.Error(current);
                    r.Advance();
                    t.Emit(TokeniserState.replacementChar);
                    break;
                }

                case TokeniserState.eof: {
                    t.Emit(new Token.EOF());
                    break;
                }

                default: {
                    String data = r.ConsumeRawData();
                    t.Emit(data);
                    break;
                }
            }
        }

        private static void ReadCharRef(Tokeniser t, TokeniserState advance) {
            int[] c = t.ConsumeCharacterReference(null, false);
            if (c == null) {
                t.Emit('&');
            }
            else {
                t.Emit(c);
            }
            t.Transition(advance);
        }

        /// <summary>Starts a text end tag candidate, or returns to its text state.</summary>
        private static void ReadEndTag(Tokeniser t, CharacterReader r, TokeniserState endTagNameState, TokeniserState
             textState) {
            if (r.MatchesAsciiAlpha()) {
                t.CreateTagPending(false);
                t.Transition(endTagNameState);
            }
            else {
                t.Emit("</");
                t.Transition(textState);
            }
        }

        private static void HandleDataDoubleEscapeTag(Tokeniser t, CharacterReader r, TokeniserState primary, TokeniserState
             fallback) {
            if (r.MatchesAsciiAlpha()) {
                String name = r.ConsumeLetterSequence();
                t.dataBuffer.Append(name);
                t.Emit(name);
                return;
            }
            char c = r.Consume();
            switch (c) {
                case '\t':
                case '\n':
                case '\r':
                case '\f':
                case ' ':
                case '/':
                case '>': {
                    if (t.dataBuffer.Value().Equals("script")) {
                        t.Transition(primary);
                    }
                    else {
                        t.Transition(fallback);
                    }
                    t.Emit(c);
                    break;
                }

                default: {
                    r.Unconsume();
                    t.Transition(fallback);
                    break;
                }
            }
        }

        /// <summary>Reads an XML doctype internal subset as opaque text so it can be re-emitted without parsing declarations.
        ///     </summary>
        /// <remarks>
        /// Reads an XML doctype internal subset as opaque text so it can be re-emitted without parsing declarations.
        /// Only used when in XML mode; HTML spec will drop these as Bogus.
        /// </remarks>
        private static void ReadDoctypeInternalSubset(Tokeniser t, CharacterReader r, TokeniserState current) {
            byte None = 0;
            byte SingleQuote = 1;
            byte DoubleQuote = 2;
            byte Comment = 3;
            byte ProcessingInstruction = 4;
            byte context = None;
            TokenData subset = t.doctypePending.internalSubset;
            while (true) {
                char c = r.Consume();
                switch (c) {
                    case '\'': {
                        subset.Append(c);
                        if (context == None) {
                            context = SingleQuote;
                        }
                        else {
                            if (context == SingleQuote) {
                                context = None;
                            }
                        }
                        break;
                    }

                    case '"': {
                        subset.Append(c);
                        if (context == None) {
                            context = DoubleQuote;
                        }
                        else {
                            if (context == DoubleQuote) {
                                context = None;
                            }
                        }
                        break;
                    }

                    case '<': {
                        subset.Append(c);
                        if (context == None) {
                            if (r.MatchConsume("!--")) {
                                subset.Append("!--");
                                context = Comment;
                            }
                            else {
                                if (r.MatchConsume("?")) {
                                    subset.Append('?');
                                    context = ProcessingInstruction;
                                }
                            }
                        }
                        break;
                    }

                    case '-': {
                        subset.Append(c);
                        if (context == Comment && r.MatchConsume("->")) {
                            subset.Append("->");
                            context = None;
                        }
                        break;
                    }

                    case '?': {
                        subset.Append(c);
                        if (context == ProcessingInstruction && r.Matches('>')) {
                            r.Advance();
                            subset.Append('>');
                            context = None;
                        }
                        break;
                    }

                    case ']': {
                        if (context == None) {
                            String ws = r.ConsumeMatching(new _LambdaAdapter64135((arg0) => StringUtil.IsWhitespace(arg0)));
                            if (r.Matches('>')) {
                                r.Advance();
                                t.EmitDoctypePending();
                                t.Transition(TokeniserState.Data);
                                return;
                            }
                            subset.Append(c);
                            subset.Append(ws);
                            break;
                        }
                        subset.Append(c);
                        break;
                    }

                    case TokeniserState.nullChar: {
                        t.Error(current);
                        subset.Append(TokeniserState.replacementChar);
                        break;
                    }

                    case TokeniserState.eof: {
                        t.EofError(current);
                        t.EmitDoctypePending();
                        t.Transition(TokeniserState.Data);
                        return;
                    }

                    default: {
                        subset.Append(c);
                        break;
                    }
                }
            }
        }

        private sealed class _LambdaAdapter64135 : CharacterReader.CharPredicate {
            private System.Func<char, bool> callback;

            public _LambdaAdapter64135(System.Func<char, bool> callback) {
                this.callback = callback;
            }

            public bool Test(char arg0) {
                return callback(arg0);
            }
        }

        public override string ToString() {
            if (ReferenceEquals(this, Data)) {
                return "Data";
            }
            if (ReferenceEquals(this, CharacterReferenceInData)) {
                return "CharacterReferenceInData";
            }
            if (ReferenceEquals(this, Rcdata)) {
                return "Rcdata";
            }
            if (ReferenceEquals(this, CharacterReferenceInRcdata)) {
                return "CharacterReferenceInRcdata";
            }
            if (ReferenceEquals(this, Rawtext)) {
                return "Rawtext";
            }
            if (ReferenceEquals(this, ScriptData)) {
                return "ScriptData";
            }
            if (ReferenceEquals(this, PLAINTEXT)) {
                return "PLAINTEXT";
            }
            if (ReferenceEquals(this, TagOpen)) {
                return "TagOpen";
            }
            if (ReferenceEquals(this, EndTagOpen)) {
                return "EndTagOpen";
            }
            if (ReferenceEquals(this, TagName)) {
                return "TagName";
            }
            if (ReferenceEquals(this, RcdataLessthanSign)) {
                return "RcdataLessthanSign";
            }
            if (ReferenceEquals(this, RCDATAEndTagOpen)) {
                return "RCDATAEndTagOpen";
            }
            if (ReferenceEquals(this, RCDATAEndTagName)) {
                return "RCDATAEndTagName";
            }
            if (ReferenceEquals(this, RawtextLessthanSign)) {
                return "RawtextLessthanSign";
            }
            if (ReferenceEquals(this, RawtextEndTagOpen)) {
                return "RawtextEndTagOpen";
            }
            if (ReferenceEquals(this, RawtextEndTagName)) {
                return "RawtextEndTagName";
            }
            if (ReferenceEquals(this, ScriptDataLessthanSign)) {
                return "ScriptDataLessthanSign";
            }
            if (ReferenceEquals(this, ScriptDataEndTagOpen)) {
                return "ScriptDataEndTagOpen";
            }
            if (ReferenceEquals(this, ScriptDataEndTagName)) {
                return "ScriptDataEndTagName";
            }
            if (ReferenceEquals(this, ScriptDataEscapeStart)) {
                return "ScriptDataEscapeStart";
            }
            if (ReferenceEquals(this, ScriptDataEscapeStartDash)) {
                return "ScriptDataEscapeStartDash";
            }
            if (ReferenceEquals(this, ScriptDataEscaped)) {
                return "ScriptDataEscaped";
            }
            if (ReferenceEquals(this, ScriptDataEscapedDash)) {
                return "ScriptDataEscapedDash";
            }
            if (ReferenceEquals(this, ScriptDataEscapedDashDash)) {
                return "ScriptDataEscapedDashDash";
            }
            if (ReferenceEquals(this, ScriptDataEscapedLessthanSign)) {
                return "ScriptDataEscapedLessthanSign";
            }
            if (ReferenceEquals(this, ScriptDataEscapedEndTagOpen)) {
                return "ScriptDataEscapedEndTagOpen";
            }
            if (ReferenceEquals(this, ScriptDataEscapedEndTagName)) {
                return "ScriptDataEscapedEndTagName";
            }
            if (ReferenceEquals(this, ScriptDataDoubleEscapeStart)) {
                return "ScriptDataDoubleEscapeStart";
            }
            if (ReferenceEquals(this, ScriptDataDoubleEscaped)) {
                return "ScriptDataDoubleEscaped";
            }
            if (ReferenceEquals(this, ScriptDataDoubleEscapedDash)) {
                return "ScriptDataDoubleEscapedDash";
            }
            if (ReferenceEquals(this, ScriptDataDoubleEscapedDashDash)) {
                return "ScriptDataDoubleEscapedDashDash";
            }
            if (ReferenceEquals(this, ScriptDataDoubleEscapedLessthanSign)) {
                return "ScriptDataDoubleEscapedLessthanSign";
            }
            if (ReferenceEquals(this, ScriptDataDoubleEscapeEnd)) {
                return "ScriptDataDoubleEscapeEnd";
            }
            if (ReferenceEquals(this, BeforeAttributeName)) {
                return "BeforeAttributeName";
            }
            if (ReferenceEquals(this, AttributeName)) {
                return "AttributeName";
            }
            if (ReferenceEquals(this, AfterAttributeName)) {
                return "AfterAttributeName";
            }
            if (ReferenceEquals(this, BeforeAttributeValue)) {
                return "BeforeAttributeValue";
            }
            if (ReferenceEquals(this, AttributeValue_doubleQuoted)) {
                return "AttributeValue_doubleQuoted";
            }
            if (ReferenceEquals(this, AttributeValue_singleQuoted)) {
                return "AttributeValue_singleQuoted";
            }
            if (ReferenceEquals(this, AttributeValue_unquoted)) {
                return "AttributeValue_unquoted";
            }
            if (ReferenceEquals(this, AfterAttributeValue_quoted)) {
                return "AfterAttributeValue_quoted";
            }
            if (ReferenceEquals(this, SelfClosingStartTag)) {
                return "SelfClosingStartTag";
            }
            if (ReferenceEquals(this, BogusComment)) {
                return "BogusComment";
            }
            if (ReferenceEquals(this, MarkupDeclarationOpen)) {
                return "MarkupDeclarationOpen";
            }
            if (ReferenceEquals(this, MarkupProcessingOpen)) {
                return "MarkupProcessingOpen";
            }
            if (ReferenceEquals(this, CommentStart)) {
                return "CommentStart";
            }
            if (ReferenceEquals(this, CommentStartDash)) {
                return "CommentStartDash";
            }
            if (ReferenceEquals(this, Comment)) {
                return "Comment";
            }
            if (ReferenceEquals(this, CommentEndDash)) {
                return "CommentEndDash";
            }
            if (ReferenceEquals(this, CommentEnd)) {
                return "CommentEnd";
            }
            if (ReferenceEquals(this, CommentEndBang)) {
                return "CommentEndBang";
            }
            if (ReferenceEquals(this, Doctype)) {
                return "Doctype";
            }
            if (ReferenceEquals(this, BeforeDoctypeName)) {
                return "BeforeDoctypeName";
            }
            if (ReferenceEquals(this, DoctypeName)) {
                return "DoctypeName";
            }
            if (ReferenceEquals(this, AfterDoctypeName)) {
                return "AfterDoctypeName";
            }
            if (ReferenceEquals(this, AfterDoctypePublicKeyword)) {
                return "AfterDoctypePublicKeyword";
            }
            if (ReferenceEquals(this, BeforeDoctypePublicIdentifier)) {
                return "BeforeDoctypePublicIdentifier";
            }
            if (ReferenceEquals(this, DoctypePublicIdentifier_doubleQuoted)) {
                return "DoctypePublicIdentifier_doubleQuoted";
            }
            if (ReferenceEquals(this, DoctypePublicIdentifier_singleQuoted)) {
                return "DoctypePublicIdentifier_singleQuoted";
            }
            if (ReferenceEquals(this, AfterDoctypePublicIdentifier)) {
                return "AfterDoctypePublicIdentifier";
            }
            if (ReferenceEquals(this, BetweenDoctypePublicAndSystemIdentifiers)) {
                return "BetweenDoctypePublicAndSystemIdentifiers";
            }
            if (ReferenceEquals(this, AfterDoctypeSystemKeyword)) {
                return "AfterDoctypeSystemKeyword";
            }
            if (ReferenceEquals(this, BeforeDoctypeSystemIdentifier)) {
                return "BeforeDoctypeSystemIdentifier";
            }
            if (ReferenceEquals(this, DoctypeSystemIdentifier_doubleQuoted)) {
                return "DoctypeSystemIdentifier_doubleQuoted";
            }
            if (ReferenceEquals(this, DoctypeSystemIdentifier_singleQuoted)) {
                return "DoctypeSystemIdentifier_singleQuoted";
            }
            if (ReferenceEquals(this, AfterDoctypeSystemIdentifier)) {
                return "AfterDoctypeSystemIdentifier";
            }
            if (ReferenceEquals(this, BogusDoctype)) {
                return "BogusDoctype";
            }
            if (ReferenceEquals(this, DoctypeInternalSubset)) {
                return "DoctypeInternalSubset";
            }
            if (ReferenceEquals(this, CdataSection)) {
                return "CdataSection";
            }
            return base.ToString();
        }
    }
//\endcond
}
