using Game.Config;

namespace CarChase.Config
{
    public sealed class CarChaseGameConfig : GameConfig
    {
        public string ProjectUrl;
        public string ProjectUrlDisplay;
        public bool AudioEnabledByDefault;
        public int StartCoins;
        public int PickupCoinsAmount;
        public ConfigCar[] Cars;
    }

    public sealed class ConfigCar
    {
        public string Id;
        public int Price;

        public bool IsDefault()
        {
            return Price == 0;
        }
    }
}
