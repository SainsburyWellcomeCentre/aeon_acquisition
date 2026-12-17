namespace Aeon.Ephys;

public partial class Bno055Configuration
{
    /// <summary>
    /// Converts the specified <see cref="Bno055Configuration"/> into the ONIX operator that
    /// configures a BNO055 inertial measurement unit.
    /// </summary>
    /// <param name="value">The configuration to convert.</param>
    /// <returns>
    /// An ONIX operator that configures the BNO055 inertial measurement unit with the settings in
    /// <paramref name="value"/>.
    /// </returns>
    public static explicit operator OpenEphys.Onix1.ConfigureBno055(Bno055Configuration value)
    {
        return new OpenEphys.Onix1.ConfigureBno055
        {
            Enable = value.Enable
        };
    }
}
