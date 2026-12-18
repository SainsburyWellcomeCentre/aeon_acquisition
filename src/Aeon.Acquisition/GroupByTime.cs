using Bonsai;
using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using Bonsai.Harp;
using System.Xml.Serialization;
using System.Xml;

namespace Aeon.Acquisition
{
    /// <summary>
    /// Represents an operator that groups Harp time-series into whole hour chunks by timestamp.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Chunks divide time into consecutive intervals of <see cref="ChunkSize"/> hours, starting at
    /// midnight UTC of each day. The boundaries of each chunk depend only on time, not on the
    /// elements, so the first and last chunks of a sequence may cover only part of their interval.
    /// If the chunk size does not divide 24, the last chunk of each day ends at midnight UTC.
    /// </para>
    /// <para>
    /// By default, each chunk stays open until the source sequence terminates. If <see cref="ClosingDuration"/>
    /// is specified, a chunk closes once the clock is more than <see cref="ChunkSize"/> hours plus the
    /// closing duration past the start of the chunk. The clock is the heartbeat sequence if one is
    /// provided, and the element timestamps otherwise. Without a closing duration, the heartbeat
    /// sequence is ignored.
    /// </para>
    /// <para>
    /// For a sequence of groups, each group has its own chunks, and without a heartbeat sequence
    /// each group has its own clock. If the heartbeat sequence ends while a chunk is open, the
    /// sequence terminates exceptionally.
    /// </para>
    /// <para>
    /// The chunk size and closing duration are read when the sequence is created, so changing
    /// them while it runs has no effect.
    /// </para>
    /// </remarks>
    [Combinator]
    [Description("Groups Harp time-series into whole hour chunks by timestamp.")]
    [WorkflowElementCategory(ElementCategory.Combinator)]
    public class GroupByTime
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GroupByTime"/> class.
        /// </summary>
        public GroupByTime()
        {
            ChunkSize = 1;
        }

        // The default real-time reference is universal unix time in total seconds from 1904
        internal static readonly DateTime ReferenceTime = new(1904, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        /// <summary>
        /// Gets or sets the duration of each chunk, in whole hours.
        /// </summary>
        [Description("The duration of each chunk, in whole hours.")]
        public int ChunkSize { get; set; }

        /// <summary>
        /// Gets or sets the relative time at which each group will close following the end of the
        /// chunk.
        /// </summary>
        [XmlIgnore]
        [Description("The relative time at which each group will close following the end of the chunk.")]
        public TimeSpan? ClosingDuration { get; set; }

        /// <summary>
        /// Gets or sets an XML representation of the closing duration for serialization.
        /// </summary>
        [Browsable(false)]
        [XmlElement(nameof(ClosingDuration), IsNullable = true)]
        public string ClosingDurationXml
        {
            get
            {
                var timeShift = ClosingDuration;
                if (timeShift.HasValue) return XmlConvert.ToString(timeShift.GetValueOrDefault());
                else return null;
            }
            set
            {
                if (!string.IsNullOrEmpty(value)) ClosingDuration = XmlConvert.ToTimeSpan(value);
                else ClosingDuration = null;
            }
        }

        static DateTime GetChunkKey(double seconds, int chunkSize)
        {
            var currentTime = ReferenceTime.AddSeconds(seconds);
            var timeBin = currentTime.Hour / chunkSize;
            return currentTime.Date.AddHours(timeBin * chunkSize);
        }

        static bool ShouldCloseChunk(DateTime chunkKey, double seconds, int chunkSize, TimeSpan closingDuration)
        {
            var elementTimestamp = ReferenceTime.AddSeconds(seconds);
            var elementDelta = elementTimestamp - chunkKey;
            return elementDelta > new TimeSpan(chunkSize, 0, 0) + closingDuration;
        }

        static IObservable<double> HeartbeatClock(IObservable<HarpMessage> heartbeats)
        {
            return heartbeats.Select(message => message.GetTimestamp()).Concat(
                Observable.Throw<double>(new InvalidOperationException(
                    "The heartbeat sequence terminated before the source sequence.")));
        }

        IObservable<IChunkedObservable<DateTime, TResult>> Process<TSource, TResult>(
            IObservable<TSource> source,
            Func<TSource, double> timeSelector,
            Func<TSource, TResult> resultSelector,
            IObservable<HarpMessage> heartbeats)
        {
            return Chunk(source, timeSelector, resultSelector, heartbeats, ChunkSize, ClosingDuration)
                .Select(chunk => new ChunkedObservable<DateTime, TResult>(chunk.Key, chunk));
        }

        static IObservable<IGroupedObservable<DateTime, TResult>> Chunk<TSource, TResult>(
            IObservable<TSource> source,
            Func<TSource, double> timeSelector,
            Func<TSource, TResult> resultSelector,
            IObservable<HarpMessage> heartbeats,
            int chunkSize,
            TimeSpan? closingDuration)
        {
            DateTime keySelector(TSource value) => GetChunkKey(timeSelector(value), chunkSize);
            if (!closingDuration.HasValue)
                return source.GroupBy(keySelector, resultSelector);

            IObservable<IGroupedObservable<DateTime, TResult>> GroupByUntilChunkCloses(IObservable<TSource> source, IObservable<double> clock)
                => source.GroupByUntil(keySelector, resultSelector,
                    chunk => clock.FirstOrDefaultAsync(seconds => ShouldCloseChunk(chunk.Key, seconds, chunkSize, closingDuration.GetValueOrDefault())));

            return heartbeats != null
                ? GroupByUntilChunkCloses(source, HeartbeatClock(heartbeats))
                : source.Publish(shared => GroupByUntilChunkCloses(shared, shared.Select(timeSelector)));
        }

        IObservable<IChunkedObservable<DateTime, TKey, TResult>> ChunkGroups<TKey, TSource, TResult>(
            IObservable<IGroupedObservable<TKey, TSource>> source,
            Func<TSource, double> timeSelector,
            Func<TSource, TResult> resultSelector,
            IObservable<HarpMessage> heartbeats)
        {
            var chunkSize = ChunkSize;
            var closingDuration = ClosingDuration;
            return Observable.Create<IChunkedObservable<DateTime, TKey, TResult>>(observer =>
            {
                var gate = new object();
                var subscriptions = new CompositeDisposable();
                var activeCount = 1;

                void OnError(Exception error)
                {
                    lock (gate)
                    {
                        observer.OnError(error);
                    }
                }

                void OnCompleted()
                {
                    lock (gate)
                    {
                        if (--activeCount == 0)
                        {
                            observer.OnCompleted();
                        }
                    }
                }

                void Subscribe<T>(IObservable<T> sequence, Action<T> onNext)
                {
                    lock (gate)
                    {
                        activeCount++;
                    }

                    var subscription = new SingleAssignmentDisposable();
                    subscriptions.Add(subscription);
                    subscription.Disposable = sequence.SubscribeSafe(System.Reactive.Observer.Create(onNext, OnError, () =>
                    {
                        subscriptions.Remove(subscription);
                        OnCompleted();
                    }));
                }

                Subscribe(source, group => Subscribe(
                    Chunk(group, timeSelector, resultSelector, heartbeats, chunkSize, closingDuration),
                    chunk =>
                    {
                        lock (gate)
                        {
                            observer.OnNext(new ChunkedObservable<DateTime, TKey, TResult>(new ChunkGroup<DateTime, TKey>(chunk.Key, group.Key), chunk));
                        }
                    }));
                OnCompleted();
                return subscriptions;
            });
        }

        /// <summary>
        /// Groups the elements of a sequence of timestamped values into whole hour chunks by timestamp.
        /// </summary>
        /// <typeparam name="TSource">
        /// The type of the value of each timestamped element in the <paramref name="source"/>
        /// sequence.
        /// </typeparam>
        /// <param name="source">The sequence of timestamped values to group.</param>
        /// <returns>
        /// A sequence of chunks, where the key of each chunk is the UTC start time of the chunk.
        /// </returns>
        public IObservable<IChunkedObservable<DateTime, Timestamped<TSource>>> Process<TSource>(IObservable<Timestamped<TSource>> source)
            => Process(source, value => value.Seconds, value => value, heartbeats: null);

        /// <summary>
        /// Groups the elements of a sequence of Harp messages into whole hour chunks by timestamp.
        /// </summary>
        /// <param name="source">The sequence of Harp messages to group.</param>
        /// <returns>
        /// A sequence of chunks, where the key of each chunk is the UTC start time of the chunk.
        /// </returns>
        public IObservable<IChunkedObservable<DateTime, HarpMessage>> Process(IObservable<HarpMessage> source)
            => Process(source, value => value.GetTimestamp(), value => value, heartbeats: null);

        /// <summary>
        /// Groups the elements of a sequence of value and timestamp pairs into whole hour chunks by
        /// timestamp.
        /// </summary>
        /// <typeparam name="TSource">
        /// The type of the value in each pair of the <paramref name="source"/> sequence.
        /// </typeparam>
        /// <param name="source">
        /// The sequence of pairs to group, where the second item of each pair is the timestamp of
        /// the value, in seconds.
        /// </param>
        /// <returns>
        /// A sequence of chunks of timestamped values, where the key of each chunk is the UTC start time of
        /// the chunk.
        /// </returns>
        public IObservable<IChunkedObservable<DateTime, Timestamped<TSource>>> Process<TSource>(IObservable<Tuple<TSource, double>> source)
            => Process(source, value => value.Item2, value => Timestamped.Create(value.Item1, value.Item2), heartbeats: null);

        /// <summary>
        /// Groups the elements of a sequence of timestamped values into whole hour chunks by timestamp,
        /// with the heartbeat sequence as the clock that closes each chunk.
        /// </summary>
        /// <typeparam name="TSource">
        /// The type of the value of each timestamped element in the <paramref name="source"/>
        /// sequence.
        /// </typeparam>
        /// <param name="source">The sequence of timestamped values to group.</param>
        /// <param name="heartbeats">
        /// The sequence of Harp messages whose timestamps advance the clock that closes each chunk.
        /// </param>
        /// <returns>
        /// A sequence of chunks, where the key of each chunk is the UTC start time of the chunk.
        /// </returns>
        public IObservable<IChunkedObservable<DateTime, Timestamped<TSource>>> Process<TSource>(
            IObservable<Timestamped<TSource>> source,
            IObservable<HarpMessage> heartbeats)
            => Process(source, value => value.Seconds, value => value, heartbeats);

        /// <summary>
        /// Groups the elements of a sequence of Harp messages into whole hour chunks by timestamp, with the
        /// heartbeat sequence as the clock that closes each chunk.
        /// </summary>
        /// <param name="source">The sequence of Harp messages to group.</param>
        /// <param name="heartbeats">
        /// The sequence of Harp messages whose timestamps advance the clock that closes each chunk.
        /// </param>
        /// <returns>
        /// A sequence of chunks, where the key of each chunk is the UTC start time of the chunk.
        /// </returns>
        public IObservable<IChunkedObservable<DateTime, HarpMessage>> Process(
            IObservable<HarpMessage> source,
            IObservable<HarpMessage> heartbeats)
            => Process(source, value => value.GetTimestamp(), value => value, heartbeats);

        /// <summary>
        /// Groups the elements of a sequence of value and timestamp pairs into whole hour chunks by
        /// timestamp, with the heartbeat sequence as the clock that closes each chunk.
        /// </summary>
        /// <typeparam name="TSource">
        /// The type of the value in each pair of the <paramref name="source"/> sequence.
        /// </typeparam>
        /// <param name="source">
        /// The sequence of pairs to group, where the second item of each pair is the timestamp of
        /// the value, in seconds.
        /// </param>
        /// <param name="heartbeats">
        /// The sequence of Harp messages whose timestamps advance the clock that closes each chunk.
        /// </param>
        /// <returns>
        /// A sequence of chunks of timestamped values, where the key of each chunk is the UTC start time of
        /// the chunk.
        /// </returns>
        public IObservable<IChunkedObservable<DateTime, Timestamped<TSource>>> Process<TSource>(
            IObservable<Tuple<TSource, double>> source,
            IObservable<HarpMessage> heartbeats)
            => Process(source, value => value.Item2, value => Timestamped.Create(value.Item1, value.Item2), heartbeats);

        /// <summary>
        /// Groups the elements of each group of timestamped values in the <paramref name="source"/>
        /// sequence into whole hour chunks by timestamp.
        /// </summary>
        /// <typeparam name="TKey">
        /// The type of the key of each group in the <paramref name="source"/> sequence.
        /// </typeparam>
        /// <typeparam name="TSource">
        /// The type of the value of each timestamped element in the groups of the
        /// <paramref name="source"/> sequence.
        /// </typeparam>
        /// <param name="source">The sequence of groups of timestamped values to chunk.</param>
        /// <returns>
        /// A sequence of chunks, where the key of each chunk is a
        /// <see cref="ChunkGroup{TChunkKey, TGroupKey}"/> object that holds the UTC start time of the chunk
        /// and the key of the group.
        /// </returns>
        public IObservable<IChunkedObservable<DateTime, TKey, Timestamped<TSource>>> Process<TKey, TSource>(
            IObservable<IGroupedObservable<TKey, Timestamped<TSource>>> source)
            => ChunkGroups(source, value => value.Seconds, value => value, heartbeats: null);

        /// <summary>
        /// Groups the elements of each group of Harp messages in the <paramref name="source"/> sequence
        /// into whole hour chunks by timestamp.
        /// </summary>
        /// <typeparam name="TKey">
        /// The type of the key of each group in the <paramref name="source"/> sequence.
        /// </typeparam>
        /// <param name="source">The sequence of groups of Harp messages to chunk.</param>
        /// <returns>
        /// A sequence of chunks, where the key of each chunk is a
        /// <see cref="ChunkGroup{TChunkKey, TGroupKey}"/> object that holds the UTC start time of the chunk
        /// and the key of the group.
        /// </returns>
        public IObservable<IChunkedObservable<DateTime, TKey, HarpMessage>> Process<TKey>(
            IObservable<IGroupedObservable<TKey, HarpMessage>> source)
            => ChunkGroups(source, value => value.GetTimestamp(), value => value, heartbeats: null);

        /// <summary>
        /// Groups the elements of each group of value and timestamp pairs in the <paramref name="source"/>
        /// sequence into whole hour chunks by timestamp.
        /// </summary>
        /// <typeparam name="TKey">
        /// The type of the key of each group in the <paramref name="source"/> sequence.
        /// </typeparam>
        /// <typeparam name="TSource">
        /// The type of the value in each pair of the groups in the <paramref name="source"/>
        /// sequence.
        /// </typeparam>
        /// <param name="source">
        /// The sequence of groups of pairs to chunk, where the second item of each pair is the
        /// timestamp of the value, in seconds.
        /// </param>
        /// <returns>
        /// A sequence of chunks of timestamped values, where the key of each chunk is a
        /// <see cref="ChunkGroup{TChunkKey, TGroupKey}"/> object that holds the UTC start time of the chunk
        /// and the key of the group.
        /// </returns>
        public IObservable<IChunkedObservable<DateTime, TKey, Timestamped<TSource>>> Process<TKey, TSource>(
            IObservable<IGroupedObservable<TKey, Tuple<TSource, double>>> source)
            => ChunkGroups(source, value => value.Item2, value => Timestamped.Create(value.Item1, value.Item2), heartbeats: null);

        /// <summary>
        /// Groups the elements of each group of timestamped values in the <paramref name="source"/>
        /// sequence into whole hour chunks by timestamp, with the heartbeat sequence as the clock that
        /// closes each chunk.
        /// </summary>
        /// <typeparam name="TKey">
        /// The type of the key of each group in the <paramref name="source"/> sequence.
        /// </typeparam>
        /// <typeparam name="TSource">
        /// The type of the value of each timestamped element in the groups of the
        /// <paramref name="source"/> sequence.
        /// </typeparam>
        /// <param name="source">The sequence of groups of timestamped values to chunk.</param>
        /// <param name="heartbeats">
        /// The sequence of Harp messages whose timestamps advance the clock that closes each chunk.
        /// </param>
        /// <returns>
        /// A sequence of chunks, where the key of each chunk is a
        /// <see cref="ChunkGroup{TChunkKey, TGroupKey}"/> object that holds the UTC start time of the chunk
        /// and the key of the group.
        /// </returns>
        public IObservable<IChunkedObservable<DateTime, TKey, Timestamped<TSource>>> Process<TKey, TSource>(
            IObservable<IGroupedObservable<TKey, Timestamped<TSource>>> source,
            IObservable<HarpMessage> heartbeats)
            => ChunkGroups(source, value => value.Seconds, value => value, heartbeats);

        /// <summary>
        /// Groups the elements of each group of Harp messages in the <paramref name="source"/> sequence
        /// into whole hour chunks by timestamp, with the heartbeat sequence as the clock that closes each
        /// chunk.
        /// </summary>
        /// <typeparam name="TKey">
        /// The type of the key of each group in the <paramref name="source"/> sequence.
        /// </typeparam>
        /// <param name="source">The sequence of groups of Harp messages to chunk.</param>
        /// <param name="heartbeats">
        /// The sequence of Harp messages whose timestamps advance the clock that closes each chunk.
        /// </param>
        /// <returns>
        /// A sequence of chunks, where the key of each chunk is a
        /// <see cref="ChunkGroup{TChunkKey, TGroupKey}"/> object that holds the UTC start time of the chunk
        /// and the key of the group.
        /// </returns>
        public IObservable<IChunkedObservable<DateTime, TKey, HarpMessage>> Process<TKey>(
            IObservable<IGroupedObservable<TKey, HarpMessage>> source,
            IObservable<HarpMessage> heartbeats)
            => ChunkGroups(source, value => value.GetTimestamp(), value => value, heartbeats);

        /// <summary>
        /// Groups the elements of each group of value and timestamp pairs in the <paramref name="source"/>
        /// sequence into whole hour chunks by timestamp, with the heartbeat sequence as the clock that
        /// closes each chunk.
        /// </summary>
        /// <typeparam name="TKey">
        /// The type of the key of each group in the <paramref name="source"/> sequence.
        /// </typeparam>
        /// <typeparam name="TSource">
        /// The type of the value in each pair of the groups in the <paramref name="source"/>
        /// sequence.
        /// </typeparam>
        /// <param name="source">
        /// The sequence of groups of pairs to chunk, where the second item of each pair is the
        /// timestamp of the value, in seconds.
        /// </param>
        /// <param name="heartbeats">
        /// The sequence of Harp messages whose timestamps advance the clock that closes each chunk.
        /// </param>
        /// <returns>
        /// A sequence of chunks of timestamped values, where the key of each chunk is a
        /// <see cref="ChunkGroup{TChunkKey, TGroupKey}"/> object that holds the UTC start time of the chunk
        /// and the key of the group.
        /// </returns>
        public IObservable<IChunkedObservable<DateTime, TKey, Timestamped<TSource>>> Process<TKey, TSource>(
            IObservable<IGroupedObservable<TKey, Tuple<TSource, double>>> source,
            IObservable<HarpMessage> heartbeats)
            => ChunkGroups(source, value => value.Item2, value => Timestamped.Create(value.Item1, value.Item2), heartbeats);

        class ChunkedObservable<TChunkKey, TElement> : IChunkedObservable<TChunkKey, TElement>
        {
            public ChunkedObservable(TChunkKey key, IObservable<TElement> source)
            {
                Key = key;
                Source = source;
            }

            public TChunkKey Key { get; }

            IObservable<TElement> Source { get; }

            public IDisposable Subscribe(IObserver<TElement> observer)
            {
                return Source.Subscribe(observer);
            }
        }

        class ChunkedObservable<TChunkKey, TGroupKey, TElement> : IChunkedObservable<TChunkKey, TGroupKey, TElement>
        {
            public ChunkedObservable(ChunkGroup<TChunkKey, TGroupKey> key, IObservable<TElement> source)
            {
                Key = key;
                Source = source;
            }

            public ChunkGroup<TChunkKey, TGroupKey> Key { get; }

            IObservable<TElement> Source { get; }

            public IDisposable Subscribe(IObserver<TElement> observer)
            {
                return Source.Subscribe(observer);
            }
        }
    }
}
