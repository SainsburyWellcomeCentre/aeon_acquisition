using System;
using System.Windows.Forms;

namespace Aeon.Foraging
{
    /// <summary>
    /// Represents a control for sending event commands to a dispenser and displaying its
    /// estimated number of units.
    /// </summary>
    public partial class DispenserEventControl : UserControl
    {
        int currentValue;

        /// <summary>
        /// Initializes a new instance of the <see cref="DispenserEventControl"/> class.
        /// </summary>
        /// <param name="source">
        /// The <see cref="DispenserController"/> operator receiving the event commands sent
        /// by the control.
        /// </param>
        public DispenserEventControl(DispenserController source)
        {
            Source = source ?? throw new ArgumentNullException(nameof(source));
            InitializeComponent();

            var dispenserName = Source.Name;
            if (!string.IsNullOrEmpty(dispenserName))
            {
                dispenserGroupBox.Text = $"{dispenserName}";
            }
        }

        /// <summary>
        /// Gets the <see cref="DispenserController"/> operator receiving the event commands
        /// sent by the control.
        /// </summary>
        public DispenserController Source { get; }

        /// <summary>
        /// Gets or sets the estimated number of units in the dispenser displayed by the control.
        /// </summary>
        public int Value
        {
            get { return currentValue; }
            set
            {
                currentValue = value;
                currentValueLabel.Text = currentValue.ToString();
            }
        }

        private void deliverButton_Click(object sender, EventArgs e)
        {
            OnDispenserEvent(1m, DispenserEventType.Discount);
        }

        private void refillButton_Click(object sender, EventArgs e)
        {
            OnDispenserEvent(refillUpDown.Value, DispenserEventType.Refill);
        }

        private void resetButton_Click(object sender, EventArgs e)
        {
            OnDispenserEvent(refillUpDown.Value, DispenserEventType.Reset);
        }

        private void OnDispenserEvent(decimal value, DispenserEventType eventType)
        {
            if (value != 0)
            {
                var metadata = new DispenserEventArgs((int)value, eventType);
                Source.OnNext(metadata);
                refillUpDown.Value = 0;
            }
        }
    }
}
