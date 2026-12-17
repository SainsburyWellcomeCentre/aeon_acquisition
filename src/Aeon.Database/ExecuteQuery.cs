using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;
using Bonsai;
using MySqlConnector;

namespace Aeon.Database
{
    /// <summary>
    /// Represents an operator that runs the specified SQL query against each MySQL connection
    /// in the sequence.
    /// </summary>
    [DefaultProperty(nameof(QueryString))]
    [Description("Runs the specified SQL query against each MySQL connection in the sequence.")]
    public class ExecuteQuery : Combinator<MySqlConnection, MySqlDataReader>
    {
        /// <summary>
        /// Gets or sets the full SQL query to run against the MySQL connection.
        /// </summary>
        [Editor("Bonsai.Design.RichTextEditor, Bonsai.Design", DesignTypes.UITypeEditor)]
        [Description("Specifies the full SQL query to run against the MySQL connection.")]
        public string QueryString { get; set; }

        /// <summary>
        /// Runs the SQL query against each MySQL connection in an observable sequence.
        /// </summary>
        /// <param name="source">
        /// The sequence of <see cref="MySqlConnection"/> objects used to run the query.
        /// </param>
        /// <returns>
        /// A sequence of <see cref="MySqlDataReader"/> objects, where each reader is advanced to
        /// the next row in the query results.
        /// </returns>
        public override IObservable<MySqlDataReader> Process(IObservable<MySqlConnection> source)
        {
            return source.SelectMany(connection => ObservableDatabase.Query(QueryString, connection));
        }
    }
}
