using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivateEnemy : MonoBehaviour
{
    public StateChange stateChange;

    public GameObject[] enemies;
    bool isActive = false;
    void Start()
    {
        Time.timeScale = 1.0f;
        stateChange = FindObjectOfType<StateChange>();
    }
    void Update()
    {
        if(stateChange.pilotObject.activeSelf && !isActive)
        {
            for (int i = 0; i < enemies.Length; i++)
            {
                enemies[i].SetActive(true);
                enemies[i].GetComponent<EnemyController>().enabled = true;
                isActive = true;
            }

        }
    }
}
