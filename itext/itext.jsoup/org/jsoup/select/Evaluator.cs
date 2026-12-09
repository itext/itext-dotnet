/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using Org.Jsoup.Helper;
using Org.Jsoup.Internal;
using Org.Jsoup.Nodes;
using Org.Jsoup.Parser;

namespace Org.Jsoup.Select {
    /// <summary>An Evaluator tests if an element (or a node) meets the selector's requirements.</summary>
    /// <remarks>
    /// An Evaluator tests if an element (or a node) meets the selector's requirements. Obtain an evaluator for a given CSS selector
    /// with
    /// <see cref="Selector.EvaluatorOf(System.String)"/>
    /// . If you are executing the same selector on many elements (or documents), it
    /// can be more efficient to compile and reuse an Evaluator than to reparse the selector on each invocation of select().
    /// <para />Evaluators are thread-safe and may be used concurrently across multiple documents.
    /// </remarks>
    public abstract class Evaluator {
        protected internal Evaluator() {
        }

        /// <summary>Provides a Predicate for this Evaluator, matching the test Element.</summary>
        /// <param name="root">the root Element, for match evaluation</param>
        /// <returns>a predicate that accepts an Element to test for matches with this Evaluator</returns>
        /// <since>1.17.1</since>
        public virtual System.Func<Org.Jsoup.Nodes.Element, bool> AsPredicate(Element root) {
            return (element) => GetMatches(root, element);
        }

//\cond DO_NOT_DOCUMENT
        internal virtual System.Func<Org.Jsoup.Nodes.Node, bool> AsNodePredicate(Element root) {
            return (node) => GetMatches(root, node);
        }
//\endcond

        /// <summary>Test if the element meets the evaluator's requirements.</summary>
        /// <param name="root">Root of the matching subtree</param>
        /// <param name="element">tested element</param>
        /// <returns>
        /// Returns <tt>true</tt> if the requirements are met or
        /// <tt>false</tt> otherwise
        /// </returns>
        public abstract bool GetMatches(Element root, Element element);

//\cond DO_NOT_DOCUMENT
        internal bool GetMatches(Element root, Node node) {
            if (node is Element) {
                return GetMatches(root, (Element)node);
            }
            else {
                if (node is LeafNode && WantsNodes()) {
                    return GetMatches(root, (LeafNode)node);
                }
            }
            return false;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual bool GetMatches(Element root, LeafNode leafNode) {
            return false;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual bool WantsNodes() {
            return false;
        }
//\endcond

        /// <summary>Reset any internal state in this Evaluator before executing a new Collector evaluation.</summary>
        protected internal virtual void Reset() {
        }

        /// <summary>A relative evaluator cost function.</summary>
        /// <remarks>A relative evaluator cost function. During evaluation, Evaluators are sorted by ascending cost as an optimization.
        ///     </remarks>
        /// <returns>the relative cost of this Evaluator</returns>
        protected internal virtual int Cost() {
            return 5;
        }

        // a nominal default cost
        /// <summary>Evaluator for tag name</summary>
        public sealed class Tag : Evaluator {
            private readonly String tagName;

            public Tag(String tagName) {
                this.tagName = tagName;
            }

            public override bool GetMatches(Element root, Element element) {
                return (element.NameIs(tagName));
            }

            protected internal override int Cost() {
                return 1;
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format("%s", tagName);
            }
        }

        /// <summary>Evaluator for tag name that starts with prefix; used for ns|</summary>
        public sealed class TagStartsWith : Evaluator {
            private readonly String tagName;

            public TagStartsWith(String tagName) {
                this.tagName = tagName;
            }

            public override bool GetMatches(Element root, Element element) {
                return (element.NormalName().StartsWith(tagName, System.StringComparison.Ordinal));
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format("%s|*", tagName);
            }
        }

        /// <summary>Evaluator for tag name that ends with suffix; used for *|el</summary>
        public sealed class TagEndsWith : Evaluator {
            private readonly String tagName;

            public TagEndsWith(String tagName) {
                this.tagName = tagName;
            }

            public override bool GetMatches(Element root, Element element) {
                return (element.NormalName().EndsWith(tagName, System.StringComparison.Ordinal));
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format("*|%s", tagName);
            }
        }

        /// <summary>Evaluator for element id</summary>
        public sealed class Id : Evaluator {
            private readonly String id;

            public Id(String id) {
                this.id = id;
            }

            public override bool GetMatches(Element root, Element element) {
                return (id.Equals(element.Id()));
            }

            protected internal override int Cost() {
                return 2;
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format("#%s", id);
            }
        }

        /// <summary>Evaluator for element class</summary>
        public sealed class Class : Evaluator {
            private readonly String className;

            public Class(String className) {
                this.className = className;
            }

            public override bool GetMatches(Element root, Element element) {
                return (element.HasClass(className));
            }

            protected internal override int Cost() {
                return 8;
            }

            // does whitespace scanning; more than .contains()
            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format(".%s", className);
            }
        }

        /// <summary>Evaluator for attribute name matching</summary>
        public sealed class Attribute : Evaluator {
            private readonly String key;

            public Attribute(String key) {
                this.key = key;
            }

            public override bool GetMatches(Element root, Element element) {
                return element.HasAttr(key);
            }

            protected internal override int Cost() {
                return 2;
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format("[%s]", key);
            }
        }

        /// <summary>Evaluator for attribute name prefix matching</summary>
        public sealed class AttributeStarting : Evaluator {
            private readonly String keyPrefix;

            public AttributeStarting(String keyPrefix) {
                Validate.NotNull(keyPrefix);
                // OK to be empty - will find elements with any attributes
                this.keyPrefix = Normalizer.LowerCase(keyPrefix);
            }

            public override bool GetMatches(Element root, Element element) {
                IList<Org.Jsoup.Nodes.Attribute> values = element.Attributes().AsList();
                foreach (Org.Jsoup.Nodes.Attribute attribute in values) {
                    if (Normalizer.LowerCase(attribute.Key).StartsWith(keyPrefix, System.StringComparison.Ordinal)) {
                        return true;
                    }
                }
                return false;
            }

            protected internal override int Cost() {
                return 6;
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format("[^%s]", keyPrefix);
            }
        }

        /// <summary>Evaluator for attribute name/value matching</summary>
        public sealed class AttributeWithValue : Evaluator.AttributeKeyPair {
            public AttributeWithValue(String key, String value)
                : base(key, value) {
            }

            public override bool GetMatches(Element root, Element element) {
                return element.HasAttr(key) && iText.Sharpen.Runtime.JavaString.EqualsIgnoreCase(value, element.Attr(key));
            }

            protected internal override int Cost() {
                return 3;
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format("[%s=%s]", key, value);
            }
        }

        /// <summary>Evaluator for attribute name != value matching</summary>
        public sealed class AttributeWithValueNot : Evaluator.AttributeKeyPair {
            public AttributeWithValueNot(String key, String value)
                : base(key, value) {
            }

            public override bool GetMatches(Element root, Element element) {
                return !iText.Sharpen.Runtime.JavaString.EqualsIgnoreCase(value, element.Attr(key));
            }

            protected internal override int Cost() {
                return 3;
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format("[%s!=%s]", key, value);
            }
        }

        /// <summary>Evaluator for attribute name/value matching (value prefix)</summary>
        public sealed class AttributeWithValueStarting : Evaluator.AttributeKeyPair {
            public AttributeWithValueStarting(String key, String value)
                : base(key, value) {
            }

            public override bool GetMatches(Element root, Element element) {
                return element.HasAttr(key) && Normalizer.LowerCase(element.Attr(key)).StartsWith(value, System.StringComparison.Ordinal
                    );
            }

            // value is lower case already
            protected internal override int Cost() {
                return 4;
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format("[%s^=%s]", key, value);
            }
        }

        /// <summary>Evaluator for attribute name/value matching (value ending)</summary>
        public sealed class AttributeWithValueEnding : Evaluator.AttributeKeyPair {
            public AttributeWithValueEnding(String key, String value)
                : base(key, value) {
            }

            public override bool GetMatches(Element root, Element element) {
                return element.HasAttr(key) && Normalizer.LowerCase(element.Attr(key)).EndsWith(value, System.StringComparison.Ordinal
                    );
            }

            // value is lower case
            protected internal override int Cost() {
                return 4;
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format("[%s$=%s]", key, value);
            }
        }

        /// <summary>Evaluator for attribute name/value matching (value containing)</summary>
        public sealed class AttributeWithValueContaining : Evaluator.AttributeKeyPair {
            public AttributeWithValueContaining(String key, String value)
                : base(key, value) {
            }

            public override bool GetMatches(Element root, Element element) {
                return element.HasAttr(key) && Normalizer.LowerCase(element.Attr(key)).Contains(value);
            }

            // value is lower case
            protected internal override int Cost() {
                return 6;
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format("[%s*=%s]", key, value);
            }
        }

        /// <summary>Evaluator for attribute name/value matching (value regex matching)</summary>
        public sealed class AttributeWithValueMatching : Evaluator {
//\cond DO_NOT_DOCUMENT
            internal readonly String key;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal readonly Org.Jsoup.Helper.Regex pattern;
//\endcond

            public AttributeWithValueMatching(String key, Org.Jsoup.Helper.Regex pattern) {
                this.key = Normalizer.Normalize(key);
                this.pattern = pattern;
            }

            public AttributeWithValueMatching(String key, System.Text.RegularExpressions.Regex pattern)
                : this(key, Org.Jsoup.Helper.Regex.FromPattern(pattern)) {
            }

            // api compat
            public override bool GetMatches(Element root, Element element) {
                return element.HasAttr(key) && pattern.GetMatcher(element.Attr(key)).Find();
            }

            protected internal override int Cost() {
                return 8;
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format("[%s~=%s]", key, pattern.ToString());
            }
        }

        /// <summary>Abstract evaluator for attribute name/value matching</summary>
        public abstract class AttributeKeyPair : Evaluator {
//\cond DO_NOT_DOCUMENT
            internal readonly String key;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal readonly String value;
//\endcond

            public AttributeKeyPair(String key, String value) {
                Validate.NotEmpty((String)key);
                Validate.NotNull(value);
                this.key = Normalizer.Normalize(key);
                bool quoted = value.StartsWith("'", System.StringComparison.Ordinal) && value.EndsWith("'", System.StringComparison.Ordinal
                    ) || value.StartsWith("\"", System.StringComparison.Ordinal) && value.EndsWith("\"", System.StringComparison.Ordinal
                    );
                if (quoted) {
                    Validate.IsTrue(value.Length > 1, "Quoted value must have content");
                    value = iText.Sharpen.Runtime.JavaString.SubString(value, 1, value.Length - 1);
                }
                this.value = Normalizer.LowerCase(value);
            }

            // case-insensitive match
            [System.ObsoleteAttribute(@"since 1.22.1, use AttributeKeyPair(System.String, System.String) ; the previous trimQuoted parameter is no longer used. This constructor will be removed in jsoup 1.24.1."
                )]
            public AttributeKeyPair(String key, String value, bool ignored)
                : this(key, value) {
            }
        }

        /// <summary>Evaluator for any / all element matching</summary>
        public sealed class AllElements : Evaluator {
            public override bool GetMatches(Element root, Element element) {
                return true;
            }

            protected internal override int Cost() {
                return 10;
            }

            public override String ToString() {
                return "*";
            }
        }

        /// <summary>
        /// Evaluator for matching by sibling index number (e
        /// <c>&lt;</c>
        /// idx)
        /// </summary>
        public sealed class IndexLessThan : Evaluator.IndexEvaluator {
            public IndexLessThan(int index)
                : base(index) {
            }

            public override bool GetMatches(Element root, Element element) {
                return root != element && element.ElementSiblingIndex() < index;
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format(":lt(%d)", index);
            }
        }

        /// <summary>
        /// Evaluator for matching by sibling index number (e
        /// <c>&gt;</c>
        /// idx)
        /// </summary>
        public sealed class IndexGreaterThan : Evaluator.IndexEvaluator {
            public IndexGreaterThan(int index)
                : base(index) {
            }

            public override bool GetMatches(Element root, Element element) {
                return element.ElementSiblingIndex() > index;
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format(":gt(%d)", index);
            }
        }

        /// <summary>Evaluator for matching by sibling index number (e = idx)</summary>
        public sealed class IndexEquals : Evaluator.IndexEvaluator {
            public IndexEquals(int index)
                : base(index) {
            }

            public override bool GetMatches(Element root, Element element) {
                return element.ElementSiblingIndex() == index;
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format(":eq(%d)", index);
            }
        }

        /// <summary>Evaluator for matching the last sibling (css :last-child)</summary>
        public sealed class IsLastChild : Evaluator {
            public override bool GetMatches(Element root, Element element) {
                Element p = ((Element)element.Parent());
                return p != null && !(p is Document) && element == p.LastElementChild();
            }

            public override String ToString() {
                return ":last-child";
            }
        }

        public sealed class IsFirstOfType : Evaluator.IsNthOfType {
            public IsFirstOfType()
                : base(0, 1) {
            }

            public override String ToString() {
                return ":first-of-type";
            }
        }

        public sealed class IsLastOfType : Evaluator.IsNthLastOfType {
            public IsLastOfType()
                : base(0, 1) {
            }

            public override String ToString() {
                return ":last-of-type";
            }
        }

        public abstract class CssNthEvaluator : Evaluator {
            /// <summary>Step</summary>
            protected internal readonly int a;

            /// <summary>Offset</summary>
            protected internal readonly int b;

            public CssNthEvaluator(int step, int offset) {
                this.a = step;
                this.b = offset;
            }

            public CssNthEvaluator(int offset)
                : this(0, offset) {
            }

            public override bool GetMatches(Element root, Element element) {
                Element p = ((Element)element.Parent());
                if (p == null || (p is Document)) {
                    return false;
                }
                int pos = CalculatePosition(root, element);
                if (a == 0) {
                    return pos == b;
                }
                return (pos - b) * a >= 0 && (pos - b) % a == 0;
            }

            public override String ToString() {
                String format = (a == 0) ? ":%s(%3$d)" : 
                                // only offset (b)
                                (b == 0) ? ":%s(%2$dn)" : 
                                // only step (a)
                                ":%s(%2$dn%3$+d)";
                // step, offset
                return iText.Sharpen.Runtime.JavaString.Format(format, GetPseudoClass(), a, b);
            }

            protected internal abstract String GetPseudoClass();

            protected internal abstract int CalculatePosition(Element root, Element element);
        }

        /// <summary>css-compatible Evaluator for :eq (css :nth-child)</summary>
        /// <seealso cref="IndexEquals"/>
        public sealed class IsNthChild : Evaluator.CssNthEvaluator {
            public IsNthChild(int step, int offset)
                : base(step, offset) {
            }

            protected internal override int CalculatePosition(Element root, Element element) {
                return element.ElementSiblingIndex() + 1;
            }

            protected internal override String GetPseudoClass() {
                return "nth-child";
            }
        }

        /// <summary>css pseudo class :nth-last-child)</summary>
        /// <seealso cref="IndexEquals"/>
        public sealed class IsNthLastChild : Evaluator.CssNthEvaluator {
            public IsNthLastChild(int step, int offset)
                : base(step, offset) {
            }

            protected internal override int CalculatePosition(Element root, Element element) {
                if (((Element)element.Parent()) == null) {
                    return 0;
                }
                return ((Element)element.Parent()).ChildrenSize() - element.ElementSiblingIndex();
            }

            protected internal override String GetPseudoClass() {
                return "nth-last-child";
            }
        }

        /// <summary>css pseudo class nth-of-type</summary>
        public class IsNthOfType : Evaluator.CssNthEvaluator {
            public IsNthOfType(int step, int offset)
                : base(step, offset) {
            }

            protected internal override int CalculatePosition(Element root, Element element) {
                Element parent = ((Element)element.Parent());
                if (parent == null) {
                    return 0;
                }
                int pos = 0;
                int size = parent.ChildNodeSize();
                for (int i = 0; i < size; i++) {
                    Node node = parent.ChildNode(i);
                    if (node.NormalName().Equals(element.NormalName())) {
                        pos++;
                    }
                    if (node == element) {
                        break;
                    }
                }
                return pos;
            }

            protected internal override String GetPseudoClass() {
                return "nth-of-type";
            }
        }

        public class IsNthLastOfType : Evaluator.CssNthEvaluator {
            public IsNthLastOfType(int step, int offset)
                : base(step, offset) {
            }

            protected internal override int CalculatePosition(Element root, Element element) {
                Element parent = ((Element)element.Parent());
                if (parent == null) {
                    return 0;
                }
                int pos = 0;
                Element next = element;
                while (next != null) {
                    if (next.NormalName().Equals(element.NormalName())) {
                        pos++;
                    }
                    next = (Element)next.NextElementSibling();
                }
                return pos;
            }

            protected internal override String GetPseudoClass() {
                return "nth-last-of-type";
            }
        }

        /// <summary>Evaluator for matching the first sibling (css :first-child)</summary>
        public sealed class IsFirstChild : Evaluator {
            public override bool GetMatches(Element root, Element element) {
                Element p = ((Element)element.Parent());
                return p != null && !(p is Document) && element == p.FirstElementChild();
            }

            public override String ToString() {
                return ":first-child";
            }
        }

        /// <summary>css3 pseudo-class :root</summary>
        /// <seealso><a href="http://www.w3.org/tr/selectors/#root-pseudo">:root selector</a></seealso>
        public sealed class IsRoot : Evaluator {
            public override bool GetMatches(Element root, Element element) {
                Element r = root is Document ? root.FirstElementChild() : root;
                return element == r;
            }

            protected internal override int Cost() {
                return 1;
            }

            public override String ToString() {
                return ":root";
            }
        }

        public sealed class IsOnlyChild : Evaluator {
            public override bool GetMatches(Element root, Element element) {
                Element p = ((Element)element.Parent());
                return p != null && !(p is Document) && iText.Sharpen.Runtime.JavaList.IsEmpty(element.SiblingElements());
            }

            public override String ToString() {
                return ":only-child";
            }
        }

        public sealed class IsOnlyOfType : Evaluator {
            public override bool GetMatches(Element root, Element element) {
                Element p = ((Element)element.Parent());
                if (p == null || p is Document) {
                    return false;
                }
                int pos = 0;
                Element next = p.FirstElementChild();
                while (next != null) {
                    if (next.NormalName().Equals(element.NormalName())) {
                        pos++;
                    }
                    if (pos > 1) {
                        break;
                    }
                    next = (Element)next.NextElementSibling();
                }
                return pos == 1;
            }

            public override String ToString() {
                return ":only-of-type";
            }
        }

        public sealed class IsEmpty : Evaluator {
            public override bool GetMatches(Element root, Element el) {
                for (Node n = el.FirstChild(); n != null; n = (Node)n.NextSibling()) {
                    if (n is TextNode) {
                        if (!((TextNode)n).IsBlank()) {
                            return false;
                        }
                    }
                    else {
                        // non-blank text: not empty
                        if (!(n is Comment || n is XmlDeclaration || n is DocumentType)) {
                            return false;
                        }
                    }
                }
                // non "blank" element: not empty
                return true;
            }

            public override String ToString() {
                return ":empty";
            }
        }

        /// <summary>Abstract evaluator for sibling index matching</summary>
        /// <author>ant</author>
        public abstract class IndexEvaluator : Evaluator {
//\cond DO_NOT_DOCUMENT
            internal readonly int index;
//\endcond

            public IndexEvaluator(int index) {
                this.index = index;
            }
        }

        /// <summary>Evaluator for matching Element (and its descendants) text</summary>
        public sealed class ContainsText : Evaluator {
            private readonly String searchText;

            public ContainsText(String searchText) {
                this.searchText = Normalizer.LowerCase(StringUtil.NormaliseWhitespace(searchText));
            }

            public override bool GetMatches(Element root, Element element) {
                return Normalizer.LowerCase(element.Text()).Contains(searchText);
            }

            protected internal override int Cost() {
                return 10;
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format(":contains(%s)", searchText);
            }
        }

        /// <summary>Evaluator for matching Element (and its descendants) wholeText.</summary>
        /// <remarks>
        /// Evaluator for matching Element (and its descendants) wholeText. Neither the input nor the element text is
        /// normalized. <c>:containsWholeText()</c>
        /// </remarks>
        /// <since>1.15.1.</since>
        public sealed class ContainsWholeText : Evaluator {
            private readonly String searchText;

            public ContainsWholeText(String searchText) {
                this.searchText = searchText;
            }

            public override bool GetMatches(Element root, Element element) {
                return element.WholeText().Contains(searchText);
            }

            protected internal override int Cost() {
                return 10;
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format(":containsWholeText(%s)", searchText);
            }
        }

        /// <summary>Evaluator for matching Element (but <b>not</b> its descendants) wholeText.</summary>
        /// <remarks>
        /// Evaluator for matching Element (but <b>not</b> its descendants) wholeText. Neither the input nor the element text is
        /// normalized. <c>:containsWholeOwnText()</c>
        /// </remarks>
        /// <since>1.15.1.</since>
        public sealed class ContainsWholeOwnText : Evaluator {
            private readonly String searchText;

            public ContainsWholeOwnText(String searchText) {
                this.searchText = searchText;
            }

            public override bool GetMatches(Element root, Element element) {
                return element.WholeOwnText().Contains(searchText);
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format(":containsWholeOwnText(%s)", searchText);
            }
        }

        /// <summary>Evaluator for matching Element (and its descendants) data</summary>
        public sealed class ContainsData : Evaluator {
            private readonly String searchText;

            public ContainsData(String searchText) {
                this.searchText = Normalizer.LowerCase(searchText);
            }

            public override bool GetMatches(Element root, Element element) {
                return Normalizer.LowerCase(element.Data()).Contains(searchText);
            }

            // not whitespace normalized
            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format(":containsData(%s)", searchText);
            }
        }

        /// <summary>Evaluator for matching Element's own text</summary>
        public sealed class ContainsOwnText : Evaluator {
            private readonly String searchText;

            public ContainsOwnText(String searchText) {
                this.searchText = Normalizer.LowerCase(StringUtil.NormaliseWhitespace(searchText));
            }

            public override bool GetMatches(Element root, Element element) {
                return Normalizer.LowerCase(element.OwnText()).Contains(searchText);
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format(":containsOwn(%s)", searchText);
            }
        }

        /// <summary>Evaluator for matching Element (and its descendants) text with regex</summary>
        public sealed class Matches : Evaluator {
            private readonly Org.Jsoup.Helper.Regex pattern;

            public Matches(Org.Jsoup.Helper.Regex pattern) {
                this.pattern = pattern;
            }

            public Matches(System.Text.RegularExpressions.Regex pattern)
                : this(Org.Jsoup.Helper.Regex.FromPattern(pattern)) {
            }

            public override bool GetMatches(Element root, Element element) {
                return pattern.GetMatcher(element.Text()).Find();
            }

            protected internal override int Cost() {
                return 8;
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format(":matches(%s)", pattern);
            }
        }

        /// <summary>Evaluator for matching Element's own text with regex</summary>
        public sealed class MatchesOwn : Evaluator {
            private readonly Org.Jsoup.Helper.Regex pattern;

            public MatchesOwn(Org.Jsoup.Helper.Regex pattern) {
                this.pattern = pattern;
            }

            public MatchesOwn(System.Text.RegularExpressions.Regex pattern)
                : this(Org.Jsoup.Helper.Regex.FromPattern(pattern)) {
            }

            public override bool GetMatches(Element root, Element element) {
                return pattern.GetMatcher(element.OwnText()).Find();
            }

            protected internal override int Cost() {
                return 7;
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format(":matchesOwn(%s)", pattern);
            }
        }

        /// <summary>Evaluator for matching Element (and its descendants) whole text with regex.</summary>
        /// <since>1.15.1.</since>
        public sealed class MatchesWholeText : Evaluator {
            private readonly Org.Jsoup.Helper.Regex pattern;

            public MatchesWholeText(Org.Jsoup.Helper.Regex pattern) {
                this.pattern = pattern;
            }

            public MatchesWholeText(System.Text.RegularExpressions.Regex pattern) {
                this.pattern = Org.Jsoup.Helper.Regex.FromPattern(pattern);
            }

            public override bool GetMatches(Element root, Element element) {
                return pattern.GetMatcher(element.WholeText()).Find();
            }

            protected internal override int Cost() {
                return 8;
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format(":matchesWholeText(%s)", pattern);
            }
        }

        /// <summary>Evaluator for matching Element's own whole text with regex.</summary>
        /// <since>1.15.1.</since>
        public sealed class MatchesWholeOwnText : Evaluator {
            private readonly Org.Jsoup.Helper.Regex pattern;

            public MatchesWholeOwnText(Org.Jsoup.Helper.Regex pattern) {
                this.pattern = pattern;
            }

            public MatchesWholeOwnText(System.Text.RegularExpressions.Regex pattern)
                : this(Org.Jsoup.Helper.Regex.FromPattern(pattern)) {
            }

            public override bool GetMatches(Element root, Element element) {
                Regex.Matcher m = pattern.GetMatcher(element.WholeOwnText());
                return m.Find();
            }

            protected internal override int Cost() {
                return 7;
            }

            public override String ToString() {
                return iText.Sharpen.Runtime.JavaString.Format(":matchesWholeOwnText(%s)", pattern);
            }
        }

        [System.ObsoleteAttribute(@"This selector is deprecated and will be removed in jsoup 1.24.1. Migrate to <code>::textnode</code> using the <code>Element#selectNodes()</code> method instead."
            )]
        public sealed class MatchText : Evaluator {
            // Uses PseudoTextElement for deprecated :matchText support until removal.
            private static bool loggedError = false;

            public MatchText() {
                // log a deprecated error on first use; users typically won't directly construct this Evaluator and so won't otherwise get deprecation warnings
                if (!loggedError) {
                    loggedError = true;
                    System.Console.Error.WriteLine("WARNING: :matchText selector is deprecated and will be removed in jsoup 1.24.1. Use Element#selectNodes(String, Class) with selector ::textnode and class TextNode instead."
                        );
                }
            }

            public override bool GetMatches(Element root, Element element) {
                if (element is PseudoTextElement) {
                    return true;
                }
                IList<TextNode> textNodes = element.TextNodes();
                foreach (TextNode textNode in textNodes) {
                    PseudoTextElement pel = new PseudoTextElement(Org.Jsoup.Parser.Tag.ValueOf(element.TagName(), element.Tag(
                        ).Namespace(), ParseSettings.preserveCase), element.BaseUri(), element.Attributes());
                    textNode.ReplaceWith(pel);
                    pel.AppendChild(textNode);
                }
                return false;
            }

            protected internal override int Cost() {
                return -1;
            }

            // forces first evaluation, which prepares the DOM for later evaluator matches
            public override String ToString() {
                return ":matchText";
            }
        }
    }
}
