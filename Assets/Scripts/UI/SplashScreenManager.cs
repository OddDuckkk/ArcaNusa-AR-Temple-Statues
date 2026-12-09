
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SplashScreenManager : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float splashDuration = 3f;
    [SerializeField] private string nextSceneName = "StatueSelection";

    private void Start()
    {
        StartCoroutine(LoadNextScene());
    }

    private IEnumerator LoadNextScene()
    {
        yield return new WaitForSeconds(splashDuration);

        SceneManager.LoadScene(nextSceneName);
    }
}
