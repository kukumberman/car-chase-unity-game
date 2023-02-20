using System;
using Core;
using Game.Core.UI;
using Game.Managers;
using Game.UI.Hud;
using Injection;
using UnityEngine;
using UnityEngine.UI;

namespace CarChase.UI
{
    public sealed class LeaderboardWindowHudModel : Observable
    {

    }

    public sealed class LeaderboardWindowHudView : BaseHudWithModel<LeaderboardWindowHudModel>
    {
        public event Action OnCloseButtonClicked;

        [SerializeField] private Button _btnClose;

        protected override void OnEnable()
        {
            _btnClose.onClick.AddListener(ButtonCloseClickHandler);
        }

        protected override void OnDisable()
        {
            _btnClose.onClick.RemoveListener(ButtonCloseClickHandler);
        }

        protected override void OnModelChanged(LeaderboardWindowHudModel model)
        {

        }

        private void ButtonCloseClickHandler()
        {
            OnCloseButtonClicked.SafeInvoke();
        }
    }

    public sealed class LeaderboardWindowHudMediator : Mediator<LeaderboardWindowHudView>
    {
        [Inject] private HudManager _hudManager;
        
        protected override void Show()
        {
            _view.OnCloseButtonClicked += View_OnCloseButtonClicked;
        }

        protected override void Hide()
        {
            _view.OnCloseButtonClicked -= View_OnCloseButtonClicked;
        }

        private void View_OnCloseButtonClicked()
        {
            HideSelf();
        }

        private void HideSelf()
        {
            _hudManager.HideAdditional<LeaderboardWindowHudMediator>();
        }
    }
}
