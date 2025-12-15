using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Keys : MonoBehaviour
{
    public Chests chest;

    public GameObject key;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            chest.isUnlocked = true;
            Destroy(key);
        }
    }
}
