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



    //public Tile tile;

    public static Player Instance;

    void Awake()
    {
        Instance = this;

        Rigidbody rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;
    }


    // Update is called once per frame
    void Update()
    {
        Move();
        HandleClick();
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
                // 1️⃣ Vérifier hut d'abord
                Hut hut = hit.collider.GetComponent<Hut>();
                if (hut != null)
                {
                    // Optionnel : vérifier distance si nécessaire
                    float distance = Vector3.Distance(transform.position, hut.transform.position);
                    if (distance < 2f) // 2 units = distance de clic pour interaction
                    {
                        currentHut = hut; // on met à jour le currentHut
                        UIManager.Instance.OpenHut(hut);
                        return;
                    }
                }

                // 2️⃣ Sinon, vérifier tile
                Tile tile = hit.collider.GetComponent<Tile>();
                if (tile != null)
                {
                    targetPosition = hit.point;
                    hasTarget = true;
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

        // ===== TILE SOUS LE JOUEUR =====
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

            // 🏔 Mountain directionnelle
            if (currentTile.type == TileType.Mountain)
            {
                Vector3 tileCenter = currentTile.transform.position;
                Vector3 toCenter = (tileCenter - transform.position).normalized;
                float dot = Vector3.Dot(direction.normalized, toCenter);

                if (dot > 0)
                {
                    speed *= 0.7f; // montée
                    Debug.Log("MOUNTAIN → montée lente");
                }
                else
                {
                    speed *= 1.2f; // descente
                    Debug.Log("MOUNTAIN → descente rapide");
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
                Debug.Log("EAU DEVANT → MOUVEMENT BLOQUÉ");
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
