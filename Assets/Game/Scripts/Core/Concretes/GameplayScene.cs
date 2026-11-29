using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Views.UI;


namespace Core
{
    public class GameplayScene : IStartableScene, INavigateSceneRequester, ISettingsRequester
    {
        private IHUDView _hud;
        private IPauseMenu _pauseMenu;
        private ITimeToReadyPopup _timeToReadyPopup;
        public event Action<SceneCategory> NavigateRequested;
        public event Action SettingsRequested;

        private ViewGroup _gameplaySceneView;
        private IWorldTime _worldTime;
        private CancellationTokenSource _tokenSource = new();
        IConfirmationPopup _mainMenuConfirmationPopup;
        IConfirmationPopup _restartConfirmtaionPopup;
        IBoardView _boardView;

        public GameplayScene(
            IHUDView hud,
            IPauseMenu pauseMenu,
            ITimeToReadyPopup timeToReadyPopup,
            IWorldTime worldTime,
            IConfirmationPopup mainMenuConfirmationPopup,
            IConfirmationPopup restartConfirmtaionPopup,
            IBoardView boardView)
        {
            _boardView = boardView;
            _hud = hud;
            _pauseMenu = pauseMenu;
            _timeToReadyPopup = timeToReadyPopup;
            _mainMenuConfirmationPopup = mainMenuConfirmationPopup;
            _restartConfirmtaionPopup = restartConfirmtaionPopup;
            _worldTime = worldTime;

            _gameplaySceneView = new(
                new HashSet<IView>()
                {
                    _hud,
                    _timeToReadyPopup,
                    _boardView
                });

            _hud.PauseButtonClicked += OnPauseClicked;
            _pauseMenu.ResumeButtonClicked += OnResumeClicked;
            _pauseMenu.RestartButtonClicked += OnRestartClicked;
            _pauseMenu.MainMenuButtonClicked += OnMainMenuClicked;
            _pauseMenu.SettingsButtonClicked += () => SettingsRequested?.Invoke();
            _mainMenuConfirmationPopup.ConfirmButtonClicked += () => NavigateRequested?.Invoke(SceneCategory.Title);
            _restartConfirmtaionPopup.ConfirmButtonClicked += () => NavigateRequested?.Invoke(SceneCategory.Gameplay);

        }

        private void OnResumeClicked()
        {
            ResumeWorldTime();
            _pauseMenu.Hide();
        }
        private void ResumeWorldTime()
        {
            _worldTime.Resume();
        }
        private void OnPauseClicked()
        {
            _worldTime.Pause();
            _pauseMenu.Show();
        }

        private void OnRestartClicked()
        {
            _restartConfirmtaionPopup.Show();
        }

        private void OnMainMenuClicked()
        {
            _mainMenuConfirmationPopup.Show();
        }
        public void Enter()
        {
            _gameplaySceneView.Show();
            _boardView.Reset();
        }

        public void Exit()
        {
            _tokenSource.Cancel();
            _mainMenuConfirmationPopup.Hide();
            _restartConfirmtaionPopup.Hide();
            _timeToReadyPopup.Reset();
            _gameplaySceneView.Hide();
            _pauseMenu.Hide();
            ResumeWorldTime();
            _boardView.Clear();
            _hud.Reset();
        }

        public async void Start()
        {
            try
            {
                await _timeToReadyPopup.CountDownAsync(GetValidCountDownToken());
                _hud.SetScore(0);
                await _hud.CountDownTimeLeftAsync(GetValidCountDownToken());
            }
            catch (OperationCanceledException) { }
        }

        private CancellationToken GetValidCountDownToken()
        {
            if (_tokenSource != null &&
                !_tokenSource.IsCancellationRequested) return _tokenSource.Token;
            _tokenSource.Dispose();
            _tokenSource = new();
            return _tokenSource.Token;
        }
    }
}