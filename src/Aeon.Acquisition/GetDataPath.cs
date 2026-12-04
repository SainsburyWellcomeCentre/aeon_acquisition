using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reactive.Linq;
using Bonsai;

namespace Aeon.Acquisition
{
    [Combinator]
    [WorkflowElementCategory(ElementCategory.Transform)]
    [Description("Retrieves the name of the data folder depending on the state of the specified repository.")]
    public class GetDataPath
    {
        [Description("The relative or absolute path of the clean data directory.")]
        [Editor("Bonsai.Design.FolderNameEditor, Bonsai.Design", DesignTypes.UITypeEditor)]
        public string DataPath { get; set; }

        [Description("The relative or absolute path of the fallback data directory.")]
        [Editor("Bonsai.Design.FolderNameEditor, Bonsai.Design", DesignTypes.UITypeEditor)]
        public string FallbackPath { get; set; }

        [Description("The name of the experiment folder in the clean data directory. If no name is specified, data is saved in the fallback data directory.")]
        public string ExperimentName { get; set; }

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
