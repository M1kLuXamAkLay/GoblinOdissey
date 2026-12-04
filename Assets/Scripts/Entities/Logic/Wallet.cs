using UnityEngine.Events;
using UnityEngine;

public class Wallet : MonoBehaviour
{
    [SerializeField] int money;

    public UnityEvent<int> onMoneyChange;

    public int GetMoney()
    {
        return money;
    }

    public void SetMoney(int newMoney)
    {
        if (newMoney >= 0)
        {
            money = newMoney;

            onMoneyChange.Invoke(money);
        }
    }
}
