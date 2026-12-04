using UnityEngine;
using UnityEngine.Events;

public class RangeDefender : Defender
{
    public GameObject bullet; // Prefab пули
    public Vector3 BulletStartPosition;
    public UnityEvent onShooting;


    public void Shoot()
    {
        anim.SetTrigger("Attack");
        onShooting.Invoke();
        GameObject newBullet = Instantiate(bullet); // —оздаЄм пулю 
        newBullet.transform.position = transform.position + BulletStartPosition; // + даЄм ей стартовую позицию
        newBullet.GetComponent<Bullet>().damage = damage;
    }
    public void Start()
    {
        onTimerIsEnd.AddListener(Shoot);
        onDamaged.AddListener(takeDamage);
    }

    void takeDamage()
    {
        anim.SetTrigger("Damage");
    }
}


