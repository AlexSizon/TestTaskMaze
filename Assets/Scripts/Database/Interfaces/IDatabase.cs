using System.Collections.Generic;
using Labyrinth;
using Player;

namespace Database.Interfaces
{
    public interface IDatabase
    {
        public LabyrinthSettings LoadLabyrinthSettings();
        public void SaveLabyrinthSettings(LabyrinthSettings labyrinthSettings);
        public List<ResultData> LoadBestResult();
        public void SaveBestResult(List<ResultData> bestResult);
    }
}