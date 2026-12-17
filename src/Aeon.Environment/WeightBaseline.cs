using Bonsai;
using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;

namespace Aeon.Environment
{
    /// <summary>
    /// Represents an operator that baselines a sequence of weight measurements on a specified
    /// trigger event.
    /// </summary>
    [Combinator]
    [Description("Baselines a sequence of weight measurements on a specified trigger event.")]
    [WorkflowElementCategory(ElementCategory.Transform)]
    public class WeightBaseline
    {
        /// <summary>
        /// Baselines a sequence of weight measurements by subtracting from each measurement the
        /// first measurement received after subscription, or after the most recent notification
        /// of the <paramref name="trigger"/> sequence.
        /// </summary>
        /// <typeparam name="TOther">
        /// The type of the elements in the <paramref name="trigger"/> sequence.
        /// </typeparam>
        /// <param name="source">The sequence of weight measurements to baseline.</param>
        /// <param name="trigger">
        /// The sequence whose notifications reset the baseline reference.
        /// </param>
        /// <returns>
        /// A sequence of weight measurements relative to the current baseline reference.
        /// </returns>
        public IObservable<WeightMeasurement> Process<TOther>(IObservable<WeightMeasurement> source, IObservable<TOther> trigger)
        {
            return source
                .Window(trigger)
                .SelectMany(window =>
                    window.Publish(pwindow =>
                        pwindow.Take(1).CombineLatest(pwindow, (reference, measurement) =>
                        {
                            WeightMeasurement result;
                            result.Timestamp = measurement.Timestamp;
                            result.Confidence = measurement.Confidence;
                            result.Value = measurement.Value - reference.Value;
                            return result;
                        })));
        }
    }
}
