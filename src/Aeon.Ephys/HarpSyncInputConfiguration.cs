namespace Aeon.Ephys;

public partial class HarpSyncInputConfiguration
{
    /// <summary>
    /// Converts the specified <see cref="HarpSyncInputConfiguration"/> into the ONIX operator that
    /// configures the breakout board Harp synchronization input.
    /// </summary>
    /// <param name="value">The configuration to convert.</param>
    /// <returns>
    /// An ONIX operator that configures the breakout board Harp synchronization input with the
    /// settings in <paramref name="value"/>.
    /// </returns>
    public static explicit operator OpenEphys.Onix1.ConfigureHarpSyncInput(
        HarpSyncInputConfiguration value)
    {
        return new OpenEphys.Onix1.ConfigureHarpSyncInput
        {
            Enable = value.Enable,
            Source = value.Source
        };
    }
}
