using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEditor;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    DontDestroy dontDestroyScript;

    public GameObject winScreen;
    public GameObject GameOverScreen;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        winScreen.SetActive(false);
        GameOverScreen.SetActive(false);
    }
    public void WinReload()
    {
        SceneManager.LoadScene("Mech_Scene");
        winScreen.SetActive(false);
        GameOverScreen.SetActive(false);
        dontDestroyScript = FindObjectOfType<DontDestroy>();
        dontDestroyScript.DestroyObjects();
    }

    public void Reload()
    {
        SceneManager.LoadScene("RobotScene");
        winScreen.SetActive(false);
        GameOverScreen.SetActive(false);
        dontDestroyScript = FindObjectOfType<DontDestroy>();
        dontDestroyScript.DestroyObjects();
    }

    public void CharacterMenu()
    {
        SceneManager.LoadScene("SelectionMenu");
        winScreen.SetActive(false);
        GameOverScreen.SetActive(false);
        dontDestroyScript = FindObjectOfType<DontDestroy>();
        dontDestroyScript.DestroyObjects();
    }

    public void ExitGame()
    {
        EditorApplication.isPlaying = false;
        Application.Quit();
    }
}
