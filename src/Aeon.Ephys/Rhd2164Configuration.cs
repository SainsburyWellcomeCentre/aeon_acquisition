namespace Aeon.Ephys;

public partial class Rhd2164Configuration
{
    /// <summary>
    /// Converts the specified <see cref="Rhd2164Configuration"/> into the ONIX operator that
    /// configures an Intan RHD2164 bioamplifier.
    /// </summary>
    /// <param name="value">The configuration to convert.</param>
    /// <returns>
    /// An ONIX operator that configures the Intan RHD2164 bioamplifier with the settings in
    /// <paramref name="value"/>.
    /// </returns>
    public static explicit operator OpenEphys.Onix1.ConfigureRhd2164(Rhd2164Configuration value)
    {
        return new OpenEphys.Onix1.ConfigureRhd2164
        {
            Enable = value.Enable,
            AnalogHighCutoff = value.AnalogHighCutoff,
            AnalogLowCutoff = value.AnalogLowCutoff,
            DspCutoff = value.DspCutoff
        };
    }
}
