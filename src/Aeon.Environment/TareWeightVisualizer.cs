using Bonsai.Design;
using Bonsai.Expressions;
using System;
using System.Windows.Forms;

namespace Aeon.Environment
{
    /// <summary>
    /// Provides a type visualizer that displays a button for taring a weight scale.
    /// </summary>
    public class TareWeightVisualizer : DialogTypeVisualizer
    {
        TareWeightControl control;

        /// <inheritdoc/>
        public override void Load(IServiceProvider provider)
        {
            var context = (ITypeVisualizerContext)provider.GetService(typeof(ITypeVisualizerContext));
            var visualizerElement = ExpressionBuilder.GetVisualizerElement(context.Source);
            var source = (TareWeight)ExpressionBuilder.GetWorkflowElement(visualizerElement.Builder);

            control = new TareWeightControl(source);
            control.Dock = DockStyle.Fill;

            var visualizerService = (IDialogTypeVisualizerService)provider.GetService(typeof(IDialogTypeVisualizerService));
            if (visualizerService != null)
            {
                visualizerService.AddControl(control);
            }
        }

        /// <inheritdoc/>
        public override void Show(object value)
        {
        }

        /// <inheritdoc/>
        public override void Unload()
        {
            if (control != null)
            {
                control.Dispose();
                control = null;
            }
        }
    }
}
