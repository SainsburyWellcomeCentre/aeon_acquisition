using System;
using System.Windows.Forms;
using Aeon.Acquisition;

namespace Aeon.Environment
{
    /// <summary>
    /// Represents a control for entering manual annotations and alerts about the experiment.
    /// </summary>
    public partial class AnnotationControl : UserControl
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AnnotationControl"/> class with the
        /// specified annotation source.
        /// </summary>
        /// <param name="source">
        /// The operator that emits the annotations entered in the control.
        /// </param>
        public AnnotationControl(AnnotationSource source)
        {
            Source = source ?? throw new ArgumentNullException(nameof(source));
            InitializeComponent();
        }

        /// <summary>
        /// Gets the operator that emits the annotations entered in the control.
        /// </summary>
        public AnnotationSource Source { get; }

        private void OnAnnotation(PriorityLevel priority)
        {
            if (string.IsNullOrEmpty(annotationsTextBox.Text))
            {
                return;
            }

            var message = annotationsTextBox.Text
                .Replace(',', '\t')
                .Replace(System.Environment.NewLine, "\t");
            var metadata = new LogMessage(priority, message);
            annotationsTextBox.Text = string.Empty;
            Source.OnNext(metadata);
        }

        private void annotationButton_Click(object sender, EventArgs e)
        {
            OnAnnotation(PriorityLevel.Notification);
        }

        private void alertButton_Click(object sender, EventArgs e)
        {
            OnAnnotation(PriorityLevel.Alert);
        }

        private void annotationBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Enter)
            {
                OnAnnotation(PriorityLevel.Notification);
                e.SuppressKeyPress = true;
            }
        }
    }
}
