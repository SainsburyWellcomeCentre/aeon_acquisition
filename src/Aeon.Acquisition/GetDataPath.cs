using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reactive.Linq;
using Bonsai;

namespace Aeon.Acquisition
{
    /// <summary>
    /// Represents an operator that retrieves the name of the data folder depending on the state
    /// of the specified repository.
    /// </summary>
    [Combinator]
    [WorkflowElementCategory(ElementCategory.Transform)]
    [Description("Retrieves the name of the data folder depending on the state of the specified repository.")]
    public class GetDataPath
    {
        /// <summary>
        /// Gets or sets the relative or absolute path of the clean data directory.
        /// </summary>
        [Description("The relative or absolute path of the clean data directory.")]
        [Editor("Bonsai.Design.FolderNameEditor, Bonsai.Design", DesignTypes.UITypeEditor)]
        public string DataPath { get; set; }

        /// <summary>
        /// Gets or sets the relative or absolute path of the fallback data directory.
        /// </summary>
        [Description("The relative or absolute path of the fallback data directory.")]
        [Editor("Bonsai.Design.FolderNameEditor, Bonsai.Design", DesignTypes.UITypeEditor)]
        public string FallbackPath { get; set; }

        /// <summary>
        /// Gets or sets the name of the experiment folder in the clean data directory. If no name
        /// is specified, data is saved in the fallback data directory.
        /// </summary>
        [Description("The name of the experiment folder in the clean data directory. If no name is specified, data is saved in the fallback data directory.")]
        public string ExperimentName { get; set; }

        /// <summary>
        /// Retrieves the path of the data folder for each repository metadata object in the
        /// <paramref name="source"/> sequence.
        /// </summary>
        /// <param name="source">The sequence of repository metadata objects.</param>
        /// <returns>A sequence of strings with the path of the data folder.</returns>
        /// <remarks>
        /// If an experiment name is specified and the repository is clean, the data folder is the
        /// experiment folder in the clean data directory. Otherwise, the data folder is in the
        /// fallback data directory, and its name is the abbreviated commit hash, preceded by the
        /// experiment name and a hyphen if an experiment name is specified. The sequence terminates
        /// exceptionally if the experiment name is not a single folder name with no leading or
        /// trailing spaces and no trailing dot.
        /// </remarks>
        public IObservable<string> Process(IObservable<RepositoryMetadata> source)
        {
            return source.Select(metadata =>
            {
                var experimentName = ExperimentName;
                var hasExperimentName = !string.IsNullOrWhiteSpace(experimentName);
                if (hasExperimentName && !IsSingleFolderName(experimentName))
                {
                    throw new InvalidOperationException(
                        $"The experiment name '{experimentName}' must be a single folder name, with no path separators, " +
                        "no leading or trailing spaces, and no trailing dot.");
                }

                if (hasExperimentName && metadata.IsClean)
                {
                    return Path.Combine(DataPath, experimentName);
                }

                var shortSha = metadata.Commit.Substring(0, 7);
                var name = hasExperimentName ? $"{experimentName}-{shortSha}" : shortSha;
                return Path.Combine(FallbackPath, name);
            });
        }

        static bool IsSingleFolderName(string name)
        {
            var invalidChars = Path.GetInvalidFileNameChars()
                .Concat(new[] { '/', '\\', ':' })
                .ToArray();
            return name.IndexOfAny(invalidChars) < 0 &&
                name.Trim() == name &&
                !name.EndsWith(".");
        }
    }
}
