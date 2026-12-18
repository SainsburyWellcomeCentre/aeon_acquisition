using Bonsai;
using System;
using System.ComponentModel;
using System.Reactive.Linq;
using LibGit2Sharp;

namespace Aeon.Acquisition
{
    /// <summary>
    /// Represents an operator that creates a repository object from the specified working
    /// directory or .git folder.
    /// </summary>
    [DefaultProperty(nameof(Path))]
    [Description("Creates a repository object from the specified working directory or .git folder.")]
    public class CreateRepository : Source<IRepository>
    {
        /// <summary>
        /// Gets or sets the relative or absolute path of the repository directory.
        /// </summary>
        /// <remarks>
        /// If no path is specified, the current working directory is used.
        /// </remarks>
        [Description("The relative or absolute path of the repository directory.")]
        [Editor("Bonsai.Design.FolderNameEditor, Bonsai.Design", DesignTypes.UITypeEditor)]
        public string Path { get; set; }

        /// <inheritdoc/>
        public override IObservable<IRepository> Generate()
        {
            return Observable.Defer(() =>
            {
                var path = string.IsNullOrEmpty(Path) ? Environment.CurrentDirectory : Path;
                Repository repo = new Repository(path);
                return Observable.Return(repo);
            });
        }
    }
}