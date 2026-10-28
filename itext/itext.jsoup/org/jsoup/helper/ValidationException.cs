/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;

namespace Org.Jsoup.Helper {
    /// <summary>
    /// Validation exceptions, as thrown by the methods in
    /// <see cref="Validate"/>.
    /// </summary>
    public class ValidationException : ArgumentException {
        public static readonly String Validator = typeof(Validate).FullName;

        public ValidationException(String msg)
            : base(msg) {
        }
    }
}
