using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;

namespace PikselytMenu
{
    /// <summary>
    /// Samoczynny test w grze: „Gra.exe -menutest". Otwiera panel, przełącza tam i z powrotem opcje naszych modów
    /// (tych z tagami), robi zrzut do folderu moda i zamyka grę. Wyniki: linie TEST w Player.log.
    /// </summary>
    internal class MenuTest : MonoBehaviour
    {
        internal static bool Requested => Environment.GetCommandLineArgs().Contains("-menutest");
        internal OptionsPanel Panel;

        private IEnumerator Start()
        {
            yield return new WaitForSecondsRealtime(15);
            Panel.SetOpen(true);
            Log.Info("TEST menu " + MenuInfo.Wersja + ", opcji: " + Panel.Options.Count);
            foreach (Option o in Panel.Options.Where(o => !o.Text.MayNeedRestart))
            {
                int before = o.Index;
                o.Set(before + 1);
                bool changed = o.Index != before;
                o.Set(before);
                Log.Info("TEST " + (changed && o.Index == before ? "ok" : "BŁĄD") + " " + o.Mod + "/" + o.Text.Label);
            }
            yield return new WaitForSecondsRealtime(1);
            string shot = Path.Combine(Path.GetDirectoryName(typeof(MenuTest).Assembly.Location), "menutest.png");
            ScreenCapture.CaptureScreenshot(shot);
            yield return new WaitForSecondsRealtime(2);
            Log.Info("TEST koniec, zrzut: " + shot);
            Application.Quit();
        }
    }
}
