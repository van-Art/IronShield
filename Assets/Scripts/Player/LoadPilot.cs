using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadPilot : MonoBehaviour
{
    LoadPilot loadPilot;
    public GameObject[] pilotPrefabs;
    public Transform spawnPoint;
    public Transform parentTransform;
    void Start()
    {
        loadPilot = this;

        int selectedPilot = PlayerPrefs.GetInt("selectedPilot");
        GameObject prefab = pilotPrefabs[selectedPilot];
        GameObject clone = Instantiate(prefab, spawnPoint.position, Quaternion.identity);
        clone.transform.parent = parentTransform.transform;

        DynamicMaterialChange dynamicMaterialChange = clone.GetComponent<DynamicMaterialChange>();

        if (dynamicMaterialChange != null)
        {
            int savedMaterialIndex = PlayerPrefs.GetInt("SavedMaterialIndex");
            dynamicMaterialChange.ChangeMaterial(savedMaterialIndex);
        }

        //Invoke("DisableScript", 0.5f);
    }

    void DisableScript()
    {
        loadPilot.enabled = false;
    }
}
