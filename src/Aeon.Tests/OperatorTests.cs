using Aeon.Acquisition;
using Aeon.Environment;
using Aeon.Ephys;
using Aeon.Foraging;
using Aeon.Tether.Translation;
using Aeon.Video;
using Aeon.Vision;
using Aeon.Vision.Sleap;
using Bonsai;
using Bonsai.Expressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Xml;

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
        public void Build_EphysAcquisition()
        {
            // EphysAcquisition declares the subjects and supplies the headstage input, so
            // building it builds every ephys workflow it includes. Its input needs a source
            // of configurations to build.
            var workflow = new ExpressionBuilderGraph();
            AddEphysAcquisition(workflow);
            Assert.IsNotNull(workflow.Build());
        }

        [TestMethod]
        public void Build_EphysMonitor()
        {
            // The monitor subscribes to subjects declared by EphysAcquisition, so the test
            // includes both side by side, as a rig workflow would include them.
            var workflow = new ExpressionBuilderGraph();
            AddEphysAcquisition(workflow);
            workflow.Add(new IncludeWorkflowBuilder { Path = "Aeon.Ephys:EphysMonitor.bonsai" });
            Assert.IsNotNull(workflow.Build());
        }

        [TestMethod]
        public void Load_EphysAcquisitionReadsNoFile()
        {
            // The rig reads its own configuration file and passes the configuration in.
            // EphysAcquisition must take it as an input and never read the file itself.
            var ephys = Assembly.Load("Aeon.Ephys");
            WorkflowBuilder workflowBuilder;
            using (var workflowStream = ephys.GetManifestResourceStream("Aeon.Ephys.EphysAcquisition.bonsai"))
            using (var reader = XmlReader.Create(workflowStream))
            {
                reader.MoveToContent();
                workflowBuilder = (WorkflowBuilder)WorkflowBuilder.Serializer.Deserialize(reader);
            }

            Assert.IsTrue(
                workflowBuilder.Workflow.Any(node => ExpressionBuilder.Unwrap(node.Value) is WorkflowInputBuilder),
                "EphysAcquisition has no top-level workflow input.");

            foreach (var element in GetWorkflowElements(workflowBuilder.Workflow))
            {
                Assert.AreNotEqual(
                    "ReadAllText",
                    element.GetType().Name,
                    "EphysAcquisition reads a file.");
                if (element is ExternalizedMappingBuilder mapping)
                {
                    foreach (var property in mapping.ExternalizedProperties)
                    {
                        Assert.AreNotEqual(
                            nameof(EphysConfiguration) + "Path",
                            property.DisplayName ?? property.Name,
                            "EphysAcquisition externalises a configuration path.");
                    }
                }
            }
        }

        static void AddEphysAcquisition(ExpressionBuilderGraph workflow)
        {
            var configuration = workflow.Add(new CombinatorBuilder { Combinator = new EphysConfiguration() });
            var acquisition = workflow.Add(new IncludeWorkflowBuilder { Path = "Aeon.Ephys:EphysAcquisition.bonsai" });
            workflow.AddEdge(configuration, acquisition, new ExpressionBuilderArgument());
        }

        static IEnumerable<object> GetWorkflowElements(ExpressionBuilderGraph workflow)
        {
            foreach (var node in workflow)
            {
                var element = ExpressionBuilder.GetWorkflowElement(node.Value);
                yield return element;
                if (element is WorkflowExpressionBuilder nested)
                {
                    foreach (var nestedElement in GetWorkflowElements(nested.Workflow))
                    {
                        yield return nestedElement;
                    }
                }
            }
        }
    }
}
