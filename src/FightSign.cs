using System.Linq;
using HarmonyLib;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PikselytMod
{
    /// <summary>
    /// Skąd wiadomo, że walka z bossem się zaczęła: gra pokazała tytuł bossa, boss zaryczał, zamknęły się bramy areny albo ruszyły jej fale.
    /// Żaden z tych znaków nie występuje u wszystkich bossów, dlatego są cztery. Znak dotyczy tylko obecnej lokacji.
    /// </summary>
    internal static class FightSign
    {
        private const int RoarerHealth = 500; // zwykli wrogowie też czasem ryczą, ale mają mniej zdrowia
        private static readonly System.Reflection.FieldInfo battleStarted = AccessTools.Field(typeof(BattleScene), "started");
        private static bool seen;

        public static void Install(Harmony harmony)
        {
            SceneManager.activeSceneChanged += (from, to) => seen = false;
            harmony.PatchAll(typeof(Title));
            harmony.PatchAll(typeof(Roar));
            harmony.PatchAll(typeof(RoarV2));
        }

        /// <summary>Bramy i fale sprawdza dopiero wtedy, gdy nie było tytułu ani ryku. Wołać tylko, gdy w lokacji jest boss.</summary>
        public static bool Given()
        {
            return seen = seen
                || Object.FindObjectsByType<BattleScene>(FindObjectsSortMode.None).Any(b => (bool)battleStarted.GetValue(b))
                || Object.FindObjectsByType<PlayMakerFSM>(FindObjectsSortMode.None).Any(f => f.FsmName == "BG Control" && (f.ActiveStateName.StartsWith("Close") || f.ActiveStateName == "Quick Close"));
        }

        private static void Roared(FsmStateAction action)
        {
            HealthManager who = action.Owner ? action.Owner.GetComponentInParent<HealthManager>() : null;
            if (who)
            {
                Enemy enemy = Overlay.Know(who);
                if (!enemy.IsBoss && !enemy.KilledOnce && who.hp < RoarerHealth) return;
                enemy.IsBoss = true;
            }
            seen = true;
        }

        [HarmonyPatch(typeof(DisplayBossTitle), nameof(DisplayBossTitle.OnEnter))]
        private static class Title { private static void Prefix() => seen = true; }

        [HarmonyPatch(typeof(StartRoarEmitter), nameof(StartRoarEmitter.OnEnter))]
        private static class Roar { private static void Prefix(StartRoarEmitter __instance) => Roared(__instance); }

        [HarmonyPatch(typeof(StartRoarEmitterV2), nameof(StartRoarEmitterV2.OnEnter))]
        private static class RoarV2 { private static void Prefix(StartRoarEmitterV2 __instance) => Roared(__instance); }
    }
}
