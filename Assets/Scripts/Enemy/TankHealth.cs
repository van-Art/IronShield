using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TankHealth : MonoBehaviour
{
    TankDestroyer tankDestroyerCounter;

    public float tankHealth = 100;

    private void Update()
    {
        tankDestroyerCounter = GetComponent<TankDestroyer>();
    }
    public void Damage(int damageValue)
    {
        tankHealth -= damageValue;
        if (tankHealth <= 0)
        {
            tankHealth = 0;
            tankDestroyerCounter.UpdateMission();
            Destroy(this.gameObject);
        }
    }
}
