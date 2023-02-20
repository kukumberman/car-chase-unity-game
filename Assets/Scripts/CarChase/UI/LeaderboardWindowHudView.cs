using System;
using Core;
using Game.Core.UI;
using Game.Managers;
using Game.UI.Hud;
using Injection;
using CarChase.Config;
using UnityEngine;
using UnityEngine.UI;

namespace CarChase.UI
{
    public sealed class LeaderboardWindowHudModel : Observable
    {
        public LeaderboardItemModel[] ItemModels;
    }

    public sealed class LeaderboardWindowHudView : BaseHudWithModel<LeaderboardWindowHudModel>
    {
        public event Action OnCloseButtonClicked;

        [SerializeField] private Button _btnClose;

        [SerializeField] private Transform _itemParent;
        [SerializeField] private LeaderboardItemView _itemPrefab;

        private LeaderboardItemView[] _items;

        protected override void OnEnable()
        {
            _btnClose.onClick.AddListener(ButtonCloseClickHandler);
        }

        protected override void OnDisable()
        {
            _btnClose.onClick.RemoveListener(ButtonCloseClickHandler);
        }

        protected override void OnApplyModel(LeaderboardWindowHudModel model)
        {
            _itemParent.DestroyChildrens();

            _items = new LeaderboardItemView[model.ItemModels.Length];

            for (int i = 0; i < _items.Length; i++)
            {
                var item = Instantiate(_itemPrefab, _itemParent);
                item.Model = model.ItemModels[i];
                _items[i] = item;
            }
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
        [Inject] private CarChaseGameConfig _config;
        
        protected override void Show()
        {
            _view.OnCloseButtonClicked += View_OnCloseButtonClicked;

            _view.Model = new LeaderboardWindowHudModel
            {
                ItemModels = CreateFakeModels(),
            };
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

        private LeaderboardItemModel[] CreateFakeModels()
        {
            var models = new LeaderboardItemModel[_config.LeaderboardPlaceholders.Length];
            
            for (int i = 0; i < models.Length; i++)
            {
                var template = _config.LeaderboardPlaceholders[i];

                models[i] = new LeaderboardItemModel
                {
                    Index = i,
                    Name = template.Name,
                    Score = template.Score,
                };
            }

            Array.Sort(models, LeaderboardComparison);

            for (int i = 0; i < models.Length; i++)
            {
                models[i].Index = i;
            }

            return models;
        }

        private int LeaderboardComparison(LeaderboardItemModel a, LeaderboardItemModel b)
        {
            return b.Score - a.Score;
        }
    }
}
