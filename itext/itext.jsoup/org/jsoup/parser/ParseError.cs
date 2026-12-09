/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;

namespace Org.Jsoup.Parser {
    /// <summary>A Parse Error records an error in the input HTML that occurs in either the tokenisation or the tree building phase.
    ///     </summary>
    public class ParseError {
        private readonly int pos;

        private readonly String cursorPos;

        private readonly String errorMsg;

//\cond DO_NOT_DOCUMENT
        internal ParseError(CharacterReader reader, String errorMsg) {
            pos = reader.Pos();
            cursorPos = reader.PosLineCol();
            this.errorMsg = errorMsg;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal ParseError(CharacterReader reader, String errorFormat, params Object[] args) {
            pos = reader.Pos();
            cursorPos = reader.PosLineCol();
            this.errorMsg = iText.Sharpen.Runtime.JavaString.Format(errorFormat, args);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal ParseError(int pos, String errorMsg) {
            this.pos = pos;
            cursorPos = pos.ToString();
            this.errorMsg = errorMsg;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal ParseError(int pos, String errorFormat, params Object[] args) {
            this.pos = pos;
            cursorPos = pos.ToString();
            this.errorMsg = iText.Sharpen.Runtime.JavaString.Format(errorFormat, args);
        }
//\endcond

        /// <summary>Retrieve the error message.</summary>
        /// <returns>the error message.</returns>
        public virtual String GetErrorMessage() {
            return errorMsg;
        }

        /// <summary>Retrieves the offset of the error.</summary>
        /// <returns>error offset within input</returns>
        public virtual int GetPosition() {
            return pos;
        }

        /// <summary>Get the formatted line:column cursor position where the error occurred.</summary>
        /// <returns>line:number cursor position</returns>
        public virtual String GetCursorPos() {
            return cursorPos;
        }

        public override String ToString() {
            return "<" + cursorPos + ">: " + errorMsg;
        }
    }
}
