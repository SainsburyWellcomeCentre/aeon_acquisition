using Bonsai;
using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;

namespace Aeon.Foraging
{
    /// <summary>
    /// Represents an operator that generates a sequence of all changes in wheel position, in
    /// metric units.
    /// </summary>
    [Combinator]
    [Description("Generates a sequence of all changes in wheel position, in metric units.")]
    [WorkflowElementCategory(ElementCategory.Transform)]
    public class WheelDisplacement
    {
        /// <summary>
        /// Gets or sets the radius of the wheel, in metric units.
        /// </summary>
        [Description("The radius of the wheel, in metric units.")]
        public double Radius { get; set; } = 1;

        /// <summary>
        /// Computes the linear displacement of the wheel between consecutive encoder readings
        /// in an observable sequence.
        /// </summary>
        /// <param name="source">
        /// The sequence of 14-bit absolute encoder readings representing the angular position of
        /// the wheel.
        /// </param>
        /// <returns>
        /// A sequence of values representing the distance traveled by the wheel surface since
        /// the previous encoder reading, in the same units as <see cref="Radius"/>.
        /// </returns>
        public IObservable<double> Process(IObservable<ushort> source)
        {
            // All math below is done assuming a 14-bit resolution for the encoder
            const int MaxValue = ushort.MaxValue >> 2;
            const int JumpThreshold = MaxValue / 2;
            return Observable.Defer(() =>
            {
                var previous = default(ushort?);
                return source.Select(value =>
                {
                    int diff = 0;
                    if (previous.HasValue)
                    {
                        diff = value - previous.Value;
                        if (diff < -JumpThreshold) diff += MaxValue;
                        else if (diff > JumpThreshold) diff -= MaxValue;
                    }
                    previous = value;
                    return 2 * Math.PI * Radius * (diff / (double)MaxValue);
                });
            });
        }
    }
}
