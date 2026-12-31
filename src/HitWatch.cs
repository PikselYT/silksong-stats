using System;
using HarmonyLib;
using UnityEngine;

namespace PikselytMod
{
    /// <summary>
    /// Mówi, ile zdrowia naprawdę stracił przeciwnik. Porównuje zdrowie przed trafieniem i po nim, zamiast powtarzać wzory gry,
    /// więc liczba uwzględnia ulepszenia, ciosy krytyczne i odporności. Niczego w grze nie zmienia.
    /// </summary>
    internal static class HitWatch
    {
        /// <summary>Kto dostał, kto traci zdrowie (u bossów z kilku części to bywa ktoś inny), ile stracił, czy cios był krytyczny.</summary>
        public static event Action<HealthManager, HealthManager, int, bool> Hit;

        public static void Install(Harmony harmony)
        {
            var before = new HarmonyMethod(typeof(HitWatch), nameof(Before));
            var after = new HarmonyMethod(typeof(HitWatch), nameof(After));
            harmony.Patch(AccessTools.Method(typeof(HealthManager), "TakeDamage", new[] { typeof(HitInstance) }), before, new HarmonyMethod(typeof(HitWatch), nameof(AfterHit)));
            harmony.Patch(AccessTools.Method(typeof(HealthManager), "ApplyExtraDamage", new[] { typeof(int) }), before, after);
            harmony.Patch(AccessTools.Method(typeof(HealthManager), "ApplyExtraDamage", new[] { typeof(HitInstance) }), before, after);
        }

        private static HealthManager Owner(HealthManager h) => h.SendDamageTo ? h.SendDamageTo : h;

        private static void Before(HealthManager __instance, out int __state) => __state = Owner(__instance).hp;
        private static void After(HealthManager __instance, int __state) => Report(__instance, __state, false);
        private static void AfterHit(HealthManager __instance, int __state, HitInstance hitInstance) => Report(__instance, __state, hitInstance.CriticalHit);

        private static void Report(HealthManager target, int before, bool critical)
        {
            HealthManager owner = Owner(target);
            int lost = before - owner.hp;
            if (lost <= 0) return;
            // Błąd w wyświetlaniu nie może przerwać trafienia w grze.
            try { Hit?.Invoke(target, owner, lost, critical); }
            catch (Exception e) { Log.Error("nie da się pokazać trafienia: " + e); }
        }
    }
}
