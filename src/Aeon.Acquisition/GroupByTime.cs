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
    [Combinator]
    [Description("Groups Harp time-series in whole hour chunks of fixed size.")]
    [WorkflowElementCategory(ElementCategory.Combinator)]
    public class GroupByTime
    {
        public GroupByTime()
        {
            ChunkSize = 1;
        }

        // The default real-time reference is universal unix time in total seconds from 1904
        internal static readonly DateTime ReferenceTime = new(1904, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        [Description("The size of each chunk, in whole hours.")]
        public int ChunkSize { get; set; }

        [XmlIgnore]
        [Description("The relative time at which each group will close following the end of the chunk.")]
        public TimeSpan? ClosingDuration { get; set; }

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

        public IObservable<IChunkedObservable<DateTime, Timestamped<TSource>>> Process<TSource>(IObservable<Timestamped<TSource>> source)
            => Process(source, value => value.Seconds, value => value, heartbeats: null);

        public IObservable<IChunkedObservable<DateTime, HarpMessage>> Process(IObservable<HarpMessage> source)
            => Process(source, value => value.GetTimestamp(), value => value, heartbeats: null);

        public IObservable<IChunkedObservable<DateTime, Timestamped<TSource>>> Process<TSource>(IObservable<Tuple<TSource, double>> source)
            => Process(source, value => value.Item2, value => Timestamped.Create(value.Item1, value.Item2), heartbeats: null);

        public IObservable<IChunkedObservable<DateTime, Timestamped<TSource>>> Process<TSource>(
            IObservable<Timestamped<TSource>> source,
            IObservable<HarpMessage> heartbeats)
            => Process(source, value => value.Seconds, value => value, heartbeats);

        public IObservable<IChunkedObservable<DateTime, HarpMessage>> Process(
            IObservable<HarpMessage> source,
            IObservable<HarpMessage> heartbeats)
            => Process(source, value => value.GetTimestamp(), value => value, heartbeats);

        public IObservable<IChunkedObservable<DateTime, Timestamped<TSource>>> Process<TSource>(
            IObservable<Tuple<TSource, double>> source,
            IObservable<HarpMessage> heartbeats)
            => Process(source, value => value.Item2, value => Timestamped.Create(value.Item1, value.Item2), heartbeats);

        public IObservable<IChunkedObservable<DateTime, TKey, Timestamped<TSource>>> Process<TKey, TSource>(
            IObservable<IGroupedObservable<TKey, Timestamped<TSource>>> source)
            => ChunkGroups(source, value => value.Seconds, value => value, heartbeats: null);

        public IObservable<IChunkedObservable<DateTime, TKey, HarpMessage>> Process<TKey>(
            IObservable<IGroupedObservable<TKey, HarpMessage>> source)
            => ChunkGroups(source, value => value.GetTimestamp(), value => value, heartbeats: null);

        public IObservable<IChunkedObservable<DateTime, TKey, Timestamped<TSource>>> Process<TKey, TSource>(
            IObservable<IGroupedObservable<TKey, Tuple<TSource, double>>> source)
            => ChunkGroups(source, value => value.Item2, value => Timestamped.Create(value.Item1, value.Item2), heartbeats: null);

        public IObservable<IChunkedObservable<DateTime, TKey, Timestamped<TSource>>> Process<TKey, TSource>(
            IObservable<IGroupedObservable<TKey, Timestamped<TSource>>> source,
            IObservable<HarpMessage> heartbeats)
            => ChunkGroups(source, value => value.Seconds, value => value, heartbeats);

        public IObservable<IChunkedObservable<DateTime, TKey, HarpMessage>> Process<TKey>(
            IObservable<IGroupedObservable<TKey, HarpMessage>> source,
            IObservable<HarpMessage> heartbeats)
            => ChunkGroups(source, value => value.GetTimestamp(), value => value, heartbeats);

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
