using UnityEngine;

namespace UI.Utils
{
    public static class UIStateSwitch 
    {
        public static void SwitchState(bool state,CanvasGroup canvasGroup)
        {
            if (state)
            {
                canvasGroup.alpha = 1;
                canvasGroup.interactable = true;
                canvasGroup.blocksRaycasts = true;
                return;
            }
            canvasGroup.alpha = 0;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
    }
}
