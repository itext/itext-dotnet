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
using iText.IO.Font.Constants;
using iText.Kernel.Pdf;
using iText.Test;
using iText.Test.Attributes;

namespace iText.Kernel.Font {
    [NUnit.Framework.Category("UnitTest")]
    public class PdfType1FontTest : ExtendedITextTest {
        private static readonly String FONTS_FOLDER = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/kernel/pdf/fonts/";

        [NUnit.Framework.Test]
        public virtual void StandardFontWithoutFontDescriptorTest() {
            PdfFont font = PdfFontFactory.CreateFont(CreateType1FontDictionary(StandardFonts.HELVETICA));
            NUnit.Framework.Assert.IsTrue(font is PdfType1Font);
            NUnit.Framework.Assert.IsTrue(((PdfType1Font)font).IsBuiltInFont());
        }

        [NUnit.Framework.Test]
        [LogMessage(iText.IO.Logs.IoLogMessageConstant.FONT_DICTIONARY_WITH_NO_FONT_DESCRIPTOR)]
        [LogMessage(iText.IO.Logs.IoLogMessageConstant.FONT_DICTIONARY_WITH_NO_WIDTHS)]
        public virtual void AfmPathAsBaseFontIsNotOpenedTest() {
            String afmPath = FONTS_FOLDER + "cmr10.afm";
            PdfFont font = PdfFontFactory.CreateFont(CreateType1FontDictionary(afmPath));
            NUnit.Framework.Assert.IsTrue(font.GetFontProgram() is DocType1Font);
            NUnit.Framework.Assert.AreEqual(afmPath, font.GetFontProgram().GetFontNames().GetFontName());
        }

        private static PdfDictionary CreateType1FontDictionary(String baseFont) {
            PdfDictionary fontDictionary = new PdfDictionary();
            fontDictionary.Put(PdfName.Type, PdfName.Font);
            fontDictionary.Put(PdfName.Subtype, PdfName.Type1);
            fontDictionary.Put(PdfName.BaseFont, new PdfName(baseFont));
            return fontDictionary;
        }
    }
}
