using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aeon.Environment
{
    /// <summary>
    /// Represents a subject record in the colony table.
    /// </summary>
    public class SubjectRecord
    {
        /// <summary>
        /// Gets or sets the unique identifier of the subject.
        /// </summary>
        [Column("subject")]
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the sex of the subject.
        /// </summary>
        [Column("sex")]
        public SubjectSex Sex { get; set; }

        /// <summary>
        /// Gets or sets the birth date of the subject, or <see langword="null"/> if the birth
        /// date is not known.
        /// </summary>
        [Column("subject_birth_date")]
        public DateTime? BirthDate { get; set; }

        /// <summary>
        /// Gets or sets the description of the subject.
        /// </summary>
        [Column("subject_description")]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the lab identifier of the subject.
        /// </summary>
        [Column("lab_id")]
        public string LabId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the subject is available.
        /// </summary>
        [Column("available")]
        public bool Available { get; set; }

        /// <inheritdoc/>
        public override string ToString()
        {
            return $"({Id}, " +
                $"sex: {Sex}, " +
                $"dob: {BirthDate}, " +
                $"description: {Description}, " +
                $"lab_id: {LabId}, " +
                $"available: {Available})";
        }
    }

    /// <summary>
    /// Specifies the sex of a subject.
    /// </summary>
    public enum SubjectSex
    {
        /// <summary>
        /// The subject is male.
        /// </summary>
        Male = 'M',

        /// <summary>
        /// The subject is female.
        /// </summary>
        Female = 'F',

        /// <summary>
        /// The sex of the subject is not specified.
        /// </summary>
        Unspecified = 'U'
    }
}
