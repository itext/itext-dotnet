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
using iText.Commons.Bouncycastle.Cert;
using iText.Commons.Utils;
using Org.BouncyCastle.Cert;

namespace iText.Bouncycastlefips.Cert {
    /// <summary>
    /// Wrapper class that holds a collection of
    /// <see cref="Org.BouncyCastle.Cert.X509Certificate"/>
    /// objects used as parameters for building a cert store.
    /// </summary>
    public class CollectionCertStoreParametersBCFips : ICollectionCertStoreParameters {
        private readonly ICollection<X509Certificate> parameters;

        /// <summary>
        /// Creates new wrapper instance from the supplied collection of certificates.
        /// </summary>
        /// <param name="parameters">
        /// collection of
        /// <see cref="Org.BouncyCastle.Cert.X509Certificate"/>
        /// to be wrapped
        /// </param>
        public CollectionCertStoreParametersBCFips(ICollection<X509Certificate> parameters) {
            this.parameters = parameters;
        }

        /// <summary>Gets wrapped certificate collection.</summary>
        /// <returns>
        /// wrapped collection of
        /// <see cref="Org.BouncyCastle.Cert.X509Certificate"/>.
        /// </returns>
        public virtual ICollection<X509Certificate> GetParameters() {
            return parameters;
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
            iText.Bouncycastlefips.Cert.CollectionCertStoreParametersBCFips that =
                (iText.Bouncycastlefips.Cert.CollectionCertStoreParametersBCFips)o;
            return Object.Equals(parameters, that.parameters);
        }

        /// <summary>Returns a hash code value based on the wrapped object.</summary>
        public override int GetHashCode() {
            return JavaUtil.ArraysHashCode(parameters);
        }

        /// <summary>
        /// Delegates
        /// <c>toString</c>
        /// method call to the wrapped object.
        /// </summary>
        public override String ToString() {
            return parameters.ToString();
        }
    }
}
