using System.Collections.Generic;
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
        public int PickupEasterEggBonus;
        public List<ConfigCar> Cars;
        public ConfigLeaderboardEntry[] LeaderboardPlaceholders;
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

    public sealed class ConfigLeaderboardEntry
    {
        public string Name;
        public int Score;
    }
}
