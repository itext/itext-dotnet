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
using Org.BouncyCastle.Pkix;

namespace iText.Bouncycastlefips.Cert {
    /// <summary>
    /// Wrapper class for
    /// <see cref="Org.BouncyCastle.Pkix.PkixBuilderParameters"/>.
    /// </summary>
    public class PKIXBuilderParametersBCFips : IPKIXBuilderParameters {
        private readonly PkixBuilderParameters parameters;

        /// <summary>
        /// Creates new wrapper instance for
        /// <see cref="Org.BouncyCastle.Pkix.PkixBuilderParameters"/>.
        /// </summary>
        /// <param name="parameters">
        ///
        /// <see cref="Org.BouncyCastle.Pkix.PkixBuilderParameters"/>
        /// to be wrapped
        /// </param>
        public PKIXBuilderParametersBCFips(PkixBuilderParameters parameters) {
            this.parameters = parameters;
        }

        /// <summary>Gets actual org.bouncycastle object being wrapped.</summary>
        /// <returns>
        /// wrapped
        /// <see cref="Org.BouncyCastle.Pkix.PkixBuilderParameters"/>.
        /// </returns>
        public virtual PkixBuilderParameters GetParameters() {
            return parameters;
        }

        /// <summary><inheritDoc/></summary>
        public virtual void AddCertStore(ICertStore certStore) {
            parameters.AddCertStore(((CertStoreBCFips)certStore).GetCertStore());
        }

        /// <summary><inheritDoc/></summary>
        public virtual void SetRevocationEnabled(bool revocationEnabled) {
            parameters.IsRevocationEnabled = revocationEnabled;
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
            iText.Bouncycastlefips.Cert.PKIXBuilderParametersBCFips that =
                (iText.Bouncycastlefips.Cert.PKIXBuilderParametersBCFips)o;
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
