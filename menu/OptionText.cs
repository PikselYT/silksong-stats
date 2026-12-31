using System;
using System.Linq;

namespace PikselytMenu
{
    /// <summary>
    /// Jak pokazać ustawienie w menu. Mod opisuje je zwykłymi tekstami w ConfigDescription.Tags, więc nie zależy od biblioteki menu:
    /// "nazwa=Tekst", "wartosci=Wyłączone|Włączone" (w kolejności wartości ustawienia), "restart" (zmiana działa po ponownym uruchomieniu),
    /// "zakladka=Mods|Mody" (nazwa całej zakładki przy kolejnych wartościach, dla modów zmieniających język gry).
    /// </summary>
    public sealed class OptionText
    {
        public string Label;
        public string[] Values;
        public string[] TabTitles;
        /// <summary>Mod bez naszych tagów nic nie obiecuje, więc menu ostrzega, że zmiana może wymagać restartu.</summary>
        public bool MayNeedRestart;

        public static OptionText Read(string key, object[] tags, string[] rawValues)
        {
            string[] texts = (tags ?? new object[0]).OfType<string>().ToArray();
            string label = After(texts, "nazwa=");
            string[] values = After(texts, "wartosci=")?.Split('|');
            if (values == null || values.Length != rawValues.Length)
                values = rawValues.SequenceEqual(new[] { "False", "True" }) ? new[] { "Wyłączone", "Włączone" } : rawValues;
            string[] titles = After(texts, "zakladka=")?.Split('|');
            if (titles != null && titles.Length != rawValues.Length) titles = null;
            return new OptionText { TabTitles = titles, Label = label ?? key, Values = values, MayNeedRestart = label == null || texts.Contains("restart") };
        }

        private static string After(string[] texts, string prefix) =>
            texts.FirstOrDefault(t => t.StartsWith(prefix, StringComparison.Ordinal))?.Substring(prefix.Length);
    }
}
