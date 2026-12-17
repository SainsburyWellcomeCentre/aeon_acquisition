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
    /// Represents an operator that computes the distance from every component in the sequence
    /// to a point.
    /// </summary>
    [Combinator]
    [Description("Computes the distance from every component in the sequence to a point.")]
    public class DistanceFromPoint
    {
        /// <summary>
        /// Gets or sets a value specifying the point used to calculate the distance from.
        /// </summary>
        [Description("Specifies the point used to calculate the distance from.")]
        [Editor("Bonsai.Vision.Design.IplImageInputRoiEditor, Bonsai.Vision.Design", DesignTypes.UITypeEditor)]
        public Point Value { get; set; }

        static double Distance(Point2f left, Point2f right)
        {
            var delta = right - left;
            return Math.Sqrt(delta.X * delta.X + delta.Y * delta.Y);
        }

        /// <summary>
        /// Computes the distance from each timestamped point in an observable sequence to the
        /// specified point.
        /// </summary>
        /// <param name="source">
        /// The sequence of timestamped points for which to compute the distance.
        /// </param>
        /// <returns>
        /// A sequence of timestamped values representing the distance from each point in the
        /// <paramref name="source"/> sequence to the specified point, with the same timestamp
        /// as the original point.
        /// </returns>
        public IObservable<Timestamped<double>> Process(IObservable<Timestamped<Point2f>> source)
        {
            return source.Select(x =>
            {
                var distance = Distance(x.Value, new Point2f(Value));
                return Timestamped.Create(distance, x.Seconds);
            });
        }

        /// <summary>
        /// Computes the distance from the centroid of each timestamped binary region in an
        /// observable sequence to the specified point.
        /// </summary>
        /// <param name="source">
        /// The sequence of timestamped binary regions for which to compute the distance.
        /// </param>
        /// <returns>
        /// A sequence of timestamped values representing the distance from the centroid of each
        /// binary region in the <paramref name="source"/> sequence to the specified point, with
        /// the same timestamp as the original region.
        /// </returns>
        public IObservable<Timestamped<double>> Process(IObservable<Timestamped<ConnectedComponent>> source)
        {
            return source.Select(x =>
            {
                var distance = Distance(x.Value.Centroid, new Point2f(Value));
                return Timestamped.Create(distance, x.Seconds);
            });
        }

        /// <summary>
        /// Computes the smallest distance from the centroids of each timestamped collection of
        /// binary regions in an observable sequence to the specified point.
        /// </summary>
        /// <param name="source">
        /// The sequence of timestamped collections of binary regions for which to compute the
        /// distance.
        /// </param>
        /// <returns>
        /// A sequence of timestamped values representing the distance from the specified point
        /// to the nearest centroid in each collection of binary regions in the
        /// <paramref name="source"/> sequence, with the same timestamp as the original
        /// collection.
        /// </returns>
        public IObservable<Timestamped<double>> Process(IObservable<Timestamped<ConnectedComponentCollection>> source)
        {
            return source.Select(x =>
            {
                var point = new Point2f(Value);
                var distance = x.Value.Min(component => Distance(point, component.Centroid));
                return Timestamped.Create(distance, x.Seconds);
            });
        }
    }
}
