﻿using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json.Linq;

namespace Aeon.Tests
{
    [TestClass]
    public class WorkflowDependencyTests
    {
        static readonly XNamespace Xsi = "http://www.w3.org/2001/XMLSchema-instance";

        static string FindRepositoryRoot()
        {
            var directory = new DirectoryInfo(Path.GetDirectoryName(typeof(WorkflowDependencyTests).Assembly.Location));
            while (directory != null && !File.Exists(Path.Combine(directory.FullName, "Aeon.Acquisition.sln")))
            {
                directory = directory.Parent;
            }

            return directory?.FullName ?? throw new InvalidOperationException(
                "The repository root could not be found above the test output folder.");
        }

        public static IEnumerable<object[]> Packages
        {
            get
            {
                var sourceFolder = Path.Combine(FindRepositoryRoot(), "src");
                return Directory.GetDirectories(sourceFolder)
                    .Select(Path.GetFileName)
                    .Where(name => name != "Aeon.Tests" &&
                                   File.Exists(Path.Combine(sourceFolder, name, name + ".csproj")))
                    .OrderBy(name => name, StringComparer.Ordinal)
                    .Select(name => new object[] { name });
            }
        }

        static HashSet<string> GetDependencyAssemblies(string package)
        {
            var assetsPath = Path.Combine(FindRepositoryRoot(), "artifacts", "obj", package, "project.assets.json");
            var assets = JObject.Parse(File.ReadAllText(assetsPath));
            var assemblies = assets.SelectTokens("targets.*.*.runtime")
                .SelectMany(files => ((JObject)files).Properties())
                .Where(file => Path.GetExtension(file.Name) == ".dll")
                .Select(file => Path.GetFileNameWithoutExtension(file.Name));
            return new HashSet<string>(assemblies, StringComparer.OrdinalIgnoreCase) { package };
        }

        static bool IsFrameworkAssembly(string name)
        {
            return File.Exists(Path.Combine(RuntimeEnvironment.GetRuntimeDirectory(), name + ".dll"));
        }

        static IEnumerable<string> GetReferencedAssemblies(Stream workflow)
        {
            var document = XDocument.Load(workflow);
            var typeAssemblies = document.Root.Attributes()
                .Where(attribute => attribute.IsNamespaceDeclaration)
                .SelectMany(attribute => attribute.Value.Split(';'))
                .Where(part => part.StartsWith("assembly=", StringComparison.Ordinal))
                .Select(part => new AssemblyName(part.Substring("assembly=".Length)).Name);
            var includeAssemblies = document.Descendants()
                .Where(element => (string?)element.Attribute(Xsi + "type") == "IncludeWorkflow")
                .Select(element => (string)element.Attribute("Path"))
                .Where(path => !Path.IsPathRooted(path) && path.Contains(':'))
                .Select(path => path.Substring(0, path.IndexOf(':')));
            return typeAssemblies.Concat(includeAssemblies);
        }

        [TestMethod]
        [DynamicData(nameof(Packages))]
        public void EmbeddedWorkflowsUseDeclaredDependencies(string package)
        {
            // An assembly that only another package brings in is present in the test output, so
            // the workflow load tests cannot detect it. It fails to load on a rig that installs
            // this package alone.
            var dependencies = GetDependencyAssemblies(package);
            var assembly = Assembly.Load(package);
            var missing = new List<string>();
            foreach (var resource in assembly.GetManifestResourceNames().Where(name => name.EndsWith(".bonsai")))
            {
                using var stream = assembly.GetManifestResourceStream(resource);
                foreach (var reference in GetReferencedAssemblies(stream).Distinct())
                {
                    if (!dependencies.Contains(reference) && !IsFrameworkAssembly(reference))
                    {
                        missing.Add($"{resource} uses {reference}");
                    }
                }
            }

            Assert.AreEqual(
                0,
                missing.Count,
                $"{package} does not depend on assemblies its workflows use:{System.Environment.NewLine}" +
                string.Join(System.Environment.NewLine, missing));
        }
    }
}
