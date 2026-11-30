using Aeon.Acquisition;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Reactive.Linq;

namespace Aeon.Tests
{
    [TestClass]
    public class GetDataPathTests
    {
        const string Commit = "0123456789abcdef0123456789abcdef01234567";
        const string DataPath = "data";
        const string FallbackPath = "devdata";

        static string Process(string experimentName, bool isClean)
        {
            var transform = new GetDataPath
            {
                DataPath = DataPath,
                FallbackPath = FallbackPath,
                ExperimentName = experimentName
            };

            var metadata = new RepositoryMetadata(Commit, "https://example.invalid/repository.git", isClean);
            return transform.Process(Observable.Return(metadata)).Wait();
        }

        [TestMethod]
        public void Process_CleanWithExperimentName_ReturnsExperimentFolder()
        {
            Assert.AreEqual(Path.Combine(DataPath, "social01"), Process("social01", isClean: true));
        }

        [TestMethod]
        public void Process_DirtyWithExperimentName_ReturnsNamedFallbackFolder()
        {
            Assert.AreEqual(Path.Combine(FallbackPath, "social01-0123456"), Process("social01", isClean: false));
        }

        [TestMethod]
        public void Process_CleanWithoutExperimentName_ReturnsCommitFallbackFolder()
        {
            // Without a configured experiment name a clean repository still goes to
            // the fallback directory, so an unconfigured rig never writes clean data.
            Assert.AreEqual(Path.Combine(FallbackPath, "0123456"), Process(null, isClean: true));
        }

        [TestMethod]
        public void Process_ExperimentNameWithSeparator_ThrowsInvalidOperation()
        {
            Assert.ThrowsExactly<InvalidOperationException>(() => Process("social01/test", isClean: true));
        }

        [TestMethod]
        public void Process_ExperimentNameParentFolder_ThrowsInvalidOperation()
        {
            Assert.ThrowsExactly<InvalidOperationException>(() => Process("..", isClean: true));
        }
    }
}
