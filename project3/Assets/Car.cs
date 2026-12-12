using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Car : MonoBehaviour
{
    public float driveSpeed = 1000;
    public float steerSpeed = 40;
    public List<Wheel> wheels;
    public Rigidbody rb;
    public Transform centerOfMass;

    private void FixedUpdate()
    {
        float inputV = Input.GetAxis("Vertical") * driveSpeed;
        float inputX = Input.GetAxis("Horizontal") * steerSpeed;

        foreach (Wheel wheel in wheels)
        {
            wheel.collider.motorTorque = inputV;

            if (wheel.canSteer)
            {
                wheel.collider.steerAngle = inputX;
            }
        }

        rb.centerOfMass = centerOfMass.localPosition;
    }
}
