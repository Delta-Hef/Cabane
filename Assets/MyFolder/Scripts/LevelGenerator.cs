using UnityEngine;

public class LevelGenerator : MonoBehaviour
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
    public float hup;


    void Start()
    {
        CalculateSpacings();
        GenerateLevel();
        PlaceHuts();
    }

    void CalculateSpacings()
    {
        // On mesure la taille réelle du mesh du prefab pour un emboîtement automatique
        Renderer tileRenderer = tilePrefab.GetComponentInChildren<Renderer>();
        if (tileRenderer != null)
        {
            float sizeX = tileRenderer.bounds.size.x;
            float sizeZ = tileRenderer.bounds.size.z;

            // Formule mathématique pour hexagones "Pointy Top"
            xSpacing = sizeX;
            zSpacing = sizeZ * 0.75f;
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
                GameObject tileGO = Instantiate(tilePrefab, CalculateHexPosition(x, y), Quaternion.identity, transform);
                tileGO.name = $"Tile_{x}_{y}";

                // 1. Déterminer le type
                TileType assignedType = GetRandomTileType();

                // 2. Assigner au script Tile
                Tile tileScript = tileGO.GetComponent<Tile>();
                if (tileScript != null)
                {
                    tileScript.type = assignedType;
                }

                // 3. Appliquer le bon matériau selon le type
                Renderer rend = tileGO.GetComponent<Renderer>();
                if (rend != null)
                {
                    rend.material = GetMaterial(assignedType);
                }
            }
        }
    }

    Vector3 CalculateHexPosition(int x, int y)
    {
        float xPos = x * xSpacing;
        // Décalage horizontal pour une ligne sur deux
        if (y % 2 == 1) xPos += xSpacing / 2f;

        float zPos = y * zSpacing;
        return new Vector3(xPos, -0.01f, zPos);
    }

    void PlaceHuts()
    {

        for (int i = 0; i < 2; i++)
        {
            Vector3 pos = CalculateHexPosition(Random.Range(0, width), Random.Range(0, height));
            // On lève un peu la hutte (0.2f) pour éviter qu'elle ne traverse le sol
            GameObject hut = Instantiate(hutPrefab, pos + Vector3.up * hup, Quaternion.identity);

            Hut hScript = hut.GetComponent<Hut>();
            if (hScript != null)
            {
                hScript.cubes = (i == 0) ? 3 : 0;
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