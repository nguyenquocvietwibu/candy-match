using System;
using System.Collections;
using System.Collections.Generic;

namespace Core
{
    public class SettingsCoordinator
    {
        private IEnumerable<ISettingsRequester> _requesters;
        private ISettingsMenuView _settingsMenuView;
        public SettingsCoordinator(
            IEnumerable<ISettingsRequester> requesters,
            ISettingsMenuView settingsMenuView)
        {
            _settingsMenuView = settingsMenuView;
            _requesters = requesters;
            foreach (var requester in _requesters)
            {
                requester.SettingsRequested += OnSettingsRequested;
            }
            _settingsMenuView.BackButtonClicked += OnBackButtonClicked;
        }

        private void OnBackButtonClicked()
        {
            _settingsMenuView.Hide();
        }

        private void OnSettingsRequested()
        {
            _settingsMenuView.Show();
        }
    }
}