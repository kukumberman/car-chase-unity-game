using Game.States;
using Injection;
using CarChase.Level;

namespace CarChase.States
{
    public sealed class GameplayState : GameState
    {
        [Inject] private LevelView _levelView;
        
        public override void Initialize()
        {
            _levelView.CarsContainer.SetActive(false);
        }

        public override void Dispose()
        {

        }
    }
}
