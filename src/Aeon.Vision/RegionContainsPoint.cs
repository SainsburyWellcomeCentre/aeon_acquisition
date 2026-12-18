using Bonsai;
using Bonsai.Harp;
using Bonsai.Vision;
using OpenCV.Net;
using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;

namespace Aeon.Vision
{
    /// <summary>
    /// Represents an operator that generates boolean values indicating whether each point in
    /// the sequence is inside a region of interest.
    /// </summary>
    [Combinator]
    [Description("Generates boolean values indicating whether each point in the sequence is inside a region of interest.")]
    public class RegionContainsPoint
    {
        /// <summary>
        /// Gets or sets the array of vertices specifying the region of interest.
        /// </summary>
        [Description("The array of vertices specifying the region of interest.")]
        [Editor("Bonsai.Vision.Design.IplImageInputRoiEditor, Bonsai.Vision.Design", DesignTypes.UITypeEditor)]
        public Point[][] Regions { get; set; }

        static bool Contains(Point[][] contour, Point2f point)
        {
            if (contour == null) return false;
            for (int i = 0; i < contour.Length; i++)
            {
                using (var contourHeader = Mat.CreateMatHeader(contour[i], contour[i].Length, 2, Depth.S32, 1))
                {
                    if (CV.PointPolygonTest(contourHeader, point, false) > 0)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Determines whether each timestamped point in an observable sequence is inside any of
        /// the specified regions of interest.
        /// </summary>
        /// <param name="source">
        /// The sequence of timestamped points to test.
        /// </param>
        /// <returns>
        /// A sequence of timestamped boolean values indicating whether each point in the
        /// <paramref name="source"/> sequence is inside any of the regions of interest, with
        /// the same timestamp as the original point.
        /// </returns>
        public IObservable<Timestamped<bool>> Process(IObservable<Timestamped<Point2f>> source)
        {
            return Observable.Defer(() =>
            {
                var regions = Regions;
                return source.Select(x =>
                {
                    var containsPoint = Contains(regions, x.Value);
                    return Timestamped.Create(containsPoint, x.Seconds);
                });
            });
        }

        /// <summary>
        /// Determines whether the centroid of each timestamped binary region in an observable
        /// sequence is inside any of the specified regions of interest.
        /// </summary>
        /// <param name="source">
        /// The sequence of timestamped binary regions to test.
        /// </param>
        /// <returns>
        /// A sequence of timestamped boolean values indicating whether the centroid of each
        /// binary region in the <paramref name="source"/> sequence is inside any of the regions
        /// of interest, with the same timestamp as the original region.
        /// </returns>
        public IObservable<Timestamped<bool>> Process(IObservable<Timestamped<ConnectedComponent>> source)
        {
            return Observable.Defer(() =>
            {
                var regions = Regions;
                return source.Select(x =>
                {
                    var containsPoint = Contains(regions, x.Value.Centroid);
                    return Timestamped.Create(containsPoint, x.Seconds);
                });
            });
        }

        /// <summary>
        /// Determines whether the centroid of any binary region in each timestamped collection
        /// in an observable sequence is inside any of the specified regions of interest.
        /// </summary>
        /// <param name="source">
        /// The sequence of timestamped collections of binary regions to test.
        /// </param>
        /// <returns>
        /// A sequence of timestamped boolean values indicating whether any centroid in each
        /// collection of binary regions in the <paramref name="source"/> sequence is inside any
        /// of the regions of interest, with the same timestamp as the original collection.
        /// </returns>
        public IObservable<Timestamped<bool>> Process(IObservable<Timestamped<ConnectedComponentCollection>> source)
        {
            return Observable.Defer(() =>
            {
                var regions = Regions;
                return source.Select(x =>
                {
                    var containsPoint = x.Value.Any(component => Contains(regions, component.Centroid));
                    return Timestamped.Create(containsPoint, x.Seconds);
                });
            });
        }
    }
}
