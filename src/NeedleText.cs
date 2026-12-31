using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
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
            __result += "\n\n" + Line(Texts.Get(Texts.T.Damage), Levels(), PlayerData.instance.nailUpgrades);
        }

        /// <summary>Tyle znaków mieści się w jednym wierszu opisu (najwęższe pole: umiejętności). Znak azjatycki liczy się za dwa.</summary>
        private const int LineWidth = 33;

        /// <summary>„Obrażenia: 5 / 9 / 13”. Gdy wiersz byłby za długi, a po japońsku zawsze (spacje w tym kroju są bardzo szerokie), ukośniki są bez odstępów.</summary>
        internal static string Line(string label, int[] values, int current)
        {
            label += Texts.Get(Texts.T.Colon);
            int width = (label + string.Join(" / ", values.Select(v => v.ToString()).ToArray())).Sum(c => c >= 0x2E80 ? 2 : 1);
            string slash = width > LineWidth || Texts.Current == "ja" ? "/" : " / ";
            return label + string.Join(Dim + slash + End, values.Select((v, i) => i == current ? v.ToString() : Dim + v + End).ToArray());
        }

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
    }
}
