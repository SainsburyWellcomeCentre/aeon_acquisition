using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;
using Bonsai;
using Bonsai.Harp;

namespace Aeon.Acquisition
{
    /// <summary>
    /// Represents an operator that converts a sequence of referenced Harp timestamps into system
    /// date-time objects.
    /// </summary>
    [Combinator]
    [WorkflowElementCategory(ElementCategory.Transform)]
    [Description("Converts a sequence of referenced Harp timestamps into system date-time objects.")]
    public class GetDateTime
    {
        /// <summary>
        /// Converts a referenced Harp timestamp into a system date-time object.
        /// </summary>
        /// <param name="seconds">The referenced Harp timestamp, in seconds.</param>
        /// <returns>The UTC date and time that corresponds to the timestamp.</returns>
        public static DateTime FromSeconds(double seconds)
        {
            return GroupByTime.ReferenceTime.AddSeconds(seconds);
        }

        /// <summary>
        /// Converts each referenced Harp timestamp in the <paramref name="source"/> sequence into
        /// a system date-time object.
        /// </summary>
        /// <param name="source">The sequence of referenced Harp timestamps, in seconds.</param>
        /// <returns>A sequence of UTC date-time objects.</returns>
        public IObservable<DateTime> Process(IObservable<double> source)
        {
            return source.Select(FromSeconds);
        }

        /// <summary>
        /// Converts the timestamp of each Harp message in the <paramref name="source"/> sequence
        /// into a system date-time object.
        /// </summary>
        /// <param name="source">The sequence of Harp messages.</param>
        /// <returns>A sequence of UTC date-time objects.</returns>
        public IObservable<DateTime> Process(IObservable<HarpMessage> source)
        {
            return source.Select(message => FromSeconds(message.GetTimestamp()));
        }

        /// <summary>
        /// Converts the timestamp of each element in the <paramref name="source"/> sequence into
        /// a system date-time object.
        /// </summary>
        /// <typeparam name="T">
        /// The type of the value of each timestamped element in the <paramref name="source"/>
        /// sequence.
        /// </typeparam>
        /// <param name="source">The sequence of timestamped values.</param>
        /// <returns>A sequence of UTC date-time objects.</returns>
        public IObservable<DateTime> Process<T>(IObservable<Timestamped<T>> source)
        {
            return source.Select(_ => FromSeconds(_.Seconds));
        }
    }
}
