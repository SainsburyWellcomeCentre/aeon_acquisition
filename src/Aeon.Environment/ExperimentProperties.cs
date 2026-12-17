using Bonsai;
using Bonsai.Expressions;
using System.ComponentModel;

namespace Aeon.Environment
{
    /// <summary>
    /// Represents a builder that provides a configurable visualizer for global workflow
    /// properties.
    /// </summary>
    [TypeVisualizer(typeof(ExternalizedPropertiesVisualizer))]
    [Description("Provides a configurable visualizer for global workflow properties.")]
    public class ExperimentProperties : UnitBuilder
    {
        /// <summary>
        /// Gets or sets a value specifying whether the help text box is visible.
        /// </summary>
        [Description("Specifies whether the help text box is visible.")]
        public bool HelpVisible { get; set; } = true;

        /// <summary>
        /// Gets or sets a value specifying whether the toolbar is visible.
        /// </summary>
        [Description("Specifies whether the toolbar is visible.")]
        public bool ToolbarVisible { get; set; } = true;
    }
}
