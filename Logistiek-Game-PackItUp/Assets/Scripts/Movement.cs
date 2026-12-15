using UnityEngine;

public class Movement : MonoBehaviour
{
    float _speed = 6.7f;        
    float _turnSpeed = 69.67f;   // insert troll face here

    void Update()
    {


        Vector3 position = new Vector3(0, 0, 0);
        transform.position += (new Vector3(0, 0, 0));


        float moveInput = Input.GetAxis("Vertical");
        float turnInput = Input.GetAxis("Horizontal");


        transform.position += transform.forward * moveInput * _speed * Time.deltaTime;


        if (moveInput != 0)
        {
            transform.Rotate(0, turnInput * _turnSpeed * Time.deltaTime, 0);
        }
    }
}