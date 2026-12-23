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
using iText.Kernel.Colors;
using iText.Kernel.Pdf;
using iText.Kernel.Utils;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties.Margins;
using iText.Layout.Testutil;
using iText.Test;

namespace iText.Layout {
    [NUnit.Framework.Category("IntegrationTest")]
    public class FootnoteTest : ExtendedITextTest {
        private static readonly String SOURCE_FOLDER = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/layout/FootnoteTest/";

        private static readonly String DESTINATION_FOLDER = TestUtil.GetOutputPath() + "/layout/FootnoteTest/";

        [NUnit.Framework.OneTimeSetUp]
        public static void BeforeClass() {
            CreateOrClearDestinationFolder(DESTINATION_FOLDER);
        }

        [NUnit.Framework.Test]
        public virtual void SeveralReferencesToSingleFootnoteTest() {
            // TODO DEVSIX-10428 allow several references to single footnote
            String fileName = "severalReferencesToSingleFootnote";
            String outFileName = DESTINATION_FOLDER + fileName + ".pdf";
            String cmpFileName = SOURCE_FOLDER + "cmp_" + fileName + ".pdf";
            using (PdfDocument pdfDoc = new PdfDocument(CompareTool.CreateTestPdfWriter(outFileName))) {
                using (Document document = new Document(pdfDoc)) {
                    Footnote footnote = new Footnote("Single footnote referenced several times");
                    footnote.SetBorder(new SolidBorder(ColorConstants.LIGHT_GRAY, 1));
                    FootnoteAnchor anchor1 = new FootnoteAnchor("[1]", footnote);
                    FootnoteAnchor anchor2 = new FootnoteAnchor("[1]", footnote);
                    FootnoteAnchor anchor3 = new FootnoteAnchor("[1]", footnote);
                    document.Add(new Paragraph("First reference").Add(anchor1));
                    document.Add(new Paragraph(TestResourceUtil.GetByronStanza()));
                    document.Add(new Paragraph("Second reference").Add(anchor2));
                    document.Add(new Paragraph(TestResourceUtil.GetByronStanza()));
                    document.Add(new Paragraph("Third reference").Add(anchor3));
                }
            }
            NUnit.Framework.Assert.IsNull(new CompareTool().CompareByContent(outFileName, cmpFileName, DESTINATION_FOLDER
                ));
        }

        [NUnit.Framework.Test]
        public virtual void SingleAnchorUsedSeveralTimesTest() {
            // TODO DEVSIX-10428 allow several references to single footnote
            String fileName = "singleAnchorUsedSeveralTimes";
            String outFileName = DESTINATION_FOLDER + fileName + ".pdf";
            String cmpFileName = SOURCE_FOLDER + "cmp_" + fileName + ".pdf";
            using (PdfDocument pdfDoc = new PdfDocument(CompareTool.CreateTestPdfWriter(outFileName))) {
                using (Document document = new Document(pdfDoc)) {
                    Footnote footnote = new Footnote("Single footnote referenced by the same anchor several times");
                    footnote.SetBorder(new SolidBorder(ColorConstants.LIGHT_GRAY, 1));
                    FootnoteAnchor anchor = new FootnoteAnchor("[1]", footnote);
                    document.Add(new Paragraph("First reference").Add(anchor));
                    document.Add(new Paragraph(TestResourceUtil.GetByronStanza()));
                    document.Add(new Paragraph("Second reference").Add(anchor));
                    document.Add(new Paragraph(TestResourceUtil.GetByronStanza()));
                    document.Add(new Paragraph("Third reference").Add(anchor));
                }
            }
            NUnit.Framework.Assert.IsNull(new CompareTool().CompareByContent(outFileName, cmpFileName, DESTINATION_FOLDER
                ));
        }

        [NUnit.Framework.Test]
        public virtual void FootnoteReferencedOnlyInsideAnotherFootnoteTest() {
            String fileName = "footnoteReferencedOnlyInsideAnotherFootnote";
            String outFileName = DESTINATION_FOLDER + fileName + ".pdf";
            String cmpFileName = SOURCE_FOLDER + "cmp_" + fileName + ".pdf";
            using (PdfDocument pdfDoc = new PdfDocument(CompareTool.CreateTestPdfWriter(outFileName))) {
                using (Document document = new Document(pdfDoc)) {
                    Footnote innerFootnote = new Footnote("Inner footnote referenced only from the outer footnote");
                    innerFootnote.SetBorder(new SolidBorder(ColorConstants.BLUE, 1));
                    FootnoteAnchor innerAnchor = new FootnoteAnchor("[2]", innerFootnote);
                    Footnote outerFootnote = new Footnote(new Paragraph("Outer footnote with reference to inner one").Add(innerAnchor
                        ));
                    outerFootnote.SetBorder(new SolidBorder(ColorConstants.LIGHT_GRAY, 1));
                    FootnoteAnchor outerAnchor = new FootnoteAnchor("[1]", outerFootnote);
                    document.Add(new Paragraph("Reference to outer footnote").Add(outerAnchor));
                    document.Add(new Paragraph(TestResourceUtil.GetByronStanza()));
                }
            }
            NUnit.Framework.Assert.IsNull(new CompareTool().CompareByContent(outFileName, cmpFileName, DESTINATION_FOLDER
                ));
        }

        [NUnit.Framework.Test]
        public virtual void InnerFootnoteAlsoReferencedInTextTest() {
            String fileName = "innerFootnoteAlsoReferencedInText";
            String outFileName = DESTINATION_FOLDER + fileName + ".pdf";
            String cmpFileName = SOURCE_FOLDER + "cmp_" + fileName + ".pdf";
            using (PdfDocument pdfDoc = new PdfDocument(CompareTool.CreateTestPdfWriter(outFileName))) {
                using (Document document = new Document(pdfDoc)) {
                    Footnote innerFootnote = new Footnote("Inner footnote referenced from the outer footnote and the text");
                    innerFootnote.SetBorder(new SolidBorder(ColorConstants.BLUE, 1));
                    FootnoteAnchor innerAnchorInFootnote = new FootnoteAnchor("[2]", innerFootnote);
                    FootnoteAnchor innerAnchorInText = new FootnoteAnchor("[2]", innerFootnote);
                    Footnote outerFootnote = new Footnote(new Paragraph("Outer footnote with reference to inner one").Add(innerAnchorInFootnote
                        ));
                    outerFootnote.SetBorder(new SolidBorder(ColorConstants.LIGHT_GRAY, 1));
                    FootnoteAnchor outerAnchor = new FootnoteAnchor("[1]", outerFootnote);
                    document.Add(new Paragraph("Reference to outer footnote").Add(outerAnchor));
                    document.Add(new Paragraph(TestResourceUtil.GetByronStanza()));
                    document.Add(new Paragraph("Reference to inner footnote directly from the text").Add(innerAnchorInText));
                }
            }
            NUnit.Framework.Assert.IsNull(new CompareTool().CompareByContent(outFileName, cmpFileName, DESTINATION_FOLDER
                ));
        }
    }
}
