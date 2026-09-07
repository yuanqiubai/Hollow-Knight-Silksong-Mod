namespace Hollow_Knight_Silksong_Mod.Toolmaster
{
    public class ToolmasterData
    {
        public static int ToolKitUpgradesMultiplier = 2;
        public static float ToolKitDamageIncreaseMultiplier = 2.0f;

        public static void SetData(float _toolKitDamageIncreaseMultiplier, int _toolKitUpgradesMultiplier)
        {
            ToolKitDamageIncreaseMultiplier = _toolKitDamageIncreaseMultiplier;
            ToolKitUpgradesMultiplier = _toolKitUpgradesMultiplier;
        }
    }
}
