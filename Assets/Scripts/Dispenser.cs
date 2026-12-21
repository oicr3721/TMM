using UnityEngine;
using UnityEngine.EventSystems;

public class Dispenser : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Ingredient ingredient;
    [SerializeField] private PaperCup cup;
    [SerializeField] private bool isBroken = true;

    [SerializeField] private float seconds = 0f;

    private float TotalSeconds => isBroken ? ingredient.Seconds * 2 : ingredient.Seconds;

    private void Update()
    {
        if (cup == null || seconds >= TotalSeconds)
            return;

        seconds += Time.deltaTime;

        if (seconds >= TotalSeconds)
        {
            seconds = TotalSeconds;
            cup.Put(ingredient);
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
    }

    [SerializeField] private Vector3 offset = new Vector3(0,-2,0);

    private void HoldCup()
    {
        if (cup == null) return;

        cup.transform.position = transform.position + offset;
        //cup의 위치를 자신의 오프셋 밑으로 배치.
    }
}