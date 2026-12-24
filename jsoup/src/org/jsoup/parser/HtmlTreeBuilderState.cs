/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using Org.Jsoup.Helper;
using Org.Jsoup.Internal;
using Org.Jsoup.Nodes;

namespace Org.Jsoup.Parser {
//\cond DO_NOT_DOCUMENT
    /// <summary>The Tree Builder's current state.</summary>
    /// <remarks>The Tree Builder's current state. Each state embodies the processing for the state, and transitions to other states.
    ///     </remarks>
    internal abstract class HtmlTreeBuilderState {
        private sealed class _Initial : HtmlTreeBuilderState {
            public _Initial() {
            }

//\cond DO_NOT_DOCUMENT
            internal override bool Process(Token t, HtmlTreeBuilder tb) {
                if (HtmlTreeBuilderState.IsWhitespace(t)) {
                    return true;
                }
                else {
                    // ignore whitespace until we get the first content
                    if (t.IsComment()) {
                        tb.InsertCommentNode(t.AsComment());
                    }
                    else {
                        if (t.IsDoctype()) {
                            // todo: parse error check on expected doctypes
                            Token.Doctype d = t.AsDoctype();
                            DocumentType doctype = new DocumentType(tb.settings.NormalizeTag(d.GetName()), d.GetPublicIdentifier(), d.
                                GetSystemIdentifier());
                            doctype.SetPubSysKey(d.GetPubSysKey());
                            tb.GetDocument().AppendChild(doctype);
                            tb.OnNodeInserted(doctype);
                            // todo: quirk state check on more doctype ids, if deemed useful (most are ancient legacy and presumably irrelevant)
                            if (d.IsForceQuirks() || !doctype.Name().Equals("html") || iText.Sharpen.Runtime.JavaString.EqualsIgnoreCase
                                (doctype.GetPublicId(), "HTML")) {
                                tb.GetDocument().GetQuirksMode(Document.QuirksMode.quirks);
                            }
                            tb.Transition(HtmlTreeBuilderState.BeforeHtml);
                        }
                        else {
                            // todo: check not iframe srcdoc
                            tb.GetDocument().GetQuirksMode(Document.QuirksMode.quirks);
                            // missing doctype
                            tb.Transition(HtmlTreeBuilderState.BeforeHtml);
                            return tb.Process(t);
                        }
                    }
                }
                // re-process token
                return true;
            }
//\endcond
        }

        public static readonly HtmlTreeBuilderState Initial = new _Initial();

        private sealed class _BeforeHtml : HtmlTreeBuilderState {
            public _BeforeHtml() {
            }

//\cond DO_NOT_DOCUMENT
            internal override bool Process(Token t, HtmlTreeBuilder tb) {
                if (t.IsDoctype()) {
                    tb.Error(this);
                    return false;
                }
                else {
                    if (t.IsComment()) {
                        tb.InsertCommentNode(t.AsComment());
                    }
                    else {
                        if (HtmlTreeBuilderState.IsWhitespace(t)) {
                            tb.InsertCharacterNode(t.AsCharacter());
                        }
                        else {
                            // out of spec - include whitespace
                            if (t.IsStartTag() && t.AsStartTag().NormalName().Equals("html")) {
                                tb.InsertElementFor(t.AsStartTag());
                                tb.Transition(HtmlTreeBuilderState.BeforeHead);
                            }
                            else {
                                if (t.IsEndTag() && (StringUtil.InSorted(t.AsEndTag().NormalName(), HtmlTreeBuilderState.Constants.BeforeHtmlToHead
                                    ))) {
                                    return this.AnythingElse(t, tb);
                                }
                                else {
                                    if (t.IsEndTag()) {
                                        tb.Error(this);
                                        return false;
                                    }
                                    else {
                                        return this.AnythingElse(t, tb);
                                    }
                                }
                            }
                        }
                    }
                }
                return true;
            }
//\endcond

            private bool AnythingElse(Token t, HtmlTreeBuilder tb) {
                tb.ProcessStartTag("html");
                tb.Transition(HtmlTreeBuilderState.BeforeHead);
                return tb.Process(t);
            }
        }

        public static readonly HtmlTreeBuilderState BeforeHtml = new _BeforeHtml();

        private sealed class _BeforeHead : HtmlTreeBuilderState {
            public _BeforeHead() {
            }

//\cond DO_NOT_DOCUMENT
            internal override bool Process(Token t, HtmlTreeBuilder tb) {
                if (HtmlTreeBuilderState.IsWhitespace(t)) {
                    tb.InsertCharacterNode(t.AsCharacter());
                }
                else {
                    // out of spec - include whitespace
                    if (t.IsComment()) {
                        tb.InsertCommentNode(t.AsComment());
                    }
                    else {
                        if (t.IsDoctype()) {
                            tb.Error(this);
                            return false;
                        }
                        else {
                            if (t.IsStartTag() && t.AsStartTag().NormalName().Equals("html")) {
                                return HtmlTreeBuilderState.InBody.Process(t, tb);
                            }
                            else {
                                // does not transition
                                if (t.IsStartTag() && t.AsStartTag().NormalName().Equals("head")) {
                                    Element head = tb.InsertElementFor(t.AsStartTag());
                                    tb.SetHeadElement(head);
                                    tb.Transition(HtmlTreeBuilderState.InHead);
                                }
                                else {
                                    if (t.IsEndTag() && (StringUtil.InSorted(t.AsEndTag().NormalName(), HtmlTreeBuilderState.Constants.BeforeHtmlToHead
                                        ))) {
                                        tb.ProcessStartTag("head");
                                        return tb.Process(t);
                                    }
                                    else {
                                        if (t.IsEndTag()) {
                                            tb.Error(this);
                                            return false;
                                        }
                                        else {
                                            tb.ProcessStartTag("head");
                                            return tb.Process(t);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                return true;
            }
//\endcond
        }

        public static readonly HtmlTreeBuilderState BeforeHead = new _BeforeHead();

        private sealed class _InHead : HtmlTreeBuilderState {
            public _InHead() {
            }

//\cond DO_NOT_DOCUMENT
            internal override bool Process(Token t, HtmlTreeBuilder tb) {
                if (HtmlTreeBuilderState.IsWhitespace(t)) {
                    tb.InsertCharacterNode(t.AsCharacter());
                    // out of spec - include whitespace
                    return true;
                }
                String name;
                switch (t.type) {
                    case Token.TokenType.Comment: {
                        tb.InsertCommentNode(t.AsComment());
                        break;
                    }

                    case Token.TokenType.Doctype: {
                        tb.Error(this);
                        return false;
                    }

                    case Token.TokenType.StartTag: {
                        Token.StartTag start = t.AsStartTag();
                        name = start.NormalName();
                        if (name.Equals("html")) {
                            return HtmlTreeBuilderState.InBody.Process(t, tb);
                        }
                        else {
                            if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InHeadEmpty)) {
                                Element el = tb.InsertEmptyElementFor(start);
                                // jsoup special: update base the first time it is seen
                                if (name.Equals("base") && el.HasAttr("href")) {
                                    tb.MaybeSetBaseUri(el);
                                }
                            }
                            else {
                                if (name.Equals("meta")) {
                                    tb.InsertEmptyElementFor(start);
                                }
                                else {
                                    if (name.Equals("title")) {
                                        HtmlTreeBuilderState.HandleTextState(start, tb, tb.TagFor(start).TextState());
                                    }
                                    else {
                                        if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InHeadRaw)) {
                                            HtmlTreeBuilderState.HandleTextState(start, tb, tb.TagFor(start).TextState());
                                        }
                                        else {
                                            if (name.Equals("noscript")) {
                                                tb.StartNoscript(start);
                                            }
                                            else {
                                                if (name.Equals("script")) {
                                                    // skips some script rules as won't execute them
                                                    HtmlTreeBuilderState.HandleTextState(start, tb, (TokeniserState)TokeniserState.ScriptData);
                                                }
                                                else {
                                                    if (name.Equals("head")) {
                                                        tb.Error(this);
                                                        return false;
                                                    }
                                                    else {
                                                        if (name.Equals("template")) {
                                                            tb.InsertElementFor(start);
                                                            tb.InsertMarkerToFormattingElements();
                                                            tb.FramesetOk(false);
                                                            tb.Transition(HtmlTreeBuilderState.InTemplate);
                                                            tb.PushTemplateMode(HtmlTreeBuilderState.InTemplate);
                                                        }
                                                        else {
                                                            return this.AnythingElse(t, tb);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        break;
                    }

                    case Token.TokenType.EndTag: {
                        Token.EndTag end = t.AsEndTag();
                        name = end.NormalName();
                        if (name.Equals("head")) {
                            tb.Pop();
                            tb.Transition(HtmlTreeBuilderState.AfterHead);
                        }
                        else {
                            if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InHeadEnd)) {
                                return this.AnythingElse(t, tb);
                            }
                            else {
                                if (name.Equals("template")) {
                                    if (!tb.OnStackAboveContext(name)) {
                                        tb.Error(this);
                                    }
                                    else {
                                        tb.GenerateImpliedEndTags(true);
                                        if (!tb.CurrentElementIs(name)) {
                                            tb.Error(this);
                                        }
                                        tb.PopStackToClose(name);
                                        tb.ClearFormattingElementsToLastMarker();
                                        tb.PopTemplateMode();
                                        tb.ResetInsertionMode();
                                    }
                                }
                                else {
                                    tb.Error(this);
                                    return false;
                                }
                            }
                        }
                        break;
                    }

                    default: {
                        return this.AnythingElse(t, tb);
                    }
                }
                return true;
            }
//\endcond

            private bool AnythingElse(Token t, TreeBuilder tb) {
                tb.ProcessEndTag("head");
                return tb.Process(t);
            }
        }

        public static readonly HtmlTreeBuilderState InHead = new _InHead();

        private sealed class _AfterHead : HtmlTreeBuilderState {
            public _AfterHead() {
            }

//\cond DO_NOT_DOCUMENT
            internal override bool Process(Token t, HtmlTreeBuilder tb) {
                if (HtmlTreeBuilderState.IsWhitespace(t)) {
                    tb.InsertCharacterNode(t.AsCharacter());
                }
                else {
                    if (t.IsComment()) {
                        tb.InsertCommentNode(t.AsComment());
                    }
                    else {
                        if (t.IsDoctype()) {
                            tb.Error(this);
                        }
                        else {
                            if (t.IsStartTag()) {
                                Token.StartTag startTag = t.AsStartTag();
                                String name = startTag.NormalName();
                                if (name.Equals("html")) {
                                    return tb.Process(t, HtmlTreeBuilderState.InBody);
                                }
                                else {
                                    if (name.Equals("body")) {
                                        tb.InsertElementFor(startTag);
                                        tb.FramesetOk(false);
                                        tb.Transition(HtmlTreeBuilderState.InBody);
                                    }
                                    else {
                                        if (name.Equals("frameset")) {
                                            tb.InsertElementFor(startTag);
                                            tb.Transition(HtmlTreeBuilderState.InFrameset);
                                        }
                                        else {
                                            if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InBodyStartToHead)) {
                                                tb.Error(this);
                                                Element head = tb.GetHeadElement();
                                                tb.Push(head);
                                                tb.Process(t, HtmlTreeBuilderState.InHead);
                                                tb.RemoveFromStack(head);
                                            }
                                            else {
                                                if (name.Equals("head")) {
                                                    tb.Error(this);
                                                    return false;
                                                }
                                                else {
                                                    this.AnythingElse(t, tb);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            else {
                                if (t.IsEndTag()) {
                                    String name = t.AsEndTag().NormalName();
                                    if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.AfterHeadBody)) {
                                        this.AnythingElse(t, tb);
                                    }
                                    else {
                                        if (name.Equals("template")) {
                                            tb.Process(t, HtmlTreeBuilderState.InHead);
                                        }
                                        else {
                                            tb.Error(this);
                                            return false;
                                        }
                                    }
                                }
                                else {
                                    this.AnythingElse(t, tb);
                                }
                            }
                        }
                    }
                }
                return true;
            }
//\endcond

            private bool AnythingElse(Token t, HtmlTreeBuilder tb) {
                tb.ProcessStartTag("body");
                tb.FramesetOk(true);
                return tb.Process(t);
            }
        }

        public static readonly HtmlTreeBuilderState AfterHead = new _AfterHead();

        private sealed class _InBody : HtmlTreeBuilderState {
            public _InBody() {
            }

//\cond DO_NOT_DOCUMENT
            internal override bool Process(Token t, HtmlTreeBuilder tb) {
                switch (t.type) {
                    case Token.TokenType.Character: {
                        Token.Character c = t.AsCharacter();
                        if (tb.FramesetOk() && HtmlTreeBuilderState.IsWhitespace(c)) {
                            // don't check if whitespace if frames already closed
                            tb.ReconstructFormattingElements();
                            tb.InsertCharacterNode(c);
                        }
                        else {
                            tb.ReconstructFormattingElements();
                            tb.InsertCharacterNode(c);
                            // strips nulls
                            tb.FramesetOk(false);
                        }
                        break;
                    }

                    case Token.TokenType.Comment: {
                        tb.InsertCommentNode(t.AsComment());
                        break;
                    }

                    case Token.TokenType.Doctype: {
                        tb.Error(this);
                        return false;
                    }

                    case Token.TokenType.StartTag: {
                        return this.InBodyStartTag(t, tb);
                    }

                    case Token.TokenType.EndTag: {
                        return this.InBodyEndTag(t, tb);
                    }

                    case Token.TokenType.EOF: {
                        if (tb.TemplateModeSize() > 0) {
                            return tb.Process(t, HtmlTreeBuilderState.InTemplate);
                        }
                        if (tb.OnStackNot(HtmlTreeBuilderState.Constants.InBodyEndOtherErrors)) {
                            tb.Error(this);
                        }
                        // stop parsing
                        break;
                    }

                    default: {
                        Validate.Wtf("Unexpected state: " + t.type);
                        break;
                    }
                }
                // XmlDecl only in XmlTreeBuilder
                return true;
            }
//\endcond

            private bool InBodyStartTag(Token t, HtmlTreeBuilder tb) {
                Token.StartTag startTag = t.AsStartTag();
                String name = startTag.NormalName();
                List<Element> stack;
                Element el;
                switch (name) {
                    case "a": {
                        if (tb.GetActiveFormattingElement("a") != null) {
                            tb.Error(this);
                            tb.ProcessEndTag("a");
                            // still on stack?
                            Element remainingA = tb.GetFromStack("a");
                            if (remainingA != null) {
                                tb.RemoveFromActiveFormattingElements(remainingA);
                                tb.RemoveFromStack(remainingA);
                            }
                        }
                        tb.ReconstructFormattingElements();
                        el = tb.InsertElementFor(startTag);
                        tb.PushActiveFormattingElements(el);
                        break;
                    }

                    case "span": {
                        // same as final else, but short circuits lots of checks
                        tb.ReconstructFormattingElements();
                        tb.InsertElementFor(startTag);
                        break;
                    }

                    case "li": {
                        tb.FramesetOk(false);
                        stack = tb.GetStack();
                        for (int i = stack.Count - 1; i > 0; i--) {
                            el = stack[i];
                            if (el.NameIs("li")) {
                                tb.ProcessEndTag("li");
                                break;
                            }
                            if (HtmlTreeBuilder.IsSpecial(el) && !StringUtil.InSorted(el.NormalName(), HtmlTreeBuilderState.Constants.
                                InBodyStartLiBreakers)) {
                                break;
                            }
                        }
                        if (tb.InButtonScope("p")) {
                            tb.ProcessEndTag("p");
                        }
                        tb.InsertElementFor(startTag);
                        break;
                    }

                    case "html": {
                        tb.Error(this);
                        if (tb.OnStack("template")) {
                            return false;
                        }
                        // ignore
                        // otherwise, merge attributes onto real html (if present)
                        stack = tb.GetStack();
                        if (stack.Count > 0) {
                            Element html = tb.GetStack()[0];
                            HtmlTreeBuilderState.MergeAttributes(startTag, html);
                        }
                        break;
                    }

                    case "body": {
                        tb.Error(this);
                        stack = tb.GetStack();
                        if (stack.Count < 2 || (stack.Count > 2 && !stack[1].NameIs("body")) || tb.OnStack("template")) {
                            // only in fragment case
                            return false;
                        }
                        else {
                            // ignore
                            tb.FramesetOk(false);
                            // will be on stack if this is a nested body. won't be if closed (which is a variance from spec, which leaves it on)
                            Element body = tb.GetFromStack("body");
                            if (body != null) {
                                HtmlTreeBuilderState.MergeAttributes(startTag, body);
                            }
                        }
                        break;
                    }

                    case "frameset": {
                        tb.Error(this);
                        stack = tb.GetStack();
                        if (stack.Count < 2 || (stack.Count > 2 && !stack[1].NameIs("body"))) {
                            // only in fragment case
                            return false;
                        }
                        else {
                            // ignore
                            if (!tb.FramesetOk()) {
                                return false;
                            }
                            else {
                                // ignore frameset
                                Element second = stack[1];
                                if (((Element)second.Parent()) != null) {
                                    second.Remove();
                                }
                                // pop up to html element
                                while (stack.Count > 1) {
                                    iText.Sharpen.Runtime.JavaList.RemoveAt(stack, stack.Count - 1);
                                }
                                tb.InsertElementFor(startTag);
                                tb.Transition(HtmlTreeBuilderState.InFrameset);
                            }
                        }
                        break;
                    }

                    case "form": {
                        if (tb.GetFormElement() != null && !tb.OnStack("template")) {
                            tb.Error(this);
                            return false;
                        }
                        if (tb.InButtonScope("p")) {
                            tb.CloseElement("p");
                        }
                        tb.InsertFormElement(startTag, true, true);
                        // won't associate to any template
                        break;
                    }

                    case "plaintext": {
                        if (tb.InButtonScope("p")) {
                            tb.ProcessEndTag("p");
                        }
                        tb.InsertElementFor(startTag);
                        tb.tokeniser.Transition(TokeniserState.PLAINTEXT);
                        // once in, never gets out
                        break;
                    }

                    case "button": {
                        if (tb.InButtonScope("button")) {
                            // close and reprocess
                            tb.Error(this);
                            tb.ProcessEndTag("button");
                            tb.Process(startTag);
                        }
                        else {
                            tb.ReconstructFormattingElements();
                            tb.InsertElementFor(startTag);
                            tb.FramesetOk(false);
                        }
                        break;
                    }

                    case "nobr": {
                        tb.ReconstructFormattingElements();
                        if (tb.InScope("nobr")) {
                            tb.Error(this);
                            tb.ProcessEndTag("nobr");
                            tb.ReconstructFormattingElements();
                        }
                        el = tb.InsertElementFor(startTag);
                        tb.PushActiveFormattingElements(el);
                        break;
                    }

                    case "table": {
                        if (tb.GetDocument().GetQuirksMode() != Document.QuirksMode.quirks && tb.InButtonScope("p")) {
                            tb.ProcessEndTag("p");
                        }
                        tb.InsertElementFor(startTag);
                        tb.FramesetOk(false);
                        tb.Transition(HtmlTreeBuilderState.InTable);
                        break;
                    }

                    case "input": {
                        tb.ReconstructFormattingElements();
                        el = tb.InsertEmptyElementFor(startTag);
                        if (!iText.Sharpen.Runtime.JavaString.EqualsIgnoreCase(el.Attr("type"), "hidden")) {
                            tb.FramesetOk(false);
                        }
                        break;
                    }

                    case "hr": {
                        if (tb.InButtonScope("p")) {
                            tb.ProcessEndTag("p");
                        }
                        tb.InsertEmptyElementFor(startTag);
                        tb.FramesetOk(false);
                        break;
                    }

                    case "image": {
                        if (tb.GetFromStack("svg") == null) {
                            return tb.Process(startTag.Name("img"));
                        }
                        else {
                            // change <image> to <img>, unless in svg
                            tb.InsertElementFor(startTag);
                        }
                        break;
                    }

                    case "textarea": {
                        tb.FramesetOk(false);
                        HtmlTreeBuilderState.HandleTextState(startTag, tb, tb.TagFor(startTag).TextState());
                        break;
                    }

                    case "xmp": {
                        if (tb.InButtonScope("p")) {
                            tb.ProcessEndTag("p");
                        }
                        tb.ReconstructFormattingElements();
                        tb.FramesetOk(false);
                        HtmlTreeBuilderState.HandleTextState(startTag, tb, tb.TagFor(startTag).TextState());
                        break;
                    }

                    case "iframe": {
                        tb.FramesetOk(false);
                        HtmlTreeBuilderState.HandleTextState(startTag, tb, tb.TagFor(startTag).TextState());
                        break;
                    }

                    case "noembed": {
                        HtmlTreeBuilderState.HandleTextState(startTag, tb, tb.TagFor(startTag).TextState());
                        break;
                    }

                    case "noscript": {
                        tb.ReconstructFormattingElements();
                        tb.StartNoscript(startTag);
                        break;
                    }

                    case "select": {
                        tb.ReconstructFormattingElements();
                        tb.InsertElementFor(startTag);
                        tb.FramesetOk(false);
                        if (startTag.selfClosing) {
                            break;
                        }
                        // don't change states if not added to the stack
                        HtmlTreeBuilderState state = tb.State();
                        if (state.Equals(HtmlTreeBuilderState.InTable) || state.Equals(HtmlTreeBuilderState.InCaption) || state.Equals
                            (HtmlTreeBuilderState.InTableBody) || state.Equals(HtmlTreeBuilderState.InRow) || state.Equals(HtmlTreeBuilderState
                            .InCell)) {
                            tb.Transition(HtmlTreeBuilderState.InSelectInTable);
                        }
                        else {
                            tb.Transition(HtmlTreeBuilderState.InSelect);
                        }
                        break;
                    }

                    case "math": {
                        tb.ReconstructFormattingElements();
                        tb.InsertForeignElementFor(startTag, Org.Jsoup.Parser.Parser.NamespaceMathml);
                        break;
                    }

                    case "svg": {
                        tb.ReconstructFormattingElements();
                        tb.InsertForeignElementFor(startTag, Org.Jsoup.Parser.Parser.NamespaceSvg);
                        break;
                    }

                    // static final String[] Headings = new String[]{"h1", "h2", "h3", "h4", "h5", "h6"};
                    case "h1":
                    case "h2":
                    case "h3":
                    case "h4":
                    case "h5":
                    case "h6": {
                        if (tb.InButtonScope("p")) {
                            tb.ProcessEndTag("p");
                        }
                        if (tb.HasCurrentElement() && StringUtil.InSorted(tb.CurrentElement().NormalName(), HtmlTreeBuilderState.Constants
                            .Headings)) {
                            tb.Error(this);
                            tb.Pop();
                        }
                        tb.InsertElementFor(startTag);
                        break;
                    }

                    // static final String[] InBodyStartPreListing = new String[]{"listing", "pre"};
                    case "pre":
                    case "listing": {
                        if (tb.InButtonScope("p")) {
                            tb.ProcessEndTag("p");
                        }
                        tb.InsertElementFor(startTag);
                        tb.reader.MatchConsume("\n");
                        // ignore LF if next token
                        tb.FramesetOk(false);
                        break;
                    }

                    // static final String[] DdDt = new String[]{"dd", "dt"};
                    case "dd":
                    case "dt": {
                        tb.FramesetOk(false);
                        stack = tb.GetStack();
                        int bottom = stack.Count - 1;
                        int upper = bottom >= MaxStackScan ? bottom - MaxStackScan : 0;
                        for (int i = bottom; i >= upper; i--) {
                            el = stack[i];
                            if (StringUtil.InSorted(el.NormalName(), HtmlTreeBuilderState.Constants.DdDt)) {
                                tb.ProcessEndTag(el.NormalName());
                                break;
                            }
                            if (HtmlTreeBuilder.IsSpecial(el) && !StringUtil.InSorted(el.NormalName(), HtmlTreeBuilderState.Constants.
                                InBodyStartLiBreakers)) {
                                break;
                            }
                        }
                        if (tb.InButtonScope("p")) {
                            tb.ProcessEndTag("p");
                        }
                        tb.InsertElementFor(startTag);
                        break;
                    }

                    case "optgroup":
                    case "option": {
                        if (tb.CurrentElementIs("option")) {
                            tb.ProcessEndTag("option");
                        }
                        tb.ReconstructFormattingElements();
                        tb.InsertElementFor(startTag);
                        break;
                    }

                    case "rb":
                    case "rtc": {
                        if (tb.InScope("ruby")) {
                            tb.GenerateImpliedEndTags();
                            if (!tb.CurrentElementIs("ruby")) {
                                tb.Error(this);
                            }
                        }
                        tb.InsertElementFor(startTag);
                        break;
                    }

                    case "rp":
                    case "rt": {
                        if (tb.InScope("ruby")) {
                            tb.GenerateImpliedEndTags("rtc");
                            if (!tb.CurrentElementIs("rtc") && !tb.CurrentElementIs("ruby")) {
                                tb.Error(this);
                            }
                        }
                        tb.InsertElementFor(startTag);
                        break;
                    }

                    // InBodyStartEmptyFormatters:
                    case "area":
                    case "br":
                    case "embed":
                    case "img":
                    case "keygen":
                    case "wbr": {
                        tb.ReconstructFormattingElements();
                        tb.InsertEmptyElementFor(startTag);
                        tb.FramesetOk(false);
                        break;
                    }

                    // Formatters:
                    case "b":
                    case "big":
                    case "code":
                    case "em":
                    case "font":
                    case "i":
                    case "s":
                    case "small":
                    case "strike":
                    case "strong":
                    case "tt":
                    case "u": {
                        tb.ReconstructFormattingElements();
                        el = tb.InsertElementFor(startTag);
                        tb.PushActiveFormattingElements(el);
                        break;
                    }

                    default: {
                        Org.Jsoup.Parser.Tag tag = tb.TagFor(startTag);
                        TokeniserState textState = tag.TextState();
                        if (textState != null) {
                            // custom rcdata or rawtext (if we were in head, will have auto-transitioned here)
                            HtmlTreeBuilderState.HandleTextState(startTag, tb, (TokeniserState)textState);
                        }
                        else {
                            if (!tag.IsKnownTag()) {
                                // no other special rules for custom tags
                                tb.InsertElementFor(startTag);
                            }
                            else {
                                if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InBodyStartPClosers)) {
                                    if (tb.InButtonScope("p")) {
                                        tb.ProcessEndTag("p");
                                    }
                                    tb.InsertElementFor(startTag);
                                }
                                else {
                                    if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InBodyStartToHead)) {
                                        return tb.Process(t, HtmlTreeBuilderState.InHead);
                                    }
                                    else {
                                        if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InBodyStartApplets)) {
                                            tb.ReconstructFormattingElements();
                                            tb.InsertElementFor(startTag);
                                            tb.InsertMarkerToFormattingElements();
                                            tb.FramesetOk(false);
                                        }
                                        else {
                                            if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InBodyStartMedia)) {
                                                tb.InsertEmptyElementFor(startTag);
                                            }
                                            else {
                                                if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InBodyStartDrop)) {
                                                    tb.Error(this);
                                                    return false;
                                                }
                                                else {
                                                    tb.ReconstructFormattingElements();
                                                    tb.InsertElementFor(startTag);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        break;
                    }
                }
                return true;
            }

            private const int MaxStackScan = 24;

            // used for DD / DT scan, prevents runaway
            private bool InBodyEndTag(Token t, HtmlTreeBuilder tb) {
                Token.EndTag endTag = t.AsEndTag();
                String name = endTag.NormalName();
                switch (name) {
                    case "template": {
                        tb.Process(t, HtmlTreeBuilderState.InHead);
                        break;
                    }

                    case "sarcasm":
                    // *sigh*
                    case "span": {
                        // same as final fall through, but saves short circuit
                        return this.AnyOtherEndTag(t, tb);
                    }

                    case "li": {
                        if (!tb.InListItemScope(name)) {
                            tb.Error(this);
                            return false;
                        }
                        else {
                            tb.GenerateImpliedEndTags(name);
                            if (!tb.CurrentElementIs(name)) {
                                tb.Error(this);
                            }
                            tb.PopStackToClose(name);
                        }
                        break;
                    }

                    case "body": {
                        if (!tb.InScope("body")) {
                            tb.Error(this);
                            return false;
                        }
                        else {
                            if (tb.OnStackNot(HtmlTreeBuilderState.Constants.InBodyEndOtherErrors)) {
                                tb.Error(this);
                            }
                            tb.TrackNodePosition(tb.GetFromStack("body"), false);
                            // track source position of close; body is left on stack, in case of trailers
                            tb.Transition(HtmlTreeBuilderState.AfterBody);
                        }
                        break;
                    }

                    case "html": {
                        if (!tb.OnStack("body")) {
                            tb.Error(this);
                            return false;
                        }
                        else {
                            // ignore
                            if (tb.OnStackNot(HtmlTreeBuilderState.Constants.InBodyEndOtherErrors)) {
                                tb.Error(this);
                            }
                            tb.Transition(HtmlTreeBuilderState.AfterBody);
                            return tb.Process(t);
                        }
                        goto case 
                                                // re-process
                                                "form";
                    }

                    case "form": {
                        if (!tb.OnStack("template")) {
                            Element currentForm = tb.GetFormElement();
                            tb.SetFormElement(null);
                            if (currentForm == null || !tb.InScope(name)) {
                                tb.Error(this);
                                return false;
                            }
                            tb.GenerateImpliedEndTags();
                            if (!tb.CurrentElementIs(name)) {
                                tb.Error(this);
                            }
                            // remove currentForm from stack. will shift anything under up.
                            tb.RemoveFromStack(currentForm);
                        }
                        else {
                            // template on stack
                            if (!tb.InScope(name)) {
                                tb.Error(this);
                                return false;
                            }
                            tb.GenerateImpliedEndTags();
                            if (!tb.CurrentElementIs(name)) {
                                tb.Error(this);
                            }
                            tb.PopStackToClose(name);
                        }
                        break;
                    }

                    case "p": {
                        if (!tb.InButtonScope(name)) {
                            tb.Error(this);
                            tb.ProcessStartTag(name);
                            // if no p to close, creates an empty <p></p>
                            return tb.Process(endTag);
                        }
                        else {
                            tb.GenerateImpliedEndTags(name);
                            if (!tb.CurrentElementIs(name)) {
                                tb.Error(this);
                            }
                            tb.PopStackToClose(name);
                        }
                        break;
                    }

                    case "dd":
                    case "dt": {
                        if (!tb.InScope(name)) {
                            tb.Error(this);
                            return false;
                        }
                        else {
                            tb.GenerateImpliedEndTags(name);
                            if (!tb.CurrentElementIs(name)) {
                                tb.Error(this);
                            }
                            tb.PopStackToClose(name);
                        }
                        break;
                    }

                    case "h1":
                    case "h2":
                    case "h3":
                    case "h4":
                    case "h5":
                    case "h6": {
                        if (!tb.HasHeadingInScope()) {
                            tb.Error(this);
                            return false;
                        }
                        else {
                            tb.GenerateImpliedEndTags(name);
                            if (!tb.CurrentElementIs(name)) {
                                tb.Error(this);
                            }
                            tb.PopStackToClose(HtmlTreeBuilderState.Constants.Headings);
                        }
                        break;
                    }

                    case "br": {
                        tb.Error(this);
                        tb.ProcessStartTag("br");
                        return false;
                    }

                    default: {
                        // todo - move rest to switch if desired
                        if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InBodyEndAdoptionFormatters)) {
                            return this.InBodyEndTagAdoption(t, tb);
                        }
                        else {
                            if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InBodyEndClosers)) {
                                if (!tb.InScope(name)) {
                                    // nothing to close
                                    tb.Error(this);
                                    return false;
                                }
                                else {
                                    tb.GenerateImpliedEndTags();
                                    if (!tb.CurrentElementIs(name)) {
                                        tb.Error(this);
                                    }
                                    tb.PopStackToClose(name);
                                }
                            }
                            else {
                                if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InBodyStartApplets)) {
                                    if (!tb.InScope("name")) {
                                        if (!tb.InScope(name)) {
                                            tb.Error(this);
                                            return false;
                                        }
                                        tb.GenerateImpliedEndTags();
                                        if (!tb.CurrentElementIs(name)) {
                                            tb.Error(this);
                                        }
                                        tb.PopStackToClose(name);
                                        tb.ClearFormattingElementsToLastMarker();
                                    }
                                }
                                else {
                                    return this.AnyOtherEndTag(t, tb);
                                }
                            }
                        }
                        break;
                    }
                }
                return true;
            }

//\cond DO_NOT_DOCUMENT
            internal bool AnyOtherEndTag(Token t, HtmlTreeBuilder tb) {
                String name = t.AsEndTag().normalName;
                // case insensitive search - goal is to preserve output case, not for the parse to be case sensitive
                List<Element> stack = tb.GetStack();
                // deviate from spec slightly to speed when super deeply nested
                Element elFromStack = tb.GetFromStack(name);
                if (elFromStack == null) {
                    tb.Error(this);
                    return false;
                }
                for (int pos = stack.Count - 1; pos >= 0; pos--) {
                    Element node = stack[pos];
                    if (node.NameIs(name)) {
                        tb.GenerateImpliedEndTags(name);
                        if (!tb.CurrentElementIs(name)) {
                            tb.Error(this);
                        }
                        tb.PopStackToClose(name);
                        break;
                    }
                    else {
                        if (HtmlTreeBuilder.IsSpecial(node)) {
                            tb.Error(this);
                            return false;
                        }
                    }
                }
                return true;
            }
//\endcond

            private bool InBodyEndTagAdoption(Token t, HtmlTreeBuilder tb) {
                // https://html.spec.whatwg.org/multipage/parsing.html#adoption-agency-algorithm
                // JH: Including the spec notes here to simplify tracking / correcting. It's a bit gnarly and there may still be some nuances I haven't caught. But test cases and comparisons to browsers check out.
                // The adoption agency algorithm, which takes as its only argument a token token for which the algorithm is being run, consists of the following steps:
                Token.EndTag endTag = t.AsEndTag();
                String subject = endTag.normalName;
                // 1. Let subject be token's tag name.
                // 2. If the [current node] is an [HTML element] whose tag name is subject, and the [current node] is not in the [list of active formatting elements], then pop the [current node] off the [stack of open elements] and return.
                if (tb.CurrentElementIs(subject) && !tb.IsInActiveFormattingElements(tb.CurrentElement())) {
                    tb.Pop();
                    return true;
                }
                int outer = 0;
                // 3. Let outerLoopCounter be 0.
                while (true) {
                    // 4. While true:
                    if (outer >= 8) {
                        // 1. If outerLoopCounter is greater than or equal to 8, then return.
                        return true;
                    }
                    outer++;
                    // 2. Increment outerLoopCounter by 1.
                    // 3. Let formattingElement be the last element in the [list of active formatting elements] that:
                    //  - is between the end of the list and the last [marker] in the list, if any, or the start of the list otherwise, and
                    //  - has the tag name subject.
                    //  If there is no such element, then return and instead act as described in the "any other end tag" entry above.
                    Element formatEl = null;
                    for (int i = tb.formattingElements.Count - 1; i >= 0; i--) {
                        Element next = tb.formattingElements[i];
                        if (next == null) {
                            // marker
                            break;
                        }
                        if (next.NormalName().Equals(subject)) {
                            formatEl = next;
                            break;
                        }
                    }
                    if (formatEl == null) {
                        return this.AnyOtherEndTag(t, tb);
                    }
                    // 4. If formattingElement is not in the [stack of open elements], then this is a [parse error]; remove the element from the list, and return.
                    if (!tb.OnStack(formatEl)) {
                        tb.Error(this);
                        tb.RemoveFromActiveFormattingElements(formatEl);
                        return true;
                    }
                    //  5. If formattingElement is in the [stack of open elements], but the element is not [in scope], then this is a [parse error]; return.
                    if (!tb.InScope(formatEl.NormalName())) {
                        tb.Error(this);
                        return false;
                    }
                    else {
                        if (tb.CurrentElement() != formatEl) {
                            //  6. If formattingElement is not the [current node], this is a [parse error].
                            tb.Error(this);
                        }
                    }
                    //  7. Let furthestBlock be the topmost node in the [stack of open elements] that is lower in the stack than formattingElement, and is an element in the [special]category. There might not be one.
                    Element furthestBlock = null;
                    List<Element> stack = tb.GetStack();
                    int fei = stack.LastIndexOf(formatEl);
                    if (fei != -1) {
                        // look down the stack
                        for (int i = fei + 1; i < stack.Count; i++) {
                            Element el = stack[i];
                            if (HtmlTreeBuilder.IsSpecial(el)) {
                                furthestBlock = el;
                                break;
                            }
                        }
                    }
                    //  8. If there is no furthestBlock, then the UA must first pop all the nodes from the bottom of the [stack of open elements], from the [current node] up to and including formattingElement, then remove formattingElement from the [list of active formatting elements], and finally return.
                    if (furthestBlock == null) {
                        while (tb.CurrentElement() != formatEl) {
                            tb.Pop();
                        }
                        tb.Pop();
                        tb.RemoveFromActiveFormattingElements(formatEl);
                        return true;
                    }
                    Element commonAncestor = tb.AboveOnStack(formatEl);
                    // 9. Let commonAncestor be the element immediately above formattingElement in the [stack of open elements].
                    if (commonAncestor == null) {
                        tb.Error(this);
                        return true;
                    }
                    // Would be a WTF
                    // 10. Let a bookmark note the position of formattingElement in the [list of active formatting elements] relative to the elements on either side of it in the list.
                    // JH - I think this means its index? Or do we need a linked list?
                    int bookmark = tb.PositionOfElement(formatEl);
                    Element el_1 = furthestBlock;
                    //  11. Let node and lastNode be furthestBlock.
                    Element lastEl = furthestBlock;
                    int inner = 0;
                    // 12. Let innerLoopCounter be 0.
                    while (true) {
                        // 13. While true:
                        inner++;
                        // 1. Increment innerLoopCounter by 1.
                        // 2. Let node be the element immediately above node in the [stack of open elements], or if node is no longer in the [stack of open elements] , the element that was immediately above node in the [stack of open elements] before node was removed.
                        if (!tb.OnStack(el_1)) {
                            // if node was removed from stack, use the element that was above it
                            el_1 = (Element)((Element)el_1.Parent());
                        }
                        else {
                            // JH - is there a situation where it's not the parent?
                            el_1 = (Element)tb.AboveOnStack(el_1);
                        }
                        if (el_1 == null || el_1.NameIs("body")) {
                            tb.Error(this);
                            // shouldn't be able to hit
                            break;
                        }
                        //  3. If node is formattingElement, then [break].
                        if (el_1 == formatEl) {
                            break;
                        }
                        //  4. If innerLoopCounter is greater than 3 and node is in the [list of active formatting elements], then remove node from the [list of active formatting elements].
                        if (inner > 3 && tb.IsInActiveFormattingElements(el_1)) {
                            tb.RemoveFromActiveFormattingElements(el_1);
                            break;
                        }
                        // 5. If node is not in the [list of active formatting elements], then remove node from the [stack of open elements] and [continue].
                        if (!tb.IsInActiveFormattingElements(el_1)) {
                            tb.RemoveFromStack(el_1);
                            continue;
                        }
                        //  6. [Create an element for the token] for which the element node was created, in the [HTML namespace], with commonAncestor as the intended parent; replace the entry for node in the [list of active formatting elements] with an entry for the new element, replace the entry for node in the [stack of open elements] with an entry for the new element, and let node be the new element.
                        if (!tb.OnStack(el_1)) {
                            // stale formatting element; cannot adopt/replace
                            tb.Error(this);
                            tb.RemoveFromActiveFormattingElements(el_1);
                            break;
                        }
                        // exit inner loop; proceed with step 14 using current lastEl
                        Element replacement = tb.RecreateElement(el_1);
                        tb.ReplaceActiveFormattingElement(el_1, replacement);
                        tb.ReplaceOnStack(el_1, replacement);
                        el_1 = replacement;
                        //  7. If lastNode is furthestBlock, then move the aforementioned bookmark to be immediately after the new node in the [list of active formatting elements].
                        if (lastEl == furthestBlock) {
                            bookmark = tb.PositionOfElement(el_1) + 1;
                        }
                        el_1.AppendChild(lastEl);
                        // 8. [Append] lastNode to node.
                        lastEl = el_1;
                    }
                    // 9. Set lastNode to node.
                    // end inner loop # 13
                    // 14. Insert whatever lastNode ended up being in the previous step at the [appropriate place for inserting a node], but using commonAncestor as the _override target_.
                    // todo - impl https://html.spec.whatwg.org/multipage/parsing.html#appropriate-place-for-inserting-a-node fostering
                    // just use commonAncestor as target:
                    commonAncestor.AppendChild(lastEl);
                    // 15. [Create an element for the token] for which formattingElement was created, in the [HTML namespace], with furthestBlock as the intended parent.
                    Element adoptor = tb.RecreateElement(formatEl);
                    // 16. Take all of the child nodes of furthestBlock and append them to the element created in the last step.
                    foreach (Node child in furthestBlock.ChildNodes()) {
                        adoptor.AppendChild(child);
                    }
                    furthestBlock.AppendChild(adoptor);
                    // 17. Append that new element to furthestBlock.
                    // 18. Remove formattingElement from the [list of active formatting elements], and insert the new element into the [list of active formatting elements] at the position of the aforementioned bookmark.
                    tb.RemoveFromActiveFormattingElements(formatEl);
                    tb.PushWithBookmark(adoptor, bookmark);
                    // 19. Remove formattingElement from the [stack of open elements], and insert the new element into the [stack of open elements] immediately below the position of furthestBlock in that stack.
                    tb.RemoveFromStack(formatEl);
                    tb.InsertOnStackAfter(furthestBlock, adoptor);
                }
            }
        }

        public static readonly HtmlTreeBuilderState InBody = new _InBody();

        private sealed class _Text : HtmlTreeBuilderState {
            public _Text() {
            }

//\cond DO_NOT_DOCUMENT
            // end of outer loop # 4
            // in script, style etc. normally treated as data tags
            internal override bool Process(Token t, HtmlTreeBuilder tb) {
                if (t.IsCharacter()) {
                    tb.InsertCharacterNode(t.AsCharacter());
                }
                else {
                    if (t.IsEOF()) {
                        tb.Error(this);
                        // if current node is script: already started
                        tb.Pop();
                        tb.Transition(tb.OriginalState());
                        if (tb.State() == HtmlTreeBuilderState.Text) {
                            // stack is such that we couldn't transition out; just close
                            tb.Transition(HtmlTreeBuilderState.InBody);
                        }
                        return tb.Process(t);
                    }
                    else {
                        if (t.IsEndTag()) {
                            // if: An end tag whose tag name is "script" -- scripting nesting level, if evaluating scripts
                            tb.Pop();
                            tb.Transition(tb.OriginalState());
                        }
                    }
                }
                return true;
            }
//\endcond
        }

        public static readonly HtmlTreeBuilderState Text = new _Text();

        private sealed class _InTable : HtmlTreeBuilderState {
            public _InTable() {
            }

//\cond DO_NOT_DOCUMENT
            internal override bool Process(Token t, HtmlTreeBuilder tb) {
                if (t.IsCharacter() && tb.HasCurrentElement() && StringUtil.InSorted(tb.CurrentElement().NormalName(), HtmlTreeBuilderState.Constants
                    .InTableFoster)) {
                    tb.ResetPendingTableCharacters();
                    tb.MarkInsertionMode();
                    tb.Transition(HtmlTreeBuilderState.InTableText);
                    return tb.Process(t);
                }
                else {
                    if (t.IsComment()) {
                        tb.InsertCommentNode(t.AsComment());
                        return true;
                    }
                    else {
                        if (t.IsDoctype()) {
                            tb.Error(this);
                            return false;
                        }
                        else {
                            if (t.IsStartTag()) {
                                Token.StartTag startTag = t.AsStartTag();
                                String name = startTag.NormalName();
                                if (name.Equals("caption")) {
                                    tb.ClearStackToTableContext();
                                    tb.InsertMarkerToFormattingElements();
                                    tb.InsertElementFor(startTag);
                                    tb.Transition(HtmlTreeBuilderState.InCaption);
                                }
                                else {
                                    if (name.Equals("colgroup")) {
                                        tb.ClearStackToTableContext();
                                        tb.InsertElementFor(startTag);
                                        tb.Transition(HtmlTreeBuilderState.InColumnGroup);
                                    }
                                    else {
                                        if (name.Equals("col")) {
                                            tb.ClearStackToTableContext();
                                            tb.ProcessStartTag("colgroup");
                                            return tb.Process(t);
                                        }
                                        else {
                                            if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InTableToBody)) {
                                                tb.ClearStackToTableContext();
                                                tb.InsertElementFor(startTag);
                                                tb.Transition(HtmlTreeBuilderState.InTableBody);
                                            }
                                            else {
                                                if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InTableAddBody)) {
                                                    tb.ClearStackToTableContext();
                                                    tb.ProcessStartTag("tbody");
                                                    return tb.Process(t);
                                                }
                                                else {
                                                    if (name.Equals("table")) {
                                                        tb.Error(this);
                                                        if (!tb.InTableScope(name)) {
                                                            // ignore it
                                                            return false;
                                                        }
                                                        else {
                                                            tb.PopStackToClose(name);
                                                            if (!tb.ResetInsertionMode()) {
                                                                // not per spec - but haven't transitioned out of table. so try something else
                                                                tb.InsertElementFor(startTag);
                                                                return true;
                                                            }
                                                            return tb.Process(t);
                                                        }
                                                    }
                                                    else {
                                                        if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InTableToHead)) {
                                                            return tb.Process(t, HtmlTreeBuilderState.InHead);
                                                        }
                                                        else {
                                                            if (name.Equals("noscript")) {
                                                                tb.StartNoscript(startTag);
                                                            }
                                                            else {
                                                                if (name.Equals("input")) {
                                                                    if (!(startTag.HasAttributes() && iText.Sharpen.Runtime.JavaString.EqualsIgnoreCase(startTag.attributes.Get
                                                                        ("type"), "hidden"))) {
                                                                        return this.AnythingElse(t, tb);
                                                                    }
                                                                    else {
                                                                        tb.InsertEmptyElementFor(startTag);
                                                                    }
                                                                }
                                                                else {
                                                                    if (name.Equals("form")) {
                                                                        tb.Error(this);
                                                                        if (tb.GetFormElement() != null || tb.OnStack("template")) {
                                                                            return false;
                                                                        }
                                                                        else {
                                                                            tb.InsertFormElement(startTag, false, false);
                                                                        }
                                                                    }
                                                                    else {
                                                                        // not added to stack. can associate to template
                                                                        return this.AnythingElse(t, tb);
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                                return true;
                            }
                            else {
                                // todo: check if should return processed http://www.whatwg.org/specs/web-apps/current-work/multipage/tree-construction.html#parsing-main-intable
                                if (t.IsEndTag()) {
                                    Token.EndTag endTag = t.AsEndTag();
                                    String name = endTag.NormalName();
                                    if (name.Equals("table")) {
                                        if (!tb.InTableScope(name)) {
                                            tb.Error(this);
                                            return false;
                                        }
                                        else {
                                            tb.PopStackToClose("table");
                                            tb.ResetInsertionMode();
                                        }
                                    }
                                    else {
                                        if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InTableEndErr)) {
                                            tb.Error(this);
                                            return false;
                                        }
                                        else {
                                            if (name.Equals("template")) {
                                                tb.Process(t, HtmlTreeBuilderState.InHead);
                                            }
                                            else {
                                                return this.AnythingElse(t, tb);
                                            }
                                        }
                                    }
                                    return true;
                                }
                                else {
                                    // todo: as above todo
                                    if (t.IsEOF()) {
                                        if (tb.CurrentElementIs("html")) {
                                            tb.Error(this);
                                        }
                                        return true;
                                    }
                                }
                            }
                        }
                    }
                }
                // stops parsing
                return this.AnythingElse(t, tb);
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal bool AnythingElse(Token t, HtmlTreeBuilder tb) {
                tb.Error(this);
                tb.SetFosterInserts(true);
                tb.Process(t, HtmlTreeBuilderState.InBody);
                tb.SetFosterInserts(false);
                return true;
            }
//\endcond
        }

        public static readonly HtmlTreeBuilderState InTable = new _InTable();

        private sealed class _InTableText : HtmlTreeBuilderState {
            public _InTableText() {
            }

//\cond DO_NOT_DOCUMENT
            internal override bool Process(Token t, HtmlTreeBuilder tb) {
                if (t.type == Token.TokenType.Character) {
                    tb.AddPendingTableCharacters(t.AsCharacter());
                }
                else {
                    // gets to insertCharacterNode, which strips nulls
                    // insert gathered table text into the correct element:
                    if (tb.GetPendingTableCharacters().Count > 0) {
                        Token og = tb.currentToken;
                        // update current token, so we can track cursor pos correctly
                        foreach (Token.Character c in tb.GetPendingTableCharacters()) {
                            tb.currentToken = c;
                            if (!HtmlTreeBuilderState.IsWhitespace(c)) {
                                // InTable anything else section:
                                tb.Error(this);
                                if (StringUtil.InSorted(tb.CurrentElement().NormalName(), HtmlTreeBuilderState.Constants.InTableFoster)) {
                                    tb.SetFosterInserts(true);
                                    tb.Process(c, HtmlTreeBuilderState.InBody);
                                    tb.SetFosterInserts(false);
                                }
                                else {
                                    tb.Process(c, HtmlTreeBuilderState.InBody);
                                }
                            }
                            else {
                                tb.InsertCharacterNode(c);
                            }
                        }
                        tb.currentToken = og;
                        tb.ResetPendingTableCharacters();
                    }
                    tb.Transition(tb.OriginalState());
                    return tb.Process(t);
                }
                return true;
            }
//\endcond
        }

        public static readonly HtmlTreeBuilderState InTableText = new _InTableText();

        private sealed class _InCaption : HtmlTreeBuilderState {
            public _InCaption() {
            }

//\cond DO_NOT_DOCUMENT
            internal override bool Process(Token t, HtmlTreeBuilder tb) {
                if (t.IsEndTag() && t.AsEndTag().NormalName().Equals("caption")) {
                    if (!tb.InTableScope("caption")) {
                        // fragment case
                        tb.Error(this);
                        return false;
                    }
                    else {
                        tb.GenerateImpliedEndTags();
                        if (!tb.CurrentElementIs("caption")) {
                            tb.Error(this);
                        }
                        tb.PopStackToClose("caption");
                        tb.ClearFormattingElementsToLastMarker();
                        tb.Transition(HtmlTreeBuilderState.InTable);
                    }
                }
                else {
                    if ((t.IsStartTag() && StringUtil.InSorted(t.AsStartTag().NormalName(), HtmlTreeBuilderState.Constants.InCellCol
                        ) || t.IsEndTag() && t.AsEndTag().NormalName().Equals("table"))) {
                        // same as above but processes after transition
                        if (!tb.InTableScope("caption")) {
                            // fragment case
                            tb.Error(this);
                            return false;
                        }
                        tb.GenerateImpliedEndTags(false);
                        if (!tb.CurrentElementIs("caption")) {
                            tb.Error(this);
                        }
                        tb.PopStackToClose("caption");
                        tb.ClearFormattingElementsToLastMarker();
                        tb.Transition(HtmlTreeBuilderState.InTable);
                        HtmlTreeBuilderState.InTable.Process(t, tb);
                    }
                    else {
                        // doesn't check foreign context
                        if (t.IsEndTag() && StringUtil.InSorted(t.AsEndTag().NormalName(), HtmlTreeBuilderState.Constants.InCaptionIgnore
                            )) {
                            tb.Error(this);
                            return false;
                        }
                        else {
                            return tb.Process(t, HtmlTreeBuilderState.InBody);
                        }
                    }
                }
                return true;
            }
//\endcond
        }

        public static readonly HtmlTreeBuilderState InCaption = new _InCaption();

        private sealed class _InColumnGroup : HtmlTreeBuilderState {
            public _InColumnGroup() {
            }

//\cond DO_NOT_DOCUMENT
            internal override bool Process(Token t, HtmlTreeBuilder tb) {
                if (HtmlTreeBuilderState.IsWhitespace(t)) {
                    tb.InsertCharacterNode(t.AsCharacter());
                    return true;
                }
                switch (t.type) {
                    case Token.TokenType.Comment: {
                        tb.InsertCommentNode(t.AsComment());
                        break;
                    }

                    case Token.TokenType.Doctype: {
                        tb.Error(this);
                        break;
                    }

                    case Token.TokenType.StartTag: {
                        Token.StartTag startTag = t.AsStartTag();
                        switch (startTag.NormalName()) {
                            case "html": {
                                return tb.Process(t, HtmlTreeBuilderState.InBody);
                            }

                            case "col": {
                                tb.InsertEmptyElementFor(startTag);
                                break;
                            }

                            case "template": {
                                tb.Process(t, HtmlTreeBuilderState.InHead);
                                break;
                            }

                            default: {
                                return this.AnythingElse(t, tb);
                            }
                        }
                        break;
                    }

                    case Token.TokenType.EndTag: {
                        Token.EndTag endTag = t.AsEndTag();
                        String name = endTag.NormalName();
                        switch (name) {
                            case "colgroup": {
                                if (!tb.CurrentElementIs(name)) {
                                    tb.Error(this);
                                    return false;
                                }
                                else {
                                    tb.Pop();
                                    tb.Transition(HtmlTreeBuilderState.InTable);
                                }
                                break;
                            }

                            case "template": {
                                tb.Process(t, HtmlTreeBuilderState.InHead);
                                break;
                            }

                            default: {
                                return this.AnythingElse(t, tb);
                            }
                        }
                        break;
                    }

                    case Token.TokenType.EOF: {
                        if (tb.CurrentElementIs("html")) {
                            return true;
                        }
                        else {
                            // stop parsing; frag case
                            return this.AnythingElse(t, tb);
                        }
                        goto default;
                    }

                    default: {
                        return this.AnythingElse(t, tb);
                    }
                }
                return true;
            }
//\endcond

            private bool AnythingElse(Token t, HtmlTreeBuilder tb) {
                if (!tb.CurrentElementIs("colgroup")) {
                    tb.Error(this);
                    return false;
                }
                tb.Pop();
                tb.Transition(HtmlTreeBuilderState.InTable);
                tb.Process(t);
                return true;
            }
        }

        public static readonly HtmlTreeBuilderState InColumnGroup = new _InColumnGroup();

        private sealed class _InTableBody : HtmlTreeBuilderState {
            public _InTableBody() {
            }

//\cond DO_NOT_DOCUMENT
            internal override bool Process(Token t, HtmlTreeBuilder tb) {
                String name;
                switch (t.type) {
                    case Token.TokenType.StartTag: {
                        Token.StartTag startTag = t.AsStartTag();
                        name = startTag.NormalName();
                        if (name.Equals("tr")) {
                            tb.ClearStackToTableBodyContext();
                            tb.InsertElementFor(startTag);
                            tb.Transition(HtmlTreeBuilderState.InRow);
                        }
                        else {
                            if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InCellNames)) {
                                tb.Error(this);
                                tb.ProcessStartTag("tr");
                                return tb.Process(startTag);
                            }
                            else {
                                if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InTableBodyExit)) {
                                    return this.ExitTableBody(t, tb);
                                }
                                else {
                                    return this.AnythingElse(t, tb);
                                }
                            }
                        }
                        break;
                    }

                    case Token.TokenType.EndTag: {
                        Token.EndTag endTag = t.AsEndTag();
                        name = endTag.NormalName();
                        if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InTableEndIgnore)) {
                            if (!tb.InTableScope(name)) {
                                tb.Error(this);
                                return false;
                            }
                            else {
                                tb.ClearStackToTableBodyContext();
                                tb.Pop();
                                tb.Transition(HtmlTreeBuilderState.InTable);
                            }
                        }
                        else {
                            if (name.Equals("table")) {
                                return this.ExitTableBody(t, tb);
                            }
                            else {
                                if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InTableBodyEndIgnore)) {
                                    tb.Error(this);
                                    return false;
                                }
                                else {
                                    return this.AnythingElse(t, tb);
                                }
                            }
                        }
                        break;
                    }

                    default: {
                        return this.AnythingElse(t, tb);
                    }
                }
                return true;
            }
//\endcond

            private bool ExitTableBody(Token t, HtmlTreeBuilder tb) {
                if (!(tb.InTableScope("tbody") || tb.InTableScope("thead") || tb.InTableScope("tfoot"))) {
                    // frag case
                    tb.Error(this);
                    return false;
                }
                tb.ClearStackToTableBodyContext();
                tb.ProcessEndTag(tb.CurrentElement().NormalName());
                // tbody, tfoot, thead
                return tb.Process(t);
            }

            private bool AnythingElse(Token t, HtmlTreeBuilder tb) {
                return tb.Process(t, HtmlTreeBuilderState.InTable);
            }
        }

        public static readonly HtmlTreeBuilderState InTableBody = new _InTableBody();

        private sealed class _InRow : HtmlTreeBuilderState {
            public _InRow() {
            }

//\cond DO_NOT_DOCUMENT
            internal override bool Process(Token t, HtmlTreeBuilder tb) {
                if (t.IsStartTag()) {
                    Token.StartTag startTag = t.AsStartTag();
                    String name = startTag.NormalName();
                    if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InCellNames)) {
                        // td, th
                        tb.ClearStackToTableRowContext();
                        tb.InsertElementFor(startTag);
                        tb.Transition(HtmlTreeBuilderState.InCell);
                        tb.InsertMarkerToFormattingElements();
                    }
                    else {
                        if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InRowMissing)) {
                            // "caption", "col", "colgroup", "tbody", "tfoot", "thead", "tr"
                            if (!tb.InTableScope("tr")) {
                                tb.Error(this);
                                return false;
                            }
                            tb.ClearStackToTableRowContext();
                            tb.Pop();
                            // tr
                            tb.Transition(HtmlTreeBuilderState.InTableBody);
                            return tb.Process(t);
                        }
                        else {
                            return this.AnythingElse(t, tb);
                        }
                    }
                }
                else {
                    if (t.IsEndTag()) {
                        Token.EndTag endTag = t.AsEndTag();
                        String name = endTag.NormalName();
                        if (name.Equals("tr")) {
                            if (!tb.InTableScope(name)) {
                                tb.Error(this);
                                // frag
                                return false;
                            }
                            tb.ClearStackToTableRowContext();
                            tb.Pop();
                            // tr
                            tb.Transition(HtmlTreeBuilderState.InTableBody);
                        }
                        else {
                            if (name.Equals("table")) {
                                if (!tb.InTableScope("tr")) {
                                    tb.Error(this);
                                    return false;
                                }
                                tb.ClearStackToTableRowContext();
                                tb.Pop();
                                // tr
                                tb.Transition(HtmlTreeBuilderState.InTableBody);
                                return tb.Process(t);
                            }
                            else {
                                if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InTableToBody)) {
                                    // "tbody", "tfoot", "thead"
                                    if (!tb.InTableScope(name)) {
                                        tb.Error(this);
                                        return false;
                                    }
                                    if (!tb.InTableScope("tr")) {
                                        // not an error per spec?
                                        return false;
                                    }
                                    tb.ClearStackToTableRowContext();
                                    tb.Pop();
                                    // tr
                                    tb.Transition(HtmlTreeBuilderState.InTableBody);
                                    return tb.Process(t);
                                }
                                else {
                                    if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InRowIgnore)) {
                                        tb.Error(this);
                                        return false;
                                    }
                                    else {
                                        return this.AnythingElse(t, tb);
                                    }
                                }
                            }
                        }
                    }
                    else {
                        return this.AnythingElse(t, tb);
                    }
                }
                return true;
            }
//\endcond

            private bool AnythingElse(Token t, HtmlTreeBuilder tb) {
                return tb.Process(t, HtmlTreeBuilderState.InTable);
            }
        }

        public static readonly HtmlTreeBuilderState InRow = new _InRow();

        private sealed class _InCell : HtmlTreeBuilderState {
            public _InCell() {
            }

//\cond DO_NOT_DOCUMENT
            internal override bool Process(Token t, HtmlTreeBuilder tb) {
                if (t.IsEndTag()) {
                    Token.EndTag endTag = t.AsEndTag();
                    String name = endTag.NormalName();
                    if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InCellNames)) {
                        // td, th
                        if (!tb.InTableScope(name)) {
                            tb.Error(this);
                            tb.Transition(HtmlTreeBuilderState.InRow);
                            // might not be in scope if empty: <td /> and processing fake end tag
                            return false;
                        }
                        tb.GenerateImpliedEndTags();
                        if (!tb.CurrentElementIs(name)) {
                            tb.Error(this);
                        }
                        tb.PopStackToClose(name);
                        tb.ClearFormattingElementsToLastMarker();
                        tb.Transition(HtmlTreeBuilderState.InRow);
                    }
                    else {
                        if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InCellBody)) {
                            tb.Error(this);
                            return false;
                        }
                        else {
                            if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InCellTable)) {
                                if (!tb.InTableScope(name)) {
                                    tb.Error(this);
                                    return false;
                                }
                                this.CloseCell(tb);
                                return tb.Process(t);
                            }
                            else {
                                return this.AnythingElse(t, tb);
                            }
                        }
                    }
                }
                else {
                    if (t.IsStartTag() && StringUtil.InSorted(t.AsStartTag().NormalName(), HtmlTreeBuilderState.Constants.InCellCol
                        )) {
                        if (!(tb.InTableScope("td") || tb.InTableScope("th"))) {
                            tb.Error(this);
                            return false;
                        }
                        this.CloseCell(tb);
                        return tb.Process(t);
                    }
                    else {
                        return this.AnythingElse(t, tb);
                    }
                }
                return true;
            }
//\endcond

            private bool AnythingElse(Token t, HtmlTreeBuilder tb) {
                return tb.Process(t, HtmlTreeBuilderState.InBody);
            }

            private void CloseCell(HtmlTreeBuilder tb) {
                if (tb.InTableScope("td")) {
                    tb.ProcessEndTag("td");
                }
                else {
                    tb.ProcessEndTag("th");
                }
            }
        }

        public static readonly HtmlTreeBuilderState InCell = new _InCell();

        private sealed class _InSelect : HtmlTreeBuilderState {
            public _InSelect() {
            }

//\cond DO_NOT_DOCUMENT
            // only here if th or td in scope
            internal override bool Process(Token t, HtmlTreeBuilder tb) {
                String name;
                switch (t.type) {
                    case Token.TokenType.Character: {
                        tb.InsertCharacterNode(t.AsCharacter());
                        break;
                    }

                    case Token.TokenType.Comment: {
                        tb.InsertCommentNode(t.AsComment());
                        break;
                    }

                    case Token.TokenType.Doctype: {
                        tb.Error(this);
                        return false;
                    }

                    case Token.TokenType.StartTag: {
                        Token.StartTag start = t.AsStartTag();
                        name = start.NormalName();
                        if (name.Equals("html")) {
                            return tb.Process(start, HtmlTreeBuilderState.InBody);
                        }
                        else {
                            if (name.Equals("option")) {
                                if (tb.CurrentElementIs("option")) {
                                    tb.ProcessEndTag("option");
                                }
                                tb.InsertElementFor(start);
                            }
                            else {
                                if (name.Equals("optgroup")) {
                                    if (tb.CurrentElementIs("option")) {
                                        tb.ProcessEndTag("option");
                                    }
                                    // pop option and flow to pop optgroup
                                    if (tb.CurrentElementIs("optgroup")) {
                                        tb.ProcessEndTag("optgroup");
                                    }
                                    tb.InsertElementFor(start);
                                }
                                else {
                                    if (name.Equals("select")) {
                                        tb.Error(this);
                                        return tb.ProcessEndTag("select");
                                    }
                                    else {
                                        if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InSelectEnd)) {
                                            tb.Error(this);
                                            if (!tb.InSelectScope("select")) {
                                                return false;
                                            }
                                            // frag
                                            // spec says close select then reprocess; leads to recursion. iter directly:
                                            do {
                                                tb.PopStackToClose("select");
                                                tb.ResetInsertionMode();
                                            }
                                            while (tb.InSelectScope("select"));
                                            // collapse invalid nested selects
                                            return tb.Process(start);
                                        }
                                        else {
                                            if (name.Equals("script") || name.Equals("template")) {
                                                return tb.Process(t, HtmlTreeBuilderState.InHead);
                                            }
                                            else {
                                                if (name.Equals("noscript")) {
                                                    tb.StartNoscript(start);
                                                }
                                                else {
                                                    return this.AnythingElse(t, tb);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        break;
                    }

                    case Token.TokenType.EndTag: {
                        Token.EndTag end = t.AsEndTag();
                        name = end.NormalName();
                        switch (name) {
                            case "optgroup": {
                                if (tb.CurrentElementIs("option") && tb.AboveOnStack(tb.CurrentElement()) != null && tb.AboveOnStack(tb.CurrentElement
                                    ()).NameIs("optgroup")) {
                                    tb.ProcessEndTag("option");
                                }
                                if (tb.CurrentElementIs("optgroup")) {
                                    tb.Pop();
                                }
                                else {
                                    tb.Error(this);
                                }
                                break;
                            }

                            case "option": {
                                if (tb.CurrentElementIs("option")) {
                                    tb.Pop();
                                }
                                else {
                                    tb.Error(this);
                                }
                                break;
                            }

                            case "select": {
                                if (!tb.InSelectScope(name)) {
                                    tb.Error(this);
                                    return false;
                                }
                                else {
                                    tb.PopStackToClose(name);
                                    tb.ResetInsertionMode();
                                }
                                break;
                            }

                            case "template": {
                                return tb.Process(t, HtmlTreeBuilderState.InHead);
                            }

                            default: {
                                return this.AnythingElse(t, tb);
                            }
                        }
                        break;
                    }

                    case Token.TokenType.EOF: {
                        if (!tb.CurrentElementIs("html")) {
                            tb.Error(this);
                        }
                        break;
                    }

                    default: {
                        return this.AnythingElse(t, tb);
                    }
                }
                return true;
            }
//\endcond

            private bool AnythingElse(Token t, HtmlTreeBuilder tb) {
                tb.Error(this);
                return false;
            }
        }

        public static readonly HtmlTreeBuilderState InSelect = new _InSelect();

        private sealed class _InSelectInTable : HtmlTreeBuilderState {
            public _InSelectInTable() {
            }

//\cond DO_NOT_DOCUMENT
            internal override bool Process(Token t, HtmlTreeBuilder tb) {
                if (t.IsStartTag() && StringUtil.InSorted(t.AsStartTag().NormalName(), HtmlTreeBuilderState.Constants.InSelectTableEnd
                    )) {
                    tb.Error(this);
                    tb.PopStackToClose("select");
                    tb.ResetInsertionMode();
                    return tb.Process(t);
                }
                else {
                    if (t.IsEndTag() && StringUtil.InSorted(t.AsEndTag().NormalName(), HtmlTreeBuilderState.Constants.InSelectTableEnd
                        )) {
                        tb.Error(this);
                        if (tb.InTableScope(t.AsEndTag().NormalName())) {
                            tb.PopStackToClose("select");
                            tb.ResetInsertionMode();
                            return (tb.Process(t));
                        }
                        else {
                            return false;
                        }
                    }
                    else {
                        return tb.Process(t, HtmlTreeBuilderState.InSelect);
                    }
                }
            }
//\endcond
        }

        public static readonly HtmlTreeBuilderState InSelectInTable = new _InSelectInTable();

        private sealed class _InTemplate : HtmlTreeBuilderState {
            public _InTemplate() {
            }

//\cond DO_NOT_DOCUMENT
            internal override bool Process(Token t, HtmlTreeBuilder tb) {
                String name;
                switch (t.type) {
                    case Token.TokenType.Character:
                    case Token.TokenType.Comment:
                    case Token.TokenType.Doctype: {
                        tb.Process(t, HtmlTreeBuilderState.InBody);
                        break;
                    }

                    case Token.TokenType.StartTag: {
                        name = t.AsStartTag().NormalName();
                        if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InTemplateToHead)) {
                            tb.Process(t, HtmlTreeBuilderState.InHead);
                        }
                        else {
                            if (StringUtil.InSorted(name, HtmlTreeBuilderState.Constants.InTemplateToTable)) {
                                tb.PopTemplateMode();
                                tb.PushTemplateMode(HtmlTreeBuilderState.InTable);
                                tb.Transition(HtmlTreeBuilderState.InTable);
                                return tb.Process(t);
                            }
                            else {
                                if (name.Equals("col")) {
                                    tb.PopTemplateMode();
                                    tb.PushTemplateMode(HtmlTreeBuilderState.InColumnGroup);
                                    tb.Transition(HtmlTreeBuilderState.InColumnGroup);
                                    return tb.Process(t);
                                }
                                else {
                                    if (name.Equals("tr")) {
                                        tb.PopTemplateMode();
                                        tb.PushTemplateMode(HtmlTreeBuilderState.InTableBody);
                                        tb.Transition(HtmlTreeBuilderState.InTableBody);
                                        return tb.Process(t);
                                    }
                                    else {
                                        if (name.Equals("td") || name.Equals("th")) {
                                            tb.PopTemplateMode();
                                            tb.PushTemplateMode(HtmlTreeBuilderState.InRow);
                                            tb.Transition(HtmlTreeBuilderState.InRow);
                                            return tb.Process(t);
                                        }
                                        else {
                                            tb.PopTemplateMode();
                                            tb.PushTemplateMode(HtmlTreeBuilderState.InBody);
                                            tb.Transition(HtmlTreeBuilderState.InBody);
                                            return tb.Process(t);
                                        }
                                    }
                                }
                            }
                        }
                        break;
                    }

                    case Token.TokenType.EndTag: {
                        name = t.AsEndTag().NormalName();
                        if (name.Equals("template")) {
                            tb.Process(t, HtmlTreeBuilderState.InHead);
                        }
                        else {
                            tb.Error(this);
                            return false;
                        }
                        break;
                    }

                    case Token.TokenType.EOF: {
                        if (!tb.OnStackAboveContext("template")) {
                            // stop parsing
                            return true;
                        }
                        tb.Error(this);
                        tb.PopStackToClose("template");
                        tb.ClearFormattingElementsToLastMarker();
                        tb.PopTemplateMode();
                        tb.ResetInsertionMode();
                        // spec deviation - if we did not break out of Template, stop processing, and don't worry about cleaning up ultra-deep template stacks
                        // limited depth because this can recurse and will blow stack if too deep
                        if (tb.State() != HtmlTreeBuilderState.InTemplate && tb.TemplateModeSize() < 12) {
                            return tb.Process(t);
                        }
                        else {
                            return true;
                        }
                        goto default;
                    }

                    default: {
                        Validate.Wtf("Unexpected state: " + t.type);
                        break;
                    }
                }
                // XmlDecl only in XmlTreeBuilder
                return true;
            }
//\endcond
        }

        public static readonly HtmlTreeBuilderState InTemplate = new _InTemplate();

        private sealed class _AfterBody : HtmlTreeBuilderState {
            public _AfterBody() {
            }

//\cond DO_NOT_DOCUMENT
            internal override bool Process(Token t, HtmlTreeBuilder tb) {
                Element html = tb.GetFromStack("html");
                if (HtmlTreeBuilderState.IsWhitespace(t)) {
                    // spec deviation - currently body is still on stack, but we want this to go to the html node
                    if (html != null) {
                        tb.InsertCharacterToElement(t.AsCharacter(), html);
                    }
                    else {
                        tb.Process(t, HtmlTreeBuilderState.InBody);
                    }
                }
                else {
                    // will get into body
                    if (t.IsComment()) {
                        if (html != null) {
                            tb.InsertCommentNode(t.AsComment(), html);
                        }
                        else {
                            tb.InsertCommentNode(t.AsComment());
                        }
                    }
                    else {
                        // fragment fallback
                        if (t.IsDoctype()) {
                            tb.Error(this);
                            return false;
                        }
                        else {
                            if (t.IsStartTag() && t.AsStartTag().NormalName().Equals("html")) {
                                return tb.Process(t, HtmlTreeBuilderState.InBody);
                            }
                            else {
                                if (t.IsEndTag() && t.AsEndTag().NormalName().Equals("html")) {
                                    if (tb.IsFragmentParsing()) {
                                        tb.Error(this);
                                        return false;
                                    }
                                    else {
                                        if (html != null) {
                                            tb.TrackNodePosition(html, false);
                                        }
                                        // track source position of close; html is left on stack, in case of trailers
                                        tb.Transition(HtmlTreeBuilderState.AfterAfterBody);
                                    }
                                }
                                else {
                                    if (t.IsEOF()) {
                                    }
                                    else {
                                        // chillax! we're done
                                        tb.Error(this);
                                        tb.ResetBody();
                                        return tb.Process(t);
                                    }
                                }
                            }
                        }
                    }
                }
                return true;
            }
//\endcond
        }

        public static readonly HtmlTreeBuilderState AfterBody = new _AfterBody();

        private sealed class _InFrameset : HtmlTreeBuilderState {
            public _InFrameset() {
            }

//\cond DO_NOT_DOCUMENT
            internal override bool Process(Token t, HtmlTreeBuilder tb) {
                if (HtmlTreeBuilderState.IsWhitespace(t)) {
                    tb.InsertCharacterNode(t.AsCharacter());
                }
                else {
                    if (t.IsComment()) {
                        tb.InsertCommentNode(t.AsComment());
                    }
                    else {
                        if (t.IsDoctype()) {
                            tb.Error(this);
                            return false;
                        }
                        else {
                            if (t.IsStartTag()) {
                                Token.StartTag start = t.AsStartTag();
                                switch (start.NormalName()) {
                                    case "html": {
                                        return tb.Process(start, HtmlTreeBuilderState.InBody);
                                    }

                                    case "frameset": {
                                        tb.InsertElementFor(start);
                                        break;
                                    }

                                    case "frame": {
                                        tb.InsertEmptyElementFor(start);
                                        break;
                                    }

                                    case "noframes": {
                                        return tb.Process(start, HtmlTreeBuilderState.InHead);
                                    }

                                    default: {
                                        tb.Error(this);
                                        return false;
                                    }
                                }
                            }
                            else {
                                if (t.IsEndTag() && t.AsEndTag().NormalName().Equals("frameset")) {
                                    if (!tb.CurrentElementIs("frameset")) {
                                        // spec checks if el is html; deviate to confirm we are about to pop the frameset el
                                        tb.Error(this);
                                        return false;
                                    }
                                    else {
                                        tb.Pop();
                                        if (!tb.IsFragmentParsing() && !tb.CurrentElementIs("frameset")) {
                                            tb.Transition(HtmlTreeBuilderState.AfterFrameset);
                                        }
                                    }
                                }
                                else {
                                    if (t.IsEOF()) {
                                        if (!tb.CurrentElementIs("html")) {
                                            tb.Error(this);
                                            return true;
                                        }
                                    }
                                    else {
                                        tb.Error(this);
                                        return false;
                                    }
                                }
                            }
                        }
                    }
                }
                return true;
            }
//\endcond
        }

        public static readonly HtmlTreeBuilderState InFrameset = new _InFrameset();

        private sealed class _AfterFrameset : HtmlTreeBuilderState {
            public _AfterFrameset() {
            }

//\cond DO_NOT_DOCUMENT
            internal override bool Process(Token t, HtmlTreeBuilder tb) {
                if (HtmlTreeBuilderState.IsWhitespace(t)) {
                    tb.InsertCharacterNode(t.AsCharacter());
                }
                else {
                    if (t.IsComment()) {
                        tb.InsertCommentNode(t.AsComment());
                    }
                    else {
                        if (t.IsDoctype()) {
                            tb.Error(this);
                            return false;
                        }
                        else {
                            if (t.IsStartTag() && t.AsStartTag().NormalName().Equals("html")) {
                                return tb.Process(t, HtmlTreeBuilderState.InBody);
                            }
                            else {
                                if (t.IsEndTag() && t.AsEndTag().NormalName().Equals("html")) {
                                    tb.Transition(HtmlTreeBuilderState.AfterAfterFrameset);
                                }
                                else {
                                    if (t.IsStartTag() && t.AsStartTag().NormalName().Equals("noframes")) {
                                        return tb.Process(t, HtmlTreeBuilderState.InHead);
                                    }
                                    else {
                                        if (t.IsEOF()) {
                                        }
                                        else {
                                            // cool your heels, we're complete
                                            tb.Error(this);
                                            return false;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                return true;
            }
//\endcond
        }

        public static readonly HtmlTreeBuilderState AfterFrameset = new _AfterFrameset();

        private sealed class _AfterAfterBody : HtmlTreeBuilderState {
            public _AfterAfterBody() {
            }

//\cond DO_NOT_DOCUMENT
            internal override bool Process(Token t, HtmlTreeBuilder tb) {
                if (t.IsComment()) {
                    tb.InsertCommentNode(t.AsComment(), tb.GetDocument());
                }
                else {
                    if (t.IsDoctype() || (t.IsStartTag() && t.AsStartTag().NormalName().Equals("html"))) {
                        return tb.Process(t, HtmlTreeBuilderState.InBody);
                    }
                    else {
                        if (HtmlTreeBuilderState.IsWhitespace(t)) {
                            // spec deviation - body and html still on stack, but want this space to go after </html>
                            Element doc = tb.GetDocument();
                            tb.InsertCharacterToElement(t.AsCharacter(), doc);
                        }
                        else {
                            if (t.IsEOF()) {
                            }
                            else {
                                // nice work chuck
                                tb.Error(this);
                                tb.ResetBody();
                                return tb.Process(t);
                            }
                        }
                    }
                }
                return true;
            }
//\endcond
        }

        public static readonly HtmlTreeBuilderState AfterAfterBody = new _AfterAfterBody();

        private sealed class _AfterAfterFrameset : HtmlTreeBuilderState {
            public _AfterAfterFrameset() {
            }

//\cond DO_NOT_DOCUMENT
            internal override bool Process(Token t, HtmlTreeBuilder tb) {
                if (t.IsComment()) {
                    tb.InsertCommentNode(t.AsComment(), tb.GetDocument());
                }
                else {
                    if (t.IsDoctype() || HtmlTreeBuilderState.IsWhitespace(t) || (t.IsStartTag() && t.AsStartTag().NormalName(
                        ).Equals("html"))) {
                        return tb.Process(t, HtmlTreeBuilderState.InBody);
                    }
                    else {
                        if (t.IsEOF()) {
                        }
                        else {
                            // nice work chuck
                            if (t.IsStartTag() && t.AsStartTag().NormalName().Equals("noframes")) {
                                return tb.Process(t, HtmlTreeBuilderState.InHead);
                            }
                            else {
                                tb.Error(this);
                                return false;
                            }
                        }
                    }
                }
                return true;
            }
//\endcond
        }

        public static readonly HtmlTreeBuilderState AfterAfterFrameset = new _AfterAfterFrameset();

        private sealed class _ForeignContent : HtmlTreeBuilderState {
            public _ForeignContent() {
            }

//\cond DO_NOT_DOCUMENT
            // https://html.spec.whatwg.org/multipage/parsing.html#parsing-main-inforeign
            internal override bool Process(Token t, HtmlTreeBuilder tb) {
                switch (t.type) {
                    case Token.TokenType.Character: {
                        Token.Character c = t.AsCharacter();
                        if (HtmlTreeBuilderState.IsWhitespace(c)) {
                            tb.InsertCharacterNode(c);
                        }
                        else {
                            tb.InsertCharacterNode(c, true);
                            // replace nulls
                            tb.FramesetOk(false);
                        }
                        break;
                    }

                    case Token.TokenType.Comment: {
                        tb.InsertCommentNode(t.AsComment());
                        break;
                    }

                    case Token.TokenType.Doctype: {
                        tb.Error(this);
                        break;
                    }

                    case Token.TokenType.StartTag: {
                        Token.StartTag start = t.AsStartTag();
                        if (StringUtil.In((String)start.normalName, HtmlTreeBuilderState.Constants.InForeignToHtml)) {
                            return this.BreakoutToHtml(t, tb);
                        }
                        if (start.normalName.Equals("font") && (start.HasAttributeIgnoreCase("color") || start.HasAttributeIgnoreCase
                            ("face") || start.HasAttributeIgnoreCase("size"))) {
                            return this.BreakoutToHtml(t, tb);
                        }
                        // Any other start:
                        // (whatwg says to fix up tag name and attribute case per a table - we will preserve original case instead)
                        String @namespace = tb.CurrentElement().Tag().Namespace();
                        tb.InsertForeignElementFor(start, @namespace);
                        // (self-closing handled in insert)
                        // if self-closing svg script -- level and execution elided
                        // seemingly not in spec, but as browser behavior, get into ScriptData state for svg script; and allow custom data tags
                        TokeniserState textState = tb.TagFor(start.tagName.Value(), (String)start.normalName, @namespace, tb.settings
                            ).TextState();
                        if (textState != null) {
                            if (start.normalName.Equals("script")) {
                                tb.tokeniser.Transition(TokeniserState.ScriptData);
                            }
                            else {
                                tb.tokeniser.Transition(textState);
                            }
                        }
                        break;
                    }

                    case Token.TokenType.EndTag: {
                        Token.EndTag end = t.AsEndTag();
                        if (end.normalName.Equals("br") || end.normalName.Equals("p")) {
                            return this.BreakoutToHtml(t, tb);
                        }
                        if (end.normalName.Equals("script") && tb.CurrentElementIs("script", Org.Jsoup.Parser.Parser.NamespaceSvg)
                            ) {
                            // script level and execution elided.
                            tb.Pop();
                            return true;
                        }
                        // Any other end tag
                        List<Element> stack = tb.GetStack();
                        if (iText.Sharpen.Runtime.JavaList.IsEmpty(stack)) {
                            Validate.Wtf("Stack unexpectedly empty");
                        }
                        int i = stack.Count - 1;
                        Element el = stack[i];
                        if (!el.NameIs((String)end.normalName)) {
                            tb.Error(this);
                        }
                        while (i != 0) {
                            if (el.NameIs((String)end.normalName)) {
                                tb.PopStackToCloseAnyNamespace(el.NormalName());
                                return true;
                            }
                            i--;
                            el = stack[i];
                            if (el.Tag().Namespace().Equals(Org.Jsoup.Parser.Parser.NamespaceHtml)) {
                                return this.ProcessAsHtml(t, tb);
                            }
                        }
                        break;
                    }

                    case Token.TokenType.EOF: {
                        // won't come through here, but for completion:
                        break;
                    }

                    default: {
                        Validate.Wtf("Unexpected state: " + t.type);
                        break;
                    }
                }
                // XmlDecl only in XmlTreeBuilder
                return true;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            /// <summary>Reprocesses a token as HTML, retaining the open-element stack.</summary>
            internal bool ProcessAsHtml(Token t, HtmlTreeBuilder tb) {
                return tb.State().Process(t, tb);
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            /// <summary>Pops foreign elements, then reprocesses the breakout token as HTML.</summary>
            internal bool BreakoutToHtml(Token t, HtmlTreeBuilder tb) {
                // https://html.spec.whatwg.org/multipage/parsing.html#parsing-main-inforeign
                while (!iText.Sharpen.Runtime.JavaList.IsEmpty(tb.GetStack())) {
                    Element current = tb.CurrentElement();
                    if (Org.Jsoup.Parser.Parser.NamespaceHtml.Equals(current.Tag().Namespace()) || HtmlTreeBuilder.IsMathmlTextIntegration
                        (current) || HtmlTreeBuilder.IsHtmlIntegration(current)) {
                        break;
                    }
                    tb.Pop();
                }
                return this.ProcessAsHtml(t, tb);
            }
//\endcond
        }

        public static readonly HtmlTreeBuilderState ForeignContent = new _ForeignContent();

        private static void MergeAttributes(Token.StartTag source, Element dest) {
            if (!source.HasAttributes()) {
                return;
            }
            source.FinaliseAttributeRanges(source.treeBuilder.settings);
            foreach (Org.Jsoup.Nodes.Attribute attr in source.attributes) {
                // only iterates public attributes
                Org.Jsoup.Nodes.Attributes destAttrs = dest.Attributes();
                if (!destAttrs.HasKey(attr.Key)) {
                    Org.Jsoup.Nodes.Range.AttributeRange range = attr.SourceRange();
                    // grab before its parent changes
                    destAttrs.Put(attr);
                    NodeInternals.AttributeRange(destAttrs, attr.Key, range);
                }
            }
        }

        private static readonly String nullString = '\u0000'.ToString();

//\cond DO_NOT_DOCUMENT
        internal abstract bool Process(Token t, HtmlTreeBuilder tb);
//\endcond

        private static bool IsWhitespace(Token t) {
            if (t.IsCharacter()) {
                String data = t.AsCharacter().GetData();
                return StringUtil.IsBlank((String)data);
            }
            return false;
        }

        /// <summary>Inserts a text element and switches the tokenizer and tree builder into their text states.</summary>
        private static void HandleTextState(Token.StartTag startTag, HtmlTreeBuilder tb, TokeniserState state) {
            if (state != null) {
                tb.tokeniser.Transition((TokeniserState)state);
            }
            tb.MarkInsertionMode();
            tb.Transition(HtmlTreeBuilderState.Text);
            tb.InsertElementFor(startTag);
        }

//\cond DO_NOT_DOCUMENT
        // lists of tags to search through
        internal sealed class Constants {
//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InHeadEmpty = new String[] { "base", "basefont", "bgsound", "command", "link"
                 };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InHeadRaw = new String[] { "noframes", "style" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InHeadEnd = new String[] { "body", "br", "html" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] AfterHeadBody = new String[] { "body", "br", "html" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] BeforeHtmlToHead = new String[] { "body", "br", "head", "html" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InBodyStartToHead = new String[] { "base", "basefont", "bgsound", "command"
                , "link", "meta", "noframes", "script", "style", "template", "title" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InBodyStartPClosers = new String[] { "address", "article", "aside", "blockquote"
                , "center", "details", "dir", "div", "dl", "fieldset", "figcaption", "figure", "footer", "header", "hgroup"
                , "menu", "nav", "ol", "p", "section", "summary", "ul" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] Headings = new String[] { "h1", "h2", "h3", "h4", "h5", "h6" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InBodyStartLiBreakers = new String[] { "address", "div", "p" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] DdDt = new String[] { "dd", "dt" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InBodyStartApplets = new String[] { "applet", "marquee", "object" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InBodyStartMedia = new String[] { "param", "source", "track" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InBodyStartInputAttribs = new String[] { "action", "name", "prompt" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InBodyStartDrop = new String[] { "caption", "col", "colgroup", "frame", 
                "head", "tbody", "td", "tfoot", "th", "thead", "tr" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InBodyEndClosers = new String[] { "address", "article", "aside", "blockquote"
                , "button", "center", "details", "dir", "div", "dl", "fieldset", "figcaption", "figure", "footer", "header"
                , "hgroup", "listing", "menu", "nav", "ol", "pre", "section", "summary", "ul" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InBodyEndOtherErrors = new String[] { "body", "dd", "dt", "html", "li", 
                "optgroup", "option", "p", "rb", "rp", "rt", "rtc", "tbody", "td", "tfoot", "th", "thead", "tr" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InBodyEndAdoptionFormatters = new String[] { "a", "b", "big", "code", "em"
                , "font", "i", "nobr", "s", "small", "strike", "strong", "tt", "u" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InTableToBody = new String[] { "tbody", "tfoot", "thead" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InTableAddBody = new String[] { "td", "th", "tr" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InTableToHead = new String[] { "script", "style", "template" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InCellNames = new String[] { "td", "th" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InCellBody = new String[] { "body", "caption", "col", "colgroup", "html"
                 };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InCellTable = new String[] { "table", "tbody", "tfoot", "thead", "tr" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InCellCol = new String[] { "caption", "col", "colgroup", "tbody", "td", 
                "tfoot", "th", "thead", "tr" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InTableEndErr = new String[] { "body", "caption", "col", "colgroup", "html"
                , "tbody", "td", "tfoot", "th", "thead", "tr" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InTableFoster = new String[] { "table", "tbody", "tfoot", "thead", "tr" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InTableBodyExit = new String[] { "caption", "col", "colgroup", "tbody", 
                "tfoot", "thead" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InTableBodyEndIgnore = new String[] { "body", "caption", "col", "colgroup"
                , "html", "td", "th", "tr" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InRowMissing = new String[] { "caption", "col", "colgroup", "tbody", "tfoot"
                , "thead", "tr" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InRowIgnore = new String[] { "body", "caption", "col", "colgroup", "html"
                , "td", "th" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InSelectEnd = new String[] { "input", "keygen", "textarea" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InSelectTableEnd = new String[] { "caption", "table", "tbody", "td", "tfoot"
                , "th", "thead", "tr" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InTableEndIgnore = new String[] { "tbody", "tfoot", "thead" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InCaptionIgnore = new String[] { "body", "col", "colgroup", "html", "tbody"
                , "td", "tfoot", "th", "thead", "tr" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InTemplateToHead = new String[] { "base", "basefont", "bgsound", "link", 
                "meta", "noframes", "script", "style", "template", "title" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InTemplateToTable = new String[] { "caption", "colgroup", "tbody", "tfoot"
                , "thead" };
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static readonly String[] InForeignToHtml = new String[] { "b", "big", "blockquote", "body", "br", 
                "center", "code", "dd", "div", "dl", "dt", "em", "embed", "h1", "h2", "h3", "h4", "h5", "h6", "head", 
                "hr", "i", "img", "li", "listing", "menu", "meta", "nobr", "ol", "p", "pre", "ruby", "s", "small", "span"
                , "strike", "strong", "sub", "sup", "table", "tt", "u", "ul", "var" };
//\endcond
        }
//\endcond

        public override string ToString() {
            if (ReferenceEquals(this, Initial)) {
                return "Initial";
            }
            if (ReferenceEquals(this, BeforeHtml)) {
                return "BeforeHtml";
            }
            if (ReferenceEquals(this, BeforeHead)) {
                return "BeforeHead";
            }
            if (ReferenceEquals(this, InHead)) {
                return "InHead";
            }
            if (ReferenceEquals(this, AfterHead)) {
                return "AfterHead";
            }
            if (ReferenceEquals(this, InBody)) {
                return "InBody";
            }
            if (ReferenceEquals(this, Text)) {
                return "Text";
            }
            if (ReferenceEquals(this, InTable)) {
                return "InTable";
            }
            if (ReferenceEquals(this, InTableText)) {
                return "InTableText";
            }
            if (ReferenceEquals(this, InCaption)) {
                return "InCaption";
            }
            if (ReferenceEquals(this, InColumnGroup)) {
                return "InColumnGroup";
            }
            if (ReferenceEquals(this, InTableBody)) {
                return "InTableBody";
            }
            if (ReferenceEquals(this, InRow)) {
                return "InRow";
            }
            if (ReferenceEquals(this, InCell)) {
                return "InCell";
            }
            if (ReferenceEquals(this, InSelect)) {
                return "InSelect";
            }
            if (ReferenceEquals(this, InSelectInTable)) {
                return "InSelectInTable";
            }
            if (ReferenceEquals(this, InTemplate)) {
                return "InTemplate";
            }
            if (ReferenceEquals(this, AfterBody)) {
                return "AfterBody";
            }
            if (ReferenceEquals(this, InFrameset)) {
                return "InFrameset";
            }
            if (ReferenceEquals(this, AfterFrameset)) {
                return "AfterFrameset";
            }
            if (ReferenceEquals(this, AfterAfterBody)) {
                return "AfterAfterBody";
            }
            if (ReferenceEquals(this, AfterAfterFrameset)) {
                return "AfterAfterFrameset";
            }
            if (ReferenceEquals(this, ForeignContent)) {
                return "ForeignContent";
            }
            return base.ToString();
        }
    }
//\endcond
}
