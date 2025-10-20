using Labyrinth;
using Labyrinth.Utils;
using Player;
using UI.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] private Button startGameButton;
        [SerializeField] private Button mazeSettingsButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private LabyrinthGenerator labyrinthGenerator;
        [SerializeField] private PlayerSpawner playerSpawner;
        [SerializeField] private CanvasGroup mainMenuCanvasGroup;
        [SerializeField] private CanvasGroup mazeSettingsCanvasGroup;
        [SerializeField] private PlayerHud playerHud;

        private void Start()
        {
            InitializeButtonsAction();
        }

        private void InitializeButtonsAction()
        {
            startGameButton.onClick.AddListener(StartGame);
            mazeSettingsButton.onClick.AddListener(() =>
            {
                UIStateSwitch.SwitchState(false, mainMenuCanvasGroup);
                UIStateSwitch.SwitchState(true, mazeSettingsCanvasGroup);
            });
            quitButton.onClick.AddListener(Application.Quit);
        }

        private void StartGame()
        {
            UIStateSwitch.SwitchState(false, mainMenuCanvasGroup);
            playerHud.EnableHud();
            var map = labyrinthGenerator.BuildLabyrinthMapAsync();
            MazeUtils.TryGetCenterFloor(map.Result, out var playerPosition);
            var player = playerSpawner.SpawnPlayer(playerPosition).GetComponent<PlayerController2D>();

            playerHud.GetStopwatchUI().StartTimer();
            playerHud.GetPlayerDistanceTracker().SetPlayer(player.transform);
            player.SetPlayerHud(playerHud);
        }
    }
}