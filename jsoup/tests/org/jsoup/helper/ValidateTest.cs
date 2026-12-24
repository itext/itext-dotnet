/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;

namespace Org.Jsoup.Helper {
    // keeps tests for ensureNotNull
    [NUnit.Framework.Category("UnitTest")]
    public class ValidateTest {
        [NUnit.Framework.Test]
        public virtual void TestNotNull() {
            Validate.NotNull("foo");
            bool threw = false;
            try {
                Validate.NotNull(null);
            }
            catch (ArgumentException) {
                threw = true;
            }
            NUnit.Framework.Assert.IsTrue(threw);
        }

        [NUnit.Framework.Test]
        public virtual void NonnullParam() {
            bool threw = true;
            try {
                Validate.NotNullParam(null, "foo");
            }
            catch (ValidationException e) {
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("The parameter 'foo' must not be null.", e.Message
                    , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            }
            NUnit.Framework.Assert.IsTrue(threw);
        }

        [NUnit.Framework.Test]
        public virtual void TestWtf() {
            bool threw = false;
            try {
                Validate.Wtf("Unexpected state reached");
            }
            catch (InvalidOperationException e) {
                threw = true;
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Unexpected state reached", e.Message, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
            }
            NUnit.Framework.Assert.IsTrue(threw);
        }

        [NUnit.Framework.Test]
        public virtual void TestEnsureNotNull() {
            // Test with a non-null object
            Object obj = new Object();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(obj, Validate.EnsureNotNull((Object)obj), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // Test with a null object
            bool threw = false;
            try {
                Validate.EnsureNotNull(null);
            }
            catch (ValidationException e) {
                threw = true;
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Object must not be null", e.Message, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
            }
            NUnit.Framework.Assert.IsTrue(threw);
        }

        [NUnit.Framework.Test]
        public virtual void TestEnsureNotNullWithMessage() {
            // Test with a non-null object
            Object obj = new Object();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(obj, Validate.EnsureNotNull((Object)obj, "Object must not be null"
                ), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            // Test with a null object
            bool threw = false;
            try {
                Validate.EnsureNotNull(null, "Custom error message");
            }
            catch (ValidationException e) {
                threw = true;
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Custom error message", e.Message, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
            }
            NUnit.Framework.Assert.IsTrue(threw);
        }

        [NUnit.Framework.Test]
        public virtual void TestEnsureNotNullWithFormattedMessage() {
            // Test with a non-null object
            Object obj = new Object();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(obj, Validate.EnsureNotNull((Object)obj, "Object must not be null: %s"
                , "additional info"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            // Test with a null object
            bool threw = false;
            try {
                Validate.EnsureNotNull(null, "Object must not be null: %s", "additional info");
            }
            catch (ValidationException e) {
                threw = true;
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Object must not be null: additional info", e.Message
                    , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            }
            NUnit.Framework.Assert.IsTrue(threw);
        }

        [NUnit.Framework.Test]
        public virtual void ExpectNotNull() {
            String foo = "Foo";
            String foo2 = Validate.ExpectNotNull((String)foo);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(foo, foo2, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // Test with a null object
            String bar = null;
            bool threw = false;
            try {
                Validate.ExpectNotNull((String)bar);
            }
            catch (ValidationException e) {
                threw = true;
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Object must not be null", e.Message, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
            }
            NUnit.Framework.Assert.IsTrue(threw);
        }

        [NUnit.Framework.Test]
        public virtual void TestNotNullParam() {
            // Test with a non-null object
            Object obj = new Object();
            Validate.NotNullParam((Object)obj, "param");
            // Test with a null object
            bool threw = false;
            try {
                Validate.NotNullParam(null, "param");
            }
            catch (ValidationException e) {
                threw = true;
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("The parameter 'param' must not be null.", e.Message
                    , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            }
            NUnit.Framework.Assert.IsTrue(threw);
        }

        [NUnit.Framework.Test]
        public virtual void TestNotEmpty() {
            // Test with a non-empty string
            String str = "foo";
            Validate.NotEmpty((String)str);
            // Test with an empty string
            bool threw = false;
            try {
                Validate.NotEmpty((String)"");
            }
            catch (ValidationException e) {
                threw = true;
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("String must not be empty", e.Message, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
            }
            NUnit.Framework.Assert.IsTrue(threw);
            // Test with a null string
            threw = false;
            try {
                Validate.NotEmpty(null);
            }
            catch (ValidationException e) {
                threw = true;
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("String must not be empty", e.Message, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
            }
            NUnit.Framework.Assert.IsTrue(threw);
        }

        [NUnit.Framework.Test]
        public virtual void TestIsTrue() {
            // Test with a true value
            Validate.IsTrue(true);
            // Test with a false value
            bool threw = false;
            try {
                Validate.IsTrue(false);
            }
            catch (ValidationException e) {
                threw = true;
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Must be true", e.Message, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
            }
            NUnit.Framework.Assert.IsTrue(threw);
        }

        [NUnit.Framework.Test]
        public virtual void TestIsFalse() {
            // Test with a false value
            Validate.IsFalse(false);
            // Test with a true value
            bool threw = false;
            try {
                Validate.IsFalse(true);
            }
            catch (ValidationException e) {
                threw = true;
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Must be false", e.Message, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
            }
            NUnit.Framework.Assert.IsTrue(threw);
        }

        [NUnit.Framework.Test]
        public virtual void TestAssertFail() {
            bool result = false;
            bool threw = false;
            try {
                result = Validate.AssertFail("This should fail");
            }
            catch (ValidationException e) {
                threw = true;
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("This should fail", e.Message, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
            }
            NUnit.Framework.Assert.IsTrue(threw);
            NUnit.Framework.Assert.IsFalse(result);
        }

        [NUnit.Framework.Test]
        public virtual void TestNotEmptyParam() {
            // Test with a non-empty string
            Validate.NotEmptyParam((String)"foo", "param");
            // Test with an empty string
            bool threw = false;
            try {
                Validate.NotEmptyParam((String)"", "param");
            }
            catch (ValidationException e) {
                threw = true;
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("The 'param' parameter must not be empty.", e.Message
                    , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            }
            NUnit.Framework.Assert.IsTrue(threw);
            // Test with a null string
            threw = false;
            try {
                Validate.NotEmptyParam(null, "param");
            }
            catch (ValidationException e) {
                threw = true;
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("The 'param' parameter must not be empty.", e.Message
                    , _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
            }
            NUnit.Framework.Assert.IsTrue(threw);
        }

        [NUnit.Framework.Test]
        public virtual void TestNoNullElementsWithMessage() {
            // Test with an array with no null elements
            Object[] array = new Object[] { new Object(), new Object() };
            Validate.NoNullElements(array, "Custom error message");
            // Test with an array containing a null element
            bool threw = false;
            try {
                Validate.NoNullElements(new Object[] { new Object(), null }, "Custom error message");
            }
            catch (ValidationException e) {
                threw = true;
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Custom error message", e.Message, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
            }
            NUnit.Framework.Assert.IsTrue(threw);
        }

        [NUnit.Framework.Test]
        public virtual void TestNotEmptyWithMessage() {
            // Test with a non-empty string
            Validate.NotEmpty((String)"foo", "Custom error message");
            // Test with an empty string
            bool threw = false;
            try {
                Validate.NotEmpty((String)"", "Custom error message");
            }
            catch (ValidationException e) {
                threw = true;
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Custom error message", e.Message, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
            }
            NUnit.Framework.Assert.IsTrue(threw);
            // Test with a null string
            threw = false;
            try {
                Validate.NotEmpty(null, "Custom error message");
            }
            catch (ValidationException e) {
                threw = true;
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Custom error message", e.Message, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
            }
            NUnit.Framework.Assert.IsTrue(threw);
        }
    }
}
