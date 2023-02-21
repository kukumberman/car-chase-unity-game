using System;
using Core;
using Game.Core.UI;
using Game.Managers;
using Game.UI.Hud;
using Injection;
using CarChase.Gameplay;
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

        [Space]
        [SerializeField] private HeartItemView _heartPrefab;
        [SerializeField] private Transform _heartContainer;

        private HeartItemView[] _heartItems;

        protected override void OnEnable()
        {
            _btnPause.onClick.AddListener(ButtonPauseClickHandler);
        }

        protected override void OnDisable()
        {
            _btnPause.onClick.RemoveListener(ButtonPauseClickHandler);
        }

        protected override void OnApplyModel(GameplayHudModel model)
        {
            _heartContainer.DestroyChildrens();

            _heartItems = new HeartItemView[model.MaxHealth];

            for (int i = 0; i < _heartItems.Length; i++)
            {
                var item = Instantiate(_heartPrefab, _heartContainer);
                _heartItems[i] = item;
            }
        }

        protected override void OnModelChanged(GameplayHudModel model)
        {
            _txtScore.text = $"{model.Score}";
            _txtCoins.text = $"{model.Coins}";

            for (int i = 0; i < _heartItems.Length; i++)
            {
                var active = i < model.CurrentHealth;
                _heartItems[i].UpdateVisual(active);
            }
        }

        private void ButtonPauseClickHandler()
        {
            OnPauseButtonClicked.SafeInvoke();
        }
    }

    public sealed class GameplayHudMediator : Mediator<GameplayHudView>
    {
        [Inject] private HudManager _hudManager;
        [Inject] private PlayerCarController _player;

        private GameplayHudModel _hudModel;

        protected override void Show()
        {
            _player.OnHealthChanged += Player_OnHealthChanged;
            _player.OnDeath += Player_OnDeath;
            _player.OnCoinsChanged += Player_OnCoinsChanged;
            _player.OnScoreChanged += Player_OnScoreChanged;
            
            _view.OnPauseButtonClicked += View_OnPauseButtonClicked;

            _hudModel = new GameplayHudModel
            {
                CurrentHealth = _player.CurrentHealth,
                MaxHealth = _player.MaxHealth,
                Coins = _player.Coins,
                Score = _player.Score,
            };

            _view.Model = _hudModel;
        }

        protected override void Hide()
        {
            _view.OnPauseButtonClicked -= View_OnPauseButtonClicked;

            _player.OnHealthChanged -= Player_OnHealthChanged;
            _player.OnDeath -= Player_OnDeath;
            _player.OnCoinsChanged -= Player_OnCoinsChanged;
            _player.OnScoreChanged -= Player_OnScoreChanged;
        }

        private void View_OnPauseButtonClicked()
        {
            _hudManager.ShowAdditional<PauseHudMediator>();
        }

        private void Player_OnHealthChanged()
        {
            _hudModel.CurrentHealth = _player.CurrentHealth;
            _hudModel.SetChanged();
        }

        private void Player_OnDeath(CarController car)
        {
            _hudModel.CurrentHealth = 0;
            _hudModel.SetChanged();
        }

        private void Player_OnCoinsChanged()
        {
            _hudModel.Coins = _player.Coins;
            _hudModel.SetChanged();
        }

        private void Player_OnScoreChanged()
        {
            _hudModel.Score = _player.Score;
            _hudModel.SetChanged();
        }
    }
}
