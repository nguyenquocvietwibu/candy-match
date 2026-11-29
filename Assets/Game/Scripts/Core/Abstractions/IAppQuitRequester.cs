
using System;

public interface IQuitRequester
{
    public event Action QuitRequested;
}