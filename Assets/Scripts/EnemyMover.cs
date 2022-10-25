using UnityEngine;

public class EnemyMover : MonoBehaviour
{
    // public float speed = 3;
    // public float displacement = 4;
    // public float offset = 0;
    // private float originX;
    // 
    // private void Start()
    // {
    //     originX = transform.position.x;
    // }
    // 
    // void Update()
    // {
    //     transform.position = new Vector3((Mathf.PingPong((Time.time + offset) * speed, displacement) - displacement / 2) + originX, transform.position.y, transform.position.z);
    // }

    // public GameObject player;
    // // This isn't very performant, just proof of concept
    // private void OnCollisionEnter(Collision collision)
    // {
    //     if (collision.collider.gameObject == player)
    //     {
    //         transform.position = new Vector3(transform.position.x, transform.position.y + 1, transform.position.z);
    //     }
    // }

    public float timeOffset = 0;
    public float speed = 3;
    public float startingX;
    public float targetX;
    public int directionX = 1;

    void Start()
    {
        if (directionX > -1)
        {
            directionX = 1;
        }
        else
        {
            directionX = -1;
        }
    }
    void Update()
    {
        //TODO handle what to do when the X is 0
        transform.position = new Vector3(directionX * Mathf.PingPong((Time.time + timeOffset) * speed, targetX * 2) + startingX * directionX, transform.position.y, transform.position.z);
    }
}
