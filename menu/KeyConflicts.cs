using System;
using System.Collections.Generic;
using System.Linq;

namespace PikselytMenu
{
    public sealed class KeyUse { public string Mod, Option, Key; }

    /// <summary>Klawisze ustawione w więcej niż jednym miejscu.</summary>
    public static class KeyConflicts
    {
        public static List<List<KeyUse>> Find(IEnumerable<KeyUse> uses) =>
            uses.Where(u => !string.IsNullOrEmpty(u.Key) && u.Key != "None")
                .GroupBy(u => Normal(u.Key), StringComparer.OrdinalIgnoreCase)
                .Where(g => g.Count() > 1).Select(g => g.ToList()).ToList();

        // Stary i nowy system wejścia Unity inaczej nazywają cyfry i Enter.
        private static string Normal(string key) => key.Replace("Alpha", "Digit").Replace("Return", "Enter");
    }
}
