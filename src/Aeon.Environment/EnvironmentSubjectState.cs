using Bonsai;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;
using System.Xml.Serialization;
using Aeon.Acquisition;

namespace Aeon.Environment
{
    /// <summary>
    /// Represents an operator that generates a sequence of events about subjects entering or
    /// leaving an environment.
    /// </summary>
    [TypeVisualizer(typeof(EnvironmentSubjectStateVisualizer))]
    [Description("Generates a sequence of events about subjects entering or leaving an environment.")]
    public class EnvironmentSubjectState : MetadataSource<EnvironmentSubjectStateMetadata>, INamedElement
    {
        /// <summary>
        /// Gets or sets the name of the environment.
        /// </summary>
        [Description("The name of the environment.")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the path to the subject database.
        /// </summary>
        /// <remarks>
        /// If no file exists at the specified path, the value is used as a MySQL connection
        /// string.
        /// </remarks>
        [Description("The path to the subject database.")]
        [Editor(DesignTypes.OpenFileNameEditor, DesignTypes.UITypeEditor)]
        [FileNameFilter("CSV (Comma delimited)|*.csv|All Files|*.*")]
        public string DatabasePath { get; set; }

        /// <summary>
        /// Gets or sets the current state of the environment.
        /// </summary>
        /// <remarks>
        /// If this property is not <see langword="null"/>, the list of active subjects can be
        /// edited only when the environment is in maintenance state.
        /// </remarks>
        [Description("The current state of the environment.")]
        public EnvironmentStateType? EnvironmentState { get; set; }

        /// <summary>
        /// Gets a value indicating whether the <see cref="EnvironmentState"/> property should
        /// be serialized.
        /// </summary>
        /// <returns>
        /// <see langword="true"/> if the <see cref="EnvironmentState"/> property has a value;
        /// otherwise, <see langword="false"/>.
        /// </returns>
        public bool ShouldSerializeEnvironmentState() => EnvironmentState.HasValue;

        string INamedElement.Name => $"{Name.AsNullIfEmpty() ?? "Environment"}SubjectState";

        internal SubjectStateRecovery State { get; set; }

        /// <summary>
        /// Generates a sequence of events about subjects entering or leaving the environment,
        /// starting with one event for each active subject in the last saved state.
        /// </summary>
        /// <returns>
        /// A sequence of <see cref="EnvironmentSubjectStateMetadata"/> objects describing each
        /// change in the list of active subjects.
        /// </returns>
        /// <remarks>
        /// The list of active subjects is saved under the environment name on every event, and
        /// restored when an observer subscribes to the sequence. Each restored subject is
        /// emitted first with the <see cref="EnvironmentSubjectChangeType.Remain"/> change
        /// type.
        /// </remarks>
        public override IObservable<EnvironmentSubjectStateMetadata> Process()
        {
            var changes = base.Process();
            return Observable.Defer(() =>
            {
                State = StateRecovery<SubjectStateRecovery>.Deserialize(Name);
                var initialState = State.ActiveSubjects
                    .Select(subject => new EnvironmentSubjectStateMetadata(subject, EnvironmentSubjectChangeType.Remain))
                    .ToArray();
                return changes.StartWith(initialState).Do(change =>
                {
                    switch (change.Type)
                    {
                        case EnvironmentSubjectChangeType.Enter:
                            State.ActiveSubjects.Add(new EnvironmentSubjectStateEntry
                            {
                                Id = change.Id,
                                Weight = change.Weight,
                                ReferenceWeight = change.ReferenceWeight
                            });
                            break;
                        case EnvironmentSubjectChangeType.Exit:
                            State.ActiveSubjects.Remove(change.Id);
                            break;
                        default:
                            // A recovered subject does not change the state, but the file
                            // must be written again so the next restart can read it.
                            break;
                    }
                    StateRecovery<SubjectStateRecovery>.Serialize(Name, State);
                });
            });
        }
    }

    /// <summary>
    /// Represents the saved list of active subjects in an environment.
    /// </summary>
    public class SubjectStateRecovery
    {
        readonly ActiveSubjectCollection activeSubjects = new ActiveSubjectCollection();

        /// <summary>
        /// Gets the collection of subjects currently in the environment.
        /// </summary>
        [XmlArrayItem("SubjectStateEntry")]
        public ActiveSubjectCollection ActiveSubjects
        {
            get { return activeSubjects; }
        }
    }
    /// <summary>
    /// Represents a collection of subject state entries keyed by subject identifier.
    /// </summary>
    public class ActiveSubjectCollection : KeyedCollection<string, EnvironmentSubjectStateEntry>
    {
        /// <inheritdoc/>
        protected override string GetKeyForItem(EnvironmentSubjectStateEntry item)
        {
            return item.Id;
        }
    }
}
