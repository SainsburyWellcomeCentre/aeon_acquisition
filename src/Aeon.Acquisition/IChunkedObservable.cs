using System;
using System.Reactive.Linq;

namespace Aeon.Acquisition
{
    public interface IChunkedObservable<out TElement> : IGroupedObservable<DateTime, TElement>
    {
    }

    public interface IChunkedObservable<TGroupKey, out TElement> : IGroupedObservable<ChunkTime<TGroupKey>, TElement>
    {
    }
}
