using System;
using System.Collections.Generic;
using Database.Interfaces;
using Labyrinth;
using Player;
using UnityEngine;

namespace Database
{
    public class DatabaseMediator : MonoBehaviour
    {
        [HideInInspector] public static DatabaseMediator Instance;
        [SerializeField] private DatabaseType databaseType;
        [SerializeField] private JsonDatabase jsonDatabase;
        private Dictionary<DatabaseType, IDatabase> databasesDic;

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

        private void Start()
        {
            InitializeDatabaseDictionary();
        }

        public LabyrinthSettings GetLabyrinthSettingsFromDatabase()
        {
            return databasesDic[databaseType].LoadLabyrinthSettings();
        }

        public void SaveLabyrinthSettingToDatabase(LabyrinthSettings labyrinthSettings)
        {
            databasesDic[databaseType].SaveLabyrinthSettings(labyrinthSettings);
        }
        public List<ResultData> GetBestResultsFromDatabase()
        {
            return databasesDic[databaseType].LoadBestResult();
        }

        public void SaveBestResultsToDatabase(List<ResultData> labyrinthSettings)
        {
            databasesDic[databaseType].SaveBestResult(labyrinthSettings);
        }

        private void InitializeDatabaseDictionary()
        {
            databasesDic = new Dictionary<DatabaseType, IDatabase>();
            databasesDic.Add(DatabaseType.Json, jsonDatabase);
        }

        private enum DatabaseType
        {
            Json
        }
    }
}