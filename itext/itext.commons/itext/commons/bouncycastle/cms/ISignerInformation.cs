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
using iText.Commons.Bouncycastle.Cert;

namespace iText.Commons.Bouncycastle.Cms {
    /// <summary>
    /// This interface represents the wrapper for SignerInformation that provides the ability
    /// to switch between bouncy-castle and bouncy-castle FIPS implementations.
    /// </summary>
    public interface ISignerInformation {
        /// <summary>
        /// Calls actual
        /// <c>getSID</c>
        /// method for the wrapped SignerInformation object.
        /// </summary>
        /// <returns>
        /// 
        /// <see cref="ISignerID"/>
        /// the wrapper for received SignerId object.
        /// </returns>
        ISignerID GetSID();

        /// <summary>Verify that the given verifier can successfully verify the signature on this ISignerInformation object.
        ///     </summary>
        /// <param name="certificate">certificate for verification.</param>
        /// <returns>
        /// 
        /// <see langword="true"/>
        /// if the signer information is verified,
        /// <see langword="false"/>
        /// otherwise.
        /// </returns>
        bool Verify(IX509Certificate certificate);
    }
}
