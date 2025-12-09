using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HelmetRotate : MonoBehaviour
{
    HelmetCollected helmetCollected;

    public float rotSpeed;

    void Start()
    {
        helmetCollected = GetComponent<HelmetCollected>();
    }
    void Update()
    {
        transform.Rotate(0, rotSpeed * Time.deltaTime, 0);    
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            helmetCollected.UpdateMission();
            Destroy(gameObject);
        }    
    }
}
