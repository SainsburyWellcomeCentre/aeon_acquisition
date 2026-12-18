using System.ComponentModel;
using Aeon.Acquisition;
using Bonsai;

namespace Aeon.Environment
{
    /// <summary>
    /// Represents an operator that provides a labeled button control generating a sequence of
    /// events for each button click.
    /// </summary>
    [TypeVisualizer(typeof(ButtonSourceVisualizer))]
    [Description("Provides a labeled button control generating a sequence of events for each button click.")]
    public class ButtonSource : MetadataSource<string>
    {
        /// <summary>
        /// Gets or sets the text associated with this button.
        /// </summary>
        [Description("Specifies the text associated with this button.")]
        public string Text { get; set; }
    }
}
