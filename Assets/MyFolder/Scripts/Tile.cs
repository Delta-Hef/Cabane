using UnityEngine;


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
}