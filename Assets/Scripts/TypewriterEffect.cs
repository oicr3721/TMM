
using System.Collections;
using TMPro;
using UnityEngine;

public class TypewriterEffect : MonoBehaviour
{
    [Header("Text")]
    [SerializeField] private TMP_Text textUI;
    [SerializeField] private float typingSpeed = 0.05f;

    [Header("Typing Sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip typingSound;
    [SerializeField] private float soundVolume = 0.5f;

    private bool skipRequested;

    public bool IsTyping { get; private set; }

    public IEnumerator TypeText(string message)
    {
        IsTyping = true;
        skipRequested = false;

        textUI.text = message;
        textUI.maxVisibleCharacters = 0;
        textUI.ForceMeshUpdate();

        int totalCharacters = textUI.textInfo.characterCount;

        for (int i = 0; i < totalCharacters; i++)
        {
            if (skipRequested)
                break;

            textUI.maxVisibleCharacters = i + 1;

            // 공백에는 타자음을 재생하지 않음
            if (!char.IsWhiteSpace(message[i]))
            {
                if (audioSource != null && typingSound != null)
                {
                    audioSource.PlayOneShot(typingSound, soundVolume);
                }
            }

            yield return new WaitForSeconds(typingSpeed);
        }

        IsTyping = false;
    }

    public void CompleteText()
    {
        skipRequested = true;
        textUI.maxVisibleCharacters = textUI.textInfo.characterCount;
        IsTyping = false;
    }
}
