using Bonsai;
using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Linq;
using Bonsai.Audio;
using Bonsai.Harp;
using OpenCV.Net;

namespace Aeon.Acquisition
{
    /// <summary>
    /// Represents an operator that configures and initializes a software timestamped audio
    /// capture.
    /// </summary>
    [Description("Configures and initializes a software timestamped audio capture.")]
    public class AeonAudio : AudioCapture
    {
        IEnumerable<Timestamped<Mat>> TimestampBuffers(IEnumerable<Mat> buffers, double timestamp)
        {
            foreach (var buffer in buffers)
            {
                yield return Timestamped.Create(buffer, timestamp);
            }
        }

        /// <summary>
        /// Captures audio buffers and timestamps each buffer with the timestamp of the first
        /// element in the <paramref name="source"/> sequence after the buffer is captured.
        /// </summary>
        /// <typeparam name="TPayload">
        /// The type of the value of each timestamped element in the <paramref name="source"/>
        /// sequence.
        /// </typeparam>
        /// <param name="source">
        /// The sequence of timestamped values used to timestamp the captured audio buffers.
        /// </param>
        /// <returns>A sequence of timestamped audio buffers.</returns>
        public IObservable<Timestamped<Mat>> Generate<TPayload>(IObservable<Timestamped<TPayload>> source)
        {
            var data = Generate();
            return source.Publish(triggers =>
                data.Buffer(triggers)
                    .Zip(triggers, (list, trigger) => TimestampBuffers(list, trigger.Seconds))
                    .SelectMany(x => x));
        }
    }
}
