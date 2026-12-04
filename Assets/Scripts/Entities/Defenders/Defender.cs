using UnityEngine;

public class Defender : Entity
{
    [SerializeField] int price;

    public int GetPrice()
    {
        return price;
    }
}
