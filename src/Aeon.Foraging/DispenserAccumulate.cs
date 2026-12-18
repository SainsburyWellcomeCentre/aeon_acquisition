using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;
using Bonsai;

namespace Aeon.Foraging
{
    /// <summary>
    /// Represents an operator that generates a sequence of the estimated number of units in
    /// the specified dispenser.
    /// </summary>
    [Combinator]
    [Description("Generates a sequence of the estimated number of units in the specified dispenser.")]
    public class DispenserAccumulate
    {
        /// <summary>
        /// Accumulates a sequence of dispenser events into a sequence of dispenser states,
        /// starting from an empty dispenser.
        /// </summary>
        /// <param name="source">
        /// The sequence of dispenser events used to update the estimated number of units.
        /// </param>
        /// <returns>
        /// A sequence of <see cref="DispenserState"/> objects representing the estimated number
        /// of units in the dispenser after each event.
        /// </returns>
        public IObservable<DispenserState> Process(IObservable<DispenserEventArgs> source)
        {
            return source.Scan(new DispenserState(), Accumulate);
        }

        /// <summary>
        /// Accumulates a sequence of dispenser events into a sequence of dispenser states,
        /// starting from the first state emitted by the <paramref name="seed"/> sequence.
        /// </summary>
        /// <param name="source">
        /// The sequence of dispenser events used to update the estimated number of units.
        /// </param>
        /// <param name="seed">
        /// The sequence whose first <see cref="DispenserState"/> object specifies the initial
        /// state of the dispenser.
        /// </param>
        /// <returns>
        /// A sequence of <see cref="DispenserState"/> objects representing the estimated number
        /// of units in the dispenser after each event.
        /// </returns>
        public IObservable<DispenserState> Process(IObservable<DispenserEventArgs> source, IObservable<DispenserState> seed)
        {
            return seed.Take(1).SelectMany(state => source.Scan(state, Accumulate));
        }

        static DispenserState Accumulate(DispenserState state, DispenserEventArgs evt)
        {
            return evt.EventType switch
            {
                DispenserEventType.Discount => new DispenserState { Count = state.Count - evt.Value },
                DispenserEventType.Refill => new DispenserState { Count = state.Count + evt.Value },
                DispenserEventType.Reset => new DispenserState { Count = evt.Value },
                _ => throw new InvalidOperationException("Invalid dispenser event type."),
            };
        }
    }

    /// <summary>
    /// Represents the estimated number of units in a dispenser.
    /// </summary>
    public class DispenserState
    {
        /// <summary>
        /// Gets or sets the estimated number of units in the dispenser.
        /// </summary>
        public int Count { get; set; }

        /// <inheritdoc/>
        public override string ToString()
        {
            return $"DispenserState(Total: {Count})";
        }
    }
}
