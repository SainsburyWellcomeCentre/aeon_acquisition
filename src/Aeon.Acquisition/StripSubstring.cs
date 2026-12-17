using Bonsai;
using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;

namespace Aeon.Acquisition
{
    /// <summary>
    /// Represents an operator that selects the substring preceding the first occurrence of the
    /// specified separator.
    /// </summary>
    [Combinator]
    [Description("Selects the substring preceding the first occurrence of the specified separator.")]
    [WorkflowElementCategory(ElementCategory.Transform)]
    public class StripSubstring
    {
        /// <summary>
        /// Gets or sets the separator that marks the end of the selected substring.
        /// </summary>
        [Description("The separator that marks the end of the selected substring.")]
        public string Separator { get; set; }

        /// <summary>
        /// Selects the substring preceding the first occurrence of the separator in each string
        /// of the <paramref name="source"/> sequence.
        /// </summary>
        /// <param name="source">The sequence of strings to process.</param>
        /// <returns>A sequence of the selected substrings.</returns>
        public IObservable<string> Process(IObservable<string> source)
        {
            return source.Select(value =>
            {
                var parts = value.Split(new[] { Separator }, StringSplitOptions.RemoveEmptyEntries);
                return parts.Length > 0 ? parts[0] : value;
            });
        }
    }
}