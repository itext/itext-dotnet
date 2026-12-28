/*
This file is part of the iText (R) project.
Copyright (c) 1998-2027 Apryse Group NV
Authors: Apryse Software.

This program is offered under a commercial and under the AGPL license.
For commercial licensing, contact us at https://itextpdf.com/sales.  For AGPL licensing, see below.

AGPL licensing:
This program is free software: you can redistribute it and/or modify
it under the terms of the GNU Affero General Public License as published by
the Free Software Foundation, either version 3 of the License, or
(at your option) any later version.

This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU Affero General Public License for more details.

You should have received a copy of the GNU Affero General Public License
along with this program.  If not, see <https://www.gnu.org/licenses/>.
*/
using System;
using System.Collections.Generic;
using iText.Commons.Internal.Runtime;
using iText.Commons.Utils;
using iText.StyledXmlParser;
using iText.StyledXmlParser.Css.Media;
using iText.StyledXmlParser.Css.Pseudo;
using iText.StyledXmlParser.Css.Selector;
using iText.StyledXmlParser.Css.Selector.Item;
using iText.StyledXmlParser.Node;

namespace iText.StyledXmlParser.Css {
//\cond DO_NOT_DOCUMENT
    /// <summary>
    /// Index of the rule sets of a
    /// <see cref="CssStyleSheet"/>
    /// which allows to quickly find the rule sets that may match a node.
    /// </summary>
    /// <remarks>
    /// Index of the rule sets of a
    /// <see cref="CssStyleSheet"/>
    /// which allows to quickly find the rule sets that may match a node.
    /// <para />
    /// Each rule set with a
    /// <see cref="iText.StyledXmlParser.Css.Selector.CssSelector"/>
    /// is placed into exactly one bucket, keyed by the most selective
    /// simple selector of its rightmost compound selector (id, then class, then exact attribute value
    /// <c>[attr=value]</c>
    /// ,
    /// then tag, then any other attribute selector by the attribute name), or by the pseudo-element name if the selector
    /// ends with a pseudo-element. Rule sets which can't be keyed are tested for every node.
    /// A bucket key is only a necessary condition: the candidates are still fully matched by
    /// <see cref="CssStatement.GetCssRuleSets(iText.StyledXmlParser.Node.INode, iText.StyledXmlParser.Css.Media.MediaDeviceDescription)
    ///     "/>.
    /// </remarks>
    internal sealed class CssRuleSetIndex {
        private static readonly IComparer<CssRuleSetIndex.Entry> ENTRY_ORDER_COMPARATOR = new CssRuleSetIndex.EntryOrderComparator
            ();

        private readonly IDictionary<String, IList<CssRuleSetIndex.Entry>> idBuckets = new Dictionary<String, IList
            <CssRuleSetIndex.Entry>>();

        private readonly IDictionary<String, IList<CssRuleSetIndex.Entry>> classBuckets = new Dictionary<String, IList
            <CssRuleSetIndex.Entry>>();

        private readonly IDictionary<String, IList<CssRuleSetIndex.Entry>> tagBuckets = new Dictionary<String, IList
            <CssRuleSetIndex.Entry>>();

        private readonly IDictionary<String, IList<CssRuleSetIndex.Entry>> pseudoElementBuckets = new Dictionary<String
            , IList<CssRuleSetIndex.Entry>>();

        private readonly IDictionary<String, IDictionary<String, IList<CssRuleSetIndex.Entry>>> attributeValueBuckets
             = new Dictionary<String, IDictionary<String, IList<CssRuleSetIndex.Entry>>>();

        private readonly IDictionary<String, IList<CssRuleSetIndex.Entry>> attributeNameBuckets = new Dictionary<String
            , IList<CssRuleSetIndex.Entry>>();

        private readonly ICollection<String> attributeNames = new LinkedHashSet<String>();

        private readonly IList<CssRuleSetIndex.Entry> universalEntries = new List<CssRuleSetIndex.Entry>();

        /// <summary>Statements which are evaluated for every node as is.</summary>
        private readonly IList<CssRuleSetIndex.Entry> opaqueEntries = new List<CssRuleSetIndex.Entry>();

        private int entriesCount = 0;

//\cond DO_NOT_DOCUMENT
        /// <summary>Creates the index for the provided statements.</summary>
        /// <param name="statements">the statements of the style sheet</param>
        internal CssRuleSetIndex(IList<CssStatement> statements) {
            AddStatements(statements);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal IList<CssRuleSet> GetCssRuleSets(INode node, MediaDeviceDescription deviceDescription) {
            IList<CssRuleSetIndex.Entry> candidates = new List<CssRuleSetIndex.Entry>();
            if (node is IElementNode) {
                // Other nodes have neither of the bucket keys
                CollectKeyedCandidates((IElementNode)node, candidates);
            }
            candidates.AddAll(universalEntries);
            candidates.AddAll(opaqueEntries);
            JavaCollectionsUtil.Sort(candidates, ENTRY_ORDER_COMPARATOR);
            IList<CssRuleSet> ruleSets = new List<CssRuleSet>();
            int previousOrder = -1;
            foreach (CssRuleSetIndex.Entry candidate in candidates) {
                // The same entry is collected twice if e.g. an element has duplicated class names
                if (candidate.order == previousOrder) {
                    continue;
                }
                previousOrder = candidate.order;
                if (candidate.MediaMatches(deviceDescription)) {
                    ruleSets.AddAll(candidate.statement.GetCssRuleSets(node, deviceDescription));
                }
            }
            return ruleSets;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal void AddStatements(IList<CssStatement> statements) {
            AddStatements(statements, JavaCollectionsUtil.EmptyList<CssMediaRule>());
        }
//\endcond

        private void AddStatements(IList<CssStatement> statements, IList<CssMediaRule> mediaRules) {
            foreach (CssStatement statement in statements) {
                AddStatement(statement, mediaRules);
            }
        }

        private void AddStatement(CssStatement statement, IList<CssMediaRule> mediaRules) {
            // Exact class checks: subclasses may override the matching logic, so they are kept opaque
            if (statement.GetType() == typeof(CssRuleSet) && IsIndexableSelector(((CssRuleSet)statement).GetSelector()
                )) {
                AddRuleSet((CssRuleSet)statement, mediaRules);
            }
            else {
                if (statement.GetType() == typeof(CssMediaRule)) {
                    IList<CssMediaRule> nestedMediaRules = new List<CssMediaRule>(mediaRules);
                    nestedMediaRules.Add((CssMediaRule)statement);
                    AddNestedAtRuleBody((CssMediaRule)statement, nestedMediaRules);
                }
                else {
                    if (statement.GetType() == typeof(CssNestedAtRule)) {
                        AddNestedAtRuleBody((CssNestedAtRule)statement, mediaRules);
                    }
                    else {
                        opaqueEntries.Add(new CssRuleSetIndex.Entry(statement, entriesCount, mediaRules));
                        entriesCount++;
                    }
                }
            }
        }

        private void CollectKeyedCandidates(IElementNode element, IList<CssRuleSetIndex.Entry> candidates) {
            if (element is CssPseudoElementNode) {
                CollectCandidatesFromBucket(pseudoElementBuckets, ((CssPseudoElementNode)element).GetPseudoElementName(), 
                    candidates);
                return;
            }
            // Id, class and tag selector items never match such nodes
            if (element is ICustomElementNode || element is IDocumentNode) {
                return;
            }
            CollectCandidatesFromBucket(idBuckets, element.GetAttribute(CommonAttributeConstants.ID), candidates);
            foreach (String className in CssClassSelectorItem.SplitClassNames(element.GetAttribute(CommonAttributeConstants
                .CLASS))) {
                CollectCandidatesFromBucket(classBuckets, className, candidates);
            }
            CollectCandidatesFromBucket(tagBuckets, element.Name(), candidates);
            foreach (String attributeName in attributeNames) {
                String attributeValue = element.GetAttribute(attributeName);
                if (attributeValue != null) {
                    CollectCandidatesFromBucket(attributeNameBuckets, attributeName, candidates);
                    IDictionary<String, IList<CssRuleSetIndex.Entry>> valueBuckets = attributeValueBuckets.Get(attributeName);
                    if (valueBuckets != null) {
                        CollectCandidatesFromBucket(valueBuckets, attributeValue, candidates);
                    }
                }
            }
        }

        private void AddNestedAtRuleBody(CssNestedAtRule atRule, IList<CssMediaRule> mediaRules) {
            AddStatements(atRule.GetStatements(), mediaRules);
        }

        private void AddRuleSet(CssRuleSet ruleSet, IList<CssMediaRule> mediaRules) {
            CssRuleSetIndex.Entry entry = new CssRuleSetIndex.Entry(ruleSet, entriesCount, mediaRules);
            entriesCount++;
            IList<ICssSelectorItem> items = ((CssSelector)ruleSet.GetSelector()).GetSelectorItems();
            int compoundStart = items.Count;
            while (compoundStart > 0 && !(items[compoundStart - 1] is CssSeparatorSelectorItem)) {
                --compoundStart;
            }
            if (compoundStart < items.Count) {
                // iText assumes pseudo-element is the last item, so we do the same here.
                // If it changes, we'll have to change the way indexing happens here as well.
                ICssSelectorItem lastItem = items[items.Count - 1];
                if (lastItem.GetType() == typeof(CssPseudoElementSelectorItem)) {
                    // Such selector matches only pseudo-element nodes, other items of the compound are matched
                    // against the parent of the pseudo-element node
                    AddToBucket(pseudoElementBuckets, ((CssPseudoElementSelectorItem)lastItem).GetPseudoElementName(), entry);
                    return;
                }
                if (lastItem is CssPseudoElementSelectorItem) {
                    // Unknown pseudo-element selector item subclass, other items are still matched against the parent
                    universalEntries.Add(entry);
                    return;
                }
            }
            String id = null;
            String className = null;
            String tagName = null;
            CssAttributeSelectorItem exactValueAttribute = null;
            CssAttributeSelectorItem otherAttribute = null;
            for (int i = compoundStart; i < items.Count; ++i) {
                ICssSelectorItem item = items[i];
                if (item.GetType() == typeof(CssIdSelectorItem)) {
                    id = ((CssIdSelectorItem)item).GetId();
                }
                else {
                    if (item.GetType() == typeof(CssClassSelectorItem) && className == null) {
                        className = ((CssClassSelectorItem)item).GetClassName();
                    }
                    else {
                        if (item.GetType() == typeof(CssTagSelectorItem) && !((CssTagSelectorItem)item).IsUniversal()) {
                            tagName = ((CssTagSelectorItem)item).GetTagName();
                        }
                        else {
                            if (item.GetType() == typeof(CssAttributeSelectorItem)) {
                                CssAttributeSelectorItem attributeItem = (CssAttributeSelectorItem)item;
                                if (attributeItem.GetValue() != null && attributeItem.GetMatchSymbol() == 0) {
                                    if (exactValueAttribute == null) {
                                        exactValueAttribute = attributeItem;
                                    }
                                }
                                else {
                                    if (otherAttribute == null) {
                                        otherAttribute = attributeItem;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            if (id != null) {
                AddToBucket(idBuckets, id, entry);
            }
            else {
                if (className != null) {
                    AddToBucket(classBuckets, className, entry);
                }
                else {
                    if (exactValueAttribute != null) {
                        AddToAttributeValueBucket(exactValueAttribute.GetProperty(), exactValueAttribute.GetValue(), entry);
                    }
                    else {
                        if (tagName != null) {
                            AddToBucket(tagBuckets, tagName, entry);
                        }
                        else {
                            if (otherAttribute != null) {
                                RegisterAttributeName(otherAttribute.GetProperty());
                                AddToBucket(attributeNameBuckets, otherAttribute.GetProperty(), entry);
                            }
                            else {
                                universalEntries.Add(entry);
                            }
                        }
                    }
                }
            }
        }

        private void AddToAttributeValueBucket(String attributeName, String value, CssRuleSetIndex.Entry entry) {
            RegisterAttributeName(attributeName);
            IDictionary<String, IList<CssRuleSetIndex.Entry>> valueBuckets = attributeValueBuckets.Get(attributeName);
            if (valueBuckets == null) {
                valueBuckets = new Dictionary<String, IList<CssRuleSetIndex.Entry>>();
                attributeValueBuckets.Put(attributeName, valueBuckets);
            }
            AddToBucket(valueBuckets, value, entry);
        }

        private void RegisterAttributeName(String attributeName) {
            attributeNames.Add(attributeName);
        }

        private static bool IsIndexableSelector(ICssSelector selector) {
            return selector != null && selector.GetType() == typeof(CssSelector);
        }

        private static void AddToBucket(IDictionary<String, IList<CssRuleSetIndex.Entry>> buckets, String key, CssRuleSetIndex.Entry
             entry) {
            IList<CssRuleSetIndex.Entry> bucket = buckets.Get(key);
            if (bucket == null) {
                bucket = new List<CssRuleSetIndex.Entry>();
                buckets.Put(key, bucket);
            }
            bucket.Add(entry);
        }

        private static void CollectCandidatesFromBucket(IDictionary<String, IList<CssRuleSetIndex.Entry>> buckets, 
            String key, IList<CssRuleSetIndex.Entry> candidates) {
            if (key == null) {
                return;
            }
            IList<CssRuleSetIndex.Entry> bucket = buckets.Get(key);
            if (bucket != null) {
                candidates.AddAll(bucket);
            }
        }

        private sealed class Entry {
//\cond DO_NOT_DOCUMENT
            internal readonly CssStatement statement;
//\endcond

//\cond DO_NOT_DOCUMENT
            /// <summary>Position of the statement in the style sheet, in depth-first order.</summary>
            internal readonly int order;
//\endcond

            /// <summary>Media rules the statement is nested in, from the outermost one.</summary>
            private readonly IList<CssMediaRule> mediaRules;

//\cond DO_NOT_DOCUMENT
            internal Entry(CssStatement statement, int order, IList<CssMediaRule> mediaRules) {
                this.statement = statement;
                this.order = order;
                this.mediaRules = mediaRules;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal bool MediaMatches(MediaDeviceDescription deviceDescription) {
                foreach (CssMediaRule mediaRule in mediaRules) {
                    if (!mediaRule.MatchMediaDevice(deviceDescription)) {
                        return false;
                    }
                }
                return true;
            }
//\endcond
        }

        private sealed class EntryOrderComparator : IComparer<CssRuleSetIndex.Entry> {
            public int Compare(CssRuleSetIndex.Entry o1, CssRuleSetIndex.Entry o2) {
                return JavaUtil.IntegerCompare(o1.order, o2.order);
            }
        }
    }
//\endcond
}
