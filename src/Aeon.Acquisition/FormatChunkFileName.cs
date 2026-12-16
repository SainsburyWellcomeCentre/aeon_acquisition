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

        [Description("The base name of the log file, optionally formatted with the group key of each chunk.")]
        public string LogName { get; set; }

        [Description("The file extension.")]
        public string Extension { get; set; }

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
            return Process(source, key => key.GroupKey, key => FormatChunkKey(key.ChunkKey));
        }

        public IObservable<string> Process<TGroupKey>(IObservable<ChunkGroup<int, TGroupKey>> source)
        {
            return Process(source, key => key.GroupKey, key => FormatChunkKey(key.ChunkKey));
        }

        IObservable<string> Process<TSource>(IObservable<TSource> source, Func<TSource, string> chunkNameSelector)
        {
            var pathPrefix = PathPrefix;
            var logName = LogName;
            var extension = Extension;
            ValidateSettings(pathPrefix, logName);
            if (HasGroupKeyPlaceholder(logName))
            {
                throw new InvalidOperationException("The log name refers to a group key, but the chunks have no group key.");
            }

            var folderName = GetFolderName(logName);
            return source.Select(value => GetFileName(pathPrefix, folderName, logName, chunkNameSelector(value), extension));
        }

        IObservable<string> Process<TSource, TGroupKey>(
            IObservable<TSource> source,
            Func<TSource, TGroupKey> groupKeySelector,
            Func<TSource, string> chunkNameSelector)
        {
            var pathPrefix = PathPrefix;
            var logName = LogName;
            var extension = Extension;
            ValidateSettings(pathPrefix, logName);
            var folderFormat = GetFolderName(logName);
            var nameFormat = HasGroupKeyPlaceholder(logName) ? logName : logName + "_{0}";
            return source.Select(value =>
            {
                var groupKey = groupKeySelector(value);
                var folderName = string.Format(CultureInfo.InvariantCulture, folderFormat, groupKey);
                var name = string.Format(CultureInfo.InvariantCulture, nameFormat, groupKey);
                return GetFileName(pathPrefix, folderName, name, chunkNameSelector(value), extension);
            });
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

        static bool HasGroupKeyPlaceholder(string logName)
        {
            const string Marker = "\0";
            return string.Format(CultureInfo.InvariantCulture, logName, Marker).Contains(Marker);
        }

        static string GetFolderName(string logName)
        {
            return logName.Split(FolderSeparator, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? logName;
        }

        static string FormatChunkKey(DateTime time)
        {
            return FormatDateTimeIso8601.Format(time);
        }

        static string FormatChunkKey(int index)
        {
            return index.ToString(CultureInfo.InvariantCulture);
        }

        static string GetFileName(string pathPrefix, string folderName, string name, string chunkName, string extension)
        {
            var fileName = $"{name}_{chunkName}";
            if (!string.IsNullOrEmpty(extension))
            {
                fileName = $"{fileName}.{extension}";
            }

            return Path.Combine(pathPrefix, folderName, fileName);
        }
    }
}
