
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class TooltipManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera targetCamera;
    [SerializeField] private RectTransform tooltip;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private Canvas canvas;

    [Header("Settings")]
    [SerializeField] private Vector2 offset = new Vector2(15f, -15f);

    private void Start()
    {
        tooltip.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (Mouse.current == null)
            return;

        Vector2 mousePosition = Mouse.current.position.ReadValue();

        // 마우스 위치에 맞춰 Tooltip 이동
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform,
            mousePosition,
            canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : targetCamera,
            out Vector2 localPoint
        );

        tooltip.anchoredPosition = localPoint + offset;

        // 마우스 아래의 2D Collider 탐색
        Vector2 worldPosition = targetCamera.ScreenToWorldPoint(mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(worldPosition, Vector2.zero);

        if (hit.collider != null &&
            hit.collider.TryGetComponent(out ITooltip tooltipObject))
        {
            Show(tooltipObject.Desc());
        }
        else
        {
            Hide();
        }
    }

    private void Show(string description)
    {
        descriptionText.text = description;
        tooltip.gameObject.SetActive(true);
    }

    private void Hide()
    {
        tooltip.gameObject.SetActive(false);
    }
}
