
using System;

namespace Core
{
    public class AppQuitCoordinator
    {
        private IQuitRequester _quitRequester;
        private IQuitService _quitService;
        public AppQuitCoordinator(
            IQuitRequester quitRequester,
            IQuitService quitService)
        {
            _quitService = quitService;
            _quitRequester = quitRequester;

            _quitRequester.QuitRequested += OnQuitRequested;

        }

        private void OnQuitRequested()
        {
            _quitService.Quit();
        }

    } 
}