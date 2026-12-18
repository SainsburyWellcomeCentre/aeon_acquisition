using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reactive.Linq;
using Bonsai;
using Bonsai.Harp;
using Bonsai.Vision;
using OpenCV.Net;

namespace Aeon.Video
{
    /// <summary>
    /// Represents an operator that configures and initializes a file capture for timestamped
    /// replay of video data.
    /// </summary>
    [Description("Configures and initializes a file capture for timestamped replay of video data.")]
    public class VideoFileCapture : Source<Timestamped<VideoDataFrame>>
    {
        /// <summary>
        /// Gets or sets the path to the file used to source the video frames.
        /// </summary>
        [Description("The path to the file used to source the video frames.")]
        [Editor("Bonsai.Design.OpenFileNameEditor, Bonsai.Design", DesignTypes.UITypeEditor)]
        public string FileName { get; set; }

        /// <summary>
        /// Generates a sequence of video frames read from the file, each timestamped with the frame
        /// metadata recorded for it.
        /// </summary>
        /// <returns>
        /// A sequence of timestamped <see cref="VideoDataFrame"/> objects, with the timestamp, frame
        /// ID, and camera timestamp of each frame read from the metadata file.
        /// </returns>
        /// <remarks>
        /// The metadata file has the same name as the video file with the .csv extension. It contains
        /// a header row followed by one row per frame, with the timestamp in seconds, the frame ID,
        /// and the camera timestamp.
        /// </remarks>
        public override IObservable<Timestamped<VideoDataFrame>> Generate()
        {
            var videoFileName = FileName;
            if (string.IsNullOrEmpty(videoFileName))
            {
                throw new InvalidOperationException("A valid file name must be specified");
            }

            return Observable.Defer(() =>
            {
                var grayscale = new Grayscale();
                var capture = new FileCapture { FileName = videoFileName };
                var metadataFileName = Path.ChangeExtension(videoFileName, ".csv");
                var metadataContents = File.ReadAllLines(metadataFileName).Skip(1).Select(row =>
                {
                    var values = row.Split(',');
                    if (values.Length != 3 ||
                        !double.TryParse(values[0], out double seconds) ||
                        !long.TryParse(values[1], out long frameID) ||
                        !long.TryParse(values[2], out long frameTimestamp))
                    {
                        throw new InvalidOperationException(
                            "Frame metadata file should be in 3-column comma-separated text format.");
                    }

                    return (seconds, frameID, frameTimestamp);
                }).ToArray();

                var frames = capture.Generate();
                return grayscale.Process(frames).Select((frame, index) =>
                {
                    var (seconds, frameID, frameTimestamp) = metadataContents[index];
                    var dataFrame = new VideoDataFrame(frame, frameID, frameTimestamp);
                    return Timestamped.Create(dataFrame, seconds);
                });
            });
        }

        /// <summary>
        /// Generates a sequence of video frames read from the file, where each frame is emitted
        /// in response to an event in the source sequence and timestamped with the time of that
        /// event.
        /// </summary>
        /// <typeparam name="TPayload">
        /// The type of the payload of each event in the <paramref name="source"/> sequence.
        /// </typeparam>
        /// <param name="source">
        /// The sequence of timestamped events used to request and timestamp each video frame.
        /// </param>
        /// <returns>
        /// A sequence of timestamped <see cref="VideoDataFrame"/> objects. Frame IDs are counted
        /// from zero and the camera timestamp of each frame is the event time in microseconds.
        /// </returns>
        /// <remarks>
        /// If the file is a still image, the same image is emitted for every event. Otherwise, the
        /// video file is replayed in a loop.
        /// </remarks>
        public IObservable<Timestamped<VideoDataFrame>> Generate<TPayload>(IObservable<Timestamped<TPayload>> source)
        {
            var videoFileName = FileName;
            if (string.IsNullOrEmpty(videoFileName))
            {
                throw new InvalidOperationException("A valid file name must be specified");
            }

            const string ImageExtensions = ".png;.bmp;.jpg;.jpeg;.tif;.tiff;.exr";
            var extension = Path.GetExtension(videoFileName);
            return source.Publish(trigger =>
            {
                var frameID = 0L;
                Timestamped<VideoDataFrame> TimestampFrame(Timestamped<TPayload> timestamped, IplImage frame)
                {
                    var dataFrame = new VideoDataFrame(frame, frameID++, (long)(timestamped.Seconds * 1e6));
                    return Timestamped.Create(dataFrame, timestamped.Seconds);
                }

                if (!string.IsNullOrEmpty(extension) && ImageExtensions.Contains(extension))
                {
                    var capture = new LoadImage { FileName = videoFileName, Mode = LoadImageFlags.Grayscale };
                    return trigger.CombineLatest(capture.Generate(), TimestampFrame);
                }
                else
                {
                    var grayscale = new Grayscale();
                    var capture = new FileCapture { FileName = videoFileName, Loop = true };
                    return trigger.Zip(grayscale.Process(capture.Generate(trigger)), TimestampFrame);
                }
            });
        }
    }
}
