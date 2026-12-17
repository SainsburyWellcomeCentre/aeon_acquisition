namespace Aeon.Ephys;

public partial class Ts4231Configuration
{
    /// <summary>
    /// Converts the specified <see cref="Ts4231Configuration"/> into the ONIX operator that
    /// configures a TS4231 lighthouse receiver array.
    /// </summary>
    /// <param name="value">The configuration to convert.</param>
    /// <returns>
    /// An ONIX operator that configures the TS4231 lighthouse receiver array with the settings in
    /// <paramref name="value"/>.
    /// </returns>
    public static explicit operator OpenEphys.Onix1.ConfigureTS4231V1(Ts4231Configuration value)
    {
        return new OpenEphys.Onix1.ConfigureTS4231V1
        {
            Enable = value.Enable
        };
    }
}
