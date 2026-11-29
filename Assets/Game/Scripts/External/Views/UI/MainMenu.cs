using System;
using UnityEngine;
using UnityEngine.UI;

namespace Views.UI
{
    public class MainMenu : HideOnAwakeView, IMainMenuView
    {
        [SerializeField] private Button _playButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _quitButton;

        public event Action PlayButtonClicked;
        public event Action SettingsButtonClicked;
        public event Action QuitButtonClicked;

        protected override void Awake()
        {
            base.Awake();
            _playButton.onClick.AddListener(() => PlayButtonClicked?.Invoke());
            _settingsButton.onClick.AddListener(() => SettingsButtonClicked?.Invoke());
            _quitButton.onClick.AddListener(() =>QuitButtonClicked?.Invoke());
        }

    }
}


