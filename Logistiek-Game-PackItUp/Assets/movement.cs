using UnityEngine;
using UnityEngine.InputSystem;

public class movement : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] public float _Speed = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 move = new Vector3(h, 0f, v).normalized;
        if (Input.GetKeyDown(KeyCode.W))
        {
            rb.MovePosition(rb.position + (move + transform.forward * Time.deltaTime));
        }
    }
}
