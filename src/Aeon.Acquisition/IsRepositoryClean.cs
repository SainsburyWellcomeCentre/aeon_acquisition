using Bonsai;
using System;
using System.ComponentModel;
using System.Reactive.Linq;
using LibGit2Sharp;

namespace Aeon.Acquisition
{
    /// <summary>
    /// Represents an operator that determines whether a specified repository is clean or if
    /// uncommitted or untracked changes exist.
    /// </summary>
    [Combinator]
    [WorkflowElementCategory(ElementCategory.Transform)]
    [Description("Determines whether a specified repository is clean or if uncommitted or untracked changes exist")]
    public class IsRepositoryClean
    {
        /// <summary>
        /// Determines whether each repository in the <paramref name="source"/> sequence is clean.
        /// </summary>
        /// <param name="source">The sequence of repositories to inspect.</param>
        /// <returns>
        /// A sequence of boolean values that are <see langword="true"/> if the repository has no
        /// uncommitted or untracked changes; otherwise, <see langword="false"/>.
        /// </returns>
        public IObservable<bool> Process(IObservable<IRepository> source)
        {
            return source.Select(value =>
            {
                var status = value.RetrieveStatus();
                var untrackedChanges = value.Diff.Compare<TreeChanges>().Count > 0;
                return !(status.IsDirty || untrackedChanges);
            });
        }
    }
}
