using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MusicManager : MonoBehaviour
{
    private static MusicManager instance;
    private AudioSource audioSource;

    [System.Serializable]
    public class SceneMusic
    {
        public string sceneName;
        public AudioClip musicClip;
    }

    public SceneMusic[] sceneMusicList;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.loop = true;

        SceneManager.sceneLoaded += OnSceneLoaded;
        
        PlayMusicForScene(SceneManager.GetActiveScene().name);
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForScene(scene.name);
    }

    void PlayMusicForScene(string sceneName)
    {
        AudioClip targetClip = GetClipForScene(sceneName);

        if (targetClip == null)
        {
            Debug.LogWarning($"No hay música asignada para la escena: {sceneName}");
            return;
        }
        if (audioSource.clip == targetClip && audioSource.isPlaying)
        {
            return;
        }
        audioSource.clip = targetClip;
        audioSource.Play();
    }

    AudioClip GetClipForScene(string sceneName)
    {
        foreach (SceneMusic sm in sceneMusicList)
        {
            if (sm.sceneName.Equals(sceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return sm.musicClip;
            }
        }
        return null;
    }
}