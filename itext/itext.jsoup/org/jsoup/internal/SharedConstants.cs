/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;

namespace Org.Jsoup.Internal {
    /// <summary>jsoup constants used between packages.</summary>
    /// <remarks>
    /// jsoup constants used between packages. Do not use as they may change without warning. Users will not be able to see
    /// this package when modules are enabled.
    /// </remarks>
    public sealed class SharedConstants {
        public const String UserDataKey = "/jsoup.userdata";

        [System.ObsoleteAttribute(@"Internal source ranges now use RangeSpansKey .")]
        public const String AttrRangeKey = "jsoup.attrs";

        [System.ObsoleteAttribute(@"Internal source ranges now use RangeSpansKey .")]
        public const String RangeKey = "jsoup.start";

        [System.ObsoleteAttribute(@"Internal source ranges now use RangeSpansKey .")]
        public const String EndRangeKey = "jsoup.end";

        public const String RangeSpansKey = "/jsoup.spans";

        public const String XmlnsAttr = "jsoup.xmlns-";

        public const int DefaultBufferSize = 8 * 1024;

        public static readonly String[] FormSubmitTags = new String[] { "input", "keygen", "object", "select", "textarea"
             };

        public const String DummyUri = "https://dummy.example/";

        // used as a base URI if none provided, to allow abs url resolution to preserve relative links
        public const String UseHttpClient = "jsoup.useHttpClient";

        public const String UseRe2j = "jsoup.useRe2j";

        // enables use of the re2j regular expression engine when true and it's on the classpath
        private SharedConstants() {
        }
    }
}
