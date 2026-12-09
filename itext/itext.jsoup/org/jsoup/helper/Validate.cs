/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;

namespace Org.Jsoup.Helper {
    /// <summary>Validators to check that method arguments meet expectations.</summary>
    public sealed class Validate {
        private Validate() {
        }

        /// <summary>Validates that the object is not null</summary>
        /// <param name="obj">object to test</param>
        public static void NotNull(Object obj) {
            if (obj == null) {
                throw new ValidationException("Object must not be null");
            }
        }

        /// <summary>Validates that the parameter is not null</summary>
        /// <param name="obj">the parameter to test</param>
        /// <param name="param">the name of the parameter, for presentation in the validation exception.</param>
        public static void NotNullParam(Object obj, String param) {
            if (obj == null) {
                throw new ValidationException(iText.Sharpen.Runtime.JavaString.Format("The parameter '%s' must not be null."
                    , param));
            }
        }

        /// <summary>Validates that the object is not null</summary>
        /// <param name="obj">object to test</param>
        /// <param name="msg">message to include in the Exception if validation fails</param>
        public static void NotNull(Object obj, String msg) {
            if (obj == null) {
                throw new ValidationException(msg);
            }
        }

        /// <summary>Verifies the input object is not null, and returns that object.</summary>
        /// <remarks>
        /// Verifies the input object is not null, and returns that object. Effectively this casts a nullable object to a non-
        /// null object. (Works around lack of Objects.requestNonNull in Android version.)
        /// </remarks>
        /// <param name="obj">nullable object to cast to not-null</param>
        /// <returns>the object, or throws an exception if it is null</returns>
        [System.ObsoleteAttribute(@"prefer to use ExpectNotNull{T}(System.Object, System.String, System.Object[]) instead; will be removed in jsoup 1.24.1"
            )]
        public static Object EnsureNotNull(Object obj) {
            if (obj == null) {
                throw new ValidationException("Object must not be null");
            }
            else {
                return obj;
            }
        }

        /// <summary>Verifies the input object is not null, and returns that object.</summary>
        /// <remarks>
        /// Verifies the input object is not null, and returns that object. Effectively this casts a nullable object to a non-
        /// null object. (Works around lack of Objects.requestNonNull in Android version.)
        /// </remarks>
        /// <param name="obj">nullable object to cast to not-null</param>
        /// <param name="msg">the String format message to include in the validation exception when thrown</param>
        /// <param name="args">the arguments to the msg</param>
        /// <returns>the object, or throws an exception if it is null</returns>
        [System.ObsoleteAttribute(@"prefer to use ExpectNotNull{T}(System.Object, System.String, System.Object[]) instead; will be removed in jsoup 1.24.1"
            )]
        public static Object EnsureNotNull(Object obj, String msg, params Object[] args) {
            if (obj == null) {
                throw new ValidationException(iText.Sharpen.Runtime.JavaString.Format(msg, args));
            }
            else {
                return obj;
            }
        }

        /// <summary>Verifies the input object is not null, and returns that object, maintaining its type.</summary>
        /// <remarks>
        /// Verifies the input object is not null, and returns that object, maintaining its type. Effectively this casts a
        /// nullable object to a non-null object.
        /// </remarks>
        /// <param name="obj">nullable object to cast to not-null</param>
        /// <returns>the object, or throws an exception if it is null</returns>
        public static T ExpectNotNull<T>(T obj) {
            if (obj == null) {
                throw new ValidationException("Object must not be null");
            }
            else {
                return obj;
            }
        }

        /// <summary>Verifies the input object is not null, and returns that object, maintaining its type.</summary>
        /// <remarks>
        /// Verifies the input object is not null, and returns that object, maintaining its type. Effectively this casts a
        /// nullable object to a non-null object.
        /// </remarks>
        /// <param name="obj">nullable object to cast to not-null</param>
        /// <param name="msg">the String format message to include in the validation exception when thrown</param>
        /// <param name="args">the arguments to the msg</param>
        /// <returns>the object, or throws an exception if it is null</returns>
        public static T ExpectNotNull<T>(T obj, String msg, params Object[] args) {
            if (obj == null) {
                throw new ValidationException(iText.Sharpen.Runtime.JavaString.Format(msg, args));
            }
            else {
                return obj;
            }
        }

        /// <summary>Validates that the value is true</summary>
        /// <param name="val">object to test</param>
        public static void IsTrue(bool val) {
            if (!val) {
                throw new ValidationException("Must be true");
            }
        }

        /// <summary>Validates that the value is true</summary>
        /// <param name="val">object to test</param>
        /// <param name="msg">message to include in the Exception if validation fails</param>
        public static void IsTrue(bool val, String msg) {
            if (!val) {
                throw new ValidationException(msg);
            }
        }

        /// <summary>Validates that the value is false</summary>
        /// <param name="val">object to test</param>
        public static void IsFalse(bool val) {
            if (val) {
                throw new ValidationException("Must be false");
            }
        }

        /// <summary>Validates that the value is false</summary>
        /// <param name="val">object to test</param>
        /// <param name="msg">message to include in the Exception if validation fails</param>
        public static void IsFalse(bool val, String msg) {
            if (val) {
                throw new ValidationException(msg);
            }
        }

        /// <summary>Validates that the array contains no null elements</summary>
        /// <param name="objects">the array to test</param>
        public static void NoNullElements(Object[] objects) {
            NoNullElements(objects, "Array must not contain any null objects");
        }

        /// <summary>Validates that the array contains no null elements</summary>
        /// <param name="objects">the array to test</param>
        /// <param name="msg">message to include in the Exception if validation fails</param>
        public static void NoNullElements(Object[] objects, String msg) {
            foreach (Object obj in objects) {
                if (obj == null) {
                    throw new ValidationException(msg);
                }
            }
        }

        /// <summary>Validates that the string is not null and is not empty</summary>
        /// <param name="string">the string to test</param>
        public static void NotEmpty(String @string) {
            if (@string == null || @string.Length == 0) {
                throw new ValidationException("String must not be empty");
            }
        }

        /// <summary>Validates that the string parameter is not null and is not empty</summary>
        /// <param name="string">the string to test</param>
        /// <param name="param">the name of the parameter, for presentation in the validation exception.</param>
        public static void NotEmptyParam(String @string, String param) {
            if (@string == null || @string.Length == 0) {
                throw new ValidationException(iText.Sharpen.Runtime.JavaString.Format("The '%s' parameter must not be empty."
                    , param));
            }
        }

        /// <summary>Validates that the string is not null and is not empty</summary>
        /// <param name="string">the string to test</param>
        /// <param name="msg">message to include in the Exception if validation fails</param>
        public static void NotEmpty(String @string, String msg) {
            if (@string == null || @string.Length == 0) {
                throw new ValidationException(msg);
            }
        }

        /// <summary>Blow up if we reach an unexpected state.</summary>
        /// <param name="msg">message to think about</param>
        public static void Wtf(String msg) {
            throw new InvalidOperationException(msg);
        }

        /// <summary>Cause a failure.</summary>
        /// <param name="msg">message to output.</param>
        public static void Fail(String msg) {
            throw new ValidationException(msg);
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Cause a failure, but return false so it can be used in an assert statement.</summary>
        /// <param name="msg">message to output.</param>
        /// <returns>false, always</returns>
        internal static bool AssertFail(String msg) {
            Fail(msg);
            return false;
        }
//\endcond

        /// <summary>Cause a failure.</summary>
        /// <param name="msg">message to output.</param>
        /// <param name="args">the format arguments to the msg</param>
        public static void Fail(String msg, params Object[] args) {
            throw new ValidationException(iText.Sharpen.Runtime.JavaString.Format(msg, args));
        }
    }
}
