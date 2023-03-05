using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    public float speed = 800.0f;
    // PickUp count
    // Score count
    private int score = 0;
    // Lives count (can be changed within editor)
    public int lives = 5;
    public Text scoreText;
    public Text livesText;
    public Text timeText;
    public Text winText;
    public GameObject exitRamp;
    public GameObject DEBUGStartingCheckpoint;
    // In future this could be the GameObject of the last checkpoint rather than just it's position
    private Vector3 lastCheckpoint;
    private GameObject[] pickUps;
    private Stopwatch stopwatch;
    // Results (accessed by win/game over scenes
    public static float currentTime;
    public static float currentLives;

    void Start()
    {
        // exitRamp.SetActive(false);
        //TODO remove after debugging
        lastCheckpoint = DEBUGStartingCheckpoint.transform.position;
        pickUps = GameObject.FindGameObjectsWithTag("PickUp");
        lives += 1;
        Respawn();
        score -= 1;
        UpdateScore();
        stopwatch = GetComponent<Stopwatch>();
        stopwatch.StartStopwatch();
    }

    void FixedUpdate()
    {
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(moveHorizontal, 0.0f, moveVertical);

        GetComponent<Rigidbody>().AddForce(Time.deltaTime * speed * movement);

        // Player falls off all platforms
        if (transform.position.y <= -110)
        {
            Respawn();
        }

        // Update results
        currentTime = stopwatch.currentTime;
        currentLives = lives;

        // Control time
        TimeSpan time = TimeSpan.FromSeconds(currentTime);
        timeText.text = "Time: " + time.ToString(@"mm\:ss\:fff");
    }

    void OnTriggerEnter(Collider other)
    {
        // Collide with enemies
        if (other.gameObject.CompareTag("Enemy"))
        {
            Respawn();
        }

        // Collide with PickUps
        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            UpdateScore();

            if (score >= pickUps.Length)
            {
                // winText.gameObject.SetActive(true);
                exitRamp.SetActive(true);
            }
        }

        // Collide with checkpoints
        if (other.gameObject.CompareTag("Checkpoint"))
        {
            lastCheckpoint = other.gameObject.transform.position;
        }

        // Collide with Portals
        if (other.gameObject.CompareTag("Portal"))
        {
            SceneManager.LoadScene("WinScene");
        }
    }

    private void Respawn()
    {
        lives -= 1;
        livesText.text = "Lives: " + lives;

        if (lives <= 0)
        {
            SceneManager.LoadScene("GameOverScene");
        }
        else
        {
            transform.position = lastCheckpoint;
            transform.GetComponent<Rigidbody>().velocity = Vector3.zero;
            transform.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
        }
    }

    private void UpdateScore()
    {
        score += 1;
        scoreText.text = "Score: " + score + "/" + pickUps.Length;
    }

    //TODO this better, should be a more general handler for custom checkpoints that are event-bound (like leaving a collision)
    // void ElavatorCheckpoint()
    // {
    //     lastCheckpoint = new Vector3(0.0f, 10.5f, 72.0f);
    // }

}
