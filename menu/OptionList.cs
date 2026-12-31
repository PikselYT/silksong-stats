using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using UnityEngine;

namespace PikselytMenu
{
    /// <summary>Jedno ustawienie moda, które da się przełączać po kolei.</summary>
    public sealed class Option
    {
        public string ModId;
        internal string PluginName;
        internal string[] ModTags;
        internal ConfigEntryBase Entry;
        internal object[] Raw;

        // Czytane przy każdym użyciu, bo język może się zmienić w trakcie gry.
        public string Mod => OptionText.ModName(ModTags, OptionList.Language) ?? PluginName;
        public OptionText Text => OptionText.Read(Entry.Definition.Key, Entry.Description?.Tags, Raw.Select(v => v.ToString()).ToArray(), OptionList.Language, Entry.Description?.Description ?? "");

        /// <summary>Tag "zakladka=": tytuł zakładki przy każdej wartości, czyli przy którym ustawieniu gra jest po polsku.</summary>
        internal string[] Titles;

        /// <summary>Włącznik całego moda (tag "wlacznik") albo null, gdy mod go nie ma.</summary>
        internal Option Master;
        /// <summary>Mod jest wyłączony, więc ta opcja nic teraz nie zmienia i nie da się jej wybrać.</summary>
        internal bool Locked => Master != null && Master != this && Master.Index == 0;

        public int Index => Math.Max(0, Array.IndexOf(Raw, Entry.BoxedValue));
        public void Set(int i) => Entry.BoxedValue = Raw[(i % Raw.Length + Raw.Length) % Raw.Length];
    }

    /// <summary>Zbiera ustawienia wszystkich wczytanych modów, naszych i cudzych.</summary>
    public static class OptionList
    {
        private const int MaxValues = 10;
        private static Option language;

        /// <summary>
        /// Kod języka menu, taki sam jak języka gry. Spolszczenie (tag "zakladka=") podmienia angielską wersję gry,
        /// więc polski jest wtedy, gdy gra jest ustawiona na angielski, a ono jest włączone. W grach bez własnej zakładki decyduje język systemu.
        /// </summary>
        public static string Language
        {
            get
            {
                bool polish = language != null && language.Titles[language.Index] == "Mody";
#if GAME_TAB
                string game = GameTab.Language;
                return polish && game == "en" ? "pl" : game;
#else
                return polish || UnityEngine.Application.systemLanguage == UnityEngine.SystemLanguage.Polish ? "pl" : "en";
#endif
            }
        }

        public static string TabTitle => MenuText.Tab(Language);

        public static List<Option> Read()
        {
            var options = new List<Option>();
            foreach (var (id, mod, entry) in Entries())
            {
                object[] raw = Values(entry);
                if (raw == null || raw.Length < 2) continue;
                options.Add(new Option
                {
                    ModId = id, PluginName = mod, Entry = entry, Raw = raw,
                    Titles = OptionText.Read("", entry.Description?.Tags, raw.Select(v => v.ToString()).ToArray(), "pl").TabTitles
                });
            }
            foreach (var one in options.GroupBy(o => o.ModId))
            {
                string[] tags = one.SelectMany(o => o.Entry.Description?.Tags ?? new object[0]).OfType<string>().Where(t => t.StartsWith("mod.", StringComparison.Ordinal)).ToArray();
                Option master = one.FirstOrDefault(o => o.Entry.Description?.Tags?.Contains("wlacznik") == true);
                foreach (Option o in one) { o.ModTags = tags; o.Master = master; }
            }
            language = options.FirstOrDefault(o => o.Titles != null);
            return options;
        }

        /// <summary>Woła po każdej zmianie ustawień dowolnego moda, także klawiszem albo z kodu.</summary>
        public static void Listen(Action changed)
        {
            foreach (var info in Chainloader.PluginInfos.Values)
                if ((object)info.Instance != null) info.Instance.Config.SettingChanged += (s, e) => changed();
        }

        public static List<List<KeyUse>> Conflicts() => KeyConflicts.Find(Entries().Where(e => IsKey(e.entry.SettingType))
            .Select(e => new KeyUse { Mod = e.mod, Option = OptionText.Read(e.entry.Definition.Key, e.entry.Description?.Tags, new string[0], Language).Label, Key = KeyName(e.entry.BoxedValue) }));

        private static IEnumerable<(string id, string mod, ConfigEntryBase entry)> Entries()
        {
            foreach (var info in Chainloader.PluginInfos.Values.OrderBy(i => i.Metadata.Name, StringComparer.CurrentCulture))
            {
                // Porównanie jako object: gra mogła usunąć obiekt moda, ale jego ustawienia dalej działają.
                if ((object)info.Instance == null) continue;
                ConfigFile config = info.Instance.Config;
                foreach (ConfigDefinition d in config.Keys.ToArray()) yield return (info.Metadata.GUID, info.Metadata.Name, config[d]);
            }
        }

        private static object[] Values(ConfigEntryBase entry)
        {
            Type type = entry.SettingType;
            if (type == typeof(bool)) return new object[] { false, true };
            if (IsKey(type)) return null;
            object limit = entry.Description?.AcceptableValues;
            if (limit != null && limit.GetType().IsGenericType && limit.GetType().GetGenericTypeDefinition() == typeof(AcceptableValueList<>))
                return ((IEnumerable)limit.GetType().GetProperty("AcceptableValues").GetValue(limit, null)).Cast<object>().ToArray();
            if (!type.IsEnum || type.IsDefined(typeof(FlagsAttribute), false)) return null;
            object[] all = Enum.GetValues(type).Cast<object>().Distinct().ToArray();
            return all.Length <= MaxValues ? all : null;
        }

        private static bool IsKey(Type t) => t == typeof(KeyCode) || t == typeof(KeyboardShortcut) || t.FullName == "UnityEngine.InputSystem.Key";

        private static string KeyName(object value) =>
            value is KeyboardShortcut s ? s.MainKey == KeyCode.None ? "None" : string.Join(" + ", new[] { s.MainKey }.Concat(s.Modifiers).Select(k => k.ToString()).ToArray()) : value.ToString();
    }
}
