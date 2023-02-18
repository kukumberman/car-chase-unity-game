using Game.Core;
using Game.Managers;
using Game.States;
using Injection;
using UnityEngine;

namespace Game
{
    public sealed class GameStartBehaviour : MonoBehaviour
    {
        private Timer _timer;

        public Context Context { get; private set; }

        private void Start()
        {
            _timer = new Timer();

            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
            Application.runInBackground = true;

            var context = new Context();

            context.Install(
                new Injector(context),
                new GameStateManager(),
                new HudManager(),
                new SpriteManager()
                );

            context.Install(GetComponents<Component>());
            context.Install(_timer);
            context.ApplyInstall();

            GameState next = new CarChase.States.GameInitializeState();
            context.Get<GameStateManager>().SwitchToState(next);

            Context = context;
        }

        private void OnDestroy()
        {
        }

        public void Reload()
        {
            Context.Get<GameStateManager>().Dispose();
            Context.Dispose();

            Start();
        }

        private void Update()
        {
            _timer.Update();
        }

        private void LateUpdate()
        {
            _timer.LateUpdate();
        }

        private void FixedUpdate()
        {
            _timer.FixedUpdate();
        }

        private void OnDrawGizmos()
        {
            if (Application.isPlaying)
            {
                _timer.OnDrawGizmos();
            }
        }
    }
}