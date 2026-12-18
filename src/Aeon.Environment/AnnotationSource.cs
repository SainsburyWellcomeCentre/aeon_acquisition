using Bonsai;
using System.ComponentModel;
using Aeon.Acquisition;

namespace Aeon.Environment
{
    /// <summary>
    /// Represents an operator that generates a sequence of manual annotations or alerts about
    /// the experiment.
    /// </summary>
    [TypeVisualizer(typeof(AnnotationSourceVisualizer))]
    [Description("Generates a sequence of manual annotations or alerts about the experiment.")]
    public class AnnotationSource : MetadataSource<LogMessage>
    {
    }
}
