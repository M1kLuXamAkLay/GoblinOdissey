using UnityEngine;

public class Enemy : Entity // Враг
{
    [Tooltip("Скорость передвижения")][Range(0f, 20f)][SerializeField] float moveSpeed;

    [Tooltip("Шанс на спавн")][Range(0f, 100f)] public int spawnChance;

    public override void Update()
    {
        base.Update();
        if (!isAttacking)
        {
            Move();
        }
    }

    public void Start()
    {
        onTimerIsEnd.AddListener(Attack);
    }

    public void Move()
    {
        // Перемещение врага
        transform.Translate(Vector2.left * (moveSpeed * speedMultiplier * Time.deltaTime));
        anim.SetBool("IsWalking", !isAttacking);
    }

    public void Attack()
    {
        if (enemyVisible != null)
        {
            anim.SetTrigger("Attack");
            enemyVisible.Damaged(damage);
        }
    }
}
