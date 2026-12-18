using Bonsai;
using System;
using System.ComponentModel;
using System.Reactive.Linq;
using Bonsai.Harp;
using System.Drawing;
using System.Windows.Forms;
using Bonsai.IO;

namespace Aeon.Environment
{
    /// <summary>
    /// Represents an operator that generates a timestamped screenshot of the monitoring
    /// interface.
    /// </summary>
    [Combinator]
    [Description("Generates a timestamped screenshot of the monitoring interface.")]
    [WorkflowElementCategory(ElementCategory.Sink)]
    public class SubjectLogBitmap
    {
        // The default real-time reference is unix time in total seconds from 1904
        static readonly DateTime ReferenceTime = new DateTime(1904, 1, 1);

        /// <summary>
        /// Gets or sets the path of the folder where screenshots are saved.
        /// </summary>
        [Editor(DesignTypes.FolderNameEditor, DesignTypes.UITypeEditor)]
        [Description("The path of the folder where screenshots are saved.")]
        public string Path { get; set; }

        /// <summary>
        /// Saves a screenshot of the primary screen to a PNG file for each subject event in
        /// the sequence.
        /// </summary>
        /// <param name="source">The sequence of timestamped subject events.</param>
        /// <returns>
        /// A sequence that is identical to the <paramref name="source"/> sequence but where
        /// there is an additional side effect of saving a screenshot for each event.
        /// </returns>
        /// <remarks>
        /// The name of each file includes the subject identifier and the timestamp of the
        /// event.
        /// </remarks>
        public IObservable<Timestamped<EnvironmentSubjectStateMetadata>> Process(IObservable<Timestamped<EnvironmentSubjectStateMetadata>> source)
        {
            return Process(source, value => value.Id);
        }

        private IObservable<Timestamped<TSource>> Process<TSource>(IObservable<Timestamped<TSource>> source, Func<TSource, string> idSelector)
        {
            return source.Do(value =>
            {
                using (Bitmap bitmap = new Bitmap(Screen.PrimaryScreen.Bounds.Width,
                                                  Screen.PrimaryScreen.Bounds.Height))
                {
                    using (Graphics g = Graphics.FromImage(bitmap))
                    {
                        g.CopyFromScreen(Screen.PrimaryScreen.Bounds.X,
                                         Screen.PrimaryScreen.Bounds.Y,
                                         0, 0,
                                         bitmap.Size,
                                         CopyPixelOperation.SourceCopy);
                    }
                    var dateTime = ReferenceTime.AddSeconds(value.Seconds);
                    var fileName = string.Format(Path + "\\" + "{0}_{1}_Summary.png", idSelector(value.Value), dateTime.ToString("yyyy-MM-ddThh-mm-ss"));
                    PathHelper.EnsureDirectory(fileName);
                    bitmap.Save(fileName);
                }
            });
        }
    }
}
