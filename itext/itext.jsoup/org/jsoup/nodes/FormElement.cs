/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using Org.Jsoup.Internal;
using Org.Jsoup.Select;

namespace Org.Jsoup.Nodes {
    /// <summary>An HTML Form Element provides ready access to the form fields/controls that are associated with it.
    ///     </summary>
    /// <remarks>
    /// An HTML Form Element provides ready access to the form fields/controls that are associated with it. It also allows a
    /// form to easily be submitted.
    /// </remarks>
    public class FormElement : Element {
        private readonly Org.Jsoup.Select.Elements linkedEls = new Org.Jsoup.Select.Elements();

        // contains form submittable elements that were linked during the parse (and due to parse rules, may no longer be a child of this form)
        private static readonly Evaluator submittable = Selector.EvaluatorOf(StringUtil.Join(SharedConstants.FormSubmitTags
            , ", "));

        /// <summary>Create a new, standalone form element.</summary>
        /// <param name="tag">tag of this element</param>
        /// <param name="baseUri">the base URI</param>
        /// <param name="attributes">initial attributes</param>
        public FormElement(Org.Jsoup.Parser.Tag tag, String baseUri, Org.Jsoup.Nodes.Attributes attributes)
            : base(tag, baseUri, attributes) {
        }

        /// <summary>Get the list of form control elements associated with this form.</summary>
        /// <returns>form controls associated with this element.</returns>
        public virtual Org.Jsoup.Select.Elements Elements() {
            // As elements may have been added or removed from the DOM after parse, prepare a new list that unions them:
            Org.Jsoup.Select.Elements els = Select(submittable);
            // current form children
            foreach (Element linkedEl in linkedEls) {
                if (linkedEl.OwnerDocument() != null && !els.Contains(linkedEl)) {
                    iText.Sharpen.Runtime.JavaList.Add(els, linkedEl);
                }
            }
            // adds previously linked elements, that weren't previously removed from the DOM
            return els;
        }

        /// <summary>Add a form control element to this form.</summary>
        /// <param name="element">form control to add</param>
        /// <returns>this form element, for chaining</returns>
        public virtual Org.Jsoup.Nodes.FormElement AddElement(Element element) {
            iText.Sharpen.Runtime.JavaList.Add(linkedEls, element);
            return this;
        }

        protected internal override void RemoveChild(Node @out) {
            base.RemoveChild(@out);
            linkedEls.Remove(@out);
        }

        public override Node Clone() {
            return (Org.Jsoup.Nodes.FormElement)base.Clone();
        }
    }
}
