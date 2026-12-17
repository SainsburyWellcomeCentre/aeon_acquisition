using Bonsai;
using Bonsai.Harp;
using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;

namespace Aeon.Environment
{
    /// <summary>
    /// Represents an operator that converts a sequence of weight measurements into a sequence
    /// of Harp messages.
    /// </summary>
    [Combinator]
    [Description("Converts a sequence of weight measurements into a sequence of Harp messages.")]
    [WorkflowElementCategory(ElementCategory.Transform)]
    public class FormatWeight
    {
        /// <summary>
        /// Gets or sets the address of the virtual Harp register.
        /// </summary>
        [Description("The address of the virtual Harp register.")]
        public int Address { get; set; } = 200;

        /// <summary>
        /// Converts each weight measurement in the sequence into a timestamped Harp event
        /// message.
        /// </summary>
        /// <param name="source">The sequence of weight measurements to convert.</param>
        /// <returns>
        /// A sequence of Harp messages, each containing the value and confidence of the
        /// corresponding weight measurement.
        /// </returns>
        public IObservable<HarpMessage> Process(IObservable<WeightMeasurement> source)
        {
            return source.Select(input => HarpMessage.FromSingle(
                Address,
                input.Timestamp,
                MessageType.Event,
                input.Value,
                input.Confidence));
        }
    }
}
