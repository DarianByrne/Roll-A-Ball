using UnityEngine;

public class EnemySpinnerMover : MonoBehaviour
{
    public float speed = 90f;
    public bool clockwise = true;
    private int direction = 1;

    void Start()
    {
        if (!clockwise)
        {
            direction = -1;
        }
    }

    void Update()
    {
        transform.Rotate(direction * speed * Time.deltaTime * Vector3.up);
    }
}
