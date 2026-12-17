using OpenCV.Net;

namespace Aeon.Environment
{
    /// <summary>
    /// Represents the detection of an RFID tag at a known location.
    /// </summary>
    public struct RfidMeasurement
    {
        /// <summary>
        /// Gets or sets the location associated with the detection event.
        /// </summary>
        public Point2f Location;

        /// <summary>
        /// Gets or sets the unique identifier of the detected tag.
        /// </summary>
        public ulong TagId;

        /// <summary>
        /// Initializes a new instance of the <see cref="RfidMeasurement"/> structure with the
        /// specified location and tag identifier.
        /// </summary>
        /// <param name="location">The location associated with the detection event.</param>
        /// <param name="tagId">The unique identifier of the detected tag.</param>
        public RfidMeasurement(Point2f location, ulong tagId)
        {
            Location = location;
            TagId = tagId;
        }

        /// <inheritdoc/>
        public override readonly string ToString()
        {
            return $"{nameof(RfidMeasurement)}(Location: {Location}, TagId: {TagId})";
        }
    }
}
