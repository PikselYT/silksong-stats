using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using BepInEx.Bootstrap;
using HarmonyLib;

namespace PikselytMod
{
    /// <summary>Pod opisem igły w ekwipunku: obrażenia na wszystkich poziomach ulepszenia, aktualne jasne, pozostałe wygaszone.</summary>
    [HarmonyPatch(typeof(InventoryItemNail), nameof(InventoryItemNail.Description), MethodType.Getter)]
    internal static class NeedleText
    {
        public static bool Enabled;
        private const string Dim = "<color=#FFFFFF60>", End = "</color>";
        private static int[] levels;

        private static void Postfix(ref string __result)
        {
            if (!Enabled || string.IsNullOrEmpty(__result)) return;
            __result += "\n\n" + (Polish() ? "Obrażenia: " : "Damage: ") + Line(Levels(), PlayerData.instance.nailUpgrades);
        }

        internal static string Line(int[] values, int current) =>
            string.Join(Dim + " / " + End, values.Select((v, i) => i == current ? v.ToString() : Dim + v + End).ToArray());

        /// <summary>Wartości podaje sama gra. Pyta o nie pusty, osobny obiekt PlayerData, więc zapis gracza jest nietknięty.</summary>
        internal static int[] Levels()
        {
            if (levels != null) return levels;
            var blank = (PlayerData)FormatterServices.GetUninitializedObject(typeof(PlayerData));
            var found = new List<int>();
            for (blank.nailUpgrades = 0; blank.nailUpgrades < 20; blank.nailUpgrades++)
            {
                int damage = blank.nailDamage;
                if (found.Count > 0 && found[found.Count - 1] == damage) break;
                found.Add(damage);
            }
            return levels = found.ToArray();
        }

        internal static bool Polish() => Chainloader.PluginInfos.TryGetValue("pikselyt.silksong.pl", out var info) && (object)info.Instance != null
            && info.Instance.Config.TryGetEntry<bool>("Spolszczenie", "Wlaczone", out var on) && on.Value;
    }
}
