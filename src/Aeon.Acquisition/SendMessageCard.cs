using Bonsai;
using System;
using System.ComponentModel;
using System.Net;
using System.Reactive.Linq;
using System.Threading.Tasks;

namespace Aeon.Acquisition
{
    /// <summary>
    /// Represents an operator that sends a message card to the specified incoming webhook.
    /// </summary>
    [Combinator]
    [Description("Sends a message card to the specified incoming webhook.")]
    [WorkflowElementCategory(ElementCategory.Sink)]
    public class SendMessageCard
    {
        /// <summary>
        /// Gets or sets the address of the incoming webhook to which to send the card.
        /// </summary>
        [Description("The address of the incoming webhook to which to send the card.")]
        public string Address { get; set; }

        /// <summary>
        /// Sends a message card with the text of each element in the <paramref name="source"/>
        /// sequence to the incoming webhook.
        /// </summary>
        /// <typeparam name="TSource">
        /// The type of the elements in the <paramref name="source"/> sequence.
        /// </typeparam>
        /// <param name="source">The sequence of values to send as message cards.</param>
        /// <returns>
        /// A sequence that is identical to the <paramref name="source"/> sequence but where there
        /// is an additional side effect of sending a message card for each element.
        /// </returns>
        /// <remarks>
        /// Each card is sent in the background. The sequence does not wait for the request to
        /// complete, and request errors do not terminate the sequence.
        /// </remarks>
        public IObservable<TSource> Process<TSource>(IObservable<TSource> source)
        {
            return source.Do(value => Task.Run(() =>
            {
                using (var client = new WebClient())
                {
                    var data = $"{{ \"text\": \"{value}\" }}";
                    client.Headers["content-type"] = "application/json";
                    client.UploadString(Address, "post", data);
                }
            }));
        }
    }
}
