using Bonsai;
using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;
using Bonsai.Vision;
using OpenCV.Net;

namespace Aeon.Vision
{
    /// <summary>
    /// Represents an operator that takes the N-largest binary regions.
    /// </summary>
    [Combinator]
    [Description("Takes the N-largest binary regions.")]
    [WorkflowElementCategory(ElementCategory.Transform)]
    public class TakeLargestRegions
    {
        /// <summary>
        /// Gets or sets the number of largest binary regions to take.
        /// </summary>
        [Description("The number of largest binary regions to take.")]
        public int Count { get; set; }

        /// <summary>
        /// Takes the largest binary regions from each collection of binary regions in an
        /// observable sequence.
        /// </summary>
        /// <remarks>
        /// If a collection has fewer regions than the specified number, the result is padded
        /// with empty regions whose centroid and orientation are not a number.
        /// </remarks>
        /// <param name="source">
        /// The sequence of collections of binary regions from which to take the largest
        /// regions.
        /// </param>
        /// <returns>
        /// A sequence of collections containing the specified number of binary regions from each
        /// collection in the <paramref name="source"/> sequence, sorted by descending area.
        /// </returns>
        public IObservable<ConnectedComponentCollection> Process(IObservable<ConnectedComponentCollection> source)
        {
            return source.Select(value =>
            {
                var regionCount = Count;
                var largestRegions = value.OrderByDescending(x => x.Area).Take(regionCount).ToList();
                while (largestRegions.Count < regionCount)
                {
                    var missingRegion = new ConnectedComponent();
                    missingRegion.Centroid = new Point2f(float.NaN, float.NaN);
                    missingRegion.Orientation = double.NaN;
                    largestRegions.Add(missingRegion);
                }
                return new ConnectedComponentCollection(largestRegions, value.ImageSize);
            });
        }
    }
}
