using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using UnityEngine;

public enum SFXType
{
    Coin,
    Driver,
    Button,
    Syrup,
    Dispenser,
    Shake,
    Um,
    Right
}

[RequireComponent(typeof(AudioSource))]
public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance;
    private AudioSource oneShotSource;
    public AudioClip[] sfxClips;

    private readonly Dictionary<SFXType, AudioSource> activeLoopSources = new Dictionary<SFXType, AudioSource>();

    private void Awake()
    {
        Instance = this;
        oneShotSource = GetComponent<AudioSource>();
    }

    public void PlaySFX(SFXType type, bool loop = false)
    {
        if (oneShotSource == null)
        {
            oneShotSource = GetComponent<AudioSource>();
            if (oneShotSource == null) return;
        }

        int index = (int)type;
        if( 0 <= index && index < sfxClips.Length && sfxClips[index] != null )
        {
            return;
        }
        AudioClip clip = sfxClips[index];

        if (!loop)
        {
            oneShotSource.PlayOneShot(clip);
            return;
        }

        if (activeLoopSources.TryGetValue(type, out AudioSource existingSource) && existingSource != null)
        {
            if (!existingSource.isPlaying)
            {
                existingSource.clip = clip;
                existingSource.loop = true;
                existingSource.Play();
            }
            return;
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
        if (activeLoopSources.TryGetValue(type, out AudioSource loopSource) && loopSource != null)
        {
            loopSource.Stop();
            Destroy(loopSource);
            activeLoopSources.Remove(type);
        }
    }
    public void StopAllSFX()
    {
        if (oneShotSource != null)
        {
            oneShotSource.Stop();
        }

        foreach (var pair in activeLoopSources)
        {
            if (pair.Value != null)
            {
                pair.Value.Stop();
                Destroy(pair.Value);
            }
        }
        activeLoopSources.Clear();
    }
}
