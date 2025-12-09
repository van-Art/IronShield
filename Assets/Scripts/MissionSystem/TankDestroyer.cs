using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TankDestroyer : MonoBehaviour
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
            mission.tanksDestroyed++;
            mission.CheckProgress();
        }
    }
}
