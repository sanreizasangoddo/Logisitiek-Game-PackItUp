using UnityEngine;

public class Truck : MonoBehaviour
{
    public Rigidbody rigid;
    public WheelCollider wheel1, wheel2, wheel3, wheel4; // fl, fr, rl, rr
    public float drivespeed, steerspeed;
    float horizontalInput, verticalInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()    // why would i throw the date up in the void? thats food waste
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
    }

    private void FixedUpdate() // appareantly not the same as deltatime? i want a frikandelbroodje rn mmmmm
    {
        float motor = Input.GetAxis("Vertical") * drivespeed;
        wheel3.motorTorque = motor;
        wheel4.motorTorque = motor;
        wheel1.steerAngle = steerspeed * horizontalInput;
        wheel2.steerAngle = steerspeed * horizontalInput;
    }
}
