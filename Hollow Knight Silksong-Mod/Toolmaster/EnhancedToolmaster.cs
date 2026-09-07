using GlobalSettings;
using HarmonyLib;
using UnityEngine;

namespace Hollow_Knight_Silksong_Mod.Toolmaster
{
    // 工具大师
    public static class EnhancedToolmaster
    {
        [HarmonyPatch(typeof(Gameplay), nameof(Gameplay.ToolKitDamageIncrease), MethodType.Getter)]
        [HarmonyPostfix]
        public static void OverrideToolKitDamageIncrease(ref float __result)
        {
            __result *= ToolmasterData.ToolKitDamageIncreaseMultiplier;
        }

        // 在程序运行时修改工具大师升级的效果,在游戏开始时对PlayerData.ToolKitUpgrades字段进行重复值
        [HarmonyPatch(typeof(PlayerData), "Start")]
        [HarmonyPostfix]
        public static void AssignmentToolKitUpgrades(PlayerData __instance)
        {
            Debug.Log($"PlayerData.ToolKitUpgrades字段修改前{__instance.ToolKitUpgrades}");
            __instance.ToolKitUpgrades *= ToolmasterData.ToolKitUpgradesMultiplier;
            Debug.Log($"PlayerData.ToolKitUpgrades字段修改后{__instance.ToolKitUpgrades}");
        }
    }
}
