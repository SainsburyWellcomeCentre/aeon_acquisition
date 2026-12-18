using Bonsai;
using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;
using Bonsai.Vision;
using Bonsai.Harp;

namespace Aeon.Vision
{
    /// <summary>
    /// Represents an operator that converts timestamped binary regions into a sequence of Harp
    /// messages.
    /// </summary>
    [Combinator]
    [Description("Converts timestamped binary regions into a sequence of Harp messages.")]
    [WorkflowElementCategory(ElementCategory.Transform)]
    public class FormatBinaryRegions
    {
        const int Address = 200;

        /// <summary>
        /// Converts each timestamped binary region in an observable sequence into a Harp event
        /// message.
        /// </summary>
        /// <param name="source">
        /// The sequence of timestamped binary regions to convert.
        /// </param>
        /// <returns>
        /// A sequence of timestamped Harp event messages containing the centroid, orientation,
        /// major and minor axis lengths, and area of each binary region in the
        /// <paramref name="source"/> sequence.
        /// </returns>
        public IObservable<HarpMessage> Process(IObservable<Timestamped<ConnectedComponent>> source)
        {
            return source.Select(x =>
            {
                var region = x.Value;
                var timestamp = x.Seconds;
                return HarpMessage.FromSingle(
                    Address,
                    timestamp,
                    MessageType.Event,
                    region.Centroid.X,
                    region.Centroid.Y,
                    (float)region.Orientation,
                    (float)region.MajorAxisLength,
                    (float)region.MinorAxisLength,
                    (float)region.Area);
            });
        }

        /// <summary>
        /// Converts each timestamped collection of binary regions in an observable sequence
        /// into Harp event messages, one for each region in the collection.
        /// </summary>
        /// <param name="source">
        /// The sequence of timestamped collections of binary regions to convert.
        /// </param>
        /// <returns>
        /// A sequence of timestamped Harp event messages containing the centroid, orientation,
        /// major and minor axis lengths, area, and index of each binary region in every
        /// collection of the <paramref name="source"/> sequence.
        /// </returns>
        public IObservable<HarpMessage> Process(IObservable<Timestamped<ConnectedComponentCollection>> source)
        {
            return source.SelectMany(x =>
            {
                var regions = x.Value;
                var timestamp = x.Seconds;
                return regions.Select((region, index) => HarpMessage.FromSingle(
                    Address,
                    timestamp,
                    MessageType.Event,
                    region.Centroid.X,
                    region.Centroid.Y,
                    (float)region.Orientation,
                    (float)region.MajorAxisLength,
                    (float)region.MinorAxisLength,
                    (float)region.Area,
                    index));
            });
        }
    }
}
