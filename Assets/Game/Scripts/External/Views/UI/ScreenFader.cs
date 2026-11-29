using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Views.UI
{
    public class ScreenFader : View, IFader
    {
        [SerializeField] CanvasGroup _canvasGroup;
        [SerializeField, Min(0f)] private float _fadeDuration = 1f;
        private CancellationToken _token;
        protected override void Awake()
        {
            _canvasGroup.alpha = _fadeDuration;
            _token = this.GetCancellationTokenOnDestroy();
        }
        private async UniTask FadeInInternalAsync()
        {
            await FadeToAsync(0);
            _canvasGroup.blocksRaycasts = false;
            _canvasGroup.interactable = true;
            Hide();
        }

        private async UniTask FadeOutInternalAsync()
        {
            Show();
            _canvasGroup.blocksRaycasts = true;
            _canvasGroup.interactable = false;
            await FadeToAsync(1);
     
        }

        private async UniTask FadeToAsync(float targetAlpha)
        {
            try
            {
                if (Mathf.Approximately(_canvasGroup.alpha, targetAlpha)) return;
                targetAlpha = Mathf.Clamp01(targetAlpha);
                float currentAlpha = _canvasGroup.alpha;
                float elapsedTime = 0;
                while (elapsedTime <= _fadeDuration)
                {
                    float progress = Mathf.Clamp01(elapsedTime / _fadeDuration);
#if UNITY_EDITOR
                    if (_canvasGroup != null)
#endif
                    {
                        _canvasGroup.alpha = Mathf.Lerp(currentAlpha, targetAlpha, progress);
                        elapsedTime += Time.unscaledDeltaTime;
                        await UniTask.NextFrame(_token);
                    }
                }
            }
            finally
            {
                    _canvasGroup.alpha = targetAlpha;
            }

        }

        public ValueTask FadeInAsync()
        {
            //return FadeInInternalAsync().AsValueTask();
            return FadeInInternalAsync();
        }

        public ValueTask FadeOutAsync()
        {
            return FadeOutInternalAsync();
        }
        private void SetAlpha(float alpha)
        {
            _canvasGroup.alpha = alpha;
        }
    }
}


