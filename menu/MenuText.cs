using System.Collections.Generic;

namespace PikselytMenu
{
    /// <summary>Własne napisy menu we wszystkich językach. Kod języka jest taki jak w grze, małymi literami. Nieznany język dostaje angielski.</summary>
    public static class MenuText
    {
        private static readonly Dictionary<string, string[]> all = new Dictionary<string, string[]>
        {
            // zakładka, wyłączone, włączone, ostrzeżenie o restarcie
            ["en"] = new[] { "Mods", "Off", "On", "May require restarting the game." },
            ["pl"] = new[] { "Mody", "Wyłączone", "Włączone", "Zmiana może wymagać restartu gry." },
            ["de"] = new[] { "Mods", "Aus", "Ein", "Erfordert eventuell einen Neustart des Spiels." },
            ["es"] = new[] { "Mods", "Desactivada", "Activada", "Puede requerir reiniciar el juego." },
            ["fr"] = new[] { "Mods", "Désactivé", "Activé", "Peut nécessiter un redémarrage du jeu." },
            ["it"] = new[] { "Mod", "Off", "On", "Potrebbe richiedere il riavvio del gioco." },
            ["pt"] = new[] { "Mods", "Desligado", "Ligado", "Pode exigir reiniciar o jogo." },
            ["ru"] = new[] { "Моды", "Выкл", "Вкл", "Может потребоваться перезапуск игры." },
            ["ja"] = new[] { "MOD", "オフ", "オン", "ゲームの再起動が必要な場合があります。" },
            ["ko"] = new[] { "모드", "꺼짐", "켜짐", "게임을 다시 시작해야 할 수 있습니다." },
            ["zh"] = new[] { "模组", "关闭", "开启", "可能需要重启游戏。" },
            ["zh_tw"] = new[] { "模組", "關閉", "開啟", "可能需要重新啟動遊戲。" }
        };

        private static string[] For(string language) => all.TryGetValue(language, out var t) ? t : all["en"];
        public static string Tab(string language) => For(language)[0];
        public static string[] OffOn(string language) => new[] { For(language)[1], For(language)[2] };
        public static string Restart(string language) => For(language)[3];
    }
}
