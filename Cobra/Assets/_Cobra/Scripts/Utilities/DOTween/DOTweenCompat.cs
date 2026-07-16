using UnityEngine;
using System;
using System.Collections.Generic;

namespace DG.Tweening
{
    public delegate void TweenCallback();

    public interface ITweenTarget { }

    public enum LoopType
    {
        Restart,
        Yoyo
    }

    public class Tweener
    {
        public float Duration { get; set; }
        private float _elapsed;
        private float _startValue;
        private float _endValue;
        private Transform _target;
        private Action<float> _onUpdate;
        private Ease _easeType;
        private bool _isKilled;
        private TweenCallback _onComplete;
        private int _loopCount = 0;
        private LoopType _loopType = LoopType.Restart;
        private float _delay = 0;
        private bool _delayActive = true;

        public Tweener(Transform target, float duration, float startValue, float endValue, Action<float> onUpdate)
        {
            _target = target;
            Duration = duration;
            _startValue = startValue;
            _endValue = endValue;
            _onUpdate = onUpdate;
            _elapsed = 0;
            _easeType = Ease.Linear;
            _isKilled = false;
        }

        public Tweener SetEase(Ease easeType)
        {
            _easeType = easeType;
            return this;
        }

        public Tweener OnComplete(TweenCallback callback)
        {
            _onComplete = callback;
            return this;
        }

        public Tweener SetDelay(float delay)
        {
            _delay = delay;
            _delayActive = true;
            return this;
        }

        public Tweener SetLoops(int loopCount, LoopType loopType)
        {
            _loopCount = loopCount;
            _loopType = loopType;
            return this;
        }

        public void Kill()
        {
            _isKilled = true;
        }

        public bool Update()
        {
            if (_isKilled)
                return false;

            if (_delayActive)
            {
                _delay -= Time.deltaTime;
                if (_delay > 0)
                    return true;
                _delayActive = false;
                _elapsed = 0;
            }

            _elapsed += Time.deltaTime;
            if (_elapsed >= Duration)
            {
                _onUpdate?.Invoke(_endValue);

                if (_loopCount != 0)
                {
                    if (_loopCount > 0)
                        _loopCount--;

                    _elapsed = 0;
                    if (_loopType == LoopType.Yoyo)
                    {
                        // Swap start and end for yoyo
                        float temp = _startValue;
                        _startValue = _endValue;
                        _endValue = temp;
                    }
                    return true;
                }

                _onComplete?.Invoke();
                _isKilled = true;
                return false;
            }

            float t = _elapsed / Duration;
            float easedt = ApplyEase(t, _easeType);
            float value = Mathf.Lerp(_startValue, _endValue, easedt);
            _onUpdate?.Invoke(value);
            return true;
        }

        private float ApplyEase(float t, Ease ease)
        {
            return ease switch
            {
                Ease.OutQuint => OutQuint(t),
                Ease.OutBack => OutBack(t),
                Ease.InOutSine => InOutSine(t),
                Ease.OutCubic => OutCubic(t),
                _ => t
            };
        }

        private static float OutQuint(float t)
        {
            t -= 1;
            return t * t * t * t * t + 1;
        }

        private static float OutBack(float t)
        {
            float c1 = 1.70158f;
            float c3 = c1 + 1;
            return 1 + c3 * Mathf.Pow(t - 1, 3) + c1 * Mathf.Pow(t - 1, 2);
        }

        private static float InOutSine(float t)
        {
            return -(Mathf.Cos(Mathf.PI * t) - 1) / 2;
        }

        private static float OutCubic(float t)
        {
            return 1 - Mathf.Pow(1 - t, 3);
        }
    }

    public class Sequence
    {
        private List<ITweenSequenceItem> _items = new();
        private int _currentIndex = 0;
        private bool _isPlaying = false;
        private float _sequenceTime = 0;
        private float _currentItemStart = 0;
        private int _loopCount = 0;
        private LoopType _loopType = LoopType.Restart;

        public Sequence Append(Tweener tweener)
        {
            _items.Add(new TweenerItem(tweener));
            return this;
        }

        public Sequence AppendCallback(TweenCallback callback)
        {
            _items.Add(new CallbackItem(callback));
            return this;
        }

        public Sequence SetLoops(int loopCount, LoopType loopType)
        {
            _loopCount = loopCount;
            _loopType = loopType;
            return this;
        }

        public void Play()
        {
            _isPlaying = true;
            _currentIndex = 0;
            _sequenceTime = 0;
            _currentItemStart = 0;
            TweenSequenceManager.RegisterSequence(this);
        }

        internal bool Update()
        {
            if (!_isPlaying || _currentIndex >= _items.Count)
            {
                // Check if we should loop
                if (_isPlaying && _currentIndex >= _items.Count && _loopCount != 0)
                {
                    if (_loopCount > 0)
                        _loopCount--;

                    // Reset for next loop
                    _currentIndex = 0;
                    _sequenceTime = 0;
                    _currentItemStart = 0;
                    return true;
                }
                return false;
            }

            _sequenceTime += Time.deltaTime;
            var currentItem = _items[_currentIndex];

            if (currentItem.Update(_sequenceTime - _currentItemStart))
            {
                return true;
            }
            else
            {
                _currentIndex++;
                if (_currentIndex < _items.Count)
                {
                    _currentItemStart = _sequenceTime;
                }
                else
                {
                    // Sequence finished, check for loops
                    if (_loopCount != 0)
                    {
                        if (_loopCount > 0)
                            _loopCount--;

                        _currentIndex = 0;
                        _currentItemStart = _sequenceTime;
                        return true;
                    }
                    _isPlaying = false;
                    return false;
                }
                return true;
            }
        }
    }

    internal interface ITweenSequenceItem
    {
        bool Update(float elapsed);
    }

    internal class TweenerItem : ITweenSequenceItem
    {
        private Tweener _tweener;
        private float _elapsed = 0;

        public TweenerItem(Tweener tweener)
        {
            _tweener = tweener;
        }

        public bool Update(float elapsed)
        {
            _elapsed = elapsed;
            if (_elapsed >= _tweener.Duration)
            {
                // Ensure final value is set
                _tweener.Update();
                while (_tweener.Update()) { }
                return false;
            }
            _tweener.Update();
            return true;
        }
    }

    internal class CallbackItem : ITweenSequenceItem
    {
        private TweenCallback _callback;
        private bool _called = false;

        public CallbackItem(TweenCallback callback)
        {
            _callback = callback;
        }

        public bool Update(float elapsed)
        {
            if (!_called)
            {
                _callback?.Invoke();
                _called = true;
            }
            return false;
        }
    }

    public enum Ease
    {
        Linear,
        OutQuint,
        OutBack,
        InOutSine,
        OutCubic
    }

    public static class DOTween
    {
        private static List<Tweener> _activeTweens = new();

        public static Tweener DOScale(this Transform target, Vector3 endValue, float duration)
        {
            Vector3 startValue = target.localScale;
            Tweener tweener = new Tweener(target, duration, 0, 1, (t) =>
            {
                target.localScale = Vector3.Lerp(startValue, endValue, t);
            });
            _activeTweens.Add(tweener);
            return tweener;
        }

        public static Tweener DOFade(this CanvasGroup canvasGroup, float endAlpha, float duration)
        {
            float startAlpha = canvasGroup.alpha;
            Tweener tweener = new Tweener(null, duration, startAlpha, endAlpha, (t) =>
            {
                canvasGroup.alpha = t;
            });
            _activeTweens.Add(tweener);
            return tweener;
        }

        public static Tweener DOFade(this TMPro.TextMeshProUGUI text, float endAlpha, float duration)
        {
            Color startColor = text.color;
            Tweener tweener = new Tweener(null, duration, startColor.a, endAlpha, (t) =>
            {
                Color color = text.color;
                color.a = t;
                text.color = color;
            });
            _activeTweens.Add(tweener);
            return tweener;
        }

        public static Tweener DOFade(this UnityEngine.UI.Image image, float endAlpha, float duration)
        {
            Color startColor = image.color;
            Tweener tweener = new Tweener(null, duration, startColor.a, endAlpha, (t) =>
            {
                Color color = image.color;
                color.a = t;
                image.color = color;
            });
            _activeTweens.Add(tweener);
            return tweener;
        }

        public static Tweener DOFade(this UnityEngine.UI.Graphic graphic, float endAlpha, float duration)
        {
            Color startColor = graphic.color;
            Tweener tweener = new Tweener(null, duration, startColor.a, endAlpha, (t) =>
            {
                Color color = graphic.color;
                color.a = t;
                graphic.color = color;
            });
            _activeTweens.Add(tweener);
            return tweener;
        }

        public static Sequence Sequence()
        {
            return new Sequence();
        }

        public static void KillAll()
        {
            foreach (var tween in _activeTweens)
                tween.Kill();
            _activeTweens.Clear();
        }

        internal static void UpdateTweens()
        {
            for (int i = _activeTweens.Count - 1; i >= 0; i--)
            {
                if (!_activeTweens[i].Update())
                {
                    _activeTweens.RemoveAt(i);
                }
            }
        }
    }

    public class TweenSequenceManager : MonoBehaviour
    {
        private static TweenSequenceManager _instance;
        private static List<Sequence> _activeSequences = new();

        public static void RegisterSequence(Sequence sequence)
        {
            if (_instance == null)
            {
                GameObject go = new GameObject("TweenSequenceManager");
                _instance = go.AddComponent<TweenSequenceManager>();
                DontDestroyOnLoad(go);
            }
            _activeSequences.Add(sequence);
        }

        private void Update()
        {
            DOTween.UpdateTweens();

            for (int i = _activeSequences.Count - 1; i >= 0; i--)
            {
                if (!_activeSequences[i].Update())
                {
                    _activeSequences.RemoveAt(i);
                }
            }
        }
    }
}
