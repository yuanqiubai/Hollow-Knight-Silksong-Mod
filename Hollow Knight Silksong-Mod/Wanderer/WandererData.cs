namespace Hollow_Knight_Silksong_Mod.Wanderer
{
    public class WandererData
    {
        public static float CritMagnitudeMult = 1f;        // 暴击伤害幅度倍率
        public static float CritChanceMultiplier = 0.8f;   // 暴击率
        public static float CritDamageMultiplier = 4f;     // 暴击伤害倍率   
        
        public static void SetData(float _critMagnitudeMult, float _critChanceMultiplier, float _critDamageMultiplier)
        {
            CritMagnitudeMult = _critMagnitudeMult;
            CritChanceMultiplier = _critChanceMultiplier;
            CritDamageMultiplier = _critDamageMultiplier;

        }
    }
}
