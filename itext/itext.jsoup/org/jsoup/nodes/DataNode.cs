/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using Org.Jsoup.Internal;

namespace Org.Jsoup.Nodes {
    /// <summary>A data node, for contents of style, script tags etc, where contents should not show in text().</summary>
    /// <author>Jonathan Hedley, jonathan@hedley.net</author>
    public class DataNode : LeafNode {
        /// <summary>Create a new DataNode.</summary>
        /// <param name="data">data contents</param>
        public DataNode(String data)
            : base(data) {
        }

        public override String NodeName() {
            return "#data";
        }

        /// <summary>Get the data contents of this node.</summary>
        /// <remarks>Get the data contents of this node. Will be unescaped and with original new lines, space etc.</remarks>
        /// <returns>data</returns>
        public virtual String GetWholeData() {
            return CoreValue();
        }

        /// <summary>Set the data contents of this node.</summary>
        /// <param name="data">un-encoded data</param>
        /// <returns>this node, for chaining</returns>
        public virtual Org.Jsoup.Nodes.DataNode SetWholeData(String data) {
            CoreValue(data);
            return this;
        }

//\cond DO_NOT_DOCUMENT
        internal override void OuterHtmlHead(QuietAppendable accum, Document.OutputSettings @out) {
            /* For XML output, escape the DataNode in a CData section. The data may contain pseudo-CData content if it was
            parsed as HTML, so don't double up Cdata. Output in polyglot HTML / XHTML / XML format. */
            String data = GetWholeData();
            if (@out.GetSyntax() == Document.OutputSettings.Syntax.xml && !data.Contains("<![CDATA[")) {
                if (ParentNameIs("script")) {
                    accum.Append("//<![CDATA[\n").Append(data).Append("\n//]]>");
                }
                else {
                    if (ParentNameIs("style")) {
                        accum.Append("/*<![CDATA[*/\n").Append(data).Append("\n/*]]>*/");
                    }
                    else {
                        accum.Append("<![CDATA[").Append(data).Append("]]>");
                    }
                }
            }
            else {
                // In HTML, data is not escaped in the output of data nodes, so < and & in script, style is OK
                accum.Append(data);
            }
        }
//\endcond

        public override Node Clone() {
            return (Org.Jsoup.Nodes.DataNode)base.Clone();
        }
    }
}
