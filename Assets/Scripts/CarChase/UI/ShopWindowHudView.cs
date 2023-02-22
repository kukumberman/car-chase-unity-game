using System;
using Core;
using Game.Core.UI;
using Game.Managers;
using Game.UI.Hud;
using Injection;
using CarChase.Config;
using CarChase.Manager;
using CarChase.Enums;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

namespace CarChase.UI
{
    public sealed class ShopWindowHudModel : Observable
    {
        public int Coins;
        public int CurrentIndex;
        public int MaxCount;

        public string CarId;
        public Sprite CarSprite;
        public bool IsSelected;
        public bool IsPurchased;
        public int Price;
        public bool HasEnoughMoney;
    }

    public sealed class ShopWindowHudView : BaseHudWithModel<ShopWindowHudModel>
    {
        public event Action OnCloseButtonClicked;
        public event Action OnPurchaseButtonClicked;
        public event Action OnNextButtonClicked;
        public event Action OnPrevButtonClicked;

        [SerializeField] private Button _btnClose;

        [SerializeField] private Text _txtCoins;
        [SerializeField] private Text _txtCounter;
        [SerializeField] private Button _btnNext;
        [SerializeField] private Button _btnPrev;
        [SerializeField] private Image _imgCar;
        [SerializeField] private Image _imgStatus;

        [Space]
        [SerializeField] private Button _btnPurchase;
        [SerializeField] private GameObject _containerPrice;
        [SerializeField] private GameObject _containerDefault;
        [SerializeField] private Text _txtStatus;
        [SerializeField] private Text _txtPrice;

        [Space]
        [SerializeField] private Sprite _spriteStatusSelected;
        [SerializeField] private Sprite _spriteStatusLocked;

        protected override void OnEnable()
        {
            _btnClose.onClick.AddListener(ButtonCloseClickHandler);
            _btnPurchase.onClick.AddListener(ButtonPurchaseClickHandler);
            _btnNext.onClick.AddListener(ButtonNextClickHandler);
            _btnPrev.onClick.AddListener(ButtonPrevClickHandler);
        }

        protected override void OnDisable()
        {
            _btnClose.onClick.RemoveListener(ButtonCloseClickHandler);
            _btnPurchase.onClick.RemoveListener(ButtonPurchaseClickHandler);
            _btnNext.onClick.RemoveListener(ButtonNextClickHandler);
            _btnPrev.onClick.RemoveListener(ButtonPrevClickHandler);
        }

        protected override void OnModelChanged(ShopWindowHudModel model)
        {
            _txtCoins.text = $"{model.Coins}";
            _txtCounter.text = string.Format("{0} / {1}", model.CurrentIndex + 1, model.MaxCount);
            _imgCar.sprite = model.CarSprite;
            
            _imgStatus.gameObject.SetActive(model.IsSelected || !model.IsPurchased);

            if (model.IsSelected)
            {
                _imgStatus.sprite = _spriteStatusSelected;
            }
            else if (!model.IsPurchased)
            {
                _imgStatus.sprite = _spriteStatusLocked;
            }

            _btnPurchase.gameObject.SetActive(!model.IsSelected);

            _containerDefault.SetActive(model.IsPurchased);
            _containerPrice.SetActive(!model.IsPurchased);

            _txtStatus.text = model.IsSelected ? "Selected" : "Purchased";
            _txtPrice.text = $"{model.Price}";
            _txtPrice.color = model.HasEnoughMoney ? Color.black : Color.red;
        }

        private void ButtonCloseClickHandler()
        {
            OnCloseButtonClicked.SafeInvoke();
        }

        private void ButtonPurchaseClickHandler()
        {
            OnPurchaseButtonClicked.SafeInvoke();
        }

        private void ButtonNextClickHandler()
        {
            OnNextButtonClicked.SafeInvoke();
        }

        private void ButtonPrevClickHandler()
        {
            OnPrevButtonClicked.SafeInvoke();
        }
    }

    public sealed class ShopWindowHudMediator : Mediator<ShopWindowHudView>
    {
        [Inject] private HudManager _hudManager;
        [Inject] private CarManager _carManager;
        [Inject] private CarChaseGameModel _gameModel;
        [Inject] private CarChaseGameConfig _config;
        [Inject] private AudioManager _audioManager;

        private ShopWindowHudModel _hudModel;

        protected override void Show()
        {
            _view.OnCloseButtonClicked += View_OnCloseButtonClicked;
            _view.OnNextButtonClicked += View_OnNextButtonClicked;
            _view.OnPrevButtonClicked += View_OnPrevButtonClicked;
            _view.OnPurchaseButtonClicked += View_OnPurchaseButtonClicked;

            _hudModel = new ShopWindowHudModel
            {
                Coins = _gameModel.Coins,
                CurrentIndex = _config.Cars.FindIndex(cfgCar => cfgCar.Id == _gameModel.SelectedCar),
                MaxCount = _config.Cars.Count,
            };

            UpdateModel(_hudModel);

            _view.Model = _hudModel;
        }

        protected override void Hide()
        {
            _view.OnCloseButtonClicked -= View_OnCloseButtonClicked;
            _view.OnNextButtonClicked -= View_OnNextButtonClicked;
            _view.OnPrevButtonClicked -= View_OnPrevButtonClicked;
            _view.OnPurchaseButtonClicked -= View_OnPurchaseButtonClicked;
        }

        private void View_OnCloseButtonClicked()
        {
            HideSelf();
        }

        private void View_OnNextButtonClicked()
        {
            _audioManager.PlayOneShot(AudioSoundType.ClickNextOrPrevCar);
            UpdateModelInDirection(_hudModel, +1);
        }

        private void View_OnPrevButtonClicked()
        {
            _audioManager.PlayOneShot(AudioSoundType.ClickNextOrPrevCar);
            UpdateModelInDirection(_hudModel, -1);
        }

        private void View_OnPurchaseButtonClicked()
        {
            if (_carManager.IsCarPurchased(_hudModel.CarId))
            {
                _carManager.TrySelectCar(_hudModel.CarId);
                
                UpdateModel(_hudModel);
                _hudModel.SetChanged();

                _audioManager.PlayOneShot(AudioSoundType.ClickSelectCar);
                return;
            }
            
            if (_carManager.TryPurchaseCar(_hudModel.CarId, out var result))
            {
                _carManager.TrySelectCar(_hudModel.CarId);

                _hudModel.Coins = _gameModel.Coins;
                UpdateModel(_hudModel);
                _hudModel.SetChanged();

                _audioManager.PlayOneShot(AudioSoundType.ClickPurchaseCar);
                return;
            }
            
            if (result == PurchaseResultType.NotEnoughMoney)
            {
                _audioManager.PlayOneShot(AudioSoundType.ClickNotEnoughCoins);
            }
        }

        private void HideSelf()
        {
            _hudManager.HideAdditional<ShopWindowHudMediator>();
        }

        private void UpdateModelInDirection(ShopWindowHudModel model, int direction)
        {
            var currentIndex = model.CurrentIndex;
            var maxCount = model.MaxCount;

            if (currentIndex + direction >= maxCount)
            {
                currentIndex = 0;
            }
            else if (currentIndex + direction < 0)
            {
                currentIndex = maxCount - 1;
            }
            else
            {
                currentIndex += direction;
            }

            model.CurrentIndex = currentIndex;

            UpdateModel(model);

            model.SetChanged();
        }

        private void UpdateModel(ShopWindowHudModel model)
        {
            var car = _config.Cars[model.CurrentIndex];

            model.CarId = car.Id;
            model.CarSprite = _carManager.GetCarSprite(model.CarId);
            model.IsSelected = _carManager.IsCarSelected(model.CarId);
            model.IsPurchased = _carManager.IsCarPurchased(model.CarId);
            model.Price = car.Price;
            model.HasEnoughMoney = car.Price <= _gameModel.Coins;
        }
    }
}
