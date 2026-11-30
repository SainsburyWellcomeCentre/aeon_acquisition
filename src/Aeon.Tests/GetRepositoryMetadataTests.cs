using Aeon.Acquisition;
using LibGit2Sharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Reactive.Linq;

namespace Aeon.Tests
{
    [TestClass]
    public class GetRepositoryMetadataTests
    {
        static readonly Signature Identity = new Signature(
            "test",
            "test@example.invalid",
            new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));

        string repositoryPath;

        [TestInitialize]
        public void CreateRepository()
        {
            repositoryPath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            Repository.Init(repositoryPath);
            using (var repo = new Repository(repositoryPath))
            {
                repo.Network.Remotes.Add("origin", "https://example.invalid/repository.git");
                File.WriteAllText(Path.Combine(repositoryPath, "file.txt"), "content");
                Commands.Stage(repo, "file.txt");
                repo.Commit("Initial commit", Identity, Identity);
            }
        }

        [TestCleanup]
        public void DeleteRepository()
        {
            try
            {
                foreach (var file in Directory.GetFiles(repositoryPath, "*", SearchOption.AllDirectories))
                {
                    File.SetAttributes(file, FileAttributes.Normal);
                }

                Directory.Delete(repositoryPath, recursive: true);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        RepositoryMetadata Process()
        {
            using (var repo = new Repository(repositoryPath))
            {
                return new GetRepositoryMetadata().Process(Observable.Return<IRepository>(repo)).Wait();
            }
        }

        [TestMethod]
        public void Process_UntaggedCleanTip_ReturnsCleanWithoutTag()
        {
            var metadata = Process();
            Assert.IsNull(metadata.Tag);
            Assert.IsTrue(metadata.IsClean);
        }

        [TestMethod]
        public void Process_CheckedOutBranch_ReturnsBranchName()
        {
            using (var repo = new Repository(repositoryPath))
            {
                Commands.Checkout(repo, repo.CreateBranch("experiment"));
            }

            Assert.AreEqual("experiment", Process().Branch);
        }

        [TestMethod]
        public void Process_DetachedHead_ReturnsNoBranch()
        {
            using (var repo = new Repository(repositoryPath))
            {
                Commands.Checkout(repo, repo.Head.Tip);
            }

            Assert.IsNull(Process().Branch);
        }

        [TestMethod]
        public void Process_AnnotatedTagAtTip_ReturnsTagName()
        {
            // An annotated tag points to a tag object rather than to the commit,
            // so the tag must still be matched to the tip it annotates.
            using (var repo = new Repository(repositoryPath))
            {
                repo.ApplyTag("experiment.1", Identity, "Annotated tag");
            }

            Assert.AreEqual("experiment.1", Process().Tag);
        }

        [TestMethod]
        public void Process_UntrackedFile_ReturnsNotClean()
        {
            // An untracked file sends the data to the fallback path, so it must
            // also count as an uncommitted change here.
            File.WriteAllText(Path.Combine(repositoryPath, "untracked.txt"), "content");
            Assert.IsFalse(Process().IsClean);
        }

        [TestMethod]
        public void Process_ModifiedFile_ReturnsNotClean()
        {
            File.WriteAllText(Path.Combine(repositoryPath, "file.txt"), "modified");
            Assert.IsFalse(Process().IsClean);
        }
    }
}
