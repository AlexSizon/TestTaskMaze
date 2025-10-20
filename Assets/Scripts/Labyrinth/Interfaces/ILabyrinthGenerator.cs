using System.Collections;
using System.Threading.Tasks;

namespace Labyrinth.Interfaces
{
    public interface ILabyrinthGenerator
    {
        public bool[,] GenerateLabyrinthMap(LabyrinthSettings labyrinthSettings);
        public Task<bool[,]> BuildLabyrinthMapAsync();
    }
}