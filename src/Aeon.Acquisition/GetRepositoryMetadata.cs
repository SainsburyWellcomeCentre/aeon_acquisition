using Bonsai;
using System;
using System.ComponentModel;
using System.Reactive.Linq;
using LibGit2Sharp;

namespace Aeon.Acquisition
{
    /// <summary>
    /// Represents an operator that retrieves provenance metadata for a repository.
    /// </summary>
    [Combinator]
    [WorkflowElementCategory(ElementCategory.Transform)]
    [Description("Retrieves provenance metadata for a repository.")]
    public class GetRepositoryMetadata
    {
        /// <summary>
        /// Retrieves provenance metadata for each repository in the <paramref name="source"/>
        /// sequence.
        /// </summary>
        /// <param name="source">The sequence of repositories to inspect.</param>
        /// <returns>
        /// A sequence of <see cref="RepositoryMetadata"/> objects with the commit hash at the
        /// current tip, the URL of the origin remote, and the clean state of each repository.
        /// </returns>
        /// <remarks>
        /// The sequence terminates exceptionally if a repository has no commits at the current head
        /// or has no origin remote.
        /// </remarks>
        public IObservable<RepositoryMetadata> Process(IObservable<IRepository> source)
        {
            return source.Select(value =>
            {
                var tip = value.Head.Tip;
                if (tip == null)
                {
                    throw new InvalidOperationException("The repository has no commits at the current head.");
                }

                var remote = value.Network.Remotes["origin"];
                if (remote == null)
                {
                    throw new InvalidOperationException("The repository has no remote named 'origin'.");
                }

                var isClean = !value.RetrieveStatus().IsDirty;
                return new RepositoryMetadata(tip.Sha, remote.Url, isClean);
            });
        }
    }
}
