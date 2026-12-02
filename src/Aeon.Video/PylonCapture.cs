using Bonsai;
using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;
using Bonsai.Harp;

namespace Aeon.Video
{
    [Description("Configures and initializes a Pylon camera for triggered acquisition.")]
    public class PylonCapture : Bonsai.Pylon.PylonCapture
    {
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
