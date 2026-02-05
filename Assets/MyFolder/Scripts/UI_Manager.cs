using UnityEngine;
using UnityEngine.UI; // important pour Button

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public GameObject hutPanel;
    public Button takeButton;
    public Button dropButton;
    public Button closeButton;

    Hut currentHut;

    void Awake()
    {
        Instance = this;

        // Attacher directement les fonctions aux boutons
        if (takeButton != null)
            takeButton.onClick.AddListener(Take);

        if (dropButton != null)
            dropButton.onClick.AddListener(Drop);
        if (closeButton != null)
            closeButton.onClick.AddListener(Close);
    }

    public void OpenHut(Hut hut)
    {
        currentHut = hut;
        hutPanel.SetActive(true);

        takeButton.gameObject.SetActive(hut.cubes > 0);
        dropButton.gameObject.SetActive(Player.Instance.carriedCubes > 0);

        Renderer rend = hut.GetComponent<Renderer>();
        if (rend != null)
        {
            if (hut.cubes == 0)
                rend.material.color = Color.white; // vide → blanc
            else
                rend.material.color = Color.red;
        }

    }

    public void Close()
    {
        hutPanel.SetActive(false);
    }

    public void Take()
    {
        if (currentHut.cubes > 0)
        {
            currentHut.cubes--;
            Player.Instance.carriedCubes++;
            OpenHut(currentHut);
        }
    }

    public void Drop()
    {
        if (Player.Instance.carriedCubes > 0)
        {
            Player.Instance.carriedCubes--;
            currentHut.cubes++;
            OpenHut(currentHut);
        }
    }
}
