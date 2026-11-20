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
using iText.Commons.Bouncycastle.Cert;
using iText.Commons.Utils;
using Org.BouncyCastle.Utilities.Collections;
using Org.BouncyCastle.X509;

namespace iText.Bouncycastle.Cert {
    /// <summary>
    /// Wrapper class for
    /// <see cref="Org.BouncyCastle.Utilities.Collections.IStore{T}"/>
    /// of
    /// <see cref="Org.BouncyCastle.X509.X509Certificate"/>.
    /// </summary>
    public class CertStoreBC : ICertStore {
        private readonly IStore<X509Certificate> certStore;

        /// <summary>
        /// Creates new wrapper instance for
        /// <see cref="Org.BouncyCastle.Utilities.Collections.IStore{T}"/>.
        /// </summary>
        /// <param name="certStore">
        ///
        /// <see cref="Org.BouncyCastle.Utilities.Collections.IStore{T}"/>
        /// to be wrapped
        /// </param>
        public CertStoreBC(IStore<X509Certificate> certStore) {
            this.certStore = certStore;
        }

        /// <summary>Gets actual org.bouncycastle object being wrapped.</summary>
        /// <returns>
        /// wrapped
        /// <see cref="Org.BouncyCastle.Utilities.Collections.IStore{T}"/>.
        /// </returns>
        public virtual IStore<X509Certificate> GetCertStore() {
            return certStore;
        }

        /// <summary>Indicates whether some other object is "equal to" this one.</summary>
        /// <remarks>Indicates whether some other object is "equal to" this one. Compares wrapped objects.</remarks>
        public override bool Equals(Object o) {
            if (this == o) {
                return true;
            }
            if (o == null || GetType() != o.GetType()) {
                return false;
            }
            iText.Bouncycastle.Cert.CertStoreBC that = (iText.Bouncycastle.Cert.CertStoreBC)o;
            return Object.Equals(certStore, that.certStore);
        }

        /// <summary>Returns a hash code value based on the wrapped object.</summary>
        public override int GetHashCode() {
            return JavaUtil.ArraysHashCode(certStore);
        }

        /// <summary>
        /// Delegates
        /// <c>toString</c>
        /// method call to the wrapped object.
        /// </summary>
        public override String ToString() {
            return certStore.ToString();
        }
    }
}
