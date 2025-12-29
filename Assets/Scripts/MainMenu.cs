using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject aboutPanel;
    public GameObject mainMenu;// Drag your About Panel here in Inspector

    // Loads the main game scene
    public void StartGame()
    {
        // Replace "GameScene" with the exact scene name in Build Settings
        SceneManager.LoadScene("scene_day");
    }

    // Show About Panel
    public void ShowAbout()
    {
        aboutPanel.SetActive(true);
        mainMenu.SetActive(false);  // Enable the panel
    }

    // Hide About Panel (used by Back button inside the panel)
    public void HideAbout()
    {
        aboutPanel.SetActive(false);
        mainMenu.SetActive(true); // Disable the panel
    }

    // Quits the game
    public void ExitGame()
    {
        Debug.Log("Quitting Game...");
        Application.Quit();
    }
}
