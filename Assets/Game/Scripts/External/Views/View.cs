using System.Collections;
using UnityEngine;

public class View : MonoBehaviour, IView
{
    protected virtual void Awake() { }
    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }
}