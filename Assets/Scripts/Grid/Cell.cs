using UnityEngine;

public class Cell : MonoBehaviour
{
    public Grid batyaGrid;
    public int x;
    public int y;

    public Vector3 plantPosition; // Координата посадки

    public Entity plantedDefender; // Посаженый защитник (Лучше не Entity, а Defender)

}
