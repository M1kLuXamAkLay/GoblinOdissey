using System.Collections;

using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Bomb : Defender
{
    [SerializeField] Collider2D ExpRadius;

    public void Boom()
    {
        ExpRadius.enabled = true;
    }

    public void EndExp()
    {
        onDead.Invoke();
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject Target = collision.gameObject;
        if (Target.GetComponent<Entity>() && Target.CompareTag("Enemy"))
        {
            Debug.Log("¡ÛÏ");
            Target.GetComponent<Entity>().Damaged(damage);
        }
    }
}
