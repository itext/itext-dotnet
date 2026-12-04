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
using iText.Bouncycastleconnector;
using iText.Commons.Bouncycastle;
using iText.Commons.Bouncycastle.Cert;
using iText.Commons.Bouncycastle.Crypto;
using iText.Commons.Utils;
using iText.Signatures;
using iText.Signatures.Logs;
using iText.Signatures.Testutils;
using iText.Signatures.Testutils.Builder;
using iText.Signatures.Validation.Context;
using iText.Signatures.Validation.Dataorigin;
using iText.Signatures.Validation.Mocks;
using iText.Signatures.Validation.Report;
using iText.Test;

namespace iText.Signatures.Validation {
    [NUnit.Framework.Category("BouncyCastleUnitTest")]
    public class CRLValidatorTest : ExtendedITextTest {
        private static readonly String SOURCE_FOLDER = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/signatures/validation/CRLValidatorTest/";

        private static readonly IBouncyCastleFactory FACTORY = BouncyCastleFactoryCreator.GetFactory();

        private static readonly char[] KEY_PASSWORD = "testpassphrase".ToCharArray();

        private MockChainValidator mockChainValidator;

        private IX509Certificate crlIssuerCert;

        private IX509Certificate signCert;

        private IPrivateKey crlIssuerKey;

        private IPrivateKey intermediateKey;

        private IssuingCertificateRetriever certificateRetriever;

        private ValidatorChainBuilder validatorChainBuilder;

        [NUnit.Framework.OneTimeSetUp]
        public static void SetUpOnce() {
        }

        [NUnit.Framework.SetUp]
        public virtual void SetUp() {
            certificateRetriever = new IssuingCertificateRetriever();
            SignatureValidationProperties parameters = new SignatureValidationProperties();
            mockChainValidator = new MockChainValidator();
            validatorChainBuilder = new ValidatorChainBuilder().WithIssuingCertificateRetrieverFactory(() => certificateRetriever
                ).WithSignatureValidationProperties(parameters).WithCertificateChainValidatorFactory(() => mockChainValidator
                );
        }

        [NUnit.Framework.Test]
        public virtual void HappyPathTest() {
            RetrieveTestResources("happyPath");
            byte[] crl = CreateCrl(crlIssuerCert, crlIssuerKey, TimeTestUtil.TEST_DATE_TIME.AddDays(-5), TimeTestUtil.
                TEST_DATE_TIME.AddDays(+5));
            ValidationReport report = PerformValidation("happyPath", TimeTestUtil.TEST_DATE_TIME, crl);
            AssertValidationReport.AssertThat(report, (a) => a.HasStatus(ValidationReport.ValidationResult.VALID));
        }

        [NUnit.Framework.Test]
        public virtual void MultipleIssuersWithOneMatch() {
            RetrieveTestResources("multipleCrlIssuerCandidates");
            byte[] crl = CreateCrl(crlIssuerCert, crlIssuerKey, TimeTestUtil.TEST_DATE_TIME.AddDays(-5), TimeTestUtil.
                TEST_DATE_TIME.AddDays(+5));
            IX509Certificate candidateCrlIssuerCert1 = (IX509Certificate)PemFileHelper.ReadFirstChain(SOURCE_FOLDER + 
                "multipleCrlIssuerCandidates/crl-issuer-candidate1.cert.pem")[0];
            IX509Certificate candidateCrlIssuerCert2 = (IX509Certificate)PemFileHelper.ReadFirstChain(SOURCE_FOLDER + 
                "multipleCrlIssuerCandidates/crl-issuer-candidate2.cert.pem")[0];
            certificateRetriever.AddTrustedCertificates(JavaUtil.ArraysAsList<IX509Certificate>(candidateCrlIssuerCert1
                , crlIssuerCert, candidateCrlIssuerCert2));
            ValidationReport report = PerformValidation("multipleCrlIssuerCandidates", TimeTestUtil.TEST_DATE_TIME, crl
                );
            AssertValidationReport.AssertThat(report, (a) => a.HasStatus(ValidationReport.ValidationResult.VALID));
            // expected the CRL validator to stop after correct issuer was found
            NUnit.Framework.Assert.AreEqual(2, mockChainValidator.verificationCalls.Count);
        }

        [NUnit.Framework.Test]
        public virtual void MultipleIssuersWithNoMatch() {
            RetrieveTestResources("multipleCrlIssuerCandidates");
            byte[] crl = CreateCrl(crlIssuerCert, crlIssuerKey, TimeTestUtil.TEST_DATE_TIME.AddDays(-5), TimeTestUtil.
                TEST_DATE_TIME.AddDays(+5));
            IX509Certificate candidateCrlIssuerCert1 = (IX509Certificate)PemFileHelper.ReadFirstChain(SOURCE_FOLDER + 
                "multipleCrlIssuerCandidates/crl-issuer-candidate1.cert.pem")[0];
            IX509Certificate candidateCrlIssuerCert2 = (IX509Certificate)PemFileHelper.ReadFirstChain(SOURCE_FOLDER + 
                "multipleCrlIssuerCandidates/crl-issuer-candidate2.cert.pem")[0];
            certificateRetriever.AddTrustedCertificates(JavaUtil.ArraysAsList<IX509Certificate>(candidateCrlIssuerCert1
                , candidateCrlIssuerCert2));
            IX509Certificate certificateUnderTest = (IX509Certificate)PemFileHelper.ReadFirstChain(SOURCE_FOLDER + "multipleCrlIssuerCandidates/sign.cert.pem"
                )[0];
            ValidationReport result = new ValidationReport();
            ValidationContext context = new ValidationContext(ValidatorContext.REVOCATION_DATA_VALIDATOR, CertificateSource
                .SIGNER_CERT, TimeBasedContext.PRESENT);
            validatorChainBuilder.GetCRLValidator().Validate(result, context, certificateUnderTest, (IX509Crl)CertificateUtil
                .ParseCrlFromStream(new MemoryStream(crl)), TimeTestUtil.TEST_DATE_TIME, TimeTestUtil.TEST_DATE_TIME);
            AssertValidationReport.AssertThat(result, (a) => a.HasStatus(ValidationReport.ValidationResult.INDETERMINATE
                ));
        }

        [NUnit.Framework.Test]
        public virtual void NextUpdateBeforeValidationTest() {
            RetrieveTestResources("happyPath");
            DateTime nextUpdate = TimeTestUtil.TEST_DATE_TIME.AddDays(-5);
            byte[] crl = CreateCrl(crlIssuerCert, crlIssuerKey, TimeTestUtil.TEST_DATE_TIME.AddDays(-15), nextUpdate);
            ValidationReport report = PerformValidation("happyPath", TimeTestUtil.TEST_DATE_TIME, crl);
            AssertValidationReport.AssertThat(report, (a) => a.HasStatus(ValidationReport.ValidationResult.INDETERMINATE
                ).HasLogItem((la) => la.WithMessage(CRLValidator.UPDATE_DATE_BEFORE_CHECK_DATE, (l) => nextUpdate, (l) =>
                 TimeTestUtil.TEST_DATE_TIME)));
        }

        [NUnit.Framework.Test]
        public virtual void ChainValidatorUsageTest() {
            RetrieveTestResources("happyPath");
            byte[] crl = CreateCrl(crlIssuerCert, crlIssuerKey, TimeTestUtil.TEST_DATE_TIME.AddDays(-5), TimeTestUtil.
                TEST_DATE_TIME.AddDays(+5));
            ValidationReport report = PerformValidation("happyPath", TimeTestUtil.TEST_DATE_TIME, crl);
            NUnit.Framework.Assert.AreEqual(ValidationReport.ValidationResult.VALID, report.GetValidationResult());
            NUnit.Framework.Assert.AreEqual(1, mockChainValidator.verificationCalls.Count);
            NUnit.Framework.Assert.AreEqual(crlIssuerCert, mockChainValidator.verificationCalls[0].certificate);
            NUnit.Framework.Assert.AreEqual(CertificateSource.CRL_ISSUER, mockChainValidator.verificationCalls[0].context
                .GetCertificateSource());
            NUnit.Framework.Assert.AreEqual(ValidatorContext.CRL_VALIDATOR, mockChainValidator.verificationCalls[0].context
                .GetValidatorContext());
        }

        [NUnit.Framework.Test]
        public virtual void IssuerCertificateIsNotFoundTest() {
            RetrieveTestResources("missingIssuer");
            byte[] crl = CreateCrl(crlIssuerCert, crlIssuerKey, TimeTestUtil.TEST_DATE_TIME.AddDays(-5), TimeTestUtil.
                TEST_DATE_TIME.AddDays(+5));
            ValidationReport report = PerformValidation("missingIssuer", TimeTestUtil.TEST_DATE_TIME, crl);
            AssertValidationReport.AssertThat(report, (a) => a.HasStatus(ValidationReport.ValidationResult.INDETERMINATE
                ).HasLogItem((la) => la.WithMessage(CRLValidator.CRL_ISSUER_NOT_FOUND)));
        }

        [NUnit.Framework.Test]
        public virtual void CrlIssuerAndSignCertHaveNoSharedRootTest() {
            RetrieveTestResources("crlIssuerAndSignCertHaveNoSharedRoot");
            byte[] crl = CreateCrl(crlIssuerCert, crlIssuerKey, TimeTestUtil.TEST_DATE_TIME.AddDays(-5), TimeTestUtil.
                TEST_DATE_TIME.AddDays(+5));
            ValidationReport report = PerformValidation("crlIssuerAndSignCertHaveNoSharedRoot", TimeTestUtil.TEST_DATE_TIME
                , crl);
            AssertValidationReport.AssertThat(report, (a) => a.HasStatus(ValidationReport.ValidationResult.INDETERMINATE
                ).HasLogItem((la) => la.WithMessage(CRLValidator.CRL_ISSUER_NO_COMMON_ROOT)));
        }

        [NUnit.Framework.Test]
        public virtual void CrlIssuerRevokedBeforeSigningDate() {
            // CRL has the certificate revoked before signing date
            RetrieveTestResources("crlIssuerRevokedBeforeSigningDate");
            DateTime revocationDate = TimeTestUtil.TEST_DATE_TIME.AddDays(-2);
            byte[] crl = CreateCrl(crlIssuerCert, crlIssuerKey, TimeTestUtil.TEST_DATE_TIME.AddDays(-5), TimeTestUtil.
                TEST_DATE_TIME.AddDays(+5), signCert, revocationDate, 1);
            ValidationReport report = PerformValidation("crlIssuerRevokedBeforeSigningDate", TimeTestUtil.TEST_DATE_TIME
                , crl);
            AssertValidationReport.AssertThat(report, (a) => a.HasLogItem((al) => al.WithStatus(ReportItem.ReportItemStatus
                .INVALID).WithMessage(CRLValidator.CERTIFICATE_REVOKED, (i) => crlIssuerCert.GetSubjectDN(), (i) => revocationDate
                )));
        }

        [NUnit.Framework.Test]
        public virtual void CrlRevokedAfterSigningDate() {
            // CRL has the certificate revoked after signing date
            RetrieveTestResources("happyPath");
            DateTime revocationDate = TimeTestUtil.TEST_DATE_TIME.AddDays(+20);
            byte[] crl = CreateCrl(crlIssuerCert, crlIssuerKey, TimeTestUtil.TEST_DATE_TIME.AddDays(+18), TimeTestUtil
                .TEST_DATE_TIME.AddDays(+23), signCert, revocationDate, 1);
            ValidationReport report = PerformValidation("happyPath", TimeTestUtil.TEST_DATE_TIME, crl);
            AssertValidationReport.AssertThat(report, (a) => a.HasLogItem((la) => la.WithMessage(SignLogMessageConstant
                .VALID_CERTIFICATE_IS_REVOKED, (i) => revocationDate).WithStatus(ReportItem.ReportItemStatus.INFO).WithCertificate
                (signCert)));
        }

        [NUnit.Framework.Test]
        public virtual void CrlSignatureMismatch() {
            //CRL response is invalid (signature not matching)
            RetrieveTestResources("happyPath");
            byte[] crl = CreateCrl(crlIssuerCert, intermediateKey, TimeTestUtil.TEST_DATE_TIME.AddDays(+18), TimeTestUtil
                .TEST_DATE_TIME.AddDays(+23), signCert, TimeTestUtil.TEST_DATE_TIME.AddDays(+20), 1);
            ValidationReport report = PerformValidation("happyPath", TimeTestUtil.TEST_DATE_TIME, crl);
            AssertValidationReport.AssertThat(report, (a) => a.HasLogItem((la) => la.WithMessage(CRLValidator.CRL_INVALID
                ).WithStatus(ReportItem.ReportItemStatus.INDETERMINATE)));
        }

        [NUnit.Framework.Test]
        public virtual void CrlContainsOnlyCACertsTest() {
            String crlPath = SOURCE_FOLDER + "issuingDistributionPointTest/onlyCA.crl";
            ValidationReport report = CheckCrlScope(crlPath);
            AssertValidationReport.AssertThat(report, (a) => a.HasLogItem((la) => la.WithMessage(CRLValidator.CERTIFICATE_IS_NOT_IN_THE_CRL_SCOPE
                ).WithStatus(ReportItem.ReportItemStatus.INDETERMINATE)));
        }

        [NUnit.Framework.Test]
        public virtual void CrlContainsOnlyUserCertsTest() {
            String crlPath = SOURCE_FOLDER + "issuingDistributionPointTest/onlyUser.crl";
            ValidationReport report = CheckCrlScope(crlPath);
            NUnit.Framework.Assert.AreEqual(ValidationReport.ValidationResult.VALID, report.GetValidationResult());
        }

        [NUnit.Framework.Test]
        public virtual void CrlContainsOnlyAttributeCertsTest() {
            String crlPath = SOURCE_FOLDER + "issuingDistributionPointTest/onlyAttr.crl";
            ValidationReport report = CheckCrlScope(crlPath);
            AssertValidationReport.AssertThat(report, (a) => a.HasStatus(ValidationReport.ValidationResult.INDETERMINATE
                ).HasLogItem((la) => la.WithMessage(CRLValidator.ATTRIBUTE_CERTS_ASSERTED)));
        }

        [NUnit.Framework.Test]
        public virtual void OnlySomeReasonsTest() {
            String root = SOURCE_FOLDER + "issuingDistributionPointTest/root.pem";
            String sign = SOURCE_FOLDER + "issuingDistributionPointTest/sign.pem";
            IX509Certificate rootCert = (IX509Certificate)PemFileHelper.ReadFirstChain(root)[0];
            IPrivateKey rootKey = PemFileHelper.ReadFirstKey(root, KEY_PASSWORD);
            IX509Certificate signCert = (IX509Certificate)PemFileHelper.ReadFirstChain(sign)[0];
            TestCrlBuilder builder = new TestCrlBuilder(rootCert, rootKey);
            builder.AddExtension(FACTORY.CreateExtensions().GetIssuingDistributionPoint(), true, FACTORY.CreateIssuingDistributionPoint
                (null, false, false, FACTORY.CreateReasonFlags(CRLValidator.ALL_REASONS - 31), false, false));
            certificateRetriever.SetTrustedCertificates(JavaCollectionsUtil.SingletonList(rootCert));
            ValidationReport report = new ValidationReport();
            ValidationContext context = new ValidationContext(ValidatorContext.REVOCATION_DATA_VALIDATOR, CertificateSource
                .SIGNER_CERT, TimeBasedContext.PRESENT);
            CRLValidator validator = validatorChainBuilder.GetCRLValidator();
            validator.Validate(report, context, signCert, (IX509Crl)CertificateUtil.ParseCrlFromStream(new MemoryStream
                (builder.MakeCrl())), TimeTestUtil.TEST_DATE_TIME, TimeTestUtil.TEST_DATE_TIME);
            AssertValidationReport.AssertThat(report, (a) => a.HasStatus(ValidationReport.ValidationResult.INDETERMINATE
                ).HasLogItem((al) => al.WithMessage(CRLValidator.ONLY_SOME_REASONS_CHECKED).WithCertificate(signCert))
                );
        }

        [NUnit.Framework.Test]
        public virtual void CheckLessReasonsTest() {
            String fullCrlPath = SOURCE_FOLDER + "issuingDistributionPointTest/onlyUser.crl";
            String root = SOURCE_FOLDER + "issuingDistributionPointTest/root.pem";
            String sign = SOURCE_FOLDER + "issuingDistributionPointTest/sign.pem";
            IX509Certificate rootCert = (IX509Certificate)PemFileHelper.ReadFirstChain(root)[0];
            IPrivateKey rootKey = PemFileHelper.ReadFirstKey(root, KEY_PASSWORD);
            IX509Certificate signCert = (IX509Certificate)PemFileHelper.ReadFirstChain(sign)[0];
            TestCrlBuilder builder = new TestCrlBuilder(rootCert, rootKey);
            builder.AddExtension(FACTORY.CreateExtensions().GetIssuingDistributionPoint(), true, FACTORY.CreateIssuingDistributionPoint
                (null, false, false, FACTORY.CreateReasonFlags(CRLValidator.ALL_REASONS - 31), false, false));
            certificateRetriever.SetTrustedCertificates(JavaCollectionsUtil.SingletonList(rootCert));
            ValidationReport report = new ValidationReport();
            ValidationContext context = new ValidationContext(ValidatorContext.REVOCATION_DATA_VALIDATOR, CertificateSource
                .SIGNER_CERT, TimeBasedContext.PRESENT);
            CRLValidator validator = validatorChainBuilder.GetCRLValidator();
            // Validate full CRL.
            validator.Validate(report, context, signCert, (IX509Crl)CertificateUtil.ParseCrlFromStream(FileUtil.GetInputStreamForFile
                (fullCrlPath)), TimeTestUtil.TEST_DATE_TIME, TimeTestUtil.TEST_DATE_TIME);
            // Validate CRL with onlySomeReasons.
            validator.Validate(report, context, signCert, (IX509Crl)CertificateUtil.ParseCrlFromStream(new MemoryStream
                (builder.MakeCrl())), TimeTestUtil.TEST_DATE_TIME, TimeTestUtil.TEST_DATE_TIME);
            AssertValidationReport.AssertThat(report, (a) => a.HasStatus(ValidationReport.ValidationResult.VALID));
        }

        [NUnit.Framework.Test]
        public virtual void RemoveFromCrlTest() {
            String root = SOURCE_FOLDER + "issuingDistributionPointTest/root.pem";
            String sign = SOURCE_FOLDER + "issuingDistributionPointTest/sign.pem";
            IX509Certificate rootCert = (IX509Certificate)PemFileHelper.ReadFirstChain(root)[0];
            IPrivateKey rootKey = PemFileHelper.ReadFirstKey(root, KEY_PASSWORD);
            IX509Certificate signCert = (IX509Certificate)PemFileHelper.ReadFirstChain(sign)[0];
            TestCrlBuilder builder = new TestCrlBuilder(rootCert, rootKey);
            builder.AddCrlEntry(signCert, TimeTestUtil.TEST_DATE_TIME.AddDays(-1), FACTORY.CreateCRLReason().GetRemoveFromCRL
                ());
            certificateRetriever.SetTrustedCertificates(JavaCollectionsUtil.SingletonList(rootCert));
            ValidationReport report = new ValidationReport();
            ValidationContext context = new ValidationContext(ValidatorContext.REVOCATION_DATA_VALIDATOR, CertificateSource
                .SIGNER_CERT, TimeBasedContext.PRESENT);
            validatorChainBuilder.GetCRLValidator().Validate(report, context, signCert, (IX509Crl)CertificateUtil.ParseCrlFromStream
                (new MemoryStream(builder.MakeCrl())), TimeTestUtil.TEST_DATE_TIME, TimeTestUtil.TEST_DATE_TIME);
            AssertValidationReport.AssertThat(report, (a) => a.HasStatus(ValidationReport.ValidationResult.VALID).HasLogItem
                ((la) => la.WithCertificate(signCert).WithCheckName(CRLValidator.CRL_CHECK).WithMessage(CRLValidator.CERTIFICATE_IS_UNREVOKED
                )));
        }

        [NUnit.Framework.Test]
        public virtual void FullCrlButDistributionPointWithReasonsTest() {
            DateTime checkDate = TimeTestUtil.TEST_DATE_TIME;
            IX509Certificate caCert = (IX509Certificate)PemFileHelper.ReadFirstChain(SOURCE_FOLDER + "issuingDistributionPointTest/rootCert.pem"
                )[0];
            IPrivateKey caPrivateKey = PemFileHelper.ReadFirstKey(SOURCE_FOLDER + "issuingDistributionPointTest/rootCert.pem"
                , KEY_PASSWORD);
            IX509Certificate cert = (IX509Certificate)PemFileHelper.ReadFirstChain(SOURCE_FOLDER + "issuingDistributionPointTest/certWithDPReasons.pem"
                )[0];
            TestCrlBuilder builder = new TestCrlBuilder(caCert, caPrivateKey);
            builder.AddExtension(FACTORY.CreateExtensions().GetIssuingDistributionPoint(), true, FACTORY.CreateIssuingDistributionPoint
                (FACTORY.CreateDistributionPointName(FACTORY.CreateCRLDistPoint(CertificateUtil.GetExtensionValue(cert
                , FACTORY.CreateExtensions().GetCRlDistributionPoints().GetId())).GetDistributionPoints()[0].GetCRLIssuer
                ()), false, false, null, false, false));
            certificateRetriever.SetTrustedCertificates(JavaCollectionsUtil.SingletonList(caCert));
            ValidationReport report = new ValidationReport();
            ValidationContext context = new ValidationContext(ValidatorContext.REVOCATION_DATA_VALIDATOR, CertificateSource
                .SIGNER_CERT, TimeBasedContext.PRESENT);
            validatorChainBuilder.GetCRLValidator().Validate(report, context, cert, (IX509Crl)CertificateUtil.ParseCrlFromStream
                (new MemoryStream(builder.MakeCrl())), checkDate, checkDate);
            AssertValidationReport.AssertThat(report, (a) => a.HasStatus(ValidationReport.ValidationResult.INDETERMINATE
                ).HasLogItem((la) => la.WithStatus(ReportItem.ReportItemStatus.INDETERMINATE).WithCertificate(cert).WithMessage
                (CRLValidator.ONLY_SOME_REASONS_CHECKED)));
        }

        [NUnit.Framework.Test]
        public virtual void NoExpiredCertOnCrlExtensionTest() {
            // Certificate is expired on 01/01/2400.
            RetrieveTestResources("happyPath");
            TestCrlBuilder builder = new TestCrlBuilder(crlIssuerCert, crlIssuerKey, TimeTestUtil.TEST_DATE_TIME.AddYears
                (401));
            byte[] crl = builder.MakeCrl();
            ValidationReport report = PerformValidation("happyPath", TimeTestUtil.TEST_DATE_TIME, crl);
            AssertValidationReport.AssertThat(report, (a) => a.HasStatus(ValidationReport.ValidationResult.INDETERMINATE
                ).HasNumberOfFailures(1).HasNumberOfLogs(1).HasLogItem((l) => l.WithCheckName(CRLValidator.CRL_CHECK).
                WithMessage(CRLValidator.CERTIFICATE_IS_EXPIRED, (i) => signCert.GetNotAfter()).WithCertificate(signCert
                )));
        }

        [NUnit.Framework.Test]
        public virtual void CertExpiredBeforeDateFromExpiredCertOnCrlTest() {
            // Certificate is expired on 01/01/2400.
            RetrieveTestResources("happyPath");
            TestCrlBuilder builder = new TestCrlBuilder(crlIssuerCert, crlIssuerKey, TimeTestUtil.TEST_DATE_TIME.AddYears
                (401));
            builder.AddExtension(FACTORY.CreateExtensions().GetExpiredCertsOnCRL(), false, FACTORY.CreateASN1GeneralizedTime
                (TimeTestUtil.TEST_DATE_TIME.AddYears(400)));
            byte[] crl = builder.MakeCrl();
            ValidationReport report = PerformValidation("happyPath", TimeTestUtil.TEST_DATE_TIME, crl);
            AssertValidationReport.AssertThat(report, (a) => a.HasStatus(ValidationReport.ValidationResult.INDETERMINATE
                ).HasNumberOfFailures(1).HasNumberOfLogs(1).HasLogItem((l) => l.WithCheckName(CRLValidator.CRL_CHECK).
                WithMessage(CRLValidator.CERTIFICATE_IS_EXPIRED, (i) => signCert.GetNotAfter()).WithCertificate(signCert
                )));
        }

        [NUnit.Framework.Test]
        public virtual void CertExpiredAfterDateFromExpiredCertOnCrlExtensionTest() {
            // Certificate is expired on 01/01/2400.
            RetrieveTestResources("happyPath");
            TestCrlBuilder builder = new TestCrlBuilder(crlIssuerCert, crlIssuerKey, TimeTestUtil.TEST_DATE_TIME.AddYears
                (401));
            builder.AddExtension(FACTORY.CreateExtensions().GetExpiredCertsOnCRL(), false, FACTORY.CreateASN1GeneralizedTime
                (TimeTestUtil.TEST_DATE_TIME.AddYears(399)));
            byte[] crl = builder.MakeCrl();
            ValidationReport report = PerformValidation("happyPath", TimeTestUtil.TEST_DATE_TIME, crl);
            AssertValidationReport.AssertThat(report, (a) => a.HasStatus(ValidationReport.ValidationResult.VALID).HasNumberOfFailures
                (0));
        }

        [NUnit.Framework.Test]
        public virtual void CertificateRetrieverFailureTest() {
            RetrieveTestResources("happyPath");
            byte[] crl = CreateCrl(crlIssuerCert, crlIssuerKey, TimeTestUtil.TEST_DATE_TIME.AddDays(-5), TimeTestUtil.
                TEST_DATE_TIME.AddDays(+5));
            MockIssuingCertificateRetriever mockCertificateRetriever = new MockIssuingCertificateRetriever();
            mockCertificateRetriever.OngetCrlIssuerCertificatesByNameDo((c) => {
                throw new Exception("just testing");
            }
            );
            validatorChainBuilder.WithIssuingCertificateRetrieverFactory(() => mockCertificateRetriever);
            validatorChainBuilder.WithCRLValidatorFactory(() => new CRLValidator(validatorChainBuilder));
            ValidationReport report = PerformValidation("happyPath", TimeTestUtil.TEST_DATE_TIME, crl);
            AssertValidationReport.AssertThat(report, (a) => a.HasStatus(ValidationReport.ValidationResult.INDETERMINATE
                ).HasLogItem((l) => l.WithMessage(CRLValidator.CRL_ISSUER_REQUEST_FAILED)));
        }

        [NUnit.Framework.Test]
        public virtual void ChainValidatorFailureTest() {
            RetrieveTestResources("happyPath");
            byte[] crl = CreateCrl(crlIssuerCert, crlIssuerKey, TimeTestUtil.TEST_DATE_TIME.AddDays(-5), TimeTestUtil.
                TEST_DATE_TIME.AddDays(+5));
            mockChainValidator.OnCallDo((c) => {
                throw new Exception("Just testing");
            }
            );
            ValidationReport report = PerformValidation("happyPath", TimeTestUtil.TEST_DATE_TIME, crl);
            AssertValidationReport.AssertThat(report, (a) => a.HasStatus(ValidationReport.ValidationResult.INDETERMINATE
                ).HasLogItem((l) => l.WithMessage(CRLValidator.CRL_ISSUER_CHAIN_FAILED)));
        }

        [NUnit.Framework.Test]
        public virtual void ProvidedTimeIsUsedForResponderValidation() {
            RetrieveTestResources("happyPath");
            byte[] crl = CreateCrl(crlIssuerCert, crlIssuerKey, TimeTestUtil.TEST_DATE_TIME.AddDays(-5), TimeTestUtil.
                TEST_DATE_TIME.AddDays(+5));
            mockChainValidator.OnCallDo((c) => NUnit.Framework.Assert.AreEqual(TimeTestUtil.TEST_DATE_TIME, c.checkDate
                ));
            ValidationReport report = PerformValidation("happyPath", TimeTestUtil.TEST_DATE_TIME, crl);
            AssertValidationReport.AssertThat(report, (a) => a.HasStatus(ValidationReport.ValidationResult.VALID));
        }

        [NUnit.Framework.Test]
        public virtual void CrlResponsesCrossSignedTest() {
            // Android-Conversion-Ignore-Test (Fails on android earlier with an error 'The CRL issuer does not share the root of the inspected certificate.')
            String testDataPath = SOURCE_FOLDER + "crlResponsesCrossSigned/";
            validatorChainBuilder.WithCertificateChainValidatorFactory(() => new CertificateChainValidator(validatorChainBuilder
                ));
            validatorChainBuilder.GetProperties().SetRevocationOnlineFetching(ValidatorContexts.All(), CertificateSources
                .All(), TimeBasedContexts.All(), SignatureValidationProperties.OnlineFetching.NEVER_FETCH);
            // Load CRL responses
            ValidationCrlClient crlClient = (ValidationCrlClient)validatorChainBuilder.GetProperties().GetCrlClients()
                [0];
            IX509Crl crl = (IX509Crl)CertificateUtil.ParseCrlFromStream(FileUtil.GetInputStreamForFile(testDataPath + 
                "crl1.crl"));
            crlClient.AddCrl(crl, TimeTestUtil.TEST_DATE_TIME, TimeBasedContext.HISTORICAL, RevocationDataOrigin.OTHER
                );
            crl = (IX509Crl)CertificateUtil.ParseCrlFromStream(FileUtil.GetInputStreamForFile(testDataPath + "crl2.crl"
                ));
            crlClient.AddCrl(crl, TimeTestUtil.TEST_DATE_TIME, TimeBasedContext.HISTORICAL, RevocationDataOrigin.OTHER
                );
            // Load certificates
            IX509Certificate knownCert = CertificateUtil.GenerateCertificate(new MemoryStream(File.ReadAllBytes(System.IO.Path.Combine
                (testDataPath, "cert1.crt"))));
            certificateRetriever.AddKnownCertificates(JavaUtil.ArraysAsList(knownCert));
            knownCert = CertificateUtil.GenerateCertificate(new MemoryStream(File.ReadAllBytes(System.IO.Path.Combine(
                testDataPath, "cert2.crt"))));
            certificateRetriever.AddKnownCertificates(JavaUtil.ArraysAsList(knownCert));
            // Validate
            ValidationReport report = new ValidationReport();
            ValidationContext context = new ValidationContext(ValidatorContext.REVOCATION_DATA_VALIDATOR, CertificateSource
                .SIGNER_CERT, TimeBasedContext.PRESENT);
            validatorChainBuilder.GetCRLValidator().Validate(report, context, (IX509Certificate)knownCert, crl, TimeTestUtil
                .TEST_DATE_TIME, TimeTestUtil.TEST_DATE_TIME);
            AssertValidationReport.AssertThat(report, (a) => a.HasLogItems(3, (l) => l.WithMessage(CRLValidator.CERTIFICATE_IN_ISSUER_CHAIN
                )));
        }

        private ValidationReport CheckCrlScope(String crlPath) {
            String root = SOURCE_FOLDER + "issuingDistributionPointTest/root.pem";
            String sign = SOURCE_FOLDER + "issuingDistributionPointTest/sign.pem";
            IX509Certificate rootCert = (IX509Certificate)PemFileHelper.ReadFirstChain(root)[0];
            IX509Certificate signCert = (IX509Certificate)PemFileHelper.ReadFirstChain(sign)[0];
            certificateRetriever.SetTrustedCertificates(JavaCollectionsUtil.SingletonList(rootCert));
            ValidationReport report = new ValidationReport();
            ValidationContext context = new ValidationContext(ValidatorContext.REVOCATION_DATA_VALIDATOR, CertificateSource
                .SIGNER_CERT, TimeBasedContext.PRESENT);
            validatorChainBuilder.GetCRLValidator().Validate(report, context, signCert, (IX509Crl)CertificateUtil.ParseCrlFromStream
                (FileUtil.GetInputStreamForFile(crlPath)), TimeTestUtil.TEST_DATE_TIME, TimeTestUtil.TEST_DATE_TIME);
            return report;
        }

        private void RetrieveTestResources(String path) {
            String resourcePath = SOURCE_FOLDER + path + "/";
            crlIssuerCert = (IX509Certificate)PemFileHelper.ReadFirstChain(resourcePath + "crl-issuer.cert.pem")[0];
            signCert = (IX509Certificate)PemFileHelper.ReadFirstChain(resourcePath + "sign.cert.pem")[0];
            crlIssuerKey = PemFileHelper.ReadFirstKey(SOURCE_FOLDER + "keys/crl-key.pem", KEY_PASSWORD);
            intermediateKey = PemFileHelper.ReadFirstKey(SOURCE_FOLDER + "keys/im_key.pem", KEY_PASSWORD);
        }

        private byte[] CreateCrl(IX509Certificate issuerCert, IPrivateKey issuerKey, DateTime issueDate, DateTime 
            nextUpdate) {
            return CreateCrl(issuerCert, issuerKey, issueDate, nextUpdate, null, (DateTime)TimestampConstants.UNDEFINED_TIMESTAMP_DATE
                , 0);
        }

        private byte[] CreateCrl(IX509Certificate issuerCert, IPrivateKey issuerKey, DateTime issueDate, DateTime 
            nextUpdate, IX509Certificate revokedCert, DateTime revocationDate, int reason) {
            TestCrlBuilder builder = new TestCrlBuilder(issuerCert, issuerKey, issueDate);
            if (nextUpdate != null) {
                builder.SetNextUpdate(nextUpdate);
            }
            if (revocationDate != TimestampConstants.UNDEFINED_TIMESTAMP_DATE && revokedCert != null) {
                builder.AddCrlEntry(revokedCert, revocationDate, reason);
            }
            return builder.MakeCrl();
        }

        public virtual ValidationReport PerformValidation(String testName, DateTime testDate, byte[] encodedCrl) {
            String resourcePath = SOURCE_FOLDER + testName + '/';
            String missingCertsFileName = resourcePath + "chain.pem";
            IX509Certificate[] knownCerts = PemFileHelper.ReadFirstChain(missingCertsFileName);
            certificateRetriever.AddKnownCertificates(JavaUtil.ArraysAsList<IX509Certificate>(knownCerts));
            IX509Certificate certificateUnderTest = (IX509Certificate)PemFileHelper.ReadFirstChain(resourcePath + "sign.cert.pem"
                )[0];
            ValidationReport result = new ValidationReport();
            ValidationContext context = new ValidationContext(ValidatorContext.REVOCATION_DATA_VALIDATOR, CertificateSource
                .SIGNER_CERT, TimeBasedContext.PRESENT);
            validatorChainBuilder.GetCRLValidator().Validate(result, context, certificateUnderTest, (IX509Crl)CertificateUtil
                .ParseCrlFromStream(new MemoryStream(encodedCrl)), testDate, testDate);
            return result;
        }
    }
}
