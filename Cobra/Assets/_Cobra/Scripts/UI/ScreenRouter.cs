using UnityEngine;
using System.Collections.Generic;
using DG.Tweening;

namespace Cobra.UI
{
    public enum Route
    {
        Splash,
        Home,
        Matchmaking,
        CreateTable,
        Lobby,
        Dealing,
        Game,
        Declare,
        Results,
        Tournament,
        Rules,
        Profile,
        Store,
        Friends,
        Settings
    }

    public class ScreenRouter : MonoBehaviour
    {
        [SerializeField] private Transform contentContainer;
        [SerializeField] private CanvasGroup fadeOverlay;
        private Stack<Route> _navigationStack = new();
        private ScreenBase _currentScreen;

        private Dictionary<Route, ScreenBase> _screenCache = new();

        private const float TransitionDuration = 0.26f;

        private void Awake()
        {
            Debug.Log("ScreenRouter.Awake() called");
            LoadScreen(Route.Splash);
            Debug.Log($"Current screen after load: {_currentScreen?.gameObject.name}");
            _currentScreen?.OnEnter();
        }

        public void Go(Route route)
        {
            StartTransition(route, false);
        }

        public void Push(Route route)
        {
            _navigationStack.Push(_currentScreen ? _currentScreen.Route : Route.Home);
            StartTransition(route, false);
        }

        public void Back()
        {
            if (_navigationStack.Count > 0)
            {
                Route previous = _navigationStack.Pop();
                StartTransition(previous, true);
            }
        }

        private void StartTransition(Route targetRoute, bool isBack)
        {
            if (_currentScreen != null)
                _currentScreen.OnExit();

            LoadScreen(targetRoute);

            DOTween.Sequence()
                .Append(fadeOverlay.DOFade(0.3f, 0.1f))
                .AppendCallback(() =>
                {
                    _currentScreen.OnEnter();
                })
                .Append(fadeOverlay.DOFade(0, TransitionDuration).SetEase(Ease.OutQuint))
                .Play();
        }

        private void LoadScreen(Route route)
        {
            Debug.Log($"LoadScreen({route}) called");
            if (_screenCache.TryGetValue(route, out var cached))
            {
                Debug.Log($"Using cached screen: {cached.gameObject.name}");
                _currentScreen = cached;
                _currentScreen.gameObject.SetActive(true);
                return;
            }

            string prefabPath = $"Prefabs/Screens/{route}Screen";
            Debug.Log($"Loading prefab from: {prefabPath}");
            ScreenBase prefab = Resources.Load<ScreenBase>(prefabPath);

            if (prefab == null)
            {
                Debug.LogError($"Screen prefab not found: {prefabPath}");
                return;
            }
            Debug.Log($"Prefab loaded: {prefab.gameObject.name}");
            Debug.Log($"contentContainer is: {contentContainer?.name ?? "NULL"}");

            ScreenBase instance = Instantiate(prefab, contentContainer);
            Debug.Log($"Instance created: {instance?.gameObject.name}, Parent: {instance?.transform.parent?.name ?? "NULL"}");


            // Ensure the RectTransform stretches to fill the parent
            RectTransform rectTransform = instance.GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                rectTransform.anchorMin = Vector2.zero;
                rectTransform.anchorMax = Vector2.one;
                rectTransform.offsetMin = Vector2.zero;
                rectTransform.offsetMax = Vector2.zero;
            }

            instance.Route = route;
            _screenCache[route] = instance;
            _currentScreen = instance;
        }
    }
}
