
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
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

    private EventSystem eventSystem;
    private PointerEventData pointerData;

    private readonly List<RaycastResult> raycastResults = new();

    private void Start()
    {
        eventSystem = EventSystem.current;
        pointerData = new PointerEventData(eventSystem);

        tooltip.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (Mouse.current == null || eventSystem == null)
            return;

        Vector2 mousePosition = Mouse.current.position.ReadValue();

        // Tooltip 위치 갱신
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform,
            mousePosition,
            canvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : targetCamera,
            out Vector2 localPoint
        );

        tooltip.anchoredPosition = localPoint + offset;

        // EventSystem을 통해 현재 마우스 아래 객체 탐색
        pointerData.position = mousePosition;
        raycastResults.Clear();

        eventSystem.RaycastAll(pointerData, raycastResults);

        // 클릭 가능한 첫 번째 객체 탐색
        foreach (RaycastResult result in raycastResults)
        {
            GameObject clickTarget =
                ExecuteEvents.GetEventHandler<IPointerClickHandler>(
                    result.gameObject
                );

            if (clickTarget == null)
                continue;

            // 실제 클릭 이벤트를 받을 객체에서 Tooltip 탐색
            ITooltip tooltipObject =
                clickTarget.GetComponent<ITooltip>();

            if (tooltipObject == null)
                tooltipObject =
                    clickTarget.GetComponentInParent<ITooltip>();

            if (tooltipObject != null)
                Show(tooltipObject.Desc());
            else
                Hide();

            return;
        }

        Hide();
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
