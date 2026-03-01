using UnityEngine;

public class SmoothMovement : MonoBehaviour
{
    [Header("Positions")]
    [Tooltip("The starting point of the movement.")]
    public Transform pointA;
    [Tooltip("The ending point of the movement.")]
    public Transform pointB;

    [Header("Settings")]
    [Tooltip("How fast the object moves between points.")]
    public float speed = 2f;

    private Vector3 startPoint;
    private Vector3 endPoint;
    private float startTime;
    private float journeyLength;

    void Start()
    {
        startPoint = pointA.position;
        endPoint = pointB.position;
        startTime = Time.time;
        journeyLength = Vector3.Distance(startPoint, endPoint);
    }

    void Update()
    {
        float distCovered = (Time.time - startTime) * speed;
        float fractionOfJourney = distCovered / journeyLength;
        transform.position = Vector3.Lerp(startPoint, endPoint, fractionOfJourney);

        if (fractionOfJourney >= 1.0f)
        {
            Vector3 temp = startPoint;
            startPoint = endPoint;
            endPoint = temp;
            startTime = Time.time;
        }
    }
}