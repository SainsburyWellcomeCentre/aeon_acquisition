using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reactive.Linq;
using System.Threading.Tasks;
using Aeon.Ephys;
using Apache.Arrow;
using Apache.Arrow.Compression;
using Apache.Arrow.Ipc;
using Bonsai;
using Bonsai.Expressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenCV.Net;
using OpenEphys.Onix1;

namespace Aeon.Tests
{
    // Probe data frames carry OpenCV matrices, whose native library ships only in a Windows
    // runtime package, so the Linux build filters these platform-dependent tests out.
    [TestClass, TestCategory("PlatformDependent")]
    public class LogDataFrameTests
    {
        const int Channels = 384;
        const int SamplesPerFrame = 30;
        const int FramesPerWindow = 4;
        const int Windows = 2;
        static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

        [Combinator]
        class FrameSource
        {
            public IObservable<NeuropixelsV2DataFrame> Process()
            {
                return Enumerable.Range(0, FramesPerWindow * Windows).Select(CreateFrame).ToObservable();
            }
        }

        [Combinator]
        class PathPrefixSource
        {
            public string? Value { get; set; }

            public IObservable<string?> Process()
            {
                return Observable.Return(Value);
            }
        }

        static ulong GetClock(int frame, int sample)
        {
            return (ulong)(frame * SamplesPerFrame + sample);
        }

        static ushort GetAmplifierValue(int channel, ulong clock)
        {
            return (ushort)((channel * 7 + (int)clock) % ushort.MaxValue);
        }

        static NeuropixelsV2DataFrame CreateFrame(int frame)
        {
            var clock = new ulong[SamplesPerFrame];
            var hubClock = new ulong[SamplesPerFrame];
            var amplifierData = new ushort[Channels, SamplesPerFrame];
            for (int sample = 0; sample < SamplesPerFrame; sample++)
            {
                clock[sample] = GetClock(frame, sample);
                hubClock[sample] = 2 * clock[sample];
                for (int channel = 0; channel < Channels; channel++)
                {
                    amplifierData[channel, sample] = GetAmplifierValue(channel, clock[sample]);
                }
            }

            return new NeuropixelsV2DataFrame(clock, hubClock, Mat.FromArray(amplifierData));
        }

        static async Task<string[]> LogFramesAsync(string directory)
        {
            var workflow = new ExpressionBuilderGraph();
            var pathSource = workflow.Add(new CombinatorBuilder { Combinator = new PathPrefixSource { Value = directory } });
            var pathPrefix = workflow.Add(new Bonsai.Reactive.BehaviorSubject { Name = "PathPrefix" });
            var frames = workflow.Add(new CombinatorBuilder { Combinator = new FrameSource() });
            var ephysFrames = workflow.Add(new CombinatorBuilder { Combinator = new ConvertToEphysFrame() });
            var windows = workflow.Add(new CombinatorBuilder
            {
                Combinator = new Bonsai.Reactive.WindowCount { Count = FramesPerWindow }
            });
            var logger = workflow.Add(new IncludeWorkflowBuilder { Path = "Aeon.Ephys:LogDataFrame.bonsai" });
            var output = workflow.Add(new WorkflowOutputBuilder());
            workflow.AddEdge(pathSource, pathPrefix, new ExpressionBuilderArgument());
            workflow.AddEdge(frames, ephysFrames, new ExpressionBuilderArgument());
            workflow.AddEdge(ephysFrames, windows, new ExpressionBuilderArgument());
            workflow.AddEdge(windows, logger, new ExpressionBuilderArgument());
            workflow.AddEdge(logger, output, new ExpressionBuilderArgument());

            var logged = await workflow.BuildObservable<BufferedDataFrame>().ToList();
            Assert.AreEqual(FramesPerWindow * Windows, logged.Count);

            // Buffered writes create and close each file on a background thread, so the files
            // may not exist yet when the workflow completes.
            var deadline = DateTime.UtcNow + Timeout;
            string[] files;
            while ((files = Directory.GetFiles(directory, "*.arrow", SearchOption.AllDirectories)).Length < Windows &&
                   DateTime.UtcNow < deadline)
            {
                await Task.Delay(100);
            }

            return files.OrderBy(path => path, StringComparer.Ordinal).ToArray();
        }

        static async Task<List<RecordBatch>> ReadBatchesAsync(string path, bool decompress = true)
        {
            // The footer is written when the background writer closes the file, which may happen
            // after the file first appears.
            var deadline = DateTime.UtcNow + Timeout;
            while (true)
            {
                try
                {
                    using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                    using var reader = decompress
                        ? new ArrowFileReader(stream, new CompressionCodecFactory())
                        : new ArrowFileReader(stream);
                    var count = await reader.RecordBatchCountAsync();
                    var batches = new List<RecordBatch>(count);
                    for (int i = 0; i < count; i++)
                    {
                        batches.Add(await reader.ReadRecordBatchAsync(i));
                    }

                    return batches;
                }
                catch (Exception ex) when (ex is IOException or InvalidDataException && DateTime.UtcNow < deadline)
                {
                    await Task.Delay(100);
                }
            }
        }

        static ulong[] ReadUInt64Column(IEnumerable<RecordBatch> batches, string name)
        {
            return batches.SelectMany(batch => ((UInt64Array)batch.Column(name)).Values.ToArray()).ToArray();
        }

        static ushort[] ReadUInt16Column(IEnumerable<RecordBatch> batches, string name)
        {
            return batches.SelectMany(batch => ((UInt16Array)batch.Column(name)).Values.ToArray()).ToArray();
        }

        static string CreateTemporaryDirectory()
        {
            var directory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            Directory.CreateDirectory(directory);
            return directory;
        }

        static void DeleteTemporaryDirectory(string directory)
        {
            try { Directory.Delete(directory, recursive: true); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        [TestMethod]
        public async Task WritesOneFilePerWindow()
        {
            // Each window of frames goes to its own file, numbered by window index.
            var directory = CreateTemporaryDirectory();
            try
            {
                var files = await LogFramesAsync(directory);
                Assert.AreEqual(
                    string.Join(", ", Enumerable.Range(0, Windows).Select(index => $"Data_{index}.arrow")),
                    string.Join(", ", files.Select(Path.GetFileName)));
            }
            finally
            {
                DeleteTemporaryDirectory(directory);
            }
        }

        [TestMethod]
        public async Task FramesReadBackUnchanged()
        {
            // Reading every file back in window order recovers the clocks and the amplifier
            // samples of every channel, one row per sample.
            var directory = CreateTemporaryDirectory();
            try
            {
                var files = await LogFramesAsync(directory);
                var batches = new List<RecordBatch>();
                foreach (var file in files)
                {
                    batches.AddRange(await ReadBatchesAsync(file));
                }

                var expectedClock = Enumerable.Range(0, FramesPerWindow * Windows)
                    .SelectMany(frame => Enumerable.Range(0, SamplesPerFrame).Select(sample => GetClock(frame, sample)))
                    .ToArray();
                var clock = ReadUInt64Column(batches, nameof(NeuropixelsV2DataFrame.Clock));
                CollectionAssert.AreEqual(expectedClock, clock);
                CollectionAssert.AreEqual(
                    expectedClock.Select(value => 2 * value).ToArray(),
                    ReadUInt64Column(batches, nameof(NeuropixelsV2DataFrame.HubClock)));
                for (int channel = 0; channel < Channels; channel++)
                {
                    CollectionAssert.AreEqual(
                        expectedClock.Select(value => GetAmplifierValue(channel, value)).ToArray(),
                        ReadUInt16Column(batches, $"{nameof(NeuropixelsV2DataFrame.AmplifierData)}{channel}"),
                        $"Channel {channel}");
                }
            }
            finally
            {
                DeleteTemporaryDirectory(directory);
            }
        }

        [TestMethod]
        public async Task CompressesByDefault()
        {
            // Without a decompression codec the record batches cannot be read, which shows the
            // default writes compressed batches.
            var directory = CreateTemporaryDirectory();
            try
            {
                var files = await LogFramesAsync(directory);
                await ReadBatchesAsync(files[0]);
                var exception = await Assert.ThrowsAsync<Exception>(() => ReadBatchesAsync(files[0], decompress: false));
                StringAssert.Contains(exception.Message, "compressed with codec ZSTD");
            }
            finally
            {
                DeleteTemporaryDirectory(directory);
            }
        }
    }
}
