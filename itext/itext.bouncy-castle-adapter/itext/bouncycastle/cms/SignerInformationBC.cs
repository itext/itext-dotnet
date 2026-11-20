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
using iText.Bouncycastle.Operator;
using iText.Bouncycastle.X509;
using iText.Commons.Bouncycastle.Cert;
using iText.Commons.Bouncycastle.Cms;

namespace iText.Bouncycastle.Cms {
    /// <summary>
    /// Wrapper class for
    /// <see cref="Org.BouncyCastle.Cms.SignerInformation"/>.
    /// </summary>
    public class SignerInformationBC : ISignerInformation {
        private readonly SignerInformation signerInformation;

        /// <summary>
        /// Creates new wrapper instance for
        /// <see cref="Org.BouncyCastle.Cms.SignerInformation"/>.
        /// </summary>
        /// <param name="signerInformation">
        /// 
        /// <see cref="Org.BouncyCastle.Cms.SignerInformation"/>
        /// to be wrapped
        /// </param>
        public SignerInformationBC(SignerInformation signerInformation) {
            this.signerInformation = signerInformation;
        }

        /// <summary>Gets actual org.bouncycastle object being wrapped.</summary>
        /// <returns>
        /// wrapped
        /// <see cref="Org.BouncyCastle.Cms.SignerInformation"/>.
        /// </returns>
        public virtual SignerInformation GetSignerInformation() {
            return signerInformation;
        }

        /// <summary><inheritDoc/></summary>
        public virtual ISignerID GetSID() {
            return new SignerIDBC(signerInformation.SignerID);
        }

        /// <summary><inheritDoc/></summary>
        public virtual bool Verify(IX509Certificate certificate) {
            try {
                return signerInformation.Verify(((X509CertificateBC)certificate).GetCertificate());
            }
            catch (CmsException e) {
                throw new CmsExceptionBC(e);
            }
        }
    }
}
