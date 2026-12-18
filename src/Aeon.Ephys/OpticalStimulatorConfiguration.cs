namespace Aeon.Ephys;

public partial class OpticalStimulatorConfiguration
{
    /// <summary>
    /// Converts the specified <see cref="OpticalStimulatorConfiguration"/> into the ONIX operator
    /// that configures the headstage onboard optical stimulator.
    /// </summary>
    /// <param name="value">The configuration to convert.</param>
    /// <returns>
    /// An ONIX operator that configures the headstage onboard optical stimulator with the settings
    /// in <paramref name="value"/>.
    /// </returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// The number of pulses per burst or bursts per train in <paramref name="value"/> is negative.
    /// </exception>
    public static explicit operator OpenEphys.Onix1.ConfigureHeadstage64OpticalStimulator(
        OpticalStimulatorConfiguration value)
    {
        return new OpenEphys.Onix1.ConfigureHeadstage64OpticalStimulator
        {
            Arm = value.Arm,
            MaxCurrent = value.MaxCurrent,
            ChannelOneCurrent = value.ChannelOneCurrent,
            ChannelTwoCurrent = value.ChannelTwoCurrent,
            Delay = value.Delay,
            PulseDuration = value.PulseDuration,
            PulsesPerSecond = value.PulsesPerSecond,
            PulsesPerBurst = ConfigurationConversion.ToUInt32(value.PulsesPerBurst, nameof(PulsesPerBurst)),
            InterBurstInterval = value.InterBurstInterval,
            BurstsPerTrain = ConfigurationConversion.ToUInt32(value.BurstsPerTrain, nameof(BurstsPerTrain))
        };
    }
}
