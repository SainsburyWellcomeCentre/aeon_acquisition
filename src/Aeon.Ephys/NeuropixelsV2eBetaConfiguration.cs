namespace Aeon.Ephys;

public partial class NeuropixelsV2eBetaConfiguration
{
    /// <summary>
    /// Converts the specified <see cref="NeuropixelsV2eBetaConfiguration"/> into the ONIX operator
    /// that configures a beta NeuropixelsV2e headstage.
    /// </summary>
    /// <param name="value">The configuration to convert.</param>
    /// <returns>
    /// An ONIX operator that configures the beta NeuropixelsV2e headstage with the settings in
    /// <paramref name="value"/>.
    /// </returns>
    public static explicit operator OpenEphys.Onix1.ConfigureHeadstageNeuropixelsV2eBeta(
        NeuropixelsV2eBetaConfiguration value)
    {
        return new OpenEphys.Onix1.ConfigureHeadstageNeuropixelsV2eBeta
        {
            NeuropixelsV2A = (OpenEphys.Onix1.ConfigureNeuropixelsV2BetaPsbDecoder)value.ProbeA,
            NeuropixelsV2B = (OpenEphys.Onix1.ConfigureNeuropixelsV2BetaPsbDecoder)value.ProbeB,
            Bno055 = (OpenEphys.Onix1.ConfigurePolledBno055)value.Bno055,
            PortVoltage = (OpenEphys.Onix1.AutoPortVoltage)value.PortVoltage,
            TrackingLed = value.TrackingLed,
            Name = value.Name,
            Port = value.Port
        };
    }
}
