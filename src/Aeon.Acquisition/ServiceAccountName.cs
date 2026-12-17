using Bonsai;
using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;

namespace Aeon.Acquisition
{
    /// <summary>
    /// Represents an operator that returns the service account name used to record data acquired
    /// by the local computer.
    /// </summary>
    [Description("Returns the service account name used to record data acquired by the local computer.")]
    public class ServiceAccountName : Source<string>
    {
        /// <summary>
        /// Returns the service account name.
        /// </summary>
        /// <returns>
        /// A sequence containing a single string with the service account name of the local
        /// computer.
        /// </returns>
        public override IObservable<string> Generate()
        {
            return Observable.Return(Environment.MachineName);
        }

        /// <summary>
        /// Returns the service account name each time the <paramref name="source"/> sequence
        /// emits a notification.
        /// </summary>
        /// <typeparam name="TSource">
        /// The type of the elements in the <paramref name="source"/> sequence.
        /// </typeparam>
        /// <param name="source">
        /// The sequence of notifications used to emit the service account name.
        /// </param>
        /// <returns>
        /// A sequence of strings with the service account name of the local computer.
        /// </returns>
        public IObservable<string> Generate<TSource>(IObservable<TSource> source)
        {
            return source.Select(_ => Environment.MachineName);
        }
    }
}
