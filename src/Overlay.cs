using System.Collections.Generic;
using System.Linq;
using GlobalEnums;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace PikselytMod
{
    public enum HealthDisplay { Wylaczone, Pasek, Liczba, PasekILiczba }

    /// <summary>Paski zdrowia i liczby obrażeń rysowane nad grą. Rozmiary są w pikselach ekranu o wysokości 1080.</summary>
    internal class Overlay : MonoBehaviour
    {
        public static HealthDisplay Health, BossHealth;
        public static bool Damage;

        private const float ShowSeconds = 4f, FadeSeconds = 0.5f, DeadSeconds = 0.8f, NumberSeconds = 0.9f;
        /// <summary>Boss w skoku albo teleporcie na chwilę znika. Pasek czeka tyle sekund, zanim uzna, że walka się skończyła.</summary>
        private const float BossAwaySeconds = 4f;
        private const int MaxBosses = 3;

        private class EnemyBar { public Enemy Enemy; public Bar Bar; public float Above, Below; public Vector3 Feet; public int LastHp; }
        private class BossBar { public Enemy Enemy; public Bar Bar; public Text Name; public float LastActive, Born; public int LastHp; }
        private class Number { public Text Text; public Vector3 World; public float Born, Side; }

        private static readonly Dictionary<HealthManager, Enemy> enemies = new Dictionary<HealthManager, Enemy>();
        private readonly List<EnemyBar> bars = new List<EnemyBar>();
        private readonly List<BossBar> bosses = new List<BossBar>();
        private readonly List<Number> numbers = new List<Number>();
        private RectTransform canvas;
        private float nextSearch;

        public static void Install()
        {
            var go = new GameObject(ModInfo.Id + ".Overlay") { hideFlags = HideFlags.HideAndDontSave };
            DontDestroyOnLoad(go);
            HitWatch.Hit += go.AddComponent<Overlay>().OnHit;
        }

        private void Awake()
        {
            var go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler));
            go.transform.SetParent(transform, false);
            go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 1;
            canvas = (RectTransform)go.transform;
            SceneManager.activeSceneChanged += (from, to) => Clear();
        }

        /// <summary>Nic z poprzedniej lokacji nie przechodzi do następnej, nawet na czas wygaszania.</summary>
        private void Clear()
        {
            foreach (EnemyBar b in bars) b.Bar.Remove();
            foreach (BossBar b in bosses) b.Bar.Remove();
            foreach (Number n in numbers) Destroy(n.Text.gameObject);
            bars.Clear();
            bosses.Clear();
            numbers.Clear();
        }

        internal static Enemy Know(HealthManager h)
        {
            if (enemies.TryGetValue(h, out Enemy e)) return e;
            foreach (HealthManager gone in enemies.Keys.Where(x => !x).ToArray()) enemies.Remove(gone); // wrogowie z poprzednich pokojów
            return enemies[h] = new Enemy(h);
        }

        private void OnHit(HealthManager target, HealthManager owner, int lost, bool critical)
        {
            Enemy enemy = Know(owner);
            enemy.Notice(owner.hp + lost);
            // Cios śmiertelny wyłącza przeciwnika, zanim tu dotrzemy, więc o aktywność pytamy tylko żywych.
            if (enemy.Alive && !enemy.Active) return;
            if (enemy.IsBoss) { if (BossHealth != HealthDisplay.Wylaczone) Show(enemy, lost).Bar.LastHit = Time.time; }
            else if (Health != HealthDisplay.Wylaczone)
            {
                EnemyBar b = bars.Find(x => x.Enemy == enemy);
                if (b == null)
                {
                    float width = Mathf.Clamp(60 + enemy.Full * 0.6f, 80, 200);
                    bars.Add(b = new EnemyBar { Enemy = enemy, Bar = new Bar(canvas, width, 8, (float)(owner.hp + lost) / enemy.Full, new Vector2(0, 24), 24) });
                    Measure(b, 1);
                }
                b.Bar.LastHit = Time.time;
            }
            if (Damage)
            {
                // Obok ciała, po stronie przeciwnej do Hornet, żeby nie zasłaniać ani jej, ani paska.
                Bounds body = owner == target ? enemy.Body : new Enemy(target).Body;
                HeroController hero = HeroController.SilentInstance;
                int side = hero && hero.transform.position.x > body.center.x ? -1 : 1;
                Text text = Ui.Label(canvas, critical ? 44 : 34, critical ? Ui.Gold : Ui.Silk);
                text.text = lost.ToString();
                numbers.Add(new Number { Text = text, World = body.center + new Vector3(side * body.extents.x, 0, 0), Born = Time.time, Side = side * Random.Range(45f, 85f) });
            }
        }

        private BossBar Show(Enemy enemy, int lost)
        {
            BossBar b = bosses.Find(x => x.Enemy == enemy);
            if (b != null) return b;
            b = new BossBar { Enemy = enemy, Bar = new Bar(canvas, 520, 12, (float)(enemy.Health.hp + lost) / enemy.Full, new Vector2(0, -26), 22), Born = Time.time, LastActive = Time.time, LastHp = Mathf.Min(enemy.Health.hp, enemy.Full) };
            b.Name = Ui.Label(b.Bar.Root, 30, Ui.Silk);
            b.Name.rectTransform.anchoredPosition = new Vector2(0, 30);
            bosses.Add(b);
            return b;
        }

        /// <summary>Boss dostaje pasek od początku walki, a nie od pierwszego ciosu.</summary>
        private void FindBosses()
        {
            if (Time.time < nextSearch) return;
            nextSearch = Time.time + 0.5f;
            foreach (HealthManager h in FindObjectsByType<HealthManager>(FindObjectsSortMode.None))
            {
                Enemy e = Know(h);
                e.Notice(h.hp);
                if (e.IsBoss && e.Present && FightSign.Given()) Show(e, 0);
            }
        }

        private void LateUpdate()
        {
            GameManager gm = GameManager.SilentInstance;
            GameCameras cameras = GameCameras.SilentInstance;
            Camera cam = cameras ? cameras.mainCamera : null;
            bool visible = gm && cam && gm.GameState == GameState.PLAYING && !PlayerData.instance.isInventoryOpen;
            canvas.gameObject.SetActive(visible);
            if (visible && BossHealth != HealthDisplay.Wylaczone) FindBosses();
            if (!cam) return;

            for (int i = bars.Count - 1; i >= 0; i--) if (!Draw(bars[i], cam)) { bars[i].Bar.Remove(); bars.RemoveAt(i); }
            for (int i = bosses.Count - 1; i >= 0; i--) if (!Draw(bosses[i])) { bosses[i].Bar.Remove(); bosses.RemoveAt(i); }
            for (int i = 0; i < bosses.Count; i++)
            {
                bosses[i].Bar.Root.gameObject.SetActive(i < MaxBosses);
                bosses[i].Bar.Root.anchoredPosition = new Vector2(0, canvas.rect.height / 2 - 70 - i * 84);
            }
            for (int i = numbers.Count - 1; i >= 0; i--) if (!Draw(numbers[i], cam)) { Destroy(numbers[i].Text.gameObject); numbers.RemoveAt(i); }
        }

        private bool Draw(BossBar b)
        {
            bool alive = b.Enemy.Alive;
            if (b.Enemy.Present) b.LastActive = Time.time;
            if (alive) { if (b.Enemy.RealHealth) b.LastHp = b.Enemy.Health.hp; }
            else if (b.Enemy.Health && b.Enemy.Health.hp <= 0) b.LastHp = 0;
            float left = b.LastActive + (alive ? BossAwaySeconds : 1.5f) - Time.time;
            if (left <= 0 || BossHealth == HealthDisplay.Wylaczone) return false;
            b.Name.text = b.Enemy.Name; // co klatkę, bo klawisz F3 ze spolszczenia zmienia język w trakcie walki
            b.Bar.Set(b.LastHp, b.Enemy.Full, Mathf.Min(Mathf.Clamp01(left / FadeSeconds), Mathf.Clamp01((Time.time - b.Born) / FadeSeconds)), BossHealth);
            return true;
        }

        private bool Draw(EnemyBar b, Camera cam)
        {
            bool active = b.Enemy.Active, alive = b.Enemy.Alive;
            float left = b.Bar.LastHit + (alive ? ShowSeconds : DeadSeconds) - Time.time;
            if (left <= 0 || Health == HealthDisplay.Wylaczone) return false;
            if (active) Measure(b, Time.deltaTime * 6);
            if (alive) b.LastHp = b.Enemy.Health.hp; else b.LastHp = 0;

            Vector2 half = canvas.rect.size / 2;
            // Przeciwnik poza kadrem nie ma paska: dosunięty do brzegu wyglądałby, jakby należał do nikogo.
            Vector2 middle = OnCanvas(cam, b.Feet + new Vector3(0, (b.Above + b.Below) / 2, 0));
            bool inView = Mathf.Abs(middle.x) <= half.x && Mathf.Abs(middle.y) <= half.y;
            b.Bar.Root.gameObject.SetActive(inView);
            if (!inView) return true;
            Vector2 at = OnCanvas(cam, b.Feet + new Vector3(0, b.Above, 0)) + new Vector2(0, 20);
            if (at.y > half.y - 60) at = OnCanvas(cam, b.Feet + new Vector3(0, b.Below, 0)) - new Vector2(0, 40); // nad głową nie ma miejsca
            at.x = Mathf.Clamp(at.x, -half.x + b.Bar.Width / 2 + 30, half.x - b.Bar.Width / 2 - 30);
            b.Bar.Root.anchoredPosition = at;
            b.Bar.Set(b.LastHp, b.Enemy.Full, Mathf.Clamp01(left / FadeSeconds), Health);
            return true;
        }

        /// <summary>Wysokość sylwetki zmienia się co klatkę animacji, więc pasek dochodzi do niej płynnie.</summary>
        private static void Measure(EnemyBar b, float speed)
        {
            Bounds shape = b.Enemy.Shape;
            float y = b.Enemy.Health.transform.position.y;
            b.Feet = new Vector3(shape.center.x, y, shape.center.z);
            b.Above = Mathf.Lerp(b.Above, shape.max.y - y, speed);
            b.Below = Mathf.Lerp(b.Below, shape.min.y - y, speed);
        }

        private bool Draw(Number n, Camera cam)
        {
            float t = (Time.time - n.Born) / NumberSeconds;
            if (t >= 1) return false;
            float rise = 1 - (1 - t) * (1 - t);
            n.Text.rectTransform.anchoredPosition = OnCanvas(cam, n.World) + new Vector2(n.Side, 20 + 70 * rise);
            n.Text.canvasRenderer.SetAlpha(Mathf.Clamp01((1 - t) * 2.5f));
            return true;
        }

        private Vector2 OnCanvas(Camera cam, Vector3 world)
        {
            Vector3 v = cam.WorldToViewportPoint(world);
            Rect r = cam.rect; // przy nietypowych proporcjach gra zostawia czarne pasy
            return Vector2.Scale(new Vector2(r.x + v.x * r.width - 0.5f, r.y + v.y * r.height - 0.5f), canvas.rect.size);
        }
    }
}
