using Assets.Scripts.Actors.Player;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using UnityEngine;

namespace EndlessMode
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Core : BasePlugin
    {
        public const string PluginGuid = "com.fackord.EndlessMode";
        public const string PluginName = "EndlessMode";
        public const string PluginVersion = "1.0.0";

        public override void Load()
        {
            var harmony = new Harmony(PluginGuid);
            harmony.PatchAll();
            Log.LogInfo("EndlessMode initialized.");
        }
    }

    [HarmonyPatch(typeof(GameTimer))]
    [HarmonyPatch("Update")]
    public static class TimerDisablePatch
    {
        static void Postfix(GameTimer __instance)
        {
            __instance.enabled = false;
            __instance.gameObject.SetActive(false);
        }
    }
}