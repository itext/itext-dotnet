/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using Org.Jsoup.Internal;
using Org.Jsoup.Select;

namespace Org.Jsoup.Nodes {
//\cond DO_NOT_DOCUMENT
    /// <summary>Base Printer</summary>
    internal class Printer : NodeVisitor {
//\cond DO_NOT_DOCUMENT
        internal readonly Node root;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal readonly QuietAppendable accum;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal readonly Document.OutputSettings settings;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal Printer(Node root, QuietAppendable accum, Document.OutputSettings settings) {
            this.root = root;
            this.accum = accum;
            this.settings = settings;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void AddHead(Element el, int depth) {
            el.OuterHtmlHead(accum, settings);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void AddTail(Element el, int depth) {
            el.OuterHtmlTail(accum, settings);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void AddText(TextNode textNode, int textOptions, int depth) {
            int options = Entities.ForText | textOptions;
            Entities.Escape(accum, textNode.CoreValue(), settings, options);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void AddNode(LeafNode node, int depth) {
            node.OuterHtmlHead(accum, settings);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void Indent(int depth) {
            accum.Append('\n').Append(StringUtil.Padding(depth * settings.IndentAmount(), settings.MaxPaddingWidth()));
        }
//\endcond

        public override void Head(Node node, int depth) {
            if (node.GetType() == typeof(TextNode)) {
                AddText((TextNode)node, 0, depth);
            }
            else {
                // Excludes CData; falls to addNode
                if (node is Element) {
                    AddHead((Element)node, depth);
                }
                else {
                    AddNode((LeafNode)node, depth);
                }
            }
        }

        public override void Tail(Node node, int depth) {
            if (node is Element) {
                // otherwise a LeafNode
                AddTail((Element)node, depth);
            }
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Pretty Printer</summary>
        internal class Pretty : Printer {
//\cond DO_NOT_DOCUMENT
            internal bool preserveWhitespace = false;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal Pretty(Node root, QuietAppendable accum, Document.OutputSettings settings)
                : base(root, accum, settings) {
                // check if there is a pre on stack
                for (Node node = root; node != null; node = (Node)node.ParentNode()) {
                    if (TagIs(Org.Jsoup.Parser.Tag.PreserveWhitespace, (Node)node)) {
                        preserveWhitespace = true;
                        break;
                    }
                }
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal override void AddHead(Element el, int depth) {
                if (ShouldIndent(el)) {
                    Indent(depth);
                }
                base.AddHead(el, depth);
                if (TagIs(Org.Jsoup.Parser.Tag.PreserveWhitespace, el)) {
                    preserveWhitespace = true;
                }
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal override void AddTail(Element el, int depth) {
                if (ShouldIndent(NextNonBlank(el.FirstChild()))) {
                    Indent(depth);
                }
                base.AddTail(el, depth);
                // clear the preserveWhitespace if this element is not, and there are none on the stack above
                if (preserveWhitespace && el.tag.Is(Org.Jsoup.Parser.Tag.PreserveWhitespace)) {
                    for (Element parent = ((Element)el.Parent()); parent != null; parent = (Element)((Element)parent.Parent())
                        ) {
                        if (parent.Tag().IsPreserveWhitespace()) {
                            return;
                        }
                    }
                    // keep
                    preserveWhitespace = false;
                }
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal override void AddNode(LeafNode node, int depth) {
                if (ShouldIndent(node)) {
                    Indent(depth);
                }
                base.AddNode(node, depth);
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal override void AddText(TextNode node, int textOptions, int depth) {
                if (!preserveWhitespace) {
                    textOptions |= Entities.Normalise;
                    textOptions = TextTrim(node, textOptions);
                    if (!node.IsBlank() && IsBlockEl(node.parentNode) && ShouldIndent(node)) {
                        Indent(depth);
                    }
                }
                base.AddText(node, textOptions, depth);
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal virtual int TextTrim(TextNode node, int options) {
                if (!IsBlockEl(node.parentNode)) {
                    return options;
                }
                // don't trim inline, whitespace significant
                Node prev = node.PreviousSibling();
                Node next = node.NextSibling();
                // if previous is not an inline element
                if (!(prev is Element && !IsBlockEl((Node)prev))) {
                    // if there is no previous sib; or not a text node and should be indented
                    if (prev == null || !(prev is TextNode) && ShouldIndent((Node)prev)) {
                        options |= Entities.TrimLeading;
                    }
                }
                if (next == null || !(next is TextNode) && ShouldIndent((Node)next)) {
                    options |= Entities.TrimTrailing;
                }
                else {
                    // trim trailing whitespace if the next non-empty TextNode has leading whitespace
                    next = (Node)NextNonBlank((Node)next);
                    if (next is TextNode && StringUtil.IsWhitespace(iText.Sharpen.Runtime.JavaCharacter.CodePointAt(next.NodeValue
                        (), 0))) {
                        options |= Entities.TrimTrailing;
                    }
                }
                return options;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal virtual bool ShouldIndent(Node node) {
                if (node == null || node == root || preserveWhitespace || IsBlankText(node)) {
                    return false;
                }
                if (IsBlockEl(node)) {
                    return true;
                }
                Node prevSib = PreviousNonblank((Node)node);
                if (IsBlockEl((Node)prevSib)) {
                    return true;
                }
                Element parent = node.parentNode;
                if (!IsBlockEl(parent) || parent.Tag().Is(Org.Jsoup.Parser.Tag.InlineContainer) || !HasNonTextNodes(parent
                    )) {
                    return false;
                }
                return prevSib == null || (!(prevSib is TextNode) && (IsBlockEl((Node)prevSib) || !(prevSib is Element)));
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal virtual bool IsBlockEl(Node node) {
                if (node == null) {
                    return false;
                }
                if (node is Element) {
                    Element el = (Element)node;
                    if (el.NameIs("br")) {
                        return true;
                    }
                    // give <br> a newline; actually an inline tag
                    return el.IsBlock() || (!el.tag.IsKnownTag() && (el.parentNode is Document || HasChildBlocks(el)));
                }
                return false;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            /// <summary>Returns true if any of the Element's child nodes should indent.</summary>
            /// <remarks>
            /// Returns true if any of the Element's child nodes should indent. Checks the last 5 nodes only (to minimize
            /// scans).
            /// </remarks>
            internal static bool HasChildBlocks(Element el) {
                Element child = el.FirstElementChild();
                for (int i = 0; i < maxScan && child != null; i++) {
                    if (child.IsBlock() || !child.tag.IsKnownTag()) {
                        return true;
                    }
                    child = (Element)child.NextElementSibling();
                }
                return false;
            }
//\endcond

            private const int maxScan = 5;

//\cond DO_NOT_DOCUMENT
            internal static bool HasNonTextNodes(Element el) {
                Node child = el.FirstChild();
                for (int i = 0; i < maxScan && child != null; i++) {
                    if (!(child is TextNode)) {
                        return true;
                    }
                    child = (Node)child.NextSibling();
                }
                return false;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static Node PreviousNonblank(Node node) {
                Node prev = node.PreviousSibling();
                while (IsBlankText((Node)prev)) {
                    prev = (Node)prev.PreviousSibling();
                }
                return prev;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static Node NextNonBlank(Node node) {
                while (IsBlankText(node)) {
                    node = node.NextSibling();
                }
                return node;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static bool IsBlankText(Node node) {
                return node is TextNode && ((TextNode)node).IsBlank();
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal static bool TagIs(int option, Node node) {
                return node is Element && ((Element)node).tag.Is(option);
            }
//\endcond
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Outline Printer</summary>
        internal class Outline : Printer.Pretty {
//\cond DO_NOT_DOCUMENT
            internal Outline(Node root, QuietAppendable accum, Document.OutputSettings settings)
                : base(root, accum, settings) {
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal override bool IsBlockEl(Node node) {
                return node != null;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal override bool ShouldIndent(Node node) {
                if (node == null || node == root || preserveWhitespace || IsBlankText(node)) {
                    return false;
                }
                if (node is TextNode) {
                    return node.PreviousSibling() != null || node.NextSibling() != null;
                }
                return true;
            }
//\endcond
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static Printer PrinterFor(Node root, QuietAppendable accum) {
            Document.OutputSettings settings = NodeUtils.OutputSettings(root);
            if (settings.Outline()) {
                return new Printer.Outline(root, accum, settings);
            }
            if (settings.PrettyPrint()) {
                return new Printer.Pretty(root, accum, settings);
            }
            return new Printer(root, accum, settings);
        }
//\endcond
    }
//\endcond
}
