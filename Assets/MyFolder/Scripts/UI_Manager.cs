using UnityEngine;
using TMPro;
using UnityEngine.UI; 


public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public GameObject hutPanel;
    public Button takeButton;
    public Button dropButton;
    public Button closeButton;
    public TMP_Text legendText;
    public TMP_Text playerCubeText;



    Hut currentHut;

    void Awake()
    {
        Instance = this;

        if (takeButton != null)
            takeButton.onClick.AddListener(Take);

        if (dropButton != null)
            dropButton.onClick.AddListener(Drop);
        if (closeButton != null)
            closeButton.onClick.AddListener(Close);
    }

    void Start()
    {
        //legendText.text = "<color=#FFFFF>■</color> Cabane blanche = vide < color =#FF0000>■</color> Cabane rouge = contient des cubes";
        UpdatePlayerUI();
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
                rend.material.color = Color.white; 
            else
                rend.material.color = Color.red;
        }

        UpdatePlayerUI();

    }

    void UpdatePlayerUI()
    {
        playerCubeText.text = "Cubes : " + Player.Instance.carriedCubes;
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
            UpdatePlayerUI();
            OpenHut(currentHut);
            Player.Instance.RefreshCubes();

        }
    }

    public void Drop()
    {
        if (Player.Instance.carriedCubes > 0)
        {
            Player.Instance.carriedCubes--;
            currentHut.cubes++;
            UpdatePlayerUI();
            OpenHut(currentHut);
            Player.Instance.RefreshCubes();

        }
    }
}
