using Bonsai;
using OpenEphys.Onix1;
using System;
using System.ComponentModel;
using System.Reactive.Linq;

namespace Aeon.Ephys;

/// <summary>
/// Represents an operator that configures the devices in an ONIX 64-channel headstage from the
/// specified settings.
/// </summary>
[Combinator]
[Description("Configures the devices in an ONIX 64-channel headstage from the specified settings.")]
[WorkflowElementCategory(ElementCategory.Sink)]
public class ConfigureHeadstage64Devices
{
    /// <summary>
    /// Gets or sets the acquisition settings of the 64-channel headstage devices.
    /// </summary>
    [Description("The acquisition settings of the 64-channel headstage devices.")]
    public Headstage64Configuration Configuration { get; set; } = new Headstage64Configuration();

    /// <summary>
    /// Adds the configuration of the 64-channel headstage devices to each ONIX context in an
    /// observable sequence.
    /// </summary>
    /// <param name="source">The sequence of ONIX contexts that hold all configuration actions.</param>
    /// <returns>
    /// A sequence that is identical to <paramref name="source"/>, where each context also holds the
    /// configuration of the 64-channel headstage devices.
    /// </returns>
    public IObservable<OnixContextTask> Process(IObservable<OnixContextTask> source)
    {
        return Observable.Defer(() => ((ConfigureHeadstage64)Configuration).Process(source));
    }
}
