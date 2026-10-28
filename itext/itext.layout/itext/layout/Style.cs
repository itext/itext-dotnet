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
using iText.Commons.Internal.Runtime;
using iText.Layout.Properties;

namespace iText.Layout {
    /// <summary>Container object for style properties of an element.</summary>
    /// <remarks>
    /// Container object for style properties of an element. A style can be used as
    /// an effective way to define multiple equal properties to several elements.
    /// Used in
    /// <see cref="iText.Layout.Element.AbstractElement{T}"/>.
    /// The properties set via Style have a lower priority than directly set properties.
    /// For example, if the same property is set directly and added via Style, then,
    /// no matter in which order they are set, the one set directly will be chosen.
    /// </remarks>
    public class Style : ElementPropertyContainer<iText.Layout.Style> {
        public Style() {
        }

        public Style(iText.Layout.Style style) {
            properties.AddAll(style.properties);
        }

        /// <summary>Gets the current left margin width of the element.</summary>
        /// <returns>
        /// the left margin width, as a
        /// <see cref="iText.Layout.Properties.UnitValue"/>
        /// object
        /// </returns>
        public virtual UnitValue GetMarginLeft() {
            return ((UnitValue)this.GetProperty<UnitValue>(Property.MARGIN_LEFT));
        }

        /// <summary>Sets the left margin width of the element.</summary>
        /// <param name="value">the new left margin width</param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetMarginLeft(float value) {
            UnitValue marginUV = UnitValue.CreatePointValue(value);
            SetProperty(Property.MARGIN_LEFT, marginUV);
            return this;
        }

        /// <summary>Gets the current right margin width of the element.</summary>
        /// <returns>
        /// the right margin width, as a
        /// <see cref="iText.Layout.Properties.UnitValue"/>
        /// object
        /// </returns>
        public virtual UnitValue GetMarginRight() {
            return ((UnitValue)this.GetProperty<UnitValue>(Property.MARGIN_RIGHT));
        }

        /// <summary>Sets the right margin width of the element.</summary>
        /// <param name="value">the new right margin width</param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetMarginRight(float value) {
            UnitValue marginUV = UnitValue.CreatePointValue(value);
            SetProperty(Property.MARGIN_RIGHT, marginUV);
            return this;
        }

        /// <summary>Gets the current top margin width of the element.</summary>
        /// <returns>
        /// the top margin width, as a
        /// <see cref="iText.Layout.Properties.UnitValue"/>
        /// object
        /// </returns>
        public virtual UnitValue GetMarginTop() {
            return ((UnitValue)this.GetProperty<UnitValue>(Property.MARGIN_TOP));
        }

        /// <summary>Sets the top margin width of the element.</summary>
        /// <param name="value">the new top margin width</param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetMarginTop(float value) {
            UnitValue marginUV = UnitValue.CreatePointValue(value);
            SetProperty(Property.MARGIN_TOP, marginUV);
            return this;
        }

        /// <summary>Gets the current bottom margin width of the element.</summary>
        /// <returns>
        /// the bottom margin width, as a
        /// <see cref="iText.Layout.Properties.UnitValue"/>
        /// object
        /// </returns>
        public virtual UnitValue GetMarginBottom() {
            return ((UnitValue)this.GetProperty<UnitValue>(Property.MARGIN_BOTTOM));
        }

        /// <summary>Sets the bottom margin width of the element.</summary>
        /// <param name="value">the new bottom margin width</param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetMarginBottom(float value) {
            UnitValue marginUV = UnitValue.CreatePointValue(value);
            SetProperty(Property.MARGIN_BOTTOM, marginUV);
            return this;
        }

        /// <summary>Sets all margins around the element to the same width.</summary>
        /// <param name="commonMargin">the new margin width</param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetMargin(float commonMargin) {
            return SetMargins(commonMargin, commonMargin, commonMargin, commonMargin);
        }

        /// <summary>Sets the margins around the element to a series of new widths.</summary>
        /// <param name="marginTop">the new margin top width</param>
        /// <param name="marginRight">the new margin right width</param>
        /// <param name="marginBottom">the new margin bottom width</param>
        /// <param name="marginLeft">the new margin left width</param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetMargins(float marginTop, float marginRight, float marginBottom, float
             marginLeft) {
            SetMarginTop(marginTop);
            SetMarginRight(marginRight);
            SetMarginBottom(marginBottom);
            SetMarginLeft(marginLeft);
            return this;
        }

        /// <summary>Gets the current left padding width of the element.</summary>
        /// <returns>
        /// the left padding width, as a
        /// <see cref="iText.Layout.Properties.UnitValue"/>
        /// object
        /// </returns>
        public virtual UnitValue GetPaddingLeft() {
            return ((UnitValue)this.GetProperty<UnitValue>(Property.PADDING_LEFT));
        }

        /// <summary>Sets the left padding width of the element.</summary>
        /// <param name="value">the new left padding width</param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetPaddingLeft(float value) {
            UnitValue paddingUV = UnitValue.CreatePointValue(value);
            SetProperty(Property.PADDING_LEFT, paddingUV);
            return this;
        }

        /// <summary>Gets the current right padding width of the element.</summary>
        /// <returns>
        /// the right padding width, as a
        /// <see cref="iText.Layout.Properties.UnitValue"/>
        /// object
        /// </returns>
        public virtual UnitValue GetPaddingRight() {
            return ((UnitValue)this.GetProperty<UnitValue>(Property.PADDING_RIGHT));
        }

        /// <summary>Sets the right padding width of the element.</summary>
        /// <param name="value">the new right padding width</param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetPaddingRight(float value) {
            UnitValue paddingUV = UnitValue.CreatePointValue(value);
            SetProperty(Property.PADDING_RIGHT, paddingUV);
            return this;
        }

        /// <summary>Gets the current top padding width of the element.</summary>
        /// <returns>
        /// the top padding width, as a
        /// <see cref="iText.Layout.Properties.UnitValue"/>
        /// object
        /// </returns>
        public virtual UnitValue GetPaddingTop() {
            return ((UnitValue)this.GetProperty<UnitValue>(Property.PADDING_TOP));
        }

        /// <summary>Sets the top padding width of the element.</summary>
        /// <param name="value">the new top padding width</param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetPaddingTop(float value) {
            UnitValue paddingUV = UnitValue.CreatePointValue(value);
            SetProperty(Property.PADDING_TOP, paddingUV);
            return this;
        }

        /// <summary>Gets the current bottom padding width of the element.</summary>
        /// <returns>
        /// the bottom padding width, as a
        /// <see cref="iText.Layout.Properties.UnitValue"/>
        /// object
        /// </returns>
        public virtual UnitValue GetPaddingBottom() {
            return ((UnitValue)this.GetProperty<UnitValue>(Property.PADDING_BOTTOM));
        }

        /// <summary>Sets the bottom padding width of the element.</summary>
        /// <param name="value">the new bottom padding width</param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetPaddingBottom(float value) {
            UnitValue paddingUV = UnitValue.CreatePointValue(value);
            SetProperty(Property.PADDING_BOTTOM, paddingUV);
            return this;
        }

        /// <summary>Sets all paddings around the element to the same width.</summary>
        /// <param name="commonPadding">the new padding width</param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetPadding(float commonPadding) {
            return SetPaddings(commonPadding, commonPadding, commonPadding, commonPadding);
        }

        /// <summary>Sets the paddings around the element to a series of new widths.</summary>
        /// <param name="paddingTop">the new padding top width</param>
        /// <param name="paddingRight">the new padding right width</param>
        /// <param name="paddingBottom">the new padding bottom width</param>
        /// <param name="paddingLeft">the new padding left width</param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetPaddings(float paddingTop, float paddingRight, float paddingBottom, float
             paddingLeft) {
            SetPaddingTop(paddingTop);
            SetPaddingRight(paddingRight);
            SetPaddingBottom(paddingBottom);
            SetPaddingLeft(paddingLeft);
            return this;
        }

        /// <summary>Sets the vertical alignment of the element.</summary>
        /// <param name="verticalAlignment">the vertical alignment setting</param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetVerticalAlignment(VerticalAlignment? verticalAlignment) {
            SetProperty(Property.VERTICAL_ALIGNMENT, verticalAlignment);
            return this;
        }

        /// <summary>
        /// Sets a ratio which determines in which proportion will word spacing and character spacing
        /// be applied when horizontal alignment is justified.
        /// </summary>
        /// <param name="ratio">
        /// the ratio coefficient. It must be between 0 and 1, inclusive.
        /// It means that <strong>ratio</strong> part of the free space will
        /// be compensated by word spacing, and <strong>1-ratio</strong> part of the free space will
        /// be compensated by character spacing.
        /// If <strong>ratio</strong> is 1, additional character spacing will not be applied.
        /// If <strong>ratio</strong> is 0, additional word spacing will not be applied.
        /// </param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetSpacingRatio(float ratio) {
            SetProperty(Property.SPACING_RATIO, ratio);
            return this;
        }

        /// <summary>
        /// Returns whether the
        /// <see cref="iText.Layout.Element.BlockElement{T}"/>
        /// should be kept together as much
        /// as possible.
        /// </summary>
        /// <returns>
        /// the current value of the
        /// <see cref="iText.Layout.Properties.Property.KEEP_TOGETHER"/>
        /// property
        /// </returns>
        public virtual bool? IsKeepTogether() {
            return ((bool?)this.GetProperty<bool?>(Property.KEEP_TOGETHER));
        }

        /// <summary>
        /// Sets whether the
        /// <see cref="iText.Layout.Element.BlockElement{T}"/>
        /// should be kept together as much
        /// as possible.
        /// </summary>
        /// <param name="keepTogether">
        /// the new value of the
        /// <see cref="iText.Layout.Properties.Property.KEEP_TOGETHER"/>
        /// property
        /// </param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetKeepTogether(bool keepTogether) {
            SetProperty(Property.KEEP_TOGETHER, keepTogether);
            return this;
        }

        /// <summary>Sets the rotation angle in this style.</summary>
        /// <remarks>
        /// Sets the rotation angle in this style.
        /// <para />
        /// The angle is specified in radians. Positive values rotate counter-clockwise,
        /// negative values rotate clockwise.
        /// <para />
        /// When this style is applied to an element, rotation is performed during rendering,
        /// and layout uses a bounding box that encloses the rotated content.
        /// </remarks>
        /// <param name="radAngle">the rotation angle, in radians</param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetRotationAngle(float radAngle) {
            SetProperty(Property.ROTATION_ANGLE, radAngle);
            return this;
        }

        /// <summary>Sets the rotation angle in this style.</summary>
        /// <remarks>
        /// Sets the rotation angle in this style.
        /// <para />
        /// Convenience overload of
        /// <see cref="SetRotationAngle(float)"/>.
        /// </remarks>
        /// <param name="angle">the rotation angle, in radians</param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetRotationAngle(double angle) {
            SetProperty(Property.ROTATION_ANGLE, (float)angle);
            return this;
        }

        /// <summary>Sets a transformation to be applied during rendering.</summary>
        /// <param name="transform">
        /// a
        /// <see cref="iText.Layout.Properties.Transform"/>
        /// describing the sequence of transform operations
        /// (for example, translate, scale, rotate, skew)
        /// </param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetTransform(Transform transform) {
            SetProperty(Property.TRANSFORM, transform);
            return this;
        }

        /// <summary>Sets the width property of the element, measured in points.</summary>
        /// <param name="width">a value measured in points</param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetWidth(float width) {
            SetProperty(Property.WIDTH, UnitValue.CreatePointValue(width));
            return this;
        }

        /// <summary>
        /// Sets the width property of the element with a
        /// <see cref="iText.Layout.Properties.UnitValue"/>.
        /// </summary>
        /// <param name="width">
        /// a
        /// <see cref="iText.Layout.Properties.UnitValue"/>
        /// object
        /// </param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetWidth(UnitValue width) {
            SetProperty(Property.WIDTH, width);
            return this;
        }

        /// <summary>Gets the width property of the element.</summary>
        /// <returns>the width of the element, with a value and a measurement unit.</returns>
        /// <seealso cref="iText.Layout.Properties.UnitValue"/>
        public virtual UnitValue GetWidth() {
            return ((UnitValue)this.GetProperty<UnitValue>(Property.WIDTH));
        }

        /// <summary>
        /// Sets the height property of the element with a
        /// <see cref="iText.Layout.Properties.UnitValue"/>.
        /// </summary>
        /// <param name="height">
        /// a
        /// <see cref="iText.Layout.Properties.UnitValue"/>
        /// object
        /// </param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetHeight(UnitValue height) {
            SetProperty(Property.HEIGHT, height);
            return this;
        }

        /// <summary>Sets the height property the element as a point-value.</summary>
        /// <param name="height">a floating point value for the new height</param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetHeight(float height) {
            UnitValue heightAsUV = UnitValue.CreatePointValue(height);
            SetProperty(Property.HEIGHT, heightAsUV);
            return this;
        }

        /// <summary>Gets the height property of the element.</summary>
        /// <returns>the height of the element, as a floating point value. Null if the property is not present</returns>
        public virtual UnitValue GetHeight() {
            return ((UnitValue)this.GetProperty<UnitValue>(Property.HEIGHT));
        }

        /// <summary>Sets the max height of the element as point-unit value.</summary>
        /// <param name="maxHeight">a floating point value for the new max height</param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetMaxHeight(float maxHeight) {
            UnitValue maxHeightAsUV = UnitValue.CreatePointValue(maxHeight);
            SetProperty(Property.MAX_HEIGHT, maxHeightAsUV);
            return this;
        }

        /// <summary>
        /// Sets the max height property of the element with a
        /// <see cref="iText.Layout.Properties.UnitValue"/>.
        /// </summary>
        /// <param name="maxHeight">
        /// a
        /// <see cref="iText.Layout.Properties.UnitValue"/>
        /// object
        /// </param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetMaxHeight(UnitValue maxHeight) {
            SetProperty(Property.MAX_HEIGHT, maxHeight);
            return this;
        }

        /// <summary>
        /// Sets the min height property of the element with a
        /// <see cref="iText.Layout.Properties.UnitValue"/>.
        /// </summary>
        /// <param name="minHeight">
        /// a
        /// <see cref="iText.Layout.Properties.UnitValue"/>
        /// object
        /// </param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetMinHeight(UnitValue minHeight) {
            SetProperty(Property.MIN_HEIGHT, minHeight);
            return this;
        }

        /// <summary>Sets the min height of the element as point-unit value.</summary>
        /// <param name="minHeight">a floating point value for the new min-height</param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetMinHeight(float minHeight) {
            UnitValue minHeightAsUV = UnitValue.CreatePointValue(minHeight);
            SetProperty(Property.MIN_HEIGHT, minHeightAsUV);
            return this;
        }

        /// <summary>
        /// Sets the max width property of the element with a
        /// <see cref="iText.Layout.Properties.UnitValue"/>.
        /// </summary>
        /// <param name="maxWidth">
        /// a
        /// <see cref="iText.Layout.Properties.UnitValue"/>
        /// object
        /// </param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetMaxWidth(UnitValue maxWidth) {
            SetProperty(Property.MAX_WIDTH, maxWidth);
            return this;
        }

        /// <summary>Sets the max width of the element as point-unit value.</summary>
        /// <param name="maxWidth">a floating point value for the new max-width</param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetMaxWidth(float maxWidth) {
            SetProperty(Property.MAX_WIDTH, UnitValue.CreatePointValue(maxWidth));
            return this;
        }

        /// <summary>
        /// Sets the min width property of the element with a
        /// <see cref="iText.Layout.Properties.UnitValue"/>.
        /// </summary>
        /// <param name="minWidth">
        /// a
        /// <see cref="iText.Layout.Properties.UnitValue"/>
        /// object
        /// </param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetMinWidth(UnitValue minWidth) {
            SetProperty(Property.MIN_WIDTH, minWidth);
            return this;
        }

        /// <summary>Sets the min width of the element as point-unit value.</summary>
        /// <param name="minWidth">a floating point value for the new min-width</param>
        /// <returns>
        /// this
        /// <see cref="Style"/>
        /// instance
        /// </returns>
        public virtual iText.Layout.Style SetMinWidth(float minWidth) {
            SetProperty(Property.MIN_WIDTH, UnitValue.CreatePointValue(minWidth));
            return this;
        }

        /// <summary>Sets the text rise of the element.</summary>
        /// <param name="textRise">the new text rise in points</param>
        /// <returns>this style</returns>
        public virtual iText.Layout.Style SetTextRise(float textRise) {
            SetProperty(Property.TEXT_RISE, textRise);
            return (iText.Layout.Style)(Object)this;
        }
    }
}
