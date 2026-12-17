namespace Aeon.Ephys;

public partial class MemoryMonitorConfiguration
{
    /// <summary>
    /// Converts the specified <see cref="MemoryMonitorConfiguration"/> into the ONIX operator that
    /// configures the breakout board memory monitor.
    /// </summary>
    /// <param name="value">The configuration to convert.</param>
    /// <returns>
    /// An ONIX operator that configures the breakout board memory monitor with the settings in
    /// <paramref name="value"/>.
    /// </returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// The sample rate in <paramref name="value"/> is negative.
    /// </exception>
    public static explicit operator OpenEphys.Onix1.ConfigureMemoryMonitor(MemoryMonitorConfiguration value)
    {
        return new OpenEphys.Onix1.ConfigureMemoryMonitor
        {
            Enable = value.Enable,
            SamplesPerSecond = ConfigurationConversion.ToUInt32(value.SamplesPerSecond, nameof(SamplesPerSecond))
        };
    }
}
