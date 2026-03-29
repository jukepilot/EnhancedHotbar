using BepInEx.Logging;
using GameNetcodeStuff;
using HarmonyLib;
using UnityEngine;
using UnityEngine.InputSystem;

namespace enhancedHotbar.Patches {
    
    [HarmonyPatch(typeof(PlayerControllerB))]

    internal class PlayerControllerBPatch {

        [HarmonyPatch(nameof(PlayerControllerB.ScrollMouse_performed))]
        [HarmonyPrefix]

        private static bool ScrollMousePerformedPrefix(PlayerControllerB __instance, InputAction.CallbackContext context) {

            if (__instance.inTerminalMenu) {

                float num = context.ReadValue<float>();
                __instance.terminalScrollVertical.value += num / 3f;

            } else if (((__instance.IsOwner && __instance.isPlayerControlled && (!__instance.IsServer || __instance.isHostPlayerObject)) || __instance.isTestingPlayer) && !(__instance.timeSinceSwitchingSlots < Plugin.scrollSpeed.Value) && !__instance.isGrabbingObjectAnimation && !__instance.quickMenuManager.isMenuOpen && !__instance.inSpecialInteractAnimation && !__instance.throwingObject && !__instance.isTypingChat && !__instance.twoHanded && !__instance.activatingItem && !__instance.jetpackControls && !__instance.disablingJetpackControls) {
                
                ShipBuildModeManager.Instance.CancelBuildMode();
                 __instance.playerBodyAnimator.SetBool("GrabValidated", value: false);

                // juke edit start
                
                bool forward = context.ReadValue<float>() > 0f;

                if (Plugin.invertScroll.Value)
                    forward = !forward;

                __instance.SwitchToItemSlot(__instance.NextItemSlot(forward));
                __instance.SwitchItemSlotsServerRpc(forward);

                // juke edit end

                if (__instance.currentlyHeldObjectServer != null) {
                    __instance.currentlyHeldObjectServer.gameObject.GetComponent<AudioSource>().PlayOneShot(__instance.currentlyHeldObjectServer.itemProperties.grabSFX, 0.6f);
                }

                __instance.timeSinceSwitchingSlots = 0f;
            }

            return false;
        }
    }
}