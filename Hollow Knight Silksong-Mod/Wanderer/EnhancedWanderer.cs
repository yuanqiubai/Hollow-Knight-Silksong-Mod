using HarmonyLib;
using UnityEngine;
using GlobalSettings;

namespace Hollow_Knight_Silksong_Mod.Wanderer
{
    // 漫游者
    public static class EnhancedWanderer
    {
        // 通过 Harmony 后缀补丁覆盖 Wanderer 的暴击相关属性
        [HarmonyPatch(typeof(Gameplay), nameof(Gameplay.WandererCritChance), MethodType.Getter)]
        [HarmonyPostfix]
        public static void OverrideWandererCritChance(ref float __result)
        {
            Debug.Log("翻倍暴击率 - 原始值: " + __result);
            __result = WandererData.CritChanceMultiplier;
            Debug.Log("翻倍暴击率 - 修改后值: " + __result);
        }

        [HarmonyPatch(typeof(Gameplay), nameof(Gameplay.WandererCritMultiplier), MethodType.Getter)]
        [HarmonyPostfix]
        public static void OverrideWandererCritMultiplier(ref float __result)
        {
            Debug.Log("翻倍暴击伤害 - 原始值: " + __result);
            __result *= WandererData.CritDamageMultiplier;
            Debug.Log("翻倍暴击伤害 - 修改后值: " + __result);
        }

        [HarmonyPatch(typeof(Gameplay), nameof(Gameplay.WandererCritMagnitudeMult), MethodType.Getter)]
        [HarmonyPostfix]
        public static void OverrideWandererCritMagnitudeMult(ref float __result)
        {
            Debug.Log("翻倍暴击伤害幅度 - 原始值: " + __result);
            __result *= WandererData.CritMagnitudeMult;
            Debug.Log("翻倍暴击伤害幅度 - 修改后值: " + __result);
        }
    }
}
