using System;
using System.Reactive;
using System.Windows.Forms;

namespace Aeon.Environment
{
    /// <summary>
    /// Represents a control with a button for taring a weight scale.
    /// </summary>
    public partial class TareWeightControl : UserControl
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TareWeightControl"/> class with the
        /// specified tare operator.
        /// </summary>
        /// <param name="source">
        /// The operator that emits a tare command for each click of the button.
        /// </param>
        public TareWeightControl(TareWeight source)
        {
            Source = source ?? throw new ArgumentNullException(nameof(source));
            InitializeComponent();
        }

        /// <summary>
        /// Gets the operator that emits a tare command for each click of the button.
        /// </summary>
        public TareWeight Source { get; }

        private void tareButton_Click(object sender, EventArgs e)
        {
            Source.OnNext(Unit.Default);
        }
    }
}
