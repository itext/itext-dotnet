/*
This file is part of the iText (R) project.
Copyright (c) 1998-2026 Apryse Group NV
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
using iText.StyledXmlParser;
using iText.StyledXmlParser.Node;

namespace iText.StyledXmlParser.Css.Selector.Item {
    /// <summary>
    /// <see cref="ICssSelectorItem"/>
    /// implementation for class selectors.
    /// </summary>
    public class CssClassSelectorItem : ICssSelectorItem {
        /// <summary>The class name.</summary>
        private String className;

        /// <summary>
        /// Creates a new
        /// <see cref="CssClassSelectorItem"/>
        /// instance.
        /// </summary>
        /// <param name="className">the class name</param>
        public CssClassSelectorItem(String className) {
            this.className = className;
        }

        /// <summary>Gets the class name this selector item matches.</summary>
        /// <returns>the class name</returns>
        public virtual String GetClassName() {
            return className;
        }

        /* (non-Javadoc)
        * @see com.itextpdf.styledxmlparser.css.selector.item.ICssSelectorItem#getSpecificity()
        */
        public virtual int GetSpecificity() {
            return CssSpecificityConstants.CLASS_SPECIFICITY;
        }

        /* (non-Javadoc)
        * @see java.lang.Object#toString()
        */
        public override String ToString() {
            return "." + className;
        }

        /* (non-Javadoc)
        * @see com.itextpdf.styledxmlparser.css.selector.item.ICssSelectorItem#matches(com.itextpdf.styledxmlparser.html.node.INode)
        */
        public virtual bool Matches(INode node) {
            if (!(node is IElementNode) || node is ICustomElementNode || node is IDocumentNode) {
                return false;
            }
            IElementNode element = (IElementNode)node;
            foreach (String currClassName in SplitClassNames(element.GetAttribute(CommonAttributeConstants.CLASS))) {
                if (this.className.Equals(currClassName)) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Splits the value of the
        /// <c>class</c>
        /// attribute into the class names.
        /// </summary>
        /// <param name="classAttr">
        /// the value of the
        /// <c>class</c>
        /// attribute
        /// </param>
        /// <returns>
        /// the class names, or an empty array if the attribute is
        /// <see langword="null"/>
        /// or empty
        /// </returns>
        public static String[] SplitClassNames(String classAttr) {
            if (classAttr == null || String.IsNullOrEmpty(classAttr)) {
                return new String[0];
            }
            String[] classNames = iText.Commons.Utils.StringUtil.Split(classAttr, " ");
            for (int i = 0; i < classNames.Length; ++i) {
                classNames[i] = classNames[i].Trim();
            }
            return classNames;
        }
    }
}
