using UnityEngine;

public class PlatformMover : MonoBehaviour
{
    public float speed = 3;
    private Vector3 startingPos;
    public float direction;
    public float distance;
    //public enum axis { x, y, z };
    public Axis axis;
    public enum Axis { x, y, z };

    void Start()
    {
        startingPos = transform.position;

        if (direction > -1)
        {
            direction = 1;
        }
        else
        {
            direction = -1;
        }
    }

    void FixedUpdate()
    {
        switch (axis)
        {
            case Axis.x:
                transform.position = new Vector3(
                    direction * Mathf.PingPong(Time.time * speed, distance) + startingPos.x,
                    transform.position.y,
                    transform.position.z);
                break;
            case Axis.y:
                transform.position = new Vector3(
                    transform.position.x,
                    direction * Mathf.PingPong(Time.time * speed, distance) + startingPos.y,
                    transform.position.z);
                break;
            case Axis.z:
                transform.position = new Vector3(
                    transform.position.x,
                    transform.position.y,
                    direction * Mathf.PingPong(Time.time * speed, distance) + startingPos.z);
                break;
        }
    }
}
