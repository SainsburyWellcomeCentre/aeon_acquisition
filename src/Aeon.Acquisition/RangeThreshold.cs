using Bonsai;
using Bonsai.Harp;
using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;

namespace Aeon.Acquisition
{
    /// <summary>
    /// Represents an operator that tests which values lie within the specified range.
    /// </summary>
    /// <remarks>
    /// A bound that is <see langword="null"/> leaves the range unbounded on that side. A value
    /// that is not a number never lies within the range.
    /// </remarks>
    [Description("Tests which values lie within the specified range.")]
    public class RangeThreshold : Transform<double, bool>
    {
        /// <summary>
        /// Gets or sets the inclusive lower bound of the range.
        /// </summary>
        [Description("The inclusive lower bound of the range.")]
        public double? Lower { get; set; }

        /// <summary>
        /// Gets or sets the exclusive upper bound of the range.
        /// </summary>
        [Description("The exclusive upper bound of the range.")]
        public double? Upper { get; set; }

        /// <summary>
        /// Tests whether each value in the <paramref name="source"/> sequence lies within the
        /// specified range.
        /// </summary>
        /// <param name="source">The sequence of values to test.</param>
        /// <returns>
        /// A sequence of boolean values that are <see langword="true"/> if the value lies within the
        /// range; otherwise, <see langword="false"/>.
        /// </returns>
        public override IObservable<bool> Process(IObservable<double> source)
        {
            return source.Select(value => !(Lower > value || value >= Upper) && !double.IsNaN(value));
        }

        /// <summary>
        /// Tests whether each timestamped value in the <paramref name="source"/> sequence lies
        /// within the specified range.
        /// </summary>
        /// <param name="source">The sequence of timestamped values to test.</param>
        /// <returns>
        /// A sequence of timestamped boolean values that are <see langword="true"/> if the value
        /// lies within the range; otherwise, <see langword="false"/>.
        /// </returns>
        public IObservable<Timestamped<bool>> Process(IObservable<Timestamped<double>> source)
        {
            return source.Select(input => Timestamped.Create(
                !(Lower > input.Value || input.Value >= Upper) && !double.IsNaN(input.Value),
                input.Seconds));
        }
    }
}
