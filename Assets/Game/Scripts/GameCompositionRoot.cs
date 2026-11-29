using Core;
using Cysharp.Threading.Tasks;
using External;
using System;
using System.Collections.Generic;
using UnityEngine;
using Views.UI;
using Views.World;


public class GameCompositionRoot : MonoBehaviour
{
    [SerializeField] private PrefabProviderSO _prefabProviderSO;
    [SerializeField] private CandyDatabaseSO _candyDbSO;
    [SerializeField] private GameUI _gameUI;
    [SerializeField] private Board _board;
    private async void Start()
    {
        await InitAsync();
    }

    private async UniTask InitAsync()
    {
        AppService appService = new();
        Transform candyPoolHolder = new GameObject("Candy Pool").transform;

        ObjectPool<Candy> candyPool = new(
            createFunc: () =>
            {
                Candy candy = Instantiate(_prefabProviderSO.Candy, candyPoolHolder);
                candy.Hide();
                return candy;
            },
            onReturn: (candy) =>
            {
                candy.transform.SetParent(candyPoolHolder);
            },
            prewarmQuantity: 111);


        TitleScene titleScene = new(
            mainMenu: _gameUI.MainMenu,
            quitConfirmationPopup: _gameUI.QuitConfirmationPopup);

        CandyBoard candyBoard = new(
            board: _board,
            candyPool: candyPool,
            candyDbSO: _candyDbSO);

        GameplayScene gameplayScene = new(
            hud: _gameUI.HUD,
            pauseMenu: _gameUI.PauseMenu,
            timeToReadyPopup: _gameUI.TimeToReadyPopup,
            mainMenuConfirmationPopup: _gameUI.MainMenuConfirmationPopup,
            restartConfirmtaionPopup: _gameUI.RestartConfirmationPopup,
            worldTime: new WorldTime(),
            boardView: candyBoard);

        Dictionary<SceneCategory, IScene> sceneDict = new()
        {
            [SceneCategory.Title] = titleScene,
            [SceneCategory.Gameplay] = gameplayScene,
        };

        AppQuitCoordinator appQuitCoordinator = new(
            quitRequester: titleScene,
            quitService: appService);

        SceneNavigator sceneNavigator = new(
            screenFader: _gameUI.ScreenFader,
            sceneDict: sceneDict);

        SettingsCoordinator settingsCoordinator = new(
            requesters: new HashSet<ISettingsRequester>()
            {
                titleScene,
                gameplayScene
            },
            _gameUI.SettingsMenu);

        SceneCoordinator sceneCoordinator = new(
            navigateSceneRequesters: new HashSet<INavigateSceneRequester>
            {
                titleScene,
                gameplayScene
            },
            sceneNavigator: sceneNavigator);

        await UniTask.Delay(TimeSpan.FromSeconds(1));
        await sceneCoordinator.CoordinateTo(SceneCategory.Title);
    }

}
