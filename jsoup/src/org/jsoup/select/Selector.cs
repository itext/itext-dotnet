/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using System.Linq;
using Org.Jsoup.Helper;
using Org.Jsoup.Nodes;
using Org.Jsoup.Parser;

namespace Org.Jsoup.Select {
    /// <summary>CSS element selector, that finds elements matching a query.</summary>
    /// <remarks>
    /// CSS element selector, that finds elements matching a query.
    /// <h2>Selector syntax</h2>
    /// <para />
    /// A selector is a chain of simple selectors, separated by combinators. Selectors are <b>case-insensitive</b> (including
    /// against elements, attributes, and attribute values).
    /// 
    /// <para />
    /// The universal selector
    /// <c>*</c>
    /// is implicit when no element selector is supplied (i.e.
    /// <c>.header</c>
    /// and
    /// <c>*.header</c>
    /// are equivalent).
    /// 
    /// <para />You can easily test different selectors using the <a href="https://try.jsoup.org/?utm_source=jsoup&amp;utm_medium=javadoc">Try jsoup online playground</a>.
    /// <style>table.syntax tr td {vertical-align: top; padding-right: 2em; padding-top:0.5em; padding-bottom:0.5em; }
    /// table.syntax tr:hover{background-color: #eee;} table.syntax {border-spacing: 0px 0px;}</style>
    /// <table summary="" class="syntax"><colgroup><col span="1" style="width: 20%;"><col span="1" style="width: 40%;"><col span="1" style="width: 40%;"></colgroup>
    /// <tr><th align="left">Pattern</th><th align="left">Matches</th><th align="left">Example</th></tr>
    /// <tr><td><c>*</c></td><td>any element</td><td><c>*</c></td></tr>
    /// <tr><td><c>tag</c></td><td>elements with the given tag name</td><td><c>div</c></td></tr>
    /// <tr><td><c>*|E</c></td><td>elements of type E in any namespace (including non-namespaced)</td><td><c>*|name</c> finds <c>&lt;dc:name&gt;</c> and <c>&lt;name&gt;</c> elements</td></tr>
    /// <tr><td><c>ns|E</c></td><td>elements of type E in the namespace <i>ns</i></td><td><c>dc|name</c> finds <c>&lt;dc:name&gt;</c> elements</td></tr>
    /// <tr><td><c>ns|*</c></td><td>all elements in the namespace <i>ns</i></td><td><c>dc|*</c> finds <c>&lt;dc:p&gt;</c> and <c>&lt;dc:img&gt;</c>elements</td></tr>
    /// <tr><td><c>#id</c></td><td>elements with attribute ID of "id"</td><td><c>div#wrap</c>, <c>#logo</c></td></tr>
    /// <tr><td><c>.class</c></td><td>elements with a class name of "class"</td><td><c>div.left</c>, <c>.result</c></td></tr>
    /// <tr><td><c>[attr]</c></td><td>elements with an attribute named "attr" (with any value)</td><td><c>a[href]</c>, <c>[title]</c></td></tr>
    /// <tr><td><c>[^attrPrefix]</c></td><td>elements with an attribute name starting with "attrPrefix". Use to find elements with HTML5 datasets</td><td><c>[^data-]</c>, <c>div[^data-]</c></td></tr>
    /// <tr><td><c>[attr=val]</c></td><td>elements with an attribute named "attr", and value equal to "val"</td><td><c>img[width=500]</c>, <c>a[rel=nofollow]</c></td></tr>
    /// <tr><td><c>[attr=&amp;quot;val&amp;quot;]</c></td><td>elements with an attribute named "attr", and value equal to "val"</td><td><c>span[hello="Cleveland"][goodbye="Columbus"]</c>, <c>a[rel=&amp;quot;nofollow&amp;quot;]</c></td></tr>
    /// <tr><td><c>[attr^=valPrefix]</c></td><td>elements with an attribute named "attr", and value starting with "valPrefix"</td><td><c>a[href^=http:]</c></td></tr>
    /// <tr><td><c>[attr$=valSuffix]</c></td><td>elements with an attribute named "attr", and value ending with "valSuffix"</td><td><c>img[src$=.png]</c></td></tr>
    /// <tr><td><c>[attr*=valContaining]</c></td><td>elements with an attribute named "attr", and value containing "valContaining"</td><td><c>a[href*=/search/]</c></td></tr>
    /// <tr><td><c>[attr~=<em>regex</em>]</c></td><td>elements with an attribute named "attr", and value matching the regular expression</td><td><c>img[src~=(?i)\\.(png|jpe?g)]</c></td></tr>
    /// <tr><td><c>[*]</c></td><td>elements with any attribute</td><td><c>p[*]</c> finds <c>p</c> elements that have at least one attribute; <c>p:not([*])</c> finds those with no attributes</td></tr>
    /// <tr><td></td><td>The above may be combined in any order</td><td><c>div.header[title]</c></td></tr>
    /// <tr><td colspan="3"><h3>Combinators</h3></td></tr>
    /// <tr><td><c>E F</c></td><td>an F element descended from an E element</td><td><c>div a</c>, <c>.logo h1</c></td></tr>
    /// <tr><td><c>E
    /// <c>&gt;</c>
    /// F</c></td><td>an F direct child of E</td><td><c>ol
    /// <c>&gt;</c>
    /// li</c></td></tr>
    /// <tr><td><c>E + F</c></td><td>an F element immediately preceded by sibling E</td><td><c>li + li</c>, <c>div.head + div</c></td></tr>
    /// <tr><td><c>E ~ F</c></td><td>an F element preceded by sibling E</td><td><c>h1 ~ p</c></td></tr>
    /// <tr><td><c>E, F, G</c></td><td>all matching elements E, F, or G</td><td><c>a[href], div, h3</c></td></tr>
    /// <tr><td colspan="3"><h3>Pseudo selectors</h3></td></tr>
    /// <tr><td><c>:lt(<em>n</em>)</c></td><td>elements whose sibling index is less than <em>n</em></td><td><c>td:lt(3)</c> finds the first 3 cells of each row</td></tr>
    /// <tr><td><c>:gt(<em>n</em>)</c></td><td>elements whose sibling index is greater than <em>n</em></td><td><c>td:gt(1)</c> finds cells after skipping the first two</td></tr>
    /// <tr><td><c>:eq(<em>n</em>)</c></td><td>elements whose sibling index is equal to <em>n</em></td><td><c>td:eq(0)</c> finds the first cell of each row</td></tr>
    /// <tr><td><c>:has(<em>selector</em>)</c></td><td>elements that contains at least one element matching the <em>selector</em></td><td><c>div:has(p)</c> finds <c>div</c>s that contain <c>p</c> elements.<br /><c>div:has(&gt; a)</c> selects <c>div</c> elements that have at least one direct child <c>a</c> element.<br /><c>section:has(h1, h2)</c> finds <c>section</c> elements that contain a <c>h1</c> or a <c>h2</c> element</td></tr>
    /// <tr><td><c>:is(<em>selector list</em>)</c></td><td>elements that match any of the selectors in the selector list</td><td><c>:is(h1, h2, h3, h4, h5, h6)</c> finds any heading element.<br /><c>:is(section, article) &gt; :is(h1, h2)</c> finds a <c>h1</c> or <c>h2</c> that is a direct child of a <c>section</c> or an <c>article</c></td></tr>
    /// <tr><td><c>:not(<em>selector</em>)</c></td><td>elements that do not match the <em>selector</em>. See also
    /// <see cref="Elements.Not(System.String)"/>
    /// </td><td><c>div:not(.logo)</c> finds all divs that do not have the "logo" class.<para /><c>div:not(:has(div))</c> finds divs that do not contain divs.</td></tr>
    /// <tr><td><c>:contains(<em>text</em>)</c></td><td>elements that contains the specified text. The search is case insensitive. The text may appear in the found element, or any of its descendants. The text is whitespace normalized. <para />To find content that includes parentheses, escape those with a
    /// <c>\</c>
    /// .</td><td><c>p:contains(jsoup)</c> finds p elements containing the text "jsoup".<para />
    /// <c>p:contains(hello \(there\) finds p elements containing the text "Hello (There)"</c>
    /// </td></tr>
    /// <tr><td><c>:containsOwn(<em>text</em>)</c></td><td>elements that directly contain the specified text. The search is case insensitive. The text must appear in the found element, not any of its descendants.</td><td><c>p:containsOwn(jsoup)</c> finds p elements with own text "jsoup".</td></tr>
    /// <tr><td><c>:containsData(<em>data</em>)</c></td><td>elements that contains the specified <em>data</em>. The contents of
    /// <c>script</c>
    /// and
    /// <c>style</c>
    /// elements, and
    /// <c>comment</c>
    /// nodes (etc) are considered data nodes, not text nodes. The search is case insensitive. The data may appear in the found element, or any of its descendants.</td><td><c>script:contains(jsoup)</c> finds script elements containing the data "jsoup".</td></tr>
    /// <tr><td><c>:containsWholeText(<em>text</em>)</c></td><td>elements that contains the specified <b>non-normalized</b> text. The search is case sensitive, and will match exactly against spaces and newlines found in the original input. The text may appear in the found element, or any of its descendants. <para />To find content that includes parentheses, escape those with a
    /// <c>\</c>
    /// .</td><td><c>p:containsWholeText(jsoup\nThe Java HTML Parser)</c> finds p elements containing the text <c>"jsoup\nThe Java HTML Parser"</c> (and not other variations of whitespace or casing, as <c>:contains()</c> would. Note that
    /// <c>br</c>
    /// elements are presented as a newline.</td></tr>
    /// <tr><td><c>:containsWholeOwnText(<em>text</em>)</c></td><td>elements that <b>directly</b> contain the specified <b>non-normalized</b> text. The search is case sensitive, and will match exactly against spaces and newlines found in the original input. The text may appear in the found element, but not in its descendants. <para />To find content that includes parentheses, escape those with a
    /// <c>\</c>
    /// .</td><td><c>p:containsWholeOwnText(jsoup\nThe Java HTML Parser)</c> finds p elements directly containing the text <c>"jsoup\nThe Java HTML Parser"</c> (and not other variations of whitespace or casing, as <c>:contains()</c> would. Note that
    /// <c>br</c>
    /// elements are presented as a newline.</td></tr>
    /// <tr><td><c>:matches(<em>regex</em>)</c></td><td>elements containing <b>whitespace normalized</b> text that matches the specified regular expression. The text may appear in the found element, or any of its descendants.</td><td><c>td:matches(\\d+)</c> finds table cells containing digits. <c>div:matches((?i)login)</c> finds divs containing the text, case insensitively.</td></tr>
    /// <tr><td><c>:matchesWholeText(<em>regex</em>)</c></td><td>elements containing <b>non-normalized</b> whole text that matches the specified regular expression. The text may appear in the found element, or any of its descendants.</td><td><c>td:matchesWholeText(\\s{2,})</c> finds table cells a run of at least two space characters.</td></tr>
    /// <tr><td><c>:matchesWholeOwnText(<em>regex</em>)</c></td><td>elements whose own <b>non-normalized</b> whole text matches the specified regular expression. The text must appear in the found element, not any of its descendants.</td><td><c>td:matchesWholeOwnText(\n\\d+)</c> finds table cells directly containing digits following a neewline.</td></tr>
    /// <tr><td></td><td>The above may be combined in any order and with other selectors</td><td><c>.light:contains(name):eq(0)</c></td></tr>
    /// <tr><td><c>:matchText</c></td><td>treats text nodes as elements, and so allows you to match against and select text nodes.<para /><b>Note</b> that using this selector will modify the DOM, so you may want to
    /// <c>clone</c>
    /// your document before using.<para /><b>Deprecated</b>. This selector is deprecated and will be removed in a future version. Migrate to <c>::textnode</c> using the <c>Element#selectNodes()</c> method instead.</td><td>
    /// <c>p:matchText:firstChild</c>
    /// with input
    /// <c>&lt;p&gt;One&lt;br /&gt;Two&lt;/p&gt;</c>
    /// will return one
    /// <see cref="Org.Jsoup.Nodes.PseudoTextElement"/>
    /// with text "
    /// <c>One</c>
    /// ".</td></tr>
    /// <tr><td colspan="3"><h3>Structural pseudo selectors</h3></td></tr>
    /// <tr><td><c>:root</c></td><td>The element that is the root of the document. In HTML, this is the <c>html</c> element</td><td><c>:root</c></td></tr>
    /// <tr><td><c>:nth-child(<em>a</em>n+<em>b</em>)</c></td><td><para />elements that have <c><em>a</em>n+<em>b</em>-1</c> siblings <b>before</b> it in the document tree, for any positive integer or zero value of <c>n</c>, and has a parent element. For values of <c>a</c> and <c>b</c> greater than zero, this effectively divides the element's children into groups of a elements (the last group taking the remainder), and selecting the <em>b</em>th element of each group. For example, this allows the selectors to address every other row in a table, and could be used to alternate the color of paragraph text in a cycle of four. The <c>a</c> and <c>b</c> values must be integers (positive, negative, or zero). The index of the first child of an element is 1.
    /// Additionally, <c>:nth-child()</c> supports <c>odd</c> and <c>even</c> as arguments. <c>odd</c> is the same as <c>2n+1</c>, and <c>even</c> is the same as <c>2n</c>.</td><td><c>tr:nth-child(2n+1)</c> finds every odd row of a table. <c>:nth-child(10n-1)</c> the 9th, 19th, 29th, etc, element. <c>li:nth-child(5)</c> the 5h li</td></tr>
    /// <tr><td><c>:nth-last-child(<em>a</em>n+<em>b</em>)</c></td><td>elements that have <c><em>a</em>n+<em>b</em>-1</c> siblings <b>after</b> it in the document tree. Otherwise like <c>:nth-child()</c></td><td><c>tr:nth-last-child(-n+2)</c> the last two rows of a table</td></tr>
    /// <tr><td><c>:nth-of-type(<em>a</em>n+<em>b</em>)</c></td><td>pseudo-class notation represents an element that has <c><em>a</em>n+<em>b</em>-1</c> siblings with the same expanded element name <em>before</em> it in the document tree, for any zero or positive integer value of n, and has a parent element</td><td><c>img:nth-of-type(2n+1)</c></td></tr>
    /// <tr><td><c>:nth-last-of-type(<em>a</em>n+<em>b</em>)</c></td><td>pseudo-class notation represents an element that has <c><em>a</em>n+<em>b</em>-1</c> siblings with the same expanded element name <em>after</em> it in the document tree, for any zero or positive integer value of n, and has a parent element</td><td><c>img:nth-last-of-type(2n+1)</c></td></tr>
    /// <tr><td><c>:first-child</c></td><td>elements that are the first child of some other element.</td><td><c>div
    /// <c>&gt;</c>
    /// p:first-child</c></td></tr>
    /// <tr><td><c>:last-child</c></td><td>elements that are the last child of some other element.</td><td><c>ol
    /// <c>&gt;</c>
    /// li:last-child</c></td></tr>
    /// <tr><td><c>:first-of-type</c></td><td>elements that are the first sibling of its type in the list of children of its parent element</td><td><c>dl dt:first-of-type</c></td></tr>
    /// <tr><td><c>:last-of-type</c></td><td>elements that are the last sibling of its type in the list of children of its parent element</td><td><c>tr
    /// <c>&gt;</c>
    /// td:last-of-type</c></td></tr>
    /// <tr><td><c>:only-child</c></td><td>elements that have a parent element and whose parent element have no other element children</td><td></td></tr>
    /// <tr><td><c>:only-of-type</c></td><td> an element that has a parent element and whose parent element has no other element children with the same expanded element name</td><td></td></tr>
    /// <tr><td><c>:empty</c></td><td>elements that contain no child elements or nodes, with the exception of blank text nodes, comments, XML declarations, and doctype declarations. In other words, it matches elements that are effectively empty of meaningful content.</td><td><c>li:not(:empty)</c></td></tr>
    /// <tr><td colspan="3"><h3>Node pseudo selectors</h3></td></tr>
    /// <tr><td colspan="3">These selectors enable matching specific leaf nodes, including Comments, TextNodes. When used with
    /// <see cref="Org.Jsoup.Nodes.Element.Select(System.String)"/>
    /// , these can be used with structural selectors such as <c>:has()</c> to refine which Elements are matched. To retrieve matching Nodes directly, use
    /// <Element>#selectNodes(String)</Element>
    /// .</td></tr>
    /// <tr><td>::node</td><td>Matches any node</td><td></td></tr>
    /// <tr><td>::leafnode</td><td>Matches any leaf-node (this is, a Node which is not an Element)</td><td></td></tr>
    /// <tr><td>::comment</td><td>Matches a Comment node</td><td></td></tr>
    /// <tr><td>::text</td><td>Matches a TextNode</td><td></td></tr>
    /// <tr><td>::data</td><td>Matches a DataNode (e.g. the content of a <c>script</c> or a <c>style</c> element)</td><td></td></tr>
    /// <tr><td>::cdata</td><td>Matches a CDataNode (which are only present in XML)</td><td></td></tr>
    /// <tr><td>::node:contains(text)</td><td>Matches a node that has a (normalized, case-insensitive) value containing <i>text</i>.</td><td><c>::comment:contains(foo bar)</c></td></tr>
    /// <tr><td>::node:matches(regex)</td><td>Matches a node that has a value matching the regex.</td><td><c>::comment:matches(\\d+)</c></td></tr>
    /// <tr><td>::node:blank</td><td>Matches a node that has either no value, or a value of only whitespace.</td><td><c>::comment:not(:blank)</c></td></tr>
    /// </table>
    /// <para />A word on using regular expressions in these selectors: depending on the content of the regex, you will need to quote the pattern using <b><c>Pattern.quote("regex")</c></b> for it to parse correctly through both the selector parser and the regex parser. E.g. <c>String query = "div:matches(" + Pattern.quote(regex) + ");"</c>.
    /// <para /><b>Escaping special characters:</b> to match a tag, ID, or other selector that does not follow the regular CSS syntax, the query must be escaped with the <c>\</c> character. For example, to match by ID
    /// <c>&lt;p id="i.d"&gt;</c>
    /// , use
    /// <c>document.select("#i\\.d")</c>.
    /// </remarks>
    /// <seealso cref="Org.Jsoup.Nodes.Element.Select(System.String)"/>
    /// <seealso cref="Org.Jsoup.Nodes.Element.SelectFirst(System.String)"/>
    /// <seealso cref="Org.Jsoup.Nodes.Element.Select(Evaluator)"/>
    /// <seealso cref="Org.Jsoup.Nodes.Element.SelectNodes(System.String)"/>
    /// <seealso cref="Org.Jsoup.Nodes.Element.SelectNodes{T}(System.String, System.Type{T})"/>
    /// <seealso cref="Elements.Select(System.String)"/>
    /// <seealso cref="Org.Jsoup.Nodes.Element.SelectXpath(System.String)"></seealso>
    public class Selector {
        // not instantiable
        private Selector() {
        }

        /// <summary>Find Elements matching the CSS query.</summary>
        /// <param name="query">CSS selector</param>
        /// <param name="root">root element to descend into</param>
        /// <returns>matching elements, empty if none</returns>
        public static Elements Select(String query, Element root) {
            Validate.NotEmpty((String)query);
            return Select(EvaluatorOf(query), root);
        }

        /// <summary>Find Elements matching the Evaluator.</summary>
        /// <param name="evaluator">CSS Evaluator</param>
        /// <param name="root">root (context) element to start from</param>
        /// <returns>matching elements, empty if none</returns>
        public static Elements Select(Evaluator evaluator, Element root) {
            Validate.NotNull(evaluator);
            Validate.NotNull(root);
            return Collector.Collect(evaluator, root);
        }

        /// <summary>Finds a Stream of elements matching the CSS query.</summary>
        /// <param name="query">CSS selector</param>
        /// <param name="root">root element to descend into</param>
        /// <returns>a Stream of matching elements, empty if none</returns>
        /// <since>1.19.1</since>
        public static IEnumerable<Element> SelectStream(String query, Element root) {
            Validate.NotEmpty((String)query);
            return SelectStream(EvaluatorOf(query), root);
        }

        /// <summary>Finds a Stream of elements matching the evaluator.</summary>
        /// <param name="evaluator">CSS selector</param>
        /// <param name="root">root element to descend into</param>
        /// <returns>matching elements, empty if none</returns>
        /// <since>1.19.1</since>
        public static IEnumerable<Element> SelectStream(Evaluator evaluator, Element root) {
            Validate.NotNull(evaluator);
            Validate.NotNull(root);
            return Collector.Stream(evaluator, root);
        }

        /// <summary>Find elements matching the query, across multiple roots.</summary>
        /// <remarks>
        /// Find elements matching the query, across multiple roots. Elements will be deduplicated (in the case of
        /// overlapping hierarchies).
        /// </remarks>
        /// <param name="query">CSS selector</param>
        /// <param name="roots">root elements to descend into</param>
        /// <returns>matching elements, empty if none</returns>
        public static Elements Select(String query, IEnumerable<Element> roots) {
            Validate.NotEmpty((String)query);
            Validate.NotNull(roots);
            Evaluator evaluator = EvaluatorOf(query);
            Elements elements = new Elements();
            HashSet<Element> seenElements = new HashSet<Element>();
            // dedupe elements by identity, as .equals is ==
            foreach (Element root in roots) {
                iText.Sharpen.Runtime.JavaCollections.ForEach(SelectStream(evaluator, root).Where((arg0) => iText.Sharpen.Runtime.JavaSet.Add
                    (seenElements, arg0)), (arg0) => iText.Sharpen.Runtime.JavaList.Add(elements, arg0));
            }
            return elements;
        }

//\cond DO_NOT_DOCUMENT
        // exclude set. package open so that Elements can implement .not() selector.
        internal static Elements FilterOut(ICollection<Element> elements, ICollection<Element> outs) {
            Elements output = new Elements();
            foreach (Element el in elements) {
                bool found = false;
                foreach (Element @out in outs) {
                    if (el.Equals(@out)) {
                        found = true;
                        break;
                    }
                }
                if (!found) {
                    iText.Sharpen.Runtime.JavaList.Add(output, el);
                }
            }
            return output;
        }
//\endcond

        /// <summary>Find the first Element that matches the query.</summary>
        /// <param name="cssQuery">CSS selector</param>
        /// <param name="root">root element to descend into</param>
        /// <returns>the matching element, or <b>null</b> if none.</returns>
        public static Element SelectFirst(String cssQuery, Element root) {
            Validate.NotEmpty((String)cssQuery);
            return Collector.FindFirst(EvaluatorOf(cssQuery), root);
        }

        /// <summary>Find the first element matching the query, across multiple roots.</summary>
        /// <param name="cssQuery">CSS selector</param>
        /// <param name="roots">root elements to descend into</param>
        /// <returns>
        /// the first matching element, or
        /// <see langword="null"/>
        /// if none
        /// </returns>
        /// <since>1.19.1</since>
        public static Element SelectFirst(String cssQuery, IEnumerable<Element> roots) {
            Validate.NotEmpty((String)cssQuery);
            Validate.NotNull(roots);
            Evaluator evaluator = EvaluatorOf(cssQuery);
            foreach (Element root in roots) {
                Element first = Collector.FindFirst(evaluator, root);
                if (first != null) {
                    return first;
                }
            }
            return null;
        }

        /// <summary>
        /// Given a CSS identifier (such as a tag, ID, or class), escape any CSS special characters that would otherwise not be
        /// valid in a selector.
        /// </summary>
        /// <seealso><a href="https://www.w3.org/tr/cssom-1/#serialize-an-identifier">CSS Object Model, serialize an identifier</a>
        ///     </seealso>
        /// <since>1.20.1</since>
        public static String EscapeCssIdentifier(String @in) {
            return TokenQueue.EscapeCssIdentifier(@in);
        }

        /// <summary>Consume a CSS identifier (ID or class) off the queue.</summary>
        /// <remarks>
        /// Consume a CSS identifier (ID or class) off the queue.
        /// <para />Note: For backwards compatibility this method supports improperly formatted CSS identifiers, e.g.
        /// <c>1</c>
        /// instead
        /// of
        /// <c>\31</c>.
        /// </remarks>
        /// <returns>The unescaped identifier.</returns>
        /// <seealso><a href="https://www.w3.org/tr/css-syntax-3/#consume-name">CSS Syntax Module Level 3, Consume an ident sequence</a>
        ///     </seealso>
        /// <seealso><a href="https://www.w3.org/tr/css-syntax-3/#typedef-ident-token">CSS Syntax Module Level 3, ident-token</a>
        ///     </seealso>
        /// <since>1.20.1</since>
        public static String UnescapeCssIdentifier(String @in) {
            using (TokenQueue tq = new TokenQueue(@in)) {
                return tq.ConsumeCssIdentifier();
            }
        }

        /// <summary>Parse a CSS query into an Evaluator.</summary>
        /// <remarks>
        /// Parse a CSS query into an Evaluator. If you are evaluating the same query repeatedly, it may be more efficient to
        /// parse it once and reuse the Evaluator.
        /// </remarks>
        /// <param name="css">CSS query</param>
        /// <returns>Evaluator</returns>
        /// <seealso cref="Selector">selector query syntax</seealso>
        /// <since>1.21.1</since>
        public static Evaluator EvaluatorOf(String css) {
            return QueryParser.Parse(css);
        }

        public class SelectorParseException : InvalidOperationException {
            public SelectorParseException(String msg)
                : base(msg) {
            }

            public SelectorParseException(String msg, params Object[] msgArgs)
                : base(iText.Sharpen.Runtime.JavaString.Format(msg, msgArgs)) {
            }

            public SelectorParseException(Exception cause, String msg, params Object[] msgArgs)
                : base(iText.Sharpen.Runtime.JavaString.Format(msg, msgArgs), cause) {
            }
        }
    }
}
