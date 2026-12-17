using Bonsai;
using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;

namespace Aeon.Acquisition
{
    /// <summary>
    /// Represents an operator that raises an exception when the source sequence produces a value.
    /// </summary>
    [Combinator]
    [Description("Raises an exception when the source sequence produces a value.")]
    [WorkflowElementCategory(ElementCategory.Combinator)]
    public class ThrowException
    {
        /// <summary>
        /// Gets or sets the error message describing the exception.
        /// </summary>
        [Description("The error message describing the exception.")]
        public string Message { get; set; }

        /// <summary>
        /// Raises an exception when the <paramref name="source"/> sequence emits a notification.
        /// </summary>
        /// <typeparam name="TSource">
        /// The type of the elements in the <paramref name="source"/> sequence.
        /// </typeparam>
        /// <param name="source">The sequence used to raise the exception.</param>
        /// <returns>
        /// A sequence with no elements that terminates exceptionally with an
        /// <see cref="InvalidOperationException"/> when the <paramref name="source"/> sequence
        /// emits its first notification.
        /// </returns>
        public IObservable<TSource> Process<TSource>(IObservable<TSource> source)
        {
            return source.SelectMany(value => Observable.Throw<TSource>(new InvalidOperationException(Message)));
        }
    }
}