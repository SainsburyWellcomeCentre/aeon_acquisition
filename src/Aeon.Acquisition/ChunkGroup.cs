namespace Aeon.Acquisition
{
    public sealed record ChunkGroup<TChunkKey, TGroupKey>(TChunkKey ChunkKey, TGroupKey GroupKey);
}
