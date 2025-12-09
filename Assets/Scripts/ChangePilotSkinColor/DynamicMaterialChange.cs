using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DynamicMaterialChange : MonoBehaviour
{
    private Renderer objectRenderer;
    private int currentMaterialIndex;
    public Material[] materialList;

    private const string PlayerPrefsKey = "SelectedMaterialIndex";

    void Start()
    {
        objectRenderer = GetComponent<Renderer>();
        LoadSavedMaterialIndex();
        ApplyMaterial();
    }

    public void SetMaterialsList(Material[] materials)
    {
        materialList = materials;
        ApplyMaterial();
    }

    public void ChangeMaterial(int index)
    {
        if (index >= 0 && index < materialList.Length)
        {
            currentMaterialIndex = index;
            ApplyMaterial();
            SaveMaterialIndex();
        }
    }

    private void ApplyMaterial()
    {
        if (objectRenderer != null && materialList.Length > 0)
        {
            objectRenderer.material = materialList[currentMaterialIndex];
        }
    }

    private void SaveMaterialIndex()
    {
        PlayerPrefs.SetInt(PlayerPrefsKey, currentMaterialIndex);
        PlayerPrefs.Save();
    }

    private void LoadSavedMaterialIndex()
    {
        if (PlayerPrefs.HasKey(PlayerPrefsKey))
        {
            currentMaterialIndex = PlayerPrefs.GetInt(PlayerPrefsKey);
        }
    }

    public void SaveMaterial()
    {
        Debug.Log("Material saved: " + materialList[currentMaterialIndex].name);  
    }
}
