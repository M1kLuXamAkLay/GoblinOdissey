using UnityEngine;
using UnityEngine.UI;

public class DefenderCardUI : MonoBehaviour
{
    [SerializeField] Text priceText;
    [SerializeField] Image avatar;
    [SerializeField] GameObject defenderGameObject;
    public ShopUI shopUI;


    public void SetDefender(GameObject newDefender)
    {
        defenderGameObject = newDefender;
    }

    public void Start()
    {
        Defender defender = defenderGameObject.GetComponent<Defender>();
        priceText.text = defender.GetPrice().ToString();
        avatar.sprite = defender.GetSprite();
        GetComponent<Button>().onClick.AddListener(OnCardClick);
    }

    public void OnCardClick()
    {
        shopUI.TrySetDefender(defenderGameObject);
    }
}
