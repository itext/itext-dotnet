/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using Org.Jsoup.Internal;

namespace Org.Jsoup.Nodes {
    /// <summary>
    /// Represents a
    /// <see cref="TextNode"/>
    /// as an
    /// <see cref="Element"/>
    /// , to enable text nodes to be selected with
    /// the
    /// <see cref="Org.Jsoup.Select.Selector"/>
    /// 
    /// <c>:matchText</c>
    /// syntax.
    /// </summary>
    [System.ObsoleteAttribute(@"use Element.SelectNodes{T}(System.String, System.Type{T}) instead, with selector of <code>::textnode</code> and class <code>TextNode</code>; will be removed in jsoup 1.24.1."
        )]
    public class PseudoTextElement : Element {
        public PseudoTextElement(Org.Jsoup.Parser.Tag tag, String baseUri, Org.Jsoup.Nodes.Attributes attributes)
            : base(tag, baseUri, attributes) {
        }

//\cond DO_NOT_DOCUMENT
        internal override void OuterHtmlHead(QuietAppendable accum, Document.OutputSettings @out) {
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal override void OuterHtmlTail(QuietAppendable accum, Document.OutputSettings @out) {
        }
//\endcond
    }
}
