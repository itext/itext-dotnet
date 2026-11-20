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
using iText.Commons.Bouncycastle.Asn1;

namespace iText.Commons.Bouncycastle.Asn1.X500 {
    /// <summary>
    /// This interface represents the wrapper for X500Name that provides the ability
    /// to switch between bouncy-castle and bouncy-castle FIPS implementations.
    /// </summary>
    public interface IX500Name : IAsn1Encodable {
        /// <summary>Gets the RFC2253 name.</summary>
        /// <returns>the RFC2253 name</returns>
        String GetName();

        /// <summary>Gets byte array representation of a wrapped X500Name.</summary>
        /// <returns>byte array representation of a wrapped X500Name</returns>
        byte[] GetEncoded();

        /// <summary>Calls equals method for wrapped X500Name objects.</summary>
        /// <param name="compareTo">to compare</param>
        /// <returns>the result of comparison</returns>
        bool IsEqualTo(IX500Name compareTo);
    }
}
