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
using NUnit.Framework;
using iText.Bouncycastleconnector;
using iText.Commons.Bouncycastle.Cert;
using iText.Commons.Bouncycastle.Crypto;
using iText.Commons.Internal.Runtime;
using iText.Commons.Utils;
using iText.Kernel.Crypto;
using iText.Kernel.Exceptions;
using iText.Kernel.Geom;
using iText.Kernel.Logs;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Annot;
using iText.Kernel.Utils;
using iText.Test;
using iText.Test.Attributes;

namespace iText.Kernel.Mac {
    [NUnit.Framework.Category("BouncyCastleIntegrationTest")]
    public class MacIntegrityProtectorReadingAndRewritingTest : ExtendedITextTest {
        private static readonly String SOURCE_FOLDER = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/kernel/mac/MacIntegrityProtectorReadingAndRewritingTest/";

        private static readonly String DESTINATION_FOLDER = TestUtil.GetOutputPath() + "/kernel/mac/MacIntegrityProtectorReadingAndRewritingTest/";

        private static readonly String CERTS_SRC = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/kernel/mac/MacIntegrityProtectorReadingAndRewritingTest/certs/";

        private static readonly byte[] PASSWORD = "123".GetBytes();

        private static readonly String PROVIDER_NAME = BouncyCastleFactoryCreator.GetFactory().GetProviderName();

        [NUnit.Framework.OneTimeSetUp]
        public static void BeforeClass() {
            CreateOrClearDestinationFolder(DESTINATION_FOLDER);
        }

        [NUnit.Framework.OneTimeTearDown]
        public static void AfterClass() {
            CompareTool.Cleanup(DESTINATION_FOLDER);
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void AppendModeTest() {
            String fileName = "appendModeTest.pdf";
            String outputFileName = DESTINATION_FOLDER + fileName;
            String cmpFileName = SOURCE_FOLDER + "cmp_" + fileName;
            using (PdfDocument pdfDoc = new PdfDocument(new PdfReader(SOURCE_FOLDER + "macProtectedDocument.pdf", new 
                ReaderProperties().SetPassword(PASSWORD)), CompareTool.CreateTestPdfWriter(outputFileName), new StampingProperties
                ().UseAppendMode())) {
                pdfDoc.AddNewPage().AddAnnotation(new PdfTextAnnotation(new Rectangle(100, 100, 100, 100)));
            }
            NUnit.Framework.Assert.IsNull(new CompareTool().EnableEncryptionCompare().CompareByContent(outputFileName, 
                cmpFileName, DESTINATION_FOLDER, "diff", PASSWORD, PASSWORD));
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void PreserveEncryptionTest() {
            String fileName = "preserveEncryptionTest.pdf";
            String outputFileName = DESTINATION_FOLDER + fileName;
            String cmpFileName = SOURCE_FOLDER + "cmp_" + fileName;
            using (PdfDocument pdfDoc = new PdfDocument(new PdfReader(SOURCE_FOLDER + "macProtectedDocument.pdf", new 
                ReaderProperties().SetPassword(PASSWORD)), CompareTool.CreateTestPdfWriter(outputFileName), new StampingProperties
                ().PreserveEncryption())) {
                pdfDoc.AddNewPage().AddAnnotation(new PdfTextAnnotation(new Rectangle(100, 100, 100, 100)));
            }
            NUnit.Framework.Assert.IsNull(new CompareTool().EnableEncryptionCompare().CompareByContent(outputFileName, 
                cmpFileName, DESTINATION_FOLDER, "diff", PASSWORD, PASSWORD));
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void DisableMacTest() {
            String fileName = "disableMacTest.pdf";
            String outputFileName = DESTINATION_FOLDER + fileName;
            String cmpFileName = SOURCE_FOLDER + "cmp_" + fileName;
            using (PdfDocument pdfDoc = new PdfDocument(new PdfReader(SOURCE_FOLDER + "macProtectedDocument.pdf", new 
                ReaderProperties().SetPassword(PASSWORD)), CompareTool.CreateTestPdfWriter(outputFileName), new StampingProperties
                ().PreserveEncryption().DisableMac())) {
                pdfDoc.AddNewPage().AddAnnotation(new PdfTextAnnotation(new Rectangle(100, 100, 100, 100)));
            }
            NUnit.Framework.Assert.IsNull(new CompareTool().EnableEncryptionCompare().CompareByContent(outputFileName, 
                cmpFileName, DESTINATION_FOLDER, "diff", PASSWORD, PASSWORD));
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void DisableMacInAppendModeTest() {
            // We do not disable MAC in append mode if it was there
            String fileName = "disableMacInAppendModeTest.pdf";
            String outputFileName = DESTINATION_FOLDER + fileName;
            String cmpFileName = SOURCE_FOLDER + "cmp_" + fileName;
            using (PdfDocument pdfDoc = new PdfDocument(new PdfReader(SOURCE_FOLDER + "macProtectedDocument.pdf", new 
                ReaderProperties().SetPassword(PASSWORD)), CompareTool.CreateTestPdfWriter(outputFileName), new StampingProperties
                ().UseAppendMode().DisableMac())) {
                pdfDoc.AddNewPage().AddAnnotation(new PdfTextAnnotation(new Rectangle(100, 100, 100, 100)));
            }
            NUnit.Framework.Assert.IsNull(new CompareTool().EnableEncryptionCompare().CompareByContent(outputFileName, 
                cmpFileName, DESTINATION_FOLDER, "diff", PASSWORD, PASSWORD));
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void WriterPropertiesTest() {
            String fileName = "writerPropertiesTest.pdf";
            String outputFileName = DESTINATION_FOLDER + fileName;
            String cmpFileName = SOURCE_FOLDER + "cmp_" + fileName;
            MacProperties macProperties = new MacProperties(MacProperties.MacDigestAlgorithm.SHA_512);
            WriterProperties writerProperties = new WriterProperties().SetPdfVersion(PdfVersion.PDF_2_0).SetStandardEncryption
                (PASSWORD, PASSWORD, 0, EncryptionConstants.ENCRYPTION_AES_256, macProperties);
            using (PdfDocument pdfDoc = new PdfDocument(new PdfReader(SOURCE_FOLDER + "macProtectedDocument.pdf", new 
                ReaderProperties().SetPassword(PASSWORD)), CompareTool.CreateTestPdfWriter(outputFileName, writerProperties
                ))) {
                pdfDoc.AddNewPage().AddAnnotation(new PdfTextAnnotation(new Rectangle(100, 100, 100, 100)));
            }
            NUnit.Framework.Assert.IsNull(new CompareTool().CompareByContent(outputFileName, cmpFileName, DESTINATION_FOLDER
                , "diff", PASSWORD, PASSWORD));
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void MacShouldNotBePreservedWithEncryptionTest() {
            String fileName = "macShouldNotBePreservedWithEncryptionTest.pdf";
            String outputFileName = DESTINATION_FOLDER + fileName;
            String cmpFileName = SOURCE_FOLDER + "cmp_" + fileName;
            WriterProperties writerProperties = new WriterProperties().SetPdfVersion(PdfVersion.PDF_1_7).SetStandardEncryption
                (PASSWORD, PASSWORD, 0, EncryptionConstants.ENCRYPTION_AES_128);
            using (PdfDocument pdfDoc = new PdfDocument(new PdfReader(SOURCE_FOLDER + "macProtectedDocument.pdf", new 
                ReaderProperties().SetPassword(PASSWORD)), CompareTool.CreateTestPdfWriter(outputFileName, writerProperties
                ))) {
                pdfDoc.AddNewPage().AddAnnotation(new PdfTextAnnotation(new Rectangle(100, 100, 100, 100)));
            }
            NUnit.Framework.Assert.IsNull(new CompareTool().EnableEncryptionCompare().CompareByContent(outputFileName, 
                cmpFileName, DESTINATION_FOLDER, "diff", PASSWORD, PASSWORD));
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void MacShouldNotBePreservedTest() {
            String fileName = "macShouldNotBePreservedTest.pdf";
            String outputFileName = DESTINATION_FOLDER + fileName;
            String cmpFileName = SOURCE_FOLDER + "cmp_" + fileName;
            using (PdfDocument pdfDoc = new PdfDocument(new PdfReader(SOURCE_FOLDER + "macProtectedDocument.pdf", new 
                ReaderProperties().SetPassword(PASSWORD)), CompareTool.CreateTestPdfWriter(outputFileName))) {
                pdfDoc.AddNewPage().AddAnnotation(new PdfTextAnnotation(new Rectangle(100, 100, 100, 100)));
            }
            NUnit.Framework.Assert.IsNull(new CompareTool().CompareByContent(outputFileName, cmpFileName, DESTINATION_FOLDER
                , "diff", PASSWORD, PASSWORD));
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void InvalidMacTokenTest() {
            String fileName = "invalidMacTokenTest.pdf";
            String outputFileName = DESTINATION_FOLDER + fileName;
            String exceptionMessage = NUnit.Framework.Assert.Catch(typeof(PdfException), () => {
                using (PdfDocument pdfDoc = new PdfDocument(new PdfReader(SOURCE_FOLDER + "invalidMacProtectedDocument.pdf"
                    , new ReaderProperties().SetPassword(PASSWORD)), CompareTool.CreateTestPdfWriter(outputFileName))) {
                    pdfDoc.AddNewPage().AddAnnotation(new PdfTextAnnotation(new Rectangle(100, 100, 100, 100)));
                }
            }
            ).Message;
            NUnit.Framework.Assert.AreEqual(KernelExceptionMessageConstant.MAC_VALIDATION_FAILED, exceptionMessage);
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void InvalidPublicKeyMacProtectedDocumentTest() {
            try {
                BouncyCastleFactoryCreator.GetFactory().IsEncryptionFeatureSupported(0, true);
            }
            catch (Exception) {
                NUnit.Framework.Assume.That(false);
            }
            String fileName = "invalidPublicKeyMacProtectedDocumentTest.pdf";
            String outputFileName = DESTINATION_FOLDER + fileName;
            IX509Certificate certificate = CryptoUtil.ReadPublicCertificate(FileUtil.GetInputStreamForFile(CERTS_SRC +
                 "SHA256withRSA.cer"));
            IPrivateKey privateKey = MacIntegrityProtectorCreationTest.GetPrivateKey(CERTS_SRC + "SHA256withRSA.key");
            String exceptionMessage = NUnit.Framework.Assert.Catch(typeof(PdfException), () => {
                using (PdfDocument pdfDoc = new PdfDocument(new PdfReader(SOURCE_FOLDER + "invalidPublicKeyMacProtectedDocument.pdf"
                    , new ReaderProperties().SetPublicKeySecurityParams(certificate, privateKey)), CompareTool.CreateTestPdfWriter
                    (outputFileName))) {
                    pdfDoc.AddNewPage().AddAnnotation(new PdfTextAnnotation(new Rectangle(100, 100, 100, 100)));
                }
            }
            ).Message;
            NUnit.Framework.Assert.AreEqual(KernelExceptionMessageConstant.MAC_VALIDATION_FAILED, exceptionMessage);
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void ReadSignedMacProtectedDocumentWithoutAttributeTest() {
            String message = NUnit.Framework.Assert.Catch(typeof(PdfException), () => {
                using (PdfDocument ignored = new PdfDocument(new PdfReader(SOURCE_FOLDER + "signedMacProtectedDocWithoutAttribute.pdf"
                    , new ReaderProperties().SetPassword(PASSWORD)))) {
                }
            }
            ).Message;
            NUnit.Framework.Assert.AreEqual(KernelExceptionMessageConstant.MAC_ATTRIBUTE_NOT_SPECIFIED, message);
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void MacProtectionStrippedTest() {
            String message = NUnit.Framework.Assert.Catch(typeof(PdfException), () => {
                using (PdfDocument ignored = new PdfDocument(new PdfReader(SOURCE_FOLDER + "macProtectionStrippedTest.pdf"
                    , new ReaderProperties().SetPassword(PASSWORD)))) {
                }
            }
            ).Message;
            NUnit.Framework.Assert.AreEqual(KernelExceptionMessageConstant.MAC_PERMS_WITHOUT_MAC, message);
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void ReadSignedMacProtectedDocumentTest() {
            NUnit.Framework.Assert.DoesNotThrow(() => {
                using (PdfDocument ignored = new PdfDocument(new PdfReader(SOURCE_FOLDER + "signedMacProtectedDocument.pdf"
                    , new ReaderProperties().SetPassword(PASSWORD)))) {
                }
            }
            );
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void ReadThirdPartyMacProtectedDocumentTest() {
            NUnit.Framework.Assert.DoesNotThrow(() => {
                using (PdfDocument ignored = new PdfDocument(new PdfReader(SOURCE_FOLDER + "thirdPartyMacProtectedDocument.pdf"
                    , new ReaderProperties().SetPassword(PASSWORD)))) {
                }
            }
            );
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void ReadThirdPartyPublicKeyMacProtectedDocumentTest() {
            try {
                BouncyCastleFactoryCreator.GetFactory().IsEncryptionFeatureSupported(0, true);
            }
            catch (Exception) {
                NUnit.Framework.Assume.That(false);
            }
            IPrivateKey privateKey = MacIntegrityProtectorCreationTest.GetPrivateKey(CERTS_SRC + "keyForEncryption.pem"
                );
            IX509Certificate certificate = CryptoUtil.ReadPublicCertificate(FileUtil.GetInputStreamForFile(CERTS_SRC +
                 "certForEncryption.crt"));
            NUnit.Framework.Assert.DoesNotThrow(() => {
                using (PdfDocument ignored = new PdfDocument(new PdfReader(SOURCE_FOLDER + "thirdPartyPublicKeyMacProtectedDocument.pdf"
                    , new ReaderProperties().SetPublicKeySecurityParams(certificate, privateKey)))) {
                }
            }
            );
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void ReadMacProtectedPdf1_7() {
            NUnit.Framework.Assert.DoesNotThrow(() => {
                using (PdfDocument ignored = new PdfDocument(new PdfReader(SOURCE_FOLDER + "macProtectedDocumentPdf1_7.pdf"
                    , new ReaderProperties().SetPassword(PASSWORD)))) {
                }
            }
            );
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void NoSaltTest() {
            String message = NUnit.Framework.Assert.Catch(typeof(PdfException), () => {
                using (PdfDocument pdfDoc = new PdfDocument(new PdfReader(SOURCE_FOLDER + "noSaltTest.pdf", new ReaderProperties
                    ().SetPassword(PASSWORD)))) {
                }
            }
            ).Message;
            NUnit.Framework.Assert.AreEqual(KernelExceptionMessageConstant.MAC_VALIDATION_NO_SALT, message);
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void ReadTamperedMacProtectedDocumentTest() {
            String message = NUnit.Framework.Assert.Catch(typeof(PdfException), () => {
                using (PdfDocument ignored = new PdfDocument(new PdfReader(SOURCE_FOLDER + "thirdPartyMacProtectedDocumentTampered.pdf"
                    , new ReaderProperties().SetPassword(PASSWORD)))) {
                }
            }
            ).Message;
            NUnit.Framework.Assert.AreEqual(KernelExceptionMessageConstant.MAC_VALIDATION_FAILED, message);
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void OverflowingByteRangeIsRejectedTest() {
            WriterProperties writerProperties = new WriterProperties().SetPdfVersion(PdfVersion.PDF_2_0).SetStandardEncryption
                (PASSWORD, PASSWORD, 0, EncryptionConstants.ENCRYPTION_AES_256, new MacProperties(MacProperties.MacDigestAlgorithm
                .SHA_256));
            MemoryStream createdDocument = new MemoryStream();
            using (PdfDocument pdfDoc = new PdfDocument(new PdfWriter(createdDocument, writerProperties))) {
                pdfDoc.AddNewPage();
            }
            String original = iText.Commons.Utils.JavaUtil.GetStringForBytes(createdDocument.ToArray(), iText.Commons.Utils.EncodingUtil.ISO_8859_1
                );
            int byteRangeNameStart = original.IndexOf("/ByteRange", StringComparison.Ordinal);
            int byteRangeStart = original.IndexOf('[', byteRangeNameStart);
            int byteRangeEnd = original.IndexOf(']', byteRangeStart);
            NUnit.Framework.Assert.IsTrue(byteRangeNameStart >= 0 && byteRangeStart > byteRangeNameStart && byteRangeEnd
                 > byteRangeStart);
            String tampered = original.JSubstring(0, byteRangeStart) + "[0 1 " + long.MaxValue + " " + long.MaxValue +
                 "]" + original.Substring(byteRangeEnd + 1);
            String message = NUnit.Framework.Assert.Catch<PdfException>(() => {
                new PdfDocument(new PdfReader(new MemoryStream(tampered.GetBytes(iText.Commons.Utils.EncodingUtil.ISO_8859_1
                    )), new ReaderProperties().SetPassword(PASSWORD)));
            }
            ).Message;
            NUnit.Framework.Assert.AreEqual(KernelExceptionMessageConstant.MAC_VALIDATION_BYTE_RANGE_DOES_NOT_COVER_WHOLE_DOCUMENT
                , message);
        }

        [NUnit.Framework.TestCaseSource("InvalidByteRanges")]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void InvalidByteRangeStructureIsRejectedTest(String invalidByteRange) {
            WriterProperties writerProperties = new WriterProperties().SetPdfVersion(PdfVersion.PDF_2_0).SetStandardEncryption
                (PASSWORD, PASSWORD, 0, EncryptionConstants.ENCRYPTION_AES_256, new MacProperties(MacProperties.MacDigestAlgorithm
                .SHA_256));
            MemoryStream createdDocument = new MemoryStream();
            using (PdfDocument pdfDoc = new PdfDocument(new PdfWriter(createdDocument, writerProperties))) {
                pdfDoc.AddNewPage();
            }
            String original = iText.Commons.Utils.JavaUtil.GetStringForBytes(createdDocument.ToArray(), iText.Commons.Utils.EncodingUtil.ISO_8859_1
                );
            int byteRangeNameStart = original.IndexOf("/ByteRange", StringComparison.Ordinal);
            int byteRangeStart = original.IndexOf('[', byteRangeNameStart);
            int byteRangeEnd = original.IndexOf(']', byteRangeStart);
            NUnit.Framework.Assert.IsTrue(byteRangeNameStart >= 0 && byteRangeStart > byteRangeNameStart && byteRangeEnd
                 > byteRangeStart);
            String oldByteRange = original.JSubstring(byteRangeStart, byteRangeEnd + 1);
            NUnit.Framework.Assert.IsTrue(invalidByteRange.Length <= oldByteRange.Length);
            String paddedByteRange = PadRight(invalidByteRange, oldByteRange.Length);
            String tampered = original.JSubstring(0, byteRangeStart) + paddedByteRange + original.Substring(byteRangeEnd
                 + 1);
            String message = NUnit.Framework.Assert.Catch<PdfException>(() => {
                new PdfDocument(new PdfReader(new MemoryStream(tampered.GetBytes(iText.Commons.Utils.EncodingUtil.ISO_8859_1
                    )), new ReaderProperties().SetPassword(PASSWORD)));
            }
            ).Message;
            NUnit.Framework.Assert.AreEqual(KernelExceptionMessageConstant.MAC_VALIDATION_BYTE_RANGE_DOES_NOT_COVER_WHOLE_DOCUMENT
                , message, invalidByteRange);
        }

        private static Object[][] InvalidByteRanges() {
            return new Object[][] { new Object[] { "[0 1 1]" }, 
                        // Invalid number of entries.
                        new Object[] { "[1 1 1 1]" }, 
                        // The first range must start at zero.
                        new Object[] { "[0 -1 1 1]" }, 
                        // The excluded range start cannot be negative.
                        new Object[] { "[0 100 50 1]" }, 
                        // The excluded range must not end before it starts.
                        new Object[] { "[0 1 999999999 1]" }, 
                        // The excluded range cannot exceed the document length.
                        new Object[] { "[0 1 1 -1]" } };
        }

        // The covered range length cannot be negative.
        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void ByteRangeExcludingNonStringTokenTest() {
            WriterProperties writerProperties = new WriterProperties().SetPdfVersion(PdfVersion.PDF_2_0).SetStandardEncryption
                (PASSWORD, PASSWORD, 0, EncryptionConstants.ENCRYPTION_AES_256, new MacProperties(MacProperties.MacDigestAlgorithm
                .SHA_256));
            MemoryStream createdDocument = new MemoryStream();
            using (PdfDocument pdfDoc = new PdfDocument(new PdfWriter(createdDocument, writerProperties))) {
                pdfDoc.AddNewPage();
            }
            String original = iText.Commons.Utils.JavaUtil.GetStringForBytes(createdDocument.ToArray(), iText.Commons.Utils.EncodingUtil.ISO_8859_1
                );
            int byteRangeNameStart = original.IndexOf("/ByteRange", StringComparison.Ordinal);
            int byteRangeStart = original.IndexOf('[', byteRangeNameStart);
            int byteRangeEnd = original.IndexOf(']', byteRangeStart);
            int startxrefStart = original.LastIndexOf("startxref");
            int nonStringTokenStart = startxrefStart + "startxref".Length + 1;
            int nonStringTokenEnd = original.IndexOf('\n', nonStringTokenStart);
            NUnit.Framework.Assert.IsTrue(byteRangeNameStart >= 0 && byteRangeStart > byteRangeNameStart && byteRangeEnd
                 > byteRangeStart && startxrefStart >= 0 && nonStringTokenEnd > nonStringTokenStart);
            String oldByteRange = original.JSubstring(byteRangeStart, byteRangeEnd + 1);
            String newByteRange = "[0 " + nonStringTokenStart + " " + nonStringTokenEnd + " " + (original.Length - nonStringTokenEnd
                ) + "]";
            NUnit.Framework.Assert.IsTrue(newByteRange.Length <= oldByteRange.Length);
            newByteRange = PadRight(newByteRange, oldByteRange.Length);
            String tampered = original.JSubstring(0, byteRangeStart) + newByteRange + original.Substring(byteRangeEnd 
                + 1);
            String message = NUnit.Framework.Assert.Catch<PdfException>(() => {
                new PdfDocument(new PdfReader(new MemoryStream(tampered.GetBytes(iText.Commons.Utils.EncodingUtil.ISO_8859_1
                    )), new ReaderProperties().SetPassword(PASSWORD)));
            }
            ).Message;
            NUnit.Framework.Assert.AreEqual(KernelExceptionMessageConstant.MAC_VALIDATION_MAC_VALUE_NOT_EXCLUDED, message
                );
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void ByteRangeExcludingDifferentPdfStringTest() {
            WriterProperties writerProperties = new WriterProperties().SetPdfVersion(PdfVersion.PDF_2_0).SetStandardEncryption
                (PASSWORD, PASSWORD, 0, EncryptionConstants.ENCRYPTION_AES_256, new MacProperties(MacProperties.MacDigestAlgorithm
                .SHA_256));
            MemoryStream createdDocument = new MemoryStream();
            using (PdfDocument pdfDoc = new PdfDocument(new PdfWriter(createdDocument, writerProperties))) {
                pdfDoc.AddNewPage();
                pdfDoc.GetTrailer().Put(new PdfName("TestString"), new PdfString("different"));
            }
            String original = iText.Commons.Utils.JavaUtil.GetStringForBytes(createdDocument.ToArray(), iText.Commons.Utils.EncodingUtil.ISO_8859_1
                );
            int byteRangeNameStart = original.IndexOf("/ByteRange", StringComparison.Ordinal);
            int byteRangeStart = original.IndexOf('[', byteRangeNameStart);
            int byteRangeEnd = original.IndexOf(']', byteRangeStart);
            int stringStart = original.LastIndexOf("/TestString");
            int excludedStart = original.IndexOf('(', stringStart) - 1;
            int excludedEnd = original.IndexOf(')', excludedStart) + 1;
            NUnit.Framework.Assert.IsTrue(byteRangeNameStart >= 0 && byteRangeStart > byteRangeNameStart && byteRangeEnd
                 > byteRangeStart && stringStart >= 0 && excludedStart > stringStart && excludedEnd > excludedStart);
            String oldByteRange = original.JSubstring(byteRangeStart, byteRangeEnd + 1);
            String newByteRange = "[0 " + excludedStart + " " + excludedEnd + " " + (original.Length - excludedEnd) + 
                "]";
            NUnit.Framework.Assert.IsTrue(newByteRange.Length <= oldByteRange.Length);
            newByteRange = PadRight(newByteRange, oldByteRange.Length);
            String tampered = original.JSubstring(0, byteRangeStart) + newByteRange + original.Substring(byteRangeEnd 
                + 1);
            String message = NUnit.Framework.Assert.Catch<PdfException>(() => {
                new PdfDocument(new PdfReader(new MemoryStream(tampered.GetBytes(iText.Commons.Utils.EncodingUtil.ISO_8859_1
                    )), new ReaderProperties().SetPassword(PASSWORD)));
            }
            ).Message;
            NUnit.Framework.Assert.AreEqual(KernelExceptionMessageConstant.MAC_VALIDATION_MAC_VALUE_NOT_EXCLUDED, message
                );
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void ByteRangeEndingAfterDocumentTest() {
            WriterProperties writerProperties = new WriterProperties().SetPdfVersion(PdfVersion.PDF_2_0).SetStandardEncryption
                (PASSWORD, PASSWORD, 0, EncryptionConstants.ENCRYPTION_AES_256, new MacProperties(MacProperties.MacDigestAlgorithm
                .SHA_256));
            MemoryStream createdDocument = new MemoryStream();
            using (PdfDocument pdfDoc = new PdfDocument(new PdfWriter(createdDocument, writerProperties))) {
                pdfDoc.AddNewPage();
            }
            String original = iText.Commons.Utils.JavaUtil.GetStringForBytes(createdDocument.ToArray(), iText.Commons.Utils.EncodingUtil.ISO_8859_1
                );
            int byteRangeNameStart = original.IndexOf("/ByteRange", StringComparison.Ordinal);
            int byteRangeStart = original.IndexOf('[', byteRangeNameStart);
            int byteRangeEnd = original.IndexOf(']', byteRangeStart);
            NUnit.Framework.Assert.IsTrue(byteRangeNameStart >= 0 && byteRangeStart > byteRangeNameStart && byteRangeEnd
                 > byteRangeStart);
            String tampered = original.JSubstring(0, byteRangeStart) + "[0 1 " + (original.Length + 1) + " 0]" + original
                .Substring(byteRangeEnd + 1);
            String message = NUnit.Framework.Assert.Catch<PdfException>(() => {
                new PdfDocument(new PdfReader(new MemoryStream(tampered.GetBytes(iText.Commons.Utils.EncodingUtil.ISO_8859_1
                    )), new ReaderProperties().SetPassword(PASSWORD)));
            }
            ).Message;
            NUnit.Framework.Assert.AreEqual(KernelExceptionMessageConstant.MAC_VALIDATION_BYTE_RANGE_DOES_NOT_COVER_WHOLE_DOCUMENT
                , message);
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void ByteRangeEndingUpToFourBytesTest() {
            WriterProperties writerProperties = new WriterProperties().SetPdfVersion(PdfVersion.PDF_2_0).SetStandardEncryption
                (PASSWORD, PASSWORD, 0, EncryptionConstants.ENCRYPTION_AES_256, new MacProperties(MacProperties.MacDigestAlgorithm
                .SHA_256));
            MemoryStream createdDocument = new MemoryStream();
            using (PdfDocument pdfDoc = new PdfDocument(new PdfWriter(createdDocument, writerProperties))) {
                pdfDoc.AddNewPage();
            }
            String original = iText.Commons.Utils.JavaUtil.GetStringForBytes(createdDocument.ToArray(), iText.Commons.Utils.EncodingUtil.ISO_8859_1
                );
            int byteRangeNameStart = original.IndexOf("/ByteRange", StringComparison.Ordinal);
            int byteRangeStart = original.IndexOf('[', byteRangeNameStart);
            int byteRangeEnd = original.IndexOf(']', byteRangeStart);
            NUnit.Framework.Assert.IsTrue(byteRangeNameStart >= 0 && byteRangeStart > byteRangeNameStart && byteRangeEnd
                 > byteRangeStart);
            String oldByteRange = original.JSubstring(byteRangeStart, byteRangeEnd + 1);
            String[] byteRangeValues = iText.Commons.Utils.StringUtil.Split(oldByteRange.JSubstring(1, oldByteRange.Length
                 - 1).Trim(), "\\s+");
            long macValueEnd = Convert.ToInt64(byteRangeValues[2], System.Globalization.CultureInfo.InvariantCulture);
            for (int trailingBytes = 1; trailingBytes <= 4; ++trailingBytes) {
                String newByteRange = "[0 " + byteRangeValues[1] + " " + byteRangeValues[2] + " " + (original.Length + trailingBytes
                     - macValueEnd) + "]";
                NUnit.Framework.Assert.IsTrue(newByteRange.Length <= oldByteRange.Length);
                newByteRange = PadRight(newByteRange, oldByteRange.Length);
                String tampered = original.JSubstring(0, byteRangeStart) + newByteRange + original.Substring(byteRangeEnd 
                    + 1);
                String message = NUnit.Framework.Assert.Catch<PdfException>(() => {
                    new PdfDocument(new PdfReader(new MemoryStream(tampered.GetBytes(iText.Commons.Utils.EncodingUtil.ISO_8859_1
                        )), new ReaderProperties().SetPassword(PASSWORD)));
                }
                ).Message;
                NUnit.Framework.Assert.AreEqual(KernelExceptionMessageConstant.MAC_VALIDATION_FAILED, message);
            }
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void ByteRangeWithTrailingEolByteTest() {
            WriterProperties writerProperties = new WriterProperties().SetPdfVersion(PdfVersion.PDF_2_0).SetStandardEncryption
                (PASSWORD, PASSWORD, 0, EncryptionConstants.ENCRYPTION_AES_256, new MacProperties(MacProperties.MacDigestAlgorithm
                .SHA_256));
            MemoryStream createdDocument = new MemoryStream();
            using (PdfDocument pdfDoc = new PdfDocument(new PdfWriter(createdDocument, writerProperties))) {
                pdfDoc.AddNewPage();
            }
            String original = iText.Commons.Utils.JavaUtil.GetStringForBytes(createdDocument.ToArray(), iText.Commons.Utils.EncodingUtil.ISO_8859_1
                );
            int byteRangeNameStart = original.IndexOf("/ByteRange", StringComparison.Ordinal);
            int byteRangeStart = original.IndexOf('[', byteRangeNameStart);
            int byteRangeEnd = original.IndexOf(']', byteRangeStart);
            NUnit.Framework.Assert.IsTrue(byteRangeNameStart >= 0 && byteRangeStart > byteRangeNameStart && byteRangeEnd
                 > byteRangeStart && original[original.Length - 1] == '\n');
            String oldByteRange = original.JSubstring(byteRangeStart, byteRangeEnd + 1);
            String[] byteRangeValues = iText.Commons.Utils.StringUtil.Split(oldByteRange.JSubstring(1, oldByteRange.Length
                 - 1).Trim(), "\\s+");
            long coveredLength = Convert.ToInt64(byteRangeValues[3], System.Globalization.CultureInfo.InvariantCulture
                );
            String newByteRange = "[0 " + byteRangeValues[1] + " " + byteRangeValues[2] + " " + (coveredLength - 1) + 
                "]";
            NUnit.Framework.Assert.IsTrue(newByteRange.Length <= oldByteRange.Length);
            newByteRange = PadRight(newByteRange, oldByteRange.Length);
            String tampered = original.JSubstring(0, byteRangeStart) + newByteRange + original.Substring(byteRangeEnd 
                + 1);
            String message = NUnit.Framework.Assert.Catch<PdfException>(() => {
                new PdfDocument(new PdfReader(new MemoryStream(tampered.GetBytes(iText.Commons.Utils.EncodingUtil.ISO_8859_1
                    )), new ReaderProperties().SetPassword(PASSWORD)));
            }
            ).Message;
            NUnit.Framework.Assert.AreEqual(KernelExceptionMessageConstant.MAC_VALIDATION_FAILED, message);
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void ByteRangeEndingFiveBytesTest() {
            WriterProperties writerProperties = new WriterProperties().SetPdfVersion(PdfVersion.PDF_2_0).SetStandardEncryption
                (PASSWORD, PASSWORD, 0, EncryptionConstants.ENCRYPTION_AES_256, new MacProperties(MacProperties.MacDigestAlgorithm
                .SHA_256));
            MemoryStream createdDocument = new MemoryStream();
            using (PdfDocument pdfDoc = new PdfDocument(new PdfWriter(createdDocument, writerProperties))) {
                pdfDoc.AddNewPage();
            }
            String original = iText.Commons.Utils.JavaUtil.GetStringForBytes(createdDocument.ToArray(), iText.Commons.Utils.EncodingUtil.ISO_8859_1
                );
            int byteRangeNameStart = original.IndexOf("/ByteRange", StringComparison.Ordinal);
            int byteRangeStart = original.IndexOf('[', byteRangeNameStart);
            int byteRangeEnd = original.IndexOf(']', byteRangeStart);
            NUnit.Framework.Assert.IsTrue(byteRangeNameStart >= 0 && byteRangeStart > byteRangeNameStart && byteRangeEnd
                 > byteRangeStart);
            String oldByteRange = original.JSubstring(byteRangeStart, byteRangeEnd + 1);
            String[] byteRangeValues = iText.Commons.Utils.StringUtil.Split(oldByteRange.JSubstring(1, oldByteRange.Length
                 - 1).Trim(), "\\s+");
            long macValueEnd = Convert.ToInt64(byteRangeValues[2], System.Globalization.CultureInfo.InvariantCulture);
            String newByteRange = "[0 " + byteRangeValues[1] + " " + byteRangeValues[2] + " " + (original.Length + 5 -
                 macValueEnd) + "]";
            NUnit.Framework.Assert.IsTrue(newByteRange.Length <= oldByteRange.Length);
            newByteRange = PadRight(newByteRange, oldByteRange.Length);
            String tampered = original.JSubstring(0, byteRangeStart) + newByteRange + original.Substring(byteRangeEnd 
                + 1);
            String message = NUnit.Framework.Assert.Catch<PdfException>(() => {
                new PdfDocument(new PdfReader(new MemoryStream(tampered.GetBytes(iText.Commons.Utils.EncodingUtil.ISO_8859_1
                    )), new ReaderProperties().SetPassword(PASSWORD)));
            }
            ).Message;
            NUnit.Framework.Assert.AreEqual(KernelExceptionMessageConstant.MAC_VALIDATION_BYTE_RANGE_DOES_NOT_COVER_WHOLE_DOCUMENT
                , message);
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void ByteRangeWithNonEOLTrailerByteTest() {
            WriterProperties writerProperties = new WriterProperties().SetPdfVersion(PdfVersion.PDF_2_0).SetStandardEncryption
                (PASSWORD, PASSWORD, 0, EncryptionConstants.ENCRYPTION_AES_256, new MacProperties(MacProperties.MacDigestAlgorithm
                .SHA_256));
            MemoryStream createdDocument = new MemoryStream();
            using (PdfDocument pdfDoc = new PdfDocument(new PdfWriter(createdDocument, writerProperties))) {
                pdfDoc.AddNewPage();
            }
            String original = iText.Commons.Utils.JavaUtil.GetStringForBytes(createdDocument.ToArray(), iText.Commons.Utils.EncodingUtil.ISO_8859_1
                );
            int byteRangeNameStart = original.IndexOf("/ByteRange", StringComparison.Ordinal);
            int byteRangeStart = original.IndexOf('[', byteRangeNameStart);
            int byteRangeEnd = original.IndexOf(']', byteRangeStart);
            int startxrefStart = original.LastIndexOf("startxref");
            int trailerByteStart = startxrefStart + "startxref".Length + 1;
            int trailerByteEnd = original.IndexOf('\n', trailerByteStart);
            NUnit.Framework.Assert.IsTrue(byteRangeNameStart >= 0 && byteRangeStart > byteRangeNameStart && byteRangeEnd
                 > byteRangeStart && startxrefStart >= 0 && trailerByteEnd > trailerByteStart);
            String oldByteRange = original.JSubstring(byteRangeStart, byteRangeEnd + 1);
            String newByteRange = "[0 " + trailerByteStart + " " + trailerByteEnd + " " + (original.Length - trailerByteEnd
                ) + "]";
            NUnit.Framework.Assert.IsTrue(newByteRange.Length <= oldByteRange.Length);
            newByteRange = PadRight(newByteRange, oldByteRange.Length);
            String tampered = original.JSubstring(0, byteRangeStart) + newByteRange + original.Substring(byteRangeEnd 
                + 1);
            String message = NUnit.Framework.Assert.Catch<PdfException>(() => {
                new PdfDocument(new PdfReader(new MemoryStream(tampered.GetBytes(iText.Commons.Utils.EncodingUtil.ISO_8859_1
                    )), new ReaderProperties().SetPassword(PASSWORD)));
            }
            ).Message;
            NUnit.Framework.Assert.AreEqual(KernelExceptionMessageConstant.MAC_VALIDATION_MAC_VALUE_NOT_EXCLUDED, message
                );
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void IncrementalUpdateReusingAuthCodeTest() {
            byte[] original = File.ReadAllBytes(System.IO.Path.Combine(SOURCE_FOLDER + "macProtectedDocument.pdf"));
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
            String message = NUnit.Framework.Assert.Catch<PdfException>(() => {
                using (PdfDocument ignored = new PdfDocument(new PdfReader(new MemoryStream(tampered.ToArray()), new ReaderProperties
                    ().SetPassword(PASSWORD)))) {
                }
            }
            ).Message;
            NUnit.Framework.Assert.AreEqual(KernelExceptionMessageConstant.MAC_VALIDATION_BYTE_RANGE_DOES_NOT_COVER_WHOLE_DOCUMENT
                , message);
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void DoNotThrowOnValidationTest1() {
            String fileName = "doNotThrowOnValidationTest1.pdf";
            String outputFileName = DESTINATION_FOLDER + fileName;
            String cmpFileName = SOURCE_FOLDER + "cmp_" + fileName;
            StampingProperties stampingProperties = new StampingProperties();
            stampingProperties.RegisterDependency(typeof(IMacContainerLocator), () => new _StandaloneMacContainerLocator_741
                ());
            // do nothing
            using (PdfDocument pdfDoc = new PdfDocument(new PdfReader(SOURCE_FOLDER + "macProtectionStrippedTest.pdf", 
                new ReaderProperties().SetPassword(PASSWORD)), CompareTool.CreateTestPdfWriter(outputFileName), stampingProperties
                )) {
            }
            new CompareTool().CompareByContent(outputFileName, cmpFileName, DESTINATION_FOLDER, "diff");
        }

        private sealed class _StandaloneMacContainerLocator_741 : StandaloneMacContainerLocator {
            public _StandaloneMacContainerLocator_741() {
            }

            public override void HandleMacValidationError(MacValidationException exception) {
            }
        }

        private static String PadRight(String value, int length) {
            return value + new String(new char[length - value.Length]).Replace('\0', ' ');
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.MD5_IS_NOT_FIPS_COMPLIANT, Ignore = true)]
        public virtual void DoNotThrowOnValidationTest2() {
            String fileName = "doNotThrowOnValidationTest2.pdf";
            String outputFileName = DESTINATION_FOLDER + fileName;
            String cmpFileName = SOURCE_FOLDER + "cmp_" + fileName;
            StampingProperties stampingProperties = new StampingProperties();
            stampingProperties.RegisterDependency(typeof(IMacContainerLocator), () => new _StandaloneMacContainerLocator_769
                ());
            // do nothing
            using (PdfDocument pdfDoc = new PdfDocument(new PdfReader(SOURCE_FOLDER + "thirdPartyMacProtectedDocumentTampered.pdf"
                , new ReaderProperties().SetPassword(PASSWORD)), CompareTool.CreateTestPdfWriter(outputFileName), stampingProperties
                )) {
            }
            new CompareTool().CompareByContent(outputFileName, cmpFileName, DESTINATION_FOLDER, "diff");
        }

        private sealed class _StandaloneMacContainerLocator_769 : StandaloneMacContainerLocator {
            public _StandaloneMacContainerLocator_769() {
            }

            public override void HandleMacValidationError(MacValidationException exception) {
            }
        }

        private static String FormatXrefOffset(long offset) {
            StringBuilder formatted = new StringBuilder("0000000000").Append(offset);
            return formatted.JSubstring(formatted.Length - 10, formatted.Length);
        }
    }
}
