using UnityEngine;
using UnityEngine.EventSystems;

public class Dispenser : MonoBehaviour, IPointerClickHandler, ITooltip
{
    [SerializeField] private Ingredient ingredient;
    [SerializeField] private PaperCup cup;
    [SerializeField] private MachinePart machinePart;

    private float TotalSeconds =>
        machinePart != null && machinePart.IsBroken
            ? ingredient.Seconds * 2f
            : ingredient.Seconds;

    [SerializeField] private float seconds = 0f;
    [SerializeField] private Transform streamEffect;

    public string Desc() => ingredient.Name;


    [SerializeField] private Vector2 scale = new Vector2(0.08f, 0.2f);
    [SerializeField] private float animationSpeed = 8f;

    private void Update()
    {
        if (cup == null || seconds >= TotalSeconds)
            return;

        seconds += Time.deltaTime;

        // 물줄기 크기 애니메이션
        float t = (Mathf.Sin(Time.time * animationSpeed) + 1f) / 2f;

        streamEffect.localScale = new Vector3(
            Mathf.Lerp(scale.x, scale.y, t),
            streamEffect.localScale.y,
            streamEffect.localScale.z
        );

        if (seconds >= TotalSeconds)
        {
            seconds = TotalSeconds;
            cup.Put(ingredient);
            streamEffect.gameObject.SetActive(false);
            SFXManager.Instance.StopSFX(SFXType.Dispenser);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (cup != null)
        {
            if (seconds < TotalSeconds)
            {
                Debug.Log("아직 안됨");
                return;
            }

            if (GameManager.Instance.Player.HasCup)
            {
                Debug.Log("컵을 내려놔주세요");
                return;
            }

            GameManager.Instance.Player.GetCup(cup);
            cup = null;
            seconds = 0f;

            return;
        }

        if (!GameManager.Instance.Player.HasCup)
        {
            Debug.Log("컵을 들어주세요");
            return;
        }

        cup = GameManager.Instance.Player.PutDownCup();
        HoldCup();
        seconds = 0f;

        streamEffect.gameObject.SetActive(true);
    }

    [SerializeField] private Vector3 offset = new Vector3(0,-2,0);

    private void HoldCup()
    {
        if (cup == null) return;

        cup.transform.position = transform.position + offset;
        //cup의 위치를 자신의 오프셋 밑으로 배치.
        SFXManager.Instance.PlaySFX(SFXType.Dispenser, loop: true);
    }
}