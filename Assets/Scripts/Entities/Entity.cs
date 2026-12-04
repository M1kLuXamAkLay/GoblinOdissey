using System;
using UnityEngine;
using UnityEngine.Events;

public class Entity : MonoBehaviour
{
    [SerializeField] private new string name;

    public string GetName()
    {
        return name;
    }
    [SerializeField] Sprite sprite;
    public Sprite GetSprite()
    {
        return sprite;
    }

    [SerializeField] protected Animator anim;

    [Tooltip("Максимальное здоровье")][Range(0f, 500f)][SerializeField] int hp;

    [Tooltip("Урон с выстрела")][Range(0f, 500f)]public int damage;

    [Tooltip("Модификатор скорости для существа")][Range(0f, 10)]public float speedMultiplier;

    [Tooltip("Атакует ли сущьность на данный момент")]public bool isAttacking;

    [Tooltip("Скорость атаки (задаржка между выстрелами)")][Range(0f, 10)][SerializeField] float delay;

    [Tooltip("Таймер атаки")][SerializeField] float timer;

    [Tooltip("Существа которые можно атаковать")][SerializeField] LayerMask layerMask;

    [Tooltip("Дальность обзора")][Range(0f, 100)][SerializeField] float rayDistance;

    [Tooltip("Направление атаки")][SerializeField] Vector2 lookDirection;

    [Tooltip("Враг которого заметили")]public Entity enemyVisible;

    // Events
    public UnityEvent onDead;
    public UnityEvent onDamaged;
    public UnityEvent onTimerIsEnd;

    public void Dead()
    {
        onDead.Invoke();
        Destroy(gameObject);
    }

    public void Damaged(int selfDamage)
    {
        onDamaged.Invoke();

        if (hp > 0)
        {
            hp -= selfDamage;
            if (hp <= 0)
            {
                Dead();
            }
        }
    }

    public virtual void Update()
    {
        CheckEnemies();

        if (isAttacking)
        {
            Timer();
        }
        else
        {
            timer = 0;
        }
    }

    public void Timer()
    {
        timer -= Time.deltaTime * speedMultiplier;

        if (timer <= 0)
        {
            timer = delay;
            onTimerIsEnd.Invoke();
        }
    }

    public void CheckEnemies()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, lookDirection, rayDistance, layerMask); // Raycast
        Debug.DrawRay(transform.position, lookDirection * hit.distance, Color.red); // Отладка
        isAttacking = hit;

        if (!hit)
        {
            enemyVisible = null;
        }
        else
        {
            hit.collider.gameObject.TryGetComponent(out enemyVisible);
        }
    }
}