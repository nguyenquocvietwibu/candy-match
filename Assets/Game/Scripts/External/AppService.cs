using System.Collections;
using UnityEngine;

public class AppService : IQuitService
{
    public void Quit()
    {
        Debug.Log("App Quit!");
        Application.Quit();
    }
}