
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Rigidbody rb;
    public float move_force = 100f;
    public float front_force = 2000f;

    // Update is called once per frame
    void FixedUpdate()
    {
        rb.AddForce(0, 0, front_force * Time.deltaTime);

        if (Input.GetKey("d"))
        {
            rb.AddForce(move_force * Time.deltaTime, 0, 0, ForceMode.VelocityChange);
        }
        if (Input.GetKey("a"))
        {
            rb.AddForce(-move_force * Time.deltaTime, 0, 0, ForceMode.VelocityChange);
        }

    }
}
