/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using Org.Jsoup.Select;

namespace Org.Jsoup.Helper {
    [NUnit.Framework.Category("UnitTest")]
    public class RegexTest {
        private bool originalUseRe2j;

        // track original setting
        [NUnit.Framework.SetUp]
        public virtual void SetUp() {
            originalUseRe2j = Org.Jsoup.Helper.Regex.WantsRe2j();
        }

        [NUnit.Framework.TearDown]
        public virtual void TearDown() {
            Org.Jsoup.Helper.Regex.WantsRe2j(originalUseRe2j);
        }

        // restore original setting
        [NUnit.Framework.Test]
        public virtual void JdkSupportsBackreferenceMatches() {
            Org.Jsoup.Helper.Regex.WantsRe2j(false);
            String pattern = "(\\w+)\\s+\\1";
            // backreference to group 1
            String input = "hello hello";
            Org.Jsoup.Helper.Regex regex = Org.Jsoup.Helper.Regex.Compile(pattern);
            Regex.Matcher matcher = regex.GetMatcher(input);
            NUnit.Framework.Assert.IsTrue(matcher.Find());
        }

        [NUnit.Framework.TestCaseSource(nameof(QueryParserThrowsSelectorExceptionOnMalformedRegexArguments))]
        public virtual void QueryParserThrowsSelectorExceptionOnMalformedRegex(bool useRe2j) {
            Org.Jsoup.Helper.Regex.WantsRe2j(useRe2j);
            String query = "[attr~=(unclosed]";
            bool threw = false;
            try {
                QueryParser.Parse(query);
            }
            catch (Selector.SelectorParseException e) {
                threw = true;
                NUnit.Framework.Assert.IsTrue(e.Message.Contains("Pattern syntax error"));
            }
            NUnit.Framework.Assert.IsTrue(threw);
        }

        private static readonly object[] QueryParserThrowsSelectorExceptionOnMalformedRegexArguments = new object[
            ] { false, true };
    }
}
