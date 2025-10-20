using System.Collections.Generic;
using UnityEngine;

namespace Labyrinth.Utils
{
    public static class MazeUtils
    {
        public static bool TryGetFarthestFloorFromExits(bool[,] map, out Vector2Int farthestCell)
        {
            farthestCell = default;
            if (map == null) return false;

            int w = map.GetLength(0);
            int h = map.GetLength(1);
            if (w == 0 || h == 0) return false;
            
            var dist = new int[w, h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                dist[x, y] = -1;

            var q = new Queue<Vector2Int>(w * h / 8 + 8);
            
            for (int x = 0; x < w; x++)
            {
                if (!map[x, 0] && dist[x, 0] == -1)
                {
                    dist[x, 0] = 0;
                    q.Enqueue(new Vector2Int(x, 0));
                }

                if (!map[x, h - 1] && dist[x, h - 1] == -1)
                {
                    dist[x, h - 1] = 0;
                    q.Enqueue(new Vector2Int(x, h - 1));
                }
            }
            
            for (int y = 1; y < h - 1; y++)
            {
                if (!map[0, y] && dist[0, y] == -1)
                {
                    dist[0, y] = 0;
                    q.Enqueue(new Vector2Int(0, y));
                }

                if (!map[w - 1, y] && dist[w - 1, y] == -1)
                {
                    dist[w - 1, y] = 0;
                    q.Enqueue(new Vector2Int(w - 1, y));
                }
            }

            if (q.Count == 0) return false; 
            
            static bool InBounds(int x, int y, int w, int h) => (uint)x < (uint)w && (uint)y < (uint)h;

            Vector2Int best = q.Peek();
            int bestD = 0;
            
            while (q.Count > 0)
            {
                var cur = q.Dequeue();
                int cd = dist[cur.x, cur.y];
                
                if (cd > bestD)
                {
                    bestD = cd;
                    best = cur;
                }
                
                int nx = cur.x + 1;
                int ny = cur.y;
                if (InBounds(nx, ny, w, h) && !map[nx, ny] && dist[nx, ny] == -1)
                {
                    dist[nx, ny] = cd + 1;
                    q.Enqueue(new Vector2Int(nx, ny));
                }

                nx = cur.x - 1;
                ny = cur.y;
                if (InBounds(nx, ny, w, h) && !map[nx, ny] && dist[nx, ny] == -1)
                {
                    dist[nx, ny] = cd + 1;
                    q.Enqueue(new Vector2Int(nx, ny));
                }

                nx = cur.x;
                ny = cur.y + 1;
                if (InBounds(nx, ny, w, h) && !map[nx, ny] && dist[nx, ny] == -1)
                {
                    dist[nx, ny] = cd + 1;
                    q.Enqueue(new Vector2Int(nx, ny));
                }

                nx = cur.x;
                ny = cur.y - 1;
                if (InBounds(nx, ny, w, h) && !map[nx, ny] && dist[nx, ny] == -1)
                {
                    dist[nx, ny] = cd + 1;
                    q.Enqueue(new Vector2Int(nx, ny));
                }
            }

            farthestCell = best;
            return bestD >= 0;
        }

        public static bool TryGetCenterFloor(bool[,] map, out Vector2Int centerFloor)
        {
            centerFloor = default;
            if (map == null) return false;

            int w = map.GetLength(0);
            int h = map.GetLength(1);
            if (w == 0 || h == 0) return false;
            
            int cx = (w - 1) >> 1; 
            int cy = (h - 1) >> 1; 
            
            if ((cx & 1) == 0 && cx + 1 < w) cx += 1;
            if ((cy & 1) == 0 && cy + 1 < h) cy += 1;
            
            if (!map[cx, cy])
            {
                centerFloor = new Vector2Int(cx, cy);
                return true;
            }
            
            int maxR = Mathf.Max(w, h);
            for (int r = 1; r <= maxR; r++)
            {
                
                for (int dx = -r; dx <= r; dx++)
                {
                    int absDx = dx < 0 ? -dx : dx;
                    int dy = r - absDx;
                    
                    int x1 = cx + dx;
                    int y1 = cy + dy;
                    if ((uint)x1 < (uint)w && (uint)y1 < (uint)h && !map[x1, y1])
                    {
                        centerFloor = new Vector2Int(x1, y1);
                        return true;
                    }
                    
                    if (dy != 0)
                    {
                        int x2 = cx + dx;
                        int y2 = cy - dy;
                        if ((uint)x2 < (uint)w && (uint)y2 < (uint)h && !map[x2, y2])
                        {
                            centerFloor = new Vector2Int(x2, y2);
                            return true;
                        }
                    }
                }
            }

            return false;
        }
    }
}