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
using iText.Commons.Actions.Contexts;
using iText.Commons.Actions.Data;
using iText.Commons.Actions.Sequence;

namespace iText.Commons.Actions {
    /// <summary>Represents an event with a unique identifier.</summary>
    /// <remarks>
    /// Represents an event with a unique identifier.
    /// <para />
    /// Only for internal usage.
    /// </remarks>
    public abstract class AbstractIdentifiedITextEvent : AbstractContextBasedITextEvent {
        private readonly WeakReference sequenceId;

        /// <summary>Creates an event with a unique identifier.</summary>
        /// <param name="sequenceId">is an identifier of event source</param>
        /// <param name="productData">is a description of the product which has generated an event</param>
        /// <param name="metaInfo">is an auxiliary meta info</param>
        protected internal AbstractIdentifiedITextEvent(SequenceId sequenceId, ProductData productData, IMetaInfo 
            metaInfo)
            : base(productData, metaInfo) {
            this.sequenceId = new WeakReference(sequenceId);
        }

        /// <summary>Retrieves an identifier of event source.</summary>
        /// <returns>an identifier of event source</returns>
        public virtual SequenceId GetSequenceId() {
            return (SequenceId)sequenceId.Target;
        }
    }
}
