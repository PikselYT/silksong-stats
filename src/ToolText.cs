using System.Collections.Generic;
using System.Linq;
using GlobalSettings;
using HarmonyLib;
using UnityEngine;

namespace PikselytMod
{
    /// <summary>Pod opisem narzędzia i umiejętności: obrażenia na wszystkich poziomach torby albo igły, aktualne jasne.
    /// Pokazuje tylko to, co gra trzyma jednoznacznie. Gdy wartości jest kilka albo może ją zmienić skrypt, nie dopisuje nic.</summary>
    [HarmonyPatch(typeof(InventoryItemTool), nameof(InventoryItemTool.Description), MethodType.Getter)]
    internal static class ToolText
    {
        public static bool Enabled;
        private const int KitLevels = 5;

        /// <summary>Narzędzia z kilkoma źródłami obrażeń, w których o sile decyduje wybuch: fragment ścieżki obiektu wybuchu.</summary>
        private static readonly Dictionary<string, string> Blast = new Dictionary<string, string> { { "Lightning Rod", "explode" }, { "Silk Snare", "Blast" } };

        private static readonly AccessTools.FieldRef<DamageEnemies, DamageReference> Asset = AccessTools.FieldRefAccess<DamageEnemies, DamageReference>("damageAsset");
        private static readonly AccessTools.FieldRef<DamageEnemies, float[]> PerHit = AccessTools.FieldRefAccess<DamageEnemies, float[]>("damageMultPerHit");
        private static readonly AccessTools.FieldRef<InventoryItemTool, ToolItem> Item = AccessTools.FieldRefAccess<InventoryItemTool, ToolItem>("itemData");

        private struct Source { public bool Nail, Multi; public float Value; }
        private static Dictionary<string, Source> sources;
        private static string scene;

        private static void Postfix(InventoryItemTool __instance, ref string __result)
        {
            if (!Enabled || string.IsNullOrEmpty(__result)) return;
            string line = For(Item(__instance));
            if (line != null) __result += "\n\n" + line;
        }

        /// <summary>Gotowa linijka albo null, gdy nie da się jej podać pewnie.</summary>
        internal static string For(ToolItem tool)
        {
            if (!tool || !Find(tool.name, out var s)) return null;
            var data = PlayerData.instance;
            int current = s.Nail ? data.nailUpgrades : data.ToolKitUpgrades;
            var values = s.Nail
                ? NeedleText.Levels().Select(n => Mathf.RoundToInt(n * s.Value)).ToArray()
                : Enumerable.Range(0, KitLevels).Select(n => Mathf.RoundToInt(s.Value * (1f + n * Gameplay.ToolKitDamageIncrease))).ToArray();
            bool polish = NeedleText.Polish(), blast = Blast.ContainsKey(tool.name);
            // Całość musi się zmieścić w jednym wierszu: pole opisu ma stałą wysokość i ucina to, co wystaje, także aktualną wartość.
            string label = blast ? (polish ? "Wybuch: " : "Blast: ") : s.Multi ? (polish ? "Za trafienie: " : "Per hit: ") : polish ? "Obrażenia: " : "Damage: ";
            return label + NeedleText.Line(values, current);
        }

        private static bool Find(string tool, out Source found)
        {
            string now = GameManager.instance.sceneName;
            if (sources == null || (!sources.ContainsKey(tool) && scene != now)) { sources = Read(); scene = now; }
            return sources.TryGetValue(tool, out found);
        }

        private static Dictionary<string, Source> Read()
        {
            var result = new Dictionary<string, Source>();
            // Same wzory obiektów (bez kopii ze sceny): kopiom skrypty gry mogły już coś zmienić.
            foreach (var group in Resources.FindObjectsOfTypeAll<DamageEnemies>().Where(d => d.RepresentingTool && !d.gameObject.scene.IsValid()).GroupBy(d => d.RepresentingTool.name))
            {
                bool filtered = Blast.TryGetValue(group.Key, out string part);
                var kinds = group.Where(d => d.useNailDamage || Asset(d))
                    .Where(d => !filtered || Path(d.transform).Contains(part))
                    .Where(d => d.DamageMultiplier == 1f && (PerHit(d) == null || PerHit(d).Length == 0))
                    .Select(d => new Source { Nail = d.useNailDamage, Multi = d.multiHitter, Value = d.useNailDamage ? d.nailDamageMultiplier : Asset(d).Value })
                    .Where(s => s.Value > 0).Distinct().ToArray();
                if (kinds.Length == 1) result[group.Key] = kinds[0];
            }
            return result;
        }

        private static string Path(Transform t) => t.parent ? Path(t.parent) + "/" + t.name : t.name;
    }
}
