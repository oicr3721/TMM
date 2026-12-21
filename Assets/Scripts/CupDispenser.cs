using UnityEngine;
using UnityEngine.EventSystems;

public class CupDispenser : MonoBehaviour, IPointerClickHandler, ITooltip
{
    [SerializeField] private PaperCup newCupPrefab;

    public string Desc() => "종이컵";

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("클릭");
        if (GameManager.Instance.Player.HasCup)
        {
            if (GameManager.Instance.Player.Cup.IsEmpty)
            {
                PaperCup cup = GameManager.Instance.Player.PutDownCup();
                Destroy(cup.gameObject);
            }
            else
                Debug.Log("컵을 비워주세요");
        }
        else
        {
            PaperCup newCup = Instantiate(newCupPrefab, transform.position, Quaternion.identity);
            GameManager.Instance.Player.GetCup(newCup);
        }
    }

}
