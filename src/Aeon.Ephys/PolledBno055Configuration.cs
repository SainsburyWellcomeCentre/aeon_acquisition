using System.Linq;

namespace Aeon.Ephys;

public partial class PolledBno055Configuration
{
    /// <summary>
    /// Converts the specified <see cref="PolledBno055Configuration"/> into the ONIX operator that
    /// configures a polled BNO055 inertial measurement unit.
    /// </summary>
    /// <param name="value">The configuration to convert.</param>
    /// <returns>
    /// An ONIX operator that configures the polled BNO055 inertial measurement unit with the
    /// settings in <paramref name="value"/>.
    /// </returns>
    public static explicit operator OpenEphys.Onix1.ConfigurePolledBno055(
        PolledBno055Configuration value)
    {
        return new OpenEphys.Onix1.ConfigurePolledBno055
        {
            Enable = value.Enable,
            AxisMap = value.AxisMap,
            AxisSign = value.AxisSign.Aggregate(
                OpenEphys.Onix1.Bno055AxisSign.Default, (sign, axis) => sign | axis)
        };
    }
}
