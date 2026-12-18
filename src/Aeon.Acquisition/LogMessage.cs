namespace Aeon.Acquisition
{
    /// <summary>
    /// Represents a prioritized message for the event log.
    /// </summary>
    public class LogMessage
    {
        /// <summary>
        /// Represents the default type or category of a log message.
        /// </summary>
        public const string DefaultType = "Annotation";

        /// <summary>
        /// Initializes a new instance of the <see cref="LogMessage"/> class with the specified
        /// priority level and message text, and the default type.
        /// </summary>
        /// <param name="priority">The priority level of the log message.</param>
        /// <param name="message">The log message text.</param>
        public LogMessage(PriorityLevel priority, string message)
            : this(priority, DefaultType, message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LogMessage"/> class with the specified
        /// priority level, type, and message text.
        /// </summary>
        /// <param name="priority">The priority level of the log message.</param>
        /// <param name="type">The type or category of the log message.</param>
        /// <param name="message">The log message text.</param>
        public LogMessage(PriorityLevel priority, string type, string message)
        {
            Priority = priority;
            Type = type;
            Message = message;
        }

        /// <summary>
        /// Gets the priority level of the log message.
        /// </summary>
        public PriorityLevel Priority { get; }

        /// <summary>
        /// Gets the type or category of the log message.
        /// </summary>
        public string Type { get; }

        /// <summary>
        /// Gets the log message text.
        /// </summary>
        public string Message { get; }

        /// <inheritdoc/>
        public override string ToString()
        {
            return $"Log({Priority}:{Type}, Message:{Message})";
        }
    }

    /// <summary>
    /// Specifies the priority level of a log message.
    /// </summary>
    public enum PriorityLevel
    {
        /// <summary>
        /// The log message is a routine notification.
        /// </summary>
        Notification,

        /// <summary>
        /// The log message is an alert that requires attention.
        /// </summary>
        Alert
    }
}
