namespace Aeon.Ephys;

public partial class HeartbeatConfiguration
{
    /// <summary>
    /// Converts the specified <see cref="HeartbeatConfiguration"/> into the ONIX operator that
    /// configures the breakout board heartbeat.
    /// </summary>
    /// <param name="value">The configuration to convert.</param>
    /// <returns>
    /// An ONIX operator that configures the breakout board heartbeat with the settings in
    /// <paramref name="value"/>.
    /// </returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// The heartbeat rate in <paramref name="value"/> is negative.
    /// </exception>
    public static explicit operator OpenEphys.Onix1.ConfigurePersistentHeartbeat(
        HeartbeatConfiguration value)
    {
        return new OpenEphys.Onix1.ConfigurePersistentHeartbeat
        {
            BeatsPerSecond = ConfigurationConversion.ToUInt32(value.BeatsPerSecond, nameof(BeatsPerSecond))
        };
    }
}
