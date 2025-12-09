using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDestroyer : MonoBehaviour
{
    MissionManager mission;
    void Start()
    {
        mission = FindObjectOfType<MissionManager>();
    }

    public void UpdateMission()
    {
        if (mission != null)
        {
            mission.enemiesDestroyed++;
            mission.CheckProgress();
        }
    }
}
