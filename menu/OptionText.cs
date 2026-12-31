using System;
using System.Linq;

namespace PikselytMenu
{
    /// <summary>
    /// Jak pokazać ustawienie w menu. Mod opisuje je zwykłymi tekstami w ConfigDescription.Tags, więc nie zależy od biblioteki menu:
    /// "nazwa=Tekst", "wartosci=Wyłączone|Włączone" (w kolejności wartości ustawienia), "restart" (zmiana działa po ponownym uruchomieniu),
    /// "zakladka=Mods|Mody" (nazwa całej zakładki przy kolejnych wartościach, dla modów zmieniających język gry).
    /// "wlacznik" (opcja włącza i wyłącza cały mod: pierwsza wartość to wyłączony, a menu blokuje wtedy pozostałe opcje),
    /// Inne języki mają kod języka gry małymi literami: "nazwa.en=", "wartosci.de=", "opis.ja=" i "mod.zh_tw=" (nazwa moda, wystarczy przy jednej opcji).
    /// Brakujący język dostaje angielski, a gdy i tego nie ma, polski.
    /// </summary>
    public sealed class OptionText
    {
        public string Label, Description;
        public string[] Values;
        public string[] TabTitles;
        /// <summary>Mod bez naszych tagów nic nie obiecuje, więc menu ostrzega, że zmiana może wymagać restartu.</summary>
        public bool MayNeedRestart;

        public static OptionText Read(string key, object[] tags, string[] rawValues, string language, string description = "")
        {
            string[] texts = (tags ?? new object[0]).OfType<string>().ToArray();
            string label = Pick(texts, "nazwa", language);
            string[] values = Pick(texts, "wartosci", language)?.Split('|');
            if (values == null || values.Length != rawValues.Length)
                values = rawValues.SequenceEqual(new[] { "False", "True" }) ? MenuText.OffOn(language) : rawValues;
            string[] titles = After(texts, "zakladka=")?.Split('|');
            if (titles != null && titles.Length != rawValues.Length) titles = null;
            bool restart = label == null || texts.Contains("restart");
            string text = Translated(texts, "opis", language) ?? description;
            if (restart) text = (text + " (" + MenuText.Restart(language) + ")").Trim();
            return new OptionText { TabTitles = titles, Label = label ?? key, Description = text, Values = values, MayNeedRestart = restart };
        }

        /// <summary>Nazwa moda w danym języku z tagów jego opcji albo null.</summary>
        public static string ModName(string[] tags, string language) => Translated(tags, "mod", language);

        private static string Pick(string[] texts, string what, string language) => Translated(texts, what, language) ?? After(texts, what + "=");

        private static string Translated(string[] texts, string what, string language) =>
            language == "pl" ? null : After(texts, what + "." + language + "=") ?? After(texts, what + ".en=");

        private static string After(string[] texts, string prefix) =>
            texts.FirstOrDefault(t => t.StartsWith(prefix, StringComparison.Ordinal))?.Substring(prefix.Length);
    }
}
