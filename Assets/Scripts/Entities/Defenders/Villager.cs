using System.Data.SqlTypes;
using UnityEngine;
using UnityEngine.Events;

public class Villager : Defender
{
    [SerializeField] int Sum;
    [SerializeField] Wallet wallet;

    void earnMoney()
    {
        wallet.SetMoney(wallet.GetMoney() + Sum);
        Debug.Log("Δενόγΰ");
    }

    public void SetWallet(Wallet newWallet)
    {
        wallet = newWallet; 
    }


    private void Start()
    {
        onTimerIsEnd.AddListener(earnMoney);
        onDamaged.AddListener(takeDamage);
    }

    public override void Update()
    {
        Timer();
    }

    void takeDamage()
    {
        anim.SetTrigger("takeDamage");
    }
}
