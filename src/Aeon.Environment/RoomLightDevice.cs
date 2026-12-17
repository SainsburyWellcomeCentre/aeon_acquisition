using System;
using System.ComponentModel;
using System.IO.Ports;
using System.Linq;
using System.Reactive.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using Bonsai;
using Bonsai.IO.Ports;

namespace Aeon.Environment
{
    /// <summary>
    /// Represents an operator that creates and configures a connection to the room light
    /// controller over Brainboxes Ethernet to Serial.
    /// </summary>
    [Combinator]
    [Description("Creates and configures a connection to the room light controller over Brainboxes Ethernet to Serial.")]
    public class RoomLightDevice
    {
        readonly CreateSerialPort serialPort = new();

        /// <summary>
        /// Gets or sets the name of the room light controller serial port.
        /// </summary>
        [TypeConverter(typeof(SerialPortNameConverter))]
        [Description("The name of the room light controller serial port.")]
        public string PortName
        {
            get { return serialPort.PortName; }
            set { serialPort.PortName = value; }
        }

        /// <summary>
        /// Gets or sets the delay between each message sent to the room light controller
        /// serial port.
        /// </summary>
        [XmlIgnore]
        [Description("The delay between each message sent to the room light controller serial port.")]
        public TimeSpan MessageDelay { get; set; }

        /// <summary>
        /// Gets or sets an XML representation of the message delay for serialization.
        /// </summary>
        [Browsable(false)]
        [XmlElement(nameof(MessageDelay))]
        public string MessageDelayXml
        {
            get { return XmlConvert.ToString(MessageDelay); }
            set { MessageDelay = XmlConvert.ToTimeSpan(value); }
        }

        async Task SetRoomLightAsync(SerialPort serial, int channel, int value, CancellationToken cancellationToken)
        {
            if (value >= 0 && !cancellationToken.IsCancellationRequested)
            {
                serial.WriteLine($"{channel:00}{value:000}");
                serial.ReadLine();
                var delay = MessageDelay;
                if (delay > TimeSpan.Zero)
                {
                    await Observable.Timer(delay);
                }
            }
        }

        /// <summary>
        /// Sends each room light message in the sequence to the room light controller.
        /// </summary>
        /// <param name="source">The sequence of room light messages to send.</param>
        /// <returns>
        /// A sequence of room light messages, where each message is emitted after it is sent
        /// to the room light controller.
        /// </returns>
        /// <remarks>
        /// Messages with a negative value are not sent to the room light controller, but the
        /// result sequence still emits them.
        /// </remarks>
        public IObservable<RoomLightMessage> Process(IObservable<RoomLightMessage> source)
        {
            return serialPort.Generate().SelectMany(serial =>
            {
                return source.Select(message => Observable.FromAsync(async cancellationToken =>
                {
                    await SetRoomLightAsync(serial, message.Channel, message.Value, cancellationToken);
                    return message;
                }))
                .Concat();
            });
        }
    }
}
