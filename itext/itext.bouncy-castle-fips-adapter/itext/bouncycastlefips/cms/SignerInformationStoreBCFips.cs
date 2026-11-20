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
using iText.Commons.Bouncycastle.Cms;

namespace iText.Bouncycastlefips.Cms {
    /// <summary>
    /// Wrapper class for
    /// <see cref="Org.BouncyCastle.Cms.SignerInformationStore"/>.
    /// </summary>
    public class SignerInformationStoreBCFips : ISignerInformationStore {
        private readonly SignerInformationStore signerInformationStore;

        /// <summary>
        /// Creates new wrapper instance for
        /// <see cref="Org.BouncyCastle.Cms.SignerInformationStore"/>.
        /// </summary>
        /// <param name="signerInformationStore">
        /// 
        /// <see cref="Org.BouncyCastle.Cms.SignerInformationStore"/>
        /// to be wrapped
        /// </param>
        public SignerInformationStoreBCFips(SignerInformationStore signerInformationStore) {
            this.signerInformationStore = signerInformationStore;
        }

        /// <summary>Gets actual org.bouncycastle object being wrapped.</summary>
        /// <returns>
        /// wrapped
        /// <see cref="Org.BouncyCastle.Cms.SignerInformationStore"/>.
        /// </returns>
        public virtual SignerInformationStore GetSignerInformationStore() {
            return signerInformationStore;
        }

        /// <summary><inheritDoc/></summary>
        public virtual IList<ISignerInformation> GetSigners() {
            ICollection<SignerInformation> signers = signerInformationStore.GetAll();
            IList<ISignerInformation> signersInformation = new List<ISignerInformation>(signers.Count);
            foreach (SignerInformation signer in signers) {
                signersInformation.Add(new SignerInformationBCFips(signer));
            }
            return signersInformation;
        }

        /// <summary><inheritDoc/></summary>
        public virtual int Size() {
            return signerInformationStore.Count;
        }
    }
}
