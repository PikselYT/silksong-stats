using System;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;

namespace PikselytMod
{
    [BepInPlugin(ModInfo.Id, ModInfo.Nazwa, ModInfo.Wersja)]
    public class Plugin : BaseUnityPlugin
    {
        private readonly Harmony harmony = new Harmony(ModInfo.Id);

        /// <summary>Części moda startują osobno. Gdy aktualizacja gry zepsuje jedną, pozostałe działają dalej, a w logu jest powód.</summary>
        private void Awake()
        {
            Start("zdrowie i obrażenia", StartOverlay);
            Start("opis igły", StartNeedle);
            Start("opisy narzędzi i umiejętności", StartTools);
            PatchCheck.Watch(harmony);
            Log.Info("załadowany, wersja " + ModInfo.Wersja);
        }

        private static bool Start(string part, Action start)
        {
            try { start(); return true; }
            catch (Exception e)
            {
                Log.Error("część „" + part + "” nie działa z tą wersją gry, reszta moda działa dalej: " + e);
                return false;
            }
        }

        private void StartOverlay()
        {
            var health = Config.Bind("Walka", "ZdrowiePrzeciwnikow", HealthDisplay.Pasek, new ConfigDescription(
                "Pojawia się nad trafionym przeciwnikiem i znika po kilku sekundach.", null, "nazwa=Zdrowie przeciwników", "wartosci=Wyłączone|Pasek|Liczba|Pasek i liczba"));
            var boss = Config.Bind("Walka", "ZdrowieBossow", HealthDisplay.Pasek, new ConfigDescription(
                "Szeroki pasek z imieniem na górze ekranu, przez całą walkę.", null, "nazwa=Zdrowie bossów", "wartosci=Wyłączone|Pasek|Liczba|Pasek i liczba"));
            var damage = Config.Bind("Walka", "LiczbyObrazen", false, new ConfigDescription(
                "Ile zdrowia zabrało trafienie. Ciosy krytyczne są złote.", null, "nazwa=Liczby obrażeń", "wartosci=Wyłączone|Włączone"));
            HitWatch.Install(harmony);
            Overlay.Install();
            Overlay.Health = health.Value;
            health.SettingChanged += (s, e) => Overlay.Health = health.Value;
            Overlay.BossHealth = boss.Value;
            boss.SettingChanged += (s, e) => Overlay.BossHealth = boss.Value;
            Overlay.Damage = damage.Value;
            damage.SettingChanged += (s, e) => Overlay.Damage = damage.Value;
        }

        private void StartNeedle()
        {
            var needle = Config.Bind("Ekwipunek", "ObrazeniaIgly", true, new ConfigDescription(
                "Pod opisem igły: obrażenia na każdym poziomie ulepszenia, aktualne wyróżnione.", null, "nazwa=Obrażenia igły", "wartosci=Wyłączone|Włączone"));
            harmony.PatchAll(typeof(NeedleText));
            NeedleText.Enabled = needle.Value;
            needle.SettingChanged += (s, e) => NeedleText.Enabled = needle.Value;
        }

        private void StartTools()
        {
            var tools = Config.Bind("Ekwipunek", "ObrazeniaNarzedzi", true, new ConfigDescription(
                "Pod opisem narzędzi i umiejętności, na każdym poziomie ulepszenia, aktualne wyróżnione.", null, "nazwa=Obrażenia narzędzi i umiejętności", "wartosci=Wyłączone|Włączone"));
            harmony.PatchAll(typeof(ToolText));
            ToolText.Enabled = tools.Value;
            tools.SettingChanged += (s, e) => ToolText.Enabled = tools.Value;
        }
    }
}
