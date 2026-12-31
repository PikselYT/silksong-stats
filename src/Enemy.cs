using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using TeamCherry.Localization;
using UnityEngine;

namespace PikselytMod
{
    /// <summary>Co mod wie o jednym przeciwniku.</summary>
    internal class Enemy
    {
        private static readonly FieldInfo journalRecord = AccessTools.Field(typeof(EnemyDeathEffects), "journalRecord");
        private const int BossHealth = 150; // próg odsiewa rzadkie drobne stworzenia

        /// <summary>
        /// Prawie połowa bossów nie ma w grze przypiętego wpisu z dziennika łowcy. Zwykle wpis nazywa się tak jak przeciwnik na scenie,
        /// a tu są wyjątki. Bez wpisu nie wiadomo ani jak boss ma na imię, ani że to boss.
        /// </summary>
        private static readonly Dictionary<string, string> journalNames = new Dictionary<string, string>
        {
            { "Blue Angel", "Blueblood Angel" }, { "Dancer A", "Clockwork Dancer" }, { "Dancer B", "Clockwork Dancer" },
            { "Dock Guard Slasher", "Dock Guard Thrower" }, { "Lost Lace Boss", "Lost Lace" },
            { "Mossbone Mother A", "Mossbone Mother" }, { "Mossbone Mother B", "Mossbone Mother" }, { "Garmond Fighter", "Garmond" }
        };

        /// <summary>Bracia mają w dzienniku jeden wspólny wpis, a każdy ma swój pasek, więc bierzemy imiona z tytułów na ekranie.</summary>
        private static readonly Dictionary<string, string> titles = new Dictionary<string, string>
        {
            { "Dock Guard Slasher", "DOCK_GUARD_SOLO_MAIN" }, { "Dock Guard Thrower", "DOCK_GUARD_THROWER_MAIN" }
        };

        /// <summary>Bossowie, z którymi walczy się więcej niż raz, więc dziennik nie odróżnia ich od zwykłych wrogów. Mszysta Matka ma też mniej zdrowia niż próg.</summary>
        private static readonly HashSet<string> repeatedBosses = new HashSet<string> { "Mossbone Mother", "Lace", "Bone Flyer Giant", "Coral Conch Driller Giant" };

        private const int Placeholder = 9999; // między fazami gra daje czasem bossowi sztuczne zdrowie, np. 99999

        public readonly HealthManager Health;
        /// <summary>Najwyższe zdrowie, jakie mod widział. Pamiętane także wtedy, gdy pasek zniknął albo jest wyłączony.</summary>
        public int Full;
        public bool IsBoss;
        /// <summary>Dziennik łowcy: bossa wystarczy pokonać raz, zwykłych wrogów wiele razy.</summary>
        public readonly bool KilledOnce;
        private readonly EnemyJournalRecord record;
        private readonly string title;
        private readonly bool repeated;
        private readonly Collider2D body;
        private readonly Renderer picture;

        public Enemy(HealthManager health)
        {
            Health = health;
            body = health.GetComponent<Collider2D>();
            picture = health.GetComponent<Renderer>();
            var death = health.GetComponent<EnemyDeathEffects>();
            string name = health.name.Replace("(Clone)", "").Trim();
            record = death ? journalRecord.GetValue(death) as EnemyJournalRecord : null;
            if (!record) record = EnemyJournalManager.GetRecord(journalNames.TryGetValue(name, out string other) ? other : name);
            titles.TryGetValue(name, out title);
            repeated = record && repeatedBosses.Contains(record.name);
            KilledOnce = record && record.KillsRequired <= 1;
            Notice(health.hp);
        }

        public string Name => title != null ? new LocalisedString("Titles", title).ToString() : record ? record.DisplayName.ToString() : "";

        public bool Alive => Health && Health.hp > 0 && !Health.isDead && Health.gameObject.activeInHierarchy;

        /// <summary>Śpiący boss i wróg czekający w zasadzce mają wyłączony obszar trafień.</summary>
        public bool Active => Alive && (!body || body.enabled);

        /// <summary>Boss bierze udział w walce także wtedy, gdy chwilowo nie da się go trafić, ale go widać.</summary>
        public bool Present => Active || Alive && picture && picture.isVisible;

        /// <summary>Czy zdrowie jest prawdziwe, a nie wpisane przez grę na czas zmiany fazy.</summary>
        public bool RealHealth => Health.hp < Placeholder;

        /// <summary>Niektórzy bossowie dostają prawdziwe zdrowie dopiero na początku walki, więc przy każdym odczycie sprawdzamy, czy to już boss.</summary>
        public void Notice(int hp)
        {
            if (hp < Placeholder) Full = Mathf.Max(Full, hp);
            if (repeated || KilledOnce && Full >= BossHealth) IsBoss = true;
        }

        public Bounds Body => body && body.enabled ? body.bounds : new Bounds(Health.transform.TransformPoint(Health.EffectOrigin), Vector3.one);

        /// <summary>Widoczna sylwetka. Obrazek ataku bywa ogromny, więc liczy się najwyżej jedna dodatkowa wysokość ciała.</summary>
        public Bounds Shape
        {
            get
            {
                Bounds b = Body;
                if (!picture || !picture.enabled) return b;
                float top = Mathf.Clamp(picture.bounds.max.y, b.max.y, b.max.y + b.size.y), bottom = Mathf.Clamp(picture.bounds.min.y, b.min.y - b.size.y / 2, b.min.y);
                b.SetMinMax(new Vector3(b.min.x, bottom, b.min.z), new Vector3(b.max.x, top, b.max.z));
                return b;
            }
        }
    }
}
