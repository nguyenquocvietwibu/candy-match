using System;

public interface IBoardView : IView
{
    public event Action<int, int, int, int> SwapRequested;
    public void Reset();
    public void Clear();
}