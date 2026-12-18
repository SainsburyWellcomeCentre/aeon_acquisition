using Aeon.Acquisition;
using Bonsai;
using Bonsai.Harp;
using System;
using System.ComponentModel;
using System.Reactive.Linq;
using System.Reactive.Subjects;

namespace Aeon.Foraging
{
    /// <summary>
    /// Represents an operator that generates a sequence of event commands for the specified
    /// dispenser.
    /// </summary>
    [DefaultProperty(nameof(Name))]
    [TypeVisualizer(typeof(DispenserEventVisualizer))]
    [Description("Generates a sequence of event commands for the specified dispenser.")]
    public class DispenserController : MetadataSource<DispenserEventArgs>, INamedElement
    {
        /// <summary>
        /// Gets or sets the name of the dispenser.
        /// </summary>
        [Description("The name of the dispenser.")]
        public string Name { get; set; }

        string INamedElement.Name => $"{Name}{nameof(DispenserController)}";

        internal BehaviorSubject<DispenserState> State { get; } = new(value: default);

        /// <summary>
        /// Generates a sequence of event commands for the dispenser, and updates the dispenser
        /// state displayed by the visualizer with each value emitted by the
        /// <paramref name="source"/> sequence.
        /// </summary>
        /// <param name="source">
        /// The sequence of <see cref="DispenserState"/> objects representing the estimated number
        /// of units in the dispenser.
        /// </param>
        /// <returns>
        /// A sequence of <see cref="DispenserEventArgs"/> objects representing the event
        /// commands for the dispenser.
        /// </returns>
        public IObservable<DispenserEventArgs> Process(IObservable<DispenserState> source)
        {
            return Process().Merge(source
                .Do(State).IgnoreElements()
                .Cast<DispenserEventArgs>());
        }

        /// <summary>
        /// Generates a sequence of timestamped event commands for the dispenser, and updates the
        /// dispenser state displayed by the visualizer with each value emitted by the
        /// <paramref name="source"/> sequence.
        /// </summary>
        /// <param name="source">
        /// The sequence of <see cref="DispenserState"/> objects representing the estimated number
        /// of units in the dispenser.
        /// </param>
        /// <param name="clockSource">
        /// The sequence of Harp messages used to timestamp each event command.
        /// </param>
        /// <returns>
        /// A sequence of timestamped <see cref="DispenserEventArgs"/> objects representing the
        /// event commands for the dispenser.
        /// </returns>
        public IObservable<Timestamped<DispenserEventArgs>> Process(IObservable<DispenserState> source, IObservable<HarpMessage> clockSource)
        {
            return Process(clockSource).Merge(source
                .Do(State).IgnoreElements()
                .Cast<Timestamped<DispenserEventArgs>>());
        }
    }
}
