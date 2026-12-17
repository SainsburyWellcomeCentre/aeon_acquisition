namespace Aeon.Ephys;

public partial class NeuropixelsV2BetaProbeConfiguration
{
    /// <summary>
    /// Converts the specified <see cref="NeuropixelsV2BetaProbeConfiguration"/> into the ONIX
    /// operator that configures a beta Neuropixels 2.0 probe.
    /// </summary>
    /// <param name="value">The configuration to convert.</param>
    /// <returns>
    /// An ONIX operator that configures the beta Neuropixels 2.0 probe with the settings in
    /// <paramref name="value"/>.
    /// </returns>
    public static explicit operator OpenEphys.Onix1.ConfigureNeuropixelsV2BetaPsbDecoder(
        NeuropixelsV2BetaProbeConfiguration value)
    {
        return new OpenEphys.Onix1.ConfigureNeuropixelsV2BetaPsbDecoder
        {
            Enable = value.Enable,
            EnableLed = value.EnableLed,
            ProbeConfiguration =
                (OpenEphys.Onix1.NeuropixelsV2ProbeConfiguration)value.ProbeConfiguration
        };
    }
}
