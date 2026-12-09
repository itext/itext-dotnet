/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using Org.Jsoup.Nodes;

namespace Org.Jsoup.Internal {
    /// <summary>Util methods for normalizing strings.</summary>
    /// <remarks>Util methods for normalizing strings. Jsoup internal use only, please don't depend on this API.</remarks>
    public sealed class Normalizer {
        /// <summary>Drops the input string to lower case.</summary>
        public static String LowerCase(String input) {
            return input != null ? iText.Sharpen.Runtime.JavaString.ToLowerCase(input, System.Globalization.CultureInfo.InvariantCulture
                ) : "";
        }

        /// <summary>Lower-cases and trims the input string.</summary>
        public static String Normalize(String input) {
            return iText.Sharpen.Runtime.JavaString.Trim(LowerCase(input));
        }

        /// <summary>If a string literal, just lower case the string; otherwise lower-case and trim.</summary>
        [System.ObsoleteAttribute(@"internal helper; replace with LowerCase(System.String) for no-trim, or Normalize(System.String) for trim + lowercase. Will be removed in jsoup 1.24.1."
            )]
        public static String Normalize(String input, bool isStringLiteral) {
            return isStringLiteral ? LowerCase(input) : Normalize(input);
        }

        /// <summary>Gets an XML-safe tag name.</summary>
        [System.ObsoleteAttribute(@"Internal helper; use Org.Jsoup.Nodes.Attribute.GetValidKey(System.String, Org.Jsoup.Nodes.Document.OutputSettings.Syntax) . Will be removed in jsoup 1.24.1."
            )]
        public static String XmlSafeTagName(String tagName) {
            return Org.Jsoup.Nodes.Attribute.GetValidKey(tagName, Document.OutputSettings.Syntax.xml);
        }
    }
}
