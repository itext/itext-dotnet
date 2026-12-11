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
using System.IO;
using iText.Commons.Internal.Runtime;
using iText.Commons.Utils;
using iText.IO.Font;
using iText.IO.Font.Constants;
using iText.IO.Util;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Data;
using iText.Kernel.Pdf.Canvas.Parser.Listener;
using iText.Test;
using iText.Test.Attributes;

namespace iText.Kernel.Font {
    [NUnit.Framework.Category("UnitTest")]
    public class PdfType1FontTest : ExtendedITextTest {
        private static readonly String FONTS_FOLDER = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/kernel/fonts/";

        [NUnit.Framework.Test]
        public virtual void StandardFontWithoutFontDescriptorTest() {
            PdfFont font = PdfFontFactory.CreateFont(CreateFontDictionary(PdfName.Type1, StandardFonts.HELVETICA));
            NUnit.Framework.Assert.IsTrue(font is PdfType1Font);
            NUnit.Framework.Assert.IsTrue(((PdfType1Font)font).IsBuiltInFont());
            NUnit.Framework.Assert.IsFalse(font.GetFontProgram() is DocType1Font);
        }

        [NUnit.Framework.Test]
        [LogMessage(iText.IO.Logs.IoLogMessageConstant.FONT_DICTIONARY_WITH_NO_FONT_DESCRIPTOR)]
        [LogMessage(iText.IO.Logs.IoLogMessageConstant.FONT_DICTIONARY_WITH_NO_WIDTHS)]
        public virtual void AfmPathAsBaseFontIsNotOpenedTest() {
            String afmPath = GetLoadableFontPath("cmr10.afm");
            AssertFontProgramIsNotLoadedFrom(PdfName.Type1, afmPath);
        }

        [NUnit.Framework.Test]
        [LogMessage(iText.IO.Logs.IoLogMessageConstant.FONT_DICTIONARY_WITH_NO_FONT_DESCRIPTOR)]
        [LogMessage(iText.IO.Logs.IoLogMessageConstant.FONT_DICTIONARY_WITH_NO_WIDTHS)]
        public virtual void PfmFileUrlAsBaseFontIsNotOpenedTest() {
            String pfmUrl = UrlUtil.GetFileUriString(GetLoadableFontPath("cmr10.pfm"));
            AssertLoadableFontProgram(pfmUrl);
            AssertFontProgramIsNotLoadedFrom(PdfName.Type1, pfmUrl);
        }

        [NUnit.Framework.Test]
        [LogMessage(iText.IO.Logs.IoLogMessageConstant.FONT_DICTIONARY_WITH_NO_FONT_DESCRIPTOR)]
        [LogMessage(iText.IO.Logs.IoLogMessageConstant.FONT_DICTIONARY_WITH_NO_WIDTHS)]
        public virtual void MmType1FontWithAfmPathAsBaseFontIsNotOpenedTest() {
            // MMType1 font dictionaries are handled by PdfType1Font as well
            String afmPath = GetLoadableFontPath("cmr10.afm");
            AssertFontProgramIsNotLoadedFrom(PdfName.MMType1, afmPath);
        }

        [NUnit.Framework.Test]
        [LogMessage(iText.IO.Logs.IoLogMessageConstant.FONT_DICTIONARY_WITH_NO_FONT_DESCRIPTOR)]
        public virtual void AfmPathAsBaseFontIsNotOpenedOnContentProcessingTest() {
            String afmPath = GetLoadableFontPath("cmr10.afm");
            PdfDictionary fontDictionary = CreateFontDictionary(PdfName.Type1, afmPath);
            // cmr10.afm defines width 500 for 'a', the document defines a different one
            int documentWidth = 777;
            fontDictionary.Put(PdfName.FirstChar, new PdfNumber('a'));
            fontDictionary.Put(PdfName.LastChar, new PdfNumber('a'));
            fontDictionary.Put(PdfName.Widths, new PdfArray(new int[] { documentWidth }));
            PdfDictionary fonts = new PdfDictionary();
            fonts.Put(new PdfName("F1"), fontDictionary);
            PdfDictionary resourcesDictionary = new PdfDictionary();
            resourcesDictionary.Put(PdfName.Font, fonts);
            PdfType1FontTest.FontCollectingListener listener = new PdfType1FontTest.FontCollectingListener();
            new PdfCanvasProcessor(listener).ProcessContent("BT /F1 12 Tf (a) Tj ET".GetBytes(iText.Commons.Utils.EncodingUtil.ISO_8859_1
                ), new PdfResources(resourcesDictionary));
            NUnit.Framework.Assert.AreEqual(1, listener.GetFonts().Count);
            FontProgram fontProgram = listener.GetFonts()[0].GetFontProgram();
            NUnit.Framework.Assert.IsTrue(fontProgram is DocType1Font);
            NUnit.Framework.Assert.AreEqual(documentWidth, fontProgram.GetGlyphByCode('a').GetWidth());
        }

        [NUnit.Framework.Test]
        public virtual void GetType1FontReturnsNullForNonStandardNameTest() {
            // The helper itself must not open a file, regardless of checks done by its callers
            String afmPath = GetLoadableFontPath("cmr10.afm");
            NUnit.Framework.Assert.IsNull(DocType1Font.GetType1Font(afmPath, FontEncoding.CreateFontEncoding(PdfEncodings
                .WINANSI)));
        }

        /// <summary>
        /// Asserts that a font dictionary without a font descriptor and with the given name as BaseFont
        /// gets a font program built from the dictionary only, i.e. the name was not used to load a font program.
        /// </summary>
        private static void AssertFontProgramIsNotLoadedFrom(PdfName subtype, String baseFont) {
            PdfFont font = PdfFontFactory.CreateFont(CreateFontDictionary(subtype, baseFont));
            NUnit.Framework.Assert.IsTrue(font is PdfType1Font);
            NUnit.Framework.Assert.IsTrue(font.GetFontProgram() is DocType1Font);
            NUnit.Framework.Assert.IsFalse(((PdfType1Font)font).IsBuiltInFont());
            NUnit.Framework.Assert.AreEqual(baseFont, font.GetFontProgram().GetFontNames().GetFontName());
            // cmr10 metrics would give a non-zero width, a font without widths and descriptor has none
            NUnit.Framework.Assert.AreEqual(0, font.GetFontProgram().GetGlyphByCode('a').GetWidth());
        }

        /// <summary>
        /// Returns an absolute path of a test font and checks that it can be loaded as a font program,
        /// so that tests can't pass just because the file wasn't found.
        /// </summary>
        private static String GetLoadableFontPath(String fileName) {
            String path = new FileInfo(FONTS_FOLDER + fileName).FullName;
            NUnit.Framework.Assert.IsTrue(FileUtil.FileExists(path), "Test font is not found: " + path);
            AssertLoadableFontProgram(path);
            return path;
        }

        private static void AssertLoadableFontProgram(String fontPath) {
            NUnit.Framework.Assert.IsNotNull(FontProgramFactory.CreateFont(fontPath, false));
        }

        private static PdfDictionary CreateFontDictionary(PdfName subtype, String baseFont) {
            PdfDictionary fontDictionary = new PdfDictionary();
            fontDictionary.Put(PdfName.Type, PdfName.Font);
            fontDictionary.Put(PdfName.Subtype, subtype);
            fontDictionary.Put(PdfName.BaseFont, new PdfName(baseFont));
            return fontDictionary;
        }

        private class FontCollectingListener : IEventListener {
            private readonly IList<PdfFont> fonts = new List<PdfFont>();

            public virtual void EventOccurred(IEventData data, EventType type) {
                if (type == EventType.RENDER_TEXT) {
                    fonts.Add(((TextRenderInfo)data).GetFont());
                }
            }

            public virtual ICollection<EventType> GetSupportedEvents() {
                return JavaCollectionsUtil.Singleton(EventType.RENDER_TEXT);
            }

//\cond DO_NOT_DOCUMENT
            internal virtual IList<PdfFont> GetFonts() {
                return fonts;
            }
//\endcond
        }
    }
}
