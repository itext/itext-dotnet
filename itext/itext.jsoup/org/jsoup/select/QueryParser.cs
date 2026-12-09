/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using Org.Jsoup.Helper;
using Org.Jsoup.Internal;
using Org.Jsoup.Nodes;
using Org.Jsoup.Parser;

namespace Org.Jsoup.Select {
    /// <summary>Parses a CSS selector into an Evaluator tree.</summary>
    public class QueryParser : IDisposable {
        private static readonly char[] Combinators = new char[] { '>', '+', '~' };

        // ' ' is also a combinator, but found implicitly
        private static readonly String[] AttributeEvals = new String[] { "=", "!=", "^=", "$=", "*=", "~=" };

        private static readonly char[] SequenceEnders = new char[] { ',', ')' };

        private readonly TokenQueue tq;

        private readonly String query;

        private bool inNodeContext;

        // ::comment:contains should act on node value, vs element text
        /// <summary>Create a new QueryParser.</summary>
        /// <param name="query">CSS query</param>
        private QueryParser(String query) {
            Validate.NotEmpty((String)query);
            query = iText.Sharpen.Runtime.JavaString.Trim(query);
            this.query = query;
            this.tq = new TokenQueue(query);
        }

        /// <summary>Parse a CSS query into an Evaluator.</summary>
        /// <remarks>
        /// Parse a CSS query into an Evaluator. If you are evaluating the same query repeatedly, it may be more efficient to
        /// parse it once and reuse the Evaluator.
        /// </remarks>
        /// <param name="query">CSS query</param>
        /// <returns>Evaluator</returns>
        /// <seealso cref="Selector">selector query syntax</seealso>
        public static Evaluator Parse(String query) {
            try {
                using (Org.Jsoup.Select.QueryParser p = new Org.Jsoup.Select.QueryParser(query)) {
                    return p.Parse();
                }
            }
            catch (ArgumentException e) {
                throw new Selector.SelectorParseException(e.Message);
            }
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Parse the query.</summary>
        /// <remarks>
        /// Parse the query. We use this simplified expression of the grammar:
        /// <pre>
        /// SelectorGroup   ::= Selector (',' Selector)
        /// Selector        ::= [ Combinator ] SimpleSequence ( Combinator SimpleSequence )
        /// SimpleSequence  ::= [ TypeSelector ] ( ID | Class | Attribute | Pseudo )
        /// Pseudo           ::= ':' Name [ '(' SelectorGroup ')' ]
        /// Combinator      ::= S+         // descendant (whitespace)
        /// | '&gt;'       // child
        /// | '+'       // adjacent sibling
        /// | '~'       // general sibling
        /// </pre>
        /// See <a href="https://www.w3.org/tr/selectors-4/#grammar">selectors-4</a> for the real thing
        /// </remarks>
        internal virtual Evaluator Parse() {
            Evaluator eval = ParseSelectorGroup();
            tq.ConsumeWhitespace();
            if (!tq.IsEmpty()) {
                throw new Selector.SelectorParseException("Could not parse query '%s': unexpected token at '%s'", query, tq
                    .Remainder());
            }
            return eval;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual Evaluator ParseSelectorGroup() {
            // SelectorGroup. Into an Or if > 1 Selector
            Evaluator left = ParseSelector();
            while (tq.MatchChomp(',')) {
                Evaluator right = ParseSelector();
                left = Or(left, right);
            }
            return left;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual Evaluator ParseSelector() {
            // Selector ::= [ Combinator ] SimpleSequence ( Combinator SimpleSequence )*
            tq.ConsumeWhitespace();
            Evaluator left;
            if (tq.MatchesAny(Combinators)) {
                // e.g. query is "> div"; left side is root element
                left = new StructuralEvaluator.Root();
            }
            else {
                left = ParseSimpleSequence();
            }
            while (true) {
                char combinator = (char)0;
                if (tq.ConsumeWhitespace()) {
                    combinator = ' ';
                }
                // maybe descendant?
                if (tq.MatchesAny(Combinators)) {
                    // no, explicit
                    combinator = tq.Consume();
                }
                else {
                    if (tq.MatchesAny(SequenceEnders)) {
                        // , - space after simple like "foo , bar"; ) - close of :has()
                        break;
                    }
                }
                if (combinator != 0) {
                    Evaluator right = ParseSimpleSequence();
                    left = Combinator(left, combinator, right);
                }
                else {
                    break;
                }
            }
            return left;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual Evaluator ParseSimpleSequence() {
            // SimpleSequence ::= TypeSelector? ( Hash | Class | Pseudo )*
            Evaluator left = null;
            tq.ConsumeWhitespace();
            // one optional type selector
            if (tq.MatchesWord() || tq.Matches("*|")) {
                left = ByTag();
            }
            else {
                if (tq.MatchChomp('*')) {
                    left = new Evaluator.AllElements();
                }
            }
            // zero or more subclasses (#, ., [)
            while (true) {
                Evaluator right = ParseSubclass();
                if (right != null) {
                    left = And((Evaluator)left, right);
                }
                else {
                    break;
                }
            }
            // no more simple tokens
            if (left == null) {
                throw new Selector.SelectorParseException("Could not parse query '%s': unexpected token at '%s'", query, tq
                    .Remainder());
            }
            return left;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static Evaluator Combinator(Evaluator left, char combinator, Evaluator right) {
            switch (combinator) {
                case '>': {
                    StructuralEvaluator.ImmediateParentRun run = left is StructuralEvaluator.ImmediateParentRun ? (StructuralEvaluator.ImmediateParentRun
                        )left : new StructuralEvaluator.ImmediateParentRun(left);
                    run.Add(right);
                    return run;
                }

                case ' ': {
                    return And(new StructuralEvaluator.Ancestor(left), right);
                }

                case '+': {
                    return And(new StructuralEvaluator.ImmediatePreviousSibling(left), right);
                }

                case '~': {
                    return And(new StructuralEvaluator.PreviousSibling(left), right);
                }

                default: {
                    throw new Selector.SelectorParseException("Unknown combinator '%s'", combinator);
                }
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual Evaluator ParseSubclass() {
            //  Subclass: ID | Class | Attribute | Pseudo
            if (tq.MatchChomp('#')) {
                return ById();
            }
            else {
                if (tq.MatchChomp('.')) {
                    return ByClass();
                }
                else {
                    if (tq.Matches('[')) {
                        return ByAttribute();
                    }
                    else {
                        if (tq.MatchChomp("::")) {
                            return ParseNodeSelector();
                        }
                        else {
                            // ::comment etc
                            if (tq.MatchChomp(':')) {
                                return ParsePseudoSelector();
                            }
                            else {
                                return null;
                            }
                        }
                    }
                }
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Merge two evals into an Or.</summary>
        internal static Evaluator Or(Evaluator left, Evaluator right) {
            if (left is CombiningEvaluator.Or) {
                ((CombiningEvaluator.Or)left).Add(right);
                return left;
            }
            return new CombiningEvaluator.Or(left, right);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Merge two evals into an And.</summary>
        internal static Evaluator And(Evaluator left, Evaluator right) {
            if (left == null) {
                return right;
            }
            if (left is CombiningEvaluator.And) {
                ((CombiningEvaluator.And)left).Add(right);
                return left;
            }
            return new CombiningEvaluator.And(left, right);
        }
//\endcond

        private Evaluator ParsePseudoSelector() {
            String pseudo = tq.ConsumeCssIdentifier();
            switch (pseudo) {
                case "lt": {
                    return new Evaluator.IndexLessThan(ConsumeIndex());
                }

                case "gt": {
                    return new Evaluator.IndexGreaterThan(ConsumeIndex());
                }

                case "eq": {
                    return new Evaluator.IndexEquals(ConsumeIndex());
                }

                case "has": {
                    return Has();
                }

                case "is": {
                    return Is();
                }

                case "contains": {
                    return Contains(false);
                }

                case "containsOwn": {
                    return Contains(true);
                }

                case "containsWholeText": {
                    return ContainsWholeText(false);
                }

                case "containsWholeOwnText": {
                    return ContainsWholeText(true);
                }

                case "containsData": {
                    return ContainsData();
                }

                case "matches": {
                    return Matches(false);
                }

                case "matchesOwn": {
                    return Matches(true);
                }

                case "matchesWholeText": {
                    return MatchesWholeText(false);
                }

                case "matchesWholeOwnText": {
                    return MatchesWholeText(true);
                }

                case "not": {
                    return Not();
                }

                case "nth-child": {
                    return CssNthChild(false, false);
                }

                case "nth-last-child": {
                    return CssNthChild(true, false);
                }

                case "nth-of-type": {
                    return CssNthChild(false, true);
                }

                case "nth-last-of-type": {
                    return CssNthChild(true, true);
                }

                case "first-child": {
                    return new Evaluator.IsFirstChild();
                }

                case "last-child": {
                    return new Evaluator.IsLastChild();
                }

                case "first-of-type": {
                    return new Evaluator.IsFirstOfType();
                }

                case "last-of-type": {
                    return new Evaluator.IsLastOfType();
                }

                case "only-child": {
                    return new Evaluator.IsOnlyChild();
                }

                case "only-of-type": {
                    return new Evaluator.IsOnlyOfType();
                }

                case "empty": {
                    return new Evaluator.IsEmpty();
                }

                case "blank": {
                    return new NodeEvaluator.BlankValue();
                }

                case "root": {
                    return new Evaluator.IsRoot();
                }

                case "matchText": {
                    Evaluator.MatchText matchText = 
                                        // :matchText remains supported until its scheduled removal.
                                        new Evaluator.MatchText();
                    return matchText;
                }

                default: {
                    throw new Selector.SelectorParseException("Could not parse query '%s': unexpected token at '%s'", query, tq
                        .Remainder());
                }
            }
        }

        // ::comment etc
        private Evaluator ParseNodeSelector() {
            String pseudo = tq.ConsumeCssIdentifier();
            inNodeContext = true;
            // Enter node context
            Evaluator left;
            switch (pseudo) {
                case "node": {
                    left = new NodeEvaluator.InstanceType(typeof(Node), pseudo);
                    break;
                }

                case "leafnode": {
                    left = new NodeEvaluator.InstanceType(typeof(LeafNode), pseudo);
                    break;
                }

                case "text": {
                    left = new NodeEvaluator.InstanceType(typeof(TextNode), pseudo);
                    break;
                }

                case "comment": {
                    left = new NodeEvaluator.InstanceType(typeof(Comment), pseudo);
                    break;
                }

                case "data": {
                    left = new NodeEvaluator.InstanceType(typeof(DataNode), pseudo);
                    break;
                }

                case "cdata": {
                    left = new NodeEvaluator.InstanceType(typeof(CDataNode), pseudo);
                    break;
                }

                default: {
                    throw new Selector.SelectorParseException("Could not parse query '%s': unknown node type '::%s'", query, pseudo
                        );
                }
            }
            // Handle following subclasses in node context (like ::comment:contains())
            Evaluator right;
            while ((right = (Evaluator)ParseSubclass()) != null) {
                left = And((Evaluator)left, right);
            }
            inNodeContext = false;
            return left;
        }

        private Evaluator ById() {
            String id = tq.ConsumeCssIdentifier();
            Validate.NotEmpty((String)id);
            return new Evaluator.Id(id);
        }

        private Evaluator ByClass() {
            String className = tq.ConsumeCssIdentifier();
            Validate.NotEmpty((String)className);
            return new Evaluator.Class(iText.Sharpen.Runtime.JavaString.Trim(className));
        }

        private Evaluator ByTag() {
            // todo - these aren't dealing perfectly with case sensitivity. For case sensitive parsers, we should also make
            // the tag in the selector case-sensitive (and also attribute names). But for now, normalize (lower-case) for
            // consistency - both the selector and the element tag
            String tagName = Normalizer.Normalize(tq.ConsumeElementSelector());
            Validate.NotEmpty((String)tagName);
            // namespaces:
            if (tagName.StartsWith("*|", System.StringComparison.Ordinal)) {
                // namespaces: wildcard match equals(tagName) or ending in ":"+tagName
                String plainTag = iText.Sharpen.Runtime.JavaString.SubString(tagName, 2);
                // strip *|
                return new CombiningEvaluator.Or(new Evaluator.Tag(plainTag), new Evaluator.TagEndsWith(":" + plainTag));
            }
            else {
                if (tagName.EndsWith("|*", System.StringComparison.Ordinal)) {
                    // ns|*
                    String ns = iText.Sharpen.Runtime.JavaString.SubString(tagName, 0, tagName.Length - 2) + ":";
                    // strip |*, to ns:
                    return new Evaluator.TagStartsWith(ns);
                }
                else {
                    if (tagName.Contains("|")) {
                        // flip "abc|def" to "abc:def"
                        tagName = tagName.Replace("|", ":");
                    }
                }
            }
            return new Evaluator.Tag(tagName);
        }

        private Evaluator ByAttribute() {
            using (TokenQueue cq = new TokenQueue(tq.ChompBalanced('[', ']'))) {
                return EvaluatorForAttribute(cq);
            }
        }

        private Evaluator EvaluatorForAttribute(TokenQueue cq) {
            String key = cq.ConsumeToAny(AttributeEvals);
            // eq, not, start, end, contain, match, (no val)
            key = Normalizer.Normalize(key);
            Validate.NotEmpty((String)key);
            Validate.IsFalse(key.Equals("abs:"), "Absolute attribute key must have a name");
            cq.ConsumeWhitespace();
            Evaluator eval;
            if (cq.IsEmpty()) {
                if (key.StartsWith("^", System.StringComparison.Ordinal)) {
                    eval = new Evaluator.AttributeStarting(iText.Sharpen.Runtime.JavaString.SubString(key, 1));
                }
                else {
                    if (key.Equals("*")) {
                        // any attribute
                        eval = new Evaluator.AttributeStarting("");
                    }
                    else {
                        eval = new Evaluator.Attribute(key);
                    }
                }
            }
            else {
                if (cq.MatchChomp('=')) {
                    eval = new Evaluator.AttributeWithValue(key, cq.Remainder());
                }
                else {
                    if (cq.MatchChomp("!=")) {
                        eval = new Evaluator.AttributeWithValueNot(key, cq.Remainder());
                    }
                    else {
                        if (cq.MatchChomp("^=")) {
                            eval = new Evaluator.AttributeWithValueStarting(key, cq.Remainder());
                        }
                        else {
                            if (cq.MatchChomp("$=")) {
                                eval = new Evaluator.AttributeWithValueEnding(key, cq.Remainder());
                            }
                            else {
                                if (cq.MatchChomp("*=")) {
                                    eval = new Evaluator.AttributeWithValueContaining(key, cq.Remainder());
                                }
                                else {
                                    if (cq.MatchChomp("~=")) {
                                        eval = new Evaluator.AttributeWithValueMatching(key, Org.Jsoup.Helper.Regex.Compile(cq.Remainder()));
                                    }
                                    else {
                                        throw new Selector.SelectorParseException("Could not parse attribute query '%s': unexpected token at '%s'"
                                            , query, cq.Remainder());
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return eval;
        }

        //pseudo selectors :first-child, :last-child, :nth-child, ...
        private static readonly System.Text.RegularExpressions.Regex NthStepOffset = iText.Sharpen.Runtime.Regex.StringUtil.RegexCompile
            ("(([+-])?(\\d+)?)n(\\s*([+-])?\\s*\\d+)?", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        private static readonly System.Text.RegularExpressions.Regex NthOffset = iText.Sharpen.Runtime.Regex.StringUtil.RegexCompile
            ("([+-])?(\\d+)");

        private Evaluator CssNthChild(bool last, bool ofType) {
            String arg = Normalizer.Normalize(ConsumeParens());
            // arg is like "odd", or "-n+2", within nth-child(odd)
            int step;
            int offset;
            if ("odd".Equals(arg)) {
                step = 2;
                offset = 1;
            }
            else {
                if ("even".Equals(arg)) {
                    step = 2;
                    offset = 0;
                }
                else {
                    iText.Sharpen.Runtime.Regex.Matcher stepOffsetM;
                    iText.Sharpen.Runtime.Regex.Matcher stepM;
                    if ((stepOffsetM = iText.Sharpen.Runtime.Regex.Matcher.Match(NthStepOffset, arg)).Matches()) {
                        if (stepOffsetM.Group(3) != null) {
                            // has digits, like 3n+2 or -3n+2
                            step = Convert.ToInt32(iText.Sharpen.Runtime.JavaString.ReplaceFirst(stepOffsetM.Group(1), "^\\+", ""), System.Globalization.CultureInfo.InvariantCulture
                                );
                        }
                        else {
                            // no digits, might be like n+2, or -n+2. if group(2) == "-", it’s -1;
                            step = "-".Equals(stepOffsetM.Group(2)) ? -1 : 1;
                        }
                        offset = stepOffsetM.Group(4) != null ? Convert.ToInt32(iText.Sharpen.Runtime.JavaString.ReplaceFirst(stepOffsetM
                            .Group(4), "^\\+", ""), System.Globalization.CultureInfo.InvariantCulture) : 0;
                    }
                    else {
                        if ((stepM = iText.Sharpen.Runtime.Regex.Matcher.Match(NthOffset, arg)).Matches()) {
                            step = 0;
                            offset = Convert.ToInt32(iText.Sharpen.Runtime.JavaString.ReplaceFirst(stepM.Group(), "^\\+", ""), System.Globalization.CultureInfo.InvariantCulture
                                );
                        }
                        else {
                            throw new Selector.SelectorParseException("Could not parse nth-index '%s': unexpected format", arg);
                        }
                    }
                }
            }
            return ofType ? (last ? (Evaluator)new Evaluator.IsNthLastOfType(step, offset) : new Evaluator.IsNthOfType
                (step, offset)) : (last ? (Evaluator)new Evaluator.IsNthLastChild(step, offset) : new Evaluator.IsNthChild
                (step, offset));
        }

        private String ConsumeParens() {
            return tq.ChompBalanced('(', ')');
        }

        private int ConsumeIndex() {
            String index = iText.Sharpen.Runtime.JavaString.Trim(ConsumeParens());
            Validate.IsTrue(StringUtil.IsNumeric(index), "Index must be numeric");
            return Convert.ToInt32(index, System.Globalization.CultureInfo.InvariantCulture);
        }

        // pseudo selector :has(el)
        private Evaluator Has() {
            return ParseNested((arg0) => new StructuralEvaluator.Has(arg0), ":has() must have a selector");
        }

        // pseudo selector :is()
        private Evaluator Is() {
            return ParseNested((arg0) => new StructuralEvaluator.IS(arg0), ":is() must have a selector");
        }

        private Evaluator ParseNested(Func<Evaluator, Evaluator> func, String err) {
            Validate.IsTrue(tq.MatchChomp('('), err);
            Evaluator eval = ParseSelectorGroup();
            Validate.IsTrue(tq.MatchChomp(')'), err);
            return func.Invoke(eval);
        }

        // pseudo selector :contains(text), containsOwn(text)
        private Evaluator Contains(bool own) {
            String query = own ? ":containsOwn" : ":contains";
            String searchText = TokenQueue.Unescape(ConsumeParens());
            Validate.NotEmpty((String)searchText, query + "(text) query must not be empty");
            if (inNodeContext) {
                return new NodeEvaluator.ContainsValue(searchText);
            }
            return own ? (Evaluator)new Evaluator.ContainsOwnText(searchText) : new Evaluator.ContainsText(searchText);
        }

        private Evaluator ContainsWholeText(bool own) {
            String query = own ? ":containsWholeOwnText" : ":containsWholeText";
            String searchText = TokenQueue.Unescape(ConsumeParens());
            Validate.NotEmpty((String)searchText, query + "(text) query must not be empty");
            return own ? (Evaluator)new Evaluator.ContainsWholeOwnText(searchText) : new Evaluator.ContainsWholeText(searchText
                );
        }

        // pseudo selector :containsData(data)
        private Evaluator ContainsData() {
            String searchText = TokenQueue.Unescape(ConsumeParens());
            Validate.NotEmpty((String)searchText, ":containsData(text) query must not be empty");
            return new Evaluator.ContainsData(searchText);
        }

        // :matches(regex), matchesOwn(regex)
        private Evaluator Matches(bool own) {
            String query = own ? ":matchesOwn" : ":matches";
            String regex = ConsumeParens();
            // don't unescape, as regex bits will be escaped
            Validate.NotEmpty((String)regex, query + "(regex) query must not be empty");
            Org.Jsoup.Helper.Regex pattern = Org.Jsoup.Helper.Regex.Compile(regex);
            if (inNodeContext) {
                return new NodeEvaluator.MatchesValue(pattern);
            }
            return own ? (Evaluator)new Evaluator.MatchesOwn(pattern) : new Evaluator.Matches(pattern);
        }

        // :matches(regex), matchesOwn(regex)
        private Evaluator MatchesWholeText(bool own) {
            String query = own ? ":matchesWholeOwnText" : ":matchesWholeText";
            String regex = ConsumeParens();
            // don't unescape, as regex bits will be escaped
            Validate.NotEmpty((String)regex, query + "(regex) query must not be empty");
            Org.Jsoup.Helper.Regex pattern = Org.Jsoup.Helper.Regex.Compile(regex);
            return own ? (Evaluator)new Evaluator.MatchesWholeOwnText(pattern) : new Evaluator.MatchesWholeText(pattern
                );
        }

        // :not(selector)
        private Evaluator Not() {
            String subQuery = ConsumeParens();
            Validate.NotEmpty((String)subQuery, ":not(selector) subselect must not be empty");
            return new StructuralEvaluator.Not(Parse(subQuery));
        }

        public override String ToString() {
            return query;
        }

        public virtual void Close() {
            tq.Close();
        }

        void System.IDisposable.Dispose() {
            Close();
        }
    }
}
