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
using iText.Commons.Bouncycastle.Cert;
using iText.Commons.Utils;
using iText.IO.Resolver.Resource;
using iText.Signatures.Testutils;
using iText.Signatures.Validation;
using iText.Signatures.Validation.Report;
using iText.Test;

namespace iText.Signatures.Validation.Lotl {
    [NUnit.Framework.Category("BouncyCastleIntegrationTest")]
    public class PivotFetcherTest : ExtendedITextTest {
        private static readonly String SOURCE_FOLDER = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/signatures/validation/lotl/PivotFetcherTest/";

        private static readonly String CERTS_FOLDER = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/signatures/certs/";

        private const String PIVOT_URL = "https://ec.europa.eu/tools/lotl/eu-lotl-pivot-1.xml";

        [NUnit.Framework.Test]
        public virtual void LotlSignedByLotlKeyFromPivotIsValidTest() {
            PivotFetcher.Result result = DownloadAndValidatePivotFiles("eu-lotl-signed-by-lotl-key.xml");
            AssertValidationReport.AssertThat(result.GetLocalReport(), (a) => a.HasStatus(ValidationReport.ValidationResult
                .VALID).HasNumberOfFailures(0));
        }

        [NUnit.Framework.Test]
        public virtual void LotlSignedByCountryKeyFromPivotTest() {
            // The pivot is trusted through the Official Journal certificate and lists the country certificate only as
            // the signer of the XX trusted list. It must not be accepted as a signer of the next pivot or of the Lotl.
            PivotFetcher.Result result = DownloadAndValidatePivotFiles("eu-lotl-signed-by-country-key.xml");
            // TODO DEVSIX-10442: certificates from country pointers must not be trusted for the pivot chain,
            //  the expected status is INVALID.
            AssertValidationReport.AssertThat(result.GetLocalReport(), (a) => a.HasStatus(ValidationReport.ValidationResult
                .VALID).HasNumberOfFailures(0));
        }

        private static PivotFetcher.Result DownloadAndValidatePivotFiles(String lotlFileName) {
            // Stands in for the certificates published in the Official Journal.
            IList<IX509Certificate> officialJournalCertificates = JavaCollectionsUtil.SingletonList(PemFileHelper.ReadFirstChain
                (CERTS_FOLDER + "signCertRsa01.pem")[0]);
            byte[] lotl = File.ReadAllBytes(System.IO.Path.Combine(SOURCE_FOLDER + lotlFileName));
            using (EuropeanLotlService lotlService = new EuropeanLotlService(new LotlFetchingProperties(new RemoveOnFailingCountryData
                ()))) {
                lotlService.WithCustomResourceRetriever(new PivotFetcherTest.PivotRetriever());
                return new PivotFetcher(lotlService).DownloadAndValidatePivotFiles(lotl, officialJournalCertificates);
            }
        }

        private sealed class PivotRetriever : IResourceRetriever {
            public Stream GetInputStreamByUrl(Uri url) {
                throw new NotSupportedException();
            }

            public byte[] GetByteArrayByUrl(Uri url) {
                if (PIVOT_URL.Equals(url.ToString())) {
                    return File.ReadAllBytes(System.IO.Path.Combine(SOURCE_FOLDER + "eu-lotl-pivot-1.xml"));
                }
                return null;
            }
        }
    }
}
