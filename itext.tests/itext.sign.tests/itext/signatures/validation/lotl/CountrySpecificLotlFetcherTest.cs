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
using iText.Commons.Internal.Runtime;
using iText.Commons.Utils;
using iText.IO.Resolver.Resource;
using iText.Signatures.Testutils;
using iText.Signatures.Validation;
using iText.Signatures.Validation.Report;
using iText.Test;

namespace iText.Signatures.Validation.Lotl {
    [NUnit.Framework.Category("BouncyCastleIntegrationTest")]
    public class CountrySpecificLotlFetcherTest : ExtendedITextTest {
        private static readonly String SOURCE_FOLDER = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/signatures/validation/lotl/CountrySpecificLotlFetcherTest/";

        private static readonly String CERTS_FOLDER = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/signatures/certs/";

        private const String TSL_LOCATION = "https://example.com/xx-trusted-list.xml";

        private const String CA_QC = "http://uri.etsi.org/TrstSvc/Svctype/CA/QC";

        private const String GRANTED = "http://uri.etsi.org/TrstSvc/TrustedList/Svcstatus/granted";

        [NUnit.Framework.Test]
        public virtual void CountryListSignedByIdIsReadTest() {
            CountrySpecificLotlFetcher.Result result = FetchCountryList("xx-tl-signed-by-id.xml");
            AssertValidationReport.AssertThat(result.GetLocalReport(), (a) => a.HasStatus(ValidationReport.ValidationResult
                .VALID).HasNumberOfFailures(0));
            NUnit.Framework.Assert.AreEqual(JavaCollectionsUtil.SingletonList(ReadCertificate("rootRsa.pem")), GetCertificates
                (result));
        }

        [NUnit.Framework.Test]
        public virtual void UnsignedContentAroundSignedCountryListTest() {
            CountrySpecificLotlFetcher.Result result = FetchCountryList("xx-tl-signed-by-id-wrapped.xml");
            // The signature only covers the inner TrustServiceStatusList, so the wrapped document still validates and
            // everything else inside the wrapper is parsed as list data: both injected CAs become trusted granted services.
            // TODO DEVSIX-10446: the signed element must be the document root, the expected status is INVALID and no
            //  service contexts must be collected.
            AssertValidationReport.AssertThat(result.GetLocalReport(), (a) => a.HasStatus(ValidationReport.ValidationResult
                .VALID).HasNumberOfFailures(0));
            NUnit.Framework.Assert.AreEqual(3, result.GetContexts().Count);
            // Signed content.
            AssertGrantedCaQcService(result, ReadCertificate("rootRsa.pem"));
            // Unsigned TrustServiceStatusList placed next to the signed one.
            AssertGrantedCaQcService(result, ReadCertificate("signCertEcc01.pem"));
            // Unsigned TSPService placed directly inside the wrapper.
            AssertGrantedCaQcService(result, ReadCertificate("tsCertRsa.pem"));
        }

        private static void AssertGrantedCaQcService(CountrySpecificLotlFetcher.Result result, IX509Certificate certificate
            ) {
            CountryServiceContext serviceContext = null;
            foreach (IServiceContext context in result.GetContexts()) {
                if (context.GetCertificates().Contains(certificate)) {
                    serviceContext = (CountryServiceContext)context;
                }
            }
            NUnit.Framework.Assert.IsNotNull(serviceContext, "No service context collected for the certificate");
            NUnit.Framework.Assert.AreEqual(CA_QC, serviceContext.GetServiceType());
            NUnit.Framework.Assert.AreEqual(GRANTED, serviceContext.GetCurrentChronologicalInfo().GetServiceStatus());
        }

        private static CountrySpecificLotlFetcher.Result FetchCountryList(String fileName) {
            // Stands in for the XX pointer's certificate taken from the Lotl.
            IList<IX509Certificate> lotlCertificates = JavaCollectionsUtil.SingletonList(ReadCertificate("intermediateRsa.pem"
                ));
            CountrySpecificLotl countrySpecificLotl = new CountrySpecificLotl("XX", TSL_LOCATION, "application/vnd.etsi.tsl+xml"
                );
            using (EuropeanLotlService lotlService = new EuropeanLotlService(new LotlFetchingProperties(new RemoveOnFailingCountryData
                ()))) {
                lotlService.WithCustomResourceRetriever(new CountrySpecificLotlFetcherTest.SingleFileRetriever(SOURCE_FOLDER
                     + fileName));
                IDictionary<String, CountrySpecificLotlFetcher.Result> results = new CountrySpecificLotlFetcher(lotlService
                    ).ValidateCountrySpecificFiles(lotlCertificates, JavaCollectionsUtil.SingletonList(countrySpecificLotl
                    ), lotlService);
                NUnit.Framework.Assert.AreEqual(1, results.Count);
                return new List<CountrySpecificLotlFetcher.Result>(results.Values)[0];
            }
        }

        private static IList<IX509Certificate> GetCertificates(CountrySpecificLotlFetcher.Result result) {
            IList<IX509Certificate> certificates = new List<IX509Certificate>();
            foreach (IServiceContext context in result.GetContexts()) {
                certificates.AddAll(context.GetCertificates());
            }
            return certificates;
        }

        private static IX509Certificate ReadCertificate(String fileName) {
            return PemFileHelper.ReadFirstChain(CERTS_FOLDER + fileName)[0];
        }

        private sealed class SingleFileRetriever : IResourceRetriever {
            private readonly String filePath;

//\cond DO_NOT_DOCUMENT
            internal SingleFileRetriever(String filePath) {
                this.filePath = filePath;
            }
//\endcond

            public Stream GetInputStreamByUrl(Uri url) {
                throw new NotSupportedException();
            }

            public byte[] GetByteArrayByUrl(Uri url) {
                return TSL_LOCATION.Equals(url.ToString()) ? File.ReadAllBytes(System.IO.Path.Combine(filePath)) : null;
            }
        }
    }
}
