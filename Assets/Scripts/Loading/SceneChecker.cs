using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChecker : MonoBehaviour
{
    void Start()
    {
        if (SceneManager.GetActiveScene().name == "RobotScene")
        {
            DontDestroy donDestroy = FindObjectOfType<DontDestroy>();
            Destroy(donDestroy);
            Debug.Log("Destroyed");
        }
    }
}
