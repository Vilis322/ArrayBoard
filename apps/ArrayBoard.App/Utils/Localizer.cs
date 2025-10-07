using System.Resources;

namespace ArrayBoard.App.Utils
{
    /// <summary>
    /// Simple resource manager wrapper for string localization from Strings.resx.
    /// </summary>
    public static class Localizer
    {
        private static readonly ResourceManager _rm =
            new("ArrayBoard.App.Resources.Strings", typeof(Localizer).Assembly);

        /// <summary>
        /// Returns a localized string by resource key. Falls back to the key if missing.
        /// </summary>
        public static string S(string key) => _rm.GetString(key) ?? key;
    }
}
