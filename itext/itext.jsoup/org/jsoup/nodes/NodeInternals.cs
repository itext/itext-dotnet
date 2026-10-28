/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using Org.Jsoup.Helper;
using Org.Jsoup.Internal;

namespace Org.Jsoup.Nodes {
    /// <summary>Internal hooks used by the parser and cleaner to attach source ranges to nodes and attributes.</summary>
    /// <remarks>
    /// Internal hooks used by the parser and cleaner to attach source ranges to nodes and attributes.
    /// <para />This class is public only because jsoup's internal packages need to cross package boundaries; it is not a supported
    /// user API.
    /// </remarks>
    public sealed class NodeInternals {
        private NodeInternals() {
        }

        /// <summary>Sets the source range for a node's start.</summary>
        public static void SourceRange(Node node, LineMap lineMap, int startPos, int endPos) {
            Validate.NotNull(node);
            node.EnsureSpans().SourceRange(lineMap, startPos, endPos);
        }

        /// <summary>Sets the source range for an element's end tag.</summary>
        public static void EndSourceRange(Element element, LineMap lineMap, int startPos, int endPos) {
            Validate.NotNull(element);
            element.EnsureSpans().EndSourceRange(lineMap, startPos, endPos);
        }

        /// <summary>Clears a copied end-tag range so a parser-recreated element can track its own close.</summary>
        public static void ClearEndSourceRange(Element element) {
            Validate.NotNull(element);
            Range.Spans spans = element.Spans();
            if (spans != null) {
                spans.ClearEndSourceRange();
            }
        }

        /// <summary>Sets parser-tracked source offsets for an attribute.</summary>
        public static void AttributeRange(Org.Jsoup.Nodes.Attributes attributes, String key, LineMap lineMap, int 
            nameStart, int nameEnd, int valueStart, int valueEnd) {
            Validate.NotNull(attributes);
            Validate.NotNull(key);
            int index = attributes.VisibleIndexOfKey(key);
            if (index != Org.Jsoup.Nodes.Attributes.NotFound) {
                attributes.EnsureSpans().AttributeRange(index, lineMap, nameStart, nameEnd, valueStart, valueEnd);
            }
        }

        /// <summary>Copies an existing tracked attribute range onto another attribute set.</summary>
        public static void AttributeRange(Org.Jsoup.Nodes.Attributes attributes, String key, Org.Jsoup.Nodes.Range.AttributeRange
             range) {
            Validate.NotNull(attributes);
            Validate.NotNull(key);
            Validate.NotNull(range);
            int index = attributes.VisibleIndexOfKey(key);
            if (index != Org.Jsoup.Nodes.Attributes.NotFound && range.IsTracked()) {
                attributes.EnsureSpans().AttributeRange(index, range);
            }
        }
    }
}
