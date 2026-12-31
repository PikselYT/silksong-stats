using UnityEngine;

namespace PikselytMod
{
    internal static class Log
    {
        public static void Info(string s) => Debug.Log("[" + ModInfo.Id + "] " + s);
        public static void Error(string s) => Debug.LogError("[" + ModInfo.Id + "] " + s);
    }
}
