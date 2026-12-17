using OpenCV.Net;
using OpenEphys.Onix1;

namespace Aeon.Ephys;

/// <summary>
/// Represents a buffer of electrophysiology samples, independent of the headstage that produced it.
/// </summary>
/// <remarks>
/// The same workflow can process frames from any headstage. The original data frame is available
/// from <see cref="BufferedDataFrame"/>, and its amplifier samples from <see cref="AmplifierData"/>.
/// </remarks>
public class EphysFrame
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EphysFrame"/> class from the specified
    /// Neuropixels 2.0 data frame.
    /// </summary>
    /// <param name="value">The data frame of a Neuropixels 2.0 probe.</param>
    public EphysFrame(NeuropixelsV2DataFrame value)
    {
        BufferedDataFrame = value;
        AmplifierData = value.AmplifierData;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="EphysFrame"/> class from the specified beta
    /// Neuropixels 2.0 data frame.
    /// </summary>
    /// <param name="value">The data frame of a beta Neuropixels 2.0 probe.</param>
    public EphysFrame(NeuropixelsV2BetaDataFrame value)
    {
        BufferedDataFrame = value;
        AmplifierData = value.AmplifierData;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="EphysFrame"/> class from the specified RHD2000
    /// data frame.
    /// </summary>
    /// <param name="value">The data frame of an RHD2000 bioamplifier.</param>
    public EphysFrame(Rhd2000DataFrame value)
    {
        BufferedDataFrame = value;
        AmplifierData = value.AmplifierData;
    }

    /// <summary>
    /// Gets the headstage-specific data frame from which the ephys frame was created.
    /// </summary>
    public BufferedDataFrame BufferedDataFrame { get; private set; }

    /// <summary>
    /// Gets the matrix of amplifier samples, with one row per channel and one column per sample.
    /// </summary>
    public Mat AmplifierData { get; private set; }

    /// <summary>
    /// Gets the acquisition clock counter value of each sample in the frame.
    /// </summary>
    public ulong[] Clock
    {
        get { return BufferedDataFrame.Clock; }
    }

    /// <summary>
    /// Gets the hub clock counter value of each sample in the frame.
    /// </summary>
    public ulong[] HubClock
    {
        get { return BufferedDataFrame.HubClock; }
    }
}
