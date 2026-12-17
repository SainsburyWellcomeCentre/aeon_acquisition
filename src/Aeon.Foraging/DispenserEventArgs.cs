namespace Aeon.Foraging
{
    /// <summary>
    /// Represents a dispenser event command.
    /// </summary>
    public class DispenserEventArgs
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DispenserEventArgs"/> class.
        /// </summary>
        /// <param name="value">
        /// The number of dispenser units associated with the event command.
        /// </param>
        /// <param name="eventType">The type of the dispenser event command.</param>
        public DispenserEventArgs(int value, DispenserEventType eventType)
        {
            Value = value;
            EventType = eventType;
        }

        /// <summary>
        /// Gets the number of dispenser units associated with the event command.
        /// </summary>
        public int Value { get; }

        /// <summary>
        /// Gets the type of the dispenser event command.
        /// </summary>
        public DispenserEventType EventType { get; }

        /// <inheritdoc/>
        public override string ToString()
        {
            return $"DispenserEvent({EventType}, Value:{Value})";
        }
    }

    /// <summary>
    /// Specifies the type of a dispenser event command.
    /// </summary>
    public enum DispenserEventType
    {
        /// <summary>
        /// Subtracts the specified number of units from the dispenser count.
        /// </summary>
        Discount,

        /// <summary>
        /// Adds the specified number of units to the dispenser count.
        /// </summary>
        Refill,

        /// <summary>
        /// Sets the dispenser count to the specified number of units.
        /// </summary>
        Reset
    }
}
