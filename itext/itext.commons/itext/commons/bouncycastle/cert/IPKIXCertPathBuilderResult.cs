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

namespace iText.Commons.Bouncycastle.Cert {
    /// <summary>
    /// This interface represents the wrapper for PKIXCertPathBuilderResult that provides the ability
    /// to switch between bouncy-castle and bouncy-castle FIPS implementations.
    /// </summary>
    public interface IPKIXCertPathBuilderResult {
        /// <summary>Retrieves the trust anchor that terminates the built certification path.</summary>
        /// <returns>
        /// the
        /// <see cref="ITrustAnchor"/>
        /// the path terminates at, or
        /// <see langword="null"/>
        /// if none
        /// </returns>
        ITrustAnchor GetTrustAnchor();

        /// <summary>Retrieves the built certification path.</summary>
        /// <returns>
        /// the
        /// <see cref="Java.Security.Cert.CertPath"/>
        /// describing the built path
        /// </returns>
        IList<IX509Certificate> GetCertPath();
    }
}
