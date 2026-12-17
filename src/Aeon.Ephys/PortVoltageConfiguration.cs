namespace Aeon.Ephys;

public partial class PortVoltageConfiguration
{
    /// <summary>
    /// Converts the specified <see cref="PortVoltageConfiguration"/> into the ONIX setting for the
    /// link voltage of a headstage port.
    /// </summary>
    /// <param name="value">The configuration to convert.</param>
    /// <returns>
    /// An ONIX setting for the link voltage of the headstage port with the settings in
    /// <paramref name="value"/>.
    /// </returns>
    public static explicit operator OpenEphys.Onix1.AutoPortVoltage(PortVoltageConfiguration value)
    {
        return new OpenEphys.Onix1.AutoPortVoltage
        {
            Requested = value.Requested
        };
    }
}
