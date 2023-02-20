using Game.Managers;
using Game.States;
using Injection;
using CarChase.Level;
using CarChase.UI;

namespace CarChase.States
{
    public sealed class GameMenuState : GameState
    {
        [Inject] private LevelView _levelView;
        [Inject] private HudManager _hudManager;

        public override void Initialize()
        {
            _levelView.CarsContainer.SetActive(true);

            _hudManager.ShowAdditional<MenuHudMediator>();
        }

        public override void Dispose()
        {
            _hudManager.HideAdditional<MenuHudMediator>();
        }
    }
}
