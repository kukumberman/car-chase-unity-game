using System;
using Core;
using Game.Core.UI;
using Game.States;
using Game.UI.Hud;
using Game.Managers;
using Injection;
using CarChase.States;
using CarChase.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace CarChase.UI
{
    public sealed class GameplayFailureHudModel : Observable
    {

    }

    public sealed class GameplayFailureHudView : BaseHudWithModel<GameplayFailureHudModel>
    {
        public event Action OnRestartButtonClicked;
        public event Action OnMenuButtonClicked;

        [SerializeField] private Button _btnRestart;
        [SerializeField] private Button _btnMenu;

        protected override void OnEnable()
        {
            _btnRestart.onClick.AddListener(ButtonRestartClickHandler);
            _btnMenu.onClick.AddListener(ButtonMenuClickHandler);
        }

        protected override void OnDisable()
        {
            _btnRestart.onClick.RemoveListener(ButtonRestartClickHandler);
            _btnMenu.onClick.RemoveListener(ButtonMenuClickHandler);
        }

        protected override void OnModelChanged(GameplayFailureHudModel model)
        {

        }

        private void ButtonRestartClickHandler()
        {
            OnRestartButtonClicked.SafeInvoke();
        }

        private void ButtonMenuClickHandler()
        {
            OnMenuButtonClicked.SafeInvoke();
        }
    }

    public sealed class GameplayFailureHudMediator : Mediator<GameplayFailureHudView>
    {
        [Inject] private GameStateManager _gameStateManager;
        [Inject] private HudManager _hudManager;
        [Inject] private CarChaseGameModel _gameModel;
        [Inject] private PlayerCarController _playerController;

        protected override void Show()
        {
            _view.OnRestartButtonClicked += View_OnRestartButtonClicked;
            _view.OnMenuButtonClicked += View_OnMenuButtonClicked;
        }

        protected override void Hide()
        {
            _view.OnRestartButtonClicked -= View_OnRestartButtonClicked;
            _view.OnMenuButtonClicked -= View_OnMenuButtonClicked;
        }

        private void View_OnRestartButtonClicked()
        {
            SavePlayerProgress();

            HideSelf();

            _gameStateManager.SwitchToState(new GameplayState());
        }

        private void View_OnMenuButtonClicked()
        {
            SavePlayerProgress();

            HideSelf();

            _gameStateManager.SwitchToState(new GameMenuState());
        }

        private void HideSelf()
        {
            _hudManager.HideAdditional<GameplayFailureHudMediator>();
        }

        private void SavePlayerProgress()
        {
            _gameModel.Coins += _playerController.Coins;

            if (_playerController.Score > _gameModel.MaxScore)
            {
                _gameModel.MaxScore = _playerController.Score;
            }

            _gameModel.Save();
        }
    }
}
