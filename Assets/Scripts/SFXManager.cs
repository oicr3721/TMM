using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public enum SFXType
{
    Button,
    Driver,
    Syrup,
    Dispenser,
    Shake,
    Um,
    Right,

    Drink
}

[NoAutoStaticsCleanup]
[RequireComponent(typeof(AudioSource))]
public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance { get; private set; }

    [SerializeField] private AudioClip[] sfxClips;

    private AudioSource oneShotSource;

    private readonly Dictionary<SFXType, AudioSource> activeLoopSources = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        oneShotSource = GetComponent<AudioSource>();
    }

    public void PlaySFX(SFXType type, bool loop = false)
    {
        int index = (int)type;

        if (index < 0 || index >= sfxClips.Length || sfxClips[index] == null)
            return;

        AudioClip clip = sfxClips[index];

        if (!loop)
        {
            oneShotSource.PlayOneShot(clip);
            return;
        }

        if (activeLoopSources.TryGetValue(type, out AudioSource existingSource))
        {
            if (existingSource != null)
            {
                if (!existingSource.isPlaying)
                    existingSource.Play();

                return;
            }

            activeLoopSources.Remove(type);
        }

        AudioSource loopSource = gameObject.AddComponent<AudioSource>();

        loopSource.clip = clip;
        loopSource.loop = true;
        loopSource.playOnAwake = false;
        loopSource.Play();

        activeLoopSources[type] = loopSource;
    }

    public void StopSFX(SFXType type)
    {
        if (!activeLoopSources.TryGetValue(type, out AudioSource loopSource))
            return;

        if (loopSource != null)
            Destroy(loopSource);

        activeLoopSources.Remove(type);
    }

    public void StopAllSFX()
    {
        oneShotSource.Stop();

        foreach (var pair in activeLoopSources)
        {
            if (pair.Value != null)
                Destroy(pair.Value);
        }

        activeLoopSources.Clear();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
