using Game.Managers;
using Game.States;
using Injection;
using CarChase.Level;
using CarChase.UI;
using CarChase.Manager;

namespace CarChase.States
{
    public sealed class GameMenuState : GameState
    {
        [Inject] private LevelView _levelView;
        [Inject] private HudManager _hudManager;
        [Inject] private AudioManager _audioManager;

        public override void Initialize()
        {
            _audioManager.EnterMenu();

            _levelView.CarsContainer.SetActive(true);

            _hudManager.ShowAdditional<MenuHudMediator>();
        }

        public override void Dispose()
        {
            _hudManager.HideAdditional<MenuHudMediator>();
        }
    }
}
