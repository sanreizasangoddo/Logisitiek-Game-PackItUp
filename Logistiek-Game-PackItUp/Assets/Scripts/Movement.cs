using UnityEngine;

public class Movement : MonoBehaviour
{
    float _speed = 6.7f;
    float _turnSpeed = 100f;

    void Update()
    {


        Vector3 position = new Vector3(0, 0, 0);
        transform.position += (new Vector3(0, 0, 0));

        // groovin
        float moveInput = Input.GetAxis("Vertical");
        float turnInput = Input.GetAxis("Horizontal");

        // go or og (go backwards haha get it)
        transform.position += transform.forward * moveInput * _speed * Time.deltaTime;

        // Turn left or right
        if (moveInput != 0)
        {
            transform.Rotate(0, turnInput * _turnSpeed * Time.deltaTime, 0);
        }
    }
}