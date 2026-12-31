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
        public string Mod, ModId, Description;
        public OptionText Text;
        internal ConfigEntryBase Entry;
        internal object[] Raw;

        public int Index => Math.Max(0, Array.IndexOf(Raw, Entry.BoxedValue));
        public void Set(int i) => Entry.BoxedValue = Raw[(i % Raw.Length + Raw.Length) % Raw.Length];
    }

    /// <summary>Zbiera ustawienia wszystkich wczytanych modów, naszych i cudzych.</summary>
    public static class OptionList
    {
        private const int MaxValues = 10;

        public static List<Option> Read()
        {
            var options = new List<Option>();
            foreach (var (id, mod, entry) in Entries())
            {
                object[] raw = Values(entry);
                if (raw == null || raw.Length < 2) continue;
                options.Add(new Option
                {
                    ModId = id, Mod = mod, Entry = entry, Raw = raw, Description = entry.Description?.Description ?? "",
                    Text = OptionText.Read(entry.Definition.Key, entry.Description?.Tags, raw.Select(v => v.ToString()).ToArray())
                });
            }
            return options;
        }

        /// <summary>Nazwa zakładki: „Mody", chyba że mod zmieniający język gry podał inną.</summary>
        public static string TabTitle(IEnumerable<Option> options)
        {
            Option o = options.FirstOrDefault(x => x.Text.TabTitles != null);
            return o == null ? "Mody" : o.Text.TabTitles[o.Index];
        }

        /// <summary>Woła po każdej zmianie ustawień dowolnego moda, także klawiszem albo z kodu.</summary>
        public static void Listen(Action changed)
        {
            foreach (var info in Chainloader.PluginInfos.Values)
                if ((object)info.Instance != null) info.Instance.Config.SettingChanged += (s, e) => changed();
        }

        public static List<List<KeyUse>> Conflicts() => KeyConflicts.Find(Entries().Where(e => IsKey(e.entry.SettingType))
            .Select(e => new KeyUse { Mod = e.mod, Option = OptionText.Read(e.entry.Definition.Key, e.entry.Description?.Tags, new string[0]).Label, Key = KeyName(e.entry.BoxedValue) }));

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
