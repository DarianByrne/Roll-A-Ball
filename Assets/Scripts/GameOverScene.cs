using System;
using UnityEngine;
using UnityEngine.UI;

public class GameOverScene : MonoBehaviour
{
    public Text resultsText;

    // Start is called before the first frame update
    void Start()
    {
        TimeSpan time = TimeSpan.FromSeconds(PlayerController.currentTime);
        resultsText.text = "Time: " + time.ToString(@"mm\:ss\:fff");
    }
}
