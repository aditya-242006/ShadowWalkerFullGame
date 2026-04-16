using UnityEngine;

public class LightPatrol : MonoBehaviour
{
    public Transform[] points;
    public float speed = 5f;
    private int currentPoint = 0;

    void Update()
    {
        if (points.Length == 0) return;

        Transform target = points[currentPoint];
        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        // When we reach the point, go to next
        if (Vector3.Distance(transform.position, target.position) < 0.2f)
        {
            currentPoint++;

            // Loop back to start
            if (currentPoint >= points.Length)
                currentPoint = 0;
        }
    }
}
