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

        /// <summary>Narzędzia z kilkoma źródłami obrażeń: fragment ścieżki obiektu, który jest głównym.</summary>
        private static readonly Dictionary<string, string> Main = new Dictionary<string, string> { { "Lightning Rod", "explode" }, { "Silk Snare", "Blast" }, { "Sting Shard", "Tool Barb/Damager" } };
        private static readonly HashSet<string> Blast = new HashSet<string> { "Lightning Rod", "Silk Snare" };

        /// <summary>Ile razy trafia jedno użycie umiejętności. Gra nie trzyma tego w jednym polu, więc liczby są zmierzone na stojącym przeciwniku (część „toolcount” w silksong-viewer).</summary>
        private static readonly Dictionary<string, int> Hits = new Dictionary<string, int> { { "Thread Sphere", 5 }, { "Parry", 4 }, { "Silk Boss Needle", 3 }, { "Silk Bomb", 9 } };

        /// <summary>Wybuchy padają w losowych miejscach, więc suma to górna granica, a nie zwykły wynik.</summary>
        private const string Scattered = "Silk Bomb";

        private static readonly AccessTools.FieldRef<DamageEnemies, DamageReference> Asset = AccessTools.FieldRefAccess<DamageEnemies, DamageReference>("damageAsset");
        private static readonly AccessTools.FieldRef<DamageEnemies, float[]> PerHit = AccessTools.FieldRefAccess<DamageEnemies, float[]>("damageMultPerHit");
        private static readonly AccessTools.FieldRef<InventoryItemTool, ToolItem> Item = AccessTools.FieldRefAccess<InventoryItemTool, ToolItem>("itemData");

        private struct Source { public bool Nail; public float Value, LagMultiplier; public int LagHits, LagDamage; }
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
            bool polish = NeedleText.Polish();
            // Każda linijka musi się zmieścić w jednym wierszu: pole opisu ma stałą wysokość i ucina to, co wystaje, także aktualną wartość.
            bool many = Hits.TryGetValue(tool.name, out int hits);
            if (!many) hits = 1;
            string text = (many ? (polish ? "Cios (×" : "Hit (×") + hits + "): " : Blast.Contains(tool.name) ? (polish ? "Wybuch: " : "Blast: ") : polish ? "Obrażenia: " : "Damage: ")
                + NeedleText.Line(values, current);
            bool lag = tool.Type == ToolItemType.Skill && s.LagHits > 0;
            if (!many && !lag) return text;
            var nail = NeedleText.Levels();
            var total = values.Select((v, i) => v * hits + (lag ? s.LagHits * (s.LagMultiplier > 0 ? Mathf.RoundToInt(nail[i] * s.LagMultiplier) : s.LagDamage) : 0)).ToArray();
            return text + "\n" + (tool.name == Scattered ? (polish ? "Maks.: " : "Max: ") : polish ? "Łącznie: " : "Total: ") + NeedleText.Line(total, current);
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
                bool filtered = Main.TryGetValue(group.Key, out string part);
                var kinds = group.Where(d => d.useNailDamage || Asset(d))
                    .Where(d => !filtered || Path(d.transform).Contains(part))
                    .Where(d => d.DamageMultiplier == 1f && (PerHit(d) == null || PerHit(d).Length == 0))
                    .Select(d =>
                    {
                        var lag = d.LagHits;
                        bool has = lag != null && lag.ShouldDoLagHits();
                        return new Source
                        {
                            Nail = d.useNailDamage, Value = d.useNailDamage ? d.nailDamageMultiplier : Asset(d).Value,
                            LagHits = has ? lag.HitCount : 0, LagMultiplier = has && lag.UseNailDamage ? lag.NailDamageMultiplier : 0, LagDamage = has && !lag.UseNailDamage ? lag.HitDamage : 0
                        };
                    })
                    .Where(s => s.Value > 0).Distinct().ToArray();
                if (kinds.Length == 1) result[group.Key] = kinds[0];
            }
            return result;
        }

        private static string Path(Transform t) => t.parent ? Path(t.parent) + "/" + t.name : t.name;
    }
}
