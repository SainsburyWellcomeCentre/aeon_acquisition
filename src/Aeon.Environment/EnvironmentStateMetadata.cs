namespace Aeon.Environment
{
    /// <summary>
    /// Represents a change in the state of an environment.
    /// </summary>
    public class EnvironmentStateMetadata
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EnvironmentStateMetadata"/> class with
        /// the specified environment name and state.
        /// </summary>
        /// <param name="name">The name of the environment.</param>
        /// <param name="state">The new state of the environment.</param>
        public EnvironmentStateMetadata(string name, EnvironmentStateType state)
        {
            Name = name;
            Type = state;
        }

        /// <summary>
        /// Gets the name of the environment.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets the new state of the environment.
        /// </summary>
        public EnvironmentStateType Type { get; }

        /// <inheritdoc/>
        public override string ToString()
        {
            return $"EnvironmentState({Type})";
        }
    }

    /// <summary>
    /// Specifies the operating state of an environment.
    /// </summary>
    public enum EnvironmentStateType
    {
        /// <summary>
        /// The environment is under maintenance.
        /// </summary>
        Maintenance,

        /// <summary>
        /// The environment is running an experiment.
        /// </summary>
        Experiment
    }
}
