namespace Aeon.Acquisition
{
    public sealed record GroupedKey<TGroupKey, TChunkKey>(TGroupKey GroupKey, TChunkKey ChunkKey);
}
