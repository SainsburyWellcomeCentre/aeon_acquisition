using System;
using System.Reactive.Linq;
using MySqlConnector;

namespace Aeon.Database
{
    /// <summary>
    /// Provides a set of static methods for running SQL queries against a MySQL connection
    /// as observable sequences.
    /// </summary>
    public static class ObservableDatabase
    {
        /// <summary>
        /// Runs the specified SQL query against a MySQL connection and emits the data reader
        /// once for each row in the query results.
        /// </summary>
        /// <param name="queryString">The full SQL query to run against the MySQL connection.</param>
        /// <param name="connection">The open connection used to run the query.</param>
        /// <returns>
        /// A sequence of <see cref="MySqlDataReader"/> objects, where each reader is advanced to
        /// the next row in the query results.
        /// </returns>
        public static IObservable<MySqlDataReader> Query(string queryString, MySqlConnection connection)
        {
            return Query(queryString, connection, reader => reader);
        }

        /// <summary>
        /// Runs the specified SQL query against a MySQL connection and converts each row in the
        /// query results into a record of the specified type.
        /// </summary>
        /// <remarks>
        /// The columns of the query results are matched to the public properties of the record
        /// type, either by position or by the column attribute applied to each property. The
        /// sequence terminates exceptionally if a column name does not match the record type, or if
        /// the data type of a column other than an enumeration column does not match the type of
        /// its property.
        /// </remarks>
        /// <typeparam name="TRecord">The type of the records emitted by the sequence.</typeparam>
        /// <param name="queryString">The full SQL query to run against the MySQL connection.</param>
        /// <param name="connection">The open connection used to run the query.</param>
        /// <returns>
        /// A sequence of records, where each record holds the values of one row in the query
        /// results.
        /// </returns>
        public static IObservable<TRecord> Query<TRecord>(string queryString, MySqlConnection connection)
        {
            return Query(
                queryString,
                connection,
                RecordReader<TRecord>.Instance.Validate,
                RecordReader<TRecord>.Instance.Select);
        }

        /// <summary>
        /// Runs the specified SQL query against a MySQL connection and converts each row in the
        /// query results into a record using the specified selector function.
        /// </summary>
        /// <typeparam name="TRecord">The type of the records emitted by the sequence.</typeparam>
        /// <param name="queryString">The full SQL query to run against the MySQL connection.</param>
        /// <param name="connection">The open connection used to run the query.</param>
        /// <param name="selector">
        /// A function that converts the current row of the data reader into a record.
        /// </param>
        /// <returns>
        /// A sequence of records, where each record holds the values of one row in the query
        /// results.
        /// </returns>
        public static IObservable<TRecord> Query<TRecord>(
            string queryString,
            MySqlConnection connection,
            Func<MySqlDataReader, TRecord> selector)
        {
            return Query(queryString, connection, reader => { }, selector);
        }

        /// <summary>
        /// Runs the specified SQL query against a MySQL connection, validates the data reader,
        /// and converts each row in the query results into a record using the specified selector
        /// function.
        /// </summary>
        /// <typeparam name="TRecord">The type of the records emitted by the sequence.</typeparam>
        /// <param name="queryString">The full SQL query to run against the MySQL connection.</param>
        /// <param name="connection">The open connection used to run the query.</param>
        /// <param name="validator">
        /// An action that validates the data reader before any rows are read.
        /// </param>
        /// <param name="selector">
        /// A function that converts the current row of the data reader into a record.
        /// </param>
        /// <returns>
        /// A sequence of records, where each record holds the values of one row in the query
        /// results.
        /// </returns>
        public static IObservable<TRecord> Query<TRecord>(
            string queryString,
            MySqlConnection connection,
            Action<MySqlDataReader> validator,
            Func<MySqlDataReader, TRecord> selector)
        {
            return Observable.Create<TRecord>(async (observer, cancellationToken) =>
            {
                using var command = new MySqlCommand(queryString, connection);
                using var reader = await command.ExecuteReaderAsync(cancellationToken);

                validator(reader);
                while (await reader.ReadAsync(cancellationToken))
                {
                    var result = selector(reader);
                    observer.OnNext(result);
                }
            });
        }
    }
}
