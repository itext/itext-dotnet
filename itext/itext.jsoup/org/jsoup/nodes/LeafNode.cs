/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using Org.Jsoup.Helper;
using Org.Jsoup.Internal;

namespace Org.Jsoup.Nodes {
    /// <summary>A node that does not hold any children.</summary>
    /// <remarks>
    /// A node that does not hold any children. E.g.:
    /// <see cref="TextNode"/>
    /// ,
    /// <see cref="DataNode"/>
    /// ,
    /// <see cref="Comment"/>.
    /// </remarks>
    public abstract class LeafNode : Node {
//\cond DO_NOT_DOCUMENT
        internal Object value;
//\endcond

        // either a string, tracked string, or attributes object
        public LeafNode() {
            value = "";
        }

        protected internal LeafNode(String coreValue) {
            Validate.NotNull(coreValue);
            value = coreValue;
        }

        protected internal sealed override bool HasAttributes() {
            return value is Org.Jsoup.Nodes.Attributes;
        }

        public sealed override Org.Jsoup.Nodes.Attributes Attributes() {
            EnsureAttributes();
            return (Org.Jsoup.Nodes.Attributes)value;
        }

        private void EnsureAttributes() {
            if (!HasAttributes()) {
                String coreValue = CoreValue();
                Org.Jsoup.Nodes.Attributes attributes = new Org.Jsoup.Nodes.Attributes();
                Range.Spans rangeSpans = Spans();
                value = attributes;
                attributes.Put(NodeName(), (String)coreValue);
                if (rangeSpans != null) {
                    attributes.PutSpans(rangeSpans);
                }
            }
        }

//\cond DO_NOT_DOCUMENT
        internal virtual String CoreValue() {
            if (value is Org.Jsoup.Nodes.Attributes) {
                return ((Org.Jsoup.Nodes.Attributes)value).Get(NodeName());
            }
            if (value is LeafNode.TrackedValue) {
                return ((LeafNode.TrackedValue)value).coreValue;
            }
            return (String)value;
        }
//\endcond

        public override Node Parent() {
            return parentNode;
        }

        public override String NodeValue() {
            return CoreValue();
        }

//\cond DO_NOT_DOCUMENT
        internal virtual void CoreValue(String value) {
            if (this.value is Org.Jsoup.Nodes.Attributes) {
                ((Org.Jsoup.Nodes.Attributes)this.value).Put(NodeName(), (String)value);
            }
            else {
                if (this.value is LeafNode.TrackedValue) {
                    ((LeafNode.TrackedValue)this.value).coreValue = value;
                }
                else {
                    this.value = value;
                }
            }
        }
//\endcond

        public override String Attr(String key) {
            if (!HasAttributes()) {
                return NodeName().Equals(key) ? CoreValue() : EmptyString;
            }
            return base.Attr(key);
        }

        public override Node Attr(String key, String value) {
            if (!HasAttributes() && key.Equals(NodeName())) {
                CoreValue(value);
            }
            else {
                EnsureAttributes();
                base.Attr(key, value);
            }
            return this;
        }

        public override bool HasAttr(String key) {
            EnsureAttributes();
            return base.HasAttr(key);
        }

        public override Node RemoveAttr(String key) {
            EnsureAttributes();
            return base.RemoveAttr(key);
        }

        public override String AbsUrl(String key) {
            EnsureAttributes();
            return base.AbsUrl(key);
        }

        public override String BaseUri() {
            return parentNode != null ? parentNode.BaseUri() : "";
        }

        protected internal override void DoSetBaseUri(String baseUri) {
        }

        // noop
        public override int ChildNodeSize() {
            return 0;
        }

        public override Node Empty() {
            return this;
        }

        protected internal override IList<Node> EnsureChildNodes() {
            return EmptyNodes;
        }

//\cond DO_NOT_DOCUMENT
        internal override void OuterHtmlTail(QuietAppendable accum, Document.OutputSettings @out) {
        }
//\endcond

        protected internal override Node DoClone(Node parent) {
            Org.Jsoup.Nodes.LeafNode clone = (Org.Jsoup.Nodes.LeafNode)base.DoClone((Node)parent);
            // Object value could be plain string, tracked string, or attributes - need to clone.
            if (HasAttributes()) {
                clone.value = ((Org.Jsoup.Nodes.Attributes)value).Clone();
            }
            else {
                if (value is LeafNode.TrackedValue) {
                    clone.value = ((LeafNode.TrackedValue)value).Copy();
                }
            }
            return clone;
        }

//\cond DO_NOT_DOCUMENT
        internal override Range.Spans Spans() {
            if (value is LeafNode.TrackedValue) {
                return ((LeafNode.TrackedValue)value).spans;
            }
            return base.Spans();
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal override Range.Spans EnsureSpans() {
            // Leaf nodes normally hold just their core string. When source ranges are tracked, keep the string plus spans
            // in a small wrapper so leaf nodes do not expand to Attributes just for parser metadata. If attributes are
            // later requested, ensureAttributes() moves these same spans into the Attributes object.
            if (value is LeafNode.TrackedValue) {
                return ((LeafNode.TrackedValue)value).spans;
            }
            if (value is Org.Jsoup.Nodes.Attributes) {
                return ((Org.Jsoup.Nodes.Attributes)value).EnsureSpans();
            }
            LeafNode.TrackedValue trackedValue = new LeafNode.TrackedValue((String)value);
            value = trackedValue;
            return trackedValue.spans;
        }
//\endcond

        /// <summary>Holds a compact leaf value plus ranges without expanding to Attributes.</summary>
        private sealed class TrackedValue {
//\cond DO_NOT_DOCUMENT
            internal String coreValue;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal readonly Range.Spans spans;
//\endcond

//\cond DO_NOT_DOCUMENT
            /// <summary>Creates a tracked leaf value around the core text.</summary>
            internal TrackedValue(String coreValue)
                : this(coreValue, new Range.Spans()) {
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            /// <summary>Creates a tracked leaf value around copied range spans.</summary>
            internal TrackedValue(String coreValue, Range.Spans spans) {
                this.coreValue = coreValue;
                this.spans = spans;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            /// <summary>Returns a copy so cloned leaf nodes can mutate range spans independently.</summary>
            internal LeafNode.TrackedValue Copy() {
                return new LeafNode.TrackedValue(coreValue, spans.Copy());
            }
//\endcond
        }
    }
}
