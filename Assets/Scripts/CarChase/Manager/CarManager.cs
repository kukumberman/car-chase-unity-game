using System.Linq;
using Game.Managers;
using Injection;
using CarChase.Config;
using UnityEngine;

namespace CarChase.Manager
{
    public enum PurchaseResultType
    {
        AlreadyPurchased,
        NotFound,
        NotEnoughMoney,
        Success,
    }
    
    public sealed class CarManager
    {
        [Inject] private CarChaseGameModel _gameModel;
        [Inject] private CarChaseGameConfig _config;
        [Inject] private SpriteManager _spriteManager;

        public string GetSelectedCarId()
        {
            return _gameModel.SelectedCar;
        }

        public Sprite GetCarSprite(string id)
        {
            return _spriteManager.GetSprite($"Cars/{id}");
        }

        public bool TryPurchaseCar(string id, out PurchaseResultType result)
        {
            if (IsCarPurchased(id))
            {
                result = PurchaseResultType.AlreadyPurchased;
                return false;
            }

            var carIndex = _config.Cars.FindIndex(cfgCar => cfgCar.Id == id);
            
            if (carIndex == -1)
            {
                result = PurchaseResultType.NotFound;
                return false;
            }

            var car = _config.Cars[carIndex];

            if (car.Price > _gameModel.Coins)
            {
                result = PurchaseResultType.NotEnoughMoney;
                return false;
            }

            _gameModel.Coins -= car.Price;
            _gameModel.PurchasedCars.Add(car.Id);
            _gameModel.Save();

            result = PurchaseResultType.Success;
            return true;
        }

        public bool IsCarSelected(string id)
        {
            return _gameModel.SelectedCar == id;
        }

        public bool TrySelectCar(string id)
        {
            if (!IsCarIdValid(id))
            {
                return false;
            }
            
            _gameModel.SelectedCar = id;
            _gameModel.Save();

            return true;
        }

        public bool IsCarPurchased(string id)
        {
            return _gameModel.PurchasedCars.Contains(id);
        }

        public bool IsCarIdValid(string id)
        {
            return _config.Cars.Select(cfgCar => cfgCar.Id).Contains(id);
        }
    }
}
