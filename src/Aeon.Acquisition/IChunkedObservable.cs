using System.Reactive.Linq;

namespace Aeon.Acquisition
{
    /// <summary>
    /// Represents an observable sequence of values that belong to the same chunk.
    /// </summary>
    /// <typeparam name="TChunkKey">The type of the key that identifies the chunk.</typeparam>
    /// <typeparam name="TElement">The type of the elements in the chunk.</typeparam>
    public interface IChunkedObservable<out TChunkKey, out TElement> : IGroupedObservable<TChunkKey, TElement>
    {
    }

    /// <summary>
    /// Represents an observable sequence of values that belong to the same chunk and group.
    /// </summary>
    /// <typeparam name="TChunkKey">The type of the key that identifies the chunk.</typeparam>
    /// <typeparam name="TGroupKey">
    /// The type of the key that identifies the group that contains the chunk.
    /// </typeparam>
    /// <typeparam name="TElement">The type of the elements in the chunk.</typeparam>
    public interface IChunkedObservable<TChunkKey, TGroupKey, out TElement> : IChunkedObservable<ChunkGroup<TChunkKey, TGroupKey>, TElement>
    {
    }
}
