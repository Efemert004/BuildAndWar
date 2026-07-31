using UnityEngine;

public class PathNode
{
    public Vector2Int Cell;
    public float GCost;
    public float HCost;
    public PathNode Parent;

    public float FCost => GCost + HCost;
}
