using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Core
{
    public class SceneCoordinator
    {
        public IEnumerable<INavigateSceneRequester> _navigateSceneRequesters;
        public SceneNavigator _sceneNavigator;
        public SceneCoordinator(
            IEnumerable<INavigateSceneRequester> navigateSceneRequesters,
            SceneNavigator sceneNavigator)
        {
            _navigateSceneRequesters = navigateSceneRequesters;
            _sceneNavigator = sceneNavigator;

            foreach (INavigateSceneRequester requester in _navigateSceneRequesters)
            {
                requester.NavigateRequested += OnNavigateRequested;
            }
        }

        private async void OnNavigateRequested(SceneCategory sceneKey)
        {
            try
            {
                await _sceneNavigator.NavigateToAsync(sceneKey);
            }
            catch (OperationCanceledException) { }
        }
        public async ValueTask CoordinateTo(SceneCategory sceneKey)
        {
            OnNavigateRequested(sceneKey);
        }
    }
}
