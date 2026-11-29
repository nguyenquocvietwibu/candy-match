using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Core
{


    public class SceneNavigator
    {
        private IScene _currentScene;
        private Dictionary<SceneCategory, IScene> _sceneDict;
        private readonly IFader _screenFader;

        public SceneNavigator(
            IFader screenFader, 
            Dictionary<SceneCategory, IScene> sceneDict)
        {
            _screenFader = screenFader;
            _sceneDict = sceneDict;
        }
        public async ValueTask NavigateToAsync(SceneCategory sceneKey)
        {
            await _screenFader.FadeOutAsync();
            _currentScene?.Exit();
            _currentScene = _sceneDict[sceneKey];
            _currentScene.Enter();
            await _screenFader.FadeInAsync();
            if (_currentScene is IStartableScene currentStartableScene) currentStartableScene.Start();
        }
    }

}
