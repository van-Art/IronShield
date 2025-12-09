using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckKey : MonoBehaviour
{
    public bool hasKey = false;

    public GameObject keyStatusObj;
    public GameObject activateMechObj;
    public void KeyStatus()
    {
        if(!hasKey)
        {
            keyStatusObj.SetActive(true);
        }
        if(hasKey)
        {
            activateMechObj.SetActive(true);
        }
    }
}
