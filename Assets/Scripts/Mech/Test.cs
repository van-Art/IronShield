using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VSX.UniversalVehicleCombat.Mechs;
using VSX.UniversalVehicleCombat;

public class Test : MonoBehaviour
{
    public RigidbodyCharacterInput rbInputScript;
    public GimballedVehicleController gimballedController;

    public Transform spawnPoint;

    //public GameObject hidePilot;
    public GameObject spawnObject;
    public GameObject mechCamera;

    public bool isPlayer;
    public bool isRobot;

    private void Awake()
    {
        spawnObject = GameObject.FindGameObjectWithTag("Player");
    }

    void Start()
    {
        rbInputScript = FindObjectOfType<RigidbodyCharacterInput>();
        gimballedController = FindObjectOfType<GimballedVehicleController>();

        //gimballedController.enabled = false;
        //rbInputScript.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(isPlayer)
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                //hidePilot.SetActive(!hidePilot.activeSelf);
                spawnObject.SetActive(!spawnObject.activeSelf);
                spawnObject.transform.position = spawnPoint.position;
            }
        }

        if(spawnObject.activeSelf)
        {
            isRobot = false;
            if (isRobot == false)
            {
                gimballedController.enabled = false;
                rbInputScript.enabled = false;
                mechCamera.SetActive(false);
            }
        }
        if (!spawnObject.activeSelf)
        {
            isRobot = true;
            if (isRobot)
            {
                gimballedController.enabled = true;
                rbInputScript.enabled = true;
                mechCamera.SetActive(true);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            isPlayer = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            isPlayer = false;
        }
    }
}
