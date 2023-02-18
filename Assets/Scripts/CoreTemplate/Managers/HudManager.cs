using Game.Core.UI;
using Game.UI;
using Injection;
using System;
using System.Collections.Generic;
using System.Linq;
using Game.UI.Hud;
using UnityEngine;

namespace Game.Managers
{
    public sealed class HudManager
    {
        private const string kHudsPath = "Huds/{0}";

        public Action<bool> SINGLE_HUD_OPENED;

        [Inject] private GameView _gameView;
        [Inject] private Injector _injector;

        private Mediator _openedHud;
        private readonly List<Mediator> _additionalHuds;

        public bool IsShowed<T>()
        {
            return _openedHud is T || _additionalHuds.Exists(temp => temp is T);
        }

        public bool IsSingleOpened()
        {
            return null != _openedHud;
        }

        public HudManager()
        {
            _additionalHuds = new List<Mediator>();
        }

        public T ShowSingle<T>(params object[] args) where T : Mediator
        {
            if (null != _openedHud)
            {
                HideSingle();
            }

            _openedHud = (Mediator)Activator.CreateInstance(typeof(T), args);
            _injector.Inject(_openedHud);
            var fileName = typeof(T).Name.Replace("HudMediator", "");
            var hudPrefab = Resources.Load<BaseHud>(string.Format(kHudsPath, fileName));

            if (null == hudPrefab)
            {
                Logger.LogWarning("Can`t find prefab " + string.Format(kHudsPath, fileName));
            }
            var hudView = GameObject.Instantiate(hudPrefab, _gameView.Canvas.transform);
            _openedHud.Mediate(hudView);
            _openedHud.InternalShow();

            SINGLE_HUD_OPENED.SafeInvoke(true);

            return (T)_openedHud;
        }

        public void HideSingle()
        {
            if (null == _openedHud)
                return;

            _openedHud.InternalHide();
            _openedHud.Unmediate();
            _openedHud = null;

            SINGLE_HUD_OPENED.SafeInvoke(false);
        }

        public T ShowAdditional<T>(params object[] args) where T : Mediator
        {
            var opened = _additionalHuds.FirstOrDefault(temp => temp is T);
            if (null != opened)
            {
                Logger.LogWarning(typeof(T) + " is already opened");
                return opened as T;
            }

            var hud = (Mediator)Activator.CreateInstance(typeof(T), args);
            _injector.Inject(hud);
            var fileName = typeof(T).Name.Replace("HudMediator", "");
            var hudPrefab = Resources.Load<BaseHud>(string.Format(kHudsPath, fileName));

            if (null == hudPrefab)
            {
                throw new Exception("Not found " + fileName);
            }
            var parent = _gameView.Canvas.transform;
            var hudView = GameObject.Instantiate(hudPrefab, parent);
            hud.Mediate(hudView);
            hud.InternalShow();

            if (hud.HierarchyOrder == -1)
            {
                hudView.transform.SetAsLastSibling();
            }
            else
            {
                hudView.transform.SetSiblingIndex(hud.HierarchyOrder);
            }

            _additionalHuds.Add(hud);
            return (T)hud;
        }

        public void HideAdditional<T>() where T : Mediator
        {
            for (int i = _additionalHuds.Count - 1; i >= 0; i--)
            {
                var hud = _additionalHuds[i];

                if (!(hud is T))
                    continue;

                hud.InternalHide();
                hud.Unmediate();
                _additionalHuds.RemoveAt(i);
            }
        }

        public void HideAllAdditionals()
        {
            for (int i = _additionalHuds.Count - 1; i >= 0; i--)
            {
                var hud = _additionalHuds[i];

                hud.InternalHide();
                hud.Unmediate();
                _additionalHuds.RemoveAt(i);
            }
        }

        public bool TryPop()
        {
            for (int i = _additionalHuds.Count - 1; i >= 0; i--)
            {
                var hud = _additionalHuds[i];

                if (hud.CanPop())
                {
                    hud.InternalHide();
                    hud.Unmediate();
                    _additionalHuds.RemoveAt(i);

                    return true;
                }
            }

            return false;
        }
    }
}