using System;

namespace CarChase.Manager
{
    public sealed class PauseManager
    {
        public event Action OnPauseChanged;

        private bool _isPaused;

        public bool IsPaused
        {
            get => _isPaused;
            set
            {
                if (_isPaused != value)
                {
                    _isPaused = value;
                    OnPauseChanged.SafeInvoke();
                }
            }
        }
    }
}
