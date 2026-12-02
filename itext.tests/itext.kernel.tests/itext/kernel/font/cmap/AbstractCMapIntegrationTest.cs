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
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Test;
using iText.Test.Attributes;

namespace iText.Kernel.Font.Cmap {
    [NUnit.Framework.Category("IntegrationTest")]
    public class AbstractCMapIntegrationTest : ExtendedITextTest {
        private static readonly String SOURCE_FOLDER = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/kernel/font/cmap/AbstractCMapIntegrationTest/";

        [NUnit.Framework.Test]
        [LogMessage(iText.IO.Logs.IoLogMessageConstant.CMAP_RANGE_IS_TOO_LARGE)]
        public virtual void ToUnicodeWithOversizedRangeIsDiscardedTest() {
            // The /ToUnicode stream of the font maps 'H' (0x48) to 'X' with a bfchar entry and then contains
            // a bfrange <000000> <010000>, which covers 65537 codes and exceeds the maximum range size.
            using (PdfDocument pdfDocument = new PdfDocument(new PdfReader(SOURCE_FOLDER + "oversizedToUnicodeRange.pdf"
                ))) {
                String text = PdfTextExtractor.GetTextFromPage(pdfDocument.GetPage(1));
                NUnit.Framework.Assert.AreEqual("Xello", text);
            }
        }
    }
}
