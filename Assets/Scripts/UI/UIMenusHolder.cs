using Player;
using UnityEngine;

namespace UI
{
    public class UIMenusHolder : MonoBehaviour
    {
        public static UIMenusHolder Instance;
        [SerializeField]private FinishGame finishGameMenuPrefab;
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void FinishGame(ResultData resultData)
        {
            var finishGameUI=Instantiate(finishGameMenuPrefab, transform);
            finishGameUI.Initialize(resultData);
        }
    }
}