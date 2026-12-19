using HarmonyLib;
using Il2Cpp;
using System;

namespace HarvestTweaks
{
    [HarmonyPatch(typeof(Panel_BreakDown), nameof(Panel_BreakDown.Enable))]
    internal static class BreakDownPatch
    {
        // Last, so that the hours set here count when another mod (Scavenge Tweaks) changes the time as well.
        [HarmonyPriority(Priority.Last)]
        private static void Postfix(Panel_BreakDown __instance, bool enable)
        {
            BreakDown target = __instance.m_BreakDown;
            if (!enable || target == null || target.m_TimeCostHours <= 0f)
                return;
            float? hours = GetHours(target, Config.Current);
            if (hours != null)
                target.m_TimeCostHours = Math.Max(hours.Value, Config.MinHours);
        }

        /// <summary>Goes by the name shown to the player: object names vary ("... (1)", "TRN_BranchA_small_Prefab").</summary>
        internal static float? GetHours(BreakDown target, Config config)
        {
            // Only the two small limbs have names like this, the other limbs are all big.
            string name = target.gameObject.name;
            bool small = name.StartsWith("INTERACTIVE_LimbA_Prefab") || name.StartsWith("INTERACTIVE_LimbB_Prefab");
            return target.m_LocalizedDisplayName?.m_LocalizationID switch
            {
                "GAMEPLAY_branch"        => config.branchTime,
                "GAMEPLAY_DeadBush"      => target.m_RequiresTool ? config.bigBushTime : config.bushTime,
                "GAMEPLAY_BranchBigSoft" => small ? config.limbATime : config.limbABigTime,
                "GAMEPLAY_BranchBigHard" => small ? config.limbBTime : config.limbBBigTime,
                _                        => null,
            };
        }
    }
}
