using UnityEngine;
public class MovingObstacle : MonoBehaviour
{
    // students 
    public Vector3 pointA; // after i will set positions 
    public Vector3 pointB;
    public float speed = 3f;
    private bool forward = true;

    void Update()
    {
        if (forward)
            transform.position = Vector3.MoveTowards(transform.position, pointB, speed * Time.deltaTime);
        else
            transform.position = Vector3.MoveTowards(transform.position, pointA, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, pointB) < 0.2f) forward = false;
        if (Vector3.Distance(transform.position, pointA) < 0.2f) forward = true;
    }
}
