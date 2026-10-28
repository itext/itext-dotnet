/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System.Collections.Generic;
using System.Linq;
using Org.Jsoup.Nodes;

namespace Org.Jsoup.Select {
    /// <summary>Collects a list of elements that match the supplied criteria.</summary>
    /// <author>Jonathan Hedley</author>
    public class Collector {
        private Collector() {
        }

        /// <summary>Build a list of elements, by visiting the root and every descendant of root, and testing it against the Evaluator.
        ///     </summary>
        /// <param name="eval">Evaluator to test elements against</param>
        /// <param name="root">root of tree to descend</param>
        /// <returns>list of matches; empty if none</returns>
        public static Elements Collect(Evaluator eval, Element root) {
            IEnumerable<Element> stream = eval.WantsNodes() ? StreamNodes<Element>(eval, root) : Stream(eval, root);
            Elements els = new Elements(stream.ToList());
            // drops any held memos
            eval.Reset();
            return els;
        }


        /// <summary>Obtain a Stream of elements by visiting the root and every descendant of root and testing it against the evaluator.
        ///     </summary>
        /// <param name="evaluator">Evaluator to test elements against</param>
        /// <param name="root">root of tree to descend</param>
        /// <returns>
        /// A
        /// <see cref="System.Linq.Stream{T}"/>
        /// of matches
        /// </returns>
        /// <since>1.19.1</since>
        public static IEnumerable<Element> Stream(Evaluator evaluator, Element root) {
            evaluator.Reset();
            return root.Stream().Where(evaluator.AsPredicate(root));
        }

        /// <summary>
        /// Obtain a Stream of nodes, of the specified type, by visiting the root and every descendant of root and testing it
        /// against the evaluator.
        /// </summary>
        /// <param name="evaluator">Evaluator to test elements against</param>
        /// <param name="root">root of tree to descend</param>
        /// <typeparam name="T">the type of node to collect</typeparam>
        /// <returns>A stream of matches</returns>
        public static IEnumerable<T> StreamNodes<T>(Evaluator evaluator, Element root)
            where T : Node {
            evaluator.Reset();
            return root.NodeStream<T>().Where<T>(evaluator.AsNodePredicate(root));
        }


        /// <summary>
        /// Finds the first Element that matches the Evaluator that descends from the root, and stops the query once that first
        /// match is found.
        /// </summary>
        /// <param name="eval">Evaluator to test elements against</param>
        /// <param name="root">root of tree to descend</param>
        /// <returns>
        /// the first match;
        /// <see langword="null"/>
        /// if none
        /// </returns>
        public static Element FindFirst(Evaluator eval, Element root) {
            Element el = Stream(eval, root).FirstOrDefault();
            eval.Reset();
            return el;
        }

        /// <summary>
        /// Finds the first Node that matches the Evaluator that descends from the root, and stops the query once that first
        /// match is found.
        /// </summary>
        /// <param name="eval">Evaluator to test elements against</param>
        /// <param name="root">root of tree to descend</param>
        /// <returns>
        /// the first match;
        /// <see langword="null"/>
        /// if none
        /// </returns>
        /// <since>1.21.1</since>
        public static T FindFirstNode<T>(Evaluator eval, Element root)
            where T : Node {
            System.Type type = typeof(T);
            T node = Collector.StreamNodes<T>(eval, root).FirstOrDefault();
            eval.Reset();
            return node;
        }

        /// <summary>
        /// Build a list of nodes that match the supplied criteria, by visiting the root and every descendant of root, and
        /// testing it against the Evaluator.
        /// </summary>
        /// <param name="evaluator">Evaluator to test elements against</param>
        /// <param name="root">root of tree to descend</param>
        /// <typeparam name="T">the type of node to collect</typeparam>
        /// <returns>list of matches; empty if none</returns>
        public static Org.Jsoup.Select.Nodes<T> CollectNodes<T>(Evaluator evaluator, Element root)
            where T : Node {
            return new Org.Jsoup.Select.Nodes<T>(StreamNodes<T>(evaluator, root).ToList());
        }

    }
}
