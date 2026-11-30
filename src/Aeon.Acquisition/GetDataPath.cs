using System;
using System.ComponentModel;
using System.IO;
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
                if (hasExperimentName &&
                    (experimentName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
                     experimentName == "." || experimentName == ".."))
                {
                    throw new InvalidOperationException($"The experiment name '{experimentName}' is not a valid folder name.");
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
    }
}
