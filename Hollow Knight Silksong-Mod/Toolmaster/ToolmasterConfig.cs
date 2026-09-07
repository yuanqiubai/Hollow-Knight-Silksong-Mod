using BepInEx.Configuration;

namespace Hollow_Knight_Silksong_Mod.Toolmaster
{
    // 从 .cfg 文件中读取配置并应用到 ToolmasterData 中
    public class ToolmasterConfig
    {
        private readonly ConfigEntry<int> ToolKitUpgradesMultiplier;
        private readonly ConfigEntry<float> toolKitDamageIncreaseMultiplier;

        public ToolmasterConfig(ConfigFile _config)
        {
            toolKitDamageIncreaseMultiplier = _config.Bind("Toolmaster", "ToolKitDamageIncreaseMultiplier", 2.0f, "工具包伤害增加倍数");
            ToolKitUpgradesMultiplier = _config.Bind("Toolmaster", "ToolKitUpgradesMultiplier", 2, "工具包升级倍数");
        }

        public void Apply()
        {
            ToolmasterData.SetData(
                toolKitDamageIncreaseMultiplier.Value,
                ToolKitUpgradesMultiplier.Value);
        }
    }
}
