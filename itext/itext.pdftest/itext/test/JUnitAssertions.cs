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
using NUnit.Framework;

namespace iText.Test {
    /// <summary>
    /// Generic counterparts of the JUnit assertions which NUnit only offers as non generic methods.
    /// </summary>
    /// <remarks>
    /// Sharpen emits the type arguments java inferred for <c>Assertions.fail</c> and the supplier variants of
    /// <c>Assertions.assertDoesNotThrow</c>, so the ported invocations are mapped onto these methods.
    /// </remarks>
    public static class JUnitAssertions {
        /// <summary>Fails the test.</summary>
        /// <typeparam name="T">the type java inferred for the result, the method never returns</typeparam>
        /// <returns>never returns</returns>
        public static T Fail<T>() {
            throw new AssertionException(null);
        }

        /// <summary>Fails the test with the given message.</summary>
        /// <param name="message">the failure message</param>
        /// <typeparam name="T">the type java inferred for the result, the method never returns</typeparam>
        /// <returns>never returns</returns>
        public static T Fail<T>(String message) {
            throw new AssertionException(message);
        }

        /// <summary>Fails the test with the given message and cause.</summary>
        /// <param name="message">the failure message</param>
        /// <param name="cause">the cause of the failure</param>
        /// <typeparam name="T">the type java inferred for the result, the method never returns</typeparam>
        /// <returns>never returns</returns>
        public static T Fail<T>(String message, Exception cause) {
            throw new AssertionException(message, cause);
        }

        /// <summary>Fails the test with the given cause.</summary>
        /// <param name="cause">the cause of the failure</param>
        /// <typeparam name="T">the type java inferred for the result, the method never returns</typeparam>
        /// <returns>never returns</returns>
        public static T Fail<T>(Exception cause) {
            throw new AssertionException(cause == null ? null : cause.Message, cause);
        }

        /// <summary>Fails the test with the message the supplier provides.</summary>
        /// <param name="messageSupplier">the supplier of the failure message</param>
        /// <typeparam name="T">the type java inferred for the result, the method never returns</typeparam>
        /// <returns>never returns</returns>
        public static T Fail<T>(Func<String> messageSupplier) {
            throw new AssertionException(messageSupplier == null ? null : messageSupplier());
        }

        /// <summary>Asserts that the supplier does not throw and returns its result.</summary>
        /// <param name="supplier">the supplier to invoke</param>
        /// <typeparam name="T">the type of the supplied result</typeparam>
        /// <returns>the result of the supplier</returns>
        public static T DoesNotThrow<T>(Func<T> supplier) {
            return DoesNotThrow(supplier, (String) null);
        }

        /// <summary>Asserts that the supplier does not throw and returns its result.</summary>
        /// <param name="supplier">the supplier to invoke</param>
        /// <param name="message">the failure message</param>
        /// <typeparam name="T">the type of the supplied result</typeparam>
        /// <returns>the result of the supplier</returns>
        public static T DoesNotThrow<T>(Func<T> supplier, String message) {
            T result = default(T);
            Assert.DoesNotThrow(() => result = supplier(), message);
            return result;
        }

        /// <summary>Asserts that the supplier does not throw and returns its result.</summary>
        /// <param name="supplier">the supplier to invoke</param>
        /// <param name="messageSupplier">the supplier of the failure message</param>
        /// <typeparam name="T">the type of the supplied result</typeparam>
        /// <returns>the result of the supplier</returns>
        public static T DoesNotThrow<T>(Func<T> supplier, Func<String> messageSupplier) {
            T result = default(T);
            try {
                result = supplier();
            } catch (Exception e) {
                Fail<T>(messageSupplier == null ? null : messageSupplier(), e);
            }
            return result;
        }
    }
}
