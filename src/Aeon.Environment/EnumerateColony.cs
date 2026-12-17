using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;
using Aeon.Database;
using Bonsai;
using MySqlConnector;

namespace Aeon.Environment
{
    /// <summary>
    /// Represents an operator that enumerates all records in the colony table for each MySQL
    /// connection in the sequence.
    /// </summary>
    [Description("Enumerates all records in the colony table for each MySQL connection in the sequence.")]
    public class EnumerateColony : Combinator<MySqlConnection, SubjectRecord>
    {
        internal static IObservable<SubjectRecord> Query(MySqlConnection connection)
        {
            return ObservableDatabase.Query<SubjectRecord>(
                "SELECT `subject`,`sex`,`subject_birth_date`,`subject_description`,`lab_id`,`available` " +
                "FROM `aeon_subject`.`subject` NATURAL JOIN `aeon_subject`.`_subject_detail`;",
                connection);
        }

        /// <summary>
        /// Enumerates all records in the colony table for each MySQL connection in the
        /// sequence.
        /// </summary>
        /// <param name="source">The sequence of open MySQL connections to query.</param>
        /// <returns>
        /// A sequence of <see cref="SubjectRecord"/> objects, one for each subject in the
        /// colony table.
        /// </returns>
        public override IObservable<SubjectRecord> Process(IObservable<MySqlConnection> source)
        {
            return source.SelectMany(Query);
        }
    }
}
