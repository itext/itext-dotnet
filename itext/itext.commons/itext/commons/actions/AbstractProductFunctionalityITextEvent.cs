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
using iText.Commons.Actions.Data;
using iText.Commons.Actions.Sequence;

namespace iText.Commons.Actions {
    /// <summary>Abstract class which defines product functionality process event.</summary>
    /// <remarks>Abstract class which defines product functionality process event. Only for internal usage.</remarks>
    public abstract class AbstractProductFunctionalityITextEvent : AbstractIdentifiedITextEvent {
        private readonly String functionalityName;

        private readonly String functionalityInfo;

        /// <summary>
        /// Creates an event associated with
        /// <see cref="iText.Commons.Actions.Sequence.SequenceId"/>.
        /// </summary>
        /// <remarks>
        /// Creates an event associated with
        /// <see cref="iText.Commons.Actions.Sequence.SequenceId"/>
        /// . It may contain auxiliary meta data.
        /// </remarks>
        /// <param name="sequenceId">is a general identifier for the event</param>
        /// <param name="productData">is a description of the product which has generated an event</param>
        /// <param name="functionalityName">is a name of the functionality</param>
        /// <param name="functionalityInfo">is a context of the functionality</param>
        protected internal AbstractProductFunctionalityITextEvent(SequenceId sequenceId, ProductData productData, 
            String functionalityName, String functionalityInfo)
            : base(sequenceId, productData, null) {
            this.functionalityName = functionalityName;
            this.functionalityInfo = functionalityInfo;
        }

        /// <summary>Returns a name of the functionality.</summary>
        /// <returns>a name of the functionality</returns>
        public virtual String GetFunctionalityName() {
            return functionalityName;
        }

        /// <summary>Returns an information about the functionality.</summary>
        /// <returns>the additional information about the functionality</returns>
        public virtual String GetFunctionalityInformation() {
            return functionalityInfo;
        }
    }
}
