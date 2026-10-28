/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using Org.Jsoup.Internal;

namespace Org.Jsoup.Nodes {
    /// <summary>A Character Data node, to support CDATA sections.</summary>
    public class CDataNode : TextNode {
        public CDataNode(String text)
            : base(text) {
        }

        public override String NodeName() {
            return "#cdata";
        }

        /// <summary>Get the un-encoded, <b>non-normalized</b> text content of this CDataNode.</summary>
        /// <returns>un-encoded, non-normalized text</returns>
        public override String Text() {
            return GetWholeText();
        }

//\cond DO_NOT_DOCUMENT
        internal override void OuterHtmlHead(QuietAppendable accum, Document.OutputSettings @out) {
            accum.Append("<![CDATA[").Append(GetWholeText()).Append("]]>");
        }
//\endcond

        public override Node Clone() {
            return (Org.Jsoup.Nodes.CDataNode)base.Clone();
        }
    }
}
