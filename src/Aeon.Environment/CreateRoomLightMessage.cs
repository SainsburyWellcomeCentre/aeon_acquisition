using System;
using System.ComponentModel;
using System.Reactive.Linq;
using Bonsai;

namespace Aeon.Environment
{
    /// <summary>
    /// Represents an operator that creates a room light controller message for the specified
    /// light.
    /// </summary>
    [Description("Creates a room light controller message for the specified light.")]
    public class CreateRoomLightMessage : Source<RoomLightMessage>
    {
        const int NoChange = -1;
        const int MaxLightValue = 254;

        /// <summary>
        /// Gets or sets the unique ID of the channel for this light.
        /// </summary>
        [Description("The unique ID of the channel for this light.")]
        public int Channel { get; set; }

        /// <summary>
        /// Gets or sets the intensity to set on the channel for the specified light.
        /// </summary>
        /// <remarks>
        /// A value of -1 leaves the intensity of the channel unchanged.
        /// </remarks>
        [Range(NoChange, MaxLightValue)]
        [Editor(DesignTypes.NumericUpDownEditor, DesignTypes.UITypeEditor)]
        [Description("The intensity to set on the channel for the specified light.")]
        public int Value { get; set; }

        /// <summary>
        /// Generates a sequence containing a single room light controller message for the
        /// specified light.
        /// </summary>
        /// <returns>
        /// A sequence containing a single <see cref="RoomLightMessage"/> value.
        /// </returns>
        public override IObservable<RoomLightMessage> Generate()
        {
            return Observable.Return(new RoomLightMessage(Channel, Value));
        }

        /// <summary>
        /// Generates a sequence of room light controller messages for the specified light, one
        /// for each element of the <paramref name="source"/> sequence.
        /// </summary>
        /// <typeparam name="TSource">
        /// The type of the elements in the <paramref name="source"/> sequence.
        /// </typeparam>
        /// <param name="source">
        /// The sequence of notifications used to emit new room light controller messages.
        /// </param>
        /// <returns>
        /// A sequence of <see cref="RoomLightMessage"/> values for the specified light.
        /// </returns>
        public IObservable<RoomLightMessage> Generate<TSource>(IObservable<TSource> source)
        {
            return source.Select(value => new RoomLightMessage(Channel, Value));
        }
    }
}
