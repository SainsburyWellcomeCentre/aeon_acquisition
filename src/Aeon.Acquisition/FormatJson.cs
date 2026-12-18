using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;
using Bonsai;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Aeon.Acquisition
{
    /// <summary>
    /// Represents an operator that formats a sequence of values into a sequence of JSON strings.
    /// </summary>
    [Combinator]
    [Description("Formats a sequence of values into a sequence of JSON strings.")]
    [WorkflowElementCategory(ElementCategory.Transform)]
    public class FormatJson
    {
        static readonly JsonSerializerSettings DefaultSettings = new()
        {
            ContractResolver = new DefaultContractResolver
            {
                NamingStrategy = new CamelCaseNamingStrategy()
            }
        };

        /// <summary>
        /// Formats each element of the <paramref name="source"/> sequence into a JSON string with
        /// camel case property names.
        /// </summary>
        /// <typeparam name="TSource">
        /// The type of the elements in the <paramref name="source"/> sequence.
        /// </typeparam>
        /// <param name="source">The sequence of values to format.</param>
        /// <returns>A sequence of JSON strings that represent each value.</returns>
        public IObservable<string> Process<TSource>(IObservable<TSource> source)
        {
            return source.Select(value => JsonConvert.SerializeObject(value, DefaultSettings));
        }
    }
}
