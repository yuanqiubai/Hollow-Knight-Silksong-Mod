using BepInEx.Configuration;

namespace Hollow_Knight_Silksong_Mod.Wanderer
{
    public class WandererConfig
    {
        private readonly ConfigEntry<float> critMagnitudeMult;
        private readonly ConfigEntry<float> critChanceMultiplier;
        private readonly ConfigEntry<float> critDamageMultiplier;

        public WandererConfig(ConfigFile _config)
        {
            critMagnitudeMult = _config.Bind("Wanderer", "CritMagnitudeMult", 1f, "暴击伤害幅度倍率");
            critChanceMultiplier = _config.Bind("Wanderer", "CritChanceMultiplier", 0.3f, "暴击率倍率");
            critDamageMultiplier = _config.Bind("Wanderer", "CritDamageMultiplier", 1.5f, "暴击伤害倍率");
        }

        public void Apply()
        {
            WandererData.SetData(
                critMagnitudeMult.Value,
                critChanceMultiplier.Value,
                critDamageMultiplier.Value
            );
        }
    }
}
