using System;
using Database;
using Labyrinth;
using TMPro;
using UI.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class MazeSettings : MonoBehaviour
    {
        [SerializeField] private TMP_InputField xTilesInputField;
        [SerializeField] private TMP_InputField yTilesInputField;
        [SerializeField] private TMP_InputField exitsAmountInputField;
        [SerializeField] private Button saveButton;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private CanvasGroup mainMenuCanvasGroup;

        private void Start()
        {
            InitializeActions();
        }

        private void InitializeActions()
        {
            saveButton.onClick.AddListener(SaveSettings);
        }

        private void SaveSettings()
        {
            var labyrinthSettings = new LabyrinthSettings();
            labyrinthSettings.ExitsAmount = int.Parse(exitsAmountInputField.text);
            labyrinthSettings.XTilesAmount = int.Parse(xTilesInputField.text);
            labyrinthSettings.YTilesAmount = int.Parse(yTilesInputField.text);
            DatabaseMediator.Instance.SaveLabyrinthSettingToDatabase(labyrinthSettings);
            UIStateSwitch.SwitchState(true, mainMenuCanvasGroup);
            UIStateSwitch.SwitchState(false, canvasGroup);
        }
    }
}