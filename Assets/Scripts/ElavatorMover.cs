using UnityEngine;

public class ElavatorMover : MonoBehaviour
{
    public GameObject elavator;
    public GameObject exitWall;
    public GameObject player;
    private float startingY;
    public float targetY;
    private bool movingUp = false;
    private bool movingDown = false;

    private void Start()
    {
        startingY = transform.position.y;
    }

    void FixedUpdate()
    {
        if (movingUp)
        {
            if (elavator.transform.position.y <= targetY - 0.1f)
            {
                elavator.transform.position = new Vector3(elavator.transform.position.x, elavator.transform.position.y + 0.1f, elavator.transform.position.z);
            }
            else
            {
                elavator.transform.position = new Vector3(elavator.transform.position.x, targetY, elavator.transform.position.z);
                movingUp = false;
                exitWall.SetActive(false);
            }
        }
        else if (movingDown)
        {
            if (elavator.transform.position.y >= startingY - 0.1f)
            {
                elavator.transform.position = new Vector3(elavator.transform.position.x, elavator.transform.position.y - 0.1f, elavator.transform.position.z);
            }
            else
            {
                elavator.transform.position = new Vector3(elavator.transform.position.x, startingY, elavator.transform.position.z);
                movingDown = false;
                exitWall.SetActive(true);
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.gameObject.CompareTag("Player"))
        {
            movingUp = true;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.collider.gameObject.CompareTag("Player"))
        {
            movingDown = true;
        }
    }
    // void OnCollisionExit(Collision collision)
    // {
    //     if (collision.collider.gameObject.CompareTag("Player"))
    //     {
    //         player.SendMessage("ElavatorCheckpoint");
    //     }
    // }
}
