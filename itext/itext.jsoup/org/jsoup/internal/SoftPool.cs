/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Threading;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Internal {
    /// <summary>A SoftPool is a ThreadLocal that holds a SoftReference to a pool of initializable objects.</summary>
    /// <remarks>
    /// A SoftPool is a ThreadLocal that holds a SoftReference to a pool of initializable objects. This allows us to reuse
    /// expensive objects (buffers, etc.) between invocations (the ThreadLocal), but also for those objects to be reaped if
    /// they are no longer in use.
    /// <para />Like a ThreadLocal, should be stored in a static field.
    /// </remarks>
    /// <typeparam name="T">the type of object to pool.</typeparam>
    /// <since>1.18.2</since>
    public class SoftPool<T> {
//\cond DO_NOT_DOCUMENT
        internal readonly ThreadLocal<JavaSoftReference<JavaLinkedList<T>>> threadLocalStack;
//\endcond

        private readonly Func<T> initializer;

//\cond DO_NOT_DOCUMENT
        /// <summary>How many total uses of the creating object might be instantiated on the same thread at once.</summary>
        /// <remarks>
        /// How many total uses of the creating object might be instantiated on the same thread at once. More than this and
        /// those objects aren't recycled. Doesn't need to be too conservative, as they can still be GCed as SoftRefs.
        /// </remarks>
        internal const int MaxIdle = 12;
//\endcond

        /// <summary>Create a new SoftPool.</summary>
        /// <param name="initializer">a supplier that creates a new object when one is needed.</param>
        public SoftPool(Func<T> initializer) {
            this.initializer = initializer;
            this.threadLocalStack = iText.Sharpen.Runtime.JavaThreadLocal.WithInitial<JavaSoftReference<JavaLinkedList
                <T>>>(() => new JavaSoftReference<JavaLinkedList<T>>(new JavaLinkedList<T>()));
        }

        /// <summary>Borrow an object from the pool, creating a new one if the pool is empty.</summary>
        /// <remarks>
        /// Borrow an object from the pool, creating a new one if the pool is empty. Make sure to release it back to the pool
        /// when done, so that it can be reused.
        /// </remarks>
        /// <returns>an object from the pool, as defined by the initializer.</returns>
        public virtual T Borrow() {
            JavaLinkedList<T> stack = GetStack();
            if (!iText.Sharpen.Runtime.JavaList.IsEmpty(stack)) {
                return stack.RemoveFirst();
            }
            return initializer();
        }

        /// <summary>Release an object back to the pool.</summary>
        /// <remarks>
        /// Release an object back to the pool. If the pool is full, the object is not retained. If you don't want to reuse a
        /// borrowed object (for e.g. a StringBuilder that grew too large), just don't release it.
        /// </remarks>
        /// <param name="value">the object to release back to the pool.</param>
        public virtual void Release(T value) {
            JavaLinkedList<T> stack = GetStack();
            if (stack.Count < MaxIdle) {
                stack.AddFirst(value);
            }
        }

//\cond DO_NOT_DOCUMENT
        internal virtual JavaLinkedList<T> GetStack() {
            JavaLinkedList<T> stack = threadLocalStack.Value.Get();
            if (stack == null) {
                stack = new JavaLinkedList<T>();
                threadLocalStack.Value = new JavaSoftReference<JavaLinkedList<T>>(stack);
            }
            return stack;
        }
//\endcond
    }
}
