using Game.Domain;
using Game.States;
using Injection;
using CarChase.Config;
using CarChase.Enums;
using CarChase.Manager;
using UnityEngine;
using Newtonsoft.Json;

namespace CarChase.States
{
    public sealed class GameInitializeState : GameState
    {
        [Inject] private GameStateManager _gameStateManager;
        [Inject] private CarChaseStartBehaviour _game;
        [Inject] private Context _context;
        [Inject] private AudioManager _audioManager;

        public override void Initialize()
        {
            var config = JsonConvert.DeserializeObject<CarChaseGameConfig>(_game.Config.text);
            var gameModel = GameModel.Load<CarChaseGameModel>(config);

            _audioManager.ToggleVolume(gameModel.AudioEnabled);

            _context.Install(config);
            _context.Install(gameModel);
            _context.Install(new CarManager());
            _context.Install(new PauseManager());
            _context.ApplyInstall();

            var nextState = GetNextState();
            _gameStateManager.SwitchToState(nextState);
        }

        public override void Dispose()
        {

        }

        private GameState GetNextState()
        {
            if (!_game.OverrideInitialState)
            {
                return new GameMenuState();
            }

            switch (_game.InitialState)
            {
                case StateType.MainMenu:
                    return new GameMenuState();
                case StateType.Gameplay:
                    return new GameplayState();
                default:
                    Debug.LogWarning($"Initial swith for state [{_game.InitialState}] is not implemened");
                    return new GameMenuState();
            }
        }
    }
}
