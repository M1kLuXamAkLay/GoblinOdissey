using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class LawnMower : MonoBehaviour
{

    [Tooltip("Скорость косилки")][Range(0f, 10f)][SerializeField] float mowerSpeed;

    [SerializeField] bool moving = false;

    public void Update()
    {
        if (moving)
        {
            Move();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        string TargetTag = collision.gameObject.tag;
        if (TargetTag == "Enemy")
        {
            moving = true;
            collision.gameObject.GetComponent<Entity>().Dead();
            Debug.Log($"{TargetTag} were killed");

        }
        if (TargetTag == "LawnMowerKiller")
        {
            Destroy(gameObject);
        }
    }

    void Move()
    {
        transform.Translate(transform.right * Time.deltaTime * mowerSpeed);
    }
}
