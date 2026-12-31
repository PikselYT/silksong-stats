using System.Collections;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace PikselytMod
{
    /// <summary>Po wczytaniu wszystkich modów wpisuje do logu, które funkcje gry zmienia oprócz nas ktoś jeszcze.</summary>
    internal class PatchCheck : MonoBehaviour
    {
        private Harmony harmony;

        public static void Watch(Harmony harmony)
        {
            var go = new GameObject(ModInfo.Id + ".PatchCheck") { hideFlags = HideFlags.HideAndDontSave };
            DontDestroyOnLoad(go);
            go.AddComponent<PatchCheck>().harmony = harmony;
        }

        private IEnumerator Start()
        {
            yield return null;
            foreach (MethodBase m in harmony.GetPatchedMethods().ToArray())
            {
                string[] others = Harmony.GetPatchInfo(m).Owners.Where(o => o != harmony.Id).ToArray();
                if (others.Length > 0) Log.Info("funkcję " + m.DeclaringType?.Name + "." + m.Name + " zmieniają też: " + string.Join(", ", others));
            }
            Destroy(gameObject);
        }
    }
}
