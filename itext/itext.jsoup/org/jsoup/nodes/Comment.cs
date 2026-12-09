/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using Org.Jsoup.Internal;

namespace Org.Jsoup.Nodes {
    /// <summary>A comment node.</summary>
    /// <author>Jonathan Hedley, jonathan@hedley.net</author>
    public class Comment : LeafNode {
        /// <summary>Create a new comment node.</summary>
        /// <param name="data">The contents of the comment</param>
        public Comment(String data)
            : base(data) {
        }

        public override String NodeName() {
            return "#comment";
        }

        /// <summary>Get the contents of the comment.</summary>
        /// <returns>comment content</returns>
        public virtual String GetData() {
            return CoreValue();
        }

        public virtual Org.Jsoup.Nodes.Comment SetData(String data) {
            CoreValue(data);
            return this;
        }

//\cond DO_NOT_DOCUMENT
        internal override void OuterHtmlHead(QuietAppendable accum, Document.OutputSettings @out) {
            accum.Append("<!--").Append(GetData()).Append("-->");
        }
//\endcond

        public override Node Clone() {
            return (Org.Jsoup.Nodes.Comment)base.Clone();
        }

        /// <summary>Check if this comment looks like an XML Declaration.</summary>
        /// <remarks>
        /// Check if this comment looks like an XML Declaration. This is the case when the HTML parser sees an XML
        /// declaration or processing instruction. Other than doctypes, those aren't part of HTML, and will be parsed as a
        /// bogus comment.
        /// </remarks>
        /// <returns>true if it looks like, maybe, it's an XML Declaration.</returns>
        /// <seealso cref="AsXmlDeclaration()"/>
        public virtual bool IsXmlDeclaration() {
            String data = GetData();
            return IsXmlDeclarationData(data);
        }

        private static bool IsXmlDeclarationData(String data) {
            return (data.Length > 1 && (data.StartsWith("!", System.StringComparison.Ordinal) || data.StartsWith("?", 
                System.StringComparison.Ordinal)));
        }

        /// <summary>Attempt to cast this comment to an XML Declaration node.</summary>
        /// <returns>an XML declaration if it could be parsed as one, null otherwise.</returns>
        /// <seealso cref="IsXmlDeclaration()"/>
        public virtual XmlDeclaration AsXmlDeclaration() {
            String fragment = "<" + GetData() + ">";
            Org.Jsoup.Parser.Parser parser = Org.Jsoup.Parser.Parser.XmlParser();
            IList<Node> nodes = parser.ParseFragmentInput(fragment, null, "");
            if (!iText.Sharpen.Runtime.JavaList.IsEmpty(nodes) && nodes[0] is XmlDeclaration) {
                return (XmlDeclaration)nodes[0];
            }
            return null;
        }
    }
}
