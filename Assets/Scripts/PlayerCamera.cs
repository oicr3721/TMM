
using UnityEngine;
using System.Collections;

public class PlayerCamera : MonoBehaviour
{
    [Header("Camera Rotation")]
    [SerializeField] private float rotationDuration = 0.5f;
    [SerializeField] private float awakenedRotationMultiplier = 0.5f;
    [SerializeField] private float peePenaltyRotationMultiplier = 2f;

    [Header("Drink Animation")]
    [SerializeField] private float drinkTiltAngle = 25f;
    [SerializeField] private float drinkDuration = 0.8f;

    [Header("Hand")]
    [SerializeField] private float handOffset = 8f;

    [Header("Camera Shake")]
    [SerializeField] private float shakeDuration = 0.3f;
    [SerializeField] private float shakeMagnitude = 0.15f;

    public float HandOffset => handOffset;

    private Coroutine rotationCoroutine;
    private Coroutine shakeCoroutine;
    private Coroutine drinkCoroutine;

    private Quaternion targetRotation;
    private Quaternion currentBaseRotation;

    private float currentDrinkTilt;

    private bool isAwakened;
    private bool isPeePenalty;

    private void Awake()
    {
        targetRotation = transform.rotation;
        currentBaseRotation = transform.rotation;
    }

    private void LateUpdate()
    {
        transform.rotation =
            currentBaseRotation *
            Quaternion.Euler(currentDrinkTilt, 0f, 0f);
    }

    public void Shake()
    {
        if (shakeCoroutine != null)
            StopCoroutine(shakeCoroutine);

        shakeCoroutine = StartCoroutine(ShakeRoutine());

        if (SFXManager.Instance != null)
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

    // 카메라 좌우 전환
    public void RotateCamera(int direction)
    {
        targetRotation *= Quaternion.Euler(0f, 180f * direction, 0f);

        if (rotationCoroutine != null)
            StopCoroutine(rotationCoroutine);

        rotationCoroutine = StartCoroutine(Rotate());
    }

    private IEnumerator Rotate()
    {
        Quaternion startRotation = currentBaseRotation;

        float effectiveDuration = rotationDuration;

        if (isAwakened)
            effectiveDuration *= awakenedRotationMultiplier;

        if (isPeePenalty)
            effectiveDuration *= peePenaltyRotationMultiplier;

        effectiveDuration = Mathf.Max(0.01f, effectiveDuration);

        float elapsed = 0f;

        while (elapsed < effectiveDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / effectiveDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            currentBaseRotation = Quaternion.Slerp(
                startRotation,
                targetRotation,
                t
            );

            yield return null;
        }

        currentBaseRotation = targetRotation;
        rotationCoroutine = null;
    }

    // 음료 마시는 연출
    public void PlayDrinkAnimation()
    {
        if (drinkCoroutine != null)
            StopCoroutine(drinkCoroutine);

        drinkCoroutine = StartCoroutine(DrinkRoutine());
    }

    private IEnumerator DrinkRoutine()
    {
        float halfDuration = Mathf.Max(0.01f, drinkDuration * 0.5f);
        float elapsed = 0f;

        // 고개 들기
        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / halfDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            currentDrinkTilt = Mathf.Lerp(
                0f,
                -drinkTiltAngle,
                t
            );

            yield return null;
        }

        // 원래 각도로 복귀
        elapsed = 0f;

        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / halfDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            currentDrinkTilt = Mathf.Lerp(
                -drinkTiltAngle,
                0f,
                t
            );

            yield return null;
        }

        currentDrinkTilt = 0f;
        drinkCoroutine = null;
    }

    // 각성 상태 설정
    public void SetAwakened(bool value)
    {
        isAwakened = value;
    }

    // Pee 페널티 상태 설정
    public void SetPeePenalty(bool value)
    {
        isPeePenalty = value;
    }
}
