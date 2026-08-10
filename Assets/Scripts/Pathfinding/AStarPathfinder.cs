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
        return FindPath(grid, start, goal, new Vector2Int(clearance, clearance));
    }

    public static List<Vector2Int> FindPath(GridManager grid, Vector2Int start, Vector2Int goal, Vector2Int clearance)
    {
        if (!grid.IsInBounds(start) || !grid.IsInBounds(goal))
        {
            return null;
        }

        var openSet = new MinHeap();
        var allNodes = new Dictionary<Vector2Int, PathNode>();
        var closedSet = new HashSet<Vector2Int>();

        var startNode = new PathNode { Cell = start, GCost = 0f, HCost = Heuristic(start, goal) };
        openSet.Push(startNode);
        allNodes[start] = startNode;

        while (openSet.Count > 0)
        {
            PathNode current = openSet.Pop();

            // Cheaper cost to this cell was already processed via an earlier heap entry.
            if (closedSet.Contains(current.Cell))
            {
                continue;
            }

            if (current.Cell == goal)
            {
                return ReconstructPath(current);
            }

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
                    openSet.Push(neighborNode);
                }
            }
        }

        return null;
    }

    public static bool IsPathClear(GridManager grid, List<Vector2Int> path, int fromIndex, int clearance)
    {
        return IsPathClear(grid, path, fromIndex, new Vector2Int(clearance, clearance));
    }

    public static bool IsPathClear(GridManager grid, List<Vector2Int> path, int fromIndex, Vector2Int clearance)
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

    public static bool IsWalkable(GridManager grid, Vector2Int cell, int clearance)
    {
        return IsWalkable(grid, cell, new Vector2Int(clearance, clearance));
    }

    public static bool IsWalkable(GridManager grid, Vector2Int cell, Vector2Int clearance)
    {
        if (!grid.IsInBounds(cell))
        {
            return false;
        }

        // The exact cell must be free of anything - a unit can never path directly onto a cell
        // another unit or building already occupies.
        if (grid.Occupancy.IsCellOccupied(cell))
        {
            return false;
        }

        // Expand obstacles by half of the moving body's footprint. Horizontal and vertical values
        // are deliberately separate: a 3x4 soldier needs (1,2), not a square (2,2) ring. The old
        // square ring caused crowd deadlocks; no ring at all allowed kinematic bodies to overlap.
        // The ring only needs to stay clear of buildings (permanent obstacles) - requiring the
        // same wide berth from other units let a small cluster wall each other in with nowhere
        // left to path (see GridOccupancyMap.IsCellOccupiedByBuilding).
        for (int dx = -clearance.x; dx <= clearance.x; dx++)
        {
            for (int dy = -clearance.y; dy <= clearance.y; dy++)
            {
                if (dx == 0 && dy == 0)
                {
                    continue;
                }

                Vector2Int neighbor = cell + new Vector2Int(dx, dy);

                if (grid.IsInBounds(neighbor) && grid.Occupancy.IsCellOccupiedByBuilding(neighbor))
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

    // Binary min-heap keyed by FCost. Nodes may be pushed more than once when a cheaper
    // route to them is found (lazy decrease-key) - stale duplicates are skipped on pop via
    // the closedSet check in FindPath. Keeps push/pop at O(log n) instead of the O(n) scans
    // a plain List-based open set needs, which matters on this project's 100x100 grid: an
    // unreachable-goal search there visits ~10k nodes, and O(n^2) work at that size was
    // slow enough to freeze the game for several seconds.
    private class MinHeap
    {
        private readonly List<PathNode> items = new List<PathNode>();

        public int Count => items.Count;

        public void Push(PathNode node)
        {
            items.Add(node);
            int i = items.Count - 1;

            while (i > 0)
            {
                int parent = (i - 1) / 2;

                if (items[parent].FCost <= items[i].FCost)
                {
                    break;
                }

                (items[parent], items[i]) = (items[i], items[parent]);
                i = parent;
            }
        }

        public PathNode Pop()
        {
            PathNode root = items[0];
            int last = items.Count - 1;
            items[0] = items[last];
            items.RemoveAt(last);

            int i = 0;

            while (true)
            {
                int left = i * 2 + 1;
                int right = i * 2 + 2;
                int smallest = i;

                if (left < items.Count && items[left].FCost < items[smallest].FCost)
                {
                    smallest = left;
                }

                if (right < items.Count && items[right].FCost < items[smallest].FCost)
                {
                    smallest = right;
                }

                if (smallest == i)
                {
                    break;
                }

                (items[i], items[smallest]) = (items[smallest], items[i]);
                i = smallest;
            }

            return root;
        }
    }
}
