namespace Aeon.Ephys;

public partial class NeuropixelsV2QuadShankConfiguration
{
    /// <summary>
    /// Converts the specified <see cref="NeuropixelsV2QuadShankConfiguration"/> into the ONIX
    /// electrode configuration of a Neuropixels 2.0 quad-shank probe.
    /// </summary>
    /// <param name="value">The configuration to convert.</param>
    /// <returns>
    /// An ONIX electrode configuration of the Neuropixels 2.0 quad-shank probe with the settings in
    /// <paramref name="value"/>.
    /// </returns>
    public static explicit operator OpenEphys.Onix1.NeuropixelsV2ProbeConfiguration(
        NeuropixelsV2QuadShankConfiguration value)
    {
        return new OpenEphys.Onix1.NeuropixelsV2ProbeConfiguration
        {
            InvertPolarity = value.InvertPolarity,
            Reference = value.Reference,
            TipReferenceShanks = new System.Collections.Generic.List<int>(value.TipReferenceShanks),
            GainCalibrationFileName = value.GainCalibrationFileName,
            ProbeInterfaceFileName = value.ProbeInterfaceFileName
        };
    }
}
