using System;
using System.Collections.Generic;
using Database;
using Player;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace UI
{
    public class FinishGame : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private TMP_Text currentResultText;
        [SerializeField] private TMP_Text bestResultText;
        [SerializeField] private Button okButton;

        private void Start()
        {
            okButton.onClick.AddListener(() => SceneManager.LoadSceneAsync(0));
        }

        public void Initialize(ResultData resultData)
        {
            var allResults = DatabaseMediator.Instance.GetBestResultsFromDatabase();
            var mazeSettings = DatabaseMediator.Instance.GetLabyrinthSettingsFromDatabase();
            string mazeId = $"{mazeSettings.ExitsAmount}{mazeSettings.XTilesAmount}{mazeSettings.YTilesAmount}";
            if (allResults == null)
            {
                allResults = new List<ResultData>();
                resultData.MazeId = mazeId;
                allResults.Add(resultData);
                currentResultText.text = $"Current time: {resultData.Time}";
                bestResultText.text = $"Best time: {resultData.Time}";
                DatabaseMediator.Instance.SaveBestResultsToDatabase(allResults);
                return;
            }

            var currentBestMazeData = allResults.Find(x => x.MazeId == mazeId);
            Debug.LogError(currentBestMazeData);
            if (currentBestMazeData == null)
            {
                resultData.MazeId = mazeId;
                allResults.Add(resultData);
                currentResultText.text = $"Current time: {resultData.Time}";
                bestResultText.text = $"Best time: {resultData.Time}";
                DatabaseMediator.Instance.SaveBestResultsToDatabase(allResults);
                return;
            }

            if (BestResultCheck(resultData, currentBestMazeData))
            {
                currentResultText.text = $"Current time: {resultData.Time}";
                bestResultText.text = $"Best time: {resultData.Time}";
                currentBestMazeData.Time = resultData.Time;
                DatabaseMediator.Instance.SaveBestResultsToDatabase(allResults);
                return;
            }
            currentResultText.text = $"Current time: {resultData.Time}";
            bestResultText.text = $"Best time: {currentBestMazeData.Time}";
        }

        private bool BestResultCheck(ResultData resultData, ResultData currentBestResult)
        {
            TryParseToSeconds(currentBestResult.Time, out var currentBestTime);
            TryParseToSeconds(resultData.Time, out var currentTime);
            if (currentBestTime < currentTime)
            {
                return false;
            }

            return true;
        }

        private static bool TryParseToSeconds(string timeString, out float seconds)
        {
            seconds = 0f;
            
            string[] parts = timeString.Split(':', '.');
            if (parts.Length < 3)
                return false;

            if (!int.TryParse(parts[0], out int minutes)) return false;
            if (!int.TryParse(parts[1], out int sec)) return false;
            if (!int.TryParse(parts[2], out int centi)) return false;

            seconds = minutes * 60f + sec + centi / 100f;
            return true;
        }
    }
}