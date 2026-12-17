namespace Aeon.Ephys;

public partial class DigitalIOConfiguration
{
    /// <summary>
    /// Converts the specified <see cref="DigitalIOConfiguration"/> into the ONIX operator that
    /// configures the breakout board digital IO.
    /// </summary>
    /// <param name="value">The configuration to convert.</param>
    /// <returns>
    /// An ONIX operator that configures the breakout board digital IO with the settings in
    /// <paramref name="value"/>.
    /// </returns>
    public static explicit operator OpenEphys.Onix1.ConfigureDigitalIO(DigitalIOConfiguration value)
    {
        return new OpenEphys.Onix1.ConfigureDigitalIO
        {
            Enable = value.Enable,
            DeadTime = value.DeadTime,
            SampleRate = value.SampleRate
        };
    }
}
