using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PuzzleRotate : MonoBehaviour
{
    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;

        int[] rotate = { 0, 90, 180, 270 };
        transform.Rotate(0, 0, rotate[Random.Range(0, rotate.Length)]);
    }
    private void OnMouseDown()
    {
        if(!PuzzleManager.isCorrect)
        {
            transform.Rotate(0, 0, 90);
        }
    }
}
