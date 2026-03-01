using UnityEngine;

public class SceneMusicSetup : MonoBehaviour
{
    [Tooltip("Nhạc nền cho màn chơi này")]
    public AudioClip sceneMusic;

    private void Start()
    {
        if (AudioManager.Instance != null && sceneMusic != null)
        {
            AudioManager.Instance.PlayMusic(sceneMusic);
        }
    }
}
