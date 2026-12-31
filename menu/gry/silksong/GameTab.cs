using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BepInEx.Bootstrap;
using GlobalEnums;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PikselytMenu
{
    /// <summary>
    /// Zakładka „Mody" w menu Silksonga: lista modów, a pod każdym osobny ekran z jego opcjami.
    /// Ekrany, przyciski i wiersze są kopiami elementów gry, więc wyglądają i działają jak reszta menu (klawiatura, mysz, pad).
    /// Otwarty ekran zajmuje w UIManager miejsce „Options" (wejście z menu głównego) albo „Game Options" (wejście z opcji).
    /// Gra cofa, chowa i wznawia rozgrywkę zawsze przez ekran z tego miejsca, więc robi to także z naszymi.
    /// </summary>
    internal static class GameTab
    {
        /// <summary>Początek nazw naszych ekranów. Spolszczenie poznaje po nim napisy, których nie ma tłumaczyć.</summary>
        private const string ScreenName = "PikselytMenu";
        /// <summary>Tak samo gra przygasza własne opcje, które zależą od innej.</summary>
        private const float Faded = 0.5f;
        /// <summary>O ile na prawo od środka ekranu zaczyna się kolumna ze stanem modów.</summary>
        private const float StateColumn = 420;

        private static readonly FieldInfo entriesField = AccessTools.Field(typeof(MenuButtonList), "entries");
        private static readonly Type entryType = entriesField.FieldType.GetElementType();
        private static readonly FieldInfo entrySelectable = AccessTools.Field(entryType, "selectable");
        private static readonly FieldInfo entryRequired = AccessTools.Field(entryType, "otherRequired"), entryGroup = AccessTools.Field(entryType, "group");

        private static readonly Dictionary<MenuOptionHorizontal, Option> rows = new Dictionary<MenuOptionHorizontal, Option>();
        private static readonly List<Text> titles = new List<Text>();
        /// <summary>Napisy, które trzeba podmienić po zmianie języka: nazwy modów, opcji i ich wartości.</summary>
        private static readonly List<Action> texts = new List<Action>();
        /// <summary>To, co zależy od włączników modów: stan na liście i blokada opcji.</summary>
        private static readonly List<Action> switches = new List<Action>();
        private static string shownLanguage;
        private static UIManager builtFor;
        private static MenuScreen gameOptions, optionsScreen, list;
        private static bool openingFromMain, listening;

        /// <summary>Zakładka jest w menu gry, więc panel pod klawiszem nie jest potrzebny.</summary>
        public static bool Active { get; private set; }

        public static void Install()
        {
            var harmony = new Harmony(MenuInfo.Id);
            foreach (Type patch in new[] { typeof(MenuReady), typeof(OpenGameOptions), typeof(OpenOptions), typeof(OptionChanged), typeof(LanguageChanged) }) harmony.PatchAll(patch);
        }

        [HarmonyPatch(typeof(UIManager), "Start")]
        private static class MenuReady
        {
            private static void Postfix(UIManager __instance)
            {
                if (builtFor == __instance || __instance != UIManager.instance) return;
                // Dopiero tutaj, bo przy starcie menu BepInEx mógł jeszcze nie wczytać spolszczenia.
                if (Chainloader.PluginInfos.TryGetValue("pikselyt.silksong.pl", out var polish) && polish.Metadata.Version < new Version(2, 2, 0))
                {
                    Log.Info("spolszczenie " + polish.Metadata.Version + " ma własną zakładkę Mody. Zaktualizuj je do 2.2.0, a opcje wszystkich modów będą w jednym miejscu. Do tego czasu opcje są w panelu.");
                    return;
                }
                try { Build(__instance); }
                catch (Exception e) { Active = false; Log.Error("nie da się dodać zakładki Mody, opcje są w panelu: " + e); }
            }
        }

        /// <summary>Zwykłe „Game Options" dostaje z powrotem swój ekran.</summary>
        [HarmonyPatch(typeof(UIManager), "UIGoToGameOptionsMenu")]
        private static class OpenGameOptions
        {
            private static void Prefix(UIManager __instance)
            {
                if (builtFor == __instance && gameOptions) __instance.gameOptionsMenuScreen = gameOptions;
            }
        }

        /// <summary>To samo dla „Options", bo z menu głównego zakładka otwiera się w ich miejscu.</summary>
        [HarmonyPatch(typeof(UIManager), "GoToOptionsMenu")]
        private static class OpenOptions
        {
            private static void Prefix(UIManager __instance)
            {
                if (builtFor == __instance && optionsScreen && !openingFromMain) __instance.optionsMenuScreen = optionsScreen;
            }
        }

        [HarmonyPatch(typeof(MenuOptionHorizontal), "UpdateSetting")]
        private static class OptionChanged
        {
            private static void Postfix(MenuOptionHorizontal __instance)
            {
                if (!rows.TryGetValue(__instance, out Option o)) return;
                try { o.Set(__instance.selectedOptionIndex); }
                catch (Exception e) { Log.Error("mod " + o.Mod + " nie przyjął zmiany opcji " + o.Text.Label + ": " + e); }
            }
        }

        internal static string Language => TeamCherry.Localization.Language.CurrentLanguage().ToString().ToLowerInvariant();

        [HarmonyPatch(typeof(TeamCherry.Localization.Language), "DoSwitch")]
        private static class LanguageChanged
        {
            private static void Postfix()
            {
                if (!Active) return;
                try { Refresh(); }
                catch (Exception e) { Log.Error("nie da się zmienić języka menu modów: " + e); }
            }
        }

        /// <summary>Miejsce w UIManager, w którym jest teraz otwarta zakładka.</summary>
        private static MenuScreen Slot
        {
            get => builtFor.menuState == MainMenuState.OPTIONS_MENU ? builtFor.optionsMenuScreen : builtFor.gameOptionsMenuScreen;
            set { if (builtFor.menuState == MainMenuState.OPTIONS_MENU) builtFor.optionsMenuScreen = value; else builtFor.gameOptionsMenuScreen = value; }
        }

        private static void OpenFromOptions()
        {
            Refresh();
            builtFor.gameOptionsMenuScreen = list;
            builtFor.StartCoroutine(builtFor.GoToGameOptionsMenu());
        }

        private static void OpenFromMain()
        {
            Refresh();
            builtFor.optionsMenuScreen = list;
            openingFromMain = true;
            try { builtFor.UIGoToOptionsMenu(); }
            finally { openingFromMain = false; }
        }

        private static void Close()
        {
            if (builtFor.menuState == MainMenuState.OPTIONS_MENU) builtFor.UILeaveOptionsMenu();
            else builtFor.UIGoToOptionsMenu();
        }

        /// <summary>Przejście między listą modów a ekranem moda. Dla gry to dalej ten sam ekran opcji.</summary>
        private static void GoTo(MenuScreen to) => builtFor.StartCoroutine(Change(to));

        private static IEnumerator Change(MenuScreen to)
        {
            MainMenuState state = builtFor.menuState;
            yield return builtFor.StartCoroutine(builtFor.HideMenu(Slot));
            if (builtFor.menuState != state) yield break; // gracz w tym czasie wznowił grę
            Slot = to;
            yield return builtFor.StartCoroutine(builtFor.ShowMenu(to));
        }

        private static void Refresh()
        {
            foreach (var row in rows)
                if (row.Key && row.Key.selectedOptionIndex != row.Value.Index) row.Key.SetOptionTo(row.Value.Index);
            if (shownLanguage != OptionList.Language)
            {
                shownLanguage = OptionList.Language;
                foreach (Text t in titles) if (t) t.text = OptionList.TabTitle;
                foreach (Action show in texts) show();
            }
            foreach (Action show in switches) show();
        }

        private static void Build(UIManager ui)
        {
            rows.Clear();
            titles.Clear();
            texts.Clear();
            switches.Clear();
            shownLanguage = null;
            builtFor = ui;
            gameOptions = ui.gameOptionsMenuScreen;
            optionsScreen = ui.optionsMenuScreen;
            var mods = OptionList.Read().GroupBy(o => o.ModId).ToList();
            if (mods.Count == 0) { Log.Info("żaden mod nie ma opcji, zakładki Mody nie będzie"); return; }

            list = BuildList(mods);
            BuildOptionsButton(ui);
            if (ui.mainMenuButtons && ui.mainMenuButtons.optionsButton) BuildMainButton(ui.mainMenuButtons);
            if (!listening) { OptionList.Listen(Refresh); listening = true; }
            Refresh();
            Active = true;
            Log.Info("zakładka Mody dodana do menu, modów z opcjami: " + mods.Count);
        }

        private static MenuScreen BuildList(List<IGrouping<string, Option>> mods)
        {
            GameObject screen = Copy(optionsScreen.gameObject, "lista", out GameObject workshop);
            titles.Add(Title(screen));
            Transform content = screen.transform.Find("Content");
            Transform pattern = content.Find("GameOptions");
            Transform[] old = content.Cast<Transform>().ToArray();
            var menu = screen.GetComponent<MenuScreen>();
            var buttons = new List<Selectable>();
            foreach (var mod in mods)
            {
                MenuScreen target = BuildMod(mod.Key, mod.ToList(), menu);
                GameObject row = UnityEngine.Object.Instantiate(pattern.gameObject, content, false);
                row.name = mod.Key;
                row.SetActive(true);
                var button = row.GetComponentInChildren<MenuButton>(true);
                SetAction(button, () => GoTo(target), keepCancel: false);
                Text label = Unlocalized(button);
                Option first = mod.First();
                texts.Add(() => { if (label) label.text = first.Mod; });
                label.horizontalOverflow = HorizontalWrapMode.Overflow;
                if (first.Master != null) ShowState(row.transform, label, first.Master);
                buttons.Add(button);
            }
            foreach (Transform t in old) UnityEngine.Object.DestroyImmediate(t.gameObject);
            SetAction(menu.backButton, Close, keepCancel: false);
            Finish(screen, buttons, workshop);
            return menu;
        }

        /// <summary>Obok nazwy moda na liście: włączony czy wyłączony. Wyłączony jest przygaszony, ale dalej da się do niego wejść.</summary>
        private static void ShowState(Transform row, Text label, Option master)
        {
            Text state = UnityEngine.Object.Instantiate(label.gameObject, row, false).GetComponent<Text>();
            foreach (Transform child in state.transform.Cast<Transform>().ToArray()) UnityEngine.Object.DestroyImmediate(child.gameObject);
            state.name = "Stan";
            state.raycastTarget = false;
            state.alignment = TextAnchor.MiddleLeft;
            state.fontSize = label.fontSize * 2 / 3;
            RectTransform at = state.rectTransform;
            at.anchorMin = at.anchorMax = new Vector2(0.5f, 0.5f);
            at.pivot = new Vector2(0, 0.5f);
            at.sizeDelta = new Vector2(400, 60);
            at.anchoredPosition = new Vector2(StateColumn, 0);
            var name = label.gameObject.AddComponent<CanvasGroup>();
            var dim = state.gameObject.AddComponent<CanvasGroup>();
            switches.Add(() =>
            {
                if (!state) return;
                state.text = master.Text.Values[master.Index];
                name.alpha = dim.alpha = master.Index == 0 ? Faded : 1;
            });
        }

        private static MenuScreen BuildMod(string id, List<Option> options, MenuScreen parent)
        {
            GameObject screen = Copy(gameOptions.gameObject, id, out GameObject workshop);
            Remove<GameMenuOptions>(screen);
            Text heading = Title(screen);
            texts.Add(() => { if (heading) heading.text = options[0].Mod; });
            Transform content = screen.transform.Find("Content");
            Transform pattern = content.Find("HudSetting");
            Transform[] old = content.Cast<Transform>().ToArray();
            var controls = new List<Selectable>();
            foreach (Option option in options)
            {
                GameObject row = UnityEngine.Object.Instantiate(pattern.gameObject, content, false);
                row.name = option.Text.Label;
                row.SetActive(true);
                var control = row.GetComponentInChildren<MenuOptionHorizontal>(true);
                control.menuSetting = null;
                Remove<MenuSetting>(control.gameObject);
                control.localizeText = false;
                control.selectedOptionIndex = option.Index;
                control.cancelAction = CancelAction.GoToOptionsMenu; // w praktyce: naciśnij „wstecz" na otwartym ekranie
                Text name = Unlocalized(control.transform.Find("Menu Option Label")), description = Unlocalized(control.transform.Find("Description"));
                control.optionList = option.Text.Values;
                texts.Add(() =>
                {
                    if (!control) return;
                    OptionText text = option.Text;
                    name.text = text.Label;
                    description.text = text.Description;
                    control.optionList = text.Values;
                    control.optionText.text = text.Values[option.Index];
                });
                rows[control] = option;
                controls.Add(control);
            }
            foreach (Transform t in old) UnityEngine.Object.DestroyImmediate(t.gameObject);
            Transform defaults = screen.transform.Find("Controls/DefaultsButton");
            if (defaults) UnityEngine.Object.DestroyImmediate(defaults.gameObject);
            var menu = screen.GetComponent<MenuScreen>();
            SetAction(menu.backButton, () => GoTo(parent), keepCancel: false);
            Finish(screen, controls, workshop);
            Lock(screen.GetComponent<MenuButtonList>(), options, controls);
            return menu;
        }

        /// <summary>
        /// Opcje wyłączonego moda blokuje sama gra, tak jak własne opcje zależne od innej (otherRequired):
        /// są przygaszone, mysz ich nie łapie, a strzałki i pad je omijają.
        /// </summary>
        private static void Lock(MenuButtonList buttons, List<Option> options, List<Selectable> controls)
        {
            int master = options.FindIndex(o => o.Master == o);
            if (master < 0) return;
            foreach (object entry in Entries(buttons))
            {
                int i = controls.FindIndex(c => IsFor(entry, c));
                if (i < 0 || i == master) continue;
                Transform row = controls[i].transform;
                while (row.parent.name != "Content") row = row.parent;
                entryGroup.SetValue(entry, row.gameObject.AddComponent<CanvasGroup>());
                entryRequired.SetValue(entry, controls[master]);
            }
            bool? shown = null;
            switches.Add(() =>
            {
                bool off = options[master].Index == 0;
                if (!buttons || shown == off) return;
                shown = off;
                buttons.SetupActive();
            });
        }

        /// <summary>Kopia ekranu powstaje w wyłączonym obiekcie, żeby skrypty gry nie ruszyły, zanim nie zostanie przerobiona.</summary>
        private static GameObject Copy(GameObject original, string name, out GameObject workshop)
        {
            workshop = new GameObject(ScreenName);
            workshop.SetActive(false);
            GameObject copy = UnityEngine.Object.Instantiate(original, workshop.transform, false);
            copy.name = ScreenName + ":" + name;
            copy.SetActive(false);
            return copy;
        }

        private static void Finish(GameObject screen, List<Selectable> controls, GameObject workshop)
        {
            MenuButton back = screen.GetComponent<MenuScreen>().backButton;
            var buttons = screen.GetComponent<MenuButtonList>();
            SetEntries(buttons, controls.Select(NewEntry).Concat(Entries(buttons).Where(e => IsFor(e, back))));
            screen.transform.SetParent(gameOptions.transform.parent, false);
            screen.transform.SetSiblingIndex(gameOptions.transform.GetSiblingIndex() + 1);
            UnityEngine.Object.Destroy(workshop);
        }

        private static void BuildOptionsButton(UIManager ui)
        {
            Transform content = optionsScreen.transform.Find("Content");
            GameObject row = Copy(content.Find("GameOptions").gameObject, "opcje", out GameObject workshop);
            row.name = "ModsOptions";
            row.SetActive(true);
            var button = row.GetComponentInChildren<MenuButton>(true);
            button.name = "ModsOptionsButton";
            titles.Add(Unlocalized(button));
            SetAction(button, OpenFromOptions, keepCancel: true);
            row.transform.SetParent(content, false);
            UnityEngine.Object.Destroy(workshop);
            InsertEntry(optionsScreen.GetComponent<MenuButtonList>(), button, optionsScreen.backButton, after: false);
        }

        private static void BuildMainButton(MainMenuOptions menu)
        {
            // wiersz to obiekt, który leży bezpośrednio w tym samym rodzicu co wiersz „Start Game"
            Transform row = menu.optionsButton.transform;
            while (row.parent && !menu.startButton.transform.IsChildOf(row.parent)) row = row.parent;
            GameObject copy = Copy(row.gameObject, "glowne", out GameObject workshop);
            copy.name = "ModsButton";
            copy.SetActive(true);
            var button = copy.GetComponentInChildren<MenuButton>(true);
            button.name = "ModsButton";
            titles.Add(Unlocalized(button));
            SetAction(button, OpenFromMain, keepCancel: true);
            copy.transform.SetParent(row.parent, false);
            copy.transform.SetSiblingIndex(row.GetSiblingIndex() + 1);
            UnityEngine.Object.Destroy(workshop);
            InsertEntry(menu.GetComponent<MenuButtonList>(), button, menu.optionsButton, after: true);
        }

        /// <summary>Lista przycisków ekranu ustala, dokąd prowadzą strzałki i pad.</summary>
        private static void InsertEntry(MenuButtonList buttons, Selectable added, Selectable next, bool after)
        {
            object[] entries = Entries(buttons).ToArray();
            int at = Array.FindIndex(entries, e => IsFor(e, next));
            at = at < 0 ? entries.Length : after ? at + 1 : at;
            SetEntries(buttons, entries.Take(at).Append(NewEntry(added)).Concat(entries.Skip(at)));
            if (buttons.isActiveAndEnabled) buttons.SetupActive();
        }

        private static Text Title(GameObject screen)
        {
            GameObject title = screen.transform.Find("Title").gameObject;
            Remove<AutoLocalizeTextUI>(title);
            return title.GetComponent<Text>();
        }

        private static Text Unlocalized(MenuButton button)
        {
            foreach (var localized in button.GetComponentsInChildren<AutoLocalizeTextUI>(true)) UnityEngine.Object.DestroyImmediate(localized);
            return button.GetComponentInChildren<Text>(true);
        }

        /// <summary>Kopia przycisku ma jeszcze akcję oryginału, więc zostaje tylko nasza. Na naszych ekranach „anuluj" znaczy „wstecz".</summary>
        private static void SetAction(MenuButton button, UnityAction action, bool keepCancel)
        {
            var trigger = button.GetComponent<EventTrigger>();
            if (trigger) trigger.triggers = trigger.triggers.Where(t => keepCancel && t.eventID == EventTriggerType.Cancel).ToList();
            if (!keepCancel) button.cancelAction = CancelAction.GoToOptionsMenu;
            button.OnSubmitPressed = new UnityEvent();
            button.OnSubmitPressed.AddListener(action);
        }

        private static IEnumerable<object> Entries(MenuButtonList buttons) => ((Array)entriesField.GetValue(buttons)).Cast<object>();

        private static bool IsFor(object entry, Selectable s) => s && entrySelectable.GetValue(entry) as Selectable == s;

        private static object NewEntry(Selectable s)
        {
            object entry = Activator.CreateInstance(entryType);
            entrySelectable.SetValue(entry, s);
            return entry;
        }

        private static void SetEntries(MenuButtonList buttons, IEnumerable<object> entries)
        {
            object[] all = entries.ToArray();
            Array typed = Array.CreateInstance(entryType, all.Length);
            for (int i = 0; i < all.Length; i++) typed.SetValue(all[i], i);
            entriesField.SetValue(buttons, typed);
        }

        private static Text Unlocalized(Transform t)
        {
            Remove<AutoLocalizeTextUI>(t.gameObject);
            return t.GetComponent<Text>();
        }

        private static void Remove<T>(GameObject from) where T : Component
        {
            foreach (T c in from.GetComponents<T>()) UnityEngine.Object.DestroyImmediate(c);
        }
    }
}
