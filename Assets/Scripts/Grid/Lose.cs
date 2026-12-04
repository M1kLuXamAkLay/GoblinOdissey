using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Lose : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        string TargetTag = collision.gameObject.tag;
        if (TargetTag == "Enemy")
        {
            SceneManager.LoadScene(0);
        }
    }
}
