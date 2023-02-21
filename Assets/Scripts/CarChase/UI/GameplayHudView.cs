using System;
using Core;
using Game.Core.UI;
using Game.Managers;
using Game.UI.Hud;
using Injection;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

namespace CarChase.UI
{
    public sealed class GameplayHudModel : Observable
    {
        public int CurrentHealth;
        public int MaxHealth;
        public int Score;
        public int Coins;
    }

    public sealed class GameplayHudView : BaseHudWithModel<GameplayHudModel>
    {
        public event Action OnPauseButtonClicked;

        [SerializeField] private Text _txtScore;
        [SerializeField] private Text _txtCoins;
        [SerializeField] private Button _btnPause;

        protected override void OnEnable()
        {
            _btnPause.onClick.AddListener(ButtonPauseClickHandler);
        }

        protected override void OnDisable()
        {
            _btnPause.onClick.RemoveListener(ButtonPauseClickHandler);
        }

        protected override void OnModelChanged(GameplayHudModel model)
        {
            _txtScore.text = $"{model.Score}";
            _txtCoins.text = $"{model.Coins}";
        }

        private void ButtonPauseClickHandler()
        {
            OnPauseButtonClicked.SafeInvoke();
        }
    }

    public sealed class GameplayHudMediator : Mediator<GameplayHudView>
    {
        [Inject] private HudManager _hudManager;

        private GameplayHudModel _hudModel;

        protected override void Show()
        {
            _view.OnPauseButtonClicked += View_OnPauseButtonClicked;

            _hudModel = new GameplayHudModel
            {
                CurrentHealth = 0,
                MaxHealth = 0,
                Coins = 0,
                Score = 0,
            };

            _view.Model = _hudModel;
        }

        protected override void Hide()
        {
            _view.OnPauseButtonClicked -= View_OnPauseButtonClicked;
        }

        private void View_OnPauseButtonClicked()
        {
            _hudManager.ShowAdditional<PauseHudMediator>();
        }
    }
}
