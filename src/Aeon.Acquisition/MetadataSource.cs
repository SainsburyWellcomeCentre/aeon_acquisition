using Bonsai;
using Bonsai.Harp;
using System;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Reactive.Subjects;

namespace Aeon.Acquisition
{
    /// <summary>
    /// Provides an abstract base class for operators that specify a sequence of metadata values,
    /// where each value is sent by a call to <see cref="OnNext"/>.
    /// </summary>
    /// <typeparam name="TMetadata">The type of the metadata values.</typeparam>
    /// <remarks>
    /// Observers receive only the values sent after they subscribe.
    /// </remarks>
    [Combinator]
    [WorkflowElementCategory(ElementCategory.Source)]
    public abstract class MetadataSource<TMetadata>
    {
        readonly Subject<TMetadata> subject = new Subject<TMetadata>();

        /// <summary>
        /// Sends the specified metadata value to all current observers of the metadata sequence.
        /// </summary>
        /// <param name="value">The metadata value to send.</param>
        public void OnNext(TMetadata value)
        {
            subject.OnNext(value);
        }

        /// <summary>
        /// Returns the sequence of metadata values sent by calls to <see cref="OnNext"/>.
        /// </summary>
        /// <returns>A sequence of metadata values.</returns>
        public virtual IObservable<TMetadata> Process()
        {
            return subject.ObserveOn(TaskPoolScheduler.Default);
        }

        /// <summary>
        /// Timestamps each metadata value sent by calls to <see cref="OnNext"/> with the timestamp
        /// of the latest Harp message in the <paramref name="source"/> sequence.
        /// </summary>
        /// <param name="source">
        /// The sequence of Harp messages used as the clock to timestamp the metadata values.
        /// </param>
        /// <returns>A sequence of timestamped metadata values.</returns>
        public virtual IObservable<Timestamped<TMetadata>> Process(IObservable<HarpMessage> source)
        {
            return Process().Timestamp(source);
        }
    }
}
