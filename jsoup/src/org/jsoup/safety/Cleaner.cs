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
using Org.Jsoup.Select;

namespace Org.Jsoup.Safety {
    /// <summary>
    /// The
    /// <see cref="Safelist"/>
    /// -based HTML cleaner.
    /// </summary>
    /// <remarks>
    /// The
    /// <see cref="Safelist"/>
    /// -based HTML cleaner. Use to ensure that end-user provided HTML contains only the elements and attributes
    /// that you are expecting; no junk, and no cross-site scripting attacks!
    /// <para />
    /// The HTML cleaner parses the input as HTML and then runs it through a safelist, so the output HTML can only contain
    /// HTML that is allowed by the safelist.
    /// 
    /// <para />
    /// It is assumed that the input HTML is a body fragment; the clean methods only pull from the source's body, and the
    /// canned safelists only allow body-contained tags.
    /// 
    /// <para />
    /// Rather than interacting directly with a Cleaner object, generally see the
    /// <c>clean</c>
    /// methods in
    /// <see cref="Org.Jsoup.Jsoup"/>.
    /// 
    /// <para />
    /// A Cleaner may be reused across multiple documents and shared across concurrent threads once its
    /// <see cref="Safelist"/>
    /// has
    /// been configured. The cleaner uses the supplied safelist directly, so later safelist changes affect later cleaning
    /// calls. If you need a variant of an existing configuration, use
    /// <see cref="Safelist.Safelist(Safelist)"/>
    /// to make a copy.
    /// 
    /// </remarks>
    public class Cleaner {
        private readonly Safelist safelist;

        /// <summary>Create a new cleaner, that sanitizes documents using the supplied safelist.</summary>
        /// <param name="safelist">safe-list to clean with</param>
        public Cleaner(Safelist safelist) {
            Validate.NotNull(safelist);
            this.safelist = safelist;
        }

        /// <summary>Creates a new, clean document, from the original dirty document, containing only elements allowed by the safelist.
        ///     </summary>
        /// <remarks>
        /// Creates a new, clean document, from the original dirty document, containing only elements allowed by the safelist.
        /// The original document is not modified. Only elements from the dirty document's <c>body</c> are used. The
        /// OutputSettings of the original document are cloned into the clean document.
        /// </remarks>
        /// <param name="dirtyDocument">Untrusted base document to clean.</param>
        /// <returns>cleaned document.</returns>
        public virtual Document Clean(Document dirtyDocument) {
            Validate.NotNull(dirtyDocument);
            Document clean = Document.CreateShell(dirtyDocument.BaseUri());
            CopySafeNodes(dirtyDocument.Body(), clean.Body());
            clean.GetOutputSettings(dirtyDocument.GetOutputSettings().Clone());
            return clean;
        }

        /// <summary>Determines if the input document's <b>body</b> is valid, against the safelist.</summary>
        /// <remarks>
        /// Determines if the input document's <b>body</b> is valid, against the safelist. It is considered valid if all the
        /// tags and attributes in the input HTML are allowed by the safelist, and that there is no content in the
        /// <c>head</c>.
        /// <para />
        /// This method is intended to be used in a user interface as a validator for user input. Note that regardless of the
        /// output of this method, the input document <b>must always</b> be normalized using a method such as
        /// <see cref="Clean(Org.Jsoup.Nodes.Document)"/>
        /// , and the result of that method used to store or serialize the document before later reuse
        /// such as presentation to end users. This ensures that enforced attributes are set correctly, and that any
        /// differences between how a given browser and how jsoup parses the input HTML are normalized.
        /// 
        /// <para />Example:
        /// <pre>
        /// <c>
        /// Document inputDoc = Jsoup.parse(inputHtml);
        /// Cleaner cleaner = new Cleaner(Safelist.relaxed());
        /// boolean isValid = cleaner.isValid(inputDoc);
        /// Document normalizedDoc = cleaner.clean(inputDoc);
        /// </c>
        /// </pre>
        /// 
        /// </remarks>
        /// <param name="dirtyDocument">document to test</param>
        /// <returns>true if no tags or attributes need to be removed; false if they do</returns>
        public virtual bool IsValid(Document dirtyDocument) {
            Validate.NotNull(dirtyDocument);
            Document clean = Document.CreateShell(dirtyDocument.BaseUri());
            int numDiscarded = CopySafeNodes(dirtyDocument.Body(), clean.Body());
            return numDiscarded == 0 && iText.Sharpen.Runtime.JavaList.IsEmpty(dirtyDocument.Head().ChildNodes());
        }

        // because we only look at the body, but we start from a shell, make sure there's nothing in the head
        /// <summary>Determines if the input document's <b>body HTML</b> is valid, against the safelist.</summary>
        /// <remarks>
        /// Determines if the input document's <b>body HTML</b> is valid, against the safelist. It is considered valid if all
        /// the tags and attributes in the input HTML are allowed by the safelist.
        /// <para />
        /// This method is intended to be used in a user interface as a validator for user input. Note that regardless of the
        /// output of this method, the input document <b>must always</b> be normalized using a method such as
        /// <see cref="Clean(Org.Jsoup.Nodes.Document)"/>
        /// , and the result of that method used to store or serialize the document before later reuse
        /// such as presentation to end users. This ensures that enforced attributes are set correctly, and that any
        /// differences between how a given browser and how jsoup parses the input HTML are normalized.
        /// 
        /// <para />Example:
        /// <pre>
        /// <c>
        /// Document inputDoc = Jsoup.parse(inputHtml);
        /// Cleaner cleaner = new Cleaner(Safelist.relaxed());
        /// boolean isValid = cleaner.isValidBodyHtml(inputHtml);
        /// Document normalizedDoc = cleaner.clean(inputDoc);
        /// </c>
        /// </pre>
        /// 
        /// </remarks>
        /// <param name="bodyHtml">HTML fragment to test</param>
        /// <returns>true if no tags or attributes need to be removed; false if they do</returns>
        public virtual bool IsValidBodyHtml(String bodyHtml) {
            String baseUri = (safelist.PreserveRelativeLinks()) ? SharedConstants.DummyUri : "";
            // fake base URI to allow relative URLs to remain valid
            Document clean = Document.CreateShell(baseUri);
            Document dirty = Document.CreateShell(baseUri);
            ParseErrorList errorList = ParseErrorList.Tracking(1);
            IList<Node> nodes = Org.Jsoup.Parser.Parser.ParseFragment(bodyHtml, dirty.Body(), baseUri, errorList);
            dirty.Body().InsertChildren(0, nodes);
            int numDiscarded = CopySafeNodes(dirty.Body(), clean.Body());
            return numDiscarded == 0 && iText.Sharpen.Runtime.JavaList.IsEmpty(errorList);
        }

        /// <summary>Iterates the input and copies trusted nodes (tags, attributes, text) into the destination.</summary>
        private sealed class CleaningVisitor : NodeVisitor {
//\cond DO_NOT_DOCUMENT
            internal int numDiscarded = 0;
//\endcond

            private readonly Element root;

            private Element destination;

//\cond DO_NOT_DOCUMENT
            // current element to append nodes to
            internal CleaningVisitor(Cleaner _enclosing, Element root, Element destination) {
                this._enclosing = _enclosing;
                this.root = root;
                this.destination = destination;
            }
//\endcond

            public override void Head(Node source, int depth) {
                if (source is Element) {
                    Element sourceEl = (Element)source;
                    if (this._enclosing.safelist.IsSafeTag(sourceEl.NormalName())) {
                        // safe, clone and copy safe attrs
                        Cleaner.ElementMeta meta = this._enclosing.CreateSafeElement(sourceEl);
                        Element destChild = meta.el;
                        this.destination.AppendChild(destChild);
                        this.numDiscarded += meta.numAttribsDiscarded;
                        this.destination = destChild;
                    }
                    else {
                        if (source != this.root) {
                            // not a safe tag, so don't add. don't count root against discarded.
                            this.numDiscarded++;
                        }
                    }
                }
                else {
                    if (source is TextNode) {
                        TextNode sourceText = (TextNode)source;
                        TextNode destText = new TextNode(sourceText.GetWholeText());
                        this.destination.AppendChild(destText);
                    }
                    else {
                        if (source is DataNode && this._enclosing.safelist.IsSafeTag(source.Parent().NormalName())) {
                            DataNode sourceData = (DataNode)source;
                            DataNode destData = new DataNode(sourceData.GetWholeData());
                            this.destination.AppendChild(destData);
                        }
                        else {
                            // else, we don't care about comments, xml proc instructions, etc
                            this.numDiscarded++;
                        }
                    }
                }
            }

            public override void Tail(Node source, int depth) {
                if (source is Element && this._enclosing.safelist.IsSafeTag(source.NormalName())) {
                    this.destination = (Element)((Element)this.destination.Parent());
                }
            }

            private readonly Cleaner _enclosing;
            // would have descended, so pop destination stack
        }

        private int CopySafeNodes(Element source, Element dest) {
            Cleaner.CleaningVisitor cleaningVisitor = new Cleaner.CleaningVisitor(this, source, dest);
            cleaningVisitor.Traverse(source);
            return cleaningVisitor.numDiscarded;
        }

        private Cleaner.ElementMeta CreateSafeElement(Element sourceEl) {
            Element dest = ((Element)sourceEl.ShallowClone());
            // reuses tag, clones attributes and preserves any user data
            String sourceTag = sourceEl.TagName();
            Org.Jsoup.Nodes.Attributes destAttrs = dest.Attributes();
            dest.ClearAttributes();
            // clear all non-internal attributes, ready for safe copy
            int numDiscarded = 0;
            Org.Jsoup.Nodes.Attributes sourceAttrs = sourceEl.Attributes();
            foreach (Org.Jsoup.Nodes.Attribute sourceAttr in sourceAttrs) {
                if (safelist.IsSafeAttribute(sourceTag, sourceEl, sourceAttr)) {
                    // will keep this attr
                    String key = sourceAttr.Key;
                    String value = sourceAttr.Value;
                    if (safelist.ShouldAbsUrl(sourceTag, key)) {
                        // configured to make absolute urls for this key (href)
                        value = sourceEl.AbsUrl(key);
                        if (String.IsNullOrEmpty(value)) {
                            // could not be made abs; leave as-is to allow custom unknown protocols
                            value = sourceAttr.Value;
                        }
                    }
                    Org.Jsoup.Nodes.Range.AttributeRange range = sourceAttrs.SourceRange(key);
                    destAttrs.Put(key, (String)value);
                    NodeInternals.AttributeRange(destAttrs, key, range);
                }
                else {
                    numDiscarded++;
                }
            }
            Org.Jsoup.Nodes.Attributes enforcedAttrs = safelist.GetEnforcedAttributes(sourceTag);
            // special case for <a href rel=nofollow>, only apply to external links:
            if (sourceEl.NameIs("a") && enforcedAttrs.Get("rel").Equals("nofollow")) {
                String href = sourceEl.AbsUrl("href");
                if (!String.IsNullOrEmpty(href)) {
                    try {
                        Uri baseUrl = new Uri(sourceEl.BaseUri());
                        Uri linkUrl = new Uri(href);
                        String baseHost = baseUrl.Host;
                        if (!String.IsNullOrEmpty(baseHost) && iText.Sharpen.Runtime.JavaString.EqualsIgnoreCase(baseHost, linkUrl
                            .Host)) {
                            // same site, so don't set the nofollow
                            enforcedAttrs.Remove("rel");
                        }
                    }
                    catch (UriFormatException) {
                    }
                }
            }
            // apply enforced attributes case-insensitively, so a preserved-case source attr is canonicalized to the enforced key
            foreach (Org.Jsoup.Nodes.Attribute enforcedAttr in enforcedAttrs) {
                destAttrs.RemoveIgnoreCase(enforcedAttr.Key);
                destAttrs.Put(enforcedAttr.Key, (String)enforcedAttr.Value);
            }
            dest.Attributes().AddAll(destAttrs);
            // re-attach, if removed in clear
            return new Cleaner.ElementMeta(dest, numDiscarded);
        }

        private class ElementMeta {
//\cond DO_NOT_DOCUMENT
            internal Element el;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal int numAttribsDiscarded;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal ElementMeta(Element el, int numAttribsDiscarded) {
                this.el = el;
                this.numAttribsDiscarded = numAttribsDiscarded;
            }
//\endcond
        }
    }
}
