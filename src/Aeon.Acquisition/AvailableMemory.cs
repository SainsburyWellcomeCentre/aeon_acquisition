using Bonsai;
using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;

namespace Aeon.Acquisition
{
    /// <summary>
    /// Represents an operator that samples a performance counter reporting the available system
    /// memory, in megabytes.
    /// </summary>
    [Combinator]
    [Description("Samples a performance counter reporting the available system memory, in megabytes.")]
    [WorkflowElementCategory(ElementCategory.Transform)]
    public class AvailableMemory
    {
        /// <summary>
        /// Samples the available system memory, in megabytes, each time the
        /// <paramref name="source"/> sequence emits a notification.
        /// </summary>
        /// <typeparam name="TSource">
        /// The type of the elements in the <paramref name="source"/> sequence.
        /// </typeparam>
        /// <param name="source">
        /// The sequence of notifications used to sample the available memory.
        /// </param>
        /// <returns>A sequence of values with the available system memory, in megabytes.</returns>
        public IObservable<float> Process<TSource>(IObservable<TSource> source)
        {
            return Observable.Using(
                () => new System.Diagnostics.PerformanceCounter("Memory", "Available MBytes"),
                performance => source.Select(_ => performance.NextValue()));
        }
    }
}
