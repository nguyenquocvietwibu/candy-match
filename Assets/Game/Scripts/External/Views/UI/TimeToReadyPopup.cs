using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace Views.UI
{
    public class TimeToReadyPopup : HideOnAwakeView, ITimeToReadyPopup
    {
        [SerializeField] private TextMeshProUGUI _textGUI;
        [SerializeField] private string _defaultText;
        [SerializeField] private int _timeToReadyNumber = 3;
        protected override void Awake()
        {
            base.Awake();
            _defaultText = _textGUI.text;
        }

        private async UniTask CountDownInternalAsync(CancellationToken token)
        {

            int currentTimeToReady = _timeToReadyNumber;
            int timeStep = 1;
            while (currentTimeToReady > 0)
            {
                SetTime(currentTimeToReady);
                await UniTask.Delay(TimeSpan.FromSeconds(timeStep), cancellationToken: token);
                currentTimeToReady -= timeStep;
            }
            Hide();
        }
        private void SetTime(int value)
        {
            _textGUI.SetText("{0}", value);
        }

    
        private void OnValidate()
        {
            _defaultText = _textGUI.text;
        }

        public ValueTask CountDownAsync(CancellationToken token)
        {
            return CountDownInternalAsync(token);
        }

        void ITimeToReadyPopup.Reset()
        {
            _textGUI.SetText(_defaultText);
        }

    }
}
