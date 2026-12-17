using Bonsai;
using Bonsai.Harp;
using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;

namespace Aeon.Acquisition
{
    /// <summary>
    /// Represents an operator that generates a sequence of prioritised messages for the event log.
    /// </summary>
    [Description("Generates a sequence of prioritised messages for the event log.")]
    public class CreateLogMessage : Source<LogMessage>
    {
        /// <summary>
        /// Gets or sets the priority level of the log message.
        /// </summary>
        [Description("The priority level of the log message.")]
        public PriorityLevel Priority { get; set; }

        /// <summary>
        /// Gets or sets the type or category of the log message.
        /// </summary>
        [Description("The type or category of the log message.")]
        public string Type { get; set; } = LogMessage.DefaultType;

        /// <summary>
        /// Gets or sets the log message text.
        /// </summary>
        [Description("The log message text.")]
        public string Message { get; set; }

        /// <summary>
        /// Generates a single log message.
        /// </summary>
        /// <returns>
        /// A sequence containing a single <see cref="LogMessage"/> object with the specified
        /// priority level, type, and message text.
        /// </returns>
        public override IObservable<LogMessage> Generate()
        {
            return Observable.Defer(() =>
            {
                var eventLog = new LogMessage(Priority, Type, Message);
                return Observable.Return(eventLog);
            });
        }

        /// <summary>
        /// Generates a log message each time the <paramref name="source"/> sequence emits a
        /// notification.
        /// </summary>
        /// <typeparam name="TSource">
        /// The type of the elements in the <paramref name="source"/> sequence.
        /// </typeparam>
        /// <param name="source">The sequence of notifications used to generate log messages.</param>
        /// <returns>
        /// A sequence of <see cref="LogMessage"/> objects with the specified priority level, type,
        /// and message text.
        /// </returns>
        public IObservable<LogMessage> Generate<TSource>(IObservable<TSource> source)
        {
            return source.Select(_ => new LogMessage(Priority, Type, Message));
        }

        /// <summary>
        /// Generates a log message with the timestamp of each element in the
        /// <paramref name="source"/> sequence.
        /// </summary>
        /// <typeparam name="TSource">
        /// The type of the value of each timestamped element in the <paramref name="source"/>
        /// sequence.
        /// </typeparam>
        /// <param name="source">
        /// The sequence of timestamped values used to generate log messages.
        /// </param>
        /// <returns>
        /// A sequence of timestamped <see cref="LogMessage"/> objects with the specified priority
        /// level, type, and message text.
        /// </returns>
        public IObservable<Timestamped<LogMessage>> Generate<TSource>(IObservable<Timestamped<TSource>> source)
        {
            return source.Select(value => Timestamped.Create(
                new LogMessage(Priority, Type, Message),
                value.Seconds));
        }

        /// <summary>
        /// Generates a log message with the timestamp of each Harp message in the
        /// <paramref name="source"/> sequence.
        /// </summary>
        /// <param name="source">The sequence of Harp messages used to generate log messages.</param>
        /// <returns>
        /// A sequence of timestamped <see cref="LogMessage"/> objects with the specified priority
        /// level, type, and message text.
        /// </returns>
        public IObservable<Timestamped<LogMessage>> Generate(IObservable<HarpMessage> source)
        {
            return source.Select(value => Timestamped.Create(
                new LogMessage(Priority, Type, Message),
                value.GetTimestamp()));
        }
    }
}
