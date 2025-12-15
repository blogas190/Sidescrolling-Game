using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chests : MonoBehaviour
{
    public bool isUnlocked = false;

    private Animator animator;
    private bool trigger = false;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void UnlockChest()
    {
        if(isUnlocked && trigger)
        {
            animator.SetBool("isUnlocked", isUnlocked);
            RuntimeGameDataManager.instance.AddCount(10);
        }
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player") && isUnlocked)
        {
            trigger = true;
            UnlockChest();
        }
    }
}
