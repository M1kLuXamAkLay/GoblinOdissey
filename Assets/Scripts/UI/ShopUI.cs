using UnityEngine;

public class ShopUI : MonoBehaviour
{
    [SerializeField] GameObject[] defenders;
    [SerializeField] GameObject card;
    [SerializeField] Transform container;
    [SerializeField] DefendersCreate defendersCreate;

    public void Start()
    {
        for (int i = 0; i < defenders.Length; i++)
        {
            GameObject newCell = Instantiate(card, container);
            newCell.GetComponent<DefenderCardUI>().SetDefender(defenders[i]);
            newCell.GetComponent<DefenderCardUI>().shopUI = this;

        }
    }

    public void TrySetDefender(GameObject defender)
    {
        defendersCreate.SetDefender(defender);
    }

    public void SetDefendersList(GameObject[] newDefenders)
    {
        defenders = newDefenders;
    }
}
