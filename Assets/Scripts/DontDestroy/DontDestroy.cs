using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DontDestroy : MonoBehaviour
{
    public GameObject pilot;

    public GameObject audioEffect;

    public GameObject canvas;
    public GameObject eventSystem;
    public void Dont_Destroy()
    {
        DontDestroyOnLoad(pilot);
        pilot.transform.position = Vector3.zero;
        DontDestroyOnLoad(audioEffect);
        DontDestroyOnLoad(canvas);
        DontDestroyOnLoad(eventSystem);
    }

    public void DestroyObjects()
    {
        GameObject[] objects = GameObject.FindObjectsOfType<GameObject>();
        foreach (GameObject obj in objects)
        {
            if (obj != gameObject && obj != pilot && obj != audioEffect && obj != canvas && obj != eventSystem)
            {
                Destroy(obj);
            }
        }
    }
}
