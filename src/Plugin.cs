using System;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using T = PikselytMod.Texts.T;

namespace PikselytMod
{
    [BepInPlugin(ModInfo.Id, ModInfo.Nazwa, ModInfo.Wersja)]
    public class Plugin : BaseUnityPlugin
    {
        private readonly Harmony harmony = new Harmony(ModInfo.Id);

        /// <summary>Części moda startują osobno. Gdy aktualizacja gry zepsuje jedną, pozostałe działają dalej, a w logu jest powód.</summary>
        private void Awake()
        {
            Start("włącznik", () => Switch.Install(Config));
            Start("zdrowie i obrażenia", StartOverlay);
            Start("początek walki z bossem", () => FightSign.Install(harmony));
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
                Texts.Polish(T.EnemiesInfo), null, Texts.Tags(T.Enemies, T.EnemiesInfo, T.Off, T.Bar, T.Number, T.Both)));
            var boss = Config.Bind("Walka", "ZdrowieBossow", HealthDisplay.Pasek, new ConfigDescription(
                Texts.Polish(T.BossesInfo), null, Texts.Tags(T.Bosses, T.BossesInfo, T.Off, T.Bar, T.Number, T.Both)));
            var damage = Config.Bind("Walka", "LiczbyObrazen", false, new ConfigDescription(
                Texts.Polish(T.NumbersInfo), null, Texts.Tags(T.Numbers, T.NumbersInfo, T.Off, T.On)));
            HitWatch.Install(harmony);
            Overlay.Install();
            Switch.Follow(health, () => Overlay.Health = Switch.On ? health.Value : HealthDisplay.Wylaczone);
            Switch.Follow(boss, () => Overlay.BossHealth = Switch.On ? boss.Value : HealthDisplay.Wylaczone);
            Switch.Follow(damage, () => Overlay.Damage = Switch.On && damage.Value);
        }

        private void StartNeedle()
        {
            var needle = Config.Bind("Ekwipunek", "ObrazeniaIgly", true, new ConfigDescription(
                Texts.Polish(T.NeedleInfo), null, Texts.Tags(T.Needle, T.NeedleInfo, T.Off, T.On)));
            harmony.PatchAll(typeof(NeedleText));
            Switch.Follow(needle, () => NeedleText.Enabled = Switch.On && needle.Value);
        }

        private void StartTools()
        {
            var tools = Config.Bind("Ekwipunek", "ObrazeniaNarzedzi", true, new ConfigDescription(
                Texts.Polish(T.ToolsInfo), null, Texts.Tags(T.Tools, T.ToolsInfo, T.Off, T.On)));
            harmony.PatchAll(typeof(ToolText));
            Switch.Follow(tools, () => ToolText.Enabled = Switch.On && tools.Value);
        }
    }
}
