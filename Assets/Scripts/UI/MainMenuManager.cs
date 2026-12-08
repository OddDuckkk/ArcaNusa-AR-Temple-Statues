
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    // =====================================================
    // Scene Navigation
    // =====================================================

    public void StartApp()
    {
        Debug.Log("Loading StatueSelection in Single mode.");

        SceneManager.LoadScene(
            "StatueSelection",
            LoadSceneMode.Single
        );
    }

    public void ExitApp()
    {
        Debug.Log("Exiting application...");

        Application.Quit();
    }
}
