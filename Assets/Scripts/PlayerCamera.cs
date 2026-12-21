using UnityEngine;
using System.Collections;

public class PlayerCamera : MonoBehaviour
{
    [SerializeField] private float rotationDuration = 0.5f;
    [SerializeField] private float handOffset = 8f;
    [SerializeField] private float shakeDuration = 0.3f;
    [SerializeField] private float shakeMagnitude = 0.15f;

    public float HandOffset => handOffset;

    private Coroutine rotationCoroutine;
    private Coroutine shakeCoroutine;
    private Quaternion targetRotation;

    private void Awake()
    {
        targetRotation = transform.rotation;
    }

    public void Shake()
    {
        if (shakeCoroutine != null)
            StopCoroutine(shakeCoroutine);

        shakeCoroutine = StartCoroutine(ShakeRoutine());
        SFXManager.Instance.PlaySFX(SFXType.Shake);
    }

    private IEnumerator ShakeRoutine()
    {
        Vector3 originalPosition = transform.localPosition;
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            elapsed += Time.deltaTime;

            float strength = 1f - elapsed / shakeDuration;

            Vector2 randomOffset = Random.insideUnitCircle
                * shakeMagnitude * strength;

            transform.localPosition = originalPosition +
                new Vector3(randomOffset.x, randomOffset.y, 0f);

            yield return null;
        }

        transform.localPosition = originalPosition;
        shakeCoroutine = null;
    }

    public void RotateCamera(int direction)
    {
        // 현재 목표 회전에서 반대 방향으로 180도
        targetRotation *= Quaternion.Euler(0f, 180f * direction, 0f);

        if (rotationCoroutine != null)
            StopCoroutine(rotationCoroutine);

        rotationCoroutine = StartCoroutine(Rotate());
    }

    private IEnumerator Rotate()
    {
        Quaternion startRotation = transform.rotation;
        float elapsed = 0f;

        while (elapsed < rotationDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / rotationDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            transform.rotation = Quaternion.Slerp(
                startRotation,
                targetRotation,
                t
            );

            yield return null;
        }

        transform.rotation = targetRotation;
        rotationCoroutine = null;
    }
}