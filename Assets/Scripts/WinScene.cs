using System;
using UnityEngine;
using UnityEngine.UI;

public class WinScene : MonoBehaviour
{
    public Text resultsText;

    // Start is called before the first frame update
    void Start()
    {
        TimeSpan time = TimeSpan.FromSeconds(PlayerController.currentTime);
        resultsText.text = "Lives remaining: " + PlayerController.currentLives + " Time: " + time.ToString(@"mm\:ss\:fff");
    }
}
