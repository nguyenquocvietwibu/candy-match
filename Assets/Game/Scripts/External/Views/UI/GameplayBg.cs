using UnityEngine;

namespace Views.UI
{
    [RequireComponent(typeof(Canvas))]
    public class GameplayBg : HideOnAwakeView
    {
        [SerializeField] Canvas _canvas;
        public void SetCanvasRenderModeCamera(Camera camera)
        {
            _canvas.renderMode = RenderMode.ScreenSpaceCamera;
            _canvas.worldCamera = camera;
        }
    }
}