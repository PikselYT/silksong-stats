using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BepInEx;
using BepInEx.Configuration;
using UnityEngine;

namespace PikselytMenu
{
    /// <summary>Panel z opcjami modów. Działa w każdej grze, także tam, gdzie nikt nie wpiął jeszcze zakładki w menu.</summary>
    public class OptionsPanel : MonoBehaviour
    {
        internal ConfigEntry<KeyCode> Hotkey;
        internal List<Option> Options = new List<Option>();
        private List<List<KeyUse>> conflicts = new List<List<KeyUse>>();
        private bool open, cursorWas;
        private CursorLockMode lockWas;
        private Vector2 scroll;
        private Rect window = new Rect(40, 40, 640, 560);

        private IEnumerator Start()
        {
            yield return null; // po pierwszej klatce wczytane są już wszystkie mody
            Refresh();
            Log.Info("menu " + MenuInfo.Wersja + ", opcje: " + string.Join(", ", Options.Select(o => o.Mod + "/" + o.Text.Label).ToArray()));
            foreach (var c in conflicts) Log.Info("ten sam klawisz " + c[0].Key + ": " + string.Join(", ", c.Select(u => u.Mod).ToArray()));
        }

        internal void Refresh()
        {
            try { Options = OptionList.Read(); conflicts = OptionList.Conflicts(); }
            catch (Exception e) { Log.Error("nie da się odczytać opcji modów: " + e); }
        }

        internal void SetOpen(bool on)
        {
            if (on == open) return;
            open = on;
            if (on) { Refresh(); cursorWas = Cursor.visible; lockWas = Cursor.lockState; }
            else { Cursor.visible = cursorWas; Cursor.lockState = lockWas; }
        }

        private void Update()
        {
            if (!MenuPlugin.InGameMenu && UnityInput.Current.GetKeyDown(Hotkey.Value)) SetOpen(!open);
        }

        private void LateUpdate()
        {
            if (open) { Cursor.visible = true; Cursor.lockState = CursorLockMode.None; }
        }

        private void OnGUI()
        {
            if (!open) return;
            float scale = Mathf.Max(1f, Screen.height / 1080f);
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            window = GUILayout.Window(0x504B, window, Draw, OptionList.TabTitle);
        }

        private void Draw(int id)
        {
            scroll = GUILayout.BeginScrollView(scroll);
            foreach (var mod in Options.GroupBy(o => o.Mod))
            {
                GUILayout.Space(8);
                GUILayout.Label("<b>" + mod.Key + "</b>", new GUIStyle(GUI.skin.label) { richText = true });
                foreach (Option o in mod)
                {
                    GUI.enabled = !o.Locked;
                    GUILayout.BeginHorizontal();
                    GUILayout.Label(o.Text.Label, GUILayout.Width(330));
                    if (GUILayout.Button(o.Text.Values[o.Index])) o.Set(o.Index + 1);
                    GUILayout.EndHorizontal();
                    string note = o.Text.Description;
                    if (note.Length > 0) GUILayout.Label(note, new GUIStyle(GUI.skin.label) { fontSize = 11, wordWrap = true });
                    GUI.enabled = true;
                }
            }
            foreach (var c in conflicts)
                GUILayout.Label((OptionList.Language == "pl" ? "Uwaga: klawisz " + c[0].Key + " mają ustawiony: " : "Note: the " + c[0].Key + " key is used by: ") + string.Join(", ", c.Select(u => u.Mod + " (" + u.Option + ")").ToArray()));
            GUILayout.EndScrollView();
            if (GUILayout.Button((OptionList.Language == "pl" ? "Zamknij (" : "Close (") + Hotkey.Value + ")")) SetOpen(false);
            GUI.DragWindow(new Rect(0, 0, 10000, 20));
        }
    }
}
