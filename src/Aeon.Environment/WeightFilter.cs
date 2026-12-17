using Bonsai;
using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;
using MathNet.Numerics;

namespace Aeon.Environment
{
    /// <summary>
    /// Represents an operator that calculates a linear regression filter over a sliding window
    /// of weights.
    /// </summary>
    [Combinator]
    [Description("Calculates a linear regression filter over a sliding window of weights.")]
    [WorkflowElementCategory(ElementCategory.Transform)]
    public class WeightFilter
    {
        /// <summary>
        /// Gets or sets the number of samples in the sliding window.
        /// </summary>
        [Description("The number of samples in the sliding window.")]
        public int Count { get; set; } = 10;

        /// <summary>
        /// Calculates a linear regression filter over a sliding window of weights in the
        /// sequence.
        /// </summary>
        /// <param name="source">The sequence of weight measurements to filter.</param>
        /// <returns>
        /// A sequence of filtered weight measurements, one for each full window of
        /// <see cref="Count"/> consecutive measurements. The confidence of each filtered
        /// measurement decreases as the slope of the regression line increases.
        /// </returns>
        public IObservable<WeightMeasurement> Process(IObservable<WeightMeasurement> source)
        {
            return source
                .Buffer(Count, 1)
                .Where(buffer => buffer.Count == Count)
                .Select(buffer =>
                {
                    var xData = new double[buffer.Count];
                    var yData = new double[buffer.Count];
                    for (int i = 0; i < xData.Length; i++)
                    {
                        xData[i] = i;
                        yData[i] = buffer[i].Value;
                    }

                    WeightMeasurement result;
                    result.Timestamp = buffer[buffer.Count - 1].Timestamp;
                    var (intercept, slope) = Fit.Line(xData, yData);
                    result.Value = (float)intercept;
                    result.Confidence = 1 - (float)(Math.Atan(slope) / Constants.PiOver2);
                    return result;
                });
        }
    }
}
