using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeliceManager : MonoBehaviour
{
    public float rotationSpeed = 0f;

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, rotationSpeed, 0);
    }

    public void EmpezarRotacion()
    {
        rotationSpeed = 2f;
    }
}
