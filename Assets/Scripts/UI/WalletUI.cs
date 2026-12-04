using UnityEngine;
using UnityEngine.UI;

public class WalletUI : MonoBehaviour
{
    [SerializeField] Text moneyText;
    [SerializeField] Wallet wallet;

    void Start()
    {
        wallet.onMoneyChange.AddListener(ChangeMoney);

        moneyText.text = wallet.GetMoney().ToString();
    }

    void ChangeMoney(int newMoney)
    {
        moneyText.text = newMoney.ToString();
    }

}
