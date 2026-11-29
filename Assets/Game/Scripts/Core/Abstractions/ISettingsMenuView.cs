using System;

public interface ISettingsMenuView : IView
{
    public event Action BackButtonClicked;
}