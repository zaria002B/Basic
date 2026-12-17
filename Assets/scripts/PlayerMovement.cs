
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Rigidbody rb;
    public float move_force = 200f;

    // Update is called once per frame
    void FixedUpdate()
    {
        rb.AddForce(0, 0, move_force * Time.deltaTime);

        if (Input.GetKey("d"))
        {
            rb.AddForce(move_force * Time.deltaTime, 0, 0,);
        }
        if (Input.GetKey("a"))
        {
            rb.AddForce(-move_force * Time.deltaTime, 0, 0);
        }

    }
}
