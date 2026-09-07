using BepInEx;
using GlobalSettings;
using HarmonyLib;

using UnityEngine;
using Hollow_Knight_Silksong_Mod.Wanderer;
using Hollow_Knight_Silksong_Mod.Toolmaster;

namespace Hollow_Knight_Silksong_Mod.Core
{
    [BepInPlugin("yuanqiubai.critical_chance_plus", "丝之歌翻倍暴击率", "1.0.0")]
    public class Mod : BaseUnityPlugin
    {
        private Harmony harmony;

        private void Awake()
        {
            Initialize_();
        }

        private void OnDestroy()
        {
            harmony?.UnpatchSelf();
        }

        // Release版本使用自动扫描，开发版本使用手动指定方法以便调试
        private void Initialize()
        {
            Debug.Log("提升暴击率 mod 已加载");

            WandererConfig wandererConfig = new WandererConfig(Config);
            wandererConfig.Apply();

            harmony = new Harmony("yuanqiubai.critical_chance_plus");
            harmony.PatchAll();
        }


        // Debug开发版本使用手动指定方法以便调试
        private void Initialize_()
        {
            WandererConfig wandererConfig = new WandererConfig(Config);
            ToolmasterConfig toolmasterConfig = new ToolmasterConfig(Config);
            wandererConfig.Apply();
            toolmasterConfig.Apply();

            // ⭐ 手动指定要修补的类型
            Harmony harmony = new Harmony("yuanqiubai.critical_chance_plus");

            // 手动应用补丁并检查结果
            var originalMethod = AccessTools.Property(typeof(Gameplay), nameof(Gameplay.WandererCritChance))?.GetGetMethod();
            if (originalMethod == null)
            {
                Debug.LogError("找不到 Gameplay.WandererCritChance 属性！");
            }
            else
            {
                Debug.Log("成功找到 WandererCritChance 属性，正在应用补丁...");
                harmony.Patch(originalMethod, postfix: new HarmonyMethod(typeof(EnhancedWanderer), nameof(EnhancedWanderer.OverrideWandererCritChance)));
            }


            var originalMethod2 = AccessTools.Property(typeof(Gameplay), nameof(Gameplay.WandererCritMultiplier))?.GetGetMethod();
            if (originalMethod2 == null)
            {
                Debug.LogError("找不到 Gameplay.WandererCritMultiplier 属性！");
            }
            else
            {
                Debug.Log("成功找到 WandererCritMultiplier 属性，正在应用补丁...");
                harmony.Patch(originalMethod2, postfix: new HarmonyMethod(typeof(EnhancedWanderer), nameof(EnhancedWanderer.OverrideWandererCritMultiplier)));
            }


            var originalMethod3 = AccessTools.Property(typeof(Gameplay), nameof(Gameplay.WandererCritMagnitudeMult))?.GetGetMethod();
            if (originalMethod3 == null)
            {
                Debug.LogError("找不到 Gameplay.CritMagnitudeMult 属性！");
            }
            else
            {
                Debug.Log("成功找到 WandererCritMagnitudeMult 属性，正在应用补丁...");
                harmony.Patch(originalMethod3, postfix: new HarmonyMethod(typeof(EnhancedWanderer), nameof(EnhancedWanderer.OverrideWandererCritMagnitudeMult)));
            }

            var originalMethod4 =  AccessTools.Property(typeof(Gameplay), nameof(Gameplay.ToolKitDamageIncrease))?.GetGetMethod();
            if (originalMethod4 == null)
            {
                Debug.LogError("找不到 Gameplay.ToolKitDamageIncrease 属性！");
            }
            else
            {
                Debug.Log("成功找到 ToolKitDamageIncrease 属性，正在应用补丁...");
                harmony.Patch(originalMethod4, postfix: new HarmonyMethod(typeof(EnhancedToolmaster), nameof(EnhancedToolmaster.OverrideToolKitDamageIncrease)));
            }

            harmony.PatchAll();

            // 或者继续使用自动扫描
            // harmony.PatchAll();
        }
    }
}
