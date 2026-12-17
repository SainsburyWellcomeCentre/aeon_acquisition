namespace Aeon.Environment
{
    /// <summary>
    /// Represents the normalized light levels to set on each type of room light channel.
    /// </summary>
    public struct RoomLightPreset
    {
        /// <summary>
        /// Gets or sets the normalized light level to set on the cold-white channels.
        /// </summary>
        public float ColdWhite;

        /// <summary>
        /// Gets or sets the normalized light level to set on the warm-white channels.
        /// </summary>
        public float WarmWhite;

        /// <summary>
        /// Gets or sets the normalized light level to set on the red light channels.
        /// </summary>
        public float Red;

        /// <summary>
        /// Initializes a new instance of the <see cref="RoomLightPreset"/> structure with the
        /// specified light levels.
        /// </summary>
        /// <param name="coldWhite">
        /// The normalized light level to set on the cold-white channels.
        /// </param>
        /// <param name="warmWhite">
        /// The normalized light level to set on the warm-white channels.
        /// </param>
        /// <param name="red">The normalized light level to set on the red light channels.</param>
        public RoomLightPreset(float coldWhite, float warmWhite, float red)
        {
            ColdWhite = coldWhite;
            WarmWhite = warmWhite;
            Red = red;
        }

        /// <inheritdoc/>
        public override readonly string ToString()
        {
            return $"RoomLightPreset({ColdWhite}, {WarmWhite}, {Red})";
        }
    }
}
