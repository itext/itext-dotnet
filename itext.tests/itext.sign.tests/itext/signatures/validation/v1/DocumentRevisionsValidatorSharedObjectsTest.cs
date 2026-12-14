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
using iText.Kernel.Pdf;
using iText.Signatures;
using iText.Signatures.Validation.V1.Context;
using iText.Signatures.Validation.V1.Report;
using iText.Test;

namespace iText.Signatures.Validation.V1 {
    [NUnit.Framework.Category("UnitTest")]
    public class DocumentRevisionsValidatorSharedObjectsTest : ExtendedITextTest {
        private static readonly String SOURCE_FOLDER = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/signatures/validation/v1/DocumentRevisionsValidatorSharedObjectsTest/";

        private ValidatorChainBuilder builder;

        private readonly ValidationContext validationContext = new ValidationContext(ValidatorContext.DOCUMENT_REVISIONS_VALIDATOR
            , CertificateSource.SIGNER_CERT, TimeBasedContext.PRESENT);

        [NUnit.Framework.SetUp]
        public virtual void SetUp() {
            builder = new ValidatorChainBuilder();
        }

        [NUnit.Framework.Test]
        public virtual void PageResourcesSharedWithStructElementModifiedTest() {
            ValidationReport validationReport = ValidateLatestRevision("pageResourcesSharedWithStructElementModifiedTest.pdf"
                );
            // The page resources dictionary is also a structure element. Replacing the only annotation tagged by it
            // must not make the image drawn on the page modifiable.
            AssertValidationReport.AssertThat(validationReport, (a) => a.HasStatus(ValidationReport.ValidationResult.INVALID
                ).HasLogItem((l) => l.WithCheckName(DocumentRevisionsValidator.DOC_MDP_CHECK).WithMessage(DocumentRevisionsValidator
                .PAGE_MODIFIED).WithStatus(ReportItem.ReportItemStatus.INVALID)));
        }

        [NUnit.Framework.Test]
        public virtual void PageResourcesSharedWithStructElementAllowedChangeTest() {
            ValidationReport validationReport = ValidateLatestRevision("pageResourcesSharedWithStructElementAllowedChangeTest.pdf"
                );
            // The page resources dictionary is also a structure element. Only the annotation tagged by it is replaced,
            // which is an allowed structure element change, while page resources remain the same.
            // Page entries are compared by value, so the modified structure element makes the page modified as well.
            AssertValidationReport.AssertThat(validationReport, (a) => a.HasStatus(ValidationReport.ValidationResult.INVALID
                ).HasLogItem((l) => l.WithCheckName(DocumentRevisionsValidator.DOC_MDP_CHECK).WithMessage(DocumentRevisionsValidator
                .PAGE_MODIFIED).WithStatus(ReportItem.ReportItemStatus.INVALID)));
        }

        [NUnit.Framework.Test]
        public virtual void SelfReferencingStructElementSharedWithPageResourcesTest() {
            ValidationReport validationReport = ValidateLatestRevision("selfReferencingStructElementSharedWithPageResourcesTest.pdf"
                );
            // The page resources dictionary is also a structure element, which references itself. When this structure
            // element is compared during page comparison, the self reference leads to the same structure element
            // comparison again, which must not end up in an infinite recursion. Only the annotation is replaced.
            // Page entries are compared by value, so the modified structure element makes the page modified as well.
            AssertValidationReport.AssertThat(validationReport, (a) => a.HasStatus(ValidationReport.ValidationResult.INVALID
                ).HasLogItem((l) => l.WithCheckName(DocumentRevisionsValidator.DOC_MDP_CHECK).WithMessage(DocumentRevisionsValidator
                .PAGE_MODIFIED).WithStatus(ReportItem.ReportItemStatus.INVALID)));
        }

        [NUnit.Framework.Test]
        public virtual void StructElementIsItsOwnKidTest() {
            ValidationReport validationReport = ValidateLatestRevision("structElementIsItsOwnKidTest.pdf");
            // The structure element is a kid of itself. Such cycle in the structure tree must not end up in an infinite
            // recursion. Only the annotation tagged by this structure element is replaced, which is allowed.
            AssertValidationReport.AssertThat(validationReport, (a) => a.HasStatus(ValidationReport.ValidationResult.VALID
                ).HasNumberOfFailures(0));
        }

        [NUnit.Framework.Test]
        public virtual void StructElementsReferencingEachOtherTest() {
            ValidationReport validationReport = ValidateLatestRevision("structElementsReferencingEachOtherTest.pdf");
            // Each structure element references all the following structure elements using custom entries, and the
            // first one is also referenced from the outline. If each structure element is compared every time it is
            // encountered, the number of comparisons grows exponentially, and the validation never finishes. Only
            // the page annotation is replaced, which is allowed.
            AssertValidationReport.AssertThat(validationReport, (a) => a.HasStatus(ValidationReport.ValidationResult.VALID
                ).HasNumberOfFailures(0));
        }

        [NUnit.Framework.Test]
        public virtual void PageContentsArraySharedWithStructTreeModifiedTest() {
            ValidationReport validationReport = ValidateLatestRevision("pageContentsArraySharedWithStructTreeModifiedTest.pdf"
                );
            // The page content streams array is also a kid of a structure element. Such an array is not a structure
            // element, so it must be compared as part of the page and not as a structure element.
            AssertValidationReport.AssertThat(validationReport, (a) => a.HasStatus(ValidationReport.ValidationResult.INVALID
                ).HasLogItem((l) => l.WithCheckName(DocumentRevisionsValidator.DOC_MDP_CHECK).WithMessage(DocumentRevisionsValidator
                .PAGE_MODIFIED).WithStatus(ReportItem.ReportItemStatus.INVALID)));
        }

        [NUnit.Framework.Test]
        public virtual void PageContentStreamSharedWithStructTreeModifiedTest() {
            ValidationReport validationReport = ValidateLatestRevision("pageContentStreamSharedWithStructTreeModifiedTest.pdf"
                );
            // The page content stream is also a kid of a structure element. Structure tree comparison doesn't compare
            // stream bytes, so the content stream must still be compared as part of the page.
            AssertValidationReport.AssertThat(validationReport, (a) => a.HasStatus(ValidationReport.ValidationResult.INVALID
                ).HasLogItem((l) => l.WithCheckName(DocumentRevisionsValidator.DOC_MDP_CHECK).WithMessage(DocumentRevisionsValidator
                .PAGE_MODIFIED).WithStatus(ReportItem.ReportItemStatus.INVALID)));
        }

        [NUnit.Framework.Test]
        public virtual void OutlineReferencesModifiedStructElementTest() {
            ValidationReport validationReport = ValidateLatestRevision("outlineReferencesModifiedStructElementTest.pdf"
                );
            // The outline item references both the page (/Dest) and the structure element (/SE). The annotation tagged
            // by this structure element is replaced, which modifies both the page and the structure element in an
            // allowed way. Outlines are compared by value, so such references make outlines modified, however
            // it is not known if these modifications are allowed.
            AssertValidationReport.AssertThat(validationReport, (a) => a.HasStatus(ValidationReport.ValidationResult.INDETERMINATE
                ).HasLogItem((l) => l.WithCheckName(DocumentRevisionsValidator.DOC_MDP_CHECK).WithMessage(DocumentRevisionsValidator
                .OUTLINES_MODIFIED).WithStatus(ReportItem.ReportItemStatus.INDETERMINATE)));
        }

        private ValidationReport ValidateLatestRevision(String fileName) {
            using (PdfDocument document = new PdfDocument(new PdfReader(SOURCE_FOLDER + fileName))) {
                DocumentRevisionsValidator validator = builder.BuildDocumentRevisionsValidator();
                validator.SetAccessPermissions(AccessPermissions.ANNOTATION_MODIFICATION);
                PdfRevisionsReader revisionsReader = new PdfRevisionsReader(document.GetReader());
                IList<DocumentRevision> documentRevisions = revisionsReader.GetAllRevisions();
                ValidationReport validationReport = new ValidationReport();
                validator.ValidateRevision(documentRevisions[0], documentRevisions[1], document, validationReport, validationContext
                    );
                return validationReport;
            }
        }
    }
}
