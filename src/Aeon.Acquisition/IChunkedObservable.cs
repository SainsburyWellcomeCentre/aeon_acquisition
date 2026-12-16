using System.Reactive.Linq;

namespace Aeon.Acquisition
{
    public interface IChunkedObservable<out TChunkKey, out TElement> : IGroupedObservable<TChunkKey, TElement>
    {
    }

    public interface IChunkedObservable<TChunkKey, TGroupKey, out TElement> : IChunkedObservable<ChunkGroup<TChunkKey, TGroupKey>, TElement>
    {
    }
}
