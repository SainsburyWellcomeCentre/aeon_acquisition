using System;
using System.IO;
using System.Reactive.Linq;
using Aeon.Acquisition;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Aeon.Tests
{
    [TestClass]
    public class FormatChunkFileNameTests
    {
        const string PathPrefix = "data";
        static readonly DateTime ChunkStart = new(2026, 1, 1, 1, 0, 0, DateTimeKind.Utc);

        static FormatChunkFileName CreateOperator(string logName = "Log")
        {
            return new FormatChunkFileName
            {
                PathPrefix = PathPrefix,
                LogName = logName,
                Extension = "csv"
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
        public void Process_DecimalGroupKey_FormatsInvariantCulture()
        {
            var result = CreateOperator().Process(Observable.Return(new ChunkGroup<DateTime, double>(ChunkStart, 1.5))).Wait();
            Assert.AreEqual(Path.Combine(PathPrefix, "Log", "Log_1.5_2026-01-01T010000Z.csv"), result);
        }

        [TestMethod]
        public void Process_PlaceholderOnlyLogName_CreatesFolderPerGroup()
        {
            var result = CreateOperator("{0}").Process(Observable.Return(new ChunkGroup<DateTime, string>(ChunkStart, "CameraTop"))).Wait();
            Assert.AreEqual(Path.Combine(PathPrefix, "CameraTop", "CameraTop_2026-01-01T010000Z.csv"), result);
        }

        [TestMethod]
        public void Process_PlaceholderBeforeSeparator_CreatesFolderPerGroup()
        {
            var result = CreateOperator("Camera{0}").Process(Observable.Return(new ChunkGroup<DateTime, int>(ChunkStart, 0))).Wait();
            Assert.AreEqual(Path.Combine(PathPrefix, "Camera0", "Camera0_2026-01-01T010000Z.csv"), result);
        }

        [TestMethod]
        public void Process_PlaceholderAfterSeparator_SharesFolder()
        {
            var result = CreateOperator("Video_Cam{0}").Process(Observable.Return(new ChunkGroup<DateTime, int>(ChunkStart, 0))).Wait();
            Assert.AreEqual(Path.Combine(PathPrefix, "Video", "Video_Cam0_2026-01-01T010000Z.csv"), result);
        }

        [TestMethod]
        public void Process_PlaceholderFormat_FormatsGroupKey()
        {
            var result = CreateOperator("Log_{0:D2}").Process(Observable.Return(new ChunkGroup<DateTime, int>(ChunkStart, 3))).Wait();
            Assert.AreEqual(Path.Combine(PathPrefix, "Log", "Log_03_2026-01-01T010000Z.csv"), result);
        }

        [TestMethod]
        public void Process_GroupKeyWithSeparator_KeepsWholeKeyInFolder()
        {
            var result = CreateOperator("{0}").Process(Observable.Return(new ChunkGroup<DateTime, string>(ChunkStart, "Camera_Top"))).Wait();
            Assert.AreEqual(Path.Combine(PathPrefix, "Camera_Top", "Camera_Top_2026-01-01T010000Z.csv"), result);
        }

        [TestMethod]
        public void Process_PlaceholderGroupedIndex_CreatesFolderPerGroup()
        {
            var result = CreateOperator("Camera{0}").Process(Observable.Return(new ChunkGroup<int, int>(7, 0))).Wait();
            Assert.AreEqual(Path.Combine(PathPrefix, "Camera0", "Camera0_7.csv"), result);
        }

        [TestMethod]
        public void Process_PlaceholderWithoutGroupKey_ThrowsInvalidOperation()
        {
            Assert.Throws<InvalidOperationException>(() => CreateOperator("Camera{0}").Process(Observable.Return(ChunkStart)));
        }

        [TestMethod]
        public void Process_NameWithSeparator_UsesFirstSegmentAsFolder()
        {
            var result = CreateOperator("Log_Camera").Process(Observable.Return(ChunkStart)).Wait();
            Assert.AreEqual(Path.Combine(PathPrefix, "Log", "Log_Camera_2026-01-01T010000Z.csv"), result);
        }

        [TestMethod]
        public void Process_MissingPathPrefix_ThrowsInvalidOperation()
        {
            var formatChunkFileName = CreateOperator();
            formatChunkFileName.PathPrefix = null;
            Assert.Throws<InvalidOperationException>(() => formatChunkFileName.Process(Observable.Return(ChunkStart)));
        }
    }
}
