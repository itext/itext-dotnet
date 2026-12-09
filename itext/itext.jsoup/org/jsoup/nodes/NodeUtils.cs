/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System.Collections.Generic;
using System.Linq;
using Org.Jsoup.Parser;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Nodes {
//\cond DO_NOT_DOCUMENT
    /// <summary>Internal helpers for Nodes, to keep the actual node APIs relatively clean.</summary>
    /// <remarks>
    /// Internal helpers for Nodes, to keep the actual node APIs relatively clean. A jsoup internal class, so don't use it as
    /// there is no contract API.
    /// </remarks>
    internal sealed class NodeUtils {
//\cond DO_NOT_DOCUMENT
        /// <summary>
        /// Get the output setting for this node,  or if this node has no document (or parent), retrieve the default output
        /// settings
        /// </summary>
        internal static Document.OutputSettings OutputSettings(Node node) {
            Document owner = node.OwnerDocument();
            return owner != null ? owner.GetOutputSettings() : (new Document("")).GetOutputSettings();
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Get the parser that was used to make this node, or the default HTML parser if it has no parent.</summary>
        internal static Org.Jsoup.Parser.Parser Parser(Node node) {
            Document doc = node.OwnerDocument();
            return doc != null ? doc.Parser() : new Org.Jsoup.Parser.Parser(new HtmlTreeBuilder());
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Creates a Stream, starting with the supplied node.</summary>
        internal static IEnumerable<T> Stream<T>(Node start)
            where T : Node {
            System.Type type = typeof(T);
            NodeIterator<T> iterator = new NodeIterator<T>(start, type);
            IEnumerable<T> spliterator = Spliterator(iterator);
            return iText.Sharpen.Runtime.JavaStreams.Stream(spliterator, false);
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static IEnumerable<T> Spliterator<T>(JavaIterator<T> iterator)
            where T : Node {
            return iText.Sharpen.Runtime.JavaStreams.SpliteratorUnknownSize(iterator, iText.Sharpen.Runtime.JavaSpliterator.DISTINCT
                 | iText.Sharpen.Runtime.JavaSpliterator.NONNULL | iText.Sharpen.Runtime.JavaSpliterator.ORDERED);
        }
//\endcond
    }
//\endcond
}
