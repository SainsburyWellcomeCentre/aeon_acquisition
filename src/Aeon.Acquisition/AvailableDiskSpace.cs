using Bonsai;
using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reactive.Linq;

namespace Aeon.Acquisition
{
    /// <summary>
    /// Represents an operator that generates a sequence with the total number of bytes available
    /// in the specified drive.
    /// </summary>
    [Combinator]
    [Description("Generates a sequence with the total number of bytes available in the specified drive.")]
    [WorkflowElementCategory(ElementCategory.Transform)]
    public class AvailableDiskSpace
    {
        /// <summary>
        /// Gets or sets the root directory of the drive to check for available disk space.
        /// </summary>
        [Description("Specifies the root directory of the drive to check for available disk space.")]
        public string DrivePath { get; set; }

        /// <summary>
        /// Generates a sequence with the total number of bytes available in the specified drive
        /// each time the <paramref name="source"/> sequence emits a notification.
        /// </summary>
        /// <typeparam name="TSource">
        /// The type of the elements in the <paramref name="source"/> sequence.
        /// </typeparam>
        /// <param name="source">
        /// The sequence of notifications used to sample the available disk space.
        /// </param>
        /// <returns>
        /// A sequence of 64-bit integers with the total number of bytes available in the drive.
        /// </returns>
        /// <remarks>
        /// The sequence terminates exceptionally on subscription if the specified drive cannot be
        /// found.
        /// </remarks>
        public IObservable<long> Process<TSource>(IObservable<TSource> source)
        {
            return Observable.Defer(() =>
            {
                var rootPath = Path.GetPathRoot(DrivePath);
                var driveInfo = DriveInfo
                    .GetDrives()
                    .FirstOrDefault(drive => drive.RootDirectory.FullName == rootPath);
                if (driveInfo == null)
                {
                    throw new InvalidOperationException("The specified drive could not be found.");
                }

                return source.Select(_ => driveInfo.AvailableFreeSpace);
            });
        }
    }
}
