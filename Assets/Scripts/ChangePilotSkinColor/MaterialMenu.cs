using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MaterialMenu : MonoBehaviour
{
    public TMP_Dropdown materialDropdown;
    public DynamicMaterialChange dynamicMaterialChange;
    public List<Material> materialsList;

    private const string PlayerPrefsKey = "SelectedMaterialIndex";

    void Start()
    {
        PopulateDropdown();
        LoadSavedMaterialIndex();
    }

    void PopulateDropdown()
    {
        materialDropdown.ClearOptions();

        List<string> materialNames = new List<string>();
        foreach (Material material in materialsList)
        {
            materialNames.Add(material.name);
        }

        materialDropdown.AddOptions(materialNames);
        materialDropdown.onValueChanged.AddListener(OnMaterialDropdownChanged);
    }

    public void OnMaterialDropdownChanged(int index)
    {
        if (index >= 0 && index < materialsList.Count)
        {
            dynamicMaterialChange.ChangeMaterial(index);
            dynamicMaterialChange.SaveMaterial();
            SaveSelectedMaterialIndex(index);
        }
    }

    private void SaveSelectedMaterialIndex(int index)
    {
        PlayerPrefs.SetInt(PlayerPrefsKey, index);
        PlayerPrefs.Save();
    }

    private void LoadSavedMaterialIndex()
    {
        if (PlayerPrefs.HasKey(PlayerPrefsKey))
        {
            int savedIndex = PlayerPrefs.GetInt(PlayerPrefsKey);
            materialDropdown.value = savedIndex;
            materialDropdown.RefreshShownValue();
            OnMaterialDropdownChanged(savedIndex);
        }
    }
}
