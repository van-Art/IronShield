using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MissionManager : MonoBehaviour
{
    public GameObject[] missionCheckBoxes;
    public string[] missions;
    public TMP_Text[] missionsText;

    public bool[] isCompleted;

    public int enemiesDestroyed;
    public int enemiesToDestroy;

    public int tanksDestroyed;
    public int tanksToDestroy;

    public int helmetsCollected;
    public int helmetsToCollect;

    void Start()
    {
        for (int i = 0; i < missions.Length; i++)
        {
            missions[i] = missionsText[i].text;
        }

        isCompleted = new bool[missions.Length];
    }

    void Update()
    {
        if (AreAllMissionsCompleted())
        {
            Invoke("YouWin", 3f);
        }
    }

    void YouWin()
    {
        UIManager.instance.winScreen.SetActive(true);
        Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.None;
    }

    public void CheckProgress()
    {
        for (int i = 0; i < missions.Length; i++)
        {
            if (!isCompleted[i])
            {
                if (missions[i] == "Destroy all enemies")
                {
                    if (enemiesDestroyed >= enemiesToDestroy)
                    {
                        CompleteMission(i);
                        Debug.Log("Mission " + missions[i] + " accomplished!");
                    }
                    else
                    {
                        Debug.Log("The Mission " + missions[i] + " has failed. Not enough enemies have been destroyed.");
                    }
                }

                if (missions[i] == "Destroy All Tanks")
                {
                    if(tanksDestroyed >= tanksToDestroy)
                    {
                        CompleteMission(i);
                        Debug.Log("Mission " + missions[i] + " accomplished!");
                    }
                    else
                    {
                        Debug.Log("The Mission " + missions[i] + " has failed. Not enough enemies have been destroyed.");
                    }
                }

                if(missions[i] == "Collect All Helmets")
                {
                    if(helmetsCollected >= helmetsToCollect)
                    {
                        CompleteMission(i);
                        Debug.Log("Mission " + missions[i] + " accomplished!");
                    }
                    else
                    {
                        Debug.Log("The Mission " + missions[i] + " has failed. Not enough enemies have been destroyed.");
                    }
                }

            }
        }
    }

    public void CompleteMission(int missionIndex)
    {
        isCompleted[missionIndex] = true;
        missionCheckBoxes[missionIndex].SetActive(true);
    }

    public bool AreAllMissionsCompleted()
    {
        for (int i = 0; i < isCompleted.Length; i++)
        {
            if (!isCompleted[i])
            {
                return false;
            }
        }
        return true;
    }
}
