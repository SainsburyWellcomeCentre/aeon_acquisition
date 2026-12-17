using System;
using System.ComponentModel;
using Bonsai;

namespace Aeon.Environment
{
    /// <summary>
    /// Represents an operator that visualizes input values as text labels of configurable
    /// size.
    /// </summary>
    [Combinator]
    [TypeVisualizer(typeof(LabelVisualizer))]
    [Description("Visualizes input values as text labels of configurable size.")]
    public class LabelControl
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LabelControl"/> class.
        /// </summary>
        public LabelControl()
        {
            FontSize = 14;
        }

        /// <summary>
        /// Gets or sets the font size of the text labels.
        /// </summary>
        [Description("The font size of the text labels.")]
        public float FontSize { get; set; }

        /// <summary>
        /// Visualizes each value in the sequence as a text label.
        /// </summary>
        /// <typeparam name="TSource">
        /// The type of the elements in the <paramref name="source"/> sequence.
        /// </typeparam>
        /// <param name="source">The sequence of values to visualize.</param>
        /// <returns>
        /// A sequence that is identical to the <paramref name="source"/> sequence.
        /// </returns>
        public IObservable<TSource> Process<TSource>(IObservable<TSource> source)
        {
            return source;
        }
    }
}
