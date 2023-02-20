using System.Collections.Generic;
using System.Linq;
using Game.Config;
using Game.Domain;
using CarChase.Config;
using UnityEngine;

namespace CarChase
{
    public sealed class CarChaseGameModel : GameModel
    {
        public bool AudioEnabled;
        public int Coins;
        public int MaxScore;
        public string SelectedCar;
        public List<string> PurchasedCars;

        protected override void PopulateDefaultModel(GameConfig baseConfig)
        {
            if (baseConfig is not CarChaseGameConfig config)
            {
                Debug.LogError($"[{nameof(CarChaseGameModel)}] requires [{nameof(GameConfig)}] of type [{nameof(CarChaseGameConfig)}]");

                return;
            }

            AudioEnabled = config.AudioEnabledByDefault;
            Coins = config.StartCoins;
            MaxScore = 0;

            var defaultCars = config.Cars.Where(cfgCar => cfgCar.IsDefault()).Select(cfgCar => cfgCar.Id);

            PurchasedCars = new List<string>(defaultCars);
            SelectedCar = PurchasedCars[0];
        }
    }
}
