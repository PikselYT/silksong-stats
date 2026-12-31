using System.Linq;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace PikselytMod
{
    /// <summary>Co mod wie o jednym przeciwniku.</summary>
    internal class Enemy
    {
        private static readonly FieldInfo journalRecord = AccessTools.Field(typeof(EnemyDeathEffects), "journalRecord");
        private static readonly FieldInfo battleStarted = AccessTools.Field(typeof(BattleScene), "started");

        public readonly HealthManager Health;
        /// <summary>Najwyższe zdrowie, jakie mod widział. Pamiętane także wtedy, gdy pasek zniknął albo jest wyłączony.</summary>
        public int Full;
        public readonly bool IsBoss;
        private readonly EnemyJournalRecord record;
        private readonly BattleScene battle;
        private readonly Collider2D body;
        private readonly Renderer picture;

        public Enemy(HealthManager health)
        {
            Health = health;
            Full = health.hp;
            body = health.GetComponent<Collider2D>();
            picture = health.GetComponent<Renderer>();
            battle = health.GetComponentInParent<BattleScene>(true);
            var death = health.GetComponent<EnemyDeathEffects>();
            record = death ? journalRecord.GetValue(death) as EnemyJournalRecord : null;
            // Dziennik łowcy: bossa wystarczy pokonać raz, zwykłych wrogów wiele razy. Próg zdrowia odsiewa rzadkie drobne stworzenia.
            IsBoss = health.hp >= 150 && record && record.KillsRequired <= 1;
        }

        public string Name => record ? record.DisplayName.ToString() : "";

        public bool Alive => Health && Health.hp > 0 && !Health.isDead && Health.gameObject.activeInHierarchy;

        /// <summary>Śpiący boss i wróg czekający w zasadzce mają wyłączony obszar trafień.</summary>
        public bool Active => Alive && (!body || body.enabled);

        /// <summary>Walka na zamkniętej arenie trwa, więc pasek bossa może się pokazać przed pierwszym ciosem.</summary>
        public bool InBattle => battle && (bool)battleStarted.GetValue(battle) && Active;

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
