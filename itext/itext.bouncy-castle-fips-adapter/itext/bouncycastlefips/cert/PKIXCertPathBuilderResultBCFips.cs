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
using Org.BouncyCastle.Pkix;

namespace iText.Bouncycastlefips.Cert {
    /// <summary>
    /// Wrapper class for
    /// <see cref="Org.BouncyCastle.Pkix.PkixCertPathBuilderResult"/>.
    /// </summary>
    public class PKIXCertPathBuilderResultBCFips : IPKIXCertPathBuilderResult {
        private readonly PkixCertPathBuilderResult result;

        /// <summary>
        /// Creates new wrapper instance for
        /// <see cref="Org.BouncyCastle.Pkix.PkixCertPathBuilderResult"/>.
        /// </summary>
        /// <param name="result">
        ///
        /// <see cref="Org.BouncyCastle.Pkix.PkixCertPathBuilderResult"/>
        /// to be wrapped
        /// </param>
        public PKIXCertPathBuilderResultBCFips(PkixCertPathBuilderResult result) {
            this.result = result;
        }

        /// <summary>Gets actual org.bouncycastle object being wrapped.</summary>
        /// <returns>
        /// wrapped
        /// <see cref="Org.BouncyCastle.Pkix.PkixCertPathBuilderResult"/>.
        /// </returns>
        public virtual PkixCertPathBuilderResult GetResult() {
            return result;
        }

        /// <summary><inheritDoc/></summary>
        public virtual ITrustAnchor GetTrustAnchor() {
            TrustAnchor anchor = result.TrustAnchor;
            return anchor == null ? null : new TrustAnchorBCFips(anchor);
        }

        /// <summary><inheritDoc/></summary>
        public virtual IList<IX509Certificate> GetCertPath() {
            PkixCertPath certPath = result.CertPath;
            IList<IX509Certificate> wrapped = new List<IX509Certificate>();
            if (certPath != null) {
                foreach (X509Certificate cert in certPath.Certificates) {
                    wrapped.Add(new X509CertificateBCFips(cert));
                }
            }
            return wrapped;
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
            iText.Bouncycastlefips.Cert.PKIXCertPathBuilderResultBCFips that =
                (iText.Bouncycastlefips.Cert.PKIXCertPathBuilderResultBCFips)o;
            return Object.Equals(result, that.result);
        }

        /// <summary>Returns a hash code value based on the wrapped object.</summary>
        public override int GetHashCode() {
            return JavaUtil.ArraysHashCode(result);
        }

        /// <summary>
        /// Delegates
        /// <c>toString</c>
        /// method call to the wrapped object.
        /// </summary>
        public override String ToString() {
            return result.ToString();
        }
    }
}
