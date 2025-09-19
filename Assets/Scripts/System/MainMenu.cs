using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        // Load Scene1
        SceneManager.LoadScene("level1");
    }

    public void QuitGame()
    {
        Debug.Log("Quit game"); 
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
