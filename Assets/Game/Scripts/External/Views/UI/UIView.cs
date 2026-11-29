using System;
using UnityEngine;
namespace Views
{
    public class HideOnAwakeView : View, IView
    {
        protected override void Awake()
        {
            Hide();
        }
    }
}