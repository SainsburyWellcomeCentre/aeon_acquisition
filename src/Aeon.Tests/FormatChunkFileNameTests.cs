using System;
using System.IO;
using System.Reactive.Linq;
using Aeon.Acquisition;
using Bonsai;
using Bonsai.Expressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Aeon.Tests
{
    [TestClass]
    public class FormatChunkFileNameTests
    {
        const string PathPrefix = "data";
        static readonly DateTime ChunkStart = new(2026, 1, 1, 1, 0, 0, DateTimeKind.Utc);

        static FormatChunkFileName CreateOperator(string groupKeyFormat = null)
        {
            return new FormatChunkFileName
            {
                PathPrefix = PathPrefix,
                LogName = "Log",
                Extension = "csv",
                GroupKeyFormat = groupKeyFormat
            };
        }

        [TestMethod]
        public void Process_DateTime_FormatsPathInNameFolder()
        {
            var result = CreateOperator().Process(Observable.Return(ChunkStart)).Wait();
            Assert.AreEqual(Path.Combine(PathPrefix, "Log", "Log_2026-01-01T010000Z.csv"), result);
        }

        [TestMethod]
        public void Process_GroupedTime_IncludesGroupKey()
        {
            var result = CreateOperator().Process(Observable.Return(new ChunkGroup<DateTime, int>(ChunkStart, 3))).Wait();
            Assert.AreEqual(Path.Combine(PathPrefix, "Log", "Log_3_2026-01-01T010000Z.csv"), result);
        }

        [TestMethod]
        public void Process_Index_UsesIndexInPlaceOfTime()
        {
            var result = CreateOperator().Process(Observable.Return(7)).Wait();
            Assert.AreEqual(Path.Combine(PathPrefix, "Log", "Log_7.csv"), result);
        }

        [TestMethod]
        public void Process_GroupedIndex_IncludesGroupKeyAndIndex()
        {
            var result = CreateOperator().Process(Observable.Return(new ChunkGroup<int, int>(7, 3))).Wait();
            Assert.AreEqual(Path.Combine(PathPrefix, "Log", "Log_3_7.csv"), result);
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow("")]
        [DataRow("{0}")]
        public void Process_GroupKeyFormatDefault_FormatsGroupKeyAsIs(string groupKeyFormat)
        {
            var result = CreateOperator(groupKeyFormat).Process(Observable.Return(new ChunkGroup<DateTime, double>(ChunkStart, 1.5))).Wait();
            Assert.AreEqual(Path.Combine(PathPrefix, "Log", "Log_1.5_2026-01-01T010000Z.csv"), result);
        }

        [TestMethod]
        public void Process_GroupKeyFormat_FormatsGroupKey()
        {
            var result = CreateOperator("{0:D2}").Process(Observable.Return(new ChunkGroup<DateTime, int>(ChunkStart, 3))).Wait();
            Assert.AreEqual(Path.Combine(PathPrefix, "Log", "Log_03_2026-01-01T010000Z.csv"), result);
        }

        [TestMethod]
        public void Process_NameWithSeparator_UsesFirstSegmentAsFolder()
        {
            var formatChunkFileName = CreateOperator();
            formatChunkFileName.LogName = "Log_Camera";
            var result = formatChunkFileName.Process(Observable.Return(ChunkStart)).Wait();
            Assert.AreEqual(Path.Combine(PathPrefix, "Log", "Log_Camera_2026-01-01T010000Z.csv"), result);
        }

        [TestMethod]
        public void Process_MissingPathPrefix_ThrowsInvalidOperation()
        {
            var formatChunkFileName = CreateOperator();
            formatChunkFileName.PathPrefix = null;
            Assert.Throws<InvalidOperationException>(() => formatChunkFileName.Process(Observable.Return(ChunkStart)));
        }

        [TestMethod]
        public void Serialize_GroupKeyFormatNotSet_OmitsGroupKeyFormat()
        {
            using var writer = new StringWriter();
            var builder = new WorkflowBuilder { Workflow = { new CombinatorBuilder { Combinator = CreateOperator() } } };
            WorkflowBuilder.Serializer.Serialize(writer, builder);
            StringAssert.DoesNotMatch(writer.ToString(), new System.Text.RegularExpressions.Regex(nameof(FormatChunkFileName.GroupKeyFormat)));
        }
    }
}
