/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Text;
using Org.Jsoup.Helper;
using Org.Jsoup.Internal;

namespace Org.Jsoup.Nodes {
    /// <summary>A text node.</summary>
    /// <author>Jonathan Hedley, jonathan@hedley.net</author>
    public class TextNode : LeafNode {
        /// <summary>Create a new TextNode representing the supplied (unencoded) text).</summary>
        /// <param name="text">raw text</param>
        /// <seealso cref="CreateFromEncoded(System.String)"/>
        public TextNode(String text)
            : base(text) {
        }

        public override String NodeName() {
            return "#text";
        }

        /// <summary>Get the text content of this text node.</summary>
        /// <returns>Unencoded, normalised text.</returns>
        /// <seealso cref="GetWholeText()"/>
        public virtual String Text() {
            return StringUtil.NormaliseWhitespace(GetWholeText());
        }

        /// <summary>Set the text content of this text node.</summary>
        /// <param name="text">unencoded text</param>
        /// <returns>this, for chaining</returns>
        public virtual Org.Jsoup.Nodes.TextNode Text(String text) {
            CoreValue(text);
            return this;
        }

        /// <summary>Get the (unencoded) text of this text node, including any newlines and spaces present in the original.
        ///     </summary>
        /// <returns>text</returns>
        public virtual String GetWholeText() {
            return CoreValue();
        }

        /// <summary>Test if this text node is blank -- that is, empty or only whitespace (including newlines).</summary>
        /// <returns>true if this document is empty or only whitespace, false if it contains any text content.</returns>
        public virtual bool IsBlank() {
            return StringUtil.IsBlank((String)CoreValue());
        }

        /// <summary>Split this text node into two nodes at the specified string offset.</summary>
        /// <remarks>
        /// Split this text node into two nodes at the specified string offset. After splitting, this node will contain the
        /// original text up to the offset, and will have a new text node sibling containing the text after the offset.
        /// </remarks>
        /// <param name="offset">string offset point to split node at.</param>
        /// <returns>the newly created text node containing the text after the offset.</returns>
        public virtual Org.Jsoup.Nodes.TextNode SplitText(int offset) {
            String text = CoreValue();
            Validate.IsTrue(offset >= 0, "Split offset must be not be negative");
            Validate.IsTrue(offset < text.Length, "Split offset must not be greater than current text length");
            String head = iText.Sharpen.Runtime.JavaString.SubString(text, 0, offset);
            String tail = iText.Sharpen.Runtime.JavaString.SubString(text, offset);
            Text(head);
            Org.Jsoup.Nodes.TextNode tailNode = new Org.Jsoup.Nodes.TextNode(tail);
            if (parentNode != null) {
                parentNode.AddChildren(SiblingIndex() + 1, tailNode);
            }
            return tailNode;
        }

//\cond DO_NOT_DOCUMENT
        internal override void OuterHtmlHead(QuietAppendable accum, Document.OutputSettings @out) {
            Entities.Escape(accum, CoreValue(), @out, Entities.ForText);
        }
//\endcond

        public override String ToString() {
            return OuterHtml();
        }

        public override Node Clone() {
            return (Org.Jsoup.Nodes.TextNode)base.Clone();
        }

        /// <summary>Create a new TextNode from HTML encoded (aka escaped) data.</summary>
        /// <param name="encodedText">
        /// Text containing encoded HTML (e.g.
        /// <c>&amp;lt;</c>
        /// )
        /// </param>
        /// <returns>
        /// TextNode containing unencoded data (e.g.
        /// <c>&lt;</c>
        /// )
        /// </returns>
        public static Org.Jsoup.Nodes.TextNode CreateFromEncoded(String encodedText) {
            String text = Entities.Unescape(encodedText);
            return new Org.Jsoup.Nodes.TextNode(text);
        }

//\cond DO_NOT_DOCUMENT
        internal static String NormaliseWhitespace(String text) {
            text = StringUtil.NormaliseWhitespace(text);
            return text;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static String StripLeadingWhitespace(String text) {
            return iText.Sharpen.Runtime.JavaString.ReplaceFirst(text, "^\\s+", "");
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static bool LastCharIsWhitespace(StringBuilder sb) {
            return sb.Length != 0 && sb[sb.Length - 1] == ' ';
        }
//\endcond
    }
}
