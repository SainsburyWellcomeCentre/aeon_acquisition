using Bonsai;
using System.ComponentModel;
using System.Reactive;
using Aeon.Acquisition;

namespace Aeon.Environment
{
    /// <summary>
    /// Represents an operator that generates a sequence of commands to tare a weight scale.
    /// </summary>
    [TypeVisualizer(typeof(TareWeightVisualizer))]
    [Description("Generates a sequence of commands to tare a weight scale.")]
    public class TareWeight : MetadataSource<Unit>
    {
    }
}
