using Bonsai;
using System;
using System.ComponentModel;
using System.Reactive.Linq;
using Aeon.Acquisition;

namespace Aeon.Environment
{
    /// <summary>
    /// Represents an operator that generates a sequence indicating changes in environment
    /// state.
    /// </summary>
    [TypeVisualizer(typeof(EnvironmentStateVisualizer))]
    [Description("Generates a sequence indicating changes in environment state.")]
    public class EnvironmentState : MetadataSource<EnvironmentStateMetadata>, INamedElement
    {
        /// <summary>
        /// Gets or sets the name of the environment.
        /// </summary>
        [Description("The name of the environment.")]
        public string Name { get; set; }

        string INamedElement.Name => $"{Name.AsNullIfEmpty() ?? "Environment"}State";

        internal EnvironmentStateRecovery State { get; set; }

        /// <summary>
        /// Generates a sequence indicating changes in environment state, starting with the
        /// last saved state of the environment.
        /// </summary>
        /// <returns>
        /// A sequence of <see cref="EnvironmentStateMetadata"/> objects describing each change
        /// in environment state.
        /// </returns>
        /// <remarks>
        /// The state is saved under the environment name on every change, and restored when an
        /// observer subscribes to the sequence.
        /// </remarks>
        public override IObservable<EnvironmentStateMetadata> Process()
        {
            var changes = base.Process();
            return Observable.Defer(() =>
            {
                State = StateRecovery<EnvironmentStateRecovery>.Deserialize(Name);
                var initialState = new EnvironmentStateMetadata(Name, State.Type);
                return changes.StartWith(initialState).Do(change =>
                {
                    State.Type = change.Type;
                    StateRecovery<EnvironmentStateRecovery>.Serialize(Name, State);
                });
            });
        }
    }

    /// <summary>
    /// Represents the saved state of an environment.
    /// </summary>
    public class EnvironmentStateRecovery
    {
        /// <summary>
        /// Gets or sets the saved state of the environment.
        /// </summary>
        public EnvironmentStateType Type { get; set; }
    }
}
