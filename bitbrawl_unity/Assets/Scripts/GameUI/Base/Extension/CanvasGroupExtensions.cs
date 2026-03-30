using UnityEngine;

namespace GameUI.Base.Extension
{
    public static class CanvasGroupExtensions
    {
        public static void SetInteractable(this CanvasGroup canvasGroup, bool interactable)
        {
            canvasGroup.blocksRaycasts = interactable;
            canvasGroup.interactable = interactable;
        }
    }
}