using Aeon.Acquisition;
using Aeon.Environment;
using Aeon.Ephys;
using Aeon.Foraging;
using Aeon.Tether.Translation;
using Aeon.Video;
using Aeon.Vision;
using Aeon.Vision.Sleap;
using Bonsai.Expressions;
using Bonsai.Harp;
using Bonsai.Reactive;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenEphys.Onix1;
using System.Reflection;

namespace Aeon.Tests
{
    [TestClass]
    public class OperatorTests
    {
        [TestMethod]
        public void Load_Workflows()
        {
            var acquisition = typeof(GroupByTime).Assembly;
            var environment = typeof(EnvironmentState).Assembly;
            var foraging = typeof(WheelDisplacement).Assembly;
            var vision = typeof(DistanceFromPoint).Assembly;
            var sleap = typeof(FormatPose).Assembly;
            var ephys = Assembly.Load("Aeon.Ephys");
            var commutation = Assembly.Load("Aeon.Tether.Commutation");
            var translation = typeof(OptimalDrivePosition).Assembly;
            var video = typeof(VideoDataFrame).Assembly;
            AssertWorkflow.CanLoadEmbeddedResources(acquisition);
            AssertWorkflow.CanLoadEmbeddedResources(environment);
            AssertWorkflow.CanLoadEmbeddedResources(foraging);
            AssertWorkflow.CanLoadEmbeddedResources(vision);
            AssertWorkflow.CanLoadEmbeddedResources(sleap);
            AssertWorkflow.CanLoadEmbeddedResources(ephys);
            AssertWorkflow.CanLoadEmbeddedResources(commutation);
            AssertWorkflow.CanLoadEmbeddedResources(translation);
            AssertWorkflow.CanLoadEmbeddedResources(video);
        }

        [TestMethod]
        public void Build_NeuropixelsV2e()
        {
            AssertCanBuildIncludedWorkflow(
                "Aeon.Ephys:NeuropixelsV2e.bonsai",
                new NeuropixelsV2eConfiguration(),
                new BehaviorSubject<OnixContextTask> { Name = "EphysContext" },
                new AsyncSubject<int> { Name = "ReadBufferSize" },
                new PublishSubject<EphysFrame> { Name = "ProbeA" },
                new PublishSubject<EphysFrame> { Name = "ProbeB" },
                new PublishSubject<Bno055DataFrame> { Name = "HeadstageBno055" });
        }

        [TestMethod]
        public void Build_NeuropixelsV2eBeta()
        {
            AssertCanBuildIncludedWorkflow(
                "Aeon.Ephys:NeuropixelsV2eBeta.bonsai",
                new NeuropixelsV2eBetaConfiguration(),
                new BehaviorSubject<OnixContextTask> { Name = "EphysContext" },
                new AsyncSubject<int> { Name = "ReadBufferSize" },
                new PublishSubject<EphysFrame> { Name = "ProbeA" },
                new PublishSubject<EphysFrame> { Name = "ProbeB" },
                new PublishSubject<Bno055DataFrame> { Name = "HeadstageBno055" });
        }

        [TestMethod]
        public void Build_Headstage64()
        {
            AssertCanBuildIncludedWorkflow(
                "Aeon.Ephys:Headstage64.bonsai",
                new Headstage64Configuration(),
                new BehaviorSubject<OnixContextTask> { Name = "EphysContext" },
                new AsyncSubject<int> { Name = "ReadBufferSize" },
                new PublishSubject<EphysFrame> { Name = "ProbeA" },
                new PublishSubject<Bno055DataFrame> { Name = "HeadstageBno055" });
        }

        [TestMethod]
        public void Build_OnixDeviceMonitor()
        {
            AssertCanBuildIncludedWorkflow(
                "Aeon.Ephys:OnixDeviceMonitor.bonsai",
                null,
                new PublishSubject<Timestamped<HarpSyncInputDataFrame>> { Name = "OnixHarpSync" },
                new PublishSubject<MemoryMonitorDataFrame> { Name = "OnixMemoryUsage" });
        }

        static void AssertCanBuildIncludedWorkflow(string path, object? source, params ExpressionBuilder[] subjects)
        {
            // The ephys workflows use subjects they do not declare. The test declares
            // those subjects and includes the workflow beside them, as a rig workflow would.
            var workflow = new ExpressionBuilderGraph();
            foreach (var subject in subjects)
            {
                workflow.Add(subject);
            }

            var include = workflow.Add(new IncludeWorkflowBuilder { Path = path });
            if (source != null)
            {
                var input = workflow.Add(new CombinatorBuilder { Combinator = source });
                workflow.AddEdge(input, include, new ExpressionBuilderArgument());
            }

            Assert.IsNotNull(workflow.Build(), $"Included workflow {path} failed to build.");
        }
    }
}
