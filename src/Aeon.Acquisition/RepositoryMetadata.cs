using System.ComponentModel;

namespace Aeon.Acquisition
{
    /// <summary>
    /// Represents provenance metadata for a repository.
    /// </summary>
    /// <param name="Commit">The commit hash at the current tip of the repository.</param>
    /// <param name="Url">The URL of the origin remote of the repository.</param>
    /// <param name="IsClean">
    /// <see langword="true"/> if the working directory has no uncommitted or untracked changes;
    /// otherwise, <see langword="false"/>.
    /// </param>
    [Description("Represents provenance metadata for a repository.")]
    public record RepositoryMetadata(
        [property: Description("The commit hash at the current tip of the repository.")]
        string Commit,
        [property: Description("The URL of the origin remote of the repository.")]
        string Url,
        [property: Description("True if the working directory has no uncommitted or untracked changes; otherwise, false.")]
        bool IsClean);
}
