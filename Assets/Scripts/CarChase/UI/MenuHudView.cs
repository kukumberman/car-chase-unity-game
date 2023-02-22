using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using Game.Core.UI;
using Game.Managers;
using Game.UI.Hud;
using Game.States;
using Game.Utilities;
using Injection;
using CarChase.States;
using CarChase.Manager;
using CarChase.Level;
using CarChase.Config;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;
using Random = System.Random;

namespace CarChase.UI
{
    public sealed class MenuHudModel : Observable
    {
        public bool IsAudioEnabled;
        public int MaxScore;
    }

    public sealed class MenuHudView : BaseHudWithModel<MenuHudModel>
    {
        public event Action OnPlayButtonClicked;
        public event Action OnShopButtonClicked;
        public event Action OnLeaderboardButtonClicked;
        public event Action OnAboutButtonClicked;
        public event Action OnAudioButtonClicked;
        public event Action OnRandomizeButtonClicked;

        [SerializeField] private Text _txtMaxScore;

        [Space]
        [SerializeField] private Button _btnPlay;
        [SerializeField] private Button _btnShop;
        [SerializeField] private Button _btnLeaderboard;
        [SerializeField] private Button _btnAbout;
        [SerializeField] private Button _btnRandomize;

        [Space]
        [SerializeField] private Button _btnAudio;
        [SerializeField] private Image _imgAudio;

        [Space]
        [SerializeField] private Sprite _spriteAudioEnabled;
        [SerializeField] private Sprite _spriteAudioDisabled;
        
        protected override void OnEnable()
        {
            _btnPlay.onClick.AddListener(ButtonPlayClickHandler);
            _btnShop.onClick.AddListener(ButtonShopClickHandler);
            _btnLeaderboard.onClick.AddListener(ButtonLeaderboardClickHandler);
            _btnAbout.onClick.AddListener(ButtonAboutClickHandler);
            _btnAudio.onClick.AddListener(ButtonAudioClickHandler);
            _btnRandomize.onClick.AddListener(ButtonRandomizeClickHandler);
        }

        protected override void OnDisable()
        {
            _btnPlay.onClick.RemoveListener(ButtonPlayClickHandler);
            _btnShop.onClick.RemoveListener(ButtonShopClickHandler);
            _btnLeaderboard.onClick.RemoveListener(ButtonLeaderboardClickHandler);
            _btnAbout.onClick.RemoveListener(ButtonAboutClickHandler);
            _btnAudio.onClick.RemoveListener(ButtonAudioClickHandler);
            _btnRandomize.onClick.RemoveListener(ButtonRandomizeClickHandler);
        }

        protected override void OnModelChanged(MenuHudModel model)
        {
            _txtMaxScore.text = $"{model.MaxScore}";
            _imgAudio.sprite = model.IsAudioEnabled ? _spriteAudioEnabled : _spriteAudioDisabled;
        }

        private void ButtonPlayClickHandler()
        {
            OnPlayButtonClicked.SafeInvoke();
        }

        private void ButtonShopClickHandler()
        {
            OnShopButtonClicked.SafeInvoke();
        }

        private void ButtonLeaderboardClickHandler()
        {
            OnLeaderboardButtonClicked.SafeInvoke();
        }

        private void ButtonAboutClickHandler()
        {
            OnAboutButtonClicked.SafeInvoke();
        }

        private void ButtonAudioClickHandler()
        {
            OnAudioButtonClicked.SafeInvoke();
        }

        private void ButtonRandomizeClickHandler()
        {
            OnRandomizeButtonClicked.SafeInvoke();
        }
    }

    public sealed class MenuHudMediator : Mediator<MenuHudView>
    {
        [Inject] private CarChaseGameModel _gameModel;
        [Inject] private GameStateManager _gameStateManager;
        [Inject] private HudManager _hudManager;
        [Inject] private AudioManager _audioManager;
        [Inject] private LevelView _levelView;
        [Inject] private CarChaseGameConfig _config;
        [Inject] private CarManager _carManager;

        private MenuHudModel _hudModel;

        protected override void Show()
        {
            _view.OnPlayButtonClicked += View_OnPlayButtonClicked;
            _view.OnShopButtonClicked += View_OnShopButtonClicked;
            _view.OnLeaderboardButtonClicked += View_OnLeaderboardButtonClicked;
            _view.OnAboutButtonClicked += View_OnAboutButtonClicked;
            _view.OnAudioButtonClicked += View_OnAudioButtonClicked;
            _view.OnRandomizeButtonClicked += View_OnRandomizeButtonClicked;

            _hudModel = new MenuHudModel
            {
                IsAudioEnabled = _gameModel.AudioEnabled,
                MaxScore = _gameModel.MaxScore,
            };

            _view.Model = _hudModel;

            RandomizeCarsInMenu();
        }

        protected override void Hide()
        {
            _view.OnPlayButtonClicked -= View_OnPlayButtonClicked;
            _view.OnShopButtonClicked -= View_OnShopButtonClicked;
            _view.OnLeaderboardButtonClicked -= View_OnLeaderboardButtonClicked;
            _view.OnAboutButtonClicked -= View_OnAboutButtonClicked;
            _view.OnAudioButtonClicked -= View_OnAudioButtonClicked;
            _view.OnRandomizeButtonClicked -= View_OnRandomizeButtonClicked;
        }

        private void View_OnPlayButtonClicked()
        {
            _gameStateManager.SwitchToState(new GameplayState());
        }

        private void View_OnShopButtonClicked()
        {
            _hudManager.ShowAdditional<ShopWindowHudMediator>();
        }

        private void View_OnLeaderboardButtonClicked()
        {
            _hudManager.ShowAdditional<LeaderboardWindowHudMediator>();
        }

        private void View_OnAboutButtonClicked()
        {
            _hudManager.ShowAdditional<AboutWindowHudMediator>();
        }

        private void View_OnAudioButtonClicked()
        {
            _gameModel.AudioEnabled = !_gameModel.AudioEnabled;
            _gameModel.Save();

            _hudModel.IsAudioEnabled = _gameModel.AudioEnabled;
            _hudModel.SetChanged();
            
            _audioManager.ToggleVolume(_gameModel.AudioEnabled);
        }

        private void View_OnRandomizeButtonClicked()
        {
            RandomizeCarsInMenu();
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
