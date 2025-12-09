using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    Animator anim;
    EnemyController enemyController;
    MechController mechController;
    EnemyDestroyer enemyDestroyerCounter;

    public float enemyHealth = 100;
    void Start()
    {
        anim = GetComponent<Animator>();
        if(this.gameObject.CompareTag("Enemy"))
        {
            enemyController = GetComponent<EnemyController>();
        }
        if(this.gameObject.CompareTag("Mech"))
        {
            mechController = GetComponent<MechController>();
        }
    }

    private void Update()
    {
        enemyDestroyerCounter = GetComponent<EnemyDestroyer>();
    }

    public void Damage(int damageValue)
    {
        enemyHealth -= damageValue;
        anim.SetTrigger("takeDamage");
        if (enemyHealth <= 0)
        {
            enemyHealth = 0;
            this.gameObject.layer = 0;
            anim.SetTrigger("Death");
            Invoke("DisableEnemy", 2f);
            enemyDestroyerCounter.UpdateMission();
        }
    }

    void DisableEnemy()
    {
        anim.enabled = false;
        if (enemyController != null)
        {
            enemyController.enabled = false;
        }
        if (mechController != null)
        {
            mechController.enabled = false;
        }
        Destroy(this.gameObject);
    }
}
