using Game.States;
using Game.Managers;
using Injection;
using CarChase.Level;
using CarChase.UI;

namespace CarChase.States
{
    public sealed class GameplayState : GameState
    {
        [Inject] private LevelView _levelView;
        [Inject] private HudManager _hudManager;
        
        public override void Initialize()
        {
            _levelView.CarsContainer.SetActive(false);

            _hudManager.ShowAdditional<GameplayHudMediator>();
        }

        public override void Dispose()
        {
            _hudManager.HideAdditional<GameplayHudMediator>();
        }
    }
}
