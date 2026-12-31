using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace PikselytMod
{
    /// <summary>Klocki, z których zbudowane są paski i liczby.</summary>
    internal static class Ui
    {
        public static readonly Color Ink = new Color(0.03f, 0.03f, 0.05f, 0.85f);
        public static readonly Color Silk = new Color(0.95f, 0.93f, 0.88f);
        public static readonly Color Cloak = new Color(0.72f, 0.16f, 0.22f);
        public static readonly Color Gold = new Color(1f, 0.8f, 0.35f);
        private static Font font;

        public static RectTransform Rect(string name, Transform parent, Vector2 size)
        {
            var t = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            t.SetParent(parent, false);
            t.sizeDelta = size;
            return t;
        }

        public static RectTransform Box(string name, Transform parent, Color color, Vector2 size)
        {
            RectTransform t = Rect(name, parent, size);
            var image = t.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return t;
        }

        /// <summary>Napis krojem z menu gry.</summary>
        public static Text Label(Transform parent, int size, Color color)
        {
            if (!font) font = Resources.FindObjectsOfTypeAll<Font>().FirstOrDefault(f => f.name == "TrajanPro-Bold") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            RectTransform t = Rect("Napis", parent, new Vector2(800, 60));
            var text = t.gameObject.AddComponent<Text>();
            text.font = font;
            text.fontSize = size;
            text.color = color;
            text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false;
            var outline = t.gameObject.AddComponent<Outline>();
            outline.effectColor = Ink;
            outline.effectDistance = new Vector2(2, -2);
            return text;
        }
    }

    /// <summary>Pasek zdrowia: jasne zdrowie, czerwony ślad po ostatnim ciosie, romby na końcach jak w ozdobnikach menu.</summary>
    internal class Bar
    {
        public readonly RectTransform Root;
        public readonly float Width;
        public float LastHit;
        private readonly RectTransform frame, fill, lost;
        private readonly CanvasGroup group;
        private readonly Text number;
        private float shown;

        public Bar(Transform canvas, float width, float height, float start, Vector2 numberAt, int numberSize)
        {
            Width = width;
            shown = start;
            Root = Ui.Rect("Zdrowie", canvas, Vector2.zero);
            group = Root.gameObject.AddComponent<CanvasGroup>();
            frame = Ui.Rect("Pasek", Root, new Vector2(width, height));
            Ui.Box("Tło", frame, Ui.Ink, new Vector2(width + 6, height + 6));
            foreach (int side in new[] { -1, 1 })
            {
                RectTransform gem = Ui.Box("Romb", frame, Ui.Silk, Vector2.one * (height + 1));
                gem.anchoredPosition = new Vector2(side * (width / 2 + height + 1), 0);
                gem.localRotation = Quaternion.Euler(0, 0, 45);
            }
            lost = Part(Ui.Cloak);
            fill = Part(Ui.Silk);
            number = Ui.Label(Root, numberSize, Ui.Silk);
            number.rectTransform.anchoredPosition = numberAt;
        }

        private RectTransform Part(Color color)
        {
            RectTransform t = Ui.Box("Część", frame, color, Vector2.zero);
            t.anchorMin = Vector2.zero;
            t.anchorMax = new Vector2(0, 1);
            t.pivot = new Vector2(0, 0.5f);
            return t;
        }

        public void Set(int hp, int full, float alpha, HealthDisplay mode)
        {
            float now = Mathf.Clamp01((float)hp / full);
            if (Time.time - LastHit > 0.35f) shown = Mathf.MoveTowards(shown, now, Time.deltaTime * 1.2f);
            shown = Mathf.Max(shown, now);
            fill.sizeDelta = new Vector2(Width * now, 0);
            lost.sizeDelta = new Vector2(Width * shown, 0);
            group.alpha = alpha;
            frame.gameObject.SetActive(mode != HealthDisplay.Liczba);
            number.gameObject.SetActive(mode != HealthDisplay.Pasek);
            number.text = hp + " / " + full;
        }

        public void Remove() => Object.Destroy(Root.gameObject);
    }
}
