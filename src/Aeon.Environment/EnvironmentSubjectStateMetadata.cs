namespace Aeon.Environment
{
    /// <summary>
    /// Represents an event about a subject entering, leaving, or remaining in an environment.
    /// </summary>
    public class EnvironmentSubjectStateMetadata
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EnvironmentSubjectStateMetadata"/>
        /// class with the specified subject entry and change type.
        /// </summary>
        /// <param name="entry">The state of the subject at the time of the change.</param>
        /// <param name="entryType">The type of change in the state of the subject.</param>
        public EnvironmentSubjectStateMetadata(EnvironmentSubjectStateEntry entry, EnvironmentSubjectChangeType entryType)
        {
            Id = entry.Id;
            Type = entryType;
            ReferenceWeight = entry.ReferenceWeight;
            Weight = entry.Weight;
        }

        /// <summary>
        /// Gets the unique identifier of the subject.
        /// </summary>
        public string Id { get; }

        /// <summary>
        /// Gets the type of change in the state of the subject.
        /// </summary>
        public EnvironmentSubjectChangeType Type { get; }

        /// <summary>
        /// Gets the reference weight of the subject.
        /// </summary>
        public float ReferenceWeight { get; }

        /// <summary>
        /// Gets the weight of the subject at the time of the change.
        /// </summary>
        public float Weight { get; }

        /// <inheritdoc/>
        public override string ToString()
        {
            return $"EnvironmentSubject({Id}, {Type}, {Weight})";
        }
    }

    /// <summary>
    /// Specifies the type of change in the state of a subject in an environment.
    /// </summary>
    public enum EnvironmentSubjectChangeType
    {
        /// <summary>
        /// The subject enters the environment.
        /// </summary>
        Enter,

        /// <summary>
        /// The subject leaves the environment.
        /// </summary>
        Exit,

        /// <summary>
        /// The subject remains in the environment from the saved state of a previous run.
        /// </summary>
        Remain
    }
}
