/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Text;
using Org.Jsoup.Internal;

namespace Org.Jsoup.Nodes {
    /// <summary>An XML Declaration.</summary>
    /// <remarks>An XML Declaration. Includes support for treating the declaration contents as pseudo attributes.</remarks>
    public class XmlDeclaration : LeafNode {
        /// <summary>
        /// First char is `!` if isDeclaration, like in
        /// <c>&lt;!ENTITY ...&gt;</c>.
        /// </summary>
        /// <remarks>
        /// First char is `!` if isDeclaration, like in
        /// <c>&lt;!ENTITY ...&gt;</c>.
        /// Otherwise, is `?`, a processing instruction, like
        /// <c>&lt;?xml .... ?&gt;</c>
        /// (and note trailing `?`).
        /// </remarks>
        private readonly bool isDeclaration;

        /// <summary>Create a new XML declaration</summary>
        /// <param name="name">of declaration</param>
        /// <param name="isDeclaration">
        /// 
        /// <see langword="true"/>
        /// if a declaration (first char is `!`), otherwise a processing instruction (first char is `?`).
        /// </param>
        public XmlDeclaration(String name, bool isDeclaration)
            : base(name) {
            this.isDeclaration = isDeclaration;
        }

        public override String NodeName() {
            return "#declaration";
        }

        /// <summary>Get the name of this declaration.</summary>
        /// <returns>name of this declaration.</returns>
        public virtual String Name() {
            return CoreValue();
        }

        /// <summary>Get the unencoded XML declaration.</summary>
        /// <returns>XML declaration</returns>
        public virtual String GetWholeDeclaration() {
            StringBuilder sb = StringUtil.BorrowBuilder();
            GetWholeDeclaration(QuietAppendable.Wrap(sb), new Document.OutputSettings());
            return iText.Sharpen.Runtime.JavaString.Trim(StringUtil.ReleaseBuilder(sb));
        }

        private void GetWholeDeclaration(QuietAppendable accum, Document.OutputSettings @out) {
            foreach (Org.Jsoup.Nodes.Attribute attribute in Attributes()) {
                String key = attribute.Key;
                String val = attribute.Value;
                if (!key.Equals(NodeName())) {
                    // skips coreValue (name)
                    accum.Append(' ');
                    // basically like Attribute, but skip empty vals in XML
                    accum.Append(key);
                    if (!String.IsNullOrEmpty(val)) {
                        accum.Append("=\"");
                        Entities.Escape(accum, val, @out, Entities.ForAttribute);
                        accum.Append('"');
                    }
                }
            }
        }

//\cond DO_NOT_DOCUMENT
        internal override void OuterHtmlHead(QuietAppendable accum, Document.OutputSettings @out) {
            accum.Append("<").Append(isDeclaration ? "!" : "?").Append(CoreValue());
            GetWholeDeclaration(accum, @out);
            accum.Append(isDeclaration ? "" : "?").Append(">");
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal override void OuterHtmlTail(QuietAppendable accum, Document.OutputSettings @out) {
        }
//\endcond

        public override String ToString() {
            return OuterHtml();
        }

        public override Node Clone() {
            return (Org.Jsoup.Nodes.XmlDeclaration)base.Clone();
        }
    }
}
