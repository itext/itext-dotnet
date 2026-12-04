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
using iText.Commons.Actions.Processors;
using iText.Commons.Actions.Sequence;
using iText.Commons.Logs;
using iText.Test;
using iText.Test.Attributes;

namespace iText.Commons.Actions {
    [NUnit.Framework.Category("UnitTest")]
    public class ProductFunctionalityVerifierTest : ExtendedITextTest {
        [NUnit.Framework.SetUp]
        public virtual void BeforeEach() {
            ProductEventHandler.INSTANCE.ClearProcessors();
        }

        [NUnit.Framework.TearDown]
        public virtual void AfterEach() {
            ProductEventHandler.INSTANCE.ClearProcessors();
        }

        [NUnit.Framework.Test]
        [LogMessage(CommonsLogMessageConstant.FUNCTIONALITY_IS_NOT_SUPPORTED, LogLevel = LogLevelConstants.WARN)]
        public virtual void NoProcessorIsVerifiedTest() {
            ProductFunctionalityVerifier verifier = new ProductFunctionalityVerifier();
            SequenceId sequenceId = new SequenceId();
            NUnit.Framework.Assert.IsNull(verifier.IsVerified(sequenceId));
            ProductFunctionalityVerifierTest.TestFunctionalityEvent @event = new ProductFunctionalityVerifierTest.TestFunctionalityEvent
                (sequenceId);
            verifier.OnEvent(@event);
            NUnit.Framework.Assert.IsFalse((bool)verifier.IsVerified(sequenceId));
        }

        [NUnit.Framework.Test]
        [LogMessage(CommonsLogMessageConstant.FUNCTIONALITY_IS_NOT_SUPPORTED, LogLevel = LogLevelConstants.WARN)]
        public virtual void ProcessorFuncNotAvailableIsVerifiedTest() {
            ProductEventHandler handler = ProductEventHandler.INSTANCE;
            handler.AddProcessor(new ProductFunctionalityVerifierTest.TestCommonsProductProcessor(false));
            ProductFunctionalityVerifier verifier = new ProductFunctionalityVerifier();
            SequenceId sequenceId = new SequenceId();
            NUnit.Framework.Assert.IsNull(verifier.IsVerified(sequenceId));
            ProductFunctionalityVerifierTest.TestFunctionalityEvent @event = new ProductFunctionalityVerifierTest.TestFunctionalityEvent
                (sequenceId);
            NUnit.Framework.Assert.IsNotNull(ProductEventHandler.INSTANCE.GetActiveProcessor(@event.GetProductName()));
            verifier.OnEvent(@event);
            NUnit.Framework.Assert.IsFalse((bool)verifier.IsVerified(sequenceId));
        }

        [NUnit.Framework.Test]
        public virtual void ProcessorFuncAvailableIsVerifiedTest() {
            ProductEventHandler handler = ProductEventHandler.INSTANCE;
            handler.AddProcessor(new ProductFunctionalityVerifierTest.TestCommonsProductProcessor(true));
            ProductFunctionalityVerifier verifier = new ProductFunctionalityVerifier();
            SequenceId sequenceId = new SequenceId();
            NUnit.Framework.Assert.IsNull(verifier.IsVerified(sequenceId));
            ProductFunctionalityVerifierTest.TestFunctionalityEvent @event = new ProductFunctionalityVerifierTest.TestFunctionalityEvent
                (sequenceId);
            NUnit.Framework.Assert.IsNotNull(ProductEventHandler.INSTANCE.GetActiveProcessor(@event.GetProductName()));
            verifier.OnEvent(@event);
            NUnit.Framework.Assert.IsTrue((bool)verifier.IsVerified(sequenceId));
        }

        private class TestFunctionalityEvent : AbstractProductFunctionalityITextEvent {
            public TestFunctionalityEvent(SequenceId sequenceId)
                : base(sequenceId, CommonsProductData.GetInstance(), "test functionality", "test context") {
            }
        }

        private class TestCommonsProductProcessor : AbstractITextProductEventProcessor {
            private readonly bool isFuncAvailable;

            public TestCommonsProductProcessor(bool isFuncAvailable)
                : base(CommonsProductData.GetInstance().GetProductName()) {
                this.isFuncAvailable = isFuncAvailable;
            }

            public override void OnEvent(AbstractProductProcessITextEvent @event) {
            }

            public override bool IsFunctionalityAvailable(AbstractProductFunctionalityITextEvent fEvent) {
                return isFuncAvailable;
            }

            public override String GetUsageType() {
                return "some usage";
            }
        }
    }
}
