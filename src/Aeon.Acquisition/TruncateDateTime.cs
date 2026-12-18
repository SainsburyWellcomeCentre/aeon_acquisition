using Bonsai;
using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;

namespace Aeon.Acquisition
{
    /// <summary>
    /// Represents an operator that converts a sequence of date-time objects by truncating each
    /// value to whole seconds.
    /// </summary>
    [Combinator]
    [WorkflowElementCategory(ElementCategory.Transform)]
    [Description("Converts a sequence of date-time objects by truncating each value to whole seconds.")]
    public class TruncateDateTime
    {
        /// <summary>
        /// Truncates each date-time object in the <paramref name="source"/> sequence to whole
        /// seconds.
        /// </summary>
        /// <param name="source">The sequence of date-time objects to truncate.</param>
        /// <returns>A sequence of date-time objects truncated to whole seconds.</returns>
        public IObservable<DateTime> Process(IObservable<DateTime> source)
        {
            return source.Select(value => value.AddTicks(-(value.Ticks % TimeSpan.TicksPerSecond)));
        }

        /// <summary>
        /// Truncates each date-time offset in the <paramref name="source"/> sequence to whole
        /// seconds.
        /// </summary>
        /// <param name="source">The sequence of date-time offsets to truncate.</param>
        /// <returns>A sequence of date-time offsets truncated to whole seconds.</returns>
        public IObservable<DateTimeOffset> Process(IObservable<DateTimeOffset> source)
        {
            return source.Select(value => value.AddTicks(-(value.Ticks % TimeSpan.TicksPerSecond)));
        }
    }
}
