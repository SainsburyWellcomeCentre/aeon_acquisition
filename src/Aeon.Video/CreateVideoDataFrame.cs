using Bonsai;
using OpenCV.Net;
using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;

namespace Aeon.Video
{
    /// <summary>
    /// Represents an operator that converts a sequence of image-metadata pairs into a sequence of
    /// VideoDataFrame objects.
    /// </summary>
    [Combinator]
    [Description("Converts a sequence of image-metadata pairs into a sequence of VideoDataFrame objects.")]
    public class CreateVideoDataFrame
    {
        /// <summary>
        /// Converts each pair of image and chunk metadata in an observable sequence into a video
        /// data frame.
        /// </summary>
        /// <param name="source">
        /// The sequence of pairs, each holding an image and the chunk metadata for that image.
        /// </param>
        /// <returns>
        /// A sequence of <see cref="VideoDataFrame"/> objects, each holding the image and chunk
        /// metadata of the corresponding pair.
        /// </returns>
        public IObservable<VideoDataFrame> Process(IObservable<Tuple<IplImage, VideoChunkData>> source)
        {
            return source.Select(xs => new VideoDataFrame(xs.Item1, xs.Item2));
        }
    }
}
