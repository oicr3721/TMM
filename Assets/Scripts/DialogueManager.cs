
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[System.Serializable]
public struct DialogueLine
{
    [TextArea]
    public string text;

    public Sprite sprite;
}

public class DialogueManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TypewriterEffect typewriter;
    [SerializeField] private Image image;

    [Header("Dialogue")]
    [SerializeField] private List<DialogueLine> dialogueLines = new();

    [Header("Settings")]
    [SerializeField] private float lineDelay = 1.5f;
    [SerializeField] private float finishDelay = 1f;
    [SerializeField] private string nextSceneName = "Game";

    private bool clickRequested;

    private void Update()
    {
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            clickRequested = true;

            if (SFXManager.Instance != null)
                SFXManager.Instance.PlaySFX(SFXType.Button);
        }
    }

    private bool ConsumeClick()
    {
        if (!clickRequested)
            return false;

        clickRequested = false;
        return true;
    }

    private void Start()
    {
        StartCoroutine(PlayDialogue());
    }

    private IEnumerator PlayDialogue()
    {
        for (int i = 0; i < dialogueLines.Count; i++)
        {
            ConsumeClick();

            DialogueLine line = dialogueLines[i];

            // 지정된 Sprite가 있을 때만 이미지 변경
            if (line.sprite != null && image != null)
                image.sprite = line.sprite;

            // 대사 출력
            yield return StartCoroutine(PlayLine(line.text));

            // 마지막 대사라면 종료
            if (i == dialogueLines.Count - 1)
                break;

            // 다음 대사까지 대기
            float timer = 0f;

            while (timer < lineDelay)
            {
                if (ConsumeClick())
                    break;

                timer += Time.deltaTime;
                yield return null;
            }
        }

        yield return new WaitForSeconds(finishDelay);

        if (!string.IsNullOrEmpty(nextSceneName))
            FadeManager.Instance.LoadSceneWithFade(nextSceneName);

        Debug.Log("Dialogue Finished");
    }

    private IEnumerator PlayLine(string message)
    {
        Coroutine typingCoroutine =
            StartCoroutine(typewriter.TypeText(message));

        while (typewriter.IsTyping)
        {
            if (ConsumeClick())
            {
                typewriter.CompleteText();
                break;
            }

            yield return null;
        }

        yield return typingCoroutine;
    }
}
