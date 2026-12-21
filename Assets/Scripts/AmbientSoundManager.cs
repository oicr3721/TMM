using System.Collections;
using UnityEngine;

public class AmbientSoundManager : MonoBehaviour
{
    private AudioSource audioSource;
    public AudioClip[] ambientClips;
    public float minDelay = 10f;
    public float maxDelay = 20f;
    private bool playCheck = true;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        if(ambientClips.Length > 0 && ambientClips != null)
        {
            StartCoroutine(RandomAmbientRoutine());
        }
    }

    private IEnumerator RandomAmbientRoutine()
    {
        while(true)
        {
            float delay = Random.Range(minDelay, maxDelay);
            yield return new WaitForSeconds(delay);

            AudioClip clip = ambientClips[Random.Range(0, ambientClips.Length)];
            if(clip != null)
            {
                audioSource.PlayOneShot(clip);
                if(playCheck)
                {
                    yield return new WaitForSeconds(delay);
                }
            }
        }
    }
}
