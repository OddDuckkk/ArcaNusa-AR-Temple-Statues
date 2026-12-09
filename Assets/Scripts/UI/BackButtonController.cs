
using UnityEngine;
using UnityEngine.SceneManagement;

public class BackButtonController : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private string targetScene = "StatueSelection";

    public void GoBack()
    {
        SceneManager.LoadScene(targetScene);
    }
}
