
using System;

public interface IConfirmationPopup : IView
{
    public event Action ConfirmButtonClicked;
    //public event Action CancelButtonClicked;
}