using UnityEngine;

[CreateAssetMenu(fileName = "New level", menuName = "Levels/New Level")]
public class Level : ScriptableObject
{
    public Sprite field;
    public GameObject[] enemies;
    public GameObject[] defenders;
}
