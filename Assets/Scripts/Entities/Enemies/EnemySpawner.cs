using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemies;
    public Vector2[] lines;
    public float delay; // Это сколько песка максимум
    public float timer;
    public float maxChance;

    public void Start()
    {
        for (int x = 0; x < enemies.Length; x++)
        {
            maxChance += enemies[x].GetComponent<Enemy>().spawnChance;
        }
    }

    public void Update()
    {
        Timer();
    }

    public void Timer()
    {
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            timer = delay;
            SpawnEnemy();
        }
    }

    public void SpawnEnemy()
    {
        GameObject newEnemy = null;

        while (newEnemy == null)
        {
            int randEnemy = Random.Range(0, enemies.Length);

            Enemy enemy = enemies[randEnemy].GetComponent<Enemy>();

            float rand = Random.Range(0, maxChance);

            if (rand <= enemy.spawnChance)
            {
                newEnemy = enemies[randEnemy];

                Debug.Log(rand);

                break;
            }
        }

        int index = Random.Range(0, lines.Length);
        GameObject newEnemyToSpawn = Instantiate(newEnemy);
        newEnemyToSpawn.transform.localPosition = lines[index];
        print("spawn Enemy");
    }
}
