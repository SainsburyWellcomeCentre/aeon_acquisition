using Bonsai;
using System;
using System.ComponentModel;
using System.Reactive.Linq;

namespace Aeon.Acquisition
{
    /// <summary>
    /// Represents an operator that subscribes only once to the auxiliary sequence and returns the
    /// stored value before publishing the main sequence.
    /// </summary>
    [Combinator]
    [WorkflowElementCategory(ElementCategory.Combinator)]
    [Description("Subscribes only once to the auxiliary sequence and returns the stored value before publishing the main sequence.")]
    public class PrependOnce
    {
        /// <summary>
        /// Prepends the last value of the <paramref name="other"/> sequence to the
        /// <paramref name="source"/> sequence on the first subscription only.
        /// </summary>
        /// <typeparam name="TSource">
        /// The type of the elements in the <paramref name="source"/> sequence.
        /// </typeparam>
        /// <param name="source">The main sequence.</param>
        /// <param name="other">
        /// The auxiliary sequence whose last value is prepended to the main sequence on the first
        /// subscription.
        /// </param>
        /// <returns>
        /// A sequence that emits the last value of the auxiliary sequence on the first
        /// subscription, followed by the elements of the main sequence.
        /// </returns>
        /// <remarks>
        /// The first subscription waits for the auxiliary sequence to complete and emits its last
        /// value before it subscribes to the main sequence. Later subscriptions subscribe to the
        /// main sequence directly.
        /// </remarks>
        public IObservable<TSource> Process<TSource>(IObservable<TSource> source, IObservable<TSource> other)
        {
            var first = true;
            return Observable.Create<TSource>(async (observer, cancellationToken) =>
            {
                if (first)
                {
                    var value = await other;
                    observer.OnNext(value);
                    first = false;
                }

                return source.SubscribeSafe(observer);
            });
        }
    }
}
