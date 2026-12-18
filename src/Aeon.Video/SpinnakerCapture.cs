using Bonsai;
using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;
using SpinnakerNET;
using Bonsai.Harp;

namespace Aeon.Video
{
    /// <summary>
    /// Represents an operator that configures and initializes a Spinnaker camera for triggered
    /// acquisition.
    /// </summary>
    [Description("Configures and initializes a Spinnaker camera for triggered acquisition.")]
    public class SpinnakerCapture : Bonsai.Spinnaker.SpinnakerCapture
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SpinnakerCapture"/> class.
        /// </summary>
        public SpinnakerCapture()
        {
            ExposureTime = 1e6 / 50 - 1000;
            Binning = 1;
        }

        /// <summary>
        /// Gets or sets the duration of each individual exposure, in microseconds.
        /// </summary>
        /// <remarks>
        /// The exposure time should be about one millisecond shorter than the interval between
        /// camera triggers, so the camera is ready for the next trigger.
        /// </remarks>
        [Description("The duration of each individual exposure, in microseconds. In general, this should be 1 / frameRate - 1 millisecond to prepare for next trigger.")]
        public double ExposureTime { get; set; }

        /// <summary>
        /// Gets or sets the gain of the sensor.
        /// </summary>
        [Description("The gain of the sensor.")]
        public double Gain { get; set; }

        /// <summary>
        /// Gets or sets the size of the binning area of the sensor, as the number of pixels along
        /// each side of the square binning region.
        /// </summary>
        [Description("The size of the binning area of the sensor, e.g. a binning size of 2 specifies a 2x2 binning region.")]
        public int Binning { get; set; }

        /// <inheritdoc/>
        protected override void Configure(Bonsai.Spinnaker.SpinnakerCameraHandle handle)
        {
            var camera = handle.GetManagedCamera();
            try { camera.AcquisitionStop.Execute(); }
            catch { }
            camera.BinningSelector.Value = BinningSelectorEnums.All.ToString();
            camera.BinningHorizontalMode.Value = BinningHorizontalModeEnums.Sum.ToString();
            camera.BinningVerticalMode.Value = BinningVerticalModeEnums.Sum.ToString();
            camera.BinningHorizontal.Value = Binning;
            camera.BinningVertical.Value = Binning;
            camera.AcquisitionFrameRateEnable.Value = false;
            camera.TriggerMode.Value = TriggerModeEnums.On.ToString();
            camera.TriggerSelector.Value = TriggerSelectorEnums.FrameStart.ToString();
            camera.TriggerSource.Value = TriggerSourceEnums.Line0.ToString();
            camera.TriggerOverlap.Value = TriggerOverlapEnums.ReadOut.ToString();
            camera.TriggerActivation.Value = TriggerActivationEnums.RisingEdge.ToString();
            camera.ExposureAuto.Value = ExposureAutoEnums.Off.ToString();
            camera.ExposureMode.Value = ExposureModeEnums.Timed.ToString();
            camera.ExposureTime.Value = ExposureTime;
            camera.DeviceLinkThroughputLimit.Value = camera.DeviceLinkThroughputLimit.Max;
            camera.GainAuto.Value = GainAutoEnums.Off.ToString();
            camera.Gain.Value = Gain;
            base.Configure(handle);
        }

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
                .Select(frame => new VideoDataFrame(frame.Image, frame.ChunkData.FrameID, frame.ChunkData.Timestamp))
                .FillGaps(frame => frame.ChunkData.FrameID, (previous, current) => (int)(current - previous - 1))
                .Zip(source, (frame, payload) => Timestamped.Create(frame, payload.Seconds))
                .Where(timestamped => timestamped.Value != null);
        }
    }

    /// <summary>
    /// Represents an operator that configures and initializes a Spinnaker camera for triggered
    /// acquisition.
    /// </summary>
    /// <remarks>
    /// This type is obsolete. Use <see cref="SpinnakerCapture"/> instead.
    /// </remarks>
    [Obsolete]
    [Description("Configures and initializes a Spinnaker camera for triggered acquisition.")]
    public class AeonCapture : SpinnakerCapture
    {
    }
}
