using UnityEngine;
using UnityEngine.InputSystem;

public enum gameState
{
   AnaMenu,
   Oyun,
   Duraklama

}

public class gamemanager : MonoBehaviour
{
    public gameState currentState = gameState.AnaMenu;

    public GameObject anaMenuPanel;
    public GameObject oyunPanel;
    public GameObject parcaMenuPanel;
    public GameObject duraklamaPanel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       OpenAnaMenu();
    }
    
    public void OpenAnaMenu()
    {
        currentState = gameState.AnaMenu;
        anaMenuPanel.SetActive(true);
        oyunPanel.SetActive(false);
        parcaMenuPanel.SetActive(false);
        duraklamaPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void StartGame()
    {
        currentState = gameState.Oyun;
        anaMenuPanel.SetActive(false);
        oyunPanel.SetActive(true);
        duraklamaPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void Duraklama()
    {
       
        currentState = gameState.Duraklama;
        duraklamaPanel.SetActive(true);
        Time.timeScale = 0f;
        
        
    }

    public void OpenParcaMenu()
    {
        parcaMenuPanel.SetActive(!parcaMenuPanel.activeSelf);
    }

    public void DevamEt()
    {
        currentState = gameState.Duraklama;
        duraklamaPanel.SetActive(false);
        Time.timeScale = 1f;
    }
    
    void Update()
{
    if (Keyboard.current != null && Keyboard.current.kKey.wasPressedThisFrame)
    {
        if (currentState == gameState.Oyun)
            Duraklama();
        else if (currentState == gameState.Duraklama)
            DevamEt();
    }

    if (Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame)
        {
            if (currentState == gameState.AnaMenu)
                StartGame();
        }

    
    if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
        {
            if (currentState == gameState.Oyun)
                OpenParcaMenu();
        }
}
}
