using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    public PlayerMovement movement;
    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.tag == "object")
        {
            movement.enabled = false;
            Debug.Log("BAAMM!!");

        }
    }
}
