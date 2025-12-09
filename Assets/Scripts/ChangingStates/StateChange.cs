using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VSX.UniversalVehicleCombat.Mechs;
using VSX.UniversalVehicleCombat;

public class StateChange : MonoBehaviour
{
    MechWeapon mechWeapon;
    [Header("Mech scripts")]
    public RigidbodyCharacterInput rbInputScript;
    public GimballedVehicleController gimballedController;
    [Space]

    [Header("Mech & Pilot Cameras")]
    public GameObject mechCamera;
    public GameObject pilotCamera;
    [Space]

    [Header("Pilot")]
    public GameObject pilotObject;
    [Space]

    [Header("Canvases")]
    public GameObject pilotCanvas;
    public GameObject mechCanvas;
    [Space]

    [Header("Spawn Point")]
    public Transform spawnPoint;
    [Space]

    [Header("States")]
    public bool isPlayer = false;
    public bool isRobot = false;

    private void Awake()
    {
        pilotObject = GameObject.FindGameObjectWithTag("Player");
        pilotCamera = GameObject.FindGameObjectWithTag("MainCamera");

        mechCanvas = GameObject.FindGameObjectWithTag("MechCanvas");
        pilotCanvas = GameObject.FindGameObjectWithTag("PilotCanvas");

        pilotObject.SetActive(false);

        mechWeapon = FindObjectOfType<MechWeapon>();
        rbInputScript = FindObjectOfType<RigidbodyCharacterInput>();
        gimballedController = FindObjectOfType<GimballedVehicleController>();
    }
    void Start()
    {
        
    }
    void Update()
    {
        //if(GameObject.Find("Mech_sytem").GetComponent<HealthSystem>().health == 0)
        //{
        //    mechWeapon.enabled = false;
        //    rbInputScript.enabled = false;
        //    gimballedController.enabled = false;
        //    GameObject.Find("Mech_sytem").GetComponent<HealthSystem>().GameOver();
        //}

        if (Input.GetKeyDown(KeyCode.F) && (isPlayer || !pilotObject.activeSelf))
        {
            pilotObject.SetActive(!pilotObject.activeSelf);
            pilotObject.transform.position = spawnPoint.position;
        }

        if (!pilotObject.activeSelf)
        {
            isRobot = true;
        }

        if(pilotObject.activeSelf)
        {
            isRobot = false;
        }

        if (isRobot == true)
        {
            isPlayer = false;

            mechWeapon.enabled = true;
            rbInputScript.enabled = true;
            gimballedController.enabled = true;

            mechCamera.SetActive(true);
            pilotCamera.SetActive(false);

            pilotCanvas.SetActive(false);
            mechCanvas.SetActive(true);
        }
        else if (isRobot == false)
        {
            mechWeapon.enabled = false;
            rbInputScript.enabled = false;
            gimballedController.enabled = false;

            mechCamera.SetActive(false);
            pilotCamera.SetActive(true);

            pilotCanvas.SetActive(true);
            mechCanvas.SetActive(false);
        }

    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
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
