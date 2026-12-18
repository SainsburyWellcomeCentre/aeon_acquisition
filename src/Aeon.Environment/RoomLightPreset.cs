namespace Aeon.Environment
{
    /// <summary>
    /// Represents the light levels to set on each type of room light channel.
    /// </summary>
    /// <remarks>
    /// How each light level is interpreted depends on the interpolation method of the matching
    /// fixture in <see cref="InterpolateRoomLightPreset"/>. Without interpolation, the light level
    /// is the channel value sent to the controller. With linear interpolation, it is a target
    /// illuminance in lux, which the calibration file of the fixture converts into a channel value.
    /// </remarks>
    public struct RoomLightPreset
    {
        /// <summary>
        /// Gets or sets the light level to set on the cold-white channels.
        /// </summary>
        public float ColdWhite;

        /// <summary>
        /// Gets or sets the light level to set on the warm-white channels.
        /// </summary>
        public float WarmWhite;

        /// <summary>
        /// Gets or sets the light level to set on the red light channels.
        /// </summary>
        public float Red;

        /// <summary>
        /// Initializes a new instance of the <see cref="RoomLightPreset"/> structure with the
        /// specified light levels.
        /// </summary>
        /// <param name="coldWhite">The light level to set on the cold-white channels.</param>
        /// <param name="warmWhite">The light level to set on the warm-white channels.</param>
        /// <param name="red">The light level to set on the red light channels.</param>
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
