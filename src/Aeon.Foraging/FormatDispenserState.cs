using Bonsai;
using Bonsai.Harp;
using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;

namespace Aeon.Foraging
{
    /// <summary>
    /// Represents an operator that converts a sequence of dispenser states into a sequence of
    /// Harp messages.
    /// </summary>
    [Combinator]
    [Description("Converts a sequence of dispenser states into a sequence of Harp messages.")]
    [WorkflowElementCategory(ElementCategory.Transform)]
    public class FormatDispenserState
    {
        /// <summary>
        /// Gets or sets the address of the virtual Harp register.
        /// </summary>
        [Description("The address of the virtual Harp register.")]
        public int Address { get; set; } = 200;

        /// <summary>
        /// Converts each timestamped dispenser state in an observable sequence into a Harp
        /// event message containing the estimated number of units in the dispenser.
        /// </summary>
        /// <param name="source">
        /// The sequence of timestamped <see cref="DispenserState"/> objects to convert.
        /// </param>
        /// <returns>
        /// A sequence of <see cref="HarpMessage"/> objects for the virtual register at the
        /// specified address, with the same timestamps as the dispenser states.
        /// </returns>
        public IObservable<HarpMessage> Process(IObservable<Timestamped<DispenserState>> source)
        {
            return source.Select(input => HarpMessage.FromSingle(
                Address,
                input.Seconds,
                MessageType.Event,
                input.Value.Count));
        }
    }
}
