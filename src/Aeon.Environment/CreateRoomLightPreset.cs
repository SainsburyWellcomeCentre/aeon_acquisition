using System;
using System.ComponentModel;
using System.Reactive.Linq;
using Bonsai;

namespace Aeon.Environment
{
    /// <summary>
    /// Represents an operator that creates a light controller preset.
    /// </summary>
    [TypeConverter(typeof(SettingsConverter))]
    [Description("Creates a light controller preset.")]
    public class CreateRoomLightPreset : Source<RoomLightPreset>
    {
        /// <summary>
        /// Gets or sets the normalized light level to set on the cold-white channels.
        /// </summary>
        [Description("The normalized light level to set on the cold-white channels.")]
        public float ColdWhite { get; set; }

        /// <summary>
        /// Gets or sets the normalized light level to set on the warm-white channels.
        /// </summary>
        [Description("The normalized light level to set on the warm-white channels.")]
        public float WarmWhite { get; set; }

        /// <summary>
        /// Gets or sets the normalized light level to set on the red light channels.
        /// </summary>
        [Description("The normalized light level to set on the red light channels.")]
        public float Red { get; set; }

        /// <summary>
        /// Generates a sequence containing a single light controller preset.
        /// </summary>
        /// <returns>
        /// A sequence containing a single <see cref="RoomLightPreset"/> value.
        /// </returns>
        public override IObservable<RoomLightPreset> Generate()
        {
            return Observable.Return(new RoomLightPreset(ColdWhite, WarmWhite, Red));
        }

        /// <summary>
        /// Generates a sequence of light controller presets, one for each element of the
        /// <paramref name="source"/> sequence.
        /// </summary>
        /// <typeparam name="TSource">
        /// The type of the elements in the <paramref name="source"/> sequence.
        /// </typeparam>
        /// <param name="source">
        /// The sequence of notifications used to emit new light controller presets.
        /// </param>
        /// <returns>
        /// A sequence of <see cref="RoomLightPreset"/> values.
        /// </returns>
        public IObservable<RoomLightPreset> Generate<TSource>(IObservable<TSource> source)
        {
            return source.Select(value => new RoomLightPreset(ColdWhite, WarmWhite, Red));
        }

        class SettingsConverter : ExpandableObjectConverter
        {
            public override PropertyDescriptorCollection GetProperties(
                ITypeDescriptorContext context,
                object value,
                Attribute[] attributes)
            {
                return base
                    .GetProperties(context, value, attributes)
                    .Sort(new[]
                    {
                        nameof(ColdWhite),
                        nameof(WarmWhite),
                        nameof(Red)
                    });
            }
        }
    }
}
