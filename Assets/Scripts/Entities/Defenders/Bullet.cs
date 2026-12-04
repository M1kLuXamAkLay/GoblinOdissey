using UnityEngine;
using UnityEngine.Events;

public class Bullet : MonoBehaviour
{
    [Tooltip("скорость полёта")][Range(0f, 50f)][SerializeField] float speed;

    [Tooltip("Урон")]public int damage;

    public int GetDamage()
    {
        return damage;
    }

    public void SetDamage(int newDamage)
    {
        damage = newDamage;
    }

    public UnityEvent onHited;

    public void Hit(GameObject target)
    {
        if (target.GetComponent<Entity>())
        {
            Debug.Log("Наношу урон");
            target.GetComponent<Entity>().Damaged(damage);
        }
        Destroy(gameObject);
    }


    void OnCollisionEnter2D(Collision2D collision)
    {
        string TargetTag = collision.gameObject.tag;
        if (TargetTag == "Enemy" || TargetTag == "Wall")
        {
            Debug.Log($"{TargetTag} were hited");
            onHited.Invoke();
            Hit(collision.gameObject);
        }
    }

    public void Update()
    {
        // Летит
        transform.Translate(transform.right * Time.deltaTime * speed);
    }
}
