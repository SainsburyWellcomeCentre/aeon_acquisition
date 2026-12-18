using Bonsai;
using OpenEphys.Onix1;
using System;
using System.ComponentModel;
using System.Reactive.Linq;

namespace Aeon.Ephys;

/// <summary>
/// Represents an operator that configures the devices in an ONIX beta NeuropixelsV2e headstage from
/// the specified settings.
/// </summary>
[Combinator]
[Description("Configures the devices in an ONIX beta NeuropixelsV2e headstage from the specified settings.")]
[WorkflowElementCategory(ElementCategory.Sink)]
public class ConfigureNeuropixelsV2eBetaDevices
{
    /// <summary>
    /// Gets or sets the acquisition settings of the beta NeuropixelsV2e headstage devices.
    /// </summary>
    [Description("The acquisition settings of the beta NeuropixelsV2e headstage devices.")]
    public NeuropixelsV2eBetaConfiguration Configuration { get; set; } =
        new NeuropixelsV2eBetaConfiguration();

    /// <summary>
    /// Adds the configuration of the beta NeuropixelsV2e headstage devices to each ONIX context in
    /// an observable sequence.
    /// </summary>
    /// <param name="source">The sequence of ONIX contexts that hold all configuration actions.</param>
    /// <returns>
    /// A sequence that is identical to <paramref name="source"/>, where each context also holds the
    /// configuration of the beta NeuropixelsV2e headstage devices.
    /// </returns>
    public IObservable<OnixContextTask> Process(IObservable<OnixContextTask> source)
    {
        return Observable.Defer(
            () => ((ConfigureHeadstageNeuropixelsV2eBeta)Configuration).Process(source));
    }
}
