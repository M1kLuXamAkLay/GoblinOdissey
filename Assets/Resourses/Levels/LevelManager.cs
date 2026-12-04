using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] SpriteRenderer field;
    [SerializeField] EnemySpawner enemySpawner;
    [SerializeField] ShopUI shopUI;

    [SerializeField] Level currentLevel;

    public void Start()
    {
        field.sprite = currentLevel.field;
        enemySpawner.enemies = currentLevel.enemies;
        shopUI.SetDefendersList(currentLevel.defenders);
    }
}

