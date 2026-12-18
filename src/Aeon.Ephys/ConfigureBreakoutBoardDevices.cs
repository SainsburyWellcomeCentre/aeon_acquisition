using Bonsai;
using OpenEphys.Onix1;
using System;
using System.ComponentModel;
using System.Reactive.Linq;

namespace Aeon.Ephys;

/// <summary>
/// Represents an operator that configures the devices in the ONIX breakout board from the specified
/// settings.
/// </summary>
[Combinator]
[Description("Configures the devices in the ONIX breakout board from the specified settings.")]
[WorkflowElementCategory(ElementCategory.Sink)]
public class ConfigureBreakoutBoardDevices
{
    /// <summary>
    /// Gets or sets the acquisition settings of the breakout board devices.
    /// </summary>
    [Description("The acquisition settings of the breakout board devices.")]
    public BreakoutBoardConfiguration Configuration { get; set; } = new BreakoutBoardConfiguration();

    /// <summary>
    /// Adds the configuration of the breakout board devices to each ONIX context in an observable
    /// sequence.
    /// </summary>
    /// <param name="source">The sequence of ONIX contexts that hold all configuration actions.</param>
    /// <returns>
    /// A sequence that is identical to <paramref name="source"/>, where each context also holds the
    /// configuration of the breakout board devices.
    /// </returns>
    public IObservable<OnixContextTask> Process(IObservable<OnixContextTask> source)
    {
        return Observable.Defer(() => ((ConfigureBreakoutBoard)Configuration).Process(source));
    }
}
