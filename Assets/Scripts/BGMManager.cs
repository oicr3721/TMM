using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum BGMType
{
    Main,
    Gameplay,
    End
}

[NoAutoStaticsCleanup]
[RequireComponent(typeof(AudioSource))]
public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance { get; private set; }

    [SerializeField] private AudioClip[] bgmClips;

    private AudioSource bgmSource;
    private BGMType? currentBGM;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        bgmSource = GetComponent<AudioSource>();
        bgmSource.loop = true;
        bgmSource.playOnAwake = false;
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        switch (scene.name)
        {
            case "Title":
            case "Prologue":
                PlayBGM(BGMType.Main);
                break;

            case "Game":
                PlayBGM(BGMType.Gameplay);
                break;
        }
    }

    public void PlayBGM(BGMType type, bool forceRestart = false)
    {
        int index = (int)type;

        if (index < 0 || index >= bgmClips.Length || bgmClips[index] == null)
            return;

        if (!forceRestart && currentBGM == type && bgmSource.clip == bgmClips[index] && bgmSource.isPlaying)
            return;

        currentBGM = type;
        bgmSource.clip = bgmClips[index];
        bgmSource.Play();
    }
}
