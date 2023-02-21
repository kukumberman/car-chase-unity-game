using System;
using Game.Core.UI;
using Game.UI.Hud;
using Game.Managers;
using Game.States;
using Injection;
using CarChase.Manager;
using CarChase.States;
using UnityEngine;
using UnityEngine.UI;

namespace CarChase.UI
{
    public sealed class PauseHudView : BaseHud
    {
        public event Action OnContinueButtonClicked;
        public event Action OnMenuButtonClicked;
        
        [SerializeField] private Button _btnContinue;
        [SerializeField] private Button _btnMenu;

        protected override void OnEnable()
        {
            _btnContinue.onClick.AddListener(ButtonContinueClickHandler);
            _btnMenu.onClick.AddListener(ButtonMenuClickHandler);
        }

        protected override void OnDisable()
        {
            _btnContinue.onClick.RemoveListener(ButtonContinueClickHandler);
            _btnMenu.onClick.RemoveListener(ButtonMenuClickHandler);
        }

        private void ButtonContinueClickHandler()
        {
            OnContinueButtonClicked.SafeInvoke();
        }

        private void ButtonMenuClickHandler()
        {
            OnMenuButtonClicked.SafeInvoke();
        }
    }

    public sealed class PauseHudMediator : Mediator<PauseHudView>
    {
        [Inject] private PauseManager _pauseManager;
        [Inject] private HudManager _hudManager;
        [Inject] private GameStateManager _gameStateManager;
        
        protected override void Show()
        {
            _view.OnContinueButtonClicked += View_OnContinueButtonClicked;
            _view.OnMenuButtonClicked += View_OnMenuButtonClicked;

            _pauseManager.IsPaused = true;
        }
        
        protected override void Hide()
        {
            _view.OnContinueButtonClicked -= View_OnContinueButtonClicked;
            _view.OnMenuButtonClicked -= View_OnMenuButtonClicked;

            _pauseManager.IsPaused = false;
        }

        private void View_OnContinueButtonClicked()
        {
            HideSelf();
            //test - todo continue play
        }

        private void View_OnMenuButtonClicked()
        {
            HideSelf();
            _gameStateManager.SwitchToState(new GameMenuState());
            //test - todo dispose gameplay
        }

        private void HideSelf()
        {
            _hudManager.HideAdditional<PauseHudMediator>();
        }
    }
}
