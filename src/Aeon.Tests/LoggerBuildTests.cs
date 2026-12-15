using System;
using System.IO;
using System.Reactive.Linq;
using System.Xml;
using Aeon.Ephys;
using Aeon.Video;
using Bonsai;
using Bonsai.Expressions;
using Bonsai.Harp;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenCV.Net;

namespace Aeon.Tests
{
    [TestClass]
    public class LoggerBuildTests
    {
        const string LoggerWorkflowTemplate = """
            <WorkflowBuilder Version="2.9.0"
                             xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"
                             xmlns:rx="clr-namespace:Bonsai.Reactive;assembly=Bonsai.Core"
                             xmlns="https://bonsai-rx.org/2018/workflow">
              <Workflow>
                <Nodes>
                  <Expression xsi:type="WorkflowInput"><Name>Source1</Name></Expression>
                  <Expression xsi:type="Combinator"><Combinator xsi:type="StringProperty"><Value>data</Value></Combinator></Expression>
                  <Expression xsi:type="Combinator"><Combinator xsi:type="rx:Take"><rx:Count>1</rx:Count></Combinator></Expression>
                  <Expression xsi:type="rx:AsyncSubject"><Name>PathPrefix</Name></Expression>
                  <Expression xsi:type="Combinator"><Combinator xsi:type="IntProperty"><Value>1</Value></Combinator></Expression>
                  <Expression xsi:type="Combinator"><Combinator xsi:type="rx:Take"><rx:Count>1</rx:Count></Combinator></Expression>
                  <Expression xsi:type="rx:AsyncSubject"><Name>ChunkSize</Name></Expression>
                  <Expression xsi:type="IncludeWorkflow" Path="$path" />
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
            public override IObservable<T> Generate()
            {
                return Observable.Never<T>();
            }
        }

        static void AssertBuilds<TSource>(string path)
        {
            ExpressionBuilderGraph loggerWorkflow;
            using (var reader = XmlReader.Create(new StringReader(LoggerWorkflowTemplate.Replace("$path", path))))
            {
                reader.MoveToContent();
                loggerWorkflow = ((WorkflowBuilder)WorkflowBuilder.Serializer.Deserialize(reader)).Workflow;
            }

            var workflow = new ExpressionBuilderGraph();
            var sourceNode = workflow.Add(new CombinatorBuilder { Combinator = new ObservableSource<TSource>() });
            var loggerNode = workflow.Add(new GroupWorkflowBuilder(loggerWorkflow));
            var outputNode = workflow.Add(new WorkflowOutputBuilder());
            workflow.AddEdge(sourceNode, loggerNode, new ExpressionBuilderArgument());
            workflow.AddEdge(loggerNode, outputNode, new ExpressionBuilderArgument());
            Assert.IsNotNull(workflow.Build(), $"{path} failed to build for {typeof(TSource)}.");
        }

        static void AssertBuildsGroupedAndUngrouped<TElement>(string path)
        {
            AssertBuilds<TElement>(path);
            AssertBuilds<IGroupedObservable<int, TElement>>(path);
        }

        [TestMethod]
        public void Build_LogData_AcceptsGroupedAndUngroupedInput()
        {
            AssertBuildsGroupedAndUngrouped<Timestamped<string>>("Aeon.Acquisition:LogData.bonsai");
        }

        [TestMethod]
        public void Build_LogJson_AcceptsGroupedAndUngroupedInput()
        {
            AssertBuildsGroupedAndUngrouped<Timestamped<string>>("Aeon.Acquisition:LogJson.bonsai");
        }

        [TestMethod]
        public void Build_LogHarp_AcceptsGroupedAndUngroupedInput()
        {
            AssertBuildsGroupedAndUngrouped<HarpMessage>("Aeon.Acquisition:LogHarp.bonsai");
        }

        [TestMethod]
        public void Build_LogAudio_AcceptsGroupedAndUngroupedInput()
        {
            AssertBuildsGroupedAndUngrouped<Timestamped<Mat>>("Aeon.Acquisition:LogAudio.bonsai");
        }

        [TestMethod]
        public void Build_LogVideo_AcceptsGroupedAndUngroupedInput()
        {
            AssertBuildsGroupedAndUngrouped<Timestamped<VideoDataFrame>>("Aeon.Video:LogVideo.bonsai");
        }

        [TestMethod]
        public void Build_LogHarpDemux_AcceptsHarpMessages()
        {
            AssertBuilds<HarpMessage>("Aeon.Acquisition:LogHarpDemux.bonsai");
        }

        [TestMethod]
        public void Build_LogBinaryData_AcceptsIndexedWindows()
        {
            AssertBuilds<IObservable<Mat>>("Aeon.Acquisition:LogBinaryData.bonsai");
        }

        [TestMethod]
        public void Build_LogDataFrame_AcceptsIndexedWindows()
        {
            AssertBuilds<IObservable<EphysFrame>>("Aeon.Ephys:LogDataFrame.bonsai");
        }
    }
}
