using Bonsai.Design;
using Bonsai.Expressions;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Aeon.Foraging
{
    /// <summary>
    /// Provides a type visualizer for sending event commands to a dispenser and displaying its
    /// estimated number of units.
    /// </summary>
    public class DispenserEventVisualizer : DialogTypeVisualizer
    {
        DispenserEventControl control;
        IDisposable stateSubscription;

        /// <inheritdoc/>
        public override void Load(IServiceProvider provider)
        {
            var context = (ITypeVisualizerContext)provider.GetService(typeof(ITypeVisualizerContext));
            var visualizerElement = ExpressionBuilder.GetVisualizerElement(context.Source);
            var source = (DispenserController)ExpressionBuilder.GetWorkflowElement(visualizerElement.Builder);

            control = new DispenserEventControl(source);
            control.Dock = DockStyle.Fill;
            control.HandleDestroyed += delegate { stateSubscription?.Dispose(); };
            control.HandleCreated += delegate
            {
                stateSubscription = source.State.ObserveOn(control).Subscribe(state =>
                {
                    if (state != null)
                    {
                        control.Value = state.Count;
                    }
                });
            };

            var visualizerService = (IDialogTypeVisualizerService)provider.GetService(typeof(IDialogTypeVisualizerService));
            if (visualizerService != null)
            {
                using var graphics = Graphics.FromHwnd(IntPtr.Zero);
                control.Scale(new SizeF(
                    graphics.DpiX / control.DeviceDpi,
                    graphics.DpiY / control.DeviceDpi));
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
