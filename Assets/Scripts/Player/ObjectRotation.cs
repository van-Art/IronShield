using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectRotation : MonoBehaviour
{
    public float rotationSpeed;
    bool isRotating = true;

    void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        //// Check if the mouse button is held down
        //if (Input.GetMouseButtonDown(0))
        //{
        //    // Check if the mouse is over the object
        //    Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        //    RaycastHit hit;

        //    if (Physics.Raycast(ray, out hit) && hit.collider.gameObject == gameObject)
        //    {
        //        isRotating = true;
        //    }
        //}

        // Rotate the object if the mouse button is held down
        //if (isRotating)
        //{
        //    float mouseX = Input.GetAxis("Mouse X");
        //    transform.Rotate(Vector3.up, -mouseX * rotationSpeed * Time.deltaTime);
        //}

        //// Check if the mouse button is released
        //if (Input.GetMouseButtonUp(0))
        //{
        //    isRotating = false;
        //}
    }
}
