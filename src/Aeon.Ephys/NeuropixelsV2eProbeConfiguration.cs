namespace Aeon.Ephys;

public partial class NeuropixelsV2eProbeConfiguration
{
    /// <summary>
    /// Converts the specified <see cref="NeuropixelsV2eProbeConfiguration"/> into the ONIX operator
    /// that configures a Neuropixels 2.0 probe.
    /// </summary>
    /// <param name="value">The configuration to convert.</param>
    /// <returns>
    /// An ONIX operator that configures the Neuropixels 2.0 probe with the settings in
    /// <paramref name="value"/>.
    /// </returns>
    public static explicit operator OpenEphys.Onix1.ConfigureNeuropixelsV2PsbDecoder(
        NeuropixelsV2eProbeConfiguration value)
    {
        return new OpenEphys.Onix1.ConfigureNeuropixelsV2PsbDecoder
        {
            Enable = value.Enable,
            ProbeConfiguration =
                (OpenEphys.Onix1.NeuropixelsV2ProbeConfiguration)value.ProbeConfiguration
        };
    }
}
