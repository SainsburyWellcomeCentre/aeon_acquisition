namespace Aeon.Ephys;

public partial class OutputClockConfiguration
{
    /// <summary>
    /// Converts the specified <see cref="OutputClockConfiguration"/> into the ONIX operator that
    /// configures the breakout board output clock.
    /// </summary>
    /// <param name="value">The configuration to convert.</param>
    /// <returns>
    /// An ONIX operator that configures the breakout board output clock with the settings in
    /// <paramref name="value"/>.
    /// </returns>
    public static explicit operator OpenEphys.Onix1.ConfigureOutputClock(OutputClockConfiguration value)
    {
        return new OpenEphys.Onix1.ConfigureOutputClock
        {
            ClockGate = value.ClockGate,
            Frequency = value.Frequency,
            DutyCycle = value.DutyCycle,
            Delay = value.Delay
        };
    }
}
