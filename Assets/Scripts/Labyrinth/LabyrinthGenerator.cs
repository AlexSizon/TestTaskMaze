using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Database;
using Labyrinth.Interfaces;
using UnityEngine;

namespace Labyrinth
{
    public class LabyrinthGenerator : MonoBehaviour, ILabyrinthGenerator
    {
        [SerializeField] private GameObject tilePrefab;
        [SerializeField] private GameObject exitPrefab;
        [SerializeField] private Transform tilesParent;
        [SerializeField] private float tilesSize;
        private static List<Vector2Int> listOfExits = new List<Vector2Int>();

        private LabyrinthSettings defaultLabSettings = new LabyrinthSettings()
        {
            XTilesAmount = 20,
            YTilesAmount = 20,
            ExitsAmount = 1,
        };

        private readonly Vector2Int[] kDirs = new[]
        {
            new Vector2Int(1, 0),
            new Vector2Int(-1, 0),
            new Vector2Int(0, 1),
            new Vector2Int(0, -1),
        };

        public bool[,] GenerateLabyrinthMap(LabyrinthSettings labyrinthSettings)
        {
            if (labyrinthSettings.XTilesAmount < 1) labyrinthSettings.XTilesAmount = 1;
            if (labyrinthSettings.YTilesAmount < 1) labyrinthSettings.YTilesAmount = 1;
            var rng = new System.Random(0);

            int w = labyrinthSettings.XTilesAmount * 2 + 1;
            int h = labyrinthSettings.YTilesAmount * 2 + 1;
            var map = new bool[w, h];

            for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
                map[x, y] = true;

            var start = new Vector2Int(rng.Next(labyrinthSettings.XTilesAmount),
                rng.Next(labyrinthSettings.YTilesAmount));
            var stack = new Stack<Vector2Int>(labyrinthSettings.XTilesAmount * labyrinthSettings.YTilesAmount);
            var visited = new bool[labyrinthSettings.XTilesAmount, labyrinthSettings.YTilesAmount];

            void CarveCell(Vector2Int c)
            {
                map[c.x * 2 + 1, c.y * 2 + 1] = false;
                visited[c.x, c.y] = true;
            }

            CarveCell(start);
            stack.Push(start);


            var neighbors = new List<Vector2Int>(4);

            while (stack.Count > 0)
            {
                var current = stack.Peek();
                neighbors.Clear();

                foreach (var d in kDirs)
                {
                    int nx = current.x + d.x;
                    int ny = current.y + d.y;
                    if ((uint)nx < (uint)labyrinthSettings.XTilesAmount &&
                        (uint)ny < (uint)labyrinthSettings.YTilesAmount && !visited[nx, ny])
                        neighbors.Add(new Vector2Int(nx, ny));
                }

                if (neighbors.Count == 0)
                {
                    stack.Pop();
                    continue;
                }

                var next = neighbors[rng.Next(neighbors.Count)];
                int wallX = current.x + next.x + 1;
                int wallY = current.y + next.y + 1;
                map[wallX, wallY] = false;

                CarveCell(next);
                stack.Push(next);
            }

            CarveExits(map, labyrinthSettings.XTilesAmount, labyrinthSettings.YTilesAmount,
                labyrinthSettings.ExitsAmount, rng);

            return map;
        }

        private static void CarveExits(bool[,] map, int cellsX, int cellsY, int exits, System.Random rng)
        {
            int w = map.GetLength(0);
            int h = map.GetLength(1);

            var candidateBorders = new List<Vector2Int>(2 * (w + h));


            for (int x = 1; x < w - 1; x += 2)
            {
                if (!map[x, 1]) candidateBorders.Add(new Vector2Int(x, 0));
                if (!map[x, h - 2]) candidateBorders.Add(new Vector2Int(x, h - 1));
            }

            for (int y = 1; y < h - 1; y += 2)
            {
                if (!map[1, y]) candidateBorders.Add(new Vector2Int(0, y));
                if (!map[w - 2, y]) candidateBorders.Add(new Vector2Int(w - 1, y));
            }

            if (candidateBorders.Count == 0) return;

            exits = Mathf.Clamp(exits, 1, candidateBorders.Count);

            for (int i = candidateBorders.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (candidateBorders[i], candidateBorders[j]) = (candidateBorders[j], candidateBorders[i]);
            }

            for (int i = 0; i < exits; i++)
            {
                var p = candidateBorders[i];
                map[p.x, p.y] = false;
                listOfExits.Add(new Vector2Int(p.x, p.y));
            }
        }

        public Task<bool[,]> BuildLabyrinthMapAsync()
        {
            var currentLabSettings = DatabaseMediator.Instance.GetLabyrinthSettingsFromDatabase();
            if (currentLabSettings == null)
            {
                DatabaseMediator.Instance.SaveLabyrinthSettingToDatabase(defaultLabSettings);
                currentLabSettings = defaultLabSettings;
            }

            var map = GenerateLabyrinthMap(currentLabSettings);
            int w = map.GetLength(0);
            int h = map.GetLength(1);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (!map[x, y]) continue;

                    Vector3 worldPos = transform.position + new Vector3(x * tilesSize, y * tilesSize);

                    var go = Instantiate(tilePrefab, worldPos, Quaternion.identity,
                        tilesParent ? tilesParent : transform);
                    go.name = $"Wall_{x}_{y}";
                }
            }

            foreach (var c in listOfExits)
            {
                Vector3 worldPos = transform.position + new Vector3(c.x * tilesSize, c.y * tilesSize);
                Instantiate(exitPrefab, worldPos, Quaternion.identity,
                    tilesParent ? tilesParent : transform);
            }

            return Task.FromResult(map);
        }
    }
}