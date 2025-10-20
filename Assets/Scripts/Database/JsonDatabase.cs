using System.Collections.Generic;
using Database.Interfaces;
using Labyrinth;
using Player;
using UI.Utils;
using UnityEngine;

namespace Database
{
    public class JsonDatabase : MonoBehaviour, IDatabase
    {
        private string mazeSettingFileName = "mazeSetting.json";
        private string bestResultFileName = "bestResult.json";

        public LabyrinthSettings LoadLabyrinthSettings()
        {
            return JsonConverter.JsonToObject<LabyrinthSettings>(mazeSettingFileName);
        }

        public void SaveLabyrinthSettings(LabyrinthSettings labyrinthSettings)
        {
            JsonConverter.ObjectToJson(labyrinthSettings, mazeSettingFileName);
        }

        public List<ResultData> LoadBestResult()
        {
            return JsonConverter.JsonToObject<List<ResultData>>(bestResultFileName);
        }

        public void SaveBestResult(List<ResultData> bestResult)
        {
            JsonConverter.ObjectToJson(bestResult, bestResultFileName);
        }
    }
}