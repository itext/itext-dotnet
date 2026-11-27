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
using System.Runtime.CompilerServices;
using iText.Commons.Actions.Processors;
using iText.Commons.Actions.Sequence;
using iText.Commons.Datastructures;
using iText.Commons.Internal.Runtime;
using iText.Commons.Logs;
using iText.Commons.Utils;

namespace iText.Commons.Actions {
    /// <summary>The class that verifies the product functionality.</summary>
    /// <remarks>The class that verifies the product functionality. Only for internal usage.</remarks>
    public sealed class ProductFunctionalityVerifier : IEventHandler {
        private static readonly LazyLogger LOGGER = new LazyLogger(typeof(ProductFunctionalityVerifier));

        private readonly Object Lock = new Object();

        private readonly ConditionalWeakTable<SequenceId, ProductFunctionalityVerifier.VerificationResult> verificationResultMap
             = new ConditionalWeakTable<SequenceId, ProductFunctionalityVerifier.VerificationResult>();

        public void OnEvent(IEvent @event) {
            if (@event is AbstractProductFunctionalityITextEvent) {
                AbstractProductFunctionalityITextEvent fEvent = (AbstractProductFunctionalityITextEvent)@event;
                SequenceId sequenceId = fEvent.GetSequenceId();
                if (sequenceId != null) {
                    ITextProductEventProcessor iActiveProcessor = ProductEventHandler.INSTANCE.GetActiveProcessor(fEvent.GetProductName
                        ());
                    // TODO DEVSIX-8808 add isFunctionalityAvailable into ITextProductEventProcessor
                    AbstractITextProductEventProcessor activeProcessor = iActiveProcessor is AbstractITextProductEventProcessor
                         ? (AbstractITextProductEventProcessor)iActiveProcessor : null;
                    bool isVerified = activeProcessor != null && activeProcessor.IsFunctionalityAvailable(fEvent);
                    lock (Lock) {
                        if (verificationResultMap.ContainsKey(sequenceId)) {
                            verificationResultMap.Get(sequenceId).AddResult(isVerified, fEvent);
                        }
                        else {
                            verificationResultMap.Put(sequenceId, new ProductFunctionalityVerifier.VerificationResult(isVerified, fEvent
                                ));
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Returns a verification result for the functionality associated with the passed
        /// <see cref="iText.Commons.Actions.Sequence.SequenceId"/>.
        /// </summary>
        /// <param name="sequenceId">is an identifier for the functionality</param>
        /// <returns>
        /// 
        /// <see langword="true"/>
        /// if the functionality is verified,
        /// <see langword="false"/>
        /// if the functionality is not verified,
        /// and
        /// <see langword="null"/>
        /// if the functionality is not processed yet
        /// </returns>
        public bool? IsVerified(SequenceId sequenceId) {
            lock (Lock) {
                if (verificationResultMap.ContainsKey(sequenceId)) {
                    ProductFunctionalityVerifier.VerificationResult verificationResult = verificationResultMap.Get(sequenceId);
                    verificationResult.LogMessages();
                    return verificationResult.IsVerified();
                }
                return null;
            }
        }

        private class VerificationResult {
            private bool isVerifiedResult = true;

            private readonly ICollection<Tuple2<String, String>> messages = new HashSet<Tuple2<String, String>>();

//\cond DO_NOT_DOCUMENT
            internal VerificationResult(bool isVerified, AbstractProductFunctionalityITextEvent fEvent) {
                AddResult(isVerified, fEvent);
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal virtual void AddResult(bool isVerified, AbstractProductFunctionalityITextEvent fEvent) {
                this.isVerifiedResult &= isVerified;
                if (!isVerified) {
                    this.messages.Add(new Tuple2<String, String>(fEvent.GetFunctionalityName(), fEvent.GetFunctionalityInformation
                        ()));
                }
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal virtual bool IsVerified() {
                return isVerifiedResult;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal virtual void LogMessages() {
                foreach (Tuple2<String, String> message in messages) {
                    LOGGER.Warn(() => MessageFormatUtil.Format(CommonsLogMessageConstant.FUNCTIONALITY_IS_NOT_SUPPORTED, message
                        .GetFirst(), message.GetSecond()));
                }
                messages.Clear();
            }
//\endcond
        }
    }
}
