using UnityEngine;

public class Movement : MonoBehaviour
{
    float _speed = 3;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            // print("waddup");
            Vector3 position = new Vector3(0, 0, 0);
            transform.position += (new Vector3(_speed, 0, 0) * Time.deltaTime * _speed);
            transform.rotation = Quaternion.Euler(0, 270, 0);
            // transform.rotation = Quaternion.Euler(10, 0, 0);
            // transform.localScale = new Vector3(2, 2, 2);
        }

        /*

        if (Input.GetKey(KeyCode.A))
        {
            // print("ahoy");
            Vector3 position = new Vector3(0, 0, 0);
            transform.position += (new Vector3(-_speed, 0, 0) * Time.deltaTime * _speed);
            transform.rotation = Quaternion.Euler(0, 180, 0);
        }

        if (Input.GetKey(KeyCode.S))
        {
            // print("sup");
            Vector3 position = new Vector3(0, 0, 0);
            transform.position += (new Vector3(0, _speed, 0) * Time.deltaTime * _speed);
            transform.rotation = Quaternion.Euler(0, 90, 0);
        }

        if (Input.GetKey(KeyCode.D))
        {
            // print("dag");
            Vector3 position = new Vector3(0, 0, 0);
            transform.position += (new Vector3(_speed, 0, 0) * Time.deltaTime * _speed);
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }

        */
    }
}
