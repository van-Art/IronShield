using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayPuzzle : MonoBehaviour
{
    public GameObject player;
    public GameObject ground;
    public GameObject cube;
    public GameObject mainCamera;
    public GameObject canvas;
    public GameObject puzzle;
    public GameObject puzzleManager;

    public bool isPlayer;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    private void Update()
    {

        if(isPlayer)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                Debug.Log("Pressed E");
                player.SetActive(!player.activeSelf);
                ground.SetActive(!ground.activeSelf);
                //cube.SetActive(!cube.activeSelf);
                mainCamera.SetActive(!mainCamera.activeSelf);
                canvas.SetActive(!canvas.activeSelf);
                puzzle.SetActive(!puzzle.activeSelf);
                puzzleManager.SetActive(!puzzleManager.activeSelf);
            }
        }
        if (!isPlayer || PuzzleManager.isCorrect)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                Debug.Log("Pressed E");
                player.SetActive(!player.activeSelf);
                ground.SetActive(!ground.activeSelf);
                //cube.SetActive(!cube.activeSelf);
                mainCamera.SetActive(!mainCamera.activeSelf);
                canvas.SetActive(!canvas.activeSelf);
                puzzle.SetActive(!puzzle.activeSelf);
                puzzleManager.SetActive(!puzzleManager.activeSelf);
            }
        }

        if (!player.activeSelf)
        {
            isPlayer = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            Debug.Log("Player");
            isPlayer = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("Player");
            isPlayer = false;
        }
    }
}
