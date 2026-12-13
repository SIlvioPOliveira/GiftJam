using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuActions : MonoBehaviour
{
    [SerializeField] private string gameScene = "SampleScene";

    public void PlayGame()
    {
        if (Application.CanStreamedLevelBeLoaded(gameScene))
            SceneManager.LoadScene(gameScene);
        else
            Debug.LogError($"A cena '{gameScene}' não está nas cenas da build.");
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
