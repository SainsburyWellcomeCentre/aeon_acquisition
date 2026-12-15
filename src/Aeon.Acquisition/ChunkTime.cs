using System;

namespace Aeon.Acquisition
{
    public sealed record ChunkTime<TGroupKey>(TGroupKey GroupKey, DateTime ChunkKey);
}
