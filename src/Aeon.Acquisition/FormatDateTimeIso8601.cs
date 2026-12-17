using Bonsai;
using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;

namespace Aeon.Acquisition
{
    /// <summary>
    /// Represents an operator that formats a date time into an ISO 8601 string with no illegal
    /// path characters.
    /// </summary>
    [Combinator]
    [Description("Formats a date time into an ISO 8601 string with no illegal path characters.")]
    [WorkflowElementCategory(ElementCategory.Transform)]
    public class FormatDateTimeIso8601
    {
        internal static string Format(DateTime value)
        {
            return value.ToString("yyyy-MM-ddTHHmmss.FFFFFFFK").Replace(":", string.Empty);
        }

        /// <summary>
        /// Formats each date time in the <paramref name="source"/> sequence into an ISO 8601
        /// string with no illegal path characters.
        /// </summary>
        /// <param name="source">The sequence of date time values to format.</param>
        /// <returns>
        /// A sequence of ISO 8601 strings with no illegal path characters.
        /// </returns>
        public IObservable<string> Process(IObservable<DateTime> source)
        {
            return source.Select(Format);
        }

        /// <summary>
        /// Formats each date time offset in the <paramref name="source"/> sequence into an
        /// ISO 8601 string with no illegal path characters.
        /// </summary>
        /// <param name="source">The sequence of date time offset values to format.</param>
        /// <returns>
        /// A sequence of ISO 8601 strings with no illegal path characters.
        /// </returns>
        public IObservable<string> Process(IObservable<DateTimeOffset> source)
        {
            return source.Select(value => value.ToString("yyyy-MM-ddTHHmmss.FFFFFFFzzz").Replace(":", string.Empty));
        }
    }
}
