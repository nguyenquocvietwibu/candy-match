using System;
using System.Collections.Generic;

namespace Core
{
    public class TitleScene : IScene, IQuitRequester, INavigateSceneRequester, ISettingsRequester
    {
        private IMainMenuView _mainMenu;
        private IConfirmationPopup _quitConfirmationPopup;
        public event Action SettingsRequested;
        public event Action QuitRequested;
        public event Action<SceneCategory> NavigateRequested;


        public TitleScene(
            IMainMenuView mainMenu, 
            IConfirmationPopup quitConfirmationPopup)
        {
            _mainMenu = mainMenu;
            _quitConfirmationPopup = quitConfirmationPopup;

            _mainMenu.PlayButtonClicked += OnPlayButtonClicked;
            _mainMenu.SettingsButtonClicked += OnSettingsButtonClicked;
            _mainMenu.QuitButtonClicked += OnQuitButtonClicked;

            _quitConfirmationPopup.ConfirmButtonClicked += OnQuitConfirmed;

        }

        private void OnQuitConfirmed()
        {
            QuitRequested?.Invoke();
        }

        private void OnQuitButtonClicked()
        {
            _quitConfirmationPopup.Show();
        }

        private void OnSettingsButtonClicked()
        {
            SettingsRequested?.Invoke();
        }

        private void OnPlayButtonClicked()
        {
            NavigateRequested?.Invoke(SceneCategory.Gameplay);
        }

        void IScene.Enter()
        {
            _mainMenu.Show();
        }

        void IScene.Exit()
        {
            _mainMenu.Hide();
        }
    }
}