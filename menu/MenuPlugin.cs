using BepInEx;
using BepInEx.Configuration;
using UnityEngine;

namespace PikselytMenu
{
    /// <summary>
    /// Wspólne menu naszych modów. Każdy mod niesie jego kopię, a BepInEx wczytuje tylko najnowszą.
    /// Mody nie odwołują się do tej biblioteki w kodzie: menu samo czyta ich ustawienia.
    /// </summary>
    [BepInPlugin(MenuInfo.Id, "Mody", MenuInfo.Wersja)]
    public class MenuPlugin : BaseUnityPlugin
    {
        /// <summary>Opcje są w menu gry, więc panel pod klawiszem się nie otwiera.</summary>
        internal static bool InGameMenu
        {
#if GAME_TAB
            get => GameTab.Active;
#else
            get => false;
#endif
        }

        private void Awake()
        {
#if GAME_TAB
            try { GameTab.Install(); }
            catch (System.Exception e) { Log.Error("zakładka Mody nie działa z tą wersją gry, opcje są w panelu: " + e); }
#endif
            var key = Config.Bind("Menu", "Klawisz", KeyCode.F2, new ConfigDescription("Otwiera i zamyka panel z opcjami modów. Działa tylko wtedy, gdy w menu gry nie ma zakładki Mody.", null, "nazwa=Panel modów", "nazwa.en=Mod panel"));
            // Osobny obiekt, bo gra potrafi posprzątać obiekt, na którym BepInEx trzyma mody.
            var go = new GameObject("PikselytMenu") { hideFlags = HideFlags.HideAndDontSave };
            DontDestroyOnLoad(go);
            var panel = go.AddComponent<OptionsPanel>();
            panel.Hotkey = key;
            if (MenuTest.Requested) go.AddComponent<MenuTest>().Panel = panel;
        }
    }

    internal static class Log
    {
        public static void Info(string s) => Debug.Log("[PikselytMenu] " + s);
        public static void Error(string s) => Debug.LogError("[PikselytMenu] " + s);
    }
}
