using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;
using Bonsai;
using Bonsai.Harp;
using Harp.RfidReader;
using OpenCV.Net;

namespace Aeon.Environment
{
    /// <summary>
    /// Represents an operator that generates a sequence of spatialized detection events when a
    /// tag enters the area of the reader.
    /// </summary>
    [Description("Generates a sequence of spatialized detection events when a tag enters the area of the reader.")]
    public class ParseRfidMeasurement : Combinator<HarpMessage, Timestamped<RfidMeasurement>>
    {
        /// <summary>
        /// Gets or sets the location to associate with each detection event.
        /// </summary>
        [Description("The location to associate with each detection event.")]
        public Point2f Location { get; set; }

        /// <summary>
        /// Generates a sequence of spatialized detection events from the tag detection
        /// messages in a sequence of RFID reader messages.
        /// </summary>
        /// <param name="source">The sequence of Harp messages from the RFID reader.</param>
        /// <returns>
        /// A sequence of timestamped <see cref="RfidMeasurement"/> values, one for each tag
        /// detection.
        /// </returns>
        public override IObservable<Timestamped<RfidMeasurement>> Process(IObservable<HarpMessage> source)
        {
            return source.Where(InboundDetectionId.Address).Select(message =>
            {
                var (tagId, timestamp) = InboundDetectionId.GetTimestampedPayload(message);
                return Timestamped.Create(new RfidMeasurement(Location, tagId), timestamp);
            });
        }
    }
}
