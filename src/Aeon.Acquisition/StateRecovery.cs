using System.IO;
using Newtonsoft.Json;

namespace Aeon.Acquisition
{
    /// <summary>
    /// Provides static methods to save and restore state values across different executions of
    /// the same workflow.
    /// </summary>
    /// <typeparam name="TState">The type of the state value.</typeparam>
    public static class StateRecovery<TState> where TState : new()
    {
        static string GetFileName(string name) => !string.IsNullOrEmpty(name)
            ? $"~{name}.{typeof(TState).Name}.tmp"
            : $"~{typeof(TState).Name}.tmp";

        /// <summary>
        /// Saves the specified state value under the specified name.
        /// </summary>
        /// <param name="name">
        /// The name that identifies the saved state. If no name is specified, the saved state is
        /// identified by its type alone.
        /// </param>
        /// <param name="value">The state value to save.</param>
        public static void Serialize(string name, TState value)
        {
            var fileName = GetFileName(name);
            var json = JsonConvert.SerializeObject(value, Formatting.Indented);
            File.WriteAllText(fileName, json);
        }

        /// <summary>
        /// Restores the state value saved under the specified name.
        /// </summary>
        /// <param name="name">
        /// The name that identifies the saved state. If no name is specified, the saved state is
        /// identified by its type alone.
        /// </param>
        /// <returns>
        /// The saved state value, or a new <typeparamref name="TState"/> instance if there is no
        /// saved state or the saved state cannot be read.
        /// </returns>
        /// <remarks>
        /// Reading the saved state deletes it, and each saved value is restored at most once.
        /// </remarks>
        public static TState Deserialize(string name)
        {
            var fileName = GetFileName(name);
            if (!File.Exists(fileName))
            {
                return new TState();
            }

            var json = File.ReadAllText(fileName);
            try
            {
                return JsonConvert.DeserializeObject<TState>(json);
            }
            catch (JsonException)
            {
                return new TState();
            }
            finally
            {
                File.Delete(fileName);
            }
        }
    }
}
