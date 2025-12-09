using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PuzzleManager : MonoBehaviour
{
    GameObject[] puzzle;
    public static bool isCorrect;

    void Start()
    {
        puzzle = GameObject.FindGameObjectsWithTag("Puzzle");
        isCorrect = false;
    }
    void Update()
    {
        bool allTrue = true;
        foreach (var item in puzzle)
        {
            if(item.transform.rotation.z < -0.01f || item.transform.rotation.z > 0.01f)
            {
                allTrue = false;
                break;
            }
        }
        if(allTrue)
        {
            isCorrect = true;
            Debug.Log("You Win");
        }
    }
}
