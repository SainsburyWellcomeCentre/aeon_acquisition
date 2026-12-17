using Bonsai;
using OpenEphys.Onix1;
using System;
using System.ComponentModel;
using System.Reactive.Linq;

namespace Aeon.Ephys;

/// <summary>
/// Represents an operator that converts a headstage-specific data frame into a common ephys frame.
/// </summary>
[Combinator]
[Description("Converts a headstage-specific data frame into a common ephys frame.")]
[WorkflowElementCategory(ElementCategory.Transform)]
public class ConvertToEphysFrame
{
    /// <summary>
    /// Converts each Neuropixels 2.0 data frame in an observable sequence into a common ephys frame.
    /// </summary>
    /// <param name="source">
    /// The sequence of <see cref="NeuropixelsV2DataFrame"/> objects to convert.
    /// </param>
    /// <returns>
    /// A sequence of <see cref="EphysFrame"/> objects created from each data frame in
    /// <paramref name="source"/>.
    /// </returns>
    public IObservable<EphysFrame> Process(IObservable<NeuropixelsV2DataFrame> source)
    {
        return source.Select(value => new EphysFrame(value));
    }

    /// <summary>
    /// Converts each beta Neuropixels 2.0 data frame in an observable sequence into a common ephys
    /// frame.
    /// </summary>
    /// <param name="source">
    /// The sequence of <see cref="NeuropixelsV2BetaDataFrame"/> objects to convert.
    /// </param>
    /// <returns>
    /// A sequence of <see cref="EphysFrame"/> objects created from each data frame in
    /// <paramref name="source"/>.
    /// </returns>
    public IObservable<EphysFrame> Process(IObservable<NeuropixelsV2BetaDataFrame> source)
    {
        return source.Select(value => new EphysFrame(value));
    }

    /// <summary>
    /// Converts each RHD2000 data frame in an observable sequence into a common ephys frame.
    /// </summary>
    /// <param name="source">
    /// The sequence of <see cref="Rhd2000DataFrame"/> objects to convert.
    /// </param>
    /// <returns>
    /// A sequence of <see cref="EphysFrame"/> objects created from each data frame in
    /// <paramref name="source"/>.
    /// </returns>
    public IObservable<EphysFrame> Process(IObservable<Rhd2000DataFrame> source)
    {
        return source.Select(value => new EphysFrame(value));
    }
}
