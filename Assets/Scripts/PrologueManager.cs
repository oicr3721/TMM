
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PrologueManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TypewriterEffect typewriter;
    [SerializeField] private Image image;

    [Header("Dialogue")]
    [SerializeField] [TextArea] private List<string> textLines = new();

    [Header("Sprite")]
    [SerializeField] private Sprite end_sprite;


    [SerializeField] private float lineDelay = 1.5f;

    private bool clickRequested;

    private void Update()
    {
        // 마우스 클릭 입력은 여기서만 감지
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            clickRequested = true;
            if (SFXManager.Instance != null)
                SFXManager.Instance?.PlaySFX(SFXType.Button);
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
        for (int i = 0; i < textLines.Count; i++)
        {
            // 이전 클릭이 남아 있다면 제거
            ConsumeClick();

            // 타이핑 시작
            yield return StartCoroutine(
                PlayLine(textLines[i])
            );

            // 마지막 대사라면 종료
            if (i == textLines.Count - 1)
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

        image.sprite = end_sprite;
        yield return new WaitForSeconds(1f);

        FadeManager.Instance.LoadSceneWithFade("Game");

        Debug.Log("Prologue Finished");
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

        // 타이핑 코루틴 종료
        yield return typingCoroutine;
    }
}
