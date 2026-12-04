using UnityEngine;
using UnityEngine.UI;

public class PickedCardUI : MonoBehaviour
{
    [SerializeField] Image avatar;
    [SerializeField] RectTransform card;
    [SerializeField] DefendersCreate defendersCreate;
    [SerializeField] RectTransform canvas;

    public void Start()
    {
        defendersCreate.onDefendersPicked.AddListener(PickDefender);
        defendersCreate.onDefendersPut.AddListener(CardOff);
    }

    public void PickDefender(Defender defender)
    {
        card.gameObject.SetActive(true);
        avatar.sprite = defender.GetSprite();
    }
    public void CardOff()
    {
        card.gameObject.SetActive(false);
    }

    public void Update()
    {
        Vector2 pos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas, Input.mousePosition, Camera.main, out pos);

        card.anchoredPosition = pos;
    }

}

