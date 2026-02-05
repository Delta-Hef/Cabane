using UnityEngine;
using System.Collections.Generic;


public enum TileType

{

    Forest,
    Ice,
    Mountain,
    Grass,
    Sand,
    Water



}

public class Tile : MonoBehaviour

{
    public TileType type;
    public Vector2Int gridPos;


    public List<Tile> GetNeighbours()
    {
        List<Tile> neighbours = new List<Tile>();

        Vector2Int[] offsetsEven = {
        new Vector2Int(1,0), new Vector2Int(-1,0),
        new Vector2Int(0,1), new Vector2Int(0,-1),
        new Vector2Int(-1,1), new Vector2Int(-1,-1)
    };

        Vector2Int[] offsetsOdd = {
        new Vector2Int(1,0), new Vector2Int(-1,0),
        new Vector2Int(0,1), new Vector2Int(0,-1),
        new Vector2Int(1,1), new Vector2Int(1,-1)
    };

        var offsets = (gridPos.y % 2 == 0) ? offsetsEven : offsetsOdd;

        foreach (var o in offsets)
        {
            Vector2Int pos = gridPos + o;
            if (LevelGeneratorForPath.Instance.tiles.ContainsKey(pos))
                neighbours.Add(LevelGeneratorForPath.Instance.tiles[pos]);
        }

        return neighbours;
    }

    public float GetCost()
    {
        switch (type)
        {
            case TileType.Forest: return 1.25f;
            case TileType.Sand: return 1.6f;
            case TileType.Mountain: return 1.4f;
            case TileType.Water: return Mathf.Infinity;
            case TileType.Ice: return 0.9f;
            default: return 1f; // grass
        }
    }



}