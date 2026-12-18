using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reactive.Linq;
using Bonsai;

namespace Aeon.Vision.Sleap
{
    /// <summary>
    /// Represents an operator that initializes a pose tracking metadata object from the specified
    /// model path.
    /// </summary>
    [Description("Initializes a pose tracking metadata object from the specified model path.")]
    public class CreatePoseTrackingMetadata : Source<PoseTrackingMetadata>
    {
        /// <summary>
        /// Gets or sets the relative or absolute path of the folder containing the pretrained pose
        /// tracking model.
        /// </summary>
        [Description("The relative or absolute path of the folder containing the pretrained pose tracking model.")]
        [Editor("Bonsai.Design.FolderNameEditor, Bonsai.Design", DesignTypes.UITypeEditor)]
        public string ModelPath { get; set; }

        /// <summary>
        /// Generates a sequence containing a single pose tracking metadata object initialized from
        /// the specified model path.
        /// </summary>
        /// <returns>
        /// A sequence containing a single <see cref="PoseTrackingMetadata"/> object.
        /// </returns>
        public override IObservable<PoseTrackingMetadata> Generate()
        {
            return Observable.Defer(() => Observable.Return(new PoseTrackingMetadata(ModelPath)));
        }

        /// <summary>
        /// Generates a sequence of pose tracking metadata objects, resolving the model path against
        /// each path prefix in the source sequence.
        /// </summary>
        /// <param name="source">
        /// The sequence of path prefixes used to resolve a relative model path.
        /// </param>
        /// <returns>
        /// A sequence of <see cref="PoseTrackingMetadata"/> objects, one for each path prefix in the
        /// <paramref name="source"/> sequence.
        /// </returns>
        public IObservable<PoseTrackingMetadata> Generate(IObservable<string> source)
        {
            return source.Select(prefix => new PoseTrackingMetadata(ModelPath, prefix));
        }
    }

    /// <summary>
    /// Represents the metadata of a pretrained pose tracking model.
    /// </summary>
    public class PoseTrackingMetadata
    {
        internal PoseTrackingMetadata(string modelPath, string prefix = default)
        {
            if (string.IsNullOrEmpty(modelPath))
            {
                throw new ArgumentNullException(nameof(modelPath));
            }

            var fullModelPath = prefix != null ? Path.Combine(prefix, modelPath) : modelPath;
            var directoryInfo = new DirectoryInfo(fullModelPath);
            if (!directoryInfo.Exists)
            {
                throw new ArgumentException("The specified model path does not exist.", nameof(modelPath));
            }

            var pbFiles = directoryInfo.GetFiles("*.pb");
            if (pbFiles.Length != 1)
            {
                throw new ArgumentException(
                    "The specified model path does not contain an exported graph; or has more than one pb file.",
                    nameof(modelPath));
            }

            var jsonConfigFiles = directoryInfo.GetFiles("confmap_config.json");
            if (jsonConfigFiles.Length != 1)
            {
                throw new ArgumentException(
                    "The specified model path does not contain a trained config file; or has more than one JSON file.",
                    nameof(modelPath));
            }

            if (Path.IsPathRooted(modelPath))
            {
                var separatorIndex = modelPath.IndexOf(Path.VolumeSeparatorChar);
                if (separatorIndex >= 0) modelPath = modelPath.Substring(separatorIndex + 1);
            }

            ModelFileName = pbFiles[0].FullName;
            TrainingConfig = jsonConfigFiles[0].FullName;
            LogName = modelPath
                .Trim(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                .Replace(Path.DirectorySeparatorChar, '_')
                .Replace(Path.AltDirectorySeparatorChar, '_');
        }

        /// <summary>
        /// Gets the full path of the exported model graph file.
        /// </summary>
        public string ModelFileName { get; }

        /// <summary>
        /// Gets the full path of the training configuration file of the model.
        /// </summary>
        public string TrainingConfig { get; }

        /// <summary>
        /// Gets the name used to log the pose tracking data, derived from the model path.
        /// </summary>
        public string LogName { get; }

        /// <inheritdoc/>
        public override string ToString()
        {
            return $"{nameof(PoseTrackingMetadata)}: {LogName}";
        }
    }
}
