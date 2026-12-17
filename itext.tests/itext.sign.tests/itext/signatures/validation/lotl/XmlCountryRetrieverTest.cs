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
using iText.Test;

namespace iText.Signatures.Validation.Lotl {
    [NUnit.Framework.Category("IntegrationTest")]
    public class XmlCountryRetrieverTest : ExtendedITextTest {
        private static readonly String SOURCE_FOLDER = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/signatures/validation/lotl" + "/XmlCertificateRetrieverTest/";

        private const String INJECTED_TSL_LOCATION = "attacker.example/tl.xml";

        private const String OTHER_TSL_POINTER = "<OtherTSLPointer>" + "<TSLLocation>" + INJECTED_TSL_LOCATION + "</TSLLocation>"
             + "<AdditionalInformation>" + "<OtherInformation><SchemeTerritory>XX</SchemeTerritory></OtherInformation>"
             + "<OtherInformation><MimeType>application/vnd.etsi.tsl+xml</MimeType></OtherInformation>" + "</AdditionalInformation>"
             + "</OtherTSLPointer>";

        [NUnit.Framework.Test]
        public virtual void ReadLotlCertificatesTest() {
            String xmlPath = SOURCE_FOLDER + "eu-lotl.xml";
            XmlCountryRetriever xmlCountryRetriever = new XmlCountryRetriever();
            IList<CountrySpecificLotl> otherCountryList = xmlCountryRetriever.GetAllCountriesLotlFilesLocation(iText.Commons.Utils.FileUtil.GetInputStreamForFile
                (System.IO.Path.Combine(xmlPath)), new LotlFetchingProperties(new ThrowExceptionOnFailingCountryData()
                ));
            NUnit.Framework.Assert.AreEqual(32, otherCountryList.Count);
            foreach (CountrySpecificLotl countrySpecificLotl in otherCountryList) {
                NUnit.Framework.Assert.IsNotNull(countrySpecificLotl.GetSchemeTerritory(), "Scheme territory should not be null for country: "
                     + countrySpecificLotl.GetTslLocation());
                NUnit.Framework.Assert.IsNotNull(countrySpecificLotl.GetTslLocation(), "TSL location should not be null for country: "
                     + countrySpecificLotl.GetSchemeTerritory());
            }
        }

        [NUnit.Framework.Test]
        public virtual void TslPointerOutsideSignatureIsReadTest() {
            IList<CountrySpecificLotl> otherCountryList = new XmlCountryRetriever().GetAllCountriesLotlFilesLocation(CreateLotl
                (OTHER_TSL_POINTER, ""), new LotlFetchingProperties(new ThrowExceptionOnFailingCountryData()));
            NUnit.Framework.Assert.AreEqual(1, otherCountryList.Count);
            NUnit.Framework.Assert.AreEqual("XX", otherCountryList[0].GetSchemeTerritory());
            NUnit.Framework.Assert.AreEqual(INJECTED_TSL_LOCATION, otherCountryList[0].GetTslLocation());
        }

        [NUnit.Framework.Test]
        public virtual void TslPointerInsideSignatureIsIgnoredTest() {
            IList<CountrySpecificLotl> otherCountryList = new XmlCountryRetriever().GetAllCountriesLotlFilesLocation(CreateLotl
                ("", OTHER_TSL_POINTER), new LotlFetchingProperties(new ThrowExceptionOnFailingCountryData()));
            NUnit.Framework.Assert.IsTrue(otherCountryList.IsEmpty());
        }

        private static Stream CreateLotl(String pointersContent, String signatureObjectContent) {
            String xml = "<TrustServiceStatusList xmlns=\"http://uri.etsi.org/02231/v2#\">" + "<SchemeInformation><PointersToOtherTSL>"
                 + pointersContent + "</PointersToOtherTSL>" + "</SchemeInformation>" + "<ds:Signature xmlns:ds=\"http://www.w3.org/2000/09/xmldsig#\">"
                 + "<ds:Object>" + signatureObjectContent + "</ds:Object>" + "</ds:Signature>" + "</TrustServiceStatusList>";
            return new MemoryStream(xml.GetBytes(System.Text.Encoding.UTF8));
        }
    }
}
