using System.ComponentModel;

namespace Aeon.Acquisition
{
    [Description("Represents provenance metadata for a repository.")]
    public record RepositoryMetadata(
        [property: Description("The commit hash at the current tip of the repository.")]
        string Commit,
        [property: Description("The URL of the origin remote of the repository.")]
        string Url,
        [property: Description("The name of the branch checked out in the repository, or null if the head is detached.")]
        string? Branch,
        [property: Description("The name of the tag at the current tip of the repository, or null if the tip is not tagged.")]
        string? Tag,
        [property: Description("True if the working directory has no uncommitted or untracked changes; otherwise, false.")]
        bool IsClean);
}
