using System;
using System.Collections.Generic;
using System.Linq;
using Game.Managers;
using Game.States;
using Game.Utilities;
using Injection;
using CarChase.Level;
using CarChase.UI;
using CarChase.Manager;
using CarChase.Config;

namespace CarChase.States
{
    public sealed class GameMenuState : GameState
    {
        [Inject] private LevelView _levelView;
        [Inject] private HudManager _hudManager;
        [Inject] private CarManager _carManager;
        [Inject] private CarChaseGameConfig _config;
        [Inject] private AudioManager _audioManager;

        public override void Initialize()
        {
            _audioManager.EnterMenu();

            _levelView.CarsContainer.SetActive(true);

            _hudManager.ShowAdditional<MenuHudMediator>();

            RandomizeCarsInMenu();
        }

        public override void Dispose()
        {
            _hudManager.HideAdditional<MenuHudMediator>();
        }

        private void RandomizeCarsInMenu()
        {
            var random = new Random(DateTime.Now.Millisecond);
            var ids = new List<string>(_config.Cars.Select(cfgCar => cfgCar.Id));

            var sprites = ids.Select(id => _carManager.GetCarSprite(id)).ToArray();
            sprites.Shuffle(random);

            _levelView.UpdateCars(sprites);
        }
    }
}
