using System;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Configuration;
using GameNetcodeStuff;
using HarmonyLib;
using enhancedHotbar.Patches;

namespace enhancedHotbar {
    [BepInPlugin(modGUID, modName, modVersion)]

    public class Plugin : BaseUnityPlugin {
        public const string modGUID = "jukepilot.enhancedHotbar";
        public const string modName = "enhancedHotbar";
        public const string modVersion = "1.0.0";

        private static Harmony _harmony = new Harmony(modGUID);

        internal static ManualLogSource mls = BepInEx.Logging.Logger.CreateLogSource(modGUID);

        public static ConfigEntry<double> scrollSpeed;
        public static ConfigEntry<bool> invertScroll;

        void Awake() {
            scrollSpeed = Config.Bind("General", "Scroll Speed", 0.2, "The cooldown between switching ItemSlots.");
            invertScroll = Config.Bind("General", "Invert Scroll", true, "The direction you scroll to switch ItemSlots.");

            mls.LogInfo(">>> EnhancedHotbar has been initialized!");

            PatchAll();
        }

        private static void PatchAll() {
            _harmony.PatchAll(typeof(PlayerControllerBPatch));
        }
    }
}
