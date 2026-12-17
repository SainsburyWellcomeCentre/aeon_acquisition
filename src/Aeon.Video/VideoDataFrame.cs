using OpenCV.Net;

namespace Aeon.Video
{
    /// <summary>
    /// Represents a video frame together with the chunk metadata reported by the camera.
    /// </summary>
    public class VideoDataFrame
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="VideoDataFrame"/> class with the specified
        /// image, frame ID, and camera timestamp.
        /// </summary>
        /// <param name="image">The image data of the video frame.</param>
        /// <param name="frameID">The frame ID reported by the camera.</param>
        /// <param name="timestamp">The timestamp of the frame reported by the camera.</param>
        public VideoDataFrame(IplImage image, long frameID, long timestamp)
            : this(image, new VideoChunkData(frameID, timestamp))
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoDataFrame"/> class with the specified
        /// image and chunk metadata.
        /// </summary>
        /// <param name="image">The image data of the video frame.</param>
        /// <param name="chunkData">The chunk metadata reported by the camera for the frame.</param>
        public VideoDataFrame(IplImage image, VideoChunkData chunkData)
        {
            Image = image;
            ChunkData = chunkData;
        }

        /// <summary>
        /// Gets the image data of the video frame.
        /// </summary>
        public IplImage Image { get; }

        /// <summary>
        /// Gets the chunk metadata reported by the camera for the video frame.
        /// </summary>
        public VideoChunkData ChunkData { get; }
    }

    /// <summary>
    /// Represents the chunk metadata reported by the camera for a single video frame.
    /// </summary>
    public struct VideoChunkData
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="VideoChunkData"/> structure with the
        /// specified frame ID and camera timestamp.
        /// </summary>
        /// <param name="frameID">The frame ID reported by the camera.</param>
        /// <param name="timestamp">The timestamp of the frame reported by the camera.</param>
        public VideoChunkData(long frameID, long timestamp)
        {
            FrameID = frameID;
            Timestamp = timestamp;
        }

        /// <summary>
        /// Gets the frame ID reported by the camera.
        /// </summary>
        public long FrameID { get; }

        /// <summary>
        /// Gets the timestamp of the frame reported by the camera.
        /// </summary>
        public long Timestamp { get; }
    }
}
