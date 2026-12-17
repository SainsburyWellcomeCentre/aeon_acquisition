using System;
using System.ComponentModel;
using System.Reactive.Linq;
using Bonsai;
using MySqlConnector;

namespace Aeon.Database
{
    /// <summary>
    /// Represents an operator that creates a connection to the MySQL server using the specified
    /// connection string.
    /// </summary>
    [DefaultProperty(nameof(ConnectionString))]
    [Description("Creates a connection to the MySQL server using the specified connection string.")]
    public class CreateConnection : Source<MySqlConnection>
    {
        /// <summary>
        /// Gets or sets the parameters used to establish a connection to the MySQL server.
        /// </summary>
        [Editor("Bonsai.Design.RichTextEditor, Bonsai.Design", DesignTypes.UITypeEditor)]
        [Description("Specifies the parameters used to establish a connection to the MySQL server.")]
        public string ConnectionString { get; set; }

        /// <summary>
        /// Generates an observable sequence that opens a new connection to the MySQL server
        /// and emits the open connection.
        /// </summary>
        /// <returns>
        /// A sequence containing a single open <see cref="MySqlConnection"/> object.
        /// </returns>
        public override IObservable<MySqlConnection> Generate()
        {
            return Observable.Defer(async () =>
            {
                var connection = new MySqlConnection(ConnectionString);
                await connection.OpenAsync();
                return Observable.Return(connection);
            });
        }
    }
}
