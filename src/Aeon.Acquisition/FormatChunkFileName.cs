using Bonsai;
using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reactive.Linq;

namespace Aeon.Acquisition
{
    /// <summary>
    /// Represents an operator that formats the path of the log file for each acquisition chunk.
    /// </summary>
    /// <remarks>
    /// The path of each log file combines the path prefix, the log folder, and a file name made of
    /// the log name, the formatted chunk key, and the file extension, with an underscore between
    /// the log name and the chunk key.
    /// </remarks>
    [Combinator]
    [Description("Formats the path of the log file for each acquisition chunk.")]
    [WorkflowElementCategory(ElementCategory.Transform)]
    public class FormatChunkFileName
    {
        static readonly char[] FolderSeparator = { '_' };

        /// <summary>
        /// Gets or sets the path of the folder where the log folders are created.
        /// </summary>
        [Description("The path of the folder where the log folders are created.")]
        public string PathPrefix { get; set; }

        /// <summary>
        /// Gets or sets the base name of the log file, optionally formatted with the group key of
        /// each chunk.
        /// </summary>
        /// <remarks>
        /// The log folder takes the part of the log name before the first underscore, taken from
        /// the log name before the group key is formatted into it, so the position of the group key
        /// relative to the first underscore decides between a folder per group and one shared
        /// folder. If the log name does not refer to the group key, the group key is added after
        /// the log name, separated by an underscore. For chunks without a group key, the log name
        /// must not refer to a group key.
        /// </remarks>
        [Description("The base name of the log file, optionally formatted with the group key of each chunk.")]
        public string LogName { get; set; }

        /// <summary>
        /// Gets or sets the file extension.
        /// </summary>
        [Description("The file extension.")]
        public string Extension { get; set; }

        /// <summary>
        /// Formats the path of the log file for each chunk key in the <paramref name="source"/>
        /// sequence.
        /// </summary>
        /// <param name="source">
        /// The sequence of chunk keys, where each key is the start time of a chunk.
        /// </param>
        /// <returns>A sequence of strings with the path of the log file for each chunk.</returns>
        public IObservable<string> Process(IObservable<DateTime> source)
        {
            return Process(source, FormatChunkKey);
        }

        /// <summary>
        /// Formats the path of the log file for each chunk key in the <paramref name="source"/>
        /// sequence.
        /// </summary>
        /// <param name="source">
        /// The sequence of chunk keys, where each key is the index of a chunk.
        /// </param>
        /// <returns>A sequence of strings with the path of the log file for each chunk.</returns>
        public IObservable<string> Process(IObservable<int> source)
        {
            return Process(source, FormatChunkKey);
        }

        /// <summary>
        /// Formats the path of the log file for each chunk group in the <paramref name="source"/>
        /// sequence.
        /// </summary>
        /// <typeparam name="TGroupKey">The type of the key that identifies each group.</typeparam>
        /// <param name="source">
        /// The sequence of chunk groups, where each chunk key is the start time of a chunk.
        /// </param>
        /// <returns>A sequence of strings with the path of the log file for each chunk.</returns>
        public IObservable<string> Process<TGroupKey>(IObservable<ChunkGroup<DateTime, TGroupKey>> source)
        {
            return Process(source, key => key.GroupKey, key => FormatChunkKey(key.ChunkKey));
        }

        /// <summary>
        /// Formats the path of the log file for each chunk group in the <paramref name="source"/>
        /// sequence.
        /// </summary>
        /// <typeparam name="TGroupKey">The type of the key that identifies each group.</typeparam>
        /// <param name="source">
        /// The sequence of chunk groups, where each chunk key is the index of a chunk.
        /// </param>
        /// <returns>A sequence of strings with the path of the log file for each chunk.</returns>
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
