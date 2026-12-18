using Bonsai;
using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;
using Bonsai.Sleap;
using Bonsai.Harp;

namespace Aeon.Vision.Sleap
{
    /// <summary>
    /// Represents an operator that converts a timestamped pose collection into a sequence of Harp
    /// messages.
    /// </summary>
    [Combinator]
    [Description("Converts a timestamped pose collection into a sequence of Harp messages.")]
    [WorkflowElementCategory(ElementCategory.Transform)]
    public class FormatPose
    {
        /// <summary>
        /// Gets or sets the address of the formatted Harp message.
        /// </summary>
        [Description("The address of the formatted Harp message.")]
        public int Address { get; set; } = 255;

        /// <summary>
        /// Gets or sets an optional value to override or set the identity index returned by the
        /// source pose.
        /// </summary>
        /// <remarks>
        /// When formatting a pose collection, the index of each pose in the collection is added to
        /// this value.
        /// </remarks>
        [Description("Optional value to override or set the identity index returned by the source pose.")]
        public int? IdentityIndex { get; set; }

        /// <summary>
        /// Converts each timestamped pose identity into a Harp message.
        /// </summary>
        /// <param name="source">
        /// The sequence of timestamped pose identities to convert.
        /// </param>
        /// <returns>
        /// A sequence of <see cref="HarpMessage"/> objects, one for each pose identity in the
        /// <paramref name="source"/> sequence, with the identity index, the identity scores, and
        /// the position and confidence of the centroid and each body part.
        /// </returns>
        public IObservable<HarpMessage> Process(IObservable<Timestamped<PoseIdentity>> source)
        {
            return source.Select(payload =>
            {
                var i = 0;
                var pose = payload.Value;
                var timestamp = payload.Seconds;
                var data = new float[4 + pose.IdentityScores.Length + pose.Count * 3];
                data[i++] = IdentityIndex.GetValueOrDefault(pose.IdentityIndex);
                for (int k = 0; k < pose.IdentityScores.Length; k++)
                {
                    data[i++] = pose.IdentityScores[k];
                }

                data[i++] = pose.Centroid.Position.X;
                data[i++] = pose.Centroid.Position.Y;
                data[i++] = pose.Centroid.Confidence;
                foreach (var bp in pose)
                {
                    data[i++] = bp.Position.X;
                    data[i++] = bp.Position.Y;
                    data[i++] = bp.Confidence;
                }
                return HarpMessage.FromSingle(Address, timestamp, MessageType.Event, data);
            });
        }

        /// <summary>
        /// Converts each pose identity in every timestamped collection into a separate Harp message.
        /// </summary>
        /// <param name="source">
        /// The sequence of timestamped pose identity collections to convert.
        /// </param>
        /// <returns>
        /// A sequence of <see cref="HarpMessage"/> objects, one for each pose identity in every
        /// collection in the <paramref name="source"/> sequence, with the identity index, the
        /// identity scores, and the position and confidence of the centroid and each body part.
        /// </returns>
        public IObservable<HarpMessage> Process(IObservable<Timestamped<PoseIdentityCollection>> source)
        {
            return source.SelectMany(payload =>
            {
                var poseCollection = payload.Value;
                var timestamp = payload.Seconds;
                return poseCollection.Select((pose, index) =>
                {
                    int i = 0;
                    var data = new float[4 + pose.IdentityScores.Length + pose.Count * 3];
                    data[i++] = IdentityIndex.HasValue
                        ? IdentityIndex.GetValueOrDefault() + index
                        : pose.IdentityIndex;
                    for (int k = 0; k < pose.IdentityScores.Length; k++)
                    {
                        data[i++] = pose.IdentityScores[k];
                    }

                    data[i++] = pose.Centroid.Position.X;
                    data[i++] = pose.Centroid.Position.Y;
                    data[i++] = pose.Centroid.Confidence;
                    foreach (var bp in pose)
                    {
                        data[i++] = bp.Position.X;
                        data[i++] = bp.Position.Y;
                        data[i++] = bp.Confidence;
                    }
                    return HarpMessage.FromSingle(Address, timestamp, MessageType.Event, data);
                });
            });
        }

        /// <summary>
        /// Converts each timestamped pose into a Harp message.
        /// </summary>
        /// <param name="source">
        /// The sequence of timestamped poses to convert.
        /// </param>
        /// <returns>
        /// A sequence of <see cref="HarpMessage"/> objects, one for each pose in the
        /// <paramref name="source"/> sequence, with the identity index, a single not-a-number value in
        /// place of the identity scores, and the position and confidence of the centroid and each body
        /// part.
        /// </returns>
        public IObservable<HarpMessage> Process(IObservable<Timestamped<Pose>> source)
        {
            return source.Select(payload =>
            {
                int i = 0;
                var pose = payload.Value;
                var timestamp = payload.Seconds;
                var data = new float[5 + pose.Count * 3];
                data[i++] = IdentityIndex.GetValueOrDefault(-1);
                data[i++] = float.NaN;
                data[i++] = pose.Centroid.Position.X;
                data[i++] = pose.Centroid.Position.Y;
                data[i++] = pose.Centroid.Confidence;
                foreach (var bp in pose)
                {
                    data[i++] = bp.Position.X;
                    data[i++] = bp.Position.Y;
                    data[i++] = bp.Confidence;
                }
                return HarpMessage.FromSingle(Address, timestamp, MessageType.Event, data);
            });
        }

        /// <summary>
        /// Converts each pose in every timestamped collection into a separate Harp message.
        /// </summary>
        /// <param name="source">
        /// The sequence of timestamped pose collections to convert.
        /// </param>
        /// <returns>
        /// A sequence of <see cref="HarpMessage"/> objects, one for each pose in every collection
        /// in the <paramref name="source"/> sequence, with the identity index, a single not-a-number
        /// value in place of the identity scores, and the position and confidence of the centroid and
        /// each body part.
        /// </returns>
        public IObservable<HarpMessage> Process(IObservable<Timestamped<PoseCollection>> source)
        {
            return source.SelectMany(payload =>
            {
                var poseCollection = payload.Value;
                var timestamp = payload.Seconds;
                return poseCollection.Select((pose, index) =>
                {
                    int i = 0;
                    var data = new float[5 + pose.Count * 3];
                    data[i++] = IdentityIndex.GetValueOrDefault() + index;
                    data[i++] = float.NaN;
                    data[i++] = pose.Centroid.Position.X;
                    data[i++] = pose.Centroid.Position.Y;
                    data[i++] = pose.Centroid.Confidence;
                    foreach (var bp in pose)
                    {
                        data[i++] = bp.Position.X;
                        data[i++] = bp.Position.Y;
                        data[i++] = bp.Confidence;
                    }
                    return HarpMessage.FromSingle(Address, timestamp, MessageType.Event, data);
                });
            });
        }
    }
}
