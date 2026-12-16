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
            return Process(source, FormatChunkKey);
        }

        public IObservable<string> Process(IObservable<int> source)
        {
            return Process(source, FormatChunkKey);
        }

        public IObservable<string> Process<TGroupKey>(IObservable<ChunkGroup<DateTime, TGroupKey>> source)
        {
            var groupKeyFormat = GroupKeyFormat;
            return Process(source, key => $"{FormatGroupKey(groupKeyFormat, key.GroupKey)}_{FormatChunkKey(key.ChunkKey)}");
        }

        public IObservable<string> Process<TGroupKey>(IObservable<ChunkGroup<int, TGroupKey>> source)
        {
            var groupKeyFormat = GroupKeyFormat;
            return Process(source, key => $"{FormatGroupKey(groupKeyFormat, key.GroupKey)}_{FormatChunkKey(key.ChunkKey)}");
        }

        IObservable<string> Process<TSource>(IObservable<TSource> source, Func<TSource, string> chunkNameSelector)
        {
            var pathPrefix = PathPrefix;
            var logName = LogName;
            var extension = Extension;
            ValidateSettings(pathPrefix, logName);
            return source.Select(value => GetFileName(pathPrefix, logName, chunkNameSelector(value), extension));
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

        static string FormatGroupKey<TGroupKey>(string groupKeyFormat, TGroupKey groupKey)
        {
            return string.IsNullOrEmpty(groupKeyFormat)
                ? Convert.ToString(groupKey, CultureInfo.InvariantCulture)
                : string.Format(CultureInfo.InvariantCulture, groupKeyFormat, groupKey);
        }

        static string FormatChunkKey(DateTime time)
        {
            return FormatDateTimeIso8601.Format(time);
        }

        static string FormatChunkKey(int index)
        {
            return index.ToString(CultureInfo.InvariantCulture);
        }

        static string GetFileName(string pathPrefix, string logName, string chunkName, string extension)
        {
            var folderName = logName.Split(FolderSeparator, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? logName;
            var fileName = $"{logName}_{chunkName}";
            if (!string.IsNullOrEmpty(extension))
            {
                fileName = $"{fileName}.{extension}";
            }

            return Path.Combine(pathPrefix, folderName, fileName);
        }
    }
}
