using UnityEngine;
using UnityEngine.UI;

public class GameExitController : MonoBehaviour
{
    public Button exitButton;

    private void Start()
    {
        if (exitButton != null)
        {
            exitButton.onClick.AddListener(QuitGame);
        }
    }

    public void QuitGame()
    {
        Debug.Log("Exiting Game...");
        
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
