using Bonsai;
using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reactive.Linq;

namespace Aeon.Acquisition
{
    [Combinator]
    [Description("Formats the path of the log file for each acquisition chunk.")]
    [WorkflowElementCategory(ElementCategory.Transform)]
    public class FormatChunkFileName
    {
        static readonly char[] FolderSeparator = { '_' };

        [Description("The path of the folder where the log folders are created.")]
        public string PathPrefix { get; set; }

        [Description("The base name of the log file.")]
        public string LogName { get; set; }

        [Description("The file extension.")]
        public string Extension { get; set; }

        [Description("The optional composite format string used to format the group key of each chunk.")]
        public string GroupKeyFormat { get; set; }

        public IObservable<string> Process(IObservable<DateTime> source)
        {
            var pathPrefix = PathPrefix;
            var logName = LogName;
            var extension = Extension;
            ValidateSettings(pathPrefix, logName);
            return source.Select(time => GetFileName(pathPrefix, logName, null, time, extension));
        }

        public IObservable<string> Process<TGroupKey>(IObservable<ChunkKey<TGroupKey>> source)
        {
            var pathPrefix = PathPrefix;
            var logName = LogName;
            var extension = Extension;
            var groupKeyFormat = GroupKeyFormat;
            ValidateSettings(pathPrefix, logName);
            return source.Select(key => GetFileName(pathPrefix, logName, FormatGroupKey(groupKeyFormat, key.GroupKey), key.Time, extension));
        }

        static void ValidateSettings(string pathPrefix, string logName)
        {
            if (string.IsNullOrEmpty(pathPrefix))
            {
                throw new InvalidOperationException("A valid path prefix must be specified.");
            }

            if (string.IsNullOrEmpty(logName))
            {
                throw new InvalidOperationException("A valid log name must be specified.");
            }
        }

        static string FormatGroupKey(string groupKeyFormat, object groupKey)
        {
            return string.IsNullOrEmpty(groupKeyFormat)
                ? Convert.ToString(groupKey, CultureInfo.InvariantCulture)
                : string.Format(CultureInfo.InvariantCulture, groupKeyFormat, groupKey);
        }

        static string GetFileName(string pathPrefix, string logName, string groupName, DateTime time, string extension)
        {
            var folderName = logName.Split(FolderSeparator, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? logName;
            var baseName = groupName == null ? logName : $"{logName}_{groupName}";
            var fileName = $"{baseName}_{FormatDateTimeIso8601.Format(time)}";
            if (!string.IsNullOrEmpty(extension))
            {
                fileName = $"{fileName}.{extension}";
            }

            return Path.Combine(pathPrefix, folderName, fileName);
        }
    }
}
