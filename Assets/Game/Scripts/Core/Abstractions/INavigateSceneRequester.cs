
using System;

public interface INavigateSceneRequester
{
    public event Action<SceneCategory> NavigateRequested;
}