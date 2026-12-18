using System;
using System.ComponentModel;
using Bonsai;

namespace Aeon.Environment
{
    /// <summary>
    /// Represents an operator that provides a type signature for converting values into weight
    /// measurements.
    /// </summary>
    [Description("Provides a type signature for converting values into weight measurements.")]
    public class WeightRaw : Transform<WeightMeasurement, WeightMeasurement>
    {
        /// <summary>
        /// Returns the sequence of weight measurements without modification.
        /// </summary>
        /// <param name="source">The sequence of weight measurements.</param>
        /// <returns>
        /// A sequence that is identical to the <paramref name="source"/> sequence.
        /// </returns>
        public override IObservable<WeightMeasurement> Process(IObservable<WeightMeasurement> source)
        {
            return source;
        }
    }
}
