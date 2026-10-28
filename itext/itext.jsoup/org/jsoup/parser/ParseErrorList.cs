/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System.Collections.Generic;

namespace Org.Jsoup.Parser {
    /// <summary>A container for ParseErrors.</summary>
    /// <author>Jonathan Hedley</author>
    public class ParseErrorList : List<ParseError> {
        private const int INITIAL_CAPACITY = 16;

        private readonly int initialCapacity;

        private readonly int maxSize;

//\cond DO_NOT_DOCUMENT
        internal ParseErrorList(int initialCapacity, int maxSize)
            : base(initialCapacity) {
            this.initialCapacity = initialCapacity;
            this.maxSize = maxSize;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Create a new ParseErrorList with the same settings, but no errors in the list</summary>
        /// <param name="copy">initial and max size details to copy</param>
        internal ParseErrorList(Org.Jsoup.Parser.ParseErrorList copy)
            : this(copy.initialCapacity, copy.maxSize) {
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual bool CanAddError() {
            return Count < maxSize;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual int GetMaxSize() {
            return maxSize;
        }
//\endcond

        public static Org.Jsoup.Parser.ParseErrorList NoTracking() {
            return new Org.Jsoup.Parser.ParseErrorList(0, 0);
        }

        public static Org.Jsoup.Parser.ParseErrorList Tracking(int maxSize) {
            return new Org.Jsoup.Parser.ParseErrorList(INITIAL_CAPACITY, maxSize);
        }

        public virtual object Clone() {
            Org.Jsoup.Parser.ParseErrorList clone = new Org.Jsoup.Parser.ParseErrorList(this);
            clone.AddRange(this);
            return clone;
        }

    }
}
