using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HelmetCollected : MonoBehaviour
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
            mission.helmetsCollected++;
            mission.CheckProgress();
        }
    }
}
