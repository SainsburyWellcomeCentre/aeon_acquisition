using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;
using Bonsai;

namespace Aeon.Foraging
{
    /// <summary>
    /// Represents an operator that creates a sequence of dispenser event commands.
    /// </summary>
    [Description("Create a sequence of dispenser event commands.")]
    public class CreateDispenserEvent : Source<DispenserEventArgs>
    {
        /// <summary>
        /// Gets or sets the number of dispenser units associated with the event command.
        /// </summary>
        [Description("The number of dispenser units associated with the event command.")]
        public int Value { get; set; }

        /// <summary>
        /// Gets or sets a value specifying the type of dispenser event command to create.
        /// </summary>
        [Description("Specifies the type of dispenser event command to create.")]
        public DispenserEventType EventType { get; set; }

        /// <summary>
        /// Generates an observable sequence that contains a single dispenser event command.
        /// </summary>
        /// <returns>
        /// A sequence containing a single <see cref="DispenserEventArgs"/> object with the
        /// specified value and event type.
        /// </returns>
        public override IObservable<DispenserEventArgs> Generate()
        {
            return Observable.Return(new DispenserEventArgs(Value, EventType));
        }

        /// <summary>
        /// Generates a sequence of dispenser event commands, where each command is emitted
        /// whenever the <paramref name="source"/> sequence emits a notification.
        /// </summary>
        /// <typeparam name="TSource">
        /// The type of the elements in the <paramref name="source"/> sequence.
        /// </typeparam>
        /// <param name="source">
        /// The sequence containing the notifications used for emitting new dispenser event
        /// commands.
        /// </param>
        /// <returns>
        /// A sequence of <see cref="DispenserEventArgs"/> objects with the specified value and
        /// event type.
        /// </returns>
        public IObservable<DispenserEventArgs> Generate<TSource>(IObservable<TSource> source)
        {
            return source.Select(value => new DispenserEventArgs(Value, EventType));
        }
    }
}
