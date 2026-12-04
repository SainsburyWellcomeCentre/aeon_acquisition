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
        public void Process_CleanTip_ReturnsCommitUrlAndClean()
        {
            string tipSha;
            using (var repo = new Repository(repositoryPath))
            {
                tipSha = repo.Head.Tip.Sha;
            }

            var metadata = Process();
            Assert.AreEqual(tipSha, metadata.Commit);
            Assert.AreEqual("https://example.invalid/repository.git", metadata.Url);
            Assert.IsTrue(metadata.IsClean);
        }

        [TestMethod]
        public void Process_IgnoredFile_ReturnsClean()
        {
            // Experiment configuration files are kept out of the repository with an
            // ignore rule, so an ignored file must not count as an uncommitted change.
            using (var repo = new Repository(repositoryPath))
            {
                File.WriteAllText(Path.Combine(repositoryPath, ".gitignore"), "*.local.yml");
                Commands.Stage(repo, ".gitignore");
                repo.Commit("Ignore local configuration", Identity, Identity);
            }

            File.WriteAllText(Path.Combine(repositoryPath, "experiment.local.yml"), "experimentName: social01");
            Assert.IsTrue(Process().IsClean);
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
