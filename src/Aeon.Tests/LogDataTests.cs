using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Threading;
using System.Xml;
using Bonsai;
using Bonsai.Expressions;
using Bonsai.Harp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Aeon.Tests
{
    [TestClass]
    public class LogDataTests
    {
        const string LogName = "Log";
        static readonly double FirstHourSeconds = (new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) - new DateTime(1904, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
        static readonly TimeSpan FileTimeout = TimeSpan.FromSeconds(10);

        const string LoggerWorkflowTemplate = """
            <WorkflowBuilder Version="2.9.0"
                             xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"
                             xmlns:rx="clr-namespace:Bonsai.Reactive;assembly=Bonsai.Core"
                             xmlns="https://bonsai-rx.org/2018/workflow">
              <Workflow>
                <Nodes>
                  <Expression xsi:type="WorkflowInput"><Name>Source1</Name></Expression>
                  <Expression xsi:type="Combinator"><Combinator xsi:type="StringProperty"><Value>$pathPrefix</Value></Combinator></Expression>
                  <Expression xsi:type="Combinator"><Combinator xsi:type="rx:Take"><rx:Count>1</rx:Count></Combinator></Expression>
                  <Expression xsi:type="rx:AsyncSubject"><Name>PathPrefix</Name></Expression>
                  <Expression xsi:type="Combinator"><Combinator xsi:type="IntProperty"><Value>1</Value></Combinator></Expression>
                  <Expression xsi:type="Combinator"><Combinator xsi:type="rx:Take"><rx:Count>1</rx:Count></Combinator></Expression>
                  <Expression xsi:type="rx:AsyncSubject"><Name>ChunkSize</Name></Expression>
                  <Expression xsi:type="IncludeWorkflow" Path="Aeon.Acquisition:LogData.bonsai">
                    <LogName>Log</LogName>
                    <Selector>Value</Selector>
                  </Expression>
                  <Expression xsi:type="WorkflowOutput" />
                </Nodes>
                <Edges>
                  <Edge From="1" To="2" Label="Source1" />
                  <Edge From="2" To="3" Label="Source1" />
                  <Edge From="4" To="5" Label="Source1" />
                  <Edge From="5" To="6" Label="Source1" />
                  <Edge From="0" To="7" Label="Source1" />
                  <Edge From="7" To="8" Label="Source1" />
                </Edges>
              </Workflow>
            </WorkflowBuilder>
            """;

        sealed class ObservableSource<T> : Source<T>
        {
            readonly IObservable<T> source;

            public ObservableSource(IObservable<T> source)
            {
                this.source = source;
            }

            public override IObservable<T> Generate()
            {
                return source;
            }
        }

        static IObservable<System.Reactive.Unit> BuildLogger<TSource>(IObservable<TSource> source, string pathPrefix)
        {
            ExpressionBuilderGraph loggerWorkflow;
            using (var reader = XmlReader.Create(new StringReader(LoggerWorkflowTemplate.Replace("$pathPrefix", pathPrefix))))
            {
                reader.MoveToContent();
                loggerWorkflow = ((WorkflowBuilder)WorkflowBuilder.Serializer.Deserialize(reader)).Workflow;
            }

            var workflow = new ExpressionBuilderGraph();
            var sourceNode = workflow.Add(new CombinatorBuilder { Combinator = new ObservableSource<TSource>(source) });
            var loggerNode = workflow.Add(new GroupWorkflowBuilder(loggerWorkflow));
            var outputNode = workflow.Add(new WorkflowOutputBuilder());
            workflow.AddEdge(sourceNode, loggerNode, new ExpressionBuilderArgument());
            workflow.AddEdge(loggerNode, outputNode, new ExpressionBuilderArgument());
            return workflow.BuildObservable();
        }

        static Timestamped<string> CreateSample(int group, int chunk, int sample)
        {
            return Timestamped.Create($"{group}:{chunk}:{sample}", FirstHourSeconds + chunk * 3600 + sample);
        }

        static string GetChunkPath(string pathPrefix, int? group, int chunk)
        {
            var name = group.HasValue ? $"{LogName}_{group.GetValueOrDefault()}" : LogName;
            return Path.Combine(pathPrefix, LogName, $"{name}_2026-01-01T{chunk:00}0000Z.csv");
        }

        static string[] GetExpectedLines(int group, int chunk, int samplesPerChunk)
        {
            return new[] { "Value" }.Concat(Enumerable.Range(0, samplesPerChunk).Select(sample => $"{group}:{chunk}:{sample}")).ToArray();
        }

        static string[] ReadLinesWhenComplete(string path, int expectedLineCount)
        {
            var stopwatch = Stopwatch.StartNew();
            var lines = Array.Empty<string>();
            while (stopwatch.Elapsed < FileTimeout)
            {
                if (File.Exists(path))
                {
                    try
                    {
                        lines = File.ReadAllLines(path);
                        if (lines.Length >= expectedLineCount)
                        {
                            return lines;
                        }
                    }
                    catch (IOException)
                    {
                    }
                }

                Thread.Sleep(50);
            }

            return lines;
        }

        static string CreateTemporaryFolder()
        {
            var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            Directory.CreateDirectory(path);
            return path;
        }

        static void DeleteTemporaryFolder(string path)
        {
            var stopwatch = Stopwatch.StartNew();
            while (true)
            {
                try
                {
                    Directory.Delete(path, recursive: true);
                    return;
                }
                catch (IOException) when (stopwatch.Elapsed < FileTimeout)
                {
                    Thread.Sleep(50);
                }
            }
        }

        static void AssertChunkFiles(string pathPrefix, int groups, int chunks, int samplesPerChunk, bool grouped)
        {
            for (int group = 0; group < groups; group++)
            {
                for (int chunk = 0; chunk < chunks; chunk++)
                {
                    var expected = GetExpectedLines(group, chunk, samplesPerChunk);
                    var lines = ReadLinesWhenComplete(GetChunkPath(pathPrefix, grouped ? group : null, chunk), expected.Length);
                    Assert.AreSequenceEqual(expected, lines);
                }
            }

            Assert.HasCount(groups * chunks, Directory.GetFiles(pathPrefix, "*", SearchOption.AllDirectories));
        }

        [TestMethod]
        public void LogData_UngroupedSequence_WritesOneFilePerChunk()
        {
            const int Chunks = 3;
            const int SamplesPerChunk = 4;
            var pathPrefix = CreateTemporaryFolder();
            try
            {
                var source = new Subject<Timestamped<string>>();
                var completed = false;
                using (BuildLogger(source, pathPrefix).Subscribe(_ => { }, () => completed = true))
                {
                    for (int chunk = 0; chunk < Chunks; chunk++)
                    {
                        for (int sample = 0; sample < SamplesPerChunk; sample++)
                        {
                            source.OnNext(CreateSample(0, chunk, sample));
                        }
                    }
                    source.OnCompleted();
                }

                Assert.IsTrue(completed);
                AssertChunkFiles(pathPrefix, 1, Chunks, SamplesPerChunk, grouped: false);
            }
            finally
            {
                DeleteTemporaryFolder(pathPrefix);
            }
        }

        [TestMethod]
        public void LogData_GroupedSequence_WritesOneFilePerGroupAndChunk()
        {
            const int Groups = 3;
            const int Chunks = 2;
            const int SamplesPerChunk = 4;
            var pathPrefix = CreateTemporaryFolder();
            try
            {
                var subjects = Enumerable.Range(0, Groups).Select(_ => new Subject<Timestamped<string>>()).ToArray();
                var source = subjects.Select((subject, group) => subject.GroupBy(_ => group)).Merge();
                var completed = false;
                using (BuildLogger(source, pathPrefix).Subscribe(_ => { }, () => completed = true))
                {
                    for (int chunk = 0; chunk < Chunks; chunk++)
                    {
                        for (int sample = 0; sample < SamplesPerChunk; sample++)
                        {
                            for (int group = 0; group < Groups; group++)
                            {
                                subjects[group].OnNext(CreateSample(group, chunk, sample));
                            }
                        }
                    }

                    foreach (var subject in subjects)
                    {
                        subject.OnCompleted();
                    }
                }

                Assert.IsTrue(completed);
                AssertChunkFiles(pathPrefix, Groups, Chunks, SamplesPerChunk, grouped: true);
            }
            finally
            {
                DeleteTemporaryFolder(pathPrefix);
            }
        }

        [TestMethod]
        public void LogData_GroupsOnSeparateThreads_WritesEachChunkToItsOwnFile()
        {
            const int Groups = 8;
            const int Chunks = 5;
            const int SamplesPerChunk = 4;
            var pathPrefix = CreateTemporaryFolder();
            try
            {
                var subjects = Enumerable.Range(0, Groups).Select(_ => new Subject<Timestamped<string>>()).ToArray();
                var source = subjects.Select((subject, group) => subject.GroupBy(_ => group)).Merge();
                var error = default(Exception);
                var completed = false;
                using (BuildLogger(source, pathPrefix).Subscribe(_ => { }, ex => error = ex, () => completed = true))
                using (var barrier = new Barrier(Groups))
                {
                    var threads = Enumerable.Range(0, Groups).Select(group => new Thread(() =>
                    {
                        for (int chunk = 0; chunk < Chunks; chunk++)
                        {
                            barrier.SignalAndWait();
                            for (int sample = 0; sample < SamplesPerChunk; sample++)
                            {
                                subjects[group].OnNext(CreateSample(group, chunk, sample));
                            }
                        }
                        subjects[group].OnCompleted();
                    })).ToArray();

                    foreach (var thread in threads)
                    {
                        thread.Start();
                    }

                    foreach (var thread in threads)
                    {
                        thread.Join();
                    }
                }

                Assert.IsNull(error);
                Assert.IsTrue(completed);
                AssertChunkFiles(pathPrefix, Groups, Chunks, SamplesPerChunk, grouped: true);
            }
            finally
            {
                DeleteTemporaryFolder(pathPrefix);
            }
        }
    }
}
