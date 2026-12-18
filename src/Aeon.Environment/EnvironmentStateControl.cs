using System;
using System.Windows.Forms;

namespace Aeon.Environment
{
    /// <summary>
    /// Represents a control for displaying and changing the state of an environment.
    /// </summary>
    public partial class EnvironmentStateControl : UserControl
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EnvironmentStateControl"/> class with
        /// the specified environment state operator.
        /// </summary>
        /// <param name="source">
        /// The operator that emits the changes in environment state made in the control.
        /// </param>
        public EnvironmentStateControl(EnvironmentState source)
        {
            Source = source ?? throw new ArgumentNullException(nameof(source));
            InitializeComponent();
        }

        /// <summary>
        /// Gets the operator that emits the changes in environment state made in the control.
        /// </summary>
        public EnvironmentState Source { get; }

        /// <summary>
        /// Gets or sets the environment state displayed by the control.
        /// </summary>
        /// <remarks>
        /// Setting this property to a different state sends the change to the observers of
        /// <see cref="Source"/>.
        /// </remarks>
        public EnvironmentStateType State
        {
            get
            {
                return maintenanceButton.Checked
                    ? EnvironmentStateType.Maintenance
                    : EnvironmentStateType.Experiment;
            }
            set
            {
                maintenanceButton.Checked = value == EnvironmentStateType.Maintenance;
                maintenanceButton.Text = $"{(maintenanceButton.Checked ? "Stop" : "Start")} Maintenance";
            }
        }

        private void maintenanceButton_CheckedChanged(object sender, EventArgs e)
        {
            Source.OnNext(new EnvironmentStateMetadata(Source.Name, State));
        }
    }
}
