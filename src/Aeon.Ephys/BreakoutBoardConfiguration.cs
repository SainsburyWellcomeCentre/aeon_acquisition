namespace Aeon.Ephys;

public partial class BreakoutBoardConfiguration
{
    /// <summary>
    /// Represents the name by which every breakout board device is addressed.
    /// </summary>
    public const string BreakoutBoardName = "BreakoutBoard";

    /// <summary>
    /// Converts the specified <see cref="BreakoutBoardConfiguration"/> into the ONIX operator that
    /// configures the breakout board.
    /// </summary>
    /// <param name="value">The configuration to convert.</param>
    /// <returns>
    /// An ONIX operator that configures the breakout board with the settings in
    /// <paramref name="value"/>.
    /// </returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// The heartbeat rate or the memory monitor sample rate in <paramref name="value"/> is negative.
    /// </exception>
    public static explicit operator OpenEphys.Onix1.ConfigureBreakoutBoard(BreakoutBoardConfiguration value)
    {
        return new OpenEphys.Onix1.ConfigureBreakoutBoard
        {
            Heartbeat = (OpenEphys.Onix1.ConfigurePersistentHeartbeat)value.Heartbeat,
            AnalogIO = (OpenEphys.Onix1.ConfigureAnalogIO)value.AnalogIo,
            DigitalIO = (OpenEphys.Onix1.ConfigureDigitalIO)value.DigitalIo,
            ClockOutput = (OpenEphys.Onix1.ConfigureOutputClock)value.ClockOutput,
            HarpInput = (OpenEphys.Onix1.ConfigureHarpSyncInput)value.HarpInput,
            MemoryMonitor = (OpenEphys.Onix1.ConfigureMemoryMonitor)value.MemoryMonitor,
            Name = BreakoutBoardName
        };
    }
}
