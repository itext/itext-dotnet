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
using System.IO;
using System.Text;
using iText.Commons.Internal.Runtime;
using iText.Commons.Utils;
using iText.Kernel.Exceptions;
using iText.Kernel.Logs;
using iText.Kernel.Pdf;
using iText.Kernel.Utils;
using iText.Test;
using iText.Test.Attributes;

namespace iText.Signatures.Mac {
    [NUnit.Framework.Category("BouncyCastleIntegrationTest")]
    public class ReadSignedMacProtectedDocumentTest : ExtendedITextTest {
        private static readonly String SOURCE_FOLDER = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/signatures/mac/ReadSignedMacProtectedDocumentTest/";

        private static readonly String DESTINATION_FOLDER = TestUtil.GetOutputPath() + "/signatures/mac/ReadSignedMacProtectedDocumentTest/";

        private static readonly byte[] ENCRYPTION_PASSWORD = "123".GetBytes();

        [NUnit.Framework.OneTimeSetUp]
        public static void Before() {
            CreateOrClearDestinationFolder(DESTINATION_FOLDER);
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void ReadSignedMacProtectedInvalidDocTest() {
            String srcFileName = SOURCE_FOLDER + "signedMacProtectedInvalidDoc.pdf";
            String exceptionMessage = NUnit.Framework.Assert.Catch(typeof(PdfException), () => {
                using (PdfDocument ignored = new PdfDocument(new PdfReader(srcFileName, new ReaderProperties().SetPassword
                    (ENCRYPTION_PASSWORD)))) {
                }
            }
            ).Message;
            // Do nothing.
            NUnit.Framework.Assert.AreEqual(KernelExceptionMessageConstant.MAC_VALIDATION_FAILED, exceptionMessage);
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void IncrementalUpdateReusingAuthCodeTest() {
            byte[] original = File.ReadAllBytes(System.IO.Path.Combine(SOURCE_FOLDER + "thirdPartyMacProtectedAndSignedDocument.pdf"
                ));
            String originalString = iText.Commons.Utils.JavaUtil.GetStringForBytes(original, iText.Commons.Utils.EncodingUtil.ISO_8859_1
                );
            int trailerStart = originalString.LastIndexOf("trailer");
            int trailerEnd = originalString.LastIndexOf(">>", originalString.LastIndexOf("startxref"));
            String trailer = originalString.JSubstring(trailerStart, trailerEnd);
            String prevXref = originalString.JSubstring(originalString.LastIndexOf("startxref") + "startxref".Length, 
                originalString.LastIndexOf("%%EOF")).Trim();
            // Append an incremental update which modifies the page and copies the original /AuthCode into its trailer.
            String page = "\n4 0 obj\n<</Contents 5 0 R/MediaBox[0 0 100 100]/Parent 2 0 R/Resources<<>>/Type/Page>>" 
                + "\nendobj\n";
            int pageOffset = original.Length + 1;
            int xrefOffset = original.Length + page.Length;
            String update = page + "xref\n0 1\n0000000000 65535 f \n4 1\n" + FormatXrefOffset(pageOffset) + " 00000 n \n"
                 + trailer + "/Prev " + prevXref + ">>\nstartxref\n" + xrefOffset + "\n%%EOF\n";
            MemoryStream tampered = new MemoryStream();
            tampered.Write(original);
            tampered.Write(update.GetBytes(iText.Commons.Utils.EncodingUtil.ISO_8859_1));
            String exceptionMessage = NUnit.Framework.Assert.Catch<PdfException>(() => {
                using (PdfDocument ignored = new PdfDocument(new PdfReader(new MemoryStream(tampered.ToArray()), new ReaderProperties
                    ().SetPassword(ENCRYPTION_PASSWORD)))) {
                }
            }
            ).Message;
            // Do nothing.
            NUnit.Framework.Assert.AreEqual(KernelExceptionMessageConstant.MAC_VALIDATION_BYTE_RANGE_DOES_NOT_COVER_WHOLE_DOCUMENT
                , exceptionMessage);
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void UpdateSignedMacProtectedDocumentTest() {
            String fileName = "updateSignedMacProtectedDocumentTest.pdf";
            String srcFileName = SOURCE_FOLDER + "thirdPartyMacProtectedAndSignedDocument.pdf";
            String outputFileName = DESTINATION_FOLDER + fileName;
            String cmpFileName = SOURCE_FOLDER + "cmp_" + fileName;
            using (PdfDocument ignored = new PdfDocument(new PdfReader(srcFileName, new ReaderProperties().SetPassword
                (ENCRYPTION_PASSWORD)), new PdfWriter(FileUtil.GetFileOutputStream(outputFileName)), new StampingProperties
                ().UseAppendMode())) {
            }
            // Do nothing.
            NUnit.Framework.Assert.IsNull(new CompareTool().CompareByContent(outputFileName, cmpFileName, DESTINATION_FOLDER
                , "diff", ENCRYPTION_PASSWORD, ENCRYPTION_PASSWORD));
        }

        private static String FormatXrefOffset(long offset) {
            StringBuilder formatted = new StringBuilder("0000000000").Append(offset);
            return formatted.JSubstring(formatted.Length - 10, formatted.Length);
        }
    }
}
