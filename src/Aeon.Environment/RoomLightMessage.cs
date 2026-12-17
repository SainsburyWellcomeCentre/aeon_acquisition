namespace Aeon.Environment
{
    /// <summary>
    /// Represents a message that sets the intensity of a single room light channel.
    /// </summary>
    public struct RoomLightMessage
    {
        /// <summary>
        /// Gets or sets the unique ID of the room light channel.
        /// </summary>
        public int Channel;

        /// <summary>
        /// Gets or sets the intensity to set on the room light channel.
        /// </summary>
        public int Value;

        /// <summary>
        /// Initializes a new instance of the <see cref="RoomLightMessage"/> structure with the
        /// specified channel and intensity.
        /// </summary>
        /// <param name="channel">The unique ID of the room light channel.</param>
        /// <param name="value">The intensity to set on the room light channel.</param>
        public RoomLightMessage(int channel, int value)
        {
            Channel = channel;
            Value = value;
        }

        /// <inheritdoc/>
        public override string ToString()
        {
            return $"RoomLight({Channel}, {Value})";
        }
    }
}
