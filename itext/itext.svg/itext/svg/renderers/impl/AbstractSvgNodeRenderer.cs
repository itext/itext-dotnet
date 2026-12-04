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
using System.Collections.Generic;
using iText.Commons.Internal.Runtime;
using iText.Commons.Logs;
using iText.Commons.Utils;
using iText.Kernel.Colors;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using iText.Kernel.Pdf.Extgstate;
using iText.Kernel.Pdf.Xobject;
using iText.Kernel.Utils;
using iText.Layout.Properties;
using iText.StyledXmlParser.Css;
using iText.StyledXmlParser.Css.Parse;
using iText.StyledXmlParser.Css.Util;
using iText.StyledXmlParser.Css.Validate;
using iText.Svg;
using iText.Svg.Css;
using iText.Svg.Css.Impl;
using iText.Svg.Logs;
using iText.Svg.Renderers;
using iText.Svg.Utils;

namespace iText.Svg.Renderers.Impl {
    /// <summary>
    /// <see cref="iText.Svg.Renderers.ISvgNodeRenderer"/>
    /// abstract implementation.
    /// </summary>
    public abstract class AbstractSvgNodeRenderer : ISvgNodeRenderer {
        private static readonly MarkerVertexType[] MARKER_VERTEX_TYPES = new MarkerVertexType[] { MarkerVertexType
            .MARKER_START, MarkerVertexType.MARKER_MID, MarkerVertexType.MARKER_END };

        private static readonly LazyLogger LOGGER = new LazyLogger(typeof(AbstractSvgNodeRenderer));

        /// <summary>Map that contains attributes and styles used for drawing operations.</summary>
        protected internal IDictionary<String, String> attributesAndStyles;

//\cond DO_NOT_DOCUMENT
        internal bool doFill = false;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal bool doStroke = false;
//\endcond

        private ISvgNodeRenderer parent;

        private AbstractSvgNodeRenderer.FillProperties fillProperties;

        private AbstractSvgNodeRenderer.StrokeProperties strokeProperties;

        public virtual void SetParent(ISvgNodeRenderer parent) {
            this.parent = parent;
        }

        public virtual ISvgNodeRenderer GetParent() {
            return parent;
        }

        public virtual void SetAttributesAndStyles(IDictionary<String, String> attributesAndStyles) {
            this.attributesAndStyles = attributesAndStyles;
        }

        public virtual String GetAttribute(String key) {
            return attributesAndStyles.Get(key);
        }

        /// <summary>
        /// Retrieves the property value for a given key name or default if the property value is
        /// <see langword="null"/>
        /// or missing.
        /// </summary>
        /// <param name="key">the name of the property to search for</param>
        /// <param name="defaultValue">
        /// the default value to be returned if the property is
        /// <see langword="null"/>
        /// or missing
        /// </param>
        /// <returns>
        /// the value for this key, or
        /// <paramref name="defaultValue"/>
        /// </returns>
        public virtual String GetAttributeOrDefault(String key, String defaultValue) {
            String rawValue = GetAttribute(key);
            return rawValue != null ? rawValue : defaultValue;
        }

        public virtual void SetAttribute(String key, String value) {
            if (this.attributesAndStyles == null) {
                this.attributesAndStyles = new Dictionary<String, String>();
            }
            this.attributesAndStyles.Put(key, value);
        }

        public virtual IDictionary<String, String> GetAttributeMapCopy() {
            Dictionary<String, String> copy = new Dictionary<String, String>();
            if (attributesAndStyles == null) {
                return copy;
            }
            copy.AddAll(attributesAndStyles);
            return copy;
        }

        /// <summary>
        /// Applies transformations set to this object, if any, and delegates the drawing of this element and its children
        /// to the
        /// <see cref="DoDraw(iText.Svg.Renderers.SvgDrawContext)">doDraw</see>
        /// method.
        /// </summary>
        /// <param name="context">the object that knows the place to draw this element and maintains its state</param>
        public void Draw(SvgDrawContext context) {
            PdfCanvas currentCanvas = context.GetCurrentCanvas();
            if (this.attributesAndStyles != null) {
                if (IsHidden()) {
                    return;
                }
                String transformString = this.attributesAndStyles.Get(SvgConstants.Attributes.TRANSFORM);
                if (transformString != null && !String.IsNullOrEmpty(transformString)) {
                    AffineTransform transformation = TransformUtils.ParseTransform(transformString);
                    if (!transformation.IsIdentity()) {
                        currentCanvas.ConcatMatrix(transformation);
                        if (GetParentClipPath() != null) {
                            context.GetClippingElementTransform().Concatenate(transformation);
                        }
                    }
                }
                if (attributesAndStyles.ContainsKey(SvgConstants.Attributes.ID)) {
                    context.AddUsedId(attributesAndStyles.Get(SvgConstants.Attributes.ID));
                }
            }
            SetFillAndStrokePropertiesIfNeeded(context);
            if (!DrawWithMask(context) && !DrawInClipPath(context) && !DrawOpacityMask(context, fillProperties, strokeProperties
                )) {
                PreDraw(context);
                DoDraw(context);
                PostDraw(context);
            }
            if (attributesAndStyles.ContainsKey(SvgConstants.Attributes.ID)) {
                context.RemoveUsedId(attributesAndStyles.Get(SvgConstants.Attributes.ID));
            }
        }

        /// <summary>Method to see if a certain renderer can use fill.</summary>
        /// <returns>true if the renderer can use fill</returns>
        protected internal virtual bool CanElementFill() {
            return true;
        }

        /// <summary>Method to see if the renderer can create a viewport</summary>
        /// <returns>true if the renderer can construct a viewport</returns>
        public virtual bool CanConstructViewPort() {
            return false;
        }

        /// <summary>Return font-size of the current element in px.</summary>
        /// <remarks>
        /// Return font-size of the current element in px.
        /// <para />
        /// This method is deprecated in favour of
        /// <see cref="GetCurrentFontSize(iText.Svg.Renderers.SvgDrawContext)"/>
        /// because
        /// current one can't support relative values (em, rem) and those can't be resolved without
        /// <see cref="iText.Svg.Renderers.SvgDrawContext"/>.
        /// </remarks>
        /// <returns>absolute value of font-size</returns>
        [Obsolete]
        public virtual float GetCurrentFontSize() {
            return GetCurrentFontSize(new SvgDrawContext(null, null));
        }

        /// <summary>Return font-size of the current element in px.</summary>
        /// <param name="context">draw context from which root font size can be extracted</param>
        /// <returns>absolute value of font-size</returns>
        public virtual float GetCurrentFontSize(SvgDrawContext context) {
            String fontSizeAttribute = GetAttribute(SvgConstants.Attributes.FONT_SIZE);
            if (CssTypesValidationUtils.IsRemValue(fontSizeAttribute)) {
                return CssDimensionParsingUtils.ParseRelativeValue(fontSizeAttribute, context.GetCssContext().GetRootFontSize
                    ());
            }
            if (CssTypesValidationUtils.IsEmValue(fontSizeAttribute) && GetParent() != null && GetParent() is AbstractSvgNodeRenderer
                ) {
                return CssDimensionParsingUtils.ParseRelativeValue(fontSizeAttribute, ((AbstractSvgNodeRenderer)GetParent(
                    )).GetCurrentFontSize(context));
            }
            return CssDimensionParsingUtils.ParseAbsoluteFontSize(fontSizeAttribute);
        }

        // TODO DEVSIX-9984 Fix the link being lowercase in C#
        /// <summary>Gets the viewbox from the first parent element which can define it.</summary>
        /// <remarks>
        /// Gets the viewbox from the first parent element which can define it.
        /// <para />
        /// See <a href="https://svgwg.org/svg2-draft/coords.html#establishinganewsvgviewport">SVG specification</a>
        /// to find which elements can define a viewbox.
        /// </remarks>
        /// <param name="context">draw context from which fallback viewbox can be extracted</param>
        /// <returns>
        /// the viewbox or
        /// <see langword="null"/>
        /// if the element doesn't have parent which can define the viewbox
        /// </returns>
        public virtual Rectangle GetCurrentViewBox(SvgDrawContext context) {
            // According to https://svgwg.org/svg2-draft/coords.html#EstablishingANewSVGViewport: "For historical reasons,
            // the ‘pattern’ and ‘marker’ elements do not create a new viewport, despite accepting a ‘viewBox’ attribute".
            // So get viewbox only from symbol and svg elements
            if (this is AbstractContainerSvgNodeRenderer) {
                float[] viewBoxValues = SvgCssUtils.ParseViewBox(this);
                if (viewBoxValues == null || viewBoxValues.Length < SvgConstants.Values.VIEWBOX_VALUES_NUMBER) {
                    Rectangle currentViewPort = context.GetCurrentViewPort();
                    viewBoxValues = new float[] { 0, 0, currentViewPort.GetWidth(), currentViewPort.GetHeight() };
                }
                return new Rectangle(viewBoxValues[0], viewBoxValues[1], viewBoxValues[2], viewBoxValues[3]);
            }
            else {
                if (GetParent() is AbstractSvgNodeRenderer) {
                    return ((AbstractSvgNodeRenderer)GetParent()).GetCurrentViewBox(context);
                }
                else {
                    // From iText this line isn't reachable, in custom renderer tree fallback to context's view port
                    return context.GetCurrentViewPort();
                }
            }
        }

        /// <summary>
        /// Make a deep copy of the styles and attributes of this renderer
        /// Helper method for deep copying logic
        /// </summary>
        /// <param name="deepCopy">renderer to insert the deep copied attributes into</param>
        protected internal virtual void DeepCopyAttributesAndStyles(ISvgNodeRenderer deepCopy) {
            IDictionary<String, String> stylesDeepCopy = new Dictionary<String, String>();
            if (this.attributesAndStyles != null) {
                stylesDeepCopy.AddAll(this.attributesAndStyles);
                deepCopy.SetAttributesAndStyles(stylesDeepCopy);
            }
        }

        /// <summary>Draws this element to a canvas-like object maintained in the context.</summary>
        /// <param name="context">the object that knows the place to draw this element and maintains its state</param>
        protected internal abstract void DoDraw(SvgDrawContext context);

//\cond DO_NOT_DOCUMENT
        internal virtual String[] RetrieveAlignAndMeet() {
            String meetOrSlice = SvgConstants.Values.MEET;
            String align = SvgConstants.Values.DEFAULT_ASPECT_RATIO;
            String preserveAspectRatioValue = this.attributesAndStyles.Get(SvgConstants.Attributes.PRESERVE_ASPECT_RATIO
                );
            // TODO: DEVSIX-3923 remove normalization (.toLowerCase)
            if (preserveAspectRatioValue == null) {
                preserveAspectRatioValue = this.attributesAndStyles.Get(StringNormalizer.ToLowerCase(SvgConstants.Attributes
                    .PRESERVE_ASPECT_RATIO));
            }
            if (this.attributesAndStyles.ContainsKey(SvgConstants.Attributes.PRESERVE_ASPECT_RATIO) || this.attributesAndStyles
                .ContainsKey(StringNormalizer.ToLowerCase(SvgConstants.Attributes.PRESERVE_ASPECT_RATIO))) {
                IList<String> aspectRatioValuesSplitValues = SvgCssUtils.SplitValueList(preserveAspectRatioValue);
                align = StringNormalizer.ToLowerCase(aspectRatioValuesSplitValues[0]);
                if (aspectRatioValuesSplitValues.Count > 1) {
                    meetOrSlice = StringNormalizer.ToLowerCase(aspectRatioValuesSplitValues[1]);
                }
            }
            if (this is MarkerSvgNodeRenderer && !SvgConstants.Values.NONE.Equals(align) && SvgConstants.Values.MEET.Equals
                (meetOrSlice)) {
                // Browsers do not correctly display markers with 'meet' option in the preserveAspectRatio attribute.
                // The Chrome, IE, and Firefox browsers set the align value to 'xMinYMin' regardless of the actual align.
                align = SvgConstants.Values.XMIN_YMIN;
            }
            return new String[] { align, meetOrSlice };
        }
//\endcond

        /// <summary>Check if this renderer should draw the element based on its attributes (e.g. visibility/display)</summary>
        /// <returns>true if element won't be drawn, false otherwise</returns>
        protected internal virtual bool IsHidden() {
            return this.attributesAndStyles != null && (CommonCssConstants.NONE.Equals(this.attributesAndStyles.Get(CommonCssConstants
                .DISPLAY)) || CommonCssConstants.HIDDEN.Equals(this.attributesAndStyles.Get(CommonCssConstants.VISIBILITY
                )));
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>
        /// Gets parent
        /// <see cref="ClipPathSvgNodeRenderer"/>
        /// if it exists or
        /// <see langword="null"/>
        /// otherwise.
        /// </summary>
        /// <returns>
        /// the parent
        /// <see cref="ClipPathSvgNodeRenderer"/>
        /// or
        /// <see langword="null"/>
        /// otherwise
        /// </returns>
        internal virtual ClipPathSvgNodeRenderer GetParentClipPath() {
            if (this is ClipPathSvgNodeRenderer) {
                return (ClipPathSvgNodeRenderer)this;
            }
            if (GetParent() == null) {
                return null;
            }
            if (GetParent() is AbstractSvgNodeRenderer) {
                return ((AbstractSvgNodeRenderer)GetParent()).GetParentClipPath();
            }
            return null;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>
        /// Applies non-scaling-stroke vector-effect to this renderer by concatenating all transformations applied
        /// from the top level of the svg to the current one, inverting it and applying to the current canvas.
        /// </summary>
        /// <param name="context">the SVG draw context</param>
        /// <returns>
        /// the transformation that was inverted and applied to this renderer
        /// to achieve non-scaling-stroke vector-effect
        /// </returns>
        internal virtual AffineTransform ApplyNonScalingStrokeTransform(SvgDrawContext context) {
            AffineTransform transform = null;
            bool isNonScalingStroke = doStroke && SvgConstants.Values.NONE_SCALING_STROKE.Equals(GetAttribute(SvgConstants.Attributes
                .VECTOR_EFFECT));
            if (isNonScalingStroke) {
                transform = context.GetConcatenatedTransform();
                try {
                    context.GetCurrentCanvas().ConcatMatrix(transform.CreateInverse());
                }
                catch (NoninvertibleTransformException) {
                    LOGGER.Warn(() => SvgLogMessageConstant.NON_INVERTIBLE_TRANSFORMATION_MATRIX_FOR_NON_SCALING_STROKE);
                    transform = null;
                }
            }
            return transform;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Calculate the transformation for the viewport based on the context.</summary>
        /// <remarks>
        /// Calculate the transformation for the viewport based on the context. Only used by elements that can create
        /// viewports
        /// </remarks>
        /// <param name="context">the SVG draw context</param>
        /// <returns>the transformation that needs to be applied to this renderer</returns>
        internal virtual AffineTransform CalculateViewPortTranslation(SvgDrawContext context) {
            Rectangle viewPort = context.GetCurrentViewPort();
            AffineTransform transform;
            transform = AffineTransform.GetTranslateInstance(viewPort.GetX(), viewPort.GetY());
            return transform;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Operations to be performed after drawing the element.</summary>
        /// <remarks>
        /// Operations to be performed after drawing the element.
        /// This includes filling, stroking.
        /// </remarks>
        /// <param name="context">the svg draw context</param>
        internal virtual void PostDraw(SvgDrawContext context) {
            if (this is ISvgTextNodeRenderer) {
                // Text rendering is performed via layout, which takes the responsibility for clipping, filling, stroking
                return;
            }
            if (this.attributesAndStyles != null) {
                PdfCanvas currentCanvas = context.GetCurrentCanvas();
                // fill-rule
                if (GetParentClipPath() == null) {
                    if (doFill && CanElementFill()) {
                        String fillRuleRawValue = GetAttribute(SvgConstants.Attributes.FILL_RULE);
                        DoStrokeOrFill(fillRuleRawValue, currentCanvas);
                    }
                    else {
                        if (doStroke) {
                            currentCanvas.Stroke();
                        }
                        else {
                            currentCanvas.EndPath();
                        }
                    }
                }
                else {
                    if (SvgConstants.Values.FILL_RULE_EVEN_ODD.EqualsIgnoreCase(this.GetAttribute(SvgConstants.Attributes.CLIP_RULE
                        ))) {
                        currentCanvas.EoClip();
                    }
                    else {
                        currentCanvas.Clip();
                    }
                    currentCanvas.EndPath();
                }
                // Marker drawing
                if (this is IMarkerCapable) {
                    foreach (MarkerVertexType markerVertexType in MARKER_VERTEX_TYPES) {
                        if (attributesAndStyles.ContainsKey(markerVertexType.ToString())) {
                            ((IMarkerCapable)this).DrawMarker(context, markerVertexType);
                        }
                    }
                }
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>
        /// Do stroke or fill based on
        /// <c>doFill/doStroke</c>
        /// fields.
        /// </summary>
        /// <param name="fillRuleRawValue">fill rule attribute value.</param>
        /// <param name="currentCanvas">current canvas to draw on.</param>
        internal virtual void DoStrokeOrFill(String fillRuleRawValue, PdfCanvas currentCanvas) {
            if (SvgConstants.Values.FILL_RULE_EVEN_ODD.EqualsIgnoreCase(fillRuleRawValue)) {
                if (doStroke) {
                    currentCanvas.EoFillStroke();
                }
                else {
                    currentCanvas.EoFill();
                }
            }
            else {
                if (doStroke) {
                    // TODO DEVSIX-8854 Draw SVG elements with transparent stroke in 2 steps
                    currentCanvas.FillStroke();
                }
                else {
                    currentCanvas.Fill();
                }
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Operations to perform before drawing an element.</summary>
        /// <remarks>
        /// Operations to perform before drawing an element.
        /// This includes setting stroke color and width, fill color.
        /// </remarks>
        /// <param name="context">the svg draw context</param>
        internal virtual void PreDraw(SvgDrawContext context) {
            SetFillAndStrokePropertiesIfNeeded(context);
            ApplyFillAndStrokeProperties(fillProperties, strokeProperties, context);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void ApplyFillAndStrokeProperties(AbstractSvgNodeRenderer.FillProperties fillProperties, 
            AbstractSvgNodeRenderer.StrokeProperties strokeProperties, SvgDrawContext context) {
            PdfExtGState opacityGraphicsState = new PdfExtGState();
            PdfCanvas currentCanvas = context.GetCurrentCanvas();
            if (fillProperties != null) {
                Color fillColor = context.IsRenderingLuminosityMask() ? ColorUtils.ToDeviceGrayForSvgLuminanceMode(fillProperties
                    .GetColor()) : fillProperties.GetColor();
                currentCanvas.SetFillColor(fillColor);
                if (!CssUtils.CompareFloats(fillProperties.GetOpacity(), 1F)) {
                    opacityGraphicsState.SetFillOpacity(fillProperties.GetOpacity());
                }
            }
            if (strokeProperties != null) {
                if (strokeProperties.GetLineDashParameters() != null) {
                    SvgStrokeParameterConverter.PdfLineDashParameters lineDashParameters = strokeProperties.GetLineDashParameters
                        ();
                    currentCanvas.SetLineDash(lineDashParameters.GetDashArray(), lineDashParameters.GetDashPhase());
                }
                // As default value for stroke is 'none' we should not set it in case value obtaining fails
                if (strokeProperties.GetColor() != null) {
                    Color strokeColor = context.IsRenderingLuminosityMask() ? ColorUtils.ToDeviceGrayForSvgLuminanceMode(strokeProperties
                        .GetColor()) : strokeProperties.GetColor();
                    currentCanvas.SetStrokeColor(strokeColor);
                }
                currentCanvas.SetLineWidth(strokeProperties.GetWidth());
                currentCanvas.SetLineCapStyle(strokeProperties.GetLineCapStyle());
                currentCanvas.SetLineJoinStyle(strokeProperties.GetLineJoinStyle());
                if (strokeProperties.GetLineJoinStyle() == PdfCanvasConstants.LineJoinStyle.MITER) {
                    currentCanvas.SetMiterLimit(strokeProperties.GetMiterLimit());
                }
                if (!CssUtils.CompareFloats(strokeProperties.GetOpacity(), 1F)) {
                    // TODO DEVSIX-8854 Draw SVG elements with transparent stroke in 2 steps
                    opacityGraphicsState.SetStrokeOpacity(strokeProperties.GetOpacity());
                }
            }
            if (!opacityGraphicsState.GetPdfObject().IsEmpty()) {
                currentCanvas.SetExtGState(opacityGraphicsState);
            }
        }
//\endcond

        /// <summary>Parse x-axis length value.</summary>
        /// <remarks>
        /// Parse x-axis length value.
        /// If this method is called and there is no view port in
        /// <see cref="iText.Svg.Renderers.SvgDrawContext"/>
        /// , a default current viewport
        /// will be created. This can happen if svg is created manually
        /// (not through
        /// <see cref="iText.Svg.Element.SvgImage"/>
        /// or
        /// <see cref="iText.Svg.Xobject.SvgImageXObject"/>
        /// )
        /// and don't have
        /// <see cref="PdfRootSvgNodeRenderer"/>
        /// as its parent.
        /// </remarks>
        /// <param name="length">
        /// 
        /// <see cref="System.String"/>
        /// length for parsing
        /// </param>
        /// <param name="context">
        /// current
        /// <see cref="iText.Svg.Renderers.SvgDrawContext"/>
        /// instance
        /// </param>
        /// <returns>absolute length in points</returns>
        protected internal virtual float ParseHorizontalLength(String length, SvgDrawContext context) {
            return SvgCssUtils.ParseAbsoluteHorizontalLength(this, length, 0.0F, context);
        }

        /// <summary>Parse y-axis length value.</summary>
        /// <remarks>
        /// Parse y-axis length value.
        /// If this method is called and there is no view port in
        /// <see cref="iText.Svg.Renderers.SvgDrawContext"/>
        /// , a default current viewport
        /// will be created. This can happen if svg is created manually
        /// (not through
        /// <see cref="iText.Svg.Element.SvgImage"/>
        /// or
        /// <see cref="iText.Svg.Xobject.SvgImageXObject"/>
        /// )
        /// and don't have
        /// <see cref="PdfRootSvgNodeRenderer"/>
        /// as its parent.
        /// </remarks>
        /// <param name="length">
        /// 
        /// <see cref="System.String"/>
        /// length for parsing
        /// </param>
        /// <param name="context">
        /// current
        /// <see cref="iText.Svg.Renderers.SvgDrawContext"/>
        /// instance
        /// </param>
        /// <returns>absolute length in points</returns>
        protected internal virtual float ParseVerticalLength(String length, SvgDrawContext context) {
            return SvgCssUtils.ParseAbsoluteVerticalLength(this, length, 0.0F, context);
        }

        /// <summary>Parse length attributes.</summary>
        /// <remarks>
        /// Parse length attributes.
        /// <para />
        /// This method is deprecated and
        /// <see cref="iText.Svg.Utils.SvgCssUtils.ParseAbsoluteLength(AbstractSvgNodeRenderer, System.String, float, float, iText.Svg.Renderers.SvgDrawContext)
        ///     "/>
        /// should
        /// be used instead.
        /// </remarks>
        /// <param name="length">
        /// 
        /// <see cref="System.String"/>
        /// for parsing
        /// </param>
        /// <param name="percentBaseValue">the value on which percent length is based on</param>
        /// <param name="defaultValue">default value if length is not recognized</param>
        /// <param name="context">
        /// current
        /// <see cref="iText.Svg.Renderers.SvgDrawContext"/>
        /// </param>
        /// <returns>absolute value in points</returns>
        [Obsolete]
        protected internal virtual float ParseAbsoluteLength(String length, float percentBaseValue, float defaultValue
            , SvgDrawContext context) {
            return SvgCssUtils.ParseAbsoluteLength(this, length, percentBaseValue, defaultValue, context);
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Draws this element in a clipped context, routing through the deferred opacity path if needed.</summary>
        /// <param name="context">the SVG draw context</param>
        internal virtual void DrawAsClippedElement(SvgDrawContext context) {
            // Exclude container renderers from deferred paint handling. Branch renderers (like <g> or <use>) should not
            // create soft masks themselves.
            // Also exclude images as fill/stroke (and opacity mask) are unapplicable for them.
            bool renderOpacityMask = !(this is AbstractBranchSvgNodeRenderer) && !(this is UseSvgNodeRenderer) && !(this
                 is ImageSvgNodeRenderer) && !(this is ISvgTextNodeRenderer) && ((fillProperties != null && fillProperties
                .HasOpacityMaskColor()) || (strokeProperties != null && strokeProperties.HasOpacityMaskColor()));
            if (renderOpacityMask) {
                RenderDeferredPaints(context, fillProperties, strokeProperties);
            }
            else {
                PreDraw(context);
                DoDraw(context);
                PostDraw(context);
            }
        }
//\endcond

        private void SetFillAndStrokePropertiesIfNeeded(SvgDrawContext context) {
            if (fillProperties == null && strokeProperties == null && GetParentClipPath() == null) {
                fillProperties = CalculateFillProperties(context);
                strokeProperties = CalculateStrokeProperties(context);
            }
            doFill = fillProperties != null && CanElementFill();
            doStroke = strokeProperties != null;
        }

        private TransparentColor GetColorFromAttributeValue(SvgDrawContext context, String rawColorValue, float objectBoundingBoxMargin
            , float parentOpacity) {
            if (rawColorValue == null) {
                return null;
            }
            if (CommonCssConstants.CURRENTCOLOR.Equals(StringNormalizer.ToLowerCase(rawColorValue))) {
                rawColorValue = GetAttributeOrDefault(CommonCssConstants.COLOR, "black");
            }
            CssDeclarationValueTokenizer tokenizer = new CssDeclarationValueTokenizer(rawColorValue);
            CssDeclarationValueTokenizer.Token token = tokenizer.GetNextValidToken();
            if (token == null) {
                return null;
            }
            String tokenValue = token.GetValue();
            bool isUrlInvalid = false;
            bool paintServerResolvedWithoutColor = false;
            if (tokenValue.StartsWith("url(") && tokenValue.EndsWith(")")) {
                String normalizedName = tokenValue.JSubstring(4, tokenValue.Length - 1).Trim();
                normalizedName = CssUtils.ExtractUnquotedString(normalizedName);
                if (normalizedName.StartsWith("#")) {
                    Color resolvedColor = null;
                    normalizedName = normalizedName.Substring(1);
                    ISvgNodeRenderer colorRenderer = context.GetNamedObject(normalizedName);
                    if (colorRenderer is AbstractSvgNodeRenderer && ((AbstractSvgNodeRenderer)colorRenderer).IsHidden()) {
                        colorRenderer = null;
                    }
                    if (colorRenderer is ISvgPaintServer) {
                        if (colorRenderer.GetParent() == null) {
                            colorRenderer.SetParent(this);
                        }
                        Rectangle objectBoundingBox = GetObjectBoundingBox(context);
                        resolvedColor = ((ISvgPaintServer)colorRenderer).CreateColor(context, objectBoundingBox, objectBoundingBoxMargin
                            , parentOpacity);
                        paintServerResolvedWithoutColor = colorRenderer is AbstractGradientSvgNodeRenderer && resolvedColor == null;
                    }
                    if (resolvedColor != null) {
                        return new TransparentColor(resolvedColor);
                    }
                    if (colorRenderer == null) {
                        isUrlInvalid = true;
                    }
                }
                else {
                    //we don't support those, but we need to make fill transparent anyway in such a case
                    isUrlInvalid = true;
                }
                //try to get next token to work the same as for the local url values
                token = tokenizer.GetNextValidToken();
            }
            else {
                if (tokenValue.StartsWith("url(") && !tokenValue.Contains(" ")) {
                    //for cases like url\([\w\d]+ browser treats them as urls, but url\([\w\d]+\s[\w\d]+ are not
                    isUrlInvalid = true;
                    token = tokenizer.GetNextValidToken();
                }
            }
            // may become null after function parsing and reading the 2nd token
            if (token != null) {
                String value = token.GetValue();
                if (!SvgConstants.Values.NONE.EqualsIgnoreCase(value)) {
                    if (!CssDeclarationValidationMaster.CheckDeclaration(new CssDeclaration(CommonCssConstants.COLOR, value))) {
                        return new TransparentColor(new DeviceRgb(0.0F, 0.0F, 0.0F), 1.0F);
                    }
                    TransparentColor result = CssDimensionParsingUtils.ParseColor(value);
                    return new TransparentColor(result.GetColor(), result.GetOpacity() * parentOpacity);
                }
            }
            if (isUrlInvalid || paintServerResolvedWithoutColor) {
                return new TransparentColor(ColorConstants.BLACK, 0.0F);
            }
            return null;
        }

        private float GetOpacityByAttributeName(String attributeName, float generalOpacity) {
            float opacity = generalOpacity;
            String opacityStr = GetAttribute(attributeName);
            if (opacityStr != null && !SvgConstants.Values.NONE.EqualsIgnoreCase(opacityStr)) {
                float opacityValue;
                if (CssTypesValidationUtils.IsPercentageValue(opacityStr)) {
                    opacityValue = CssDimensionParsingUtils.ParseRelativeValue(opacityStr, 1F);
                }
                else {
                    if (CssTypesValidationUtils.IsNumber(opacityStr)) {
                        opacityValue = (float)(float)CssDimensionParsingUtils.ParseFloat(opacityStr);
                    }
                    else {
                        opacityValue = 1;
                    }
                }
                opacity *= opacityValue;
            }
            return opacity;
        }

        private bool DrawInClipPath(SvgDrawContext context) {
            if (attributesAndStyles == null) {
                return false;
            }
            if (attributesAndStyles.ContainsKey(SvgConstants.Attributes.CLIP_PATH)) {
                String clipPathName = attributesAndStyles.Get(SvgConstants.Attributes.CLIP_PATH);
                ISvgNodeRenderer template = context.GetNamedObject(NormalizeLocalUrlName(clipPathName));
                if (template is ClipPathSvgNodeRenderer) {
                    // Clone template to avoid muddying the state.
                    ClipPathSvgNodeRenderer clipPath = (ClipPathSvgNodeRenderer)template.CreateDeepCopy();
                    if (clipPath.IsHidden()) {
                        return false;
                    }
                    // Resolve parent inheritance.
                    SvgNodeRendererInheritanceResolver.ApplyInheritanceToSubTree(this, clipPath, context.GetCssContext());
                    clipPath.SetClippedRenderer(this);
                    clipPath.Draw(context);
                    return true;
                }
            }
            return false;
        }

        private bool DrawWithMask(SvgDrawContext context) {
            if (attributesAndStyles == null) {
                return false;
            }
            String maskName = attributesAndStyles.Get(SvgConstants.Attributes.MASK);
            String normalizedMaskValue = CssUtils.NormalizeCssProperty(maskName);
            if (maskName == null || SvgConstants.Values.NONE.Equals(normalizedMaskValue) || CommonCssConstants.INHERIT
                .Equals(normalizedMaskValue)) {
                return false;
            }
            String normalizedMaskName = NormalizeLocalUrlName(maskName);
            ISvgNodeRenderer template = context.GetNamedObject(normalizedMaskName);
            if (!(template is MaskSvgNodeRenderer)) {
                LOGGER.Warn(() => MessageFormatUtil.Format(SvgLogMessageConstant.INVALID_MASK_REFERENCE, maskName));
                return false;
            }
            if (context.IsCurrentMaskId(normalizedMaskName)) {
                return false;
            }
            // Clone template to avoid muddying the state.
            MaskSvgNodeRenderer mask = (MaskSvgNodeRenderer)template.CreateDeepCopy();
            SvgNodeRendererInheritanceResolver.ApplyInheritanceToSubTree(template.GetParent(), mask, context.GetCssContext
                ());
            mask.DrawMaskedObject(this, context, normalizedMaskName);
            return true;
        }

        private String NormalizeLocalUrlName(String name) {
            String normalizedName = SvgTextUtil.FilterReferenceValue(name);
            normalizedName = CssUtils.ExtractUnquotedString(normalizedName);
            return normalizedName.Trim();
        }

        private float GetOpacity() {
            float result = 1F;
            String opacityValue = GetAttribute(SvgConstants.Attributes.OPACITY);
            if (opacityValue != null && !SvgConstants.Values.NONE.EqualsIgnoreCase(opacityValue)) {
                result = float.Parse(opacityValue, System.Globalization.CultureInfo.InvariantCulture);
            }
            if (parent != null && parent is AbstractSvgNodeRenderer) {
                result *= ((AbstractSvgNodeRenderer)parent).GetOpacity();
            }
            return result;
        }

        private AbstractSvgNodeRenderer.FillProperties CalculateFillProperties(SvgDrawContext context) {
            float generalOpacity = GetOpacity();
            String fillRawValue = GetAttributeOrDefault(SvgConstants.Attributes.FILL, "black");
            this.doFill = !SvgConstants.Values.NONE.EqualsIgnoreCase(fillRawValue);
            if (doFill && CanElementFill()) {
                float fillOpacity = GetOpacityByAttributeName(SvgConstants.Attributes.FILL_OPACITY, generalOpacity);
                Color fillColor = null;
                TransparentColor transparentColor = GetColorFromAttributeValue(context, fillRawValue, 0, fillOpacity);
                if (transparentColor != null) {
                    fillColor = transparentColor.GetColor();
                    fillOpacity = transparentColor.GetOpacity();
                }
                // set default if no color has been parsed
                if (fillColor == null) {
                    fillColor = ColorConstants.BLACK;
                }
                return new AbstractSvgNodeRenderer.FillProperties(fillOpacity, fillColor);
            }
            return null;
        }

        private AbstractSvgNodeRenderer.StrokeProperties CalculateStrokeProperties(SvgDrawContext context) {
            String strokeRawValue = GetAttributeOrDefault(SvgConstants.Attributes.STROKE, SvgConstants.Values.NONE);
            if (!SvgConstants.Values.NONE.EqualsIgnoreCase(strokeRawValue)) {
                String strokeWidthRawValue = GetAttribute(SvgConstants.Attributes.STROKE_WIDTH);
                float strokeWidth = -1;
                if (strokeWidthRawValue != null) {
                    strokeWidth = ParseHorizontalLength(strokeWidthRawValue, context);
                }
                if (strokeWidth < 0) {
                    // Default: 1 px = 0,75 pt
                    strokeWidth = 0.75f;
                }
                float generalOpacity = GetOpacity();
                float strokeOpacity = GetOpacityByAttributeName(SvgConstants.Attributes.STROKE_OPACITY, generalOpacity);
                Color strokeColor = null;
                TransparentColor transparentColor = GetColorFromAttributeValue(context, strokeRawValue, (float)((double)strokeWidth
                     / 2.0), strokeOpacity);
                if (transparentColor != null) {
                    strokeColor = transparentColor.GetColor();
                    strokeOpacity = transparentColor.GetOpacity();
                }
                String strokeDashArrayRawValue = GetAttribute(SvgConstants.Attributes.STROKE_DASHARRAY);
                String strokeDashOffsetRawValue = GetAttribute(SvgConstants.Attributes.STROKE_DASHOFFSET);
                SvgStrokeParameterConverter.PdfLineDashParameters lineDashParameters = SvgStrokeParameterConverter.ConvertStrokeDashParameters
                    (strokeDashArrayRawValue, strokeDashOffsetRawValue, GetCurrentFontSize(context), context);
                int lineCap = SvgStrokeParameterConverter.ConvertStrokeLineCapStyle(GetAttribute(SvgConstants.Attributes.STROKE_LINECAP
                    ));
                int lineJoin = SvgStrokeParameterConverter.ConvertStrokeLineJoinStyle(GetAttribute(SvgConstants.Attributes
                    .STROKE_LINEJOIN));
                float miterLimit = SvgStrokeParameterConverter.ConvertStrokeMiterLimit(GetAttribute(SvgConstants.Attributes
                    .STROKE_MITERLIMIT));
                if (strokeWidth > 0) {
                    doStroke = true;
                    return new AbstractSvgNodeRenderer.StrokeProperties(strokeColor, strokeWidth, strokeOpacity, lineDashParameters
                        , lineCap, lineJoin, miterLimit);
                }
            }
            return null;
        }

        private bool DrawOpacityMask(SvgDrawContext context, AbstractSvgNodeRenderer.FillProperties fillProperties
            , AbstractSvgNodeRenderer.StrokeProperties strokeProperties) {
            // Exclude container renderers from deferred paint handling. Branch renderers (like <g> or <use>) should not
            // create soft masks themselves.
            // Also exclude images as fill/stroke (and opacity mask) are unapplicable for them.
            // Text is drawn via layout so text elements apply their opacity masks themselves when the text chunk is drawn
            if (this is AbstractBranchSvgNodeRenderer || this is UseSvgNodeRenderer || this is ImageSvgNodeRenderer ||
                 this is ISvgTextNodeRenderer) {
                return false;
            }
            bool renderOpacityMask = (fillProperties != null && fillProperties.HasOpacityMaskColor()) || (strokeProperties
                 != null && strokeProperties.HasOpacityMaskColor());
            if (renderOpacityMask) {
                RenderDeferredPaints(context, fillProperties, strokeProperties);
            }
            return renderOpacityMask;
        }

        private void RenderDeferredPaints(SvgDrawContext context, AbstractSvgNodeRenderer.FillProperties fillProperties
            , AbstractSvgNodeRenderer.StrokeProperties strokeProperties) {
            if (fillProperties != null && CanElementFill()) {
                RenderSinglePaintOperation(context, fillProperties, null);
            }
            if (strokeProperties != null) {
                RenderSinglePaintOperation(context, null, strokeProperties);
            }
        }

        private void RenderSinglePaintOperation(SvgDrawContext context, AbstractSvgNodeRenderer.FillProperties fillProperties
            , AbstractSvgNodeRenderer.StrokeProperties strokeProperties) {
            if (fillProperties == null && strokeProperties == null) {
                return;
            }
            PdfCanvas currentCanvas = context.GetCurrentCanvas();
            Rectangle drawArea = GetDrawAreaForOpacityMask(context, strokeProperties);
            PdfFormXObject contentForm = CreateForm(drawArea, context, currentCanvas, CreateOpaqueContentFill(fillProperties
                ), CreateOpaqueContentStroke(strokeProperties), false);
            PdfFormXObject opacityMaskForm = CreateForm(drawArea, context, currentCanvas, CreateOpacityMaskFill(fillProperties
                ), CreateOpacityMaskStroke(strokeProperties), true);
            currentCanvas.SaveState();
            currentCanvas.SetExtGState(MaskSvgNodeRenderer.CreateSoftMaskExtGState(opacityMaskForm, PdfName.Luminosity
                ));
            currentCanvas.AddXObjectAt(contentForm, drawArea.GetX(), drawArea.GetY());
            currentCanvas.RestoreState();
        }

        private Rectangle GetDrawAreaForOpacityMask(SvgDrawContext context, AbstractSvgNodeRenderer.StrokeProperties
             strokeProperties) {
            Rectangle objectBoundingBox = GetObjectBoundingBox(context);
            if (objectBoundingBox == null) {
                return null;
            }
            float margin = 0F;
            if (strokeProperties != null) {
                margin = strokeProperties.GetWidth() / 2F;
                if (strokeProperties.GetLineJoinStyle() == PdfCanvasConstants.LineJoinStyle.MITER) {
                    margin *= strokeProperties.GetMiterLimit();
                }
            }
            return new Rectangle(objectBoundingBox.GetX() - margin, objectBoundingBox.GetY() - margin, objectBoundingBox
                .GetWidth() + 2 * margin, objectBoundingBox.GetHeight() + 2 * margin);
        }

        private PdfFormXObject CreateForm(Rectangle drawArea, SvgDrawContext context, PdfCanvas currentCanvas, AbstractSvgNodeRenderer.FillProperties
             fillProperties, AbstractSvgNodeRenderer.StrokeProperties strokeProperties, bool isOpacityMask) {
            PdfFormXObject form = new PdfFormXObject(drawArea);
            PdfTransparencyGroup group = new PdfTransparencyGroup();
            if (isOpacityMask) {
                group.SetColorSpace(PdfName.DeviceGray);
            }
            else {
                group.SetIsolated(true);
            }
            form.SetGroup(group);
            PdfCanvas formCanvas = new PdfCanvas(form, currentCanvas.GetDocument());
            context.PushCanvas(formCanvas);
            try {
                formCanvas.Rectangle(drawArea);
                formCanvas.Clip();
                formCanvas.EndPath();
                DrawForm(context, fillProperties, strokeProperties);
            }
            finally {
                context.PopCanvas();
            }
            return form;
        }

        private void DrawForm(SvgDrawContext context, AbstractSvgNodeRenderer.FillProperties fillProperties, AbstractSvgNodeRenderer.StrokeProperties
             strokeProperties) {
            AbstractSvgNodeRenderer copy = (AbstractSvgNodeRenderer)CreateDeepCopy();
            copy.SetParent(GetParent());
            copy.fillProperties = fillProperties;
            copy.strokeProperties = strokeProperties;
            // Remove clip-path and transform from the form copy because the canvas already has the clip applied
            // and the form content is rendered directly in the form coordinates
            if (copy.attributesAndStyles != null) {
                copy.attributesAndStyles.JRemove(SvgConstants.Attributes.CLIP_PATH);
                copy.attributesAndStyles.JRemove(SvgConstants.Attributes.TRANSFORM);
            }
            copy.Draw(context);
        }

        private static AbstractSvgNodeRenderer.FillProperties CreateOpaqueContentFill(AbstractSvgNodeRenderer.FillProperties
             fillProperties) {
            return fillProperties == null ? null : new AbstractSvgNodeRenderer.FillProperties(1F, fillProperties.GetColor
                ());
        }

        private static AbstractSvgNodeRenderer.StrokeProperties CreateOpaqueContentStroke(AbstractSvgNodeRenderer.StrokeProperties
             strokeProperties) {
            return strokeProperties == null ? null : new AbstractSvgNodeRenderer.StrokeProperties(strokeProperties.GetColor
                (), strokeProperties.GetWidth(), 1F, strokeProperties.GetLineDashParameters(), strokeProperties.GetLineCapStyle
                (), strokeProperties.GetLineJoinStyle(), strokeProperties.GetMiterLimit());
        }

        private static AbstractSvgNodeRenderer.FillProperties CreateOpacityMaskFill(AbstractSvgNodeRenderer.FillProperties
             fillProperties) {
            if (fillProperties == null) {
                return null;
            }
            Color opacityColor = fillProperties.HasOpacityMaskColor() ? fillProperties.GetOpacityMaskColor() : new DeviceGray
                (fillProperties.GetOpacity());
            return new AbstractSvgNodeRenderer.FillProperties(1F, opacityColor);
        }

        private static AbstractSvgNodeRenderer.StrokeProperties CreateOpacityMaskStroke(AbstractSvgNodeRenderer.StrokeProperties
             strokeProperties) {
            if (strokeProperties == null) {
                return null;
            }
            Color opacityColor = strokeProperties.HasOpacityMaskColor() ? strokeProperties.GetOpacityMaskColor() : new 
                DeviceGray(strokeProperties.GetOpacity());
            return new AbstractSvgNodeRenderer.StrokeProperties(opacityColor, strokeProperties.GetWidth(), 1F, strokeProperties
                .GetLineDashParameters(), strokeProperties.GetLineCapStyle(), strokeProperties.GetLineJoinStyle(), strokeProperties
                .GetMiterLimit());
        }

//\cond DO_NOT_DOCUMENT
        internal sealed class FillProperties {
//\cond DO_NOT_DOCUMENT
            internal readonly float opacity;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal readonly Color color;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal readonly Color opacityMaskColor;
//\endcond

            public FillProperties(float opacity, Color color) {
                this.opacity = opacity;
                if (color is GradientColor) {
                    this.color = ((GradientColor)color).GetColor();
                    this.opacityMaskColor = ((GradientColor)color).GetOpacityColor();
                }
                else {
                    this.color = color;
                    this.opacityMaskColor = null;
                }
            }

//\cond DO_NOT_DOCUMENT
            internal float GetOpacity() {
                return opacity;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal Color GetColor() {
                return color;
            }
//\endcond

            public Color GetOpacityMaskColor() {
                return opacityMaskColor;
            }

            public bool HasOpacityMaskColor() {
                return opacityMaskColor != null;
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal sealed class StrokeProperties {
//\cond DO_NOT_DOCUMENT
            internal readonly Color color;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal readonly float width;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal readonly float opacity;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal readonly Color opacityMaskColor;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal readonly SvgStrokeParameterConverter.PdfLineDashParameters lineDashParameters;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal readonly int lineCapStyle;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal readonly int lineJoinStyle;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal readonly float miterLimit;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal StrokeProperties(Color color, float width, float opacity, SvgStrokeParameterConverter.PdfLineDashParameters
                 lineDashParameters, int lineCapStyle, int lineJoinStyle, float miterLimit) {
                if (color is GradientColor) {
                    this.color = ((GradientColor)color).GetColor();
                    this.opacityMaskColor = ((GradientColor)color).GetOpacityColor();
                }
                else {
                    this.color = color;
                    this.opacityMaskColor = null;
                }
                this.width = width;
                this.opacity = opacity;
                this.lineDashParameters = lineDashParameters;
                this.lineCapStyle = lineCapStyle;
                this.lineJoinStyle = lineJoinStyle;
                this.miterLimit = miterLimit;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal Color GetColor() {
                return color;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal float GetWidth() {
                return width;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal float GetOpacity() {
                return opacity;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal Color GetOpacityMaskColor() {
                return opacityMaskColor;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal bool HasOpacityMaskColor() {
                return opacityMaskColor != null;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal SvgStrokeParameterConverter.PdfLineDashParameters GetLineDashParameters() {
                return lineDashParameters;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal int GetLineCapStyle() {
                return lineCapStyle;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal int GetLineJoinStyle() {
                return lineJoinStyle;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal float GetMiterLimit() {
                return miterLimit;
            }
//\endcond
        }
//\endcond

        public abstract ISvgNodeRenderer CreateDeepCopy();

        public abstract Rectangle GetObjectBoundingBox(SvgDrawContext arg1);
    }
}
