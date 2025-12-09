using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class PilotSelection : MonoBehaviour
{
    public ChangeScene loadScene;

    public GameObject[] pilots;
    public int selectedPilot = 0;
    public TMP_Text pilotNameText;
    public string[] pilotNames;
    public TMP_Dropdown[] materialMenuDropdown;
    
    private void Start()
    {
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.None;
        selectedPilot = PlayerPrefs.GetInt("selectedPilot", 0);
        ShowSelectedPilot();

        if (selectedPilot == 0)
        {
            materialMenuDropdown[0].gameObject.SetActive(true);
            materialMenuDropdown[1].gameObject.SetActive(false);
            materialMenuDropdown[2].gameObject.SetActive(false);
        }
        else if (selectedPilot == 1)
        {
            materialMenuDropdown[0].gameObject.SetActive(false);
            materialMenuDropdown[1].gameObject.SetActive(true);
            materialMenuDropdown[2].gameObject.SetActive(false);
        }
        else if (selectedPilot == 2)
        {
            materialMenuDropdown[0].gameObject.SetActive(false);
            materialMenuDropdown[1].gameObject.SetActive(false);
            materialMenuDropdown[2].gameObject.SetActive(true);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            PlayerPrefs.SetInt("selectedPilot", selectedPilot);
            loadScene.LoadScene(loadScene.levelToLoad);
        }
    }

    public void NextPilot()
    {
        pilots[selectedPilot].SetActive(false);
        selectedPilot = (selectedPilot + 1) % pilots.Length;
        pilots[selectedPilot].SetActive(true);
        UpdatePilotName();
        UpdateDropDownPanel();
    }

    public void PreviousPilot()
    {
        pilots[selectedPilot].SetActive(false);
        selectedPilot--;
        if (selectedPilot < 0)
        {
            selectedPilot += pilots.Length;
        }
        pilots[selectedPilot].SetActive(true);
        UpdatePilotName();
        UpdateDropDownPanel();
    }

    private void ShowSelectedPilot()
    {
        foreach (GameObject pilot in pilots)
        {
            pilot.SetActive(false);
        }
        pilots[selectedPilot].SetActive(true);
        UpdatePilotName();
    }

    private void UpdatePilotName()
    {
        if (pilotNameText != null)
        {
            pilotNameText.text = GetPilotName(selectedPilot);
        }
    }

    private void UpdateDropDownPanel()
    {
        if(selectedPilot == 0)
        {
            materialMenuDropdown[0].gameObject.SetActive(true);
            materialMenuDropdown[1].gameObject.SetActive(false);
            materialMenuDropdown[2].gameObject.SetActive(false);
        }
        else if(selectedPilot == 1)
        {
            materialMenuDropdown[0].gameObject.SetActive(false);
            materialMenuDropdown[1].gameObject.SetActive(true);
            materialMenuDropdown[2].gameObject.SetActive(false);
        }
        else if(selectedPilot == 2)
        {
            materialMenuDropdown[0].gameObject.SetActive(false);
            materialMenuDropdown[1].gameObject.SetActive(false);
            materialMenuDropdown[2].gameObject.SetActive(true);
        }
    }

    private string GetPilotName(int pilotIndex)
    {
        if (pilotNames != null && pilotIndex >= 0 && pilotIndex < pilotNames.Length)
        {
            return pilotNames[pilotIndex];
        }
        return "Pilot " + (pilotIndex + 1);
    }

    //public void StartGame()
    //{
    //    if (Input.GetKeyDown(KeyCode.Return))
    //    {
    //        PlayerPrefs.SetInt("selectedPilot", selectedPilot);
    //        SceneManager.LoadScene(1, LoadSceneMode.Single);
    //    }
    //}
}
