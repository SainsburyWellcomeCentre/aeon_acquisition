namespace Aeon.Acquisition
{
    /// <summary>
    /// Represents the key of a chunk in a grouped sequence.
    /// </summary>
    /// <typeparam name="TChunkKey">The type of the key that identifies each chunk.</typeparam>
    /// <typeparam name="TGroupKey">The type of the key that identifies each group.</typeparam>
    /// <param name="ChunkKey">The key that identifies the chunk.</param>
    /// <param name="GroupKey">The key of the group that contains the chunk.</param>
    public sealed record ChunkGroup<TChunkKey, TGroupKey>(TChunkKey ChunkKey, TGroupKey GroupKey);
}
