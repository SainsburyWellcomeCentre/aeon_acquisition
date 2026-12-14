namespace Aeon.Ephys;

public partial class NeuropixelsV2QuadShankConfiguration
{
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
