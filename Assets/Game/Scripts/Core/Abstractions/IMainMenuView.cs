using System;

public interface IMainMenuView : IView
{
    public event Action PlayButtonClicked;
    public event Action SettingsButtonClicked;
    public event Action QuitButtonClicked;
}