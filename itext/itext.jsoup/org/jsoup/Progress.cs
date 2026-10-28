/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
namespace Org.Jsoup {
    public interface Progress<ProgressContext> {
        /// <summary>Called to report progress.</summary>
        /// <remarks>
        /// Called to report progress. Note that this will be executed by the same thread that is doing the work, so either
        /// don't take to long, or hand it off to another thread.
        /// </remarks>
        /// <param name="processed">the number of bytes processed so far.</param>
        /// <param name="total">the total number of expected bytes, or -1 if unknown.</param>
        /// <param name="percent">
        /// the percentage of completion, 0.0..100.0. If the expected total is unknown, % will remain at zero
        /// until complete.
        /// </param>
        /// <param name="context">the object that progress was made on.</param>
        /// <since>1.18.1</since>
        void OnProgress(int processed, int total, float percent, ProgressContext context);
    }
}
