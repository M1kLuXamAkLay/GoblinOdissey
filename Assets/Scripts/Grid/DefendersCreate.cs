using UnityEngine.Events;
using UnityEngine;
using Unity.VisualScripting;

public class DefendersCreate : MonoBehaviour
{
    public GameObject pickedDefender;
    public Wallet wallet;

    public UnityEvent<Defender> onDefendersPicked;
    public UnityEvent onDefendersPut;

    public void CreateDefender(Cell cell)
    {
        if (pickedDefender != null && cell.plantedDefender == null)
        {
            GameObject newDefender = Instantiate(pickedDefender, cell.transform);

            newDefender.transform.localPosition = cell.plantPosition;

            if (newDefender.TryGetComponent(out Villager villager))
            {
                villager.SetWallet(wallet);
            }

            cell.plantedDefender = newDefender.GetComponent<Defender>();

            wallet.SetMoney(wallet.GetMoney() - pickedDefender.GetComponent<Defender>().GetPrice());
            pickedDefender = null;
            onDefendersPut.Invoke();
        }
    }

    public void SetDefender(GameObject defender)
    {
        if (wallet.GetMoney() >= defender.GetComponent<Defender>().GetPrice())
        {
            pickedDefender = defender;
            onDefendersPicked.Invoke(defender.GetComponent<Defender>());
        }
    }
}
