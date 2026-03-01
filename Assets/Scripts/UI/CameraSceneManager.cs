using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class CameraSceneManager : MonoBehaviour
{
    [System.Serializable]
    public struct SceneMapping
    {
        public Button button;
        public string sceneName;
    }

    public List<SceneMapping> sceneMappings;

    void Start()
    {
        foreach (var mapping in sceneMappings)
        {
            if (mapping.button != null)
            {
                mapping.button.onClick.AddListener(() => LoadNewScene(mapping.sceneName));
            }
        }
    }

    void LoadNewScene(string name)
    {
        SceneManager.LoadScene(name);
    }
}