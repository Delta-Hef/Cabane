using System.Collections.Generic;
using UnityEngine;

public static class Pathfinder
{
    public static List<Tile> FindPath(Tile start, Tile goal)
    {
        var open = new List<Tile>();
        var cameFrom = new Dictionary<Tile, Tile>();
        var gScore = new Dictionary<Tile, float>();

        open.Add(start);
        gScore[start] = 0;

        while (open.Count > 0)
        {
            open.Sort((a, b) => gScore[a].CompareTo(gScore[b]));
            Tile current = open[0];

            if (current == goal)
                return Reconstruct(cameFrom, current);

            open.Remove(current);

            foreach (Tile n in current.GetNeighbours())
            {
                float cost = gScore[current] + n.GetCost();
                if (cost >= Mathf.Infinity) continue;

                if (!gScore.ContainsKey(n) || cost < gScore[n])
                {
                    cameFrom[n] = current;
                    gScore[n] = cost;
                    if (!open.Contains(n))
                        open.Add(n);
                }
            }
        }

        return null;
    }

    static List<Tile> Reconstruct(Dictionary<Tile, Tile> cameFrom, Tile current)
    {
        List<Tile> path = new List<Tile>();
        path.Add(current);
        while (cameFrom.ContainsKey(current))
        {
            current = cameFrom[current];
            path.Add(current);
        }
        path.Reverse();
        return path;
    }
}
