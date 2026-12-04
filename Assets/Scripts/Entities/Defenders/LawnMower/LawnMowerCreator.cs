using UnityEngine;

public class LawnMowerCreator : MonoBehaviour
{

    [SerializeField] GameObject mower_Prefab;

    public Vector2[] mowersPos;


    void Start()
    {
        Create();
    }

    void Create()
    {
        for (int i = 0; i < mowersPos.Length; i++)
        {
            GameObject newMower = Instantiate(mower_Prefab);
            newMower.transform.position = mowersPos[i];
        }
    }


}
