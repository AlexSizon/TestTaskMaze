using UI.Utils;
using UnityEngine;

namespace UI
{
    public class PlayerHud : MonoBehaviour
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private CanvasGroup mainMenuCanvasGroup;
        [SerializeField] private StopwatchUI stopwatchUI;
        [SerializeField] private PlayerDistanceTracker distanceTracker;
        public StopwatchUI GetStopwatchUI() => stopwatchUI;
        public PlayerDistanceTracker GetPlayerDistanceTracker() => distanceTracker;

        public void EnableHud()
        {
            UIStateSwitch.SwitchState(true, canvasGroup);
        }
    }
}