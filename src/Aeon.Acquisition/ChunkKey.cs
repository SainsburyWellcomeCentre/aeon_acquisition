using System;

namespace Aeon.Acquisition
{
    public sealed record ChunkKey<TGroupKey>(TGroupKey GroupKey, DateTime Time);
}
