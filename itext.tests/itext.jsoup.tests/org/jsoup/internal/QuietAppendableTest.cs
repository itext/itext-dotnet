/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Text;

namespace Org.Jsoup.Internal {
    public class QuietAppendableTest {
        [NUnit.Framework.Test]
        public virtual void Supplemental() {
            // hits append(char[] chars, int offset, int len) with len 2 for supplemental codepoint
            String expect = "😀";
            char[] chars = new char[2];
            chars[0] = expect[0];
            chars[1] = expect[1];
            NUnit.Framework.Assert.AreEqual(2, expect.Length);
            QuietAppendable sb = QuietAppendable.Wrap(new StringBuilder());
            sb.Append(chars, 0, 2);
            String s = sb.ToString();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(expect, s, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            StringBuilder cw = new StringBuilder();
            QuietAppendable qa = QuietAppendable.Wrap(cw);
            qa.Append(chars, 0, 2);
            String @out = cw.ToString();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(expect, @out, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }
    }
}
