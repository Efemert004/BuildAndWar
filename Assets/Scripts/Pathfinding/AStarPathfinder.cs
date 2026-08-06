using System.Collections.Generic;
using UnityEngine;

public static class AStarPathfinder
{
    private const float StraightCost = 1f;
    private const float DiagonalCost = 1.41421356f;

    private static readonly Vector2Int[] Directions =
    {
        new Vector2Int(1, 0),
        new Vector2Int(-1, 0),
        new Vector2Int(0, 1),
        new Vector2Int(0, -1),
        new Vector2Int(1, 1),
        new Vector2Int(1, -1),
        new Vector2Int(-1, 1),
        new Vector2Int(-1, -1)
    };

    public static List<Vector2Int> FindPath(GridManager grid, Vector2Int start, Vector2Int goal, int clearance = 0)
    {
        if (!grid.IsInBounds(start) || !grid.IsInBounds(goal))
        {
            return null;
        }

        var openSet = new List<PathNode>();
        var allNodes = new Dictionary<Vector2Int, PathNode>();
        var closedSet = new HashSet<Vector2Int>();

        var startNode = new PathNode { Cell = start, GCost = 0f, HCost = Heuristic(start, goal) };
        openSet.Add(startNode);
        allNodes[start] = startNode;

        while (openSet.Count > 0)
        {
            PathNode current = GetLowestFCost(openSet);

            if (current.Cell == goal)
            {
                return ReconstructPath(current);
            }

            openSet.Remove(current);
            closedSet.Add(current.Cell);

            foreach (Vector2Int dir in Directions)
            {
                Vector2Int neighborCell = current.Cell + dir;

                if (closedSet.Contains(neighborCell) || !IsWalkable(grid, neighborCell, clearance))
                {
                    continue;
                }

                bool isDiagonal = dir.x != 0 && dir.y != 0;

                if (isDiagonal)
                {
                    bool cornerA = !IsWalkable(grid, current.Cell + new Vector2Int(dir.x, 0), clearance);
                    bool cornerB = !IsWalkable(grid, current.Cell + new Vector2Int(0, dir.y), clearance);

                    if (cornerA || cornerB)
                    {
                        continue;
                    }
                }

                float tentativeG = current.GCost + (isDiagonal ? DiagonalCost : StraightCost);

                if (!allNodes.TryGetValue(neighborCell, out PathNode neighborNode))
                {
                    neighborNode = new PathNode { Cell = neighborCell, GCost = float.MaxValue, HCost = Heuristic(neighborCell, goal) };
                    allNodes[neighborCell] = neighborNode;
                }

                if (tentativeG < neighborNode.GCost)
                {
                    neighborNode.GCost = tentativeG;
                    neighborNode.Parent = current;

                    if (!openSet.Contains(neighborNode))
                    {
                        openSet.Add(neighborNode);
                    }
                }
            }
        }

        return null;
    }

    public static bool IsPathClear(GridManager grid, List<Vector2Int> path, int fromIndex, int clearance)
    {
        for (int i = fromIndex; i < path.Count; i++)
        {
            if (!IsWalkable(grid, path[i], clearance))
            {
                return false;
            }
        }

        return true;
    }

    private static bool IsWalkable(GridManager grid, Vector2Int cell, int clearance)
    {
        if (!grid.IsInBounds(cell))
        {
            return false;
        }

        for (int dx = -clearance; dx <= clearance; dx++)
        {
            for (int dy = -clearance; dy <= clearance; dy++)
            {
                Vector2Int neighbor = cell + new Vector2Int(dx, dy);

                if (grid.IsInBounds(neighbor) && grid.Occupancy.IsCellOccupied(neighbor))
                {
                    return false;
                }
            }
        }

        return true;
    }

    private static float Heuristic(Vector2Int a, Vector2Int b)
    {
        return Vector2Int.Distance(a, b);
    }

    private static PathNode GetLowestFCost(List<PathNode> nodes)
    {
        PathNode best = nodes[0];

        for (int i = 1; i < nodes.Count; i++)
        {
            if (nodes[i].FCost < best.FCost)
            {
                best = nodes[i];
            }
        }

        return best;
    }

    private static List<Vector2Int> ReconstructPath(PathNode node)
    {
        var path = new List<Vector2Int>();

        while (node != null)
        {
            path.Add(node.Cell);
            node = node.Parent;
        }

        path.Reverse();

        return path;
    }
}
