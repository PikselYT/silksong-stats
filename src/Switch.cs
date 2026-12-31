using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Configuration;

namespace PikselytMod
{
    /// <summary>
    /// Włącznik całego moda, pierwsza opcja w menu. Wyłączony mod zostaje zainstalowany, ale zachowuje się, jakby go nie było,
    /// a pozostałe jego ustawienia czekają bez zmian. Ten plik jest taki sam we wszystkich modach.
    /// </summary>
    internal static class Switch
    {
        // nazwa opcji, wyłączony, włączony, opis
        private static readonly Dictionary<string, string[]> texts = new Dictionary<string, string[]>
        {
            ["pl"] = new[] { "Cały mod", "Wyłączony", "Włączony", "Wyłączony mod zostaje zainstalowany, ale nic nie zmienia w grze. Pozostałe ustawienia są zapamiętane." },
            ["en"] = new[] { "Whole Mod", "Off", "On", "When off, the mod stays installed but changes nothing in the game. Its other settings are kept." },
            ["de"] = new[] { "Gesamte Mod", "Aus", "Ein", "Ausgeschaltet bleibt die Mod installiert, ändert aber nichts am Spiel. Die übrigen Einstellungen bleiben erhalten." },
            ["es"] = new[] { "Mod completo", "Desactivado", "Activado", "Desactivado, el mod sigue instalado, pero no cambia nada en el juego. Se conservan los demás ajustes." },
            ["fr"] = new[] { "Mod entier", "Désactivé", "Activé", "Désactivé, le mod reste installé mais ne change rien au jeu. Ses autres réglages sont conservés." },
            ["it"] = new[] { "Intera mod", "Off", "On", "Se disattivata, la mod resta installata ma non cambia nulla nel gioco. Le altre impostazioni restano salvate." },
            ["pt"] = new[] { "Mod inteiro", "Desligado", "Ligado", "Desligado, o mod continua instalado, mas não muda nada no jogo. As outras opções são mantidas." },
            ["ru"] = new[] { "Весь мод", "Выкл", "Вкл", "Выключенный мод остаётся установленным, но ничего не меняет в игре. Остальные настройки сохраняются." },
            ["ja"] = new[] { "MOD全体", "オフ", "オン", "オフにすると、MODはインストールされたままゲームに影響しなくなります。他の設定は保持されます。" },
            ["ko"] = new[] { "모드 전체", "꺼짐", "켜짐", "끄면 모드는 설치된 채로 게임에 아무 영향도 주지 않습니다. 다른 설정은 유지됩니다." },
            ["zh"] = new[] { "整个模组", "关闭", "开启", "关闭后模组仍保持安装，但不会改变游戏。其他设置会保留。" },
            ["zh_tw"] = new[] { "整個模組", "關閉", "開啟", "關閉後模組仍保持安裝，但不會改變遊戲。其他設定會保留。" }
        };

        private static ConfigEntry<bool> entry;

        public static bool On => entry == null || entry.Value;

        /// <summary>Wołać przed pozostałymi opcjami, bo menu pokazuje je w kolejności powstania.</summary>
        public static void Install(ConfigFile config) =>
            entry = config.Bind("Mod", "Wlaczony", true, new ConfigDescription(texts["pl"][3], null, texts.SelectMany(l =>
            {
                string dot = l.Key == "pl" ? "" : "." + l.Key;
                var tags = new List<string> { "nazwa" + dot + "=" + l.Value[0], "wartosci" + dot + "=" + l.Value[1] + "|" + l.Value[2] };
                if (dot != "") tags.Add("opis" + dot + "=" + l.Value[3]);
                return tags;
            }).Concat(new[] { "wlacznik" }).Cast<object>().ToArray()));

        /// <summary>Stosuje ustawienie teraz, po każdej jego zmianie i po przełączeniu całego moda.</summary>
        public static void Follow<T>(ConfigEntry<T> setting, Action apply)
        {
            apply();
            if (setting != null) setting.SettingChanged += (s, e) => apply();
            if (entry != null) entry.SettingChanged += (s, e) => apply();
        }
    }
}
