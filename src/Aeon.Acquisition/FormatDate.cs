using Bonsai;
using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;

namespace Aeon.Acquisition
{
    /// <summary>
    /// Represents an operator that formats a date time into a string with no illegal path
    /// characters.
    /// </summary>
    [Obsolete]
    [Combinator]
    [Description("Formats a date time into a string with no illegal path characters.")]
    [WorkflowElementCategory(ElementCategory.Transform)]
    public class FormatDate
    {
        /// <summary>
        /// Formats each date time in the <paramref name="source"/> sequence into a string with no
        /// illegal path characters.
        /// </summary>
        /// <param name="source">The sequence of date time values to format.</param>
        /// <returns>
        /// A sequence of strings that represent each date time value with no illegal path
        /// characters.
        /// </returns>
        public IObservable<string> Process(IObservable<DateTime> source)
        {
            return source.Select(value =>
            {
                var result = value.ToString("o").Replace(':', '-');
                return result.Substring(0, result.IndexOf('.'));
            });
        }
    }
}
