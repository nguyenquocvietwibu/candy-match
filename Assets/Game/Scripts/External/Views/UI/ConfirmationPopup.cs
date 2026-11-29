using System;
using UnityEngine;
using UnityEngine.UI;

namespace Views.UI
{
    public class ConfirmationPopup : HideOnAwakeView, IConfirmationPopup
    {
        public event Action ConfirmButtonClicked;
        //public event Action CancelButtonClicked;

        [SerializeField] private Button _confirmButton;
        [SerializeField] private Button _cancelButton;

        protected override void Awake()
        {
            base.Awake();
            _confirmButton.onClick.AddListener(() => ConfirmButtonClicked?.Invoke());
            _cancelButton.onClick.AddListener(OnCancelButtonClicked);
        }

        private void OnCancelButtonClicked()
        {
            //CancelButtonClicked?.Invoke();
            Hide();
        }
    }
}