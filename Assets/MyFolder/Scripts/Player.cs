using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;


public class Player : MonoBehaviour
{

    public float BaseSpeed = 10f;
    Vector3 targetPosition;
    bool hasTarget = false;
    Vector3 Velocity;

    public int carriedCubes = 0;

    public Hut currentHut;

    public GameObject cubePrefab;
    public Transform cubeHolder;
    List<GameObject> visualCubes = new List<GameObject>();

    private List<Tile> currentPath = null;
    private int currentPathIndex = 0;






    //public Tile tile;

    public static Player Instance;

    void Awake()
    {
        Instance = this;

        Rigidbody rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;
    }


    void Update()
    {
        //Move();
        HandleClick();
        MoveAlongPath();
    }

    Tile GetCurrentTile()
    {
        Vector3 checkPos = transform.position + Vector3.down * 0.5f;
        Collider[] hits = Physics.OverlapSphere(checkPos, 0.3f);
        foreach (var col in hits)
        {
            Tile t = col.GetComponent<Tile>();
            if (t != null)
                return t;
        }
        return null;
    }

    public void RefreshCubes()
    {
        // Supprime anciens
        foreach (var c in visualCubes)
            Destroy(c);

        visualCubes.Clear();

        for (int i = 0; i < carriedCubes; i++)
        {
            GameObject c = Instantiate(cubePrefab, cubeHolder);
            float angle = i * Mathf.PI * 2f / carriedCubes;
            c.transform.localPosition = new Vector3(Mathf.Cos(angle), 0.5f, Mathf.Sin(angle));
            visualCubes.Add(c);
        }
    }

    void LateUpdate()
    {
        // Rotation continue des cubes autour du joueur
        for (int i = 0; i < visualCubes.Count; i++)
        {
            float angle = Time.time * 2f + i * Mathf.PI * 2f / visualCubes.Count;
            visualCubes[i].transform.localPosition = new Vector3(Mathf.Cos(angle), 0.5f, Mathf.Sin(angle));
        }
    }

    void HandleClick()
    {
        if (Input.GetMouseButtonDown(0))
        {

            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Hut hut = hit.collider.GetComponent<Hut>();
                if (hut != null)
                {
                    // Optionnel : vérifier distance si nécessaire
                    float distance = Vector3.Distance(transform.position, hut.transform.position);
                    if (distance < 3f) // 2 units = distance de clic pour interaction
                    {
                        currentHut = hut; // on met à jour le currentHut
                        UIManager.Instance.OpenHut(hut);
                        return;
                    }
                }


                //Tile tile = hit.collider.GetComponent<Tile>();

                Tile targetTile = hit.collider.GetComponent<Tile>();
                Tile startTile = GetCurrentTile();
                if (targetTile!= null && startTile!=null)
                {
                    //targetPosition = hit.point;
                    //hasTarget = true;

                    //Tile targetTile = hit.collider.GetComponent<Tile>();

                    currentPath = Pathfinder.FindPath(startTile, targetTile);
                    currentPathIndex = 0;

                }
            }
     
        }
        
    }



    void Move()
    {
        if (!hasTarget) return;

        Vector3 direction = (targetPosition - transform.position);
        direction.y = 0;

        if (direction.magnitude < 0.1f)
        {
            hasTarget = false;
            Velocity = Vector3.zero;
            return;
        }

        float speed = BaseSpeed;

        Vector3 groundCheckPos = transform.position + Vector3.down * 0.6f;
        Collider[] hits = Physics.OverlapSphere(groundCheckPos, 0.3f);

        Tile currentTile = null;
        foreach (var col in hits)
        {
            Tile t = col.GetComponent<Tile>();
            if (t != null)
            {
                currentTile = t;
                break;
            }
        }

        if (currentTile != null)
        {
            Debug.Log("PLAYER SUR : " + currentTile.type);

            switch (currentTile.type)
            {
                case TileType.Forest: speed *= 0.75f; break;
                case TileType.Sand: speed *= 0.6f; break;
                case TileType.Ice: break; // inertie plus bas
            }

            if (currentTile.type == TileType.Mountain)
            {
                Vector3 tileCenter = currentTile.transform.position;
                Vector3 toCenter = (tileCenter - transform.position).normalized;
                float dot = Vector3.Dot(direction.normalized, toCenter);

                if (dot > 0)
                {
                    speed *= 0.7f; // montée
                    Debug.Log("MOUNTAIN montée lente");
                }
                else
                {
                    speed *= 1.2f; // descente
                    Debug.Log("MOUNTAIN descente rapide");
                }
            }
        }

        Vector3 desired = direction.normalized * speed;

        // ===== BLOQUER L'EAU DEVANT =====
        Vector3 nextPos = transform.position + desired * Time.deltaTime;
        Vector3 futureCheck = nextPos + Vector3.down * 0.6f;
        Collider[] futureHits = Physics.OverlapSphere(futureCheck, 0.3f);

        foreach (var col in futureHits)
        {
            Tile t = col.GetComponent<Tile>();
            if (t != null && t.type == TileType.Water)
            {
                Debug.Log("EAU DEVANT MOUVEMENT BLOQUÉ");
                Velocity = Vector3.zero;
                return;
            }
        }

        // ===== GLACE =====
        if (currentTile != null && currentTile.type == TileType.Ice)
        {
            Velocity = Vector3.Lerp(Velocity, desired, 0.015f);
        }
        else
        {
            Velocity = desired;
        }

        transform.position += Velocity * Time.deltaTime;
    }

    void MoveAlongPath()
    {
        if (currentPath == null || currentPathIndex >= currentPath.Count)
            return; 

        Tile nextTile = currentPath[currentPathIndex];
        Vector3 targetPos = nextTile.transform.position + Vector3.up * 0.5f;

        Vector3 direction = (targetPos - transform.position);
        direction.y = 0;

        if (direction.magnitude < 0.1f)
        {
            currentPathIndex++; 
            return;
        }

        float speed = BaseSpeed;

      
        switch (nextTile.type)
        {
            case TileType.Forest: speed *= 0.75f; break;
            case TileType.Sand: speed *= 0.6f; break;
            case TileType.Mountain:
                Vector3 toCenter = (nextTile.transform.position - transform.position).normalized;
                float dot = Vector3.Dot(direction.normalized, toCenter);
                speed *= dot > 0 ? 0.7f : 1.2f; // montée lente / descente rapide
                break;
            case TileType.Water: return; // bloque
            case TileType.Ice: speed *= 1.05f; break; // inertie légère
        }

        
        Vector3 desired = direction.normalized * speed;

        // Glace
        if (nextTile.type == TileType.Ice)
            Velocity = Vector3.Lerp(Velocity, desired, 0.05f);
        else
            Velocity = desired;

        transform.position += Velocity * Time.deltaTime;
    }




    void OnTriggerEnter(Collider other)
    {
        Hut hut = other.GetComponent<Hut>();
        if (hut != null)
        {
            currentHut = hut;
        }
    }

    void OnTriggerExit(Collider other)
    {
        Hut hut = other.GetComponent<Hut>();
        if (hut != null && hut == currentHut)
        {
            currentHut = null;
        }
    }

}
