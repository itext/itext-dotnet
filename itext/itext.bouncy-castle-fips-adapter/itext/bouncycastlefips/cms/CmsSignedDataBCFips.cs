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
using Org.BouncyCastle.Cms;
using iText.Bouncycastlefips.Cert;
using iText.Commons.Bouncycastle.Cert;
using iText.Commons.Bouncycastle.Cms;

namespace iText.Bouncycastlefips.Cms {
    /// <summary>
    /// Wrapper class for
    /// <see cref="Org.BouncyCastle.Cms.CmsSignedData"/>.
    /// </summary>
    public class CmsSignedDataBCFips : ICmsSignedData {
        private readonly CmsSignedData cmsSignedData;

        /// <summary>
        /// Creates new wrapper instance for
        /// <see cref="Org.BouncyCastle.Cms.CmsSignedData"/>.
        /// </summary>
        /// <param name="cmsSignedData">
        /// 
        /// <see cref="Org.BouncyCastle.Cms.CmsSignedData"/>
        /// to be wrapped
        /// </param>
        public CmsSignedDataBCFips(CmsSignedData cmsSignedData) {
            this.cmsSignedData = cmsSignedData;
        }

        /// <summary>
        /// Gets the wrapped
        /// <see cref="Org.BouncyCastle.Cms.CmsSignedData"/>
        /// object.
        /// </summary>
        /// <returns>
        /// the wrapped
        /// <see cref="Org.BouncyCastle.Cms.CmsSignedData"/>
        /// object.
        /// </returns>
        public virtual CmsSignedData GetCmsSignedData() {
            return cmsSignedData;
        }

        /// <summary><inheritDoc/></summary>
        public virtual ISignerInformationStore GetSignerInfos() {
            return new SignerInformationStoreBCFips(cmsSignedData.GetSignerInfos());
        }

        /// <summary><inheritDoc/></summary>
        public virtual IX509CertificateHolderStore GetCertificates() {
            return new X509CertificateHolderStoreBCFips(cmsSignedData.GetCertificates());
        }
    }
}
