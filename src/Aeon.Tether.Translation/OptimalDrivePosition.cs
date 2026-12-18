using Bonsai;
using Bonsai.Vision;
using OpenCV.Net;
using System;
using System.ComponentModel;
using System.Reactive.Linq;

namespace Aeon.Tether.Translation
{
    /// <summary>
    /// Represents an operator that calculates the optimal horizontal position of the linear drive
    /// for maintaining tether slack, where zero corresponds to the tether fully extended and one to
    /// fully retracted.
    /// </summary>
    [Combinator]
    [Description("Calculates the optimal horizontal position of the linear drive for maintaining tether slack, where zero corresponds to the tether fully extended and one to fully retracted.")]
    [WorkflowElementCategory(ElementCategory.Transform)]
    public class OptimalDrivePosition
    {
        /// <summary>
        /// Gets or sets the coordinates of the arena center, in pixels.
        /// </summary>
        [Description("The coordinates of the arena center, in pixels.")]
        public Point ArenaCenter { get; set; }

        /// <summary>
        /// Gets or sets the coordinates of the motor plumb line on the arena floor, in pixels.
        /// </summary>
        [Description("The coordinates of the motor plumb line on the arena floor, in pixels.")]
        public Point MotorPlumbLine { get; set; }

        /// <summary>
        /// Gets or sets the radius of the circular arena, in pixels.
        /// </summary>
        [Description("The radius of the circular arena, in pixels.")]
        public double ArenaRadiusPixels { get; set; }

        /// <summary>
        /// Gets or sets the radius of the circular arena, in centimeters.
        /// </summary>
        [Description("The radius of the circular arena, in centimeters.")]
        public double ArenaRadiusCentimeters { get; set; }

        /// <summary>
        /// Gets or sets the distance from the arena floor to the bottom of the tether guide chute,
        /// in centimeters.
        /// </summary>
        [Description("The distance from the arena floor to the bottom of the tether guide chute, in centimeters.")]
        public double TetherGuideAltitude { get; set; }

        /// <summary>
        /// Gets or sets the vertical distance from the bottom of the tether guide to the tether
        /// origin, in centimeters.
        /// </summary>
        [Description("The vertical distance from the bottom of the tether guide to the tether origin, in centimeters.")]
        public double TetherGuideHeight { get; set; }

        /// <summary>
        /// Gets or sets the maximum tether slack length allowed, in centimeters.
        /// </summary>
        [Description("The maximum tether slack length allowed, in centimeters.")]
        public double TetherMaxSlackLength { get; set; }

        /// <summary>
        /// Gets or sets the length of the linear drive rail, in centimeters.
        /// </summary>
        [Description("The length of the linear drive rail, in centimeters.")]
        public double LinearRailLength { get; set; }

        /// <summary>
        /// Calculates the optimal horizontal position of the linear drive for each position in an
        /// observable sequence.
        /// </summary>
        /// <param name="source">The sequence of positions on the arena floor, in pixels.</param>
        /// <returns>
        /// A sequence of optimal linear drive positions, where zero corresponds to the tether fully
        /// extended and one to fully retracted. If the arena radius in pixels is zero, the sequence
        /// emits <see cref="double.NaN"/>.
        /// </returns>
        public IObservable<double> Process(IObservable<Point2f> source)
        {
            return source.Select(centroid =>
            {
                if (ArenaRadiusPixels == 0) return double.NaN;

                var center = ArenaCenter;
                var tetherGuideAltitude = TetherGuideAltitude;
                var tetherGuideHeight = TetherGuideHeight;
                var motorPlumbLine = MotorPlumbLine;
                var pixelsToCentimeters = ArenaRadiusCentimeters / ArenaRadiusPixels;
                var centroidX = centroid.X - center.X;
                var centroidY = centroid.Y - center.Y;

                // Get motor plumb line position relative to the arena center
                var motorOffsetX = motorPlumbLine.X - center.X;
                var motorOffsetY = motorPlumbLine.Y - center.Y;

                // Compute radial distance from the motor's plumb line
                var radialDistance = Math.Sqrt((centroidX - motorOffsetX) * (centroidX - motorOffsetX) + (centroidY - motorOffsetY) * (centroidY - motorOffsetY)) * pixelsToCentimeters;
                var distanceToTetherGuide = Math.Sqrt(radialDistance * radialDistance + tetherGuideAltitude * tetherGuideAltitude);

                // Slack adjustment and motor position
                var tetherGuideSlack = distanceToTetherGuide - tetherGuideAltitude;
                var remainingSlack = TetherMaxSlackLength - tetherGuideSlack;

                if (remainingSlack <= tetherGuideHeight) return 0.0;

                var linearMotorPosition = Math.Sqrt(remainingSlack * remainingSlack - tetherGuideHeight * tetherGuideHeight);
                return linearMotorPosition / LinearRailLength;
            });
        }

        /// <summary>
        /// Calculates the optimal horizontal position of the linear drive from the centroid of
        /// each connected component in an observable sequence.
        /// </summary>
        /// <param name="source">The sequence of connected components on the arena floor.</param>
        /// <returns>
        /// A sequence of optimal linear drive positions, where zero corresponds to the tether fully
        /// extended and one to fully retracted.
        /// </returns>
        public IObservable<double> Process(IObservable<ConnectedComponent> source)
        {
            return Process(source.Select(value => value.Centroid));
        }

        /// <summary>
        /// Calculates the optimal horizontal position of the linear drive from the centroid of
        /// the single connected component in each collection of an observable sequence.
        /// </summary>
        /// <param name="source">The sequence of connected component collections on the arena floor.</param>
        /// <returns>
        /// A sequence of optimal linear drive positions, where zero corresponds to the tether fully
        /// extended and one to fully retracted. If a collection does not contain exactly one
        /// connected component, the sequence emits <see cref="double.NaN"/>.
        /// </returns>
        public IObservable<double> Process(IObservable<ConnectedComponentCollection> source)
        {
            return Process(source.Select(value =>
                value.Count == 1 ? value[0].Centroid : new Point2f(float.NaN, float.NaN)));
        }
    }
}
