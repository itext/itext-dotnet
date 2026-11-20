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
using System.Collections.Generic;
using Org.BouncyCastle.Cms;
using Org.BouncyCastle.Utilities.Collections;
using iText.Bouncycastle.Cms;
using iText.Bouncycastle.X509;
using iText.Commons.Bouncycastle.Cert;
using iText.Commons.Bouncycastle.Cms;
using Org.BouncyCastle.X509;

namespace iText.Bouncycastle.Cert {
    /// <summary>
    /// Wrapper class for
    /// <see cref="Org.BouncyCastle.Cms.SignerInformation"/>.
    /// </summary>
    public class X509CertificateHolderStoreBC : IX509CertificateHolderStore {
        private readonly IStore<X509Certificate> store;

        /// <summary>Creates new wrapper instance for Store of X509CertificateHolder.</summary>
        /// <param name="store">to be wrapped</param>
        public X509CertificateHolderStoreBC(IStore<X509Certificate> store) {
            this.store = store;
        }

        /// <summary>Gets actual org.bouncycastle object being wrapped.</summary>
        /// <returns>wrapped store</returns>
        public virtual IStore<X509Certificate> GetStore() {
            return store;
        }

        /// <summary><inheritDoc/></summary>
        public virtual IList<IX509Certificate> GetAll() {
            return GetMatches(null);
        }

        /// <summary><inheritDoc/></summary>
        public virtual IList<IX509Certificate> GetMatches(ISignerID signerId) {
            SignerID signerIdSelector = signerId == null ? null : ((SignerIDBC)signerId).GetSignerId();
            IEnumerable<X509Certificate> holders = store.EnumerateMatches(signerIdSelector);
            IList<IX509Certificate> result = new List<IX509Certificate>();
            foreach (X509Certificate holder in holders) {
                result.Add(new X509CertificateBC(holder));
            }
            return result;
        }
    }
}
