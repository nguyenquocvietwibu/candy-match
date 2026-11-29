using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Views.UI
{
    public class HUD : HideOnAwakeView, IHUDView
    {
        [SerializeField] private Button _pauseButton;
        [SerializeField] private TextMeshProUGUI _scoreTextGUI;
        [SerializeField] private TextMeshProUGUI _timeLeftTextGUI;
        [SerializeField] private Slider _timeLeftSlider;
        public event Action PauseButtonClicked;
        [SerializeField] float _defaultTimeLeft = 60;
        private string _defaultScoreText;
        private string _defaultTimeLeftText;

        void IHUDView.Reset()
        {
            ResetTimeleftSlider();
            _scoreTextGUI.SetText(_defaultScoreText);
            _timeLeftTextGUI.SetText(_defaultTimeLeftText);
        }

        protected override void Awake()
        {
            base.Awake();
            _pauseButton.onClick.AddListener(() => PauseButtonClicked?.Invoke());
            _defaultScoreText = _scoreTextGUI.text;
            _defaultTimeLeftText = _timeLeftTextGUI.text;
            _timeLeftSlider.minValue = 0;
            _timeLeftSlider.maxValue = _defaultTimeLeft;
            ResetTimeleftSlider();
        }
        
        private async UniTask CountDownTimeLeftInternalAsync(CancellationToken token)
        {
            try
            {
                float timeLeft = _defaultTimeLeft;
                while (timeLeft >= 0)
                {
#if UNITY_EDITOR
                    if (_timeLeftSlider != null)
#endif
                    {
                        _timeLeftSlider.value = timeLeft;
                        _timeLeftTextGUI.SetText("{0}s", Mathf.CeilToInt(timeLeft));
                        timeLeft -= Time.deltaTime;
                        await UniTask.NextFrame(token);
                    }
                }
            }
            finally
            {
                _timeLeftSlider.value = 0;
            }   
        }

        public ValueTask CountDownTimeLeftAsync(CancellationToken token)
        {
            return CountDownTimeLeftInternalAsync(token);
        }

        private void ResetTimeleftSlider()
        {
            _timeLeftSlider.value = _defaultTimeLeft;
        }

        public void SetScore(int value)
        {
            _scoreTextGUI.SetText("{0}", value);
        }
    }
}


