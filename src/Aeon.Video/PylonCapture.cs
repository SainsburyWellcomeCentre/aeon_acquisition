using Bonsai;
using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;
using Bonsai.Harp;

namespace Aeon.Video
{
    /// <summary>
    /// Represents an operator that configures and initializes a Pylon camera for triggered
    /// acquisition.
    /// </summary>
    [Description("Configures and initializes a Pylon camera for triggered acquisition.")]
    public class PylonCapture : Bonsai.Pylon.PylonCapture
    {
        /// <summary>
        /// Generates a sequence of video frames acquired from the camera, where each frame is
        /// timestamped with the time of the corresponding trigger event.
        /// </summary>
        /// <typeparam name="TPayload">
        /// The type of the payload of each trigger event in the <paramref name="source"/> sequence.
        /// </typeparam>
        /// <param name="source">
        /// The sequence of timestamped trigger events, one for each frame the camera is expected
        /// to acquire.
        /// </param>
        /// <returns>
        /// A sequence of timestamped <see cref="VideoDataFrame"/> objects. Frames dropped by the
        /// camera are skipped, so each emitted frame keeps the timestamp of its own trigger event.
        /// </returns>
        public IObservable<Timestamped<VideoDataFrame>> Generate<TPayload>(IObservable<Timestamped<TPayload>> source)
        {
            var frames = Generate();
            return frames
                .Select(frame => new VideoDataFrame(
                    frame.Image,
                    frame.ChunkData.CounterValue,
                    frame.ChunkData.Timestamp))
                .FillGaps(frame => frame.ChunkData.FrameID, (previous, current) => (int)(current - previous - 1))
                .Zip(source, (frame, payload) => Timestamped.Create(frame, payload.Seconds))
                .Where(timestamped => timestamped.Value != null);
        }
    }
}
