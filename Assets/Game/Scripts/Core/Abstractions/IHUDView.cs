using System;
using System.Threading;
using System.Threading.Tasks;

public interface IHUDView : IView
{
    public event Action PauseButtonClicked;
    public ValueTask CountDownTimeLeftAsync(CancellationToken token);
    public void Reset();
    public void SetScore(int value);
}