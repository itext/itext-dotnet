/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System.Collections.Generic;
using System.Threading;
using SharpenRuntime;

namespace Org.Jsoup.Internal {
    public class SoftPoolTest {
        private const int BufSize = 12;

        private const int NumThreads = 5;

        private const int NumObjects = 3;

        [NUnit.Framework.Test]
        public virtual void TestSoftLocalPool() {
            SoftPool<char[]> softLocalPool = new SoftPool<char[]>(() => new char[BufSize]);
            JavaExecutorService executorService = JavaExecutors.NewFixedThreadPool(NumThreads);
            JavaCountDownLatch latch = new JavaCountDownLatch(NumThreads);
            ICollection<char[]> allBuffers = new HashSet<char[]>();
            IList<ICollection<char[]>> threadLocalBuffers = new List<ICollection<char[]>>(NumThreads);
            for (int i = 0; i < NumThreads; i++) {
                SharpenRuntime.JavaList.Add(threadLocalBuffers, new HashSet<char[]>());
            }
            SharpenRuntime.JavaAtomicInteger threadCount = new SharpenRuntime.JavaAtomicInteger();
            ThreadStart task = () => {
                try {
                    int threadIndex = threadCount.GetAndIncrement();
                    ICollection<char[]> localBuffers = new HashSet<char[]>();
                    // First borrow
                    for (int i = 0; i < NumObjects; i++) {
                        char[] buffer = softLocalPool.Borrow();
                        NUnit.Framework.Assert.AreEqual(BufSize, buffer.Length);
                        SharpenRuntime.JavaSet.Add(localBuffers, buffer);
                    }
                    // Release buffers back to the pool
                    foreach (char[] buffer in localBuffers) {
                        softLocalPool.Release(buffer);
                    }
                    // Borrow again and ensure buffers are reused
                    for (int i = 0; i < NumObjects; i++) {
                        char[] buffer = softLocalPool.Borrow();
                        NUnit.Framework.Assert.IsTrue(localBuffers.Contains(buffer), "Buffer was not reused in the same thread");
                        SharpenRuntime.JavaSet.Add(threadLocalBuffers[threadIndex], buffer);
                    }
                    lock (allBuffers) {
                        SharpenRuntime.JavaList.AddAll(allBuffers, threadLocalBuffers[threadIndex]);
                    }
                }
                finally {
                    latch.CountDown();
                }
            }
            ;
            // Run the tasks
            for (int i = 0; i < NumThreads; i++) {
                executorService.Submit(() => task.Invoke());
            }
            // Wait for all threads to complete
            latch.Await();
            executorService.Shutdown();
            // Ensure no buffers are shared between threads
            ICollection<char[]> uniqueBuffers = new HashSet<char[]>();
            foreach (ICollection<char[]> bufferSet in threadLocalBuffers) {
                foreach (char[] buffer in bufferSet) {
                    NUnit.Framework.Assert.IsTrue(SharpenRuntime.JavaSet.Add(uniqueBuffers, buffer), "Buffer was shared between threads"
                        );
                }
            }
        }

        [NUnit.Framework.Test]
        public virtual void TestSoftReferenceBehavior() {
            SoftPool<char[]> softLocalPool = new SoftPool<char[]>(() => new char[BufSize]);
            // Borrow and release an object
            char[] buffer = softLocalPool.Borrow();
            NUnit.Framework.Assert.AreEqual(BufSize, buffer.Length);
            softLocalPool.Release(buffer);
            // Fake a GC
            softLocalPool.threadLocalStack.Value.Clear();
            // Ensure the object is garbage collected
            SharpenRuntime.Testing.JavaAssertions.AssertNull(softLocalPool.threadLocalStack.Value.Get(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            char[] second = softLocalPool.Borrow();
            // should be different, but same size
            SharpenRuntime.Testing.JavaAssertions.AssertNotEquals(buffer, second, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.AreEqual(BufSize, second.Length);
        }

        [NUnit.Framework.Test]
        public virtual void TestBorrowFromEmptyPool() {
            SoftPool<char[]> softLocalPool = new SoftPool<char[]>(() => new char[BufSize]);
            // Borrow from an empty pool
            char[] buffer = softLocalPool.Borrow();
            NUnit.Framework.Assert.IsNotNull(buffer, "Borrowed null from an empty pool");
            NUnit.Framework.Assert.AreEqual(BufSize, buffer.Length);
        }

        [NUnit.Framework.Test]
        public virtual void TestReleaseMoreThanMaxIdle() {
            SoftPool<char[]> softLocalPool = new SoftPool<char[]>(() => new char[BufSize]);
            // Borrow more than MaxIdle objects
            IList<char[]> borrowedBuffers = new List<char[]>();
            for (int i = 0; i < SoftPool<object>.MaxIdle + 5; i++) {
                char[] buffer = softLocalPool.Borrow();
                SharpenRuntime.JavaList.Add(borrowedBuffers, buffer);
            }
            // Release all borrowed objects back to the pool
            foreach (char[] buffer in borrowedBuffers) {
                softLocalPool.Release(buffer);
            }
            // Ensure the pool size does not exceed MaxIdle
            JavaLinkedList<char[]> stack = softLocalPool.GetStack();
            NUnit.Framework.Assert.IsTrue(stack.Count <= SoftPool<object>.MaxIdle, "Pool size exceeded MaxIdle limit");
        }
    }
}
