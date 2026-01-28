

using UnityEngine;

public class playerCollision : MonoBehaviour
{
    private gameManager gm;

    void Start()
    {
        gm = FindFirstObjectByType<gameManager>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("obs") ||
            collision.collider.CompareTag("Student") ||
            collision.collider.CompareTag("Water"))
        {
            gm.TakeDamage();
        }

        if (collision.collider.CompareTag("Finish"))
        {
            gm.WinGame();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hole") ||
         other.CompareTag("Water"))
        {
            gm.TakeDamage();
        }
    }
}

