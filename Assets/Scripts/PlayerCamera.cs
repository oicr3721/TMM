using UnityEngine;
using System.Collections;

public class PlayerCamera : MonoBehaviour
{
    [SerializeField] private float rotationDuration = 0.5f;
    [SerializeField] private float handOffset = 8f;
    public float HandOffset => handOffset;

    private Coroutine rotationCoroutine;
    private Quaternion targetRotation;

    private void Awake()
    {
        targetRotation = transform.rotation;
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