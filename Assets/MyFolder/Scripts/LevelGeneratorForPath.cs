using System.Collections.Generic;
using UnityEngine;

public class LevelGeneratorForPath : MonoBehaviour
{
    [Header("Prefabs & Materials")]
    public GameObject tilePrefab;
    public GameObject hutPrefab;

    public Material grassMaterial, forestMaterial, sandMaterial, mountainMaterial, waterMaterial, iceMaterial;

    [Header("Grid Settings")]
    public int width = 10;
    public int height = 10;

    private float xSpacing;
    private float zSpacing;

    [Header("Height of Huts")]
    public float hutHeight = 0.2f;

    public static LevelGeneratorForPath Instance;
    public Dictionary<Vector2Int, Tile> tiles = new Dictionary<Vector2Int, Tile>();

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        CalculateSpacings();
        GenerateLevel();
        PlaceHuts();
    }

    void CalculateSpacings()
    {
        Renderer tileRenderer = tilePrefab.GetComponentInChildren<Renderer>();
        if (tileRenderer != null)
        {
            xSpacing = tileRenderer.bounds.size.x;
            zSpacing = tileRenderer.bounds.size.z * 0.75f;
        }
        else
        {
            xSpacing = 1f;
            zSpacing = 0.75f;
        }
    }

    void GenerateLevel()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 pos = CalculateHexPosition(x, y);
                GameObject tileGO = Instantiate(tilePrefab, pos, Quaternion.identity, transform);
                tileGO.name = $"Tile_{x}_{y}";

                Tile tileScript = tileGO.GetComponent<Tile>();
                if (tileScript != null)
                {
                    TileType type = GetRandomTileType();
                    tileScript.type = type;
                    tileScript.gridPos = new Vector2Int(x, y);

                    // Ajout au dictionnaire
                    tiles[tileScript.gridPos] = tileScript;

                    // Matériau
                    Renderer rend = tileGO.GetComponent<Renderer>();
                    if (rend != null)
                        rend.material = GetMaterial(type);
                }
            }
        }
    }

    Vector3 CalculateHexPosition(int x, int y)
    {
        float xPos = x * xSpacing;
        if (y % 2 == 1) xPos += xSpacing / 2f;
        float zPos = y * zSpacing;
        return new Vector3(xPos, 0, zPos);
    }

    void PlaceHuts()
    {
        for (int i = 0; i < 2; i++)
        {
            int x = Random.Range(0, width);
            int y = Random.Range(0, height);
            Vector3 pos = CalculateHexPosition(x, y);
            GameObject hutGO = Instantiate(hutPrefab, pos + Vector3.up * hutHeight, Quaternion.identity);
            Hut hut = hutGO.GetComponent<Hut>();
            if (hut != null)
            {
                hut.cubes = (i == 0) ? 3 : 0;

                Renderer rend = hutGO.GetComponent<Renderer>();
                if (rend != null && hut.cubes == 0)
                {
                    rend.material.color = Color.white;
                }
            }
        }
    }

    TileType GetRandomTileType()
    {
        int r = Random.Range(0, 100);
        if (r < 40) return TileType.Grass;
        if (r < 60) return TileType.Forest;
        if (r < 75) return TileType.Sand;
        if (r < 85) return TileType.Mountain;
        if (r < 95) return TileType.Water;
        return TileType.Ice;
    }

    Material GetMaterial(TileType type)
    {
        switch (type)
        {
            case TileType.Grass: return grassMaterial;
            case TileType.Forest: return forestMaterial;
            case TileType.Sand: return sandMaterial;
            case TileType.Mountain: return mountainMaterial;
            case TileType.Water: return waterMaterial;
            case TileType.Ice: return iceMaterial;
            default: return grassMaterial;
        }
    }
}
