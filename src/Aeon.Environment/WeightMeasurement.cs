namespace Aeon.Environment
{
    /// <summary>
    /// Represents a timestamped weight measurement with an associated confidence.
    /// </summary>
    public struct WeightMeasurement
    {
        /// <summary>
        /// Gets or sets the timestamp of the measurement, in seconds.
        /// </summary>
        public double Timestamp;

        /// <summary>
        /// Gets or sets the measured weight.
        /// </summary>
        public float Value;

        /// <summary>
        /// Gets or sets the confidence of the measurement.
        /// </summary>
        public float Confidence;

        /// <summary>
        /// Initializes a new instance of the <see cref="WeightMeasurement"/> structure with the
        /// specified timestamp, weight, and confidence.
        /// </summary>
        /// <param name="timestamp">The timestamp of the measurement, in seconds.</param>
        /// <param name="value">The measured weight.</param>
        /// <param name="confidence">The confidence of the measurement.</param>
        public WeightMeasurement(double timestamp, float value, float confidence)
        {
            Timestamp = timestamp;
            Value = value;
            Confidence = confidence;
        }

        /// <inheritdoc/>
        public override string ToString()
        {
            return $"{nameof(WeightMeasurement)}(Seconds: {Timestamp}, Value: {Value}, Confidence: {Confidence})";
        }
    }
}
